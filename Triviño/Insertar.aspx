<%@ Page Title="Registrar Empleado" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Insertar.aspx.cs" Inherits="Triviño.Insertar" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card p-4 shadow" style="width: 100%; max-width: 500px;">
        <h2 class="mb-4 text-center">Ingreso de Empleados</h2>
        
        <div class="mb-3 text-start">
            <label class="form-label font-weight-bold">RUT:</label>
            <asp:TextBox ID="txtRut" runat="server" CssClass="form-control" placeholder="12.345.678-k"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvRut" runat="server" ControlToValidate="txtRut" ErrorMessage="El RUT es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <div class="mb-3 text-start">
            <label class="form-label">Nombre:</label>
            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre" ErrorMessage="El nombre es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <div class="mb-3 text-start">
            <label class="form-label">Apellido:</label>
            <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txtApellido" ErrorMessage="El apellido es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <div class="mb-4 text-start">
            <label class="form-label">Sueldo Base ($):</label>
            <asp:TextBox ID="txtSueldo" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvSueldo" runat="server" ControlToValidate="txtSueldo" ErrorMessage="El sueldo es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <asp:Button ID="btnGuardar" runat="server" Text="Registrar Empleado" CssClass="btn btn-primary w-100" OnClick="btnGuardar_Click" />
        
        <br />
        <asp:Label ID="lblMensaje" runat="server" CssClass="mt-3 d-block fw-bold" ForeColor="Green"></asp:Label>
    </div>
</asp:Content>