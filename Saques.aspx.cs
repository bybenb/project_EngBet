using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace Casa_de_Apostas
{
    public partial class Saques : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ApostadorId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CarregarSaldo();
            }
        }

        private void CarregarSaldo()
        {
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT Saldo FROM Carteiras WHERE ApostadorId=@ApostadorId", con);
                cmd.Parameters.AddWithValue("@ApostadorId", Session["ApostadorId"]);

                con.Open();
                lblSaldo.Text = string.Format("{0:N2} AOA", cmd.ExecuteScalar());
            }
        }

        protected void btnHistorico_Click(object sender, EventArgs e)
        {
            Response.Redirect("HistoricoSaque.aspx");
        }


        protected void btnSolicitar_Click(object sender, EventArgs e)
        {
            decimal valor;
            if (!decimal.TryParse(txtValor.Text.Trim(), out valor) || valor <= 0)
            {
                MostrarMensagem("Informe um valor válido.");
                return;
            }

            string iban = txtIBAN.Text.Trim();
            string titular = txtTitular.Text.Trim();

            if (iban == "" || titular == "")
            {
                MostrarMensagem("Preencha todos os dados bancários.");
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // Carteira
                    SqlCommand cmdCarteira = new SqlCommand(
                        "SELECT CarteiraId, Saldo FROM Carteiras WHERE ApostadorId=@ApostadorId",
                        con, tran);
                    cmdCarteira.Parameters.AddWithValue("@ApostadorId", Session["ApostadorId"]);

                    SqlDataReader dr = cmdCarteira.ExecuteReader();
                    if (!dr.Read())
                    {
                        dr.Close();
                        throw new Exception("Carteira não encontrada.");
                    }

                    int carteiraId = (int)dr["CarteiraId"];
                    decimal saldo = (decimal)dr["Saldo"];
                    dr.Close();

                    if (valor > saldo)
                    {
                        MostrarMensagem("Saldo insuficiente.");
                        tran.Rollback();
                        return;
                    }

                    // Debitar saldo
                    SqlCommand cmdDebitar = new SqlCommand(
                        "UPDATE Carteiras SET Saldo = Saldo - @Valor WHERE CarteiraId=@CarteiraId",
                        con, tran);
                    cmdDebitar.Parameters.AddWithValue("@Valor", valor);
                    cmdDebitar.Parameters.AddWithValue("@CarteiraId", carteiraId);
                    cmdDebitar.ExecuteNonQuery();

                    // Transação
                    SqlCommand cmdTrans = new SqlCommand(
                        @"INSERT INTO TransacoesCarteira (CarteiraId, Tipo, Valor)
                          VALUES (@CarteiraId,'Saque_Pendente',@Valor);
                          SELECT SCOPE_IDENTITY();",
                        con, tran);

                    cmdTrans.Parameters.AddWithValue("@CarteiraId", carteiraId);
                    cmdTrans.Parameters.AddWithValue("@Valor", valor);

                    int transacaoId = Convert.ToInt32(cmdTrans.ExecuteScalar());

                    // Saque
                    SqlCommand cmdSaque = new SqlCommand(
                        @"INSERT INTO Saques (TransacaoId, Metodo)
                          VALUES (@TransacaoId,'IBAN');
                          SELECT SCOPE_IDENTITY();",
                        con, tran);

                    cmdSaque.Parameters.AddWithValue("@TransacaoId", transacaoId);
                    int saqueId = Convert.ToInt32(cmdSaque.ExecuteScalar());

                    // IBAN
                    SqlCommand cmdIBAN = new SqlCommand(
                        @"INSERT INTO SaqueIBAN (SaqueId, IBAN, NomeTitular)
                          VALUES (@SaqueId,@IBAN,@Titular)",
                        con, tran);

                    cmdIBAN.Parameters.AddWithValue("@SaqueId", saqueId);
                    cmdIBAN.Parameters.AddWithValue("@IBAN", iban);
                    cmdIBAN.Parameters.AddWithValue("@Titular", titular);
                    cmdIBAN.ExecuteNonQuery();

                    tran.Commit();

                    MostrarMensagem("Saque solicitado com sucesso! Aguarde aprovação.", true);
                    txtValor.Text = txtIBAN.Text = txtTitular.Text = "";
                    CarregarSaldo();
                }
                catch (Exception)
                {
                    tran.Rollback();
                    MostrarMensagem("Erro ao solicitar saque.");
                }
            }
        }

        private void MostrarMensagem(string msg, bool sucesso = false)
        {
            lblMensagem.Text = msg;
            lblMensagem.CssClass = sucesso
                ? "alert alert-success mt-2"
                : "alert alert-danger mt-2";
        }
    }
}
