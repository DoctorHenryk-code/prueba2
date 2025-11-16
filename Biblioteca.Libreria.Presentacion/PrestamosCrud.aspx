<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrestamosCrud.aspx.cs" Inherits="Biblioteca.Libreria.Presentacion.PrestamosCrud" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 57%;
        }
        .auto-style2 {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False" ShowFooter="True" DataKeyNames="id_prestamo" OnPageIndexChanging="GridView1_PageIndexChanging" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowCommand="GridView1_RowCommand" OnRowDeleting="GridView1_RowDeleting" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating">
                <Columns>
                    <asp:TemplateField HeaderText="ID">
                        <FooterTemplate>
                            <table class="auto-style1">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtId" runat="server" Text='<%# Bind("id_prestamo") %>' TextMode="Number" Width="40px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="LinkButton1" runat="server" CommandName="Buscar">Buscar</asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("id_prestamo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="USUARIO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditUsuario" runat="server" Text='<%# Bind("usuario") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtUsuario" runat="server"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("usuario") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="LIBRO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditLibro" runat="server" Text='<%# Bind("libro") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtLibro" runat="server"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("libro") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="DEVUELTO">
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditDevuelto" runat="server" Width="40px">
                                <asp:ListItem Value="0">Si</asp:ListItem>
                                <asp:ListItem Value="1">No</asp:ListItem>
                            </asp:DropDownList>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:DropDownList ID="ddlDevuelto" runat="server" Width="40px">
                                <asp:ListItem Value="0">Si</asp:ListItem>
                                <asp:ListItem Value="1">No</asp:ListItem>
                            </asp:DropDownList>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("devuelto") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="FECHA PRESTAMO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditPrestamo" runat="server" Text='<%# Bind("fecha_prestamo") %>' TextMode="Date"></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtPrestamo" runat="server" TextMode="Date"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("fecha_prestamo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="FECHA DEVOLUCIONES">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditDevolucion" runat="server" Text='<%# Bind("fecha_devolucion") %>' TextMode="Date"></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <table class="auto-style2">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtDevolucion" runat="server" TextMode="Date"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="LinkButton2" runat="server" CommandName="Insertar">Grabar</asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("fecha_devolucion") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowEditButton="True" />
                    <asp:CommandField ShowDeleteButton="True" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
