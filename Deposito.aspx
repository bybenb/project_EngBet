<%@ Page Title="Depósito"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="Deposito.aspx.cs"
    Inherits="Casa_de_Apostas.Deposito" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5" style="max-width: 400px;">

        <div class="card shadow-sm">
            <div class="card-body">

                <h4 class="text-center mb-4">Depositar Saldo</h4>

                <div class="mb-3">
                    <label class="form-label">Valor (AOA)</label>
                    <asp:TextBox ID="txtValor"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Ex: 5000" />
                </div>

                <div class="mb-3">
                    <label class="form-label">Método de Pagamento</label>
                    <asp:DropDownList ID="ddlMetodo"
                        runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="Escolha..." Value="" />
                        <asp:ListItem Text="Multicaixa Express" />
                        <asp:ListItem Text="Transferência Bancária" />
                        <asp:ListItem Text="Carteira Móvel" />
                    </asp:DropDownList>
                </div>

                <div class="d-grid">
                    <asp:Button ID="btnDepositar"
                        runat="server"
                        Text="Depositar"
                        CssClass="btn btn-success"
                        OnClick="btnDepositar_Click" />
                </div>

            </div>
        </div>

    </div>

</asp:Content>
