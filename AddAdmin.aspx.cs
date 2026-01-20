using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace Casa_de_Apostas
{
    public partial class AddAdmin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Proteção: só admin logado entra
          if (Session["AdminId"] == null)
            {
                Response.Redirect("AdmLogin.aspx");
            }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text;
            string nivel = ddlNivel.SelectedValue;

            if (nome == "" || email == "" || senha == "")
            {
                MostrarMensagem("Preencha todos os campos.");
                return;
            }

            string senhaHash = GerarHash(senha);
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"INSERT INTO Admin (Nome, Email, SenhaHash, NivelAcesso)
                               VALUES (@Nome, @Email, @SenhaHash, @Nivel)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@SenhaHash", senhaHash);
                cmd.Parameters.AddWithValue("@Nivel", nivel);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MostrarMensagem("Administrador criado com sucesso!");

                    txtNome.Text = "";
                    txtEmail.Text = "";
                    txtSenha.Text = "";
                }
                catch (SqlException ex)
                {
                    if (ex.Message.Contains("UNIQUE"))
                        MostrarMensagem("Este email já está registado.");
                    else
                        MostrarMensagem("Erro ao criar administrador.");
                }
            }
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
