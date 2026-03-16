<%@ Page Title="Detalle del Libro" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="Detalle.aspx.cs" 
    Inherits="Biblioteca_Virtual.Views.Detalle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="pagina-titulo">Detalle del Libro</h2>

    <%-- Mensaje cuando el libro no se encuentra --%>
    <asp:Label ID="lblMensaje" runat="server" Visible="false" />

    <%-- Panel con los datos completos del libro --%>
    <asp:Panel ID="pnlDetalle" runat="server" Visible="false" CssClass="detalle-card">

        <div class="detalle-campo">
            <span class="detalle-etiqueta">Código:</span>
            <asp:Label ID="lblCodigo" runat="server" CssClass="detalle-valor" />
        </div>

        <div class="detalle-campo">
            <span class="detalle-etiqueta">Título:</span>
            <asp:Label ID="lblTitulo" runat="server" CssClass="detalle-valor" />
        </div>

        <div class="detalle-campo">
            <span class="detalle-etiqueta">Autor:</span>
            <asp:Label ID="lblAutor" runat="server" CssClass="detalle-valor" />
        </div>

        <div class="detalle-campo">
            <span class="detalle-etiqueta">Fecha de Publicación:</span>
            <asp:Label ID="lblFecha" runat="server" CssClass="detalle-valor" />
        </div>

        <%-- Botón para regresar al listado --%>
        <div class="detalle-acciones">
            <asp:Button ID="btnRegresar" runat="server" Text="← Regresar"
                CssClass="btn-secundario" OnClick="btnRegresar_Click" />
        </div>

    </asp:Panel>

</asp:Content>