<%@ Page Title="Consulta de Libros" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ConsultaLibro.aspx.cs" Inherits="WebBiblioteca.ConsultaLibro" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4"><i class="fas fa-search me-2 text-primary"></i>Consulta de Libros</h4>

    <div class="card mb-4">
        <div class="card-header bg-primary text-white">Criterio de búsqueda</div>
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-3">
                    <label class="form-label fw-semibold">Buscar por</label>
                    <asp:DropDownList ID="ddlCriterio" runat="server" CssClass="form-select">
                        <asp:ListItem Value="codigo" Text="Código" />
                        <asp:ListItem Value="titulo" Text="Título" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-5">
                    <label class="form-label fw-semibold">Valor a buscar</label>
                    <asp:TextBox ID="txBuscar" runat="server" CssClass="form-control"
                        placeholder="Escribe aquí..." MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txBuscar"
                        ErrorMessage="Ingresa un valor para buscar."
                        CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar"
                        CssClass="btn btn-primary w-100" OnClick="btnBuscar_Click" />
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar"
                        CssClass="btn btn-outline-secondary w-100"
                        OnClick="btnLimpiar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlResultadoCodigo" runat="server" Visible="false">
        <div class="card border-success">
            <div class="card-header bg-success text-white">
                <i class="fas fa-book me-1"></i> Información del libro
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-2 text-center">
                        <asp:Image ID="imgPortada" runat="server"
                            CssClass="img-fluid rounded shadow"
                            style="max-height:160px; object-fit:cover;"
                            AlternateText="Portada" />
                    </div>
                    <div class="col-md-10">
                        <div class="row g-2">
                            <div class="col-md-2">
                                <label class="form-label text-muted small">Código</label>
                                <asp:TextBox ID="txResCodigo" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>
                            <div class="col-md-5">
                                <label class="form-label text-muted small">Título</label>
                                <asp:TextBox ID="txResTitulo" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>
                            <div class="col-md-5">
                                <label class="form-label text-muted small">Autor</label>
                                <asp:TextBox ID="txResAutor" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>
                            <div class="col-md-3">
                                <label class="form-label text-muted small">Estado</label>
                                <asp:TextBox ID="txResEstado" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlResultadoLista" runat="server" Visible="false">
        <div class="card">
            <div class="card-header bg-secondary text-white">
                <i class="fas fa-list me-1"></i> Resultados encontrados
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvResultados" runat="server"
                    CssClass="table table-hover tabla-libros mb-0"
                    AutoGenerateColumns="false"
                    GridLines="None"
                    EmptyDataText="No se encontraron libros con ese título.">
                    <Columns>
                        <asp:BoundField DataField="codigo" HeaderText="Código" />
                        <asp:TemplateField HeaderText="Portada">
                            <ItemTemplate>
                                <img src='<%# "~Imagenes/" + Eval("ruta_imagen") %>'
                                     onerror="this.src='Imagenes/sin_imagen.png'"
                                     style="width:40px;height:55px;object-fit:cover;border-radius:4px;" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="titulo" HeaderText="Título" />
                        <asp:BoundField DataField="autor"  HeaderText="Autor" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class='badge <%# Eval("estado").ToString()=="Disponible" ? "badge-disponible" : "badge-prestado" %>'>
                                    <%# Eval("estado") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="table-dark" />
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlNoEncontrado" runat="server" Visible="false"
        CssClass="alert alert-warning mt-3">
        <i class="fas fa-exclamation-triangle me-1"></i>
        <asp:Label ID="lblNoEncontrado" runat="server" />
    </asp:Panel>

</asp:Content>
