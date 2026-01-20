<%@ Page Title="Login"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="Login.aspx.cs"
    Inherits="Casa_de_Apostas.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5" style="max-width: 420px;">

        <div class="card shadow-sm">
            <div class="card-body">

                <h3 class="text-center mb-4">Entrar na ENGBET</h3>

                <!-- EMAIL -->
                <div class="mb-3">
                    <label class="form-label">Email</label>
                    <asp:TextBox ID="txtEmail"
                        runat="server"
                        CssClass="form-control"
                        placeholder="exemplo@email.com" />
                </div>

                <!-- SENHA -->
                <div class="mb-3">
                    <label class="form-label">Senha</label>
                    <asp:TextBox ID="txtSenha"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control"
                        placeholder="********" />
                </div>

                <!-- BOTÃO LOGIN -->
                <div class="d-grid gap-2">
                    <asp:Button ID="btnLogin"
                        runat="server"
                        Text="Entrar"
                        CssClass="btn btn-primary"
                        OnClick="btnLogin_Click" />
                </div>

                <!-- LINKS -->
                <div class="text-center mt-3">
                    <p class="mb-1">
                        Ainda não tem conta?
                        <a href="Registo.aspx">Criar Conta</a>
                    </p>

                    <p class="mb-0">
                        <a href="Ajuda.aspx">Precisa de ajuda?</a>
                    </p>
                </div>

            </div>
        </div>

    </div>

</asp:Content>
