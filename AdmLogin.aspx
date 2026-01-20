<%@ Page Title="Login Administrador"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="AdmLogin.aspx.cs"
    Inherits="Casa_de_Apostas.AdmLogin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<div class="container mt-5" style="max-width: 420px;">
    <div class="card shadow-sm">
        <div class="card-body">
            <h3 class="text-center mb-4">Entrar como Administrador</h3>

            <div class="mb-3">
                <label class="form-label">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="exemplo@email.com" />
            </div>

            <div class="mb-3">
                <label class="form-label">Senha</label>
                <asp:TextBox ID="txtSenha" runat="server" CssClass="form-control" TextMode="Password" placeholder="********" />
            </div>

            <div class="d-grid gap-2">
                <asp:Button ID="btnLogin" runat="server" Text="Entrar" CssClass="btn btn-primary" OnClick="btnLogin_Click" />
            </div>

        </div>
    </div>
</div>

</asp:Content>
