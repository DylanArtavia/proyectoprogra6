<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_resumen.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_resumen" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Resumen</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Consulta resumen de paquetes</h2>

            <div class="informacion">

                <p class="texto">Número de tracking:</p>
                <asp:TextBox ID="txtTracking" runat="server"></asp:TextBox>

                <br /><br />

                <asp:Button ID="btnBuscar" runat="server" Height="53px" Text="Buscar" CssClass="boton" OnClick="btnBuscar_Click" />

                <br /><br />

                <asp:Label ID="lblMensaje" runat="server"></asp:Label>

                <hr />

                <h2 class="subtitulo">Información del paquete</h2>

                <p>Descripción: <asp:Label ID="lblDescripcion" runat="server"></asp:Label></p>
                <p>Usuario: <asp:Label ID="lblUsuario" runat="server"></asp:Label></p>
                <p>Servicio: <asp:Label ID="lblServicio" runat="server"></asp:Label></p>
                <p>Categoría: <asp:Label ID="lblCategoria" runat="server"></asp:Label></p>
                <p>Peso: <asp:Label ID="lblPeso" runat="server"></asp:Label></p>
                <p>Valor: <asp:Label ID="lblValor" runat="server"></asp:Label></p>
                <p>Estado: <asp:Label ID="lblEstado" runat="server"></asp:Label></p>

                <hr />

                <h2 class="subtitulo">Detalle de costos</h2>

                <p>Tarifa: <asp:Label ID="lblTarifa" runat="server"></asp:Label></p>
                <p>Flete: <asp:Label ID="lblFlete" runat="server"></asp:Label></p>
                <p>Impuestos: <asp:Label ID="lblImpuestos" runat="server"></asp:Label></p>

                <h2>Total: ₡<asp:Label ID="lblTotal" runat="server"></asp:Label></h2>

            </div>

            <p><a href="FRM_Menu.aspx">Volver al menú</a></p>

        </div>

    </form>
</body>
</html>