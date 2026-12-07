
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_admin_paquetes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar que el usuario sea administrador
            if (Session["Tipo"] == null || Session["Tipo"].ToString() != "2")
            {
                Response.Redirect("frm_login.aspx");
                return;
            }

            // Estas funciones se ejecutan solamente cuando se abre la página por primera vez
            if (!IsPostBack)
            {
                CargarServicios();
                CargarCategorias();
                CargarPaquetes();
            }
        }

        // Cargar los servicios disponibles desde la tabla de tarifas
        private void CargarServicios()
        {
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar el identificador y nombre de cada servicio
                string consulta = "SELECT Id, Nombre FROM tarifas";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, cn);

                // Guardar los resultados de la consulta en una tabla
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                // Mostrar los servicios en la lista desplegable
                ddlServicio.DataSource = tabla;
                ddlServicio.DataTextField = "Nombre";
                ddlServicio.DataValueField = "Id";
                ddlServicio.DataBind();
            }
        }

        // Cargar las categorías disponibles desde la base de datos
        private void CargarCategorias()
        {
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar el identificador y nombre de las categorías
                string consulta = "SELECT Id, Nombre FROM categorias";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, cn);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                // Mostrar las categorías en la lista desplegable
                ddlCategoria.DataSource = tabla;
                ddlCategoria.DataTextField = "Nombre";
                ddlCategoria.DataValueField = "Id";
                ddlCategoria.DataBind();
            }
        }

        // Mostrar todos los paquetes que se encuentran registrados
        private void CargarPaquetes()
        {
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Obtener todos los registros de la tabla paquetes
                string consulta = "SELECT * FROM paquetes";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, cn);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                // Enviar los datos a la tabla que aparece en la página
                gvPaquetes.DataSource = tabla;
                gvPaquetes.DataBind();
            }
        }

        // Buscar un paquete utilizando su número de tracking
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            // Comprobar que se haya escrito un número de tracking
            if (txtTracking.Text.Trim() == "")
            {
                lblMensaje.Text = "Ingrese un número de tracking.";
                return;
            }

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Buscar el paquete que tenga el tracking ingresado
                string consulta = "SELECT * FROM paquetes WHERE Tracking = @Tracking";

                SqlCommand cmd = new SqlCommand(consulta, cn);
                cmd.Parameters.AddWithValue("@Tracking", txtTracking.Text.Trim());

                cn.Open();

                SqlDataReader lector = cmd.ExecuteReader();

                // Comprobar si se encontró el paquete
                if (lector.Read())
                {
                    // Guardar el ID del paquete encontrado para utilizarlo al modificar o eliminar
                    ViewState["IdPaquete"] = lector["Id"].ToString();

                    // Mostrar los datos encontrados en los controles de la página
                    ddlServicio.SelectedValue = lector["Servicio"].ToString();
                    ddlCategoria.SelectedValue = lector["Categoria"].ToString();

                    txtUsuario.Text = lector["Usuario"].ToString().Trim();
                    txtCorreo.Text = lector["Correo"].ToString().Trim();
                    txtTelefono.Text = lector["Telefono"].ToString().Trim();

                    // Convertir la fecha al formato que necesita el campo de fecha
                    txtFecha.Text = Convert.ToDateTime(lector["Fecha"]).ToString("yyyy-MM-dd");

                    txtDescripcion.Text = lector["Descripcion"].ToString();
                    txtTracking.Text = lector["Tracking"].ToString().Trim();

                    txtPeso.Text = lector["Peso"].ToString();
                    txtValor.Text = lector["Valor"].ToString();

                    ddlEstado.SelectedValue = lector["Estado"].ToString();

                    lblMensaje.Text = "Paquete encontrado. Puede modificar sus datos.";

                }
                else
                {
                    // Si no existe el paquete, se limpia el identificador guardado
                    ViewState["IdPaquete"] = null;
                    lblMensaje.Text = "No se encontró el paquete.";
                }

                lector.Close();
            }
        }

        // Modificar la información de un paquete
        protected void btnActualizar_Click1(object sender, EventArgs e)
        {
            // Comprobar que primero se haya buscado un paquete
            if (ViewState["IdPaquete"] == null)
            {
                lblMensaje.Text = "Primero debe buscar un paquete.";
                return;
            }

            // Variables que se utilizan para validar los datos ingresados
            decimal peso;
            decimal valor;
            DateTime fecha;

            // Comprobar que los campos de texto no estén vacíos
            if (txtUsuario.Text.Trim() == "" ||
                txtCorreo.Text.Trim() == "" ||
                txtTelefono.Text.Trim() == "" ||
                txtTracking.Text.Trim() == "" ||
                txtDescripcion.Text.Trim() == "")
            {
                lblMensaje.Text = "Complete todos los campos.";
                return;
            }

            // Comprobar que el peso sea un número válido y mayor que cero
            if (!decimal.TryParse(txtPeso.Text, out peso) || peso <= 0)
            {
                lblMensaje.Text = "Ingrese un peso válido.";
                return;
            }

            // Comprobar que el valor del artículo sea válido
            if (!decimal.TryParse(txtValor.Text, out valor) || valor < 0)
            {
                lblMensaje.Text = "Ingrese un valor válido para el artículo.";
                return;
            }

            // Comprobar que la fecha ingresada sea correcta
            if (!DateTime.TryParse(txtFecha.Text, out fecha))
            {
                lblMensaje.Text = "Ingrese una fecha válida.";
                return;
            }

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            // Variables donde se guardan los valores de la tarifa y los impuestos
            decimal tarifa = 0;
            decimal porcentaje = 0;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Obtener el costo del servicio y el porcentaje de la categoría
                string consulta = @"SELECT tarifas.Costo, categorias.Porcentaje
                                    FROM tarifas, categorias
                                    WHERE tarifas.Id = @Servicio
                                    AND categorias.Id = @Categoria";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                cmd.Parameters.AddWithValue("@Servicio", ddlServicio.SelectedValue);
                cmd.Parameters.AddWithValue("@Categoria", ddlCategoria.SelectedValue);

                SqlDataReader lector = cmd.ExecuteReader();

                // Guardar los valores encontrados en sus respectivas variables
                if (lector.Read())
                {
                    tarifa = Convert.ToDecimal(lector["Costo"]);
                    porcentaje = Convert.ToDecimal(lector["Porcentaje"]);
                }
                else
                {
                    lector.Close();
                    lblMensaje.Text = "No se encontró el servicio o la categoría.";
                    return;
                }

                lector.Close();

                // Comprobar que el tracking no pertenezca a otro paquete
                string consultaTracking = @"SELECT COUNT(*) FROM paquetes
                                            WHERE Tracking = @Tracking
                                            AND Id <> @Id";

                SqlCommand cmdTracking = new SqlCommand(consultaTracking, cn);

                cmdTracking.Parameters.AddWithValue("@Tracking", txtTracking.Text.Trim());
                cmdTracking.Parameters.AddWithValue("@Id", ViewState["IdPaquete"]);

                // Contar si otro paquete ya utiliza ese mismo tracking
                int existe = Convert.ToInt32(cmdTracking.ExecuteScalar());

                if (existe > 0)
                {
                    lblMensaje.Text = "Ese número de tracking ya pertenece a otro paquete.";
                    return;
                }
            }

            // Calcular nuevamente los montos mediante el Web Service
            wsLocalCalculos.ws_calculos servicio = new wsLocalCalculos.ws_calculos();

            // Calcular el flete, los impuestos y el total del paquete
            decimal flete = servicio.CalcularFlete(peso, tarifa);
            decimal impuestos = servicio.CalcularImpuestos(valor, porcentaje);
            decimal total = servicio.CalcularTotal(flete, impuestos);

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Actualizar todos los datos del paquete seleccionado
                string consulta = @"UPDATE paquetes SET
                                    Servicio = @Servicio,
                                    Categoria = @Categoria,
                                    Usuario = @Usuario,
                                    Correo = @Correo,
                                    Telefono = @Telefono,
                                    Fecha = @Fecha,
                                    Descripcion = @Descripcion,
                                    Tracking = @Tracking,
                                    Peso = @Peso,
                                    Valor = @Valor,
                                    Tarifa = @Tarifa,
                                    Impuestos = @Impuestos,
                                    Flete = @Flete,
                                    Total = @Total,
                                    Estado = @Estado
                                    WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar los nuevos valores a la consulta de actualización
                cmd.Parameters.AddWithValue("@Servicio", ddlServicio.SelectedValue);
                cmd.Parameters.AddWithValue("@Categoria", ddlCategoria.SelectedValue);
                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());
                cmd.Parameters.AddWithValue("@Tracking", txtTracking.Text.Trim());
                cmd.Parameters.AddWithValue("@Peso", peso);
                cmd.Parameters.AddWithValue("@Valor", valor);
                cmd.Parameters.AddWithValue("@Tarifa", tarifa);
                cmd.Parameters.AddWithValue("@Impuestos", impuestos);
                cmd.Parameters.AddWithValue("@Flete", flete);
                cmd.Parameters.AddWithValue("@Total", total);
                cmd.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);
                cmd.Parameters.AddWithValue("@Id", ViewState["IdPaquete"]);

                cn.Open();

                // Ejecutar la actualización en la base de datos
                int resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                {
                    lblMensaje.Text = "Paquete modificado correctamente. Los montos fueron recalculados.";

                    // Actualizar la tabla para mostrar los cambios realizados
                    CargarPaquetes();
                }
                else
                {
                    lblMensaje.Text = "No se pudo modificar el paquete.";
                }
            }
        }

        // Eliminar un paquete seleccionado
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            // Comprobar que primero se haya buscado el paquete que se desea eliminar
            if (ViewState["IdPaquete"] == null)
            {
                lblMensaje.Text = "Primero debe buscar el paquete que desea eliminar.";
                return;
            }

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Eliminar de la tabla el paquete que tenga el ID seleccionado
                string consulta = "DELETE FROM paquetes WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                cmd.Parameters.AddWithValue("@Id", ViewState["IdPaquete"]);

                cn.Open();

                try
                {
                    // Ejecutar la eliminación del paquete
                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        lblMensaje.Text = "Paquete eliminado correctamente.";

                        // Limpiar el ID y los campos después de eliminar el paquete
                        ViewState["IdPaquete"] = null;

                        txtTracking.Text = "";
                        txtUsuario.Text = "";
                        txtCorreo.Text = "";
                        txtTelefono.Text = "";
                        txtFecha.Text = "";
                        txtDescripcion.Text = "";
                        txtPeso.Text = "";
                        txtValor.Text = "";

                        // Actualizar la tabla para mostrar los paquetes restantes
                        CargarPaquetes();
                    }
                    else
                    {
                        lblMensaje.Text = "No se encontró el paquete.";
                    }
                }
                catch (SqlException)
                {
                    // Mostrar un mensaje si la base de datos no permite eliminar el paquete
                    lblMensaje.Text = "No se puede eliminar el paquete porque tiene información relacionada.";
                }
            }
        }
    }
}
