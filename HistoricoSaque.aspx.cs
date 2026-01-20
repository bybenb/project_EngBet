using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Casa_de_Apostas
{
    public partial class HistoricoSaque : System.Web.UI.Page
    {
        private string cs = ConfigurationManager.ConnectionStrings["BetDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ApostadorId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CarregarHistorico();
            }
        }

        private void CarregarHistorico()
        {
            int apostadorId = Convert.ToInt32(Session["ApostadorId"]);

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"
                    SELECT 
                        TC.Valor,
                        S.Metodo,
                        TC.Tipo AS Estado,
                        S.DataPedido,
                        S.DataProcessamento
                    FROM Saques S
                    INNER JOIN TransacoesCarteira TC 
                        ON S.TransacaoId = TC.TransacaoId
                    INNER JOIN Carteiras C
                        ON TC.CarteiraId = C.CarteiraId
                    WHERE C.ApostadorId = @ApostadorId
                    ORDER BY S.DataPedido DESC";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ApostadorId", apostadorId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                gvSaques.DataSource = dr;
                gvSaques.DataBind();
            }
        }
    }
}

