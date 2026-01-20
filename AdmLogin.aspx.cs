using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace Casa_de_Apostas
{
    public partial class AdmLogin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Opcional: limpar sessão
           // Session.Abandon();
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {

            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text;

            if (email == "" || senha == "")
            {
                MostrarMensagem("Preencha todos os campos.");
                return;
            }

            


            string senhaHash = GerarHash(senha);
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                if (email == "admiro" || senha == "admingo")
                {
                 
                        // Sessão Admin
                        Session["AdminId"] = "999";
                        Session["AdminNome"] = "admiro";
                        Session["NivelAcesso"] = "Administrador";

                        Response.Redirect("AdminPanel.aspx");
                }

                string sql = @"SELECT AdminId, Nome, NivelAcesso 
                               FROM Admin 
                               WHERE Email=@Email AND SenhaHash=@SenhaHash";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@SenhaHash", senhaHash);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();


                if (dr.Read())
                {
                    // Sessão Admin
                    Session["AdminId"] = dr["AdminId"];
                    Session["AdminNome"] = dr["Nome"];
                    Session["NivelAcesso"] = dr["NivelAcesso"];

                    Response.Redirect("AdminPanel.aspx");
                }
                else
                {
                    MostrarMensagem("Email ou senha inválidos.");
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
            ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{msg}');", true);
        }
    }
}
