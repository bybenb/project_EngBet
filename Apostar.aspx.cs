using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Globalization;


namespace Casa_de_Apostas
{
    public partial class Apostar : Page
    {
        string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ApostadorId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                Session["Bilhete"] = null;
                CarregarJogos();
            }
        }

        protected void btnMinhasApostas_Click(object sender, EventArgs e)
        {
            Response.Redirect("MinhasApostas.aspx");
        }


        private void CarregarJogos()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"
                SELECT 
                    J.JogoId,
                    C.Nome Campeonato,
                    J.EquipaCasa,
                    J.EquipaFora,
                    J.OddCasa,
                    J.OddEmpate,
                    J.OddFora,
                    J.DataJogo
                FROM Jogos J
                INNER JOIN Campeonatos C ON C.CampeonatoId = J.CampeonatoId
                WHERE J.Estado = 'Aberto'
                ORDER BY J.DataJogo";

                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptJogos.DataSource = dt;
                rptJogos.DataBind();
            }
        }

        // =============================
        // ADICIONAR AO BILHETE
        // =============================
        protected void SelecionarOdd(object sender, EventArgs e)
        {
            var btn = (System.Web.UI.WebControls.Button)sender;
            string[] dados = btn.CommandArgument.Split('|');

            string jogoId = dados[0];
            string jogo = $"{dados[1]} x {dados[2]}";
            string escolha = dados[3];

            decimal odd;
            if (!decimal.TryParse(
                    dados[4],
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out odd))
            {
                MostrarMensagem("Odd inválida.");
                return;
            }


            DataTable bilhete = Session["Bilhete"] as DataTable;

            if (bilhete == null)
            {
                bilhete = new DataTable();
                bilhete.Columns.Add("JogoId");
                bilhete.Columns.Add("Jogo");
                bilhete.Columns.Add("Escolha");
                bilhete.Columns.Add("Odd", typeof(decimal));
            }

            // ❌ REMOVE APOSTA ANTERIOR DO MESMO JOGO
            for (int i = bilhete.Rows.Count - 1; i >= 0; i--)
            {
                if (bilhete.Rows[i]["JogoId"].ToString() == jogoId)
                    bilhete.Rows.RemoveAt(i);
            }

            // ✅ ADICIONA A NOVA ESCOLHA
            DataRow row = bilhete.NewRow();
            row["JogoId"] = jogoId;
            row["Jogo"] = jogo;
            row["Escolha"] = escolha;
            row["Odd"] = odd;
            bilhete.Rows.Add(row);

            Session["Bilhete"] = bilhete;

            rptBilhete.DataSource = bilhete;
            rptBilhete.DataBind();

            AtualizarResumo();

            // 🔄 RECARREGAR JOGOS PARA ATUALIZAR CORES
            CarregarJogos();
        }


        // =============================
        // RESUMO
        // =============================
        private void AtualizarResumo()
        {
            DataTable bilhete = Session["Bilhete"] as DataTable;
            if (bilhete == null) return;

            decimal oddTotal = 1;
            foreach (DataRow r in bilhete.Rows)
                oddTotal *= (decimal)r["Odd"];


            lblOddTotal.Text = oddTotal.ToString("0.00");

            decimal valor;
            if (decimal.TryParse(
                    txtValor.Text.Trim().Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out valor))
            {
                lblGanho.Text = (valor * oddTotal).ToString("0.00");
            }

        }

        protected void txtValor_TextChanged(object sender, EventArgs e)
        {
            AtualizarResumo();
        }

        // =============================
        // CONFIRMAR APOSTA
        // =============================
        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            DataTable bilhete = Session["Bilhete"] as DataTable;
            if (bilhete == null)
            {
                MostrarMensagem("Selecione pelo menos 1 jogos.");
                return;
            }

            decimal valor;
            if (!decimal.TryParse(
                txtValor.Text.Trim().Replace(",", "."),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out valor) || valor <= 0)
            {
                MostrarMensagem("Valor inválido. Ex: 100 ou 100,50");
                return;
            }


            int apostadorId = Convert.ToInt32(Session["ApostadorId"]);

            decimal oddTotal = 1;
            foreach (DataRow r in bilhete.Rows)
                oddTotal *= Convert.ToDecimal(r["Odd"]);

            decimal ganho = oddTotal * valor;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlCommand saldoCmd = new SqlCommand(
                    "SELECT Saldo FROM Carteiras WHERE ApostadorId=@A", con);
                saldoCmd.Parameters.AddWithValue("@A", apostadorId);

                decimal saldo = Convert.ToDecimal(saldoCmd.ExecuteScalar());
                if (saldo < valor)
                {
                    MostrarMensagem("Saldo insuficiente.");
                    return;
                }

                // Criar Bilhete
                SqlCommand cmdBilhete = new SqlCommand(@"
                INSERT INTO Bilhetes 
                (ApostadorId, OddTotal, Valor, PossivelGanho)
                OUTPUT INSERTED.BilheteId
                VALUES (@A, @O, @V, @G)", con);

                cmdBilhete.Parameters.AddWithValue("@A", apostadorId);
                cmdBilhete.Parameters.Add("@O", SqlDbType.Decimal).Value = oddTotal;
                cmdBilhete.Parameters.Add("@V", SqlDbType.Decimal).Value = valor;
                cmdBilhete.Parameters.Add("@G", SqlDbType.Decimal).Value = ganho;


                int bilheteId = (int)cmdBilhete.ExecuteScalar();

                // Inserir apostas
                foreach (DataRow r in bilhete.Rows)
                {
                    SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Apostas
                    (BilheteId, ApostadorId, JogoId, Escolha, Odd, Valor, PossivelGanho, Estado)
                    VALUES (@B,@A,@J,@E,@O,@V,@G,'Aberta')", con);

                    cmd.Parameters.AddWithValue("@B", bilheteId);
                    cmd.Parameters.AddWithValue("@A", apostadorId);
                    cmd.Parameters.AddWithValue("@J", r["JogoId"]);
                    cmd.Parameters.AddWithValue("@E", r["Escolha"]);
                    cmd.Parameters.Add("@O", SqlDbType.Decimal).Value = (decimal)r["Odd"];
                    cmd.Parameters.Add("@V", SqlDbType.Decimal).Value = valor;
                    cmd.Parameters.Add("@G", SqlDbType.Decimal).Value = ganho;

                    cmd.ExecuteNonQuery();
                }

                // Atualizar saldo
                SqlCommand upd = new SqlCommand(
                    "UPDATE Carteiras SET Saldo=Saldo-@V WHERE ApostadorId=@A", con);
                upd.Parameters.AddWithValue("@V", valor);
                upd.Parameters.AddWithValue("@A", apostadorId);
                upd.ExecuteNonQuery();
            }

            Session["Bilhete"] = null;
            MostrarMensagem("Aposta registrada com sucesso!", true);
        }

        private void MostrarMensagem(string msg, bool ok = false)
        {
            lblMensagem.Text = msg;
            lblMensagem.CssClass = ok ? "alert alert-success mt-3" : "alert alert-danger mt-3";
        }

        protected string ClasseOdd(object jogoId, string escolha)
        {
            if (Session["Bilhete"] == null)
                return "btn btn-outline-dark w-100 odd-btn";

            DataTable bilhete = Session["Bilhete"] as DataTable;

            if (bilhete == null)
                return "btn btn-outline-dark w-100 odd-btn";

            foreach (DataRow row in bilhete.Rows)
            {
                if (row["JogoId"].ToString() == jogoId.ToString() &&
                    row["Escolha"].ToString() == escolha)
                {
                    return "btn w-100 odd-btn selected";
                }
            }

            return "btn btn-outline-dark w-100 odd-btn";
        }

    }
}
