
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_categorias : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar que el usuario que ingresó sea administrador
            if (Session["Tipo"] == null || Session["Tipo"].ToString() != "2")
            {
                Response.Redirect("frm_login.aspx");
                return;
            }

            // Cargar las categorías solamente la primera vez que se abre la página
            if (!IsPostBack)
            {
                CargarCategorias();
            }
        }

        // Método para obtener las categorías guardadas en la base de datos
        private void CargarCategorias()
        {
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar todas las categorías registradas
                string consulta = "SELECT * FROM categorias";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, cn);

                // Guardar los resultados de la consulta en una tabla
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                // Mostrar las categorías en el GridView
                gvCategorias.DataSource = tabla;
                gvCategorias.DataBind();
            }
        }

        // Evento para registrar una nueva categoría
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal porcentaje;

            // Validar que el nombre no esté vacío y que el porcentaje esté entre 0 y 100
            if (txtNombre.Text.Trim() == "" ||
                !decimal.TryParse(txtPorcentaje.Text, out porcentaje) ||
                porcentaje < 0 || porcentaje > 100)
            {
                lblMensaje.Text = "Ingrese un nombre y un porcentaje entre 0 y 100.";
                return;
            }

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Insertar la nueva categoría en la base de datos
                string consulta = "INSERT INTO categorias (nombre, Porcentaje) VALUES (@Nombre, @Porcentaje)";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar los valores ingresados mediante parámetros
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Porcentaje", porcentaje);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            // Mostrar un mensaje y limpiar los campos después de guardar
            lblMensaje.Text = "Categoría registrada correctamente.";

            txtNombre.Text = "";
            txtPorcentaje.Text = "";

            // Actualizar la lista de categorías
            CargarCategorias();
        }

        // Evento para activar la edición de una categoría en el GridView
        protected void gvCategorias_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCategorias.EditIndex = e.NewEditIndex;

            CargarCategorias();
        }

        // Evento para cancelar la edición de una categoría
        protected void gvCategorias_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCategorias.EditIndex = -1;

            CargarCategorias();
        }

        // Evento para guardar los cambios realizados en una categoría
        protected void gvCategorias_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            // Obtener el ID de la categoría que se está modificando
            int id = Convert.ToInt32(gvCategorias.DataKeys[e.RowIndex].Value);

            GridViewRow fila = gvCategorias.Rows[e.RowIndex];

            // Obtener los controles donde se escriben los nuevos datos
            TextBox txtEditarNombre = (TextBox)fila.FindControl("txtEditarNombre");
            TextBox txtEditarPorcentaje = (TextBox)fila.FindControl("txtEditarPorcentaje");

            decimal porcentaje;

            // Validar los datos antes de actualizar la categoría
            if (txtEditarNombre.Text.Trim() == "" ||
                !decimal.TryParse(txtEditarPorcentaje.Text, out porcentaje) ||
                porcentaje < 0 || porcentaje > 100)
            {
                lblMensaje.Text = "Ingrese un nombre y un porcentaje entre 0 y 100.";
                e.Cancel = true;
                return;
            }

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Actualizar el nombre y el porcentaje de la categoría seleccionada
                string consulta = "UPDATE categorias SET nombre = @Nombre, Porcentaje = @Porcentaje WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar los nuevos valores a la consulta
                cmd.Parameters.AddWithValue("@Nombre", txtEditarNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Porcentaje", porcentaje);
                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            // Salir del modo de edición y mostrar el resultado
            gvCategorias.EditIndex = -1;

            lblMensaje.Text = "Categoría modificada correctamente.";

            CargarCategorias();
        }

        // Evento para eliminar una categoría del GridView
        protected void gvCategorias_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Obtener el ID de la categoría que se desea eliminar
            int id = Convert.ToInt32(gvCategorias.DataKeys[e.RowIndex].Value);

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Eliminar la categoría seleccionada por medio de su ID
                string consulta = "DELETE FROM categorias WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(consulta, cn);
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();

                    lblMensaje.Text = "Categoría eliminada correctamente.";
                }
                catch (SqlException)
                {
                    // Mostrar un mensaje si la categoría está relacionada con algún paquete
                    lblMensaje.Text = "No se puede eliminar esta categoría porque está siendo utilizada por un paquete.";
                }
            }

            // Actualizar la lista después de intentar eliminar
            CargarCategorias();
        }
    }
}
