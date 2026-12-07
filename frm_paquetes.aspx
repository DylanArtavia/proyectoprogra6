<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_paquetes.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_paquetes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registro de paquetes</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .auto-style2 {
            color: #FF0000;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Registro de paquetes</h2>

            <div class="informacion">

                <p class="texto">Usuario:</p>
                <asp:TextBox ID="txtUsuario" runat="server"></asp:TextBox>

                <p class="texto">Correo:</p>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox>

                &nbsp;&nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtCorreo" ErrorMessage="Correo inválido" ForeColor="Red" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$">Correo inválido  (.........@gmail.com)</asp:RegularExpressionValidator>
                <p class="texto">Teléfono:</p>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>

                &nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="revTelefono0" runat="server" ControlToValidate="txtTelefono" ErrorMessage="Formato inválido " ForeColor="Red" ValidationExpression="^\d{4}-\d{4}$">Formato de telefono inválido (2204-2200)</asp:RegularExpressionValidator>

                <p class="texto">Servicio:</p>
                &nbsp;
                <asp:DropDownList ID="ddlServicio" runat="server"></asp:DropDownList>

                <p class="texto">Categoría:</p>
&nbsp;
                <asp:DropDownList ID="ddlCategoria" runat="server"></asp:DropDownList>

                <p class="texto">Descripción:</p>
                &nbsp;
                <asp:TextBox ID="txtDescripcion" runat="server"
                    TextMode="MultiLine" Rows="3"></asp:TextBox>

                <p class="texto">Número de tracking:</p>
                &nbsp;
                <asp:TextBox ID="txtTracking" runat="server"></asp:TextBox>

                <p class="texto">Peso (kg) (1-100):</p>
                &nbsp;
                <asp:TextBox ID="txtPeso" runat="server"></asp:TextBox>

                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtPeso" CssClass="auto-style2" ErrorMessage="*" MaximumValue="100" Type="Double"></asp:RangeValidator>

                <p class="texto">Valor del paquete (1-10000):</p>
                &nbsp;
                <asp:TextBox ID="txtValor" runat="server"></asp:TextBox>

                <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="txtValor" CssClass="auto-style2" ErrorMessage="*" MaximumValue="10000" MinimumValue="1" Type="Double"></asp:RangeValidator>

                <br /><br />

                &nbsp;<asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="boton" OnClick="btnRegistrar_Click" />

                <br /><br />

                <asp:Label ID="lblMensaje" runat="server"></asp:Label>

            </div>

            <p><a href="FRM_Menu.aspx">Volver al menú</a></p>

        </div>

    </form>
</body>
</html>