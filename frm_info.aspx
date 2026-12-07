<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_info.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_info" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Casillero Express - Información</title>

    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />

</head>
<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>

            <h2 class="subtitulo">Tu casillero internacional</h2>

            <p class="texto">
                Somos una empresa dedicada a facilitar tus compras por internet,
                ofreciendo servicios de recepción y transporte de paquetes
                desde diferentes partes del mundo.
            </p>

            <h2 class="subtitulo">Conoce nuestro sistema</h2>



            <iframe class="video" 
                src="https://www.youtube.com/embed/IhYOjv_jDkw?si=z5LGGSqHTM8iSj9w"
                title="Presentación de Casillero Express" 
                frameborder="0" 
                allow="accelerometer; autoplay; clipboard-write; encrypted-media;
                gyroscope; picture-in-picture; web-share" 
                referrerpolicy="strict-origin-when-cross-origin" 
                allowfullscreen>

            </iframe>

            <div class="informacion">

                <p class="texto">
                    <strong>Empresa:</strong> Casillero Express
                </p>

                <p class="texto">
                    <strong>Versión:</strong> 1.0
                </p>

                <p class="texto">
                    <strong>Desarrollador:</strong> Dylan Alberto Artavia Lara
                </p>

                 <p class="texto">
                    <strong>Profesor:</strong> Lic. Maynor Barboza A. 
                </p>

            </div>

            <asp:Button ID="btnIngresar" runat="server"
                Text="Ingresar al sistema"
                CssClass="boton"
                OnClick="btnIngresar_Click" />

            <p class="pie">
                Casillero Express - Todos los derechos reservados.
            </p>

        </div>

    </form>

</body>
</html>