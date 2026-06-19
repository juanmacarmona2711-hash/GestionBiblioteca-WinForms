<%@ Page Title="Maestro-Detalle" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="MaestroDetalle.aspx.cs" Inherits="WebBiblioteca.MaestroDetalle" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4"><i class="fas fa-list me-2 text-primary"></i>Maestro – Detalle de Libros</h4>

    <div class="row g-4">

        <div class="col-md-5">
            <div class="card h-100">
                <div class="card-header bg-primary text-white">
                    <i class="fas fa-book me-1"></i> Catálogo de libros
                    <small class="float-end mt-1">
                        Filtro:
                        <asp:DropDownList ID="ddlFiltro" runat="server"
                            CssClass="form-select form-select-sm d-inline-block w-auto"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlFiltro_Changed">
                            <asp:ListItem Value=""           Text="Todos"       />
                            <asp:ListItem Value="Disponible" Text="Disponibles" />
                            <asp:ListItem Value="Prestado"   Text="Prestados"   />
                        </asp:DropDownList>
                    </small>
                </div>
                <div class="card-body p-0" style="overflow-y:auto; max-height:520px;">
                    <asp:GridView ID="gvLibros" runat="server"
                        CssClass="table table-hover tabla-libros mb-0"
                        AutoGenerateColumns="false"
                        GridLines="None"
                        DataKeyNames="codigo"
                        OnSelectedIndexChanged="gvLibros_SelectedIndexChanged"
                        EmptyDataText="No hay libros.">
                        <Columns>
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <img src='<%# "Imagenes/" + Eval("ruta_imagen") %>'
                                         onerror="this.src='Imagenes/sin_imagen.png'"
                                         style="width:36px;height:50px;object-fit:cover;border-radius:3px;" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="codigo" HeaderText="Cód." ItemStyle-Width="50px" />
                            <asp:BoundField DataField="titulo" HeaderText="Título" />
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <span class='badge <%# Eval("estado").ToString()=="Disponible" ? "badge-disponible" : "badge-prestado" %>'>
                                        <%# Eval("estado") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ButtonType="Button" SelectText="Ver"
                                ShowSelectButton="true"
                                ControlStyle-CssClass="btn btn-sm btn-outline-primary" />
                        </Columns>
                        <HeaderStyle CssClass="table-dark" />
                        <SelectedRowStyle CssClass="table-primary fw-bold" />
                    </asp:GridView>
                </div>
            </div>
        </div>

        <div class="col-md-7">
            <asp:Panel ID="pnlDetalle" runat="server" Visible="false">
                <div class="card mb-3">
                    <div class="card-header bg-success text-white">
                        <i class="fas fa-info-circle me-1"></i> Detalle del libro seleccionado
                    </div>
                    <div class="card-body">
                        <div class="row align-items-center">
                            <div class="col-3 text-center">
                                <asp:Image ID="imgDetalle" runat="server"
                                    CssClass="img-fluid rounded shadow"
                                    style="max-height:130px;object-fit:cover;"
                                    AlternateText="Portada" />
                            </div>
                            <div class="col-9">
                                <table class="table table-sm table-borderless mb-0">
                                    <tr>
                                        <th class="text-muted" style="width:90px">Código</th>
                                        <td><asp:Label ID="lblDetCodigo" runat="server" /></td>
                                    </tr>
                                    <tr>
                                        <th class="text-muted">Título</th>
                                        <td><asp:Label ID="lblDetTitulo" runat="server" /></td>
                                    </tr>
                                    <tr>
                                        <th class="text-muted">Autor</th>
                                        <td><asp:Label ID="lblDetAutor" runat="server" /></td>
                                    </tr>
                                    <tr>
                                        <th class="text-muted">Estado</th>
                                        <td>
                                            <asp:Label ID="lblDetEstado" runat="server"
                                                CssClass="badge fs-6" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card">
                    <div class="card-header bg-secondary text-white">
                        <i class="fas fa-clock-rotate-left me-1"></i> Historial de préstamos
                    </div>
                    <div class="card-body p-0">
                        <asp:GridView ID="gvHistorial" runat="server"
                            CssClass="table table-sm table-hover mb-0"
                            AutoGenerateColumns="false"
                            GridLines="None"
                            EmptyDataText="Este libro no tiene préstamos registrados.">
                            <Columns>
                                <asp:BoundField DataField="nombre"          HeaderText="Lector" />
                                <asp:BoundField DataField="tipo"            HeaderText="Tipo" />
                                <asp:BoundField DataField="fecha_prestamo"  HeaderText="Préstamo"
                                    DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:BoundField DataField="fecha_devolucion" HeaderText="Devolución"
                                    DataFormatString="{0:dd/MM/yyyy}"
                                    NullDisplayText="Pendiente" />
                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <span class='badge <%# Eval("estado_prestamo").ToString()=="Activo" ? "badge-prestado" : "bg-secondary" %>'>
                                            <%# Eval("estado_prestamo") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <HeaderStyle CssClass="table-dark" />
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlSeleccionar" runat="server" CssClass="alert alert-info">
                <i class="fas fa-hand-pointer me-1"></i>
                Selecciona un libro de la lista para ver su detalle e historial de préstamos.
            </asp:Panel>
        </div>
    </div>

</asp:Content>
