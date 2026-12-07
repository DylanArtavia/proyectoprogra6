using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using System.Globalization;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_paquetes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Cargar los datos iniciales solamente cuando se abre la página
            if (!IsPostBack)
            {
                CargarServicios();
                CargarCategorias();

                // Si existe una sesión, colocar el usuario automáticamente
                if (Session["Usuario"] != null)
                {
                    txtUsuario.Text = Session["Usuario"].ToString();
                }
            }
        }

        // Método para cargar los servicios disponibles desde la base de datos
        private void CargarServicios()
        {
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar los servicios registrados en la tabla tarifas
                string consulta = "SELECT Id, nombre FROM tarifas";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                cn.Open();

                // Cargar los resultados en la lista desplegable
                ddlServicio.DataSource = cmd.ExecuteReader();
                ddlServicio.DataTextField = "nombre";
                ddlServicio.DataValueField = "Id";
                ddlServicio.DataBind();
            }

            // Agregar una opción inicial para que el usuario seleccione un servicio
            ddlServicio.Items.Insert(0, "Seleccione un servicio");
        }

        // Método para cargar las categorías disponibles desde la base de datos
        private void CargarCategorias()
        {
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar las categorías registradas
                string consulta = "SELECT Id, nombre FROM categorias";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                cn.Open();

                // Cargar los resultados en la lista desplegable
                ddlCategoria.DataSource = cmd.ExecuteReader();
                ddlCategoria.DataTextField = "nombre";
                ddlCategoria.DataValueField = "Id";
                ddlCategoria.DataBind();
            }

            // Agregar una opción inicial para seleccionar una categoría
            ddlCategoria.Items.Insert(0, "Seleccione una categoría");
        }

        // Evento que se ejecuta cuando el usuario presiona el botón de registrar
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            decimal peso;
            decimal valor;

            // Obtener el número de tracking ingresado
            string tracking = txtTracking.Text.Trim();

            // Validar que los campos estén completos y que los valores sean correctos
            if (txtUsuario.Text.Trim() == "" ||
                txtCorreo.Text.Trim() == "" ||
                txtTelefono.Text.Trim() == "" ||
                txtDescripcion.Text.Trim() == "" ||
                tracking == "" ||
                ddlServicio.SelectedIndex == 0 ||
                ddlCategoria.SelectedIndex == 0 ||
                !decimal.TryParse(txtPeso.Text, out peso) ||
                !decimal.TryParse(txtValor.Text, out valor) ||
                peso < 1 || peso > 100 ||
                valor < 1 || valor > 10000)
            {
                lblMensaje.Text = "Complete los campos correctamente.";
                return;
            }

            // Obtener la conexión configurada para la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Comprobar si el Tracking ya existe
                string consultaTracking = "SELECT COUNT(*) FROM paquetes WHERE Tracking = @Tracking";

                SqlCommand cmdTracking = new SqlCommand(consultaTracking, cn);
                cmdTracking.Parameters.AddWithValue("@Tracking", tracking);

                // Obtener la cantidad de paquetes que tienen ese número de tracking
                int existe = Convert.ToInt32(cmdTracking.ExecuteScalar());

                if (existe > 0)
                {
                    lblMensaje.Text = "Este número de Tracking ya está registrado. Ingrese uno diferente.";
                    return;
                }

                // Recuperar tarifa del servicio seleccionado
                string consultaTarifa = "SELECT Costo FROM tarifas WHERE Id = @Id";

                SqlCommand cmdTarifa = new SqlCommand(consultaTarifa, cn);
                cmdTarifa.Parameters.AddWithValue("@Id", ddlServicio.SelectedValue);

                // Obtener el costo correspondiente al servicio seleccionado
                decimal tarifa = Convert.ToDecimal(cmdTarifa.ExecuteScalar());

                // Recuperar porcentaje de la categoría seleccionada
                string consultaCategoria = "SELECT Porcentaje FROM categorias WHERE Id = @Id";

                SqlCommand cmdCategoria = new SqlCommand(consultaCategoria, cn);
                cmdCategoria.Parameters.AddWithValue("@Id", ddlCategoria.SelectedValue);

                // Obtener el porcentaje de impuestos de la categoría
                decimal porcentaje = Convert.ToDecimal(cmdCategoria.ExecuteScalar());

                // Consumir el Web Service para realizar los cálculos
                wsLocalCalculos.ws_calculos servicio = new wsLocalCalculos.ws_calculos();

                // Calcular el costo del flete según el peso y la tarifa
                decimal flete = servicio.CalcularFlete(peso, tarifa);

                // Calcular los impuestos según el valor y el porcentaje de la categoría
                decimal impuestos = servicio.CalcularImpuestos(valor, porcentaje);

                // Obtener el total sumando el flete y los impuestos
                decimal total = servicio.CalcularTotal(flete, impuestos);

                // Guardar el paquete y los cálculos en la base de datos
                string consulta = @"INSERT INTO paquetes
                (Servicio, Categoria, Usuario, Correo, Telefono, Fecha,
                Descripcion, Tracking, Peso, Valor, Tarifa, Impuestos,
                Flete, Total, Estado)
                VALUES
                (@Servicio, @Categoria, @Usuario, @Correo, @Telefono,
                @Fecha, @Descripcion, @Tracking, @Peso, @Valor, @Tarifa,
                @Impuestos, @Flete, @Total, @Estado)";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar los datos del paquete mediante parámetros
                cmd.Parameters.AddWithValue("@Servicio", ddlServicio.SelectedValue);
                cmd.Parameters.AddWithValue("@Categoria", ddlCategoria.SelectedValue);
                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text);
                cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@Fecha", DateTime.Today);
                cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text);
                cmd.Parameters.AddWithValue("@Tracking", tracking);
                cmd.Parameters.AddWithValue("@Peso", peso);
                cmd.Parameters.AddWithValue("@Valor", valor);
                cmd.Parameters.AddWithValue("@Tarifa", tarifa);
                cmd.Parameters.AddWithValue("@Impuestos", impuestos);
                cmd.Parameters.AddWithValue("@Flete", flete);
                cmd.Parameters.AddWithValue("@Total", total);
                cmd.Parameters.AddWithValue("@Estado", "Registrado");

                // Ejecutar la consulta para registrar el paquete
                cmd.ExecuteNonQuery();

                // Crear cookie para mostrar el resumen del paquete
                HttpCookie cookie = new HttpCookie("ResumenPaquete");

                // Guardar los datos del paquete en la cookie
                cookie["Tracking"] = HttpUtility.UrlEncode(tracking);
                cookie["Usuario"] = HttpUtility.UrlEncode(txtUsuario.Text);
                cookie["Descripcion"] = HttpUtility.UrlEncode(txtDescripcion.Text);
                cookie["Servicio"] = HttpUtility.UrlEncode(ddlServicio.SelectedItem.Text);
                cookie["Categoria"] = HttpUtility.UrlEncode(ddlCategoria.SelectedItem.Text);
                cookie["Correo"] = HttpUtility.UrlEncode(txtCorreo.Text);
                cookie["Telefono"] = HttpUtility.UrlEncode(txtTelefono.Text);

                // Guardar la fecha y los montos del paquete con dos decimales
                cookie["Fecha"] = DateTime.Today.ToString("dd/MM/yyyy");
                cookie["Peso"] = peso.ToString("N2");
                cookie["Valor"] = valor.ToString("N2");
                cookie["Tarifa"] = tarifa.ToString("N2");
                cookie["Flete"] = flete.ToString("N2");
                cookie["Impuestos"] = impuestos.ToString("N2");
                cookie["Total"] = total.ToString("N2");

                // Guardar el estado inicial del paquete
                cookie["Estado"] = "Registrado";

                // La cookie dura 10 minutos
                cookie.Expires = DateTime.Now.AddMinutes(10);
                cookie.Path = "/";
                cookie.HttpOnly = true;
                cookie.Secure = Request.IsSecureConnection;

                // Agregar la cookie a la respuesta del servidor
                Response.Cookies.Add(cookie);

                // Abrir automáticamente la página de resumen
                Response.Redirect("frm_resumen.aspx", false);
                Context.ApplicationInstance.CompleteRequest();

                return;


            }
        }
    }
}
