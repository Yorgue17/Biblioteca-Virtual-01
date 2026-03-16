<%@ Page Title="Registrar Libro" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="Registrar.aspx.cs" 
    Inherits="Biblioteca_Virtual.Views.Registrar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="pagina-titulo">Registrar Libro</h2>

    <%-- Mensajes de confirmación o error --%>
    <asp:Label ID="lblMensaje" runat="server" Visible="false" />

    <div class="formulario-card">

        <%-- Campo: Código --%>
        <div class="campo-grupo">
            <asp:Label runat="server" AssociatedControlID="txtCodigo" Text="Código:" />
            <asp:TextBox ID="txtCodigo" runat="server" CssClass="campo-input" MaxLength="10" />
            <asp:RequiredFieldValidator ID="rfvCodigo" runat="server"
                ControlToValidate="txtCodigo"
                ErrorMessage="El código es obligatorio."
                CssClass="campo-error"
                Display="Dynamic" />
        </div>

        <%-- Campo: Título --%>
        <div class="campo-grupo">
            <asp:Label runat="server" AssociatedControlID="txtTitulo" Text="Título:" />
            <asp:TextBox ID="txtTitulo" runat="server" CssClass="campo-input" MaxLength="100" />
            <asp:RequiredFieldValidator ID="rfvTitulo" runat="server"
                ControlToValidate="txtTitulo"
                ErrorMessage="El título es obligatorio."
                CssClass="campo-error"
                Display="Dynamic" />
        </div>

        <%-- Campo: Autor --%>
        <div class="campo-grupo">
            <asp:Label runat="server" AssociatedControlID="txtAutor" Text="Autor:" />
            <asp:TextBox ID="txtAutor" runat="server" CssClass="campo-input" MaxLength="80" />
            <asp:RequiredFieldValidator ID="rfvAutor" runat="server"
                ControlToValidate="txtAutor"
                ErrorMessage="El autor es obligatorio."
                CssClass="campo-error"
                Display="Dynamic" />
        </div>

        <%-- Campo: Fecha de Publicación --%>
        <div class="campo-grupo">
            <asp:Label runat="server" AssociatedControlID="txtFecha" Text="Fecha de Publicación:" />
            <asp:TextBox ID="txtFecha" runat="server" CssClass="campo-input" TextMode="Date" />
            <asp:RequiredFieldValidator ID="rfvFecha" runat="server"
                ControlToValidate="txtFecha"
                ErrorMessage="La fecha es obligatoria."
                CssClass="campo-error"
                Display="Dynamic" />
        </div>

        <%-- Botón Registrar --%>
        <div class="campo-grupo">
            <asp:Button ID="btnRegistrar" runat="server" Text="Registrar Libro"
                CssClass="btn-primario" OnClick="btnRegistrar_Click" />
        </div>

    </div>

</asp:Content>