using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_servicios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Cargar los servicios solamente la primera vez que se abre la página
            if (!IsPostBack)
            {
                CargarServicios();
            }
        }

        // Método para consultar y mostrar los servicios disponibles
        private void CargarServicios()
        {
            // Obtener la conexión configurada para la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar el nombre de cada servicio y su costo por kilogramo
                string consulta = "SELECT nombre AS Servicio, Costo AS 'Costo por kilogramo' FROM tarifas";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, cn);

                // Guardar los resultados de la consulta en una tabla
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                // Mostrar los servicios y sus costos en el GridView
                gvServicios.DataSource = tabla;
                gvServicios.DataBind();
            }
        }
    }
}
