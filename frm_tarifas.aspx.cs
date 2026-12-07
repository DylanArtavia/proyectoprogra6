
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_tarifas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar que el usuario que ingresó sea administrador
            if (Session["Tipo"] == null || Session["Tipo"].ToString() != "2")
            {
                Response.Redirect("frm_login.aspx");
                return;
            }

            // Cargar las tarifas solamente la primera vez que se abre la página
            if (!IsPostBack)
            {
                CargarTarifas();
            }
        }

        // Método para consultar y mostrar las tarifas registradas
        private void CargarTarifas()
        {
            // Obtener la conexión configurada para la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar todas las tarifas registradas
                string consulta = "SELECT * FROM tarifas";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, cn);

                // Guardar los resultados de la consulta en una tabla
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                // Mostrar las tarifas en el GridView
                gvTarifas.DataSource = tabla;
                gvTarifas.DataBind();
            }
        }

        // Evento para registrar una nueva tarifa
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal costo;

            // Validar que el nombre no esté vacío y que el costo esté entre 5 y 100
            if (txtNombre.Text.Trim() == "" ||
                !decimal.TryParse(txtCosto.Text, out costo) ||
                costo < 5 || costo > 100)
            {
                lblMensaje.Text = "Ingrese un nombre y un costo entre 5 y 100.";
                return;
            }

            // Obtener la conexión con la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Insertar la nueva tarifa en la tabla
                string consulta = "INSERT INTO tarifas (nombre, Costo) VALUES (@Nombre, @Costo)";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar el nombre y el costo mediante parámetros
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Costo", costo);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            // Mostrar un mensaje de confirmación y limpiar los campos
            lblMensaje.Text = "Tarifa registrada correctamente.";

            txtNombre.Text = "";
            txtCosto.Text = "";

            // Actualizar la lista de tarifas
            CargarTarifas();
        }

        // Evento para activar la edición de una tarifa en el GridView
        protected void gvTarifas_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTarifas.EditIndex = e.NewEditIndex;

            CargarTarifas();
        }

        // Evento para cancelar la edición de una tarifa
        protected void gvTarifas_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTarifas.EditIndex = -1;

            CargarTarifas();
        }

        // Evento para guardar los cambios realizados en una tarifa
        protected void gvTarifas_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            // Obtener el ID de la tarifa que se está modificando
            int id = Convert.ToInt32(gvTarifas.DataKeys[e.RowIndex].Value);

            GridViewRow fila = gvTarifas.Rows[e.RowIndex];

            // Obtener los campos donde se escriben los nuevos datos
            TextBox txtEditarNombre = (TextBox)fila.FindControl("txtEditarNombre");
            TextBox txtEditarCosto = (TextBox)fila.FindControl("txtEditarCosto");

            decimal costo;

            // Validar el nombre y el costo antes de guardar los cambios
            if (txtEditarNombre.Text.Trim() == "" ||
                !decimal.TryParse(txtEditarCosto.Text, out costo) ||
                costo < 5 || costo > 100)
            {
                lblMensaje.Text = "Ingrese un nombre y un costo entre 5 y 100.";
                e.Cancel = true;
                return;
            }

            // Obtener la conexión con la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Actualizar el nombre y el costo de la tarifa seleccionada
                string consulta = "UPDATE tarifas SET nombre = @Nombre, Costo = @Costo WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar los nuevos valores mediante parámetros
                cmd.Parameters.AddWithValue("@Nombre", txtEditarNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Costo", costo);
                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            // Salir del modo de edición y mostrar el resultado
            gvTarifas.EditIndex = -1;

            lblMensaje.Text = "Tarifa modificada correctamente.";

            CargarTarifas();
        }

        // Evento para eliminar una tarifa del GridView
        protected void gvTarifas_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Obtener el ID de la tarifa que se desea eliminar
            int id = Convert.ToInt32(gvTarifas.DataKeys[e.RowIndex].Value);

            // Obtener la conexión con la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Eliminar la tarifa seleccionada por medio de su ID
                string consulta = "DELETE FROM tarifas WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(consulta, cn);
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();

                    lblMensaje.Text = "Tarifa eliminada correctamente.";
                }
                catch (SqlException)
                {
                    // Mostrar un mensaje si la tarifa está relacionada con algún paquete
                    lblMensaje.Text = "No se puede eliminar esta tarifa porque está siendo utilizada por un paquete.";
                }
            }

            // Actualizar la lista después de intentar eliminar
            CargarTarifas();
        }

        // Evento que se ejecuta cuando cambia la fila seleccionada del GridView
        protected void gvTarifas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
