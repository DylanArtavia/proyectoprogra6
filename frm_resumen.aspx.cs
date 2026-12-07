using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_resumen : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Cargar el resumen solamente la primera vez que se abre la página
            if (!IsPostBack)
            {
                // Comprobar si existe la cookie del resumen
                HttpCookie cookie = Request.Cookies["ResumenPaquete"];

                if (cookie != null)
                {
                    // Recuperar los datos guardados en la cookie
                    txtTracking.Text = HttpUtility.UrlDecode(cookie["Tracking"]);

                    // Mostrar la información general del paquete
                    lblDescripcion.Text = HttpUtility.UrlDecode(cookie["Descripcion"]);
                    lblUsuario.Text = HttpUtility.UrlDecode(cookie["Usuario"]);
                    lblServicio.Text = HttpUtility.UrlDecode(cookie["Servicio"]);
                    lblCategoria.Text = HttpUtility.UrlDecode(cookie["Categoria"]);

                    // Mostrar el peso, el valor y el estado del paquete
                    lblPeso.Text = cookie["Peso"] + " kg";
                    lblValor.Text = cookie["Valor"];
                    lblEstado.Text = cookie["Estado"];

                    // Mostrar los montos correspondientes al paquete
                    lblTarifa.Text = cookie["Tarifa"];
                    lblFlete.Text = cookie["Flete"];
                    lblImpuestos.Text = cookie["Impuestos"];
                    lblTotal.Text = cookie["Total"];

                    // Informar que el resumen se cargó mediante la cookie
                    lblMensaje.Text = "Paquete registrado correctamente. Resumen generado mediante cookies.";
                }
            }
        }

        // Evento que se ejecuta cuando el usuario presiona el botón de buscar
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            // Obtener la conexión configurada para la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar los datos del paquete junto con el nombre del servicio y la categoría
                string consulta = @"SELECT p.*, t.nombre AS NombreServicio,
                c.nombre AS NombreCategoria
                FROM paquetes p
                INNER JOIN tarifas t ON p.Servicio = t.Id
                INNER JOIN categorias c ON p.Categoria = c.Id
                WHERE p.Tracking = @Tracking";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar el número de tracking ingresado para realizar la búsqueda
                cmd.Parameters.AddWithValue("@Tracking", txtTracking.Text.Trim());

                // Abrir la conexión y ejecutar la consulta
                cn.Open();

                SqlDataReader lector = cmd.ExecuteReader();

                // Comprobar si se encontró un paquete con ese número de tracking
                if (lector.Read())
                {
                    // Mostrar la información general del paquete encontrado
                    lblDescripcion.Text = lector["Descripcion"].ToString();
                    lblUsuario.Text = lector["Usuario"].ToString();
                    lblServicio.Text = lector["NombreServicio"].ToString();
                    lblCategoria.Text = lector["NombreCategoria"].ToString();
                    lblPeso.Text = lector["Peso"].ToString() + " kg";
                    lblValor.Text = lector["Valor"].ToString();
                    lblEstado.Text = lector["Estado"].ToString();

                    // Mostrar los costos y los cálculos guardados en la base de datos
                    lblTarifa.Text = lector["Tarifa"].ToString();
                    lblFlete.Text = lector["Flete"].ToString();
                    lblImpuestos.Text = lector["Impuestos"].ToString();
                    lblTotal.Text = lector["Total"].ToString();

                    // Informar que el paquete fue encontrado
                    lblMensaje.Text = "Paquete encontrado correctamente.";
                }
                else
                {
                    // Mostrar un mensaje cuando no existe un paquete con ese tracking
                    lblMensaje.Text = "No se encontró ningún paquete con ese tracking.";
                }

                // Cerrar el lector después de terminar de consultar los datos
                lector.Close();
            }
        }
    }
}
