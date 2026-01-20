<%@ Page Title="Adicionar Administrador"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="AddAdmin.aspx.cs"
    Inherits="Casa_de_Apostas.AddAdmin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<div class="container mt-4" style="max-width:600px;">
    <div class="card shadow">
        <div class="card-header bg-dark text-white">
            <h4 class="mb-0">Adicionar Novo Administrador</h4>
        </div>

        <div class="card-body">

            <div class="mb-3">
                <label class="form-label">Nome</label>
                <asp:TextBox ID="txtNome" runat="server" CssClass="form-control" />
            </div>

            <div class="mb-3">
                <label class="form-label">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
            </div>

            <div class="mb-3">
                <label class="form-label">Senha</label>
                <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" CssClass="form-control" />
            </div>

            <div class="mb-3">
                <label class="form-label">Nível de Acesso</label>
                <asp:DropDownList ID="ddlNivel" runat="server" CssClass="form-select">
                    <asp:ListItem Text="Administrador" Value="Administrador" />
                    <asp:ListItem Text="Moderador" Value="Moderador" />
                </asp:DropDownList>
            </div>

            <div class="d-grid">
                <asp:Button ID="btnSalvar" runat="server"
                    Text="Criar Administrador"
                    CssClass="btn btn-success"
                    OnClick="btnSalvar_Click" />
            </div>

        </div>
    </div>
</div>

</asp:Content>
