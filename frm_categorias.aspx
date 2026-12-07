
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_categorias.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_categorias" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Administrar categorías</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Administración de categorías</h2>

            <div class="informacion">

                <p class="texto">Nombre de la categoría:</p>
                <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>

                <p class="texto">Porcentaje de impuestos:</p>
                <asp:TextBox ID="txtPorcentaje" runat="server"></asp:TextBox>

                <br /><br />

                <asp:Button ID="btnGuardar" runat="server"
                    Text="Guardar"
                    CssClass="boton"
                    OnClick="btnGuardar_Click" />

                <br /><br />

                <asp:Label ID="lblMensaje" runat="server"></asp:Label>

            </div>

            <h2 class="subtitulo">Categorías registradas</h2>

            <asp:GridView ID="gvCategorias" runat="server"
                AutoGenerateColumns="False"
                CssClass="informacion"
                DataKeyNames="Id"
                OnRowEditing="gvCategorias_RowEditing"
                OnRowCancelingEdit="gvCategorias_RowCancelingEdit"
                OnRowUpdating="gvCategorias_RowUpdating"
                OnRowDeleting="gvCategorias_RowDeleting">

                <Columns>

                    <asp:BoundField DataField="Id"
                        HeaderText="ID"
                        ReadOnly="True" />

                    <asp:TemplateField HeaderText="Categoría">
                        <ItemTemplate>
                            <%# Eval("nombre") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditarNombre" runat="server"
                                Text='<%# Bind("nombre") %>'>
                            </asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Impuestos (%)">
                        <ItemTemplate>
                            <%# Eval("Porcentaje") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditarPorcentaje" runat="server"
                                Text='<%# Bind("Porcentaje") %>'>
                            </asp:TextBox>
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
