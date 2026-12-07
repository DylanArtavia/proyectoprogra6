
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_registro_usuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Evento que se ejecuta cuando el usuario presiona el botón de registrar
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Verificar que todos los campos tengan información
            if (txtNombre.Text.Trim() == "" ||
                txtUsuario.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" ||
                txtClave.Text == "" ||
                txtConfirmarClave.Text == "")
            {
                lblMensaje.Text = "Complete todos los campos.";
                return;
            }

            // Comprobar que la contraseña y su confirmación sean iguales
            if (txtClave.Text != txtConfirmarClave.Text)
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            // Obtener la conexión configurada para la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Consultar si el nombre de usuario ya está registrado
                string verificar = "SELECT COUNT(*) FROM usuarios WHERE Usuario = @Usuario";

                SqlCommand cmdVerificar = new SqlCommand(verificar, cn);
                cmdVerificar.Parameters.AddWithValue("@Usuario", txtUsuario.Text);

                // Obtener la cantidad de usuarios que tienen ese mismo nombre
                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    lblMensaje.Text = "Ese nombre de usuario ya está registrado.";
                    return;
                }

                // Insertar los datos del nuevo usuario en la base de datos
                string consulta = @"INSERT INTO usuarios
                (Usuario, Nombre, Clave, Email, Tipo)
                VALUES
                (@Usuario, @Nombre, @Clave, @Email, @Tipo)";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar los datos del formulario mediante parámetros
                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Clave", txtClave.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);

                // Asignar el tipo 1 para registrar al usuario como cliente
                cmd.Parameters.AddWithValue("@Tipo", 1);

                // Ejecutar la consulta para guardar el nuevo usuario
                cmd.ExecuteNonQuery();
            }

            // Mostrar un mensaje de confirmación y limpiar los campos
            lblMensaje.Text = "Usuario registrado correctamente. Ya puedes iniciar sesión.";

            txtNombre.Text = "";
            txtUsuario.Text = "";
            txtEmail.Text = "";
            txtClave.Text = "";
            txtConfirmarClave.Text = "";
        }
    }
}
