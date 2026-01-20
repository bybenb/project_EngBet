using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace Casa_de_Apostas
{
    public partial class MasterPagePrincipal : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // ADMIN
            if (Session["AdminId"] != null)
            {
                lblUsuario.Text = "Admin";
                lblSaldo.Visible = false;
                saldoBox.Visible = false;
                btnLogout.Visible = true;
                phAdminLink.Visible = true;
            }
            // APOSTADOR
            else if (Session["ApostadorId"] != null)
            {
                lblUsuario.Text = Session["Nome"].ToString();
                lblSaldo.Text = string.Format("{0:N2}", Session["Saldo"]);
                lblSaldo.Visible = true;
                saldoBox.Visible = true;
                btnLogout.Visible = true;
                phAdminLink.Visible = false;
            }
            // VISITANTE
            else
            {
                lblUsuario.Text = "Visitante";
                lblSaldo.Text = "0.00";
                lblSaldo.Visible = true;
                saldoBox.Visible = true;
                btnLogout.Visible = false;
                phAdminLink.Visible = false;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }


//  ================  Creators  ==================
//   Hernani Cabuço
//   Beny Reis 
//   Nazaré Santana
//   Julio Peliganga
//   Jolinda Cabando
//   Aldo Bruno
//   Etelvina Simião
//   Edsureny Dumbo


}