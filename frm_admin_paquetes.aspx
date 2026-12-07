
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_admin_paquetes.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_admin_paquetes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Administración de paquetes</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .auto-style1 {
            background-color: #EAF2F8;
            padding: 15px;
            margin: 20px auto 20px 60px;
            border-radius: 8px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Administración de paquetes</h2>

            <div class="informacion">

                <h3>Buscar paquete</h3>

                <p class="texto">Número de tracking:</p>
                <asp:TextBox ID="txtTracking" runat="server"></asp:TextBox>

                <asp:Button ID="btnBuscar" runat="server" Text="Buscar"
                    CssClass="boton" OnClick="btnBuscar_Click" />

                <br /><br />

                <h3>Información del paquete</h3>

                <p class="texto">Servicio:</p>
                <asp:DropDownList ID="ddlServicio" runat="server"></asp:DropDownList>

                <p class="texto">Categoría:</p>
                <asp:DropDownList ID="ddlCategoria" runat="server"></asp:DropDownList>

                <p class="texto">Usuario:</p>
                <asp:TextBox ID="txtUsuario" runat="server"></asp:TextBox>

                <p class="texto">Correo:</p>
                <asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox>

                <p class="texto">Teléfono:</p>
                <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>

                <p class="texto">Fecha:</p>
                <asp:TextBox ID="txtFecha" runat="server" TextMode="Date"></asp:TextBox>

                <p class="texto">Descripción:</p>
                <asp:TextBox ID="txtDescripcion" runat="server"
                    TextMode="MultiLine" Rows="3"></asp:TextBox>

                <p class="texto">Peso:</p>
                <asp:TextBox ID="txtPeso" runat="server"></asp:TextBox>

                <p class="texto">Valor del artículo:</p>
                <asp:TextBox ID="txtValor" runat="server"></asp:TextBox>

                <p class="texto">Estado:</p>
                <asp:DropDownList ID="ddlEstado" runat="server">
                    <asp:ListItem Text="Registrado" Value="Registrado"></asp:ListItem>
                    <asp:ListItem Text="Recibido Bodega" Value="Recibido Bodega"></asp:ListItem>
                    <asp:ListItem Text="En Tránsito CR" Value="En Tránsito CR"></asp:ListItem>
                    <asp:ListItem Text="Recibido CR" Value="Recibido CR"></asp:ListItem>
                    <asp:ListItem Text="Para entrega" Value="Para entrega"></asp:ListItem>
                    <asp:ListItem Text="Entregado" Value="Entregado"></asp:ListItem>
                </asp:DropDownList>

                <p class="texto">
                    La tarifa depende del servicio seleccionado.
                    Los impuestos dependen de la categoría.
                    Los montos se recalculan al actualizar.
                </p>
                <p class="texto">
                    <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txtTelefono" ErrorMessage="Formato inválido " ForeColor="Red" ValidationExpression="^\d{4}-\d{4}$">Formato de telefono inválido (2204-2200)</asp:RegularExpressionValidator>
                </p>
                <p class="texto">
                    <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtCorreo" ErrorMessage="Correo inválido" ForeColor="Red" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$">Correo inválido  (.........@gmail.com)</asp:RegularExpressionValidator>
                </p>

                <br />

                <asp:Button ID="btnActualizar" runat="server" Text="Modificar paquete" CssClass="boton" OnClick="btnActualizar_Click1" />
                
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar paquete" CssClass="boton" OnClick="btnEliminar_Click" />

                <br /><br />

                <asp:Label ID="lblMensaje" runat="server"></asp:Label>

            </div>

            <h2 class="subtitulo">Paquetes registrados</h2>

            <asp:GridView ID="gvPaquetes" runat="server"
                AutoGenerateColumns="true"
                CssClass="auto-style1" Height="146px" Width="1181px">
            </asp:GridView>

            <p><a href="frm_Menu.aspx">Volver al menú</a></p>

        </div>

    </form>
</body>
</html>
