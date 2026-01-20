<%@ Page Title="Contactos"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="Contactos.aspx.cs"
    Inherits="Casa_de_Apostas.Contactos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">

        <h2 class="mb-4">Contactos – ENGBET</h2>

        <p class="fs-5 mb-4">
            Precisa de ajuda ou tem alguma dúvida?
            Entre em contacto connosco através dos canais abaixo.
        </p>

        <div class="row">

            <!-- TELEFONE -->
            <div class="col-md-6 mb-3">
                <div class="card shadow-sm h-100">
                    <div class="card-body text-center">
                        <h5 class="card-title">📞 Telefone</h5>
                        <p class="card-text fs-5">
                            +244 933 255 519
                        </p>
                    </div>
                </div>
            </div>

            <!-- WHATSAPP -->
            <div class="col-md-6 mb-3">
                <div class="card shadow-sm h-100">
                    <div class="card-body text-center">
                        <h5 class="card-title">💬 WhatsApp</h5>
                        <p class="card-text">
                            Atendimento rápido via WhatsApp
                        </p>

                        <a href="https://wa.link/br8i98"
                           target="_blank"
                           class="btn btn-success">
                            Abrir WhatsApp
                        </a>
                    </div>
                </div>
            </div>

        </div>

        <!-- HORÁRIO -->
        <div class="alert alert-info text-center mt-4">
            Atendimento disponível de Segunda a Sexta,
            das 08h às 17h.
        </div>

    </div>

</asp:Content>
