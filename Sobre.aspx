<%@ Page Title="Sobre"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="Sobre.aspx.cs"
    Inherits="Casa_de_Apostas.Sobre" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">

        <h2 class="mb-4">Sobre a ENGBET</h2>

        <div class="row align-items-center mb-5">
            <div class="col-md-7">
                <p class="fs-5">
                    A <strong>ENGBET</strong> é uma plataforma inovadora de
                    apostas académicas criada com o objetivo de unir
                    <strong>tecnologia</strong>, <strong>educação</strong>
                    e <strong>competição saudável</strong>.
                </p>

                <p>
                    Diferente das casas de apostas tradicionais, a ENGBET
                    foca-se em áreas técnicas como
                    <strong>Programação</strong>,
                    <strong>Redes de Computadores</strong> e
                    <strong>Robótica</strong>, promovendo o conhecimento
                    e o raciocínio lógico.
                </p>
            </div>

            <div class="col-md-5 text-center">
                <div class="p-4 bg-light rounded shadow-sm">
                    <h5>🎯 Missão</h5>
                    <p>
                        Incentivar o aprendizado tecnológico através
                        de desafios e apostas educativas.
                    </p>
                </div>
            </div>
        </div>

        <!-- VALORES -->
        <div class="row text-center mb-5">

            <div class="col-md-4 mb-3">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">📚 Educação</h5>
                        <p class="card-text">
                            Apostar no conhecimento é apostar
                            no futuro.
                        </p>
                    </div>
                </div>
            </div>

            <div class="col-md-4 mb-3">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">⚖️ Ética</h5>
                        <p class="card-text">
                            Plataforma segura, justa e
                            sem apostas financeiras reais.
                        </p>
                    </div>
                </div>
            </div>

            <div class="col-md-4 mb-3">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">🚀 Inovação</h5>
                        <p class="card-text">
                            Tecnologia aplicada à aprendizagem
                            e à competição.
                        </p>
                    </div>
                </div>
            </div>

        </div>

        <!-- AVISO -->
        <div class="alert alert-warning text-center">
            <strong>Atenção:</strong> A ENGBET é um sistema académico
            e educativo. Não envolve apostas com dinheiro real.
        </div>

    </div>

</asp:Content>
