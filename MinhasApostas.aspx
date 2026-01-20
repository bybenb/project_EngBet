<%@ Page Title="Minhas Apostas"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="MinhasApostas.aspx.cs"
    Inherits="Casa_de_Apostas.MinhasApostas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5">

        <h3 class="mb-4 text-center">Minhas Apostas</h3>

        <asp:Label ID="lblMensagem" runat="server"></asp:Label>

        <asp:GridView ID="gvApostas" runat="server" CssClass="table table-striped table-hover"
            AutoGenerateColumns="false" EmptyDataText="Nenhuma aposta encontrada"
            OnRowDataBound="gvApostas_RowDataBound">
    
            <Columns>
                <asp:BoundField DataField="Campeonato" HeaderText="Campeonato" />
                <asp:BoundField DataField="Jogo" HeaderText="Jogo" />
                <asp:BoundField DataField="Escolha" HeaderText="Escolha" />
                <asp:BoundField DataField="Odd" HeaderText="Odd" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="Valor" HeaderText="Valor (AOA)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="PossivelGanho" HeaderText="Possível Ganho (AOA)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
                <asp:BoundField DataField="DataAposta" HeaderText="Data" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            </Columns>

        </asp:GridView>


    </div>

</asp:Content>
