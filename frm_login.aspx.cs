using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Proyecto_final_Dylan_Artavia
{
    public partial class frm_login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Evento que se ejecuta cuando el usuario presiona el botón de ingresar
        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            // Obtener el usuario y la contraseña escritos en los campos
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            // Verificar que ambos campos tengan información
            if (usuario == "" || clave == "")
            {
                lblMensaje.Text = "Ingrese su usuario y contraseña.";
                return;
            }

            // Obtener la conexión configurada para la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consultar si existe un usuario con esos datos en la base de datos
                string consulta = "SELECT Usuario, Nombre, Tipo FROM usuarios WHERE Usuario = @Usuario AND Clave = @Clave";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar el usuario y la contraseña mediante parámetros
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Clave", clave);

                // Abrir la conexión y ejecutar la consulta
                cn.Open();

                SqlDataReader lector = cmd.ExecuteReader();

                // Comprobar si se encontró un usuario con los datos ingresados
                if (lector.Read())
                {
                    // Guardar los datos del usuario en las variables de sesión
                    Session["Usuario"] = lector["Usuario"].ToString();
                    Session["Nombre"] = lector["Nombre"].ToString();
                    Session["Tipo"] = lector["Tipo"].ToString();

                    lector.Close();

                    // Redirigir al usuario al menú principal
                    Response.Redirect("FRM_Menu.aspx");
                }
                else
                {
                    // Mostrar un mensaje si los datos no coinciden
                    lector.Close();
                    lblMensaje.Text = "Usuario o contraseña incorrectos.";
                }
            }
        }
    }
}
