<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CategoriasCrud.aspx.cs" Inherits="Biblioteca.Libreria.Presentacion.CategoriasCrud" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False" DataKeyNames="id_categoria" OnPageIndexChanging="GridView1_PageIndexChanging" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowCommand="GridView1_RowCommand" OnRowDeleting="GridView1_RowDeleting" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating" ShowFooter="True">
                <Columns>
                    <asp:TemplateField HeaderText="ID">
                        <FooterTemplate>
                            <table class="auto-style1">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtId" runat="server" Text='<%# Bind("id_categoria") %>' TextMode="Number"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="LinkButton2" runat="server" CommandName="Buscar">Buscar</asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("id_categoria") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CATEGORIA">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditCategoria" runat="server" Text='<%# Bind("categoria") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <table class="auto-style1">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtCategoria" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="LinkButton1" runat="server" CommandName="Insertar">Grabar</asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("categoria") %>'></asp:Label>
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
