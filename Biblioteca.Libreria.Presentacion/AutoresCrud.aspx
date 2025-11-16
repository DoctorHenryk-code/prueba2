<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AutoresCrud.aspx.cs" Inherits="Biblioteca.Libreria.Presentacion.AutoresCrud" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            margin-right: 0px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="auto-style2" DataKeyNames="id_autor" OnPageIndexChanging="GridView1_PageIndexChanging" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowCommand="GridView1_RowCommand" OnRowDeleting="GridView1_RowDeleting" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" ShowFooter="True">
                <Columns>
                    <asp:TemplateField HeaderText="ID">
                        <FooterTemplate>
                            <table class="auto-style1">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtId" runat="server" Text='<%# Bind("id_autor") %>' TextMode="Number"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="LinkButton1" runat="server" CommandName="Buscar">Buscar</asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("id_autor") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NOMBRE">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditNombre" runat="server" Text='<%# Bind("nombre") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("nombre") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NACIONALIDAD">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditNacionalidad" runat="server" Text='<%# Bind("nacionalidad") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtNacionalidad" runat="server"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("nacionalidad") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="BIOGRAFIA">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditBiografia" runat="server" Height="50px" Text='<%# Bind("biografia") %>' TextMode="MultiLine" Width="220px"></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtBiografia" runat="server" Height="50px" TextMode="MultiLine" Width="220px"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("biografia") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="F. DE NACIMIENTO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditNacimiento" runat="server" Text='<%# Bind("fecha_nacimiento") %>' TextMode="Date"></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtNacimiento" runat="server" Text='<%# Bind("fecha_nacimiento") %>' TextMode="Date"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("fecha_nacimiento") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="F. DE FALLECIMIENTO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditFallecimiento" runat="server" Text='<%# Bind("fecha_fallecimiento") %>' TextMode="Date"></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtFallecimiento" runat="server" Text='<%# Bind("fecha_fallecimiento") %>' TextMode="Date"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("fecha_fallecimiento") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="GENERO LITERARIO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditGenero" runat="server" Text='<%# Bind("genero_literario") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtGenero" runat="server" Text='<%# Bind("genero_literario") %>'></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("genero_literario") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IDIOMA">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditIdioma" runat="server" Text='<%# Bind("idioma") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtIdioma" runat="server"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label8" runat="server" Text='<%# Bind("idioma") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="FOTO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditFoto" runat="server" Text='<%# Bind("foto") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <table class="auto-style1">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtFoto" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="LinkButton2" runat="server" CommandName="Insertar">Grabar</asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label9" runat="server" Text='<%# Bind("foto") %>'></asp:Label>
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
