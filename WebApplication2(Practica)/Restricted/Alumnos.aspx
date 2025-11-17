<%@ Page Title="" Language="C#" MasterPageFile="~/Restricted/MiPaginaMaestra.Master" AutoEventWireup="true" CodeBehind="Alumnos.aspx.cs" Inherits="WebApplication2_Practica_.Restricted.Alumnos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
    <asp:GridView ID="gvAlumnos" runat="server" AutoGenerateColumns="false">
        <Columns>
            <%--            Tres cosas importantes dentro de un templatefield: HEADER/ITEM/EDIT--%>
            <asp:TemplateField>
                <%--                //Header van a ser títulos--%>
                <HeaderTemplate>
                    <asp:Label ID="lblHeaderId" runat="server" Text="ID:"></asp:Label>
                </HeaderTemplate>
                <%--                El ítem va a ser lo que está adentro de la grilla de la tabla.--%>
                <ItemTemplate>
                    <asp:Label ID="lblItemId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                </ItemTemplate>
                <%--Modo edición.--%>
                <EditItemTemplate>
                    <asp:TextBox ID="txtId" runat="server" Text='<%# Bind("Id") %>'></asp:TextBox>
                </EditItemTemplate>

            </asp:TemplateField>

            <%--  //2--%>

            <asp:TemplateField>

                <HeaderTemplate>
                    <asp:Label ID="lblHeaderName" runat="server" Text="Name:"></asp:Label>
                </HeaderTemplate>

                <ItemTemplate>
                    <asp:Label ID="lblItemName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                </ItemTemplate>

                <EditItemTemplate>
                    <asp:TextBox ID="txtName" runat="server" Text='<%# Bind("Name") %>'></asp:TextBox>
                </EditItemTemplate>

            </asp:TemplateField>

            <%-- 3--%>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Label ID="lblHeaderSurname" runat="server" Text="Surname:"></asp:Label>
                </HeaderTemplate>

                <ItemTemplate>
                    <asp:Label ID="lblItemSurname" runat="server" Text='<%# Bind("Surname") %>'></asp:Label>
                </ItemTemplate>

                <EditItemTemplate>
                    <asp:TextBox ID="txtSurname" runat="server" Text='<%# Bind("Surname") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            <%--    4--%>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Label ID="lblHeaderDni" runat="server" Text="Dni:"></asp:Label>
                </HeaderTemplate>

                <ItemTemplate>
                    <asp:Label ID="lblItemDni" runat="server" Text='<%# Bind("Dni") %>'></asp:Label>
                </ItemTemplate>

                <EditItemTemplate>
                    <asp:TextBox ID="txtDni" runat="server" Text='<%# Bind("Dni") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            <%--5--%>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Label ID="lblHeaderComision" runat="server" Text="Comision:"></asp:Label>
                </HeaderTemplate>

                <ItemTemplate>
                    <asp:Label ID="lblItemComision" runat="server" Text='<%# Bind("Comision") %>'></asp:Label>
                </ItemTemplate>

                <EditItemTemplate>
                    <asp:TextBox ID="txtComision" runat="server" Text='<%# Bind("Comision") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

        </Columns>
    </asp:GridView>

    <asp:PlaceHolder ID="phNew" runat="server" Visible="false">
        <div class="overlay">
            <div class="overlayContainer">
                <div class="modal" style="animation-name: none;">
                    <div class="modalHeader">
                        <asp:LinkButton ID="lnkbttCloseModalNew" runat="server" CssClass="closeModal" OnClick="lnkbttCloseModalNew_Click1">&times;</asp:LinkButton>
                        <asp:Label ID="lblModalHeader" runat="server" Text="Crear nuevo Registro"></asp:Label>
                    </div>
                    <div class="modalBody">
                        <div class="flex-container">
                            <div class="form-group-sm" style="width: 100px;">
                                <asp:Label ID="lblId" runat="server" Text="ID:"></asp:Label>
                                <asp:TextBox ID="txtId" runat="server" CssClass="form-control-sm"></asp:TextBox>
                            </div>
                            <div class="form-group-sm" style="width: 100px;">
                                <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control-sm"></asp:TextBox>
                            </div>
                            <div class="form-group-sm" style="width: 200px;">
                                <asp:Label ID="lblSurName" runat="server" Text="Surname:"></asp:Label>
                                <asp:TextBox ID="txtSurName" runat="server" CssClass="form-control-sm"></asp:TextBox>
                            </div>
                            <div class="form-group-sm" style="width: 100px;">
                                <asp:Label ID="lblDni" runat="server" Text="DNI:"></asp:Label>
                                <asp:TextBox ID="txtDni" runat="server" CssClass="form-control-sm"></asp:TextBox>
                            </div>
                            <div class="form-group-sm" style="width: 100px;">
                                <asp:Label ID="lblComision" runat="server" Text="Comision:"></asp:Label>
                                <asp:TextBox ID="txtComision" runat="server" CssClass="form-control-sm"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modalFooter" style="text-align: right;">
                        <asp:LinkButton ID="lnkbttCancel" runat="server" CssClass="button buttonDanger" Text="Cancelar" OnClick="lnkbttCancel_Click1"></asp:LinkButton>&nbsp;
								<asp:LinkButton ID="lnkbtttAcceptNew" runat="server" CssClass="button buttonSuccess" Text="Guardar" OnClick ="lnkbtttAcceptNew_Click1"></asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </asp:PlaceHolder>
</asp:Content>
