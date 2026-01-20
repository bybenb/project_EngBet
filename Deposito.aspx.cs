using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace Casa_de_Apostas
{
    public partial class Deposito : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Protege a página
            if (Session["ApostadorId"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnDepositar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtValor.Text, out decimal valor) || valor <= 0)
            {
                MostrarMensagem("Valor inválido.");
                return;
            }

            if (string.IsNullOrEmpty(ddlMetodo.SelectedValue))
            {
                MostrarMensagem("Escolha um método de pagamento.");
                return;
            }

            int apostadorId = Convert.ToInt32(Session["ApostadorId"]);
            string metodo = ddlMetodo.SelectedValue;
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    // 1️⃣ Registar pagamento
                    SqlCommand pagamentoCmd = new SqlCommand(@"
                        INSERT INTO Pagamentos (ApostadorId, Tipo, Metodo, Valor, Estado)
                        VALUES (@ApostadorId, 'Deposito', @Metodo, @Valor, 'Concluido')",
                        con, trans);

                    pagamentoCmd.Parameters.AddWithValue("@ApostadorId", apostadorId);
                    pagamentoCmd.Parameters.AddWithValue("@Metodo", metodo);
                    pagamentoCmd.Parameters.AddWithValue("@Valor", valor);
                    pagamentoCmd.ExecuteNonQuery();

                    // 2️⃣ Atualizar carteira
                    SqlCommand carteiraCmd = new SqlCommand(@"
                        UPDATE Carteiras
                        SET Saldo = Saldo + @Valor,
                            UltimaAtualizacao = GETDATE()
                        WHERE ApostadorId = @ApostadorId",
                        con, trans);

                    carteiraCmd.Parameters.AddWithValue("@Valor", valor);
                    carteiraCmd.Parameters.AddWithValue("@ApostadorId", apostadorId);
                    carteiraCmd.ExecuteNonQuery();

                    // 3️⃣ Obter CarteiraId
                    SqlCommand getCarteiraIdCmd = new SqlCommand(
                        "SELECT CarteiraId FROM Carteiras WHERE ApostadorId = @ApostadorId",
                        con, trans);

                    getCarteiraIdCmd.Parameters.AddWithValue("@ApostadorId", apostadorId);
                    int carteiraId = Convert.ToInt32(getCarteiraIdCmd.ExecuteScalar());

                    // 4️⃣ Histórico da transação
                    SqlCommand transacaoCmd = new SqlCommand(@"
                        INSERT INTO TransacoesCarteira (CarteiraId, Tipo, Valor)
                        VALUES (@CarteiraId, 'Deposito', @Valor)",
                        con, trans);

                    transacaoCmd.Parameters.AddWithValue("@CarteiraId", carteiraId);
                    transacaoCmd.Parameters.AddWithValue("@Valor", valor);
                    transacaoCmd.ExecuteNonQuery();

                    trans.Commit();

                    // Atualiza sessão
                    AtualizarSaldoSessao(con, trans, apostadorId);

                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "ok",
                        "alert('Depósito realizado com sucesso!'); window.location='Index.aspx';",
                        true
                    );
                }
                catch
                {
                    trans.Rollback();
                    MostrarMensagem("Erro ao processar o depósito.");
                }
            }
        }

        private void AtualizarSaldoSessao(SqlConnection con, SqlTransaction trans, int apostadorId)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT Saldo FROM Carteiras WHERE ApostadorId = @ApostadorId",
                con, trans);

            cmd.Parameters.AddWithValue("@ApostadorId", apostadorId);
            Session["Saldo"] = cmd.ExecuteScalar().ToString();
        }

        private void MostrarMensagem(string msg)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "alert",
                $"alert('{msg}');",
                true
            );
        }
    }
}
