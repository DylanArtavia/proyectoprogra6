
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_menu.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_menu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Menú Principal</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Menú principal</h2>

            <div class="informacion">
                <p class="texto">
                    Bienvenido,
                    <asp:Label ID="lblNombre" runat="server"></asp:Label>
                </p>

                <p class="texto">
                    Tipo de usuario:
                    <asp:Label ID="lblTipo" runat="server"></asp:Label>
                </p>

                <asp:Button ID="btnCerrarSesion" runat="server"
                    Text="Cerrar sesión"
                    CssClass="boton"
                    OnClick="btnCerrarSesion_Click" />
            </div>

            <h2 class="subtitulo">Opciones del sistema</h2>

            <p><a href="FRM_Info.aspx">Página principal</a></p>
            <p><a href="frm_informacion.aspx">Información</a></p>
            <p><a href="frm_servicios.aspx">Servicios</a></p>
            <p><a href="frm_contactos.aspx">Contacto</a></p>
            <p><a href="frm_paquetes.aspx">Registrar paquetes</a></p>
            <p><a href="frm_resumen.aspx">Resumen de paquetes</a></p>

            <asp:Panel ID="pnlAdministracion" runat="server">

                <h2 class="subtitulo">Administración</h2>

                <p><a href="frm_tarifas.aspx">Administrar tarifas</a></p>
                <p><a href="frm_categorias.aspx">Administrar categorías</a></p>
                <p><a href="frm_usuarios.aspx">Administrar usuarios</a></p>
                <p><a href="frm_admin_paquetes.aspx">Administrar paquetes</a></p>

            </asp:Panel>

            <p class="pie">Casillero Express - Todos los derechos reservados.</p>

        </div>

    </form>
</body>
</html>
