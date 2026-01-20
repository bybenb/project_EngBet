using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Casa_de_Apostas
{
    public partial class MinhasApostas : Page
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
                CarregarApostas();
            }
        }

        private void CarregarApostas()
        {
            int apostadorId = (int)Session["ApostadorId"];
            string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"
                    SELECT 
                        C.Nome AS Campeonato,
                        J.EquipaCasa + ' x ' + J.EquipaFora AS Jogo,
                        A.Escolha,
                        A.Odd,
                        A.Valor,
                        A.PossivelGanho,
                        A.Estado,
                        A.DataAposta
                    FROM Apostas A
                    INNER JOIN Jogos J ON A.JogoId = J.JogoId
                    INNER JOIN Campeonatos C ON J.CampeonatoId = C.CampeonatoId
                    WHERE A.ApostadorId = @ApostadorId
                    ORDER BY A.DataAposta DESC";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ApostadorId", apostadorId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvApostas.DataSource = dt;
                gvApostas.DataBind();

                if (dt.Rows.Count == 0)
                {
                    lblMensagem.Text = "Você ainda não fez nenhuma aposta.";
                    lblMensagem.CssClass = "alert alert-info";
                }
                else
                {
                    lblMensagem.Text = "";
                }
            }
        }

        // Evento para colorir linhas conforme estado
        protected void gvApostas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string estado = DataBinder.Eval(e.Row.DataItem, "Estado").ToString();

                switch (estado)
                {
                    case "Aberta":
                        e.Row.CssClass = "table-warning";
                        break;
                    case "Ganha":
                        e.Row.CssClass = "table-success";
                        break;
                    case "Perdida":
                        e.Row.CssClass = "table-danger";
                        break;
                }
            }
        }
    }
}
