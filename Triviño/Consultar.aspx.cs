using System;
using System.Data;

namespace Triviño
{
    public partial class Consultar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarTabla("");
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarTabla(txtBuscarNombre.Text.Trim());
        }

        private void CargarTabla(string filtro)
        {
            Empleado emp = new Empleado();
            DataTable dt = emp.BuscarPorNombre(filtro);

            gvEmpleados.DataSource = dt;
            gvEmpleados.DataBind();

            if (dt.Rows.Count == 0)
            {
                lblInfo.Text = "No se encontraron registros.";
            }
            else
            {
                lblInfo.Text = "Resultados: " + dt.Rows.Count;
            }
        }
    }
}