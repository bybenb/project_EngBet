using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;


namespace Casa_de_Apostas
{
    public partial class AdminPanel : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
                Response.Redirect("AdmLogin.aspx");

            if (!IsPostBack)
            {
                CarregarEstatisticas();
                CarregarCampeonatos();
                CarregarJogos();
                CarregarApostadores();
                CarregarTransacoes();
                CarregarSaques();
            }
        }

        #region Carregar Dados
          private void CarregarEstatisticas()
          {
              string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
              using (SqlConnection con = new SqlConnection(cs))
              {
                  con.Open();

                  // Total apostadores
                  SqlCommand cmdApostadores = new SqlCommand("SELECT COUNT(*) FROM Apostadores", con);
                  lblTotalApostadores.Text = cmdApostadores.ExecuteScalar().ToString();

                  // Total jogos
                  SqlCommand cmdJogos = new SqlCommand("SELECT COUNT(*) FROM Jogos", con);
                  lblTotalJogos.Text = cmdJogos.ExecuteScalar().ToString();

                  // Saques pendentes
                  SqlCommand cmdSaques = new SqlCommand("SELECT COUNT(*) FROM TransacoesCarteira WHERE Tipo='Saque_Pendente'", con);

                  lblSaquesPendentes.Text = cmdSaques.ExecuteScalar().ToString();

                  // Total saldo
                  SqlCommand cmdSaldo = new SqlCommand("SELECT ISNULL(SUM(Saldo),0) FROM Carteiras", con);
                  lblTotalSaldo.Text = string.Format("{0:N2}", cmdSaldo.ExecuteScalar());
              }
          } 

        protected void btnAddAdmin_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddAdmin.aspx");
        }

        protected void btnEncerrarJogo_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminEncerrarJogo.aspx");
        }

        private void CarregarCampeonatos()
        {
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Campeonatos", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvCampeonatos.DataSource = dt;
                gvCampeonatos.DataBind();

                ddlCampeonatos.DataSource = dt;
                ddlCampeonatos.DataTextField = "Nome";
                ddlCampeonatos.DataValueField = "CampeonatoId";
                ddlCampeonatos.DataBind();

                ddlCampeonatosJogos.DataSource = dt;
                ddlCampeonatosJogos.DataTextField = "Nome";
                ddlCampeonatosJogos.DataValueField = "CampeonatoId";
                ddlCampeonatosJogos.DataBind();
            }
        }

        private void CarregarJogos()
        {
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"SELECT J.*, C.Nome AS Campeonato
                               FROM Jogos J
                               INNER JOIN Campeonatos C ON J.CampeonatoId=C.CampeonatoId";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvJogos.DataSource = dt;
                gvJogos.DataBind();
            }
        }

        private void CarregarApostadores(string filtro = "")
        {
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "SELECT * FROM Apostadores WHERE Nome LIKE @Filtro OR Email LIKE @Filtro";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Filtro", $"%{filtro}%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvApostadores.DataSource = dt;
                gvApostadores.DataBind();
            }
        }

        private void CarregarTransacoes()
        {
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"SELECT T.TransacaoId, A.Nome AS Apostador, T.Tipo, T.Valor, T.DataTransacao
                               FROM TransacoesCarteira T
                               INNER JOIN Carteiras C ON T.CarteiraId=C.CarteiraId
                               INNER JOIN Apostadores A ON C.ApostadorId=A.ApostadorId";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvTransacoes.DataSource = dt;
                gvTransacoes.DataBind();
            }
        }

        
        private void CarregarSaques()
        {
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"SELECT T.TransacaoId, A.Nome AS Apostador, 
                              T.Valor, T.DataTransacao, T.Tipo
                       FROM TransacoesCarteira T
                       INNER JOIN Carteiras C ON T.CarteiraId=C.CarteiraId
                       INNER JOIN Apostadores A ON C.ApostadorId=A.ApostadorId
                       WHERE T.Tipo='Saque_Pendente'";

                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvSaques.DataSource = dt;
                gvSaques.DataBind();
            }
        }

        #endregion

        #region Criar / Editar / Remover Campeonatos
        protected void btnCriarCampeonato_Click(object sender, EventArgs e)
        {
            string nome = txtNomeCampeonato.Text.Trim();
            string pais = txtPaisCampeonato.Text.Trim();
            if (nome == "") { MostrarMensagem("Informe o nome do campeonato."); return; }

            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Campeonatos(Nome,Pais) VALUES(@Nome,@Pais)", con);
                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Pais", pais);
                con.Open(); cmd.ExecuteNonQuery();
            }
            txtNomeCampeonato.Text = txtPaisCampeonato.Text = "";
            CarregarCampeonatos();
            MostrarMensagem("Campeonato criado!");
        }

        protected void btnEditarCampeonato_Click(object sender, EventArgs e)
        {
            if (ddlCampeonatos.SelectedValue == "") { MostrarMensagem("Selecione um campeonato."); return; }
            int id = int.Parse(ddlCampeonatos.SelectedValue);
            string nome = txtNomeCampeonato.Text.Trim();
            string pais = txtPaisCampeonato.Text.Trim();
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Campeonatos SET Nome=@Nome,Pais=@Pais WHERE CampeonatoId=@Id", con);
                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Pais", pais);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open(); cmd.ExecuteNonQuery();
            }
            CarregarCampeonatos();
            MostrarMensagem("Campeonato editado!");
        }

        protected void btnRemoverCampeonato_Click(object sender, EventArgs e)
        {
            if (ddlCampeonatos.SelectedValue == "") { MostrarMensagem("Selecione um campeonato."); return; }
            int id = int.Parse(ddlCampeonatos.SelectedValue);
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Campeonatos WHERE CampeonatoId=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open(); cmd.ExecuteNonQuery();
            }
            CarregarCampeonatos();
            MostrarMensagem("Campeonato removido!");
        }
        #endregion

        #region Criar / Editar / Remover Jogos
        protected void btnCriarJogo_Click(object sender, EventArgs e)
        {
            CriarOuEditarJogo(0); // 0 = criar
        }

        protected void btnEditarJogo_Click(object sender, EventArgs e)
        {
            if (gvJogos.SelectedRow == null) { MostrarMensagem("Selecione um jogo."); return; }
            int jogoId = int.Parse(gvJogos.SelectedDataKey.Value.ToString());
            CriarOuEditarJogo(jogoId);
        }

        protected void btnRemoverJogo_Click(object sender, EventArgs e)
        {
            if (gvJogos.SelectedRow == null) { MostrarMensagem("Selecione um jogo."); return; }
            int jogoId = int.Parse(gvJogos.SelectedDataKey.Value.ToString());
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Jogos WHERE JogoId=@Id", con);
                cmd.Parameters.AddWithValue("@Id", jogoId);
                con.Open(); cmd.ExecuteNonQuery();
            }
            CarregarJogos();
            MostrarMensagem("Jogo removido!");
        }

        private void CriarOuEditarJogo(int jogoId)
        {
            int campeonatoId = int.Parse(ddlCampeonatosJogos.SelectedValue);
            string casa = txtEquipaCasa.Text.Trim();
            string fora = txtEquipaFora.Text.Trim();
            decimal oddCasa, oddEmpate, oddFora;
            DateTime dataJogo;

            string oddCasaTxt = txtOddCasa.Text.Trim().Replace(",", ".");
            string oddEmpateTxt = txtOddEmpate.Text.Trim().Replace(",", ".");
            string oddForaTxt = txtOddFora.Text.Trim().Replace(",", ".");


            if (!decimal.TryParse(oddCasaTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out oddCasa) ||
                !decimal.TryParse(oddEmpateTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out oddEmpate) ||
                !decimal.TryParse(oddForaTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out oddFora))
            {
                MostrarMensagem("Informe odds válidas. Ex: 2.10 ou 2,10");
                return;
            }


            if (!DateTime.TryParse(txtDataJogo.Text.Trim(), out dataJogo))
            { MostrarMensagem("Informe uma data válida."); return; }

            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = jogoId == 0 ?
                    @"INSERT INTO Jogos(CampeonatoId,EquipaCasa,EquipaFora,OddCasa,OddEmpate,OddFora,DataJogo,Estado)
                      VALUES(@CampeonatoId,@Casa,@Fora,@OddCasa,@OddEmpate,@OddFora,@DataJogo,'Aberto')" :
                    @"UPDATE Jogos SET CampeonatoId=@CampeonatoId, EquipaCasa=@Casa, EquipaFora=@Fora,
                      OddCasa=@OddCasa, OddEmpate=@OddEmpate, OddFora=@OddFora, DataJogo=@DataJogo WHERE JogoId=@JogoId";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@CampeonatoId", campeonatoId);
                cmd.Parameters.AddWithValue("@Casa", casa);
                cmd.Parameters.AddWithValue("@Fora", fora);
                cmd.Parameters.Add("@OddCasa", SqlDbType.Decimal).Value = oddCasa;
                cmd.Parameters.Add("@OddEmpate", SqlDbType.Decimal).Value = oddEmpate;
                cmd.Parameters.Add("@OddFora", SqlDbType.Decimal).Value = oddFora;

                cmd.Parameters.AddWithValue("@DataJogo", dataJogo);
                if (jogoId != 0) cmd.Parameters.AddWithValue("@JogoId", jogoId);

                con.Open(); cmd.ExecuteNonQuery();
            }
            CarregarJogos();
            MostrarMensagem(jogoId == 0 ? "Jogo criado!" : "Jogo editado!");
        }
        #endregion

        #region Aprovar/Rejeitar Saques
        protected void gvSaques_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["AdminId"] == null) return;

            int transacaoId = Convert.ToInt32(e.CommandArgument);
            int adminId = Convert.ToInt32(Session["AdminId"]);
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    if (e.CommandName == "Aprovar")
                    {
                        // Atualiza transação
                        SqlCommand cmd = new SqlCommand(
                            @"UPDATE TransacoesCarteira 
                      SET Tipo = 'Saque_Aprovado'
                      WHERE TransacaoId = @Id",
                            con, tran);

                        cmd.Parameters.AddWithValue("@Id", transacaoId);
                        cmd.ExecuteNonQuery();

                        // Atualiza saque
                        SqlCommand cmdSaque = new SqlCommand(
                            @"UPDATE Saques
                      SET Estado = 'Aprovado',
                          DataProcessamento = GETDATE(),
                          AdminId = @AdminId
                      WHERE TransacaoId = @Id",
                            con, tran);

                        cmdSaque.Parameters.AddWithValue("@Id", transacaoId);
                        cmdSaque.Parameters.AddWithValue("@AdminId", adminId);
                        cmdSaque.ExecuteNonQuery();
                    }
                    else if (e.CommandName == "Rejeitar")
                    {
                        // Buscar dados da transação
                        SqlCommand cmdBusca = new SqlCommand(
                            @"SELECT CarteiraId, Valor 
                      FROM TransacoesCarteira 
                      WHERE TransacaoId = @Id",
                            con, tran);

                        cmdBusca.Parameters.AddWithValue("@Id", transacaoId);
                        SqlDataReader dr = cmdBusca.ExecuteReader();

                        if (!dr.Read())
                        {
                            dr.Close();
                            throw new Exception("Transação não encontrada.");
                        }

                        int carteiraId = (int)dr["CarteiraId"];
                        decimal valor = (decimal)dr["Valor"];
                        dr.Close();

                        // Devolver saldo
                        SqlCommand cmdSaldo = new SqlCommand(
                            @"UPDATE Carteiras 
                      SET Saldo = Saldo + @Valor 
                      WHERE CarteiraId = @CarteiraId",
                            con, tran);

                        cmdSaldo.Parameters.AddWithValue("@Valor", valor);
                        cmdSaldo.Parameters.AddWithValue("@CarteiraId", carteiraId);
                        cmdSaldo.ExecuteNonQuery();

                        // Atualiza transação
                        SqlCommand cmdRejeitar = new SqlCommand(
                            @"UPDATE TransacoesCarteira 
                      SET Tipo = 'Saque_Rejeitado'
                      WHERE TransacaoId = @Id",
                            con, tran);

                        cmdRejeitar.Parameters.AddWithValue("@Id", transacaoId);
                        cmdRejeitar.ExecuteNonQuery();

                        // Atualiza saque
                        SqlCommand cmdSaque = new SqlCommand(
                            @"UPDATE Saques
                      SET Estado = 'Rejeitado',
                          DataProcessamento = GETDATE(),
                          AdminId = @AdminId
                      WHERE TransacaoId = @Id",
                            con, tran);

                        cmdSaque.Parameters.AddWithValue("@Id", transacaoId);
                        cmdSaque.Parameters.AddWithValue("@AdminId", adminId);
                        cmdSaque.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch (Exception)
                {
                    tran.Rollback();
                    MostrarMensagem("Erro ao processar saque.");
                }
            }

            CarregarSaques();
            CarregarTransacoes();
        }
        #endregion



        #region Filtros
        protected void btnFiltrarApostador_Click(object sender, EventArgs e)
        {
            CarregarApostadores(txtFiltroApostador.Text.Trim());
        }
        #endregion

        private void MostrarMensagem(string msg)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{msg}');", true);
        }

        protected void gvSaques_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
