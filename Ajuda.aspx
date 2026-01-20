<%@ Page Title="Ajuda"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="Ajuda.aspx.cs"
    Inherits="Casa_de_Apostas.Ajuda" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">

        <h2 class="mb-4">Centro de Ajuda – ENGBET</h2>

        <div class="accordion" id="accordionAjuda">

            <!-- PERGUNTA 1 -->
            <div class="accordion-item">
                <h2 class="accordion-header">
                    <button class="accordion-button" type="button"
                        data-bs-toggle="collapse"
                        data-bs-target="#p1">
                        O que é a ENGBET?
                    </button>
                </h2>
                <div id="p1" class="accordion-collapse collapse show">
                    <div class="accordion-body">
                        A ENGBET é uma plataforma de apostas académicas
                        focada em Programação, Redes de Computadores
                        e Robótica.
                    </div>
                </div>
            </div>

            <!-- PERGUNTA 2 -->
            <div class="accordion-item">
                <h2 class="accordion-header">
                    <button class="accordion-button collapsed" type="button"
                        data-bs-toggle="collapse"
                        data-bs-target="#p2">
                        Como criar uma conta?
                    </button>
                </h2>
                <div id="p2" class="accordion-collapse collapse">
                    <div class="accordion-body">
                        Clique em <strong>Criar Conta</strong> no menu ou
                        na página inicial e preencha os seus dados.
                    </div>
                </div>
            </div>

            <!-- PERGUNTA 3 -->
            <div class="accordion-item">
                <h2 class="accordion-header">
                    <button class="accordion-button collapsed" type="button"
                        data-bs-toggle="collapse"
                        data-bs-target="#p3">
                        Como funciona o saldo?
                    </button>
                </h2>
                <div id="p3" class="accordion-collapse collapse">
                    <div class="accordion-body">
                        O saldo é fictício nesta fase e pode ser
                        adicionado automaticamente para fins
                        educacionais.
                    </div>
                </div>
            </div>

            <!-- PERGUNTA 4 -->
            <div class="accordion-item">
                <h2 class="accordion-header">
                    <button class="accordion-button collapsed" type="button"
                        data-bs-toggle="collapse"
                        data-bs-target="#p4">
                        É permitido apostar dinheiro real?
                    </button>
                </h2>
                <div id="p4" class="accordion-collapse collapse">
                    <div class="accordion-body">
                        Não. A ENGBET é uma plataforma académica e
                        educativa, sem apostas com dinheiro real.
                    </div>
                </div>
            </div>

        </div>

    </div>

</asp:Content>
