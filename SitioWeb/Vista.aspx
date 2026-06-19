<%@ Page Title="Vista de Préstamos" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Vista.aspx.cs" Inherits="WebBiblioteca.Vista" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4"><i class="fas fa-eye me-2 text-primary"></i>Vista de Préstamos Activos</h4>

    <div class="card mb-3">
        <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
            <span><i class="fas fa-table me-1"></i> Préstamos activos en la biblioteca</span>
            <asp:Label ID="lblTotal" runat="server" CssClass="badge bg-light text-dark fs-6" />
        </div>
        <div class="card-body p-0">
            <asp:GridView ID="gvVista" runat="server"
                CssClass="table table-striped table-hover mb-0"
                AutoGenerateColumns="false"
                GridLines="None"
                EmptyDataText="No hay préstamos activos en este momento.">
                <Columns>
                    <asp:BoundField DataField="id_prestamo"      HeaderText="# Préstamo" ItemStyle-Width="90px" />
                    <asp:BoundField DataField="codigo_libro"     HeaderText="Cód. Libro" />
                    <asp:BoundField DataField="titulo"           HeaderText="Título del libro" />
                    <asp:BoundField DataField="autor"            HeaderText="Autor" />
                    <asp:BoundField DataField="identificacion"   HeaderText="ID Lector" />
                    <asp:BoundField DataField="nombre"           HeaderText="Nombre del lector" />
                    <asp:TemplateField HeaderText="Tipo">
                        <ItemTemplate>
                            <span class='badge <%# Eval("tipo").ToString()=="Profesor" ? "bg-primario" : "bg-secundario" %>'>
                                <%# Eval("tipo") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="fecha_prestamo"   HeaderText="Fecha préstamo"
                        DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:TemplateField HeaderText="Días">
                        <ItemTemplate>
                            <%# (DateTime.Today - Convert.ToDateTime(Eval("fecha_prestamo"))).Days %> días
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle CssClass="table-dark" />
                <RowStyle CssClass="align-middle" />
            </asp:GridView>
        </div>
    </div>

    <div class="row g-3">
        <div class="col-md-6">
            <div class="card">
                <div class="card-header bg-secondary text-white">
                    <i class="fas fa-chart-pie me-1"></i> Préstamos por tipo de lector
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvResumen" runat="server"
                        CssClass="table table-sm mb-0"
                        AutoGenerateColumns="false"
                        GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="tipo"     HeaderText="Tipo de lector" />
                            <asp:BoundField DataField="cantidad" HeaderText="Préstamos activos" />
                        </Columns>
                        <HeaderStyle CssClass="table-dark" />
                    </asp:GridView>
                </div>
            </div>
        </div>
        <div class="col-md-6">
            <div class="card h-100">
                <div class="card-header bg-warning text-dark">
                    <i class="fas fa-exclamation-triangle me-1"></i> Préstamos más antiguos (top 3)
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvAntiguos" runat="server"
                        CssClass="table table-sm mb-0"
                        AutoGenerateColumns="false"
                        GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="titulo"          HeaderText="Libro" />
                            <asp:BoundField DataField="nombre"          HeaderText="Lector" />
                            <asp:BoundField DataField="fecha_prestamo"  HeaderText="Desde"
                                DataFormatString="{0:dd/MM/yyyy}" />
                        </Columns>
                        <HeaderStyle CssClass="table-dark" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
