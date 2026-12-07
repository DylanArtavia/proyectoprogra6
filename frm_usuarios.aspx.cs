
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_usuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar que el usuario que ingresó tenga permisos de administrador.
            if (Session["Tipo"] == null || Session["Tipo"].ToString() != "2")
            {
                Response.Redirect("frm_login.aspx");
                return;
            }

            // Cargar los usuarios solamente cuando se abre la página por primera vez.
            if (!IsPostBack)
            {
                CargarUsuarios();
            }
        }

        // Método encargado de consultar y mostrar los usuarios registrados.
        private void CargarUsuarios()
        {
            // Obtener la cadena de conexión a la base de datos.
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar los datos de los usuarios, sin mostrar sus contraseñas.
                string consulta = "SELECT Id, Usuario, Nombre, Email, Tipo FROM usuarios";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, cn);

                // Guardar los resultados de la consulta en una tabla.
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                // Enviar los datos al GridView para mostrarlos en pantalla.
                gvUsuarios.DataSource = tabla;
                gvUsuarios.DataBind();
            }
        }

        // Evento que registra un nuevo usuario en la base de datos.
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Comprobar que ninguno de los campos obligatorios esté vacío.
            if (txtUsuario.Text.Trim() == "" ||
                txtNombre.Text.Trim() == "" ||
                txtClave.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "")
            {
                lblMensaje.Text = "Complete todos los campos.";
                return;
            }

            // Comprobar que el correo cumpla con la validación del formulario.
            if (!revCorreo.IsValid)
            {
                lblMensaje.Text = "Ingrese un correo electrónico válido.";
                return;
            }

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consulta para guardar los datos del nuevo usuario.
                string consulta = @"INSERT INTO usuarios
                (Usuario, Nombre, Clave, Email, Tipo)
                VALUES
                (@Usuario, @Nombre, @Clave, @Email, @Tipo)";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Asignar los valores de los controles a los parámetros de la consulta.
                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Clave", txtClave.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Tipo", ddlTipo.SelectedValue);

                // Abrir la conexión y ejecutar el registro.
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            // Mostrar un mensaje de confirmación y limpiar los campos.
            lblMensaje.Text = "Usuario registrado correctamente.";

            txtUsuario.Text = "";
            txtNombre.Text = "";
            txtClave.Text = "";
            txtEmail.Text = "";

            // Actualizar la lista para mostrar el nuevo usuario.
            CargarUsuarios();
        }

        // Activar el modo de edición en la fila seleccionada.
        protected void gvUsuarios_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvUsuarios.EditIndex = e.NewEditIndex;

            CargarUsuarios();
        }

        // Cancelar la edición y regresar el GridView a su estado normal.
        protected void gvUsuarios_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvUsuarios.EditIndex = -1;

            CargarUsuarios();
        }

        // Evento encargado de guardar los cambios realizados a un usuario.
        protected void gvUsuarios_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            // Obtener el identificador del usuario que se está modificando.
            int id = Convert.ToInt32(gvUsuarios.DataKeys[e.RowIndex].Value);

            // Obtener la fila que se encuentra en modo de edición.
            GridViewRow fila = gvUsuarios.Rows[e.RowIndex];

            // Recuperar los controles que contienen los nuevos datos.
            TextBox txtEditarUsuario = (TextBox)fila.FindControl("txtEditarUsuario");
            TextBox txtEditarNombre = (TextBox)fila.FindControl("txtEditarNombre");
            TextBox txtEditarEmail = (TextBox)fila.FindControl("txtEditarEmail");
            DropDownList ddlEditarTipo = (DropDownList)fila.FindControl("ddlEditarTipo");

            // Verificar que los campos necesarios tengan información.
            if (txtEditarUsuario.Text.Trim() == "" ||
                txtEditarNombre.Text.Trim() == "" ||
                txtEditarEmail.Text.Trim() == "")
            {
                lblMensaje.Text = "Complete todos los campos.";
                e.Cancel = true;
                return;
            }

            // Validar el formato del correo electrónico
            string correo = txtEditarEmail.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(correo,
                @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
            {
                lblMensaje.Text = "Ingrese un correo electrónico válido.";
                e.Cancel = true;
                return;
            }

            // Obtener el nombre del usuario que inició sesión.
            string usuarioActual = Session["Usuario"].ToString();

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Consultar el usuario que se está modificando
                string consulta = "SELECT Usuario, Tipo FROM usuarios WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(consulta, cn);
                cmd.Parameters.AddWithValue("@Id", id);

                SqlDataReader lector = cmd.ExecuteReader();

                // Comprobar que el usuario seleccionado exista.
                if (!lector.Read())
                {
                    lector.Close();
                    lblMensaje.Text = "No se encontró el usuario.";
                    e.Cancel = true;
                    return;
                }

                // Guardar los datos anteriores del usuario antes de modificarlo.
                string usuarioAnterior = lector["Usuario"].ToString().Trim();
                int tipoAnterior = Convert.ToInt32(lector["Tipo"]);

                lector.Close();

                // Evitar cambiar el nombre de usuario de la sesión actual
                // sin actualizar la sesión
                if (usuarioAnterior == usuarioActual &&
                    txtEditarUsuario.Text.Trim() != usuarioActual)
                {
                    lblMensaje.Text = "No puedes cambiar tu propio nombre de usuario desde aquí.";
                    e.Cancel = true;
                    return;
                }

                // Evitar que el administrador se quite su propio rol
                if (usuarioAnterior == usuarioActual &&
                    ddlEditarTipo.SelectedValue != "2")
                {
                    lblMensaje.Text = "No puedes cambiar tu propia cuenta a cliente.";
                    e.Cancel = true;
                    return;
                }

                // Evitar cambiar el último administrador a cliente
                if (tipoAnterior == 2 && ddlEditarTipo.SelectedValue == "1")
                {
                    // Consultar cuántos administradores existen actualmente.
                    string consultaAdmin = "SELECT COUNT(*) FROM usuarios WHERE Tipo = 2";

                    SqlCommand cmdAdmin = new SqlCommand(consultaAdmin, cn);

                    int cantidad = Convert.ToInt32(cmdAdmin.ExecuteScalar());

                    // Impedir el cambio si solamente queda un administrador.
                    if (cantidad <= 1)
                    {
                        lblMensaje.Text = "No puedes cambiar el último administrador a cliente.";
                        e.Cancel = true;
                        return;
                    }
                }

                // Actualizar los datos del usuario en la base de datos.
                string actualizar = @"UPDATE usuarios
                SET Usuario = @Usuario,
                    Nombre = @Nombre,
                    Email = @Email,
                    Tipo = @Tipo
                WHERE Id = @Id";

                SqlCommand cmdActualizar = new SqlCommand(actualizar, cn);

                // Enviar los nuevos valores a la consulta de actualización.
                cmdActualizar.Parameters.AddWithValue("@Usuario", txtEditarUsuario.Text.Trim());
                cmdActualizar.Parameters.AddWithValue("@Nombre", txtEditarNombre.Text.Trim());
                cmdActualizar.Parameters.AddWithValue("@Email", correo);
                cmdActualizar.Parameters.AddWithValue("@Tipo", ddlEditarTipo.SelectedValue);
                cmdActualizar.Parameters.AddWithValue("@Id", id);

                cmdActualizar.ExecuteNonQuery();
            }

            // Finalizar el modo de edición y mostrar el resultado.
            gvUsuarios.EditIndex = -1;

            lblMensaje.Text = "Usuario modificado correctamente.";

            // Actualizar la lista con los datos modificados.
            CargarUsuarios();
        }

        // Evento encargado de eliminar un usuario seleccionado.
        protected void gvUsuarios_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Obtener el identificador del usuario que se desea eliminar.
            int id = Convert.ToInt32(gvUsuarios.DataKeys[e.RowIndex].Value);

            // Obtener el nombre del usuario que inició sesión.
            string usuarioActual = Session["Usuario"].ToString();

            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Consultar los datos del usuario seleccionado
                string consulta = "SELECT Usuario, Tipo FROM usuarios WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(consulta, cn);
                cmd.Parameters.AddWithValue("@Id", id);

                SqlDataReader lector = cmd.ExecuteReader();

                // Comprobar que el usuario seleccionado exista.
                if (!lector.Read())
                {
                    lector.Close();
                    lblMensaje.Text = "No se encontró el usuario.";
                    CargarUsuarios();
                    return;
                }

                // Obtener el nombre y el tipo de cuenta del usuario.
                string usuarioEliminar = lector["Usuario"].ToString().Trim();
                int tipo = Convert.ToInt32(lector["Tipo"]);

                lector.Close();

                // Evitar que el administrador elimine su propia cuenta
                if (usuarioEliminar == usuarioActual)
                {
                    lblMensaje.Text = "No puedes eliminar tu propia cuenta.";
                    CargarUsuarios();
                    return;
                }

                // Evitar eliminar al último administrador
                if (tipo == 2)
                {
                    // Consultar cuántos administradores hay registrados.
                    string consultaAdmin = "SELECT COUNT(*) FROM usuarios WHERE Tipo = 2";

                    SqlCommand cmdAdmin = new SqlCommand(consultaAdmin, cn);

                    int cantidad = Convert.ToInt32(cmdAdmin.ExecuteScalar());

                    // Impedir la eliminación si solamente queda un administrador.
                    if (cantidad <= 1)
                    {
                        lblMensaje.Text = "No puedes eliminar el último administrador.";
                        CargarUsuarios();
                        return;
                    }
                }

                // Eliminar el usuario
                string eliminar = "DELETE FROM usuarios WHERE Id = @Id";

                SqlCommand cmdEliminar = new SqlCommand(eliminar, cn);
                cmdEliminar.Parameters.AddWithValue("@Id", id);

                try
                {
                    // Ejecutar la eliminación del usuario.
                    cmdEliminar.ExecuteNonQuery();

                    lblMensaje.Text = "Usuario eliminado correctamente.";
                }
                catch (SqlException)
                {
                    // Mostrar un mensaje si el usuario tiene paquetes relacionados.
                    lblMensaje.Text = "No se puede eliminar este usuario porque tiene paquetes registrados.";
                }
            }

            // Actualizar el GridView después del intento de eliminación.
            CargarUsuarios();
        }
    }
}
