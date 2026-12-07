<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_servicios.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_servicios" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Nuestros servicios</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Nuestros servicios</h2>

            <div class="informacion">

                <h2 class="subtitulo">Envíos desde Estados Unidos</h2>

                <p class="texto">
                    Recibimos tus compras en nuestras bodegas de Estados Unidos
                    y las transportamos hasta Costa Rica.
                </p>

                <h2 class="subtitulo">Envíos desde China</h2>

                <p class="texto">
                    Facilitamos el transporte de tus compras realizadas en tiendas
                    internacionales de China.
                </p>

                <h2 class="subtitulo">Transporte aéreo</h2>

                <p class="texto">
                    Servicio de transporte rápido para paquetes que necesitan
                    llegar a Costa Rica en menor tiempo.
                </p>

                <h2 class="subtitulo">Transporte marítimo</h2>

                <p class="texto">
                    Alternativa económica para transportar paquetes y mercancías
                    de mayor volumen.
                </p>

            </div>

            <h2 class="subtitulo">Tarifas disponibles</h2>

            <asp:GridView ID="gvServicios" runat="server"
                AutoGenerateColumns="true"
                CssClass="informacion">
            </asp:GridView>

            <p><a href="FRM_Menu.aspx">Volver al menú</a></p>

            <p class="pie">Casillero Express - Todos los derechos reservados.</p>

        </div>

    </form>
</body>
</html>