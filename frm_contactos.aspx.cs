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
    public partial class frm_contactos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Evento que se ejecuta al presionar el botón para enviar el mensaje
        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            // Verificar que todos los campos tengan información
            if (txtNombre.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" ||
                txtTelefono.Text.Trim() == "" ||
                txtMensaje.Text.Trim() == "")
            {
                lblMensaje.Text = "Complete todos los campos.";
                return;
            }

            // Obtener la conexión configurada para la base de datos
            string conexion = ConfigurationManager.ConnectionStrings["casillero"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                // Consulta para guardar el mensaje y los datos de contacto
                string consulta = @"INSERT INTO mensajes
                (mensaje, Fecha, Email, Nombre, Telefono)
                VALUES
                (@Mensaje, @Fecha, @Email, @Nombre, @Telefono)";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                // Enviar los datos de los campos mediante parámetros
                cmd.Parameters.AddWithValue("@Mensaje", txtMensaje.Text);
                cmd.Parameters.AddWithValue("@Fecha", DateTime.Today);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);

                // Abrir la conexión y ejecutar la consulta para guardar el mensaje
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            // Mostrar un mensaje de confirmación y limpiar los campos
            lblMensaje.Text = "Tu mensaje fue enviado correctamente.";

            txtNombre.Text = "";
            txtEmail.Text = "";
            txtTelefono.Text = "";
            txtMensaje.Text = "";
        }
    }
}
