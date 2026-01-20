<%@ Page Title="Início"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="index.aspx.cs"
    Inherits="Casa_de_Apostas.index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- HERO / BOAS-VINDAS -->
    <div class="p-5 mb-4 bg-dark text-white rounded-3">
        <div class="container-fluid py-4">
            <h1 class="display-5 fw-bold">Bem-vindo à ENGBET</h1>
            <p class="col-md-8 fs-5">
                A primeira plataforma de apostas académicas focada em
                <strong>Programação</strong>,
                <strong>Redes de Computadores</strong> e
                <strong>Robótica</strong>.
            </p>

            <a href="Login.aspx" class="btn btn-primary btn-lg">
                Entrar na plataforma
            </a>
        </div>
    </div>

    <!-- SECÇÃO INFORMATIVA -->
    <div class="row text-center mb-5">

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5 class="card-title">💻 Programação</h5>
                    <p class="card-text">
                        Aposte em desafios, competições e resultados
                        relacionados ao mundo da programação.
                    </p>
                </div>
            </div>
        </div>

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5 class="card-title">🌐 Redes</h5>
                    <p class="card-text">
                        Teste os seus conhecimentos apostando em eventos
                        e competições de redes de computadores.
                    </p>
                </div>
            </div>
        </div>

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5 class="card-title">🤖 Robótica</h5>
                    <p class="card-text">
                        Participe em apostas sobre robôs, automação
                        e competições tecnológicas.
                    </p>
                </div>
            </div>
        </div>

    </div>

    <!-- CHAMADA FINAL -->
    <div class="text-center">
        <h3>Pronto para começar?</h3>
        <p>
            Crie uma conta ou faça login e comece a apostar
            no conhecimento.
        </p>

        <a href="Login.aspx" class="btn btn-success btn-lg me-2">
            Login
        </a>

        <a href="Registo.aspx" class="btn btn-outline-secondary btn-lg">
            Criar Conta
        </a>
    </div>

</asp:Content>
