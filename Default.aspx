<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="Default.aspx.cs" 
    Inherits="Biblioteca_Virtual._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <%-- Bienvenida --%>
    <div class="inicio-bienvenida">
        <h2 class="inicio-titulo">¡Bienvenido a la Biblioteca Virtual!</h2>
        <p class="inicio-descripcion">
            Sistema de gestión de libros desarrollado con ASP.NET Web Forms 
            aplicando el patrón MVC. Puedes registrar, consultar, ver el detalle 
            y eliminar libros desde el menú superior.
        </p>
    </div>

    <%-- Tarjetas de acceso rápido --%>
    <div class="inicio-tarjetas">

        <div class="tarjeta">
            <div class="tarjeta-icono">📖</div>
            <h3 class="tarjeta-titulo">Registrar Libro</h3>
            <p class="tarjeta-descripcion">Agrega un nuevo libro a la biblioteca con su código, título, autor y fecha.</p>
            <a href="<%= ResolveUrl("~/biblioteca/registrar") %>" class="tarjeta-btn">Ir a Registrar</a>
        </div>

        <div class="tarjeta">
            <div class="tarjeta-icono">🔍</div>
            <h3 class="tarjeta-titulo">Consultar Libros</h3>
            <p class="tarjeta-descripcion">Consulta todos los libros registrados, filtra por código o título y gestiona cada uno.</p>
            <a href="<%= ResolveUrl("~/biblioteca/consultar") %>" class="tarjeta-btn">Ir a Consultar</a>
        </div>

    </div>

</asp:Content>
