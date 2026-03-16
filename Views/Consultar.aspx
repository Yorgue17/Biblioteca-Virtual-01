<%@ Page Title="Consultar Libros" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="Consultar.aspx.cs" 
    Inherits="Biblioteca_Virtual.Views.Consultar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="pagina-titulo">Consultar Libros</h2>

    <%-- Mensaje de resultado (eliminación u otros) --%>
    <asp:Label ID="lblMensaje" runat="server" Visible="false" />

    <%-- Barra de búsqueda --%>
    <div class="barra-busqueda">
        <asp:TextBox ID="txtFiltro" runat="server" CssClass="campo-input"
            placeholder="Buscar por código o título..." />
        <asp:Button ID="btnBuscar" runat="server" Text="Buscar"
            CssClass="btn-primario" OnClick="btnBuscar_Click" />
        <asp:Button ID="btnVerTodos" runat="server" Text="Ver Todos"
            CssClass="btn-secundario" OnClick="btnVerTodos_Click" />
    </div>

    <%-- Tabla de libros --%>
    <asp:GridView ID="gvLibros" runat="server"
        CssClass="tabla-libros"
        AutoGenerateColumns="false"
        EmptyDataText="No hay libros registrados."
        OnRowCommand="gvLibros_RowCommand"
        OnRowDataBound="gvLibros_RowDataBound">

        <HeaderStyle CssClass="tabla-encabezado" />
        <RowStyle CssClass="tabla-fila" />
        <AlternatingRowStyle CssClass="tabla-fila-alterna" />
        <EmptyDataRowStyle CssClass="tabla-vacia" />

        <Columns>

            <asp:BoundField DataField="Codigo" HeaderText="Código" />
            <asp:BoundField DataField="Titulo" HeaderText="Título" />
            <asp:BoundField DataField="Autor"  HeaderText="Autor" />
            <asp:BoundField DataField="FechaPublicacion" HeaderText="Fecha Publicación"
                DataFormatString="{0:dd/MM/yyyy}" />

            <%-- Botón Ver Detalle --%>
            <asp:ButtonField CommandName="Detalle" Text="Ver Detalle"
                ButtonType="Button" ControlStyle-CssClass="btn-detalle" />

            <%-- Botón Eliminar con confirmación JavaScript --%>
            <asp:ButtonField CommandName="Eliminar" Text="Eliminar"
                ButtonType="Button" ControlStyle-CssClass="btn-peligro" />

        </Columns>
    </asp:GridView>

</asp:Content>