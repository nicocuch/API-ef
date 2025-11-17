using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entities;

namespace WebApplication2_Practica_.Restricted
{
    public partial class Alumnos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarGrilla();
            }
        }
        public void CargarGrilla()
        {
            gvAlumnos.DataSource = Entities.Listas.ListAlumnos;
            gvAlumnos.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            phNew.Visible = true;
        }

        public void LimpiarCamposNew()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtSurName.Text = "";
            txtDni.Text = "";
            txtComision.Text = "";
        }

        protected void lnkbttCloseModalNew_Click(object sender, EventArgs e)
        {
            phNew.Visible = false;
        }

        protected void lnkbttCancel_Click(object sender, EventArgs e)
        {
            phNew.Visible = false;
        }

        protected void lnkbtttAcceptNew_Click(object sender, EventArgs e)
        {
            Entities.Alumno miAlumno = new Entities.Alumno();
            miAlumno.Id = Convert.ToInt32(txtId.Text);
            miAlumno.Name = txtName.Text;
            miAlumno.Surname = txtSurName.Text;
            miAlumno.Dni = Convert.ToInt32(txtDni.Text);
            miAlumno.Comision = Convert.ToInt32(txtComision.Text);

            Entities.Listas.ListAlumnos.Add(miAlumno);
            CargarGrilla();
            phNew.Visible = false;
            LimpiarCamposNew();
        }

        protected void lnkbttCloseModalNew_Click1(object sender, EventArgs e)
        {

        }

        protected void lnkbttCancel_Click1(object sender, EventArgs e)
        {

        }

        protected void lnkbtttAcceptNew_Click1(object sender, EventArgs e)
        {

        }
    }
}