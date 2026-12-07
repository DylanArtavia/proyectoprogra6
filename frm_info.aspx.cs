using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_info : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        // Evento del botón para redirigir a la página de menú
        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            Response.Redirect("frm_menu.aspx");
        }
    }
}