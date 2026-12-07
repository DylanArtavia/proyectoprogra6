
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_tarifas.aspx.cs" Inherits="Proyecto_final_Dylan_Artavia.frm_tarifas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Administrar tarifas</title>
    <link href="CSS/Estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <h1 class="titulo">CASILLERO EXPRESS</h1>
            <h2 class="subtitulo">Administración de tarifas</h2>

            <div class="informacion">

                <p class="texto">Nombre del servicio:</p>
                <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>

                <p class="texto">Costo por kilogramo (5-100):</p>
                <asp:TextBox ID="txtCosto" runat="server"></asp:TextBox>

                <br /><br />

                <asp:Button ID="btnGuardar" runat="server"
                    Text="Guardar"
                    CssClass="boton"
                    OnClick="btnGuardar_Click" />

                <br /><br />

                <asp:Label ID="lblMensaje" runat="server"></asp:Label>

            </div>

            <h2 class="subtitulo">Tarifas registradas</h2>

            <asp:GridView ID="gvTarifas" runat="server"
                AutoGenerateColumns="False"
                CssClass="informacion"
                DataKeyNames="Id"
                OnRowEditing="gvTarifas_RowEditing"
                OnRowCancelingEdit="gvTarifas_RowCancelingEdit"
                OnRowUpdating="gvTarifas_RowUpdating"
                OnRowDeleting="gvTarifas_RowDeleting" OnSelectedIndexChanged="gvTarifas_SelectedIndexChanged">

                <Columns>

                    <asp:BoundField DataField="Id"
                        HeaderText="ID"
                        ReadOnly="True" />

                    <asp:TemplateField HeaderText="Servicio">
                        <ItemTemplate>
                            <%# Eval("nombre") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditarNombre" runat="server"
                                Text='<%# Bind("nombre") %>'>
                            </asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Costo por kilogramo">
                        <ItemTemplate>
                            <%# Eval("Costo") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditarCosto" runat="server"
                                Text='<%# Bind("Costo") %>'>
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
