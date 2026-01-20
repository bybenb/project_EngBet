using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Casa_de_Apostas
{
    public partial class AdminEncerrarJogo : Page
    {
        string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
                Response.Redirect("AdmLogin.aspx");

            if (!IsPostBack)
                CarregarJogos();
        }

        private void CarregarJogos()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"SELECT JogoId,
                    EquipaCasa + ' x ' + EquipaFora AS Jogo
                    FROM Jogos WHERE Estado='Aberto'";

                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlJogos.DataSource = dt;
                ddlJogos.DataTextField = "Jogo";
                ddlJogos.DataValueField = "JogoId";
                ddlJogos.DataBind();
            }
        }

        protected void btnEncerrar_Click(object sender, EventArgs e)
        {
            int jogoId = Convert.ToInt32(ddlJogos.SelectedValue);
            string resultado = ddlResultado.SelectedValue;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // 1️⃣ Atualiza jogo
                SqlCommand jogoCmd = new SqlCommand(@"
                    UPDATE Jogos SET
                    Estado='Resolvido',
                    Resultado=@R
                    WHERE JogoId=@J", con);

                jogoCmd.Parameters.AddWithValue("@R", resultado);
                jogoCmd.Parameters.AddWithValue("@J", jogoId);
                jogoCmd.ExecuteNonQuery();

                // 2️⃣ Atualizar apostas
                SqlCommand apostaCmd = new SqlCommand(@"
                    UPDATE Apostas
                    SET Estado = 
                        CASE WHEN Escolha=@R THEN 'Ganha' ELSE 'Perdida' END
                    WHERE JogoId=@J", con);

                apostaCmd.Parameters.AddWithValue("@R", resultado);
                apostaCmd.Parameters.AddWithValue("@J", jogoId);
                apostaCmd.ExecuteNonQuery();

                // 3️⃣ PAGAR GANHADORES
                SqlCommand pagarCmd = new SqlCommand(@"
                    UPDATE C
                    SET C.Saldo = C.Saldo + A.PossivelGanho
                    FROM Carteiras C
                    INNER JOIN Apostas A ON A.ApostadorId = C.ApostadorId
                    WHERE A.JogoId=@J AND A.Estado='Ganha'", con);

                pagarCmd.Parameters.AddWithValue("@J", jogoId);
                pagarCmd.ExecuteNonQuery();

                // 4️⃣ Atualizar Bilhetes
                SqlCommand bilheteCmd = new SqlCommand(@"
                    UPDATE Bilhetes
                    SET Estado =
                        CASE
                            WHEN EXISTS (
                                SELECT 1 FROM Apostas
                                WHERE BilheteId=Bilhetes.BilheteId
                                AND Estado='Perdida'
                            ) THEN 'Perdida'
                            ELSE 'Ganha'
                        END
                    WHERE BilheteId IN (
                        SELECT DISTINCT BilheteId FROM Apostas WHERE JogoId=@J
                    )", con);

                bilheteCmd.Parameters.AddWithValue("@J", jogoId);
                bilheteCmd.ExecuteNonQuery();
            }

            lblMsg.Text = "✔ Jogo encerrado e apostas pagas!";
            lblMsg.CssClass = "alert alert-success mt-2";
        }
    }
}
