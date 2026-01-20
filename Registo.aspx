<%@ Page Title="Criar Conta"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="Registo.aspx.cs"
    Inherits="Casa_de_Apostas.Registo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5" style="max-width: 500px;">

        <div class="card shadow-sm">
            <div class="card-body">

                <h3 class="text-center mb-4">Criar Conta – ENGBET</h3>

                <!-- NOME -->
                <div class="mb-3">
                    <label class="form-label">Nome Completo</label>
                    <asp:TextBox ID="txtNome"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Seu nome completo" />
                </div>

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

                <!-- CONFIRMAR SENHA -->
                <div class="mb-3">
                    <label class="form-label">Confirmar Senha</label>
                    <asp:TextBox ID="txtConfirmarSenha"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control"
                        placeholder="********" />
                </div>

                <!-- BOTÃO REGISTO -->
                <div class="d-grid gap-2">
                    <asp:Button ID="btnRegistar"
                        runat="server"
                        Text="Criar Conta"
                        CssClass="btn btn-success" OnClick="btnRegistar_Click" />
                </div>

                <!-- LINK LOGIN -->
                <div class="text-center mt-3">
                    <p class="mb-0">
                        Já tem conta?
                        <a href="Login.aspx">Fazer Login</a>
                    </p>
                </div>

            </div>
        </div>

    </div>

</asp:Content>
