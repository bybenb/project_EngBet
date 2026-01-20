using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Casa_de_Apostas
{
    public partial class Login : Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {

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
                string sql = @"SELECT A.ApostadorId, A.Nome, C.Saldo
                               FROM Apostadores A
                               INNER JOIN Carteiras C ON A.ApostadorId = C.ApostadorId
                               WHERE A.Email = @Email 
                               AND A.SenhaHash = @Senha 
                               AND A.EstadoConta = 'Ativa'";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Senha", senhaHash);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    // SESSION
                    Session["ApostadorId"] = dr["ApostadorId"];
                    Session["Nome"] = dr["Nome"].ToString();
                    Session["Saldo"] = dr["Saldo"].ToString();

                    Response.Redirect("Index.aspx");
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
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "alert",
                $"alert('{msg}');",
                true
            );
        }

    }
}