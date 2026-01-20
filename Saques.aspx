<%@ Page Title="Solicitar Saque"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="Saques.aspx.cs"
    Inherits="Casa_de_Apostas.Saques" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<div class="d-flex justify-content-end mb-3">
    <asp:Button ID="btnHistorico"
        runat="server"
        Text="Histórico de Saques"
        CssClass="btn btn-outline-primary"
        OnClick="btnHistorico_Click" />
</div>


<div class="container mt-4" style="max-width:600px">

    <div class="card shadow">
        <div class="card-header bg-dark text-white">
            <h5 class="mb-0">Solicitar Saque</h5>
        </div>

        <div class="card-body">

            <asp:Label ID="lblMensagem" runat="server"></asp:Label>

            <!-- Saldo -->
            <div class="mb-3">
                <label class="form-label fw-bold">Saldo disponível</label>
                <asp:Label ID="lblSaldo" runat="server" CssClass="form-control bg-light"></asp:Label>
            </div>

            <!-- Valor -->
            <div class="mb-3">
                <label class="form-label">Valor do saque (AOA)</label>
                <asp:TextBox ID="txtValor" runat="server" CssClass="form-control" />
            </div>

            <hr />

            <h6 class="fw-bold">Dados Bancários (IBAN)</h6>

            <!-- IBAN -->
            <div class="mb-3">
                <label class="form-label">IBAN</label>
                <asp:TextBox ID="txtIBAN" runat="server" CssClass="form-control"
                    Placeholder="AO06 0006 0000 0000 0000 0000 0" />
            </div>

            <!-- Titular -->
            <div class="mb-3">
                <label class="form-label">Nome do Titular</label>
                <asp:TextBox ID="txtTitular" runat="server" CssClass="form-control" />
            </div>

            <!-- Botão -->
            <div class="d-grid">
                <asp:Button ID="btnSolicitar" runat="server"
                    Text="Solicitar Saque"
                    CssClass="btn btn-success"
                    OnClick="btnSolicitar_Click" />
            </div>

        </div>
    </div>

</div>

</asp:Content>
