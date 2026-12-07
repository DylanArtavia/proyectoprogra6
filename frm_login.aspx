<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_login.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Iniciar sesión</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Iniciar sesión</h2>

            <div class="informacion">

                <p class="texto">Usuario:</p>
                <asp:TextBox ID="txtUsuario" runat="server"></asp:TextBox>

                <p class="texto">Contraseña:</p>
                <asp:TextBox ID="txtClave" runat="server" TextMode="Password"></asp:TextBox>

                <br /><br />

                <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="boton" OnClick="btnIngresar_Click" />

                <br /><br />

                <asp:Label ID="lblMensaje" runat="server"></asp:Label>

            </div>

            <p><a href="frm_info.aspx">Volver al inicio</a> </p>

        </div>

    </form>
</body>
</html>