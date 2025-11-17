using Entities;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2_Practica_.Restricted
{
    public partial class Profesores : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarGrilla();
        }

        void CargarGrilla()
        {
            gvProfesores.DataSource = Listas.ListProfesores;
            gvProfesores.DataBind();
        }

        // NUEVO PROFESOR
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            phNew.Visible = true;
            lblError.Visible = false;
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            phNew.Visible = false;
            LimpiarCampos();
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            int id, dni, comision;

            if (!int.TryParse(txtId.Text, out id))
            {
                lblError.Text = "El campo ID debe ser un número válido.";
                lblError.Visible = true;
                return;
            }

            if (!int.TryParse(txtDni.Text, out dni))
            {
                lblError.Text = "El campo DNI debe ser un número válido.";
                lblError.Visible = true;
                return;
            }

            if (!int.TryParse(txtComision.Text, out comision))
            {
                lblError.Text = "El campo Comisión debe ser un número válido.";
                lblError.Visible = true;
                return;
            }

            Profesor p = new Profesor
            {
                Id = id,
                Name = txtName.Text,
                Surname = txtSurName.Text,
                Dni = dni,
                Comision = comision
            };

            Listas.ListProfesores.Add(p);

            CargarGrilla();
            phNew.Visible = false;
            LimpiarCampos();
        }

        void LimpiarCampos()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtSurName.Text = "";
            txtDni.Text = "";
            txtComision.Text = "";
        }


        // -------------------------------
        // ***** CRUD EN LA GRILLA *****
        // -------------------------------

        protected void gvProfesores_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvProfesores.EditIndex = e.NewEditIndex;
            CargarGrilla();
        }

        protected void gvProfesores_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvProfesores.EditIndex = -1;
            CargarGrilla();
        }

        protected void gvProfesores_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int index = e.RowIndex;

            GridViewRow row = gvProfesores.Rows[index];

            int id = Convert.ToInt32(((TextBox)row.Cells[1].Controls[0]).Text);
            string nombre = ((TextBox)row.Cells[2].Controls[0]).Text;
            string apellido = ((TextBox)row.Cells[3].Controls[0]).Text;
            int dni = Convert.ToInt32(((TextBox)row.Cells[4].Controls[0]).Text);
            int comision = Convert.ToInt32(((TextBox)row.Cells[5].Controls[0]).Text);

            Profesor p = Listas.ListProfesores[index];

            p.Id = id;
            p.Name = nombre;
            p.Surname = apellido;
            p.Dni = dni;
            p.Comision = comision;

            gvProfesores.EditIndex = -1;
            CargarGrilla();
        }

        protected void gvProfesores_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            Listas.ListProfesores.RemoveAt(e.RowIndex);
            CargarGrilla();
        }
    }
}
