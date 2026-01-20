<%@ Page Title="Histórico de Saques"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="HistoricoSaque.aspx.cs"
    Inherits="Casa_de_Apostas.HistoricoSaque" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5">

        <h3 class="mb-4 text-center">Histórico de Saques</h3>

        <asp:GridView ID="gvSaques"
            runat="server"
            CssClass="table table-bordered table-striped"
            AutoGenerateColumns="False"
            EmptyDataText="Nenhum saque encontrado.">

            <Columns>

                <asp:BoundField DataField="Valor"
                    HeaderText="Valor"
                    DataFormatString="{0:N2} Kz" />

                <asp:BoundField DataField="Metodo"
                    HeaderText="Método" />

                <asp:BoundField DataField="Estado"
                    HeaderText="Estado" />

                <asp:BoundField DataField="DataPedido"
                    HeaderText="Data do Pedido"
                    DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                <asp:BoundField DataField="DataProcessamento"
                    HeaderText="Processado em"
                    DataFormatString="{0:dd/MM/yyyy HH:mm}" />

            </Columns>

        </asp:GridView>

    </div>

</asp:Content>
