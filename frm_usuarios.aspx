
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_usuarios.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_usuarios" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Administración de usuarios</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .auto-style1 {
            background-color: #EAF2F8;
            padding: 15px;
            margin: 20px auto;
            border-radius: 8px;
            width: 70%;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Administración de usuarios</h2>

            <div class="auto-style1">

                <p class="texto">Usuario:</p>
                <asp:TextBox ID="txtUsuario" runat="server"></asp:TextBox>

                <p class="texto">Nombre completo:</p>
                <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>

                <p class="texto">Contraseña:</p>
                <asp:TextBox ID="txtClave" runat="server" TextMode="Password"></asp:TextBox>

                <p class="texto">Correo electrónico:</p>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>

                <asp:RegularExpressionValidator ID="revCorreo" runat="server"
                    ControlToValidate="txtEmail"
                    ErrorMessage="Correo inválido"
                    ForeColor="Red"
                    ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$">
                </asp:RegularExpressionValidator>

                <p class="texto">Tipo de usuario:</p>
                <asp:DropDownList ID="ddlTipo" runat="server">
                    <asp:ListItem Text="Administrador" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Cliente" Value="1"></asp:ListItem>
                </asp:DropDownList>

                <br /><br />

                <asp:Button ID="btnGuardar" runat="server"
                    Text="Guardar"
                    CssClass="boton"
                    OnClick="btnGuardar_Click" />

                <br /><br />

                <asp:Label ID="lblMensaje" runat="server"></asp:Label>

            </div>

            <h2 class="subtitulo">Usuarios registrados</h2>

            <asp:GridView ID="gvUsuarios" runat="server"
                AutoGenerateColumns="False"
                CssClass="informacion"
                DataKeyNames="Id"
                OnRowEditing="gvUsuarios_RowEditing"
                OnRowCancelingEdit="gvUsuarios_RowCancelingEdit"
                OnRowUpdating="gvUsuarios_RowUpdating"
                OnRowDeleting="gvUsuarios_RowDeleting">

                <Columns>

                    <asp:BoundField DataField="Id"
                        HeaderText="ID"
                        ReadOnly="True" />

                    <asp:TemplateField HeaderText="Usuario">
                        <ItemTemplate>
                            <%# Eval("Usuario") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditarUsuario" runat="server"
                                Text='<%# Bind("Usuario") %>'>
                            </asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Nombre completo">
                        <ItemTemplate>
                            <%# Eval("Nombre") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditarNombre" runat="server"
                                Text='<%# Bind("Nombre") %>'>
                            </asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Correo electrónico">
                        <ItemTemplate>
                            <%# Eval("Email") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditarEmail" runat="server"
                                Text='<%# Bind("Email") %>'>
                            </asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Tipo de usuario">
                        <ItemTemplate>
                            <%# Convert.ToInt32(Eval("Tipo")) == 2 ? "Administrador" : "Cliente" %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditarTipo" runat="server"
                                SelectedValue='<%# Bind("Tipo") %>'>
                                <asp:ListItem Text="Administrador" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Cliente" Value="1"></asp:ListItem>
                            </asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField
                        ShowEditButton="True"
                        ShowDeleteButton="True"
                        EditText="Modificar"
                        UpdateText="Guardar"
                        CancelText="Cancelar"
                        DeleteText="Eliminar" />

                </Columns>

            </asp:GridView>

            <p><a href="frm_menu.aspx">Volver al menú</a></p>

        </div>

    </form>
</body>
</html>
