<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebBiblioteca.Default" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-1">Panel de Inicio</h4>
    <p class="text-muted mb-4">Bienvenido al sistema de gestión de la Biblioteca La Analfabeta.</p>

    <div class="row g-4 mb-4">
        <div class="col-md-3">
            <div class="card text-white bg-primary">
                <div class="card-body d-flex justify-content-between align-items-center">
                    <div>
                        <div class="fs-2 fw-bold"><asp:Label ID="lblTotalLibros" runat="server" /></div>
                        <div>Total de libros</div>
                    </div>
                    <i class="fas fa-books fa-2x opacity-50"></i>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-success">
                <div class="card-body d-flex justify-content-between align-items-center">
                    <div>
                        <div class="fs-2 fw-bold"><asp:Label ID="lblDisponibles" runat="server" /></div>
                        <div>Disponibles</div>
                    </div>
                    <i class="fas fa-check-circle fa-2x opacity-50"></i>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-danger">
                <div class="card-body d-flex justify-content-between align-items-center">
                    <div>
                        <div class="fs-2 fw-bold"><asp:Label ID="lblPrestados" runat="server" /></div>
                        <div>Prestados</div>
                    </div>
                    <i class="fas fa-hand-holding-heart fa-2x opacity-50"></i>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-warning">
                <div class="card-body d-flex justify-content-between align-items-center">
                    <div>
                        <div class="fs-2 fw-bold"><asp:Label ID="lblLectores" runat="server" /></div>
                        <div>Lectores registrados</div>
                    </div>
                    <i class="fas fa-users fa-2x opacity-50"></i>
                </div>
            </div>
        </div>
    </div>

    <div class="row g-4">
        <div class="col-md-6">
            <div class="card">
                <div class="card-header bg-primary text-white">
                    <i class="fas fa-star me-1"></i> Accesos rápidos
                </div>
                <div class="card-body">
                    <a href="ConsultaLibro.aspx" class="btn btn-outline-primary w-100 mb-2">
                        <i class="fas fa-search me-2"></i>Buscar un libro
                    </a>
                    <a href="MaestroDetalle.aspx" class="btn btn-outline-secondary w-100 mb-2">
                        <i class="fas fa-list me-2"></i>Ver catálogo completo
                    </a>
                    <a href="Vista.aspx" class="btn btn-outline-info w-100">
                        <i class="fas fa-eye me-2"></i>Vista de préstamos activos
                    </a>
                </div>
            </div>
        </div>
        <div class="col-md-6">
            <div class="card">
                <div class="card-header bg-secondary text-white">
                    <i class="fas fa-clock-rotate-left me-1"></i> Últimos préstamos activos
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvUltimosPrestamos" runat="server"
                        CssClass="table table-sm table-hover mb-0"
                        AutoGenerateColumns="false"
                        GridLines="None"
                        EmptyDataText="No hay préstamos activos.">
                        <Columns>
                            <asp:BoundField DataField="titulo"         HeaderText="Libro"   />
                            <asp:BoundField DataField="nombre"         HeaderText="Lector"  />
                            <asp:BoundField DataField="fecha_prestamo" HeaderText="Fecha"
                                DataFormatString="{0:dd/MM/yyyy}" />
                        </Columns>
                        <HeaderStyle CssClass="table-dark" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
