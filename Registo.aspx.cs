using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace Casa_de_Apostas
{
    public partial class Registo : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegistar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim().ToLower();
            string senha = txtSenha.Text;
            string confirmarSenha = txtConfirmarSenha.Text;

            // Validações
            if (string.IsNullOrEmpty(nome) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(senha) ||
                string.IsNullOrEmpty(confirmarSenha))
            {
                MostrarMensagem("Preencha todos os campos.");
                return;
            }

            if (!EmailValido(email))
            {
                MostrarMensagem("Email inválido.");
                return;
            }

            if (senha != confirmarSenha)
            {
                MostrarMensagem("As senhas não coincidem.");
                return;
            }

            string senhaHash = GerarHash(senha);
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    // Verifica email
                    SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Apostadores WHERE Email = @Email",
                        con, trans);

                    checkCmd.Parameters.AddWithValue("@Email", email);

                    int existe = (int)checkCmd.ExecuteScalar();
                    if (existe > 0)
                    {
                        trans.Rollback();
                        MostrarMensagem("Este email já está registado.");
                        return;
                    }

                    // Insere apostador
                    SqlCommand insertCmd = new SqlCommand(@"
                        INSERT INTO Apostadores (Nome, Email, SenhaHash)
                        VALUES (@Nome, @Email, @SenhaHash);
                        SELECT SCOPE_IDENTITY();",
                        con, trans);

                    insertCmd.Parameters.AddWithValue("@Nome", nome);
                    insertCmd.Parameters.AddWithValue("@Email", email);
                    insertCmd.Parameters.AddWithValue("@SenhaHash", senhaHash);

                    int apostadorId = Convert.ToInt32(insertCmd.ExecuteScalar());

                    // Cria carteira
                    SqlCommand carteiraCmd = new SqlCommand(@"
                        INSERT INTO Carteiras (ApostadorId, Saldo)
                        VALUES (@ApostadorId, 0)",
                        con, trans);

                    carteiraCmd.Parameters.AddWithValue("@ApostadorId", apostadorId);
                    carteiraCmd.ExecuteNonQuery();

                    trans.Commit();

                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "ok",
                        "alert('Conta criada com sucesso!'); window.location='Login.aspx';",
                        true
                    );
                }
                catch
                {
                    trans.Rollback();
                    MostrarMensagem("Erro ao criar conta. Tente novamente.");
                }
            }
        }

        // =========================
        // MÉTODOS AUXILIARES
        // =========================

        private bool EmailValido(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private string GerarHash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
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
