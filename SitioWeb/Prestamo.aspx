<%@ Page Title="Gestión de Préstamos" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Prestamo.aspx.cs" Inherits="WebBiblioteca.Prestamo" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4"><i class="fas fa-hand-holding-heart me-2 text-primary"></i>Gestión de Préstamos</h4>

   
    <asp:Panel ID="pnlSinAcceso" runat="server" Visible="false"
        CssClass="alert alert-danger">
        <i class="fas fa-ban me-1"></i> No tienes permisos para acceder a esta sección.
    </asp:Panel>

    <asp:Panel ID="pnlContenido" runat="server">

        <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert mb-3">
            <asp:Label ID="lblMensaje" runat="server" />
        </asp:Panel>

        <div class="row g-4">
        
            <div class="col-md-6">
                <div class="card">
                    <div class="card-header bg-danger text-white">
                        <i class="fas fa-arrow-right me-1"></i> Prestar un libro
                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <label class="form-label fw-semibold">Código del libro</label>
                            <div class="input-group">
                                <asp:TextBox ID="txPresCodigo" runat="server"
                                    CssClass="form-control" placeholder="Ej: 101" />
                                <asp:Button ID="btnVerificarLibro" runat="server" Text="Verificar"
                                    CssClass="btn btn-outline-secondary"
                                    OnClick="btnVerificarLibro_Click" CausesValidation="false" />
                            </div>
                        </div>

                        <asp:Panel ID="pnlInfoLibro" runat="server" Visible="false"
                            CssClass="alert alert-light border mb-3 py-2">
                            <strong>Libro:</strong> <asp:Label ID="lblInfoLibro" runat="server" />
                            <br />
                            <strong>Estado:</strong> <asp:Label ID="lblInfoEstado" runat="server" />
                        </asp:Panel>

                        <div class="mb-3">
                            <label class="form-label fw-semibold">Identificación del lector</label>
                            <asp:TextBox ID="txPresLector" runat="server"
                                CssClass="form-control" placeholder="Ej: 1001" />
                        </div>

                        <asp:Button ID="btnPrestar" runat="server" Text="Registrar préstamo"
                            CssClass="btn btn-danger w-100"
                            OnClick="btnPrestar_Click" />
                    </div>
                </div>
            </div>

      
            <div class="col-md-6">
                <div class="card">
                    <div class="card-header bg-success text-white">
                        <i class="fas fa-arrow-left me-1"></i> Reintegrar un libro
                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <label class="form-label fw-semibold">Código del libro a devolver</label>
                            <div class="input-group">
                                <asp:TextBox ID="txReinCodigo" runat="server"
                                    CssClass="form-control" placeholder="Ej: 102" />
                                <asp:Button ID="btnVerificarDevol" runat="server" Text="Verificar"
                                    CssClass="btn btn-outline-secondary"
                                    OnClick="btnVerificarDevol_Click" CausesValidation="false" />
                            </div>
                        </div>

                        <asp:Panel ID="pnlInfoDevol" runat="server" Visible="false"
                            CssClass="alert alert-light border mb-3 py-2">
                            <strong>Libro:</strong> <asp:Label ID="lblInfoDevLibro" runat="server" /><br />
                            <strong>Prestado a:</strong> <asp:Label ID="lblInfoDevLector" runat="server" /><br />
                            <strong>Desde:</strong> <asp:Label ID="lblInfoDevFecha" runat="server" />
                            <asp:HiddenField ID="hfPrestamoId" runat="server" />
                        </asp:Panel>

                        <asp:Button ID="btnReintegrar" runat="server" Text="Confirmar devolución"
                            CssClass="btn btn-success w-100"
                            OnClick="btnReintegrar_Click" />
                    </div>
                </div>
            </div>
        </div>

   
        <div class="card mt-4">
            <div class="card-header bg-secondary text-white">
                <i class="fas fa-history me-1"></i> Últimas 10 operaciones de préstamo
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvHistorial" runat="server"
                    CssClass="table table-sm table-hover mb-0"
                    AutoGenerateColumns="false"
                    GridLines="None"
                    EmptyDataText="No hay operaciones registradas.">
                    <Columns>
                        <asp:BoundField DataField="id_prestamo"      HeaderText="#" />
                        <asp:BoundField DataField="titulo"           HeaderText="Libro" />
                        <asp:BoundField DataField="nombre"           HeaderText="Lector" />
                        <asp:BoundField DataField="fecha_prestamo"   HeaderText="Préstamo"
                            DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="fecha_devolucion" HeaderText="Devolución"
                            DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="—" />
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

</asp:Content>
