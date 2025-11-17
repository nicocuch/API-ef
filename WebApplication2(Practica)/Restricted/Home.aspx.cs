using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2_Practica_.Restricted
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            //En el caso que la palabra ingresada en el textbox sea "casa", entonces
            //el label debe mostrar "Cursada virtual". De lo contrario debe mostrar
            //"Cursada presencial".
            if (txtPalabra.Text == "casa")
            {
                lblResultado.Text = "Cursada virtual";
            }
            else
            {
                lblResultado.Text = "Cursada presencial";
            }
        }
    }
}