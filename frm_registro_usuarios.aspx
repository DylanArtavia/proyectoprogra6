<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_registro_usuarios.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_registro_usuarios" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 <title>Registro de usuarios</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .auto-style1 {
            color: #FF0000;
        }
        .auto-style2 {
            color: #FF0000;
            margin-left: 0px;
            margin-top: 23px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Crear cuenta</h2>

            <div class="informacion">

                <p class="texto">Nombre completo:</p>
                <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>

                <p class="texto">Nombre de usuario:</p>
                <asp:TextBox ID="txtUsuario" runat="server"></asp:TextBox>

                <p class="texto">Correo electrónico:</p>
                &nbsp;&nbsp;
                <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>

                <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtEmail" ErrorMessage="Correo inválido  (.........@gmail.com)" ForeColor="Red" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$">*</asp:RegularExpressionValidator>
                <br />

                <p class="texto">confirme correo electrónico:</p>
                &nbsp;&nbsp;
                <asp:TextBox ID="txtEmail2" runat="server"></asp:TextBox>

                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtEmail" ControlToValidate="txtEmail2" CssClass="auto-style1" ErrorMessage="correos no conciden.">*</asp:CompareValidator>
                <br />

                <p class="texto">Contraseña:</p>
                &nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtClave" runat="server"
                    TextMode="Password"></asp:TextBox>

                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtClave" CssClass="auto-style1" ErrorMessage="Fomato incorrecto (5 digitos)." ValidationExpression="^\d{5}$">*</asp:RegularExpressionValidator>

                <p class="texto">Confirmar contraseña:</p>
                &nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtConfirmarClave" runat="server"
                    TextMode="Password"></asp:TextBox>

                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txtClave" ControlToValidate="txtConfirmarClave" CssClass="auto-style1" ErrorMessage="Contraseña incorrecta.">*</asp:CompareValidator>

                <br />
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="auto-style2" Width="416px" />
                <br />
                <br />

                <asp:Button ID="btnRegistrar" runat="server" Text="Registrarme" CssClass="boton" OnClick="btnRegistrar_Click" />

                <br /><br />

                <asp:Label ID="lblMensaje" runat="server"></asp:Label>

            </div>

            <p><a href="FRM_Login.aspx">Ya tengo una cuenta</a></p>
            <p><a href="FRM_Menu.aspx">Volver al menú</a></p>

        </div>

    </form>
</body>
</html>