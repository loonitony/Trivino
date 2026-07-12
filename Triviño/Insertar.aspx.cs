using System;

namespace Triviño
{
    public partial class Insertar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    Empleado emp = new Empleado();
                    emp.Rut = txtRut.Text.Trim();
                    emp.Nombre = txtNombre.Text.Trim();
                    emp.Apellido = txtApellido.Text.Trim();
                    emp.Sueldo = Convert.ToInt32(txtSueldo.Text);

                    if (emp.InsertarEmpleado())
                    {
                        lblMensaje.ForeColor = System.Drawing.Color.Green;
                        lblMensaje.Text = "Empleado guardado con éxito.";
                        LimpiarCampos();
                    }
                    else
                    {
                        lblMensaje.ForeColor = System.Drawing.Color.Red;
                        lblMensaje.Text = "No se pudo registrar el empleado.";
                    }
                }
                catch (Exception ex)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "Error: " + ex.Message;
                }
            }
        }

        private void LimpiarCampos()
        {
            txtRut.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtSueldo.Text = "";
        }
    }
}