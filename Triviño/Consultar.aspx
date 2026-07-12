<%@ Page Title="Consultar Empleados" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Consultar.aspx.cs" Inherits="Triviño.Consultar" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card p-4 shadow w-100" style="max-width: 800px;">
        <h2 class="mb-4 text-center">Búsqueda de Empleados</h2>
        
        <div class="row g-3 justify-content-center mb-4">
            <div class="col-auto">
                <asp:TextBox ID="txtBuscarNombre" runat="server" CssClass="form-control" placeholder="Nombre..."></asp:TextBox>
            </div>
            <div class="col-auto">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-success" OnClick="btnBuscar_Click" />
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gvEmpleados" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-hover table-bordered text-center align-middle">
                <Columns>
                    <asp:BoundField DataField="RUT" HeaderText="RUT" />
                    <asp:BoundField DataField="NOMBRE" HeaderText="Nombre" />
                    <asp:BoundField DataField="APELLIDO" HeaderText="Apellido" />
                    <asp:BoundField DataField="SUELDO" HeaderText="Sueldo Base ($)" DataFormatString="{0:C0}" />
                    <asp:BoundField DataField="BONO" HeaderText="Bono Asignado ($)" DataFormatString="{0:C0}" />
                </Columns>
            </asp:GridView>
        </div>
        
        <asp:Label ID="lblInfo" runat="server" CssClass="mt-3 d-block text-muted"></asp:Label>
    </div>
</asp:Content>