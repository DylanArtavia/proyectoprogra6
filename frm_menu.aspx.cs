
using System;
using System.Web.UI;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_menu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar si el usuario inició sesión
            if (Session["Tipo"] == null)
            {
                Response.Redirect("frm_login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Mostrar el nombre del usuario que inició sesión
                lblNombre.Text = Session["Nombre"].ToString();

                // Verificar el tipo de usuario
                if (Session["Tipo"].ToString() == "2")
                {
                    // Mostrar las opciones de administración para los administradores
                    lblTipo.Text = "Administrador";
                    pnlAdministracion.Visible = true;
                }
                else
                {
                    // Ocultar las opciones de administración para los clientes
                    lblTipo.Text = "Cliente";
                    pnlAdministracion.Visible = false;
                }
            }
        }

        // Evento que se ejecuta cuando el usuario presiona cerrar sesión
        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            // Limpiar y finalizar la sesión del usuario
            Session.Clear();
            Session.Abandon();

            // Regresar a la página de inicio de sesión
            Response.Redirect("frm_login.aspx");
        }
    }
}
