<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_contactos.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_contactos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 <title>Contacto</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .auto-style1 {
            color: #336699;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Contáctanos</h2>

            <div class="informacion">

                <p class="texto">Nombre completo:</p>
                <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>

                <p class="texto">Correo electrónico:</p>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>

                <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtEmail" ErrorMessage="Correo inválido" ForeColor="Red" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$">Correo inválido  (.........@gmail.com)</asp:RegularExpressionValidator>

                <p class="texto">Teléfono:</p>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>

                <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txtTelefono" ErrorMessage="Formato inválido " ForeColor="Red" ValidationExpression="^\d{4}-\d{4}$">Formato inválido (2204-2200)</asp:RegularExpressionValidator>

                <p class="texto">Mensaje:</p>
                <asp:TextBox ID="txtMensaje" runat="server"
                    TextMode="MultiLine" Rows="5"></asp:TextBox>

                <br /><br />

                <asp:Button ID="btnEnviar" runat="server" Text="Enviar" CssClass="boton" OnClick="btnEnviar_Click" />

                <br /><br />

                <br />

                <asp:Label ID="lblMensaje" runat="server" CssClass="auto-style1"></asp:Label>

                <br />
                <br />
                <br />
                <br />
                <br />

            </div>

            <p><a href="FRM_Menu.aspx">Volver al menú</a></p>

            <p class="pie">Casillero Express - Todos los derechos reservados.</p>

        </div>

    </form>
</body>
</html>