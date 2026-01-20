<%@ Page Title="Painel Admin"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="AdminPanel.aspx.cs"
    Inherits="Casa_de_Apostas.AdminPanel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<h2>Painel Administrativo</h2>
<hr />

<!-- AÇÕES DO ADMIN -->
<div class="row mb-4">
    <div class="col-md-6">
        <div class="card shadow-sm border-0">
            <div class="card-body text-center">
                <h5 class="card-title fw-bold">Administradores</h5>
                <p class="card-text text-muted">
                    Criar e gerir administradores do sistema
                </p>

                <asp:Button 
                    ID="btnAddAdmin" 
                    runat="server" 
                    Text="➕ Adicionar Administrador"
                    CssClass="btn btn-success w-100 fw-bold"
                    OnClick="btnAddAdmin_Click" />
            </div>
        </div>
    </div>

    <div class="col-md-6">
        <div class="card shadow-sm border-0">
            <div class="card-body text-center">
                <h5 class="card-title fw-bold">Jogos</h5>
                <p class="card-text text-muted">
                    Encerrar jogos e finalizar apostas
                </p>

                <asp:Button 
                    ID="btnEncerrarJogo" 
                    runat="server" 
                    Text="⛔ Encerrar Jogo"
                    CssClass="btn btn-danger w-100 fw-bold"
                    OnClick="btnEncerrarJogo_Click" />
            </div>
        </div>
    </div>
</div>

    <hr />

<!-- ESTATÍSTICAS RÁPIDAS -->
<div class="row mb-4">
    <div class="col-md-3">
        <div class="card text-center">
            <div class="card-body">
                <h5>Total Apostadores</h5>
                <asp:Label ID="lblTotalApostadores" runat="server" CssClass="fs-4 fw-bold">0</asp:Label>
            </div>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card text-center">
            <div class="card-body">
                <h5>Total Jogos</h5>
                <asp:Label ID="lblTotalJogos" runat="server" CssClass="fs-4 fw-bold">0</asp:Label>
            </div>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card text-center">
            <div class="card-body">
                <h5>Saques Pendentes</h5>
                <asp:Label ID="lblSaquesPendentes" runat="server" CssClass="fs-4 fw-bold">0</asp:Label>
            </div>
        </div>
    </div>
    <div class="col-md-3">
        <div class="card text-center">
            <div class="card-body">
                <h5>Total Saldo Apostadores</h5>
                <asp:Label ID="lblTotalSaldo" runat="server" CssClass="fs-4 fw-bold">0.00</asp:Label>
            </div>
        </div>
    </div>
</div>

<hr />

    <!-- GRID SAQUES -->
<h4>Saques Pendentes</h4>
<asp:GridView ID="gvSaques" runat="server" AutoGenerateColumns="False" CssClass="table table-striped"
    OnRowCommand="gvSaques_RowCommand" OnSelectedIndexChanged="gvSaques_SelectedIndexChanged">
    <Columns>
        <asp:BoundField DataField="TransacaoId" HeaderText="ID" />
        <asp:BoundField DataField="Apostador" HeaderText="Apostador" />
        <asp:BoundField DataField="Valor" HeaderText="Valor (AOA)" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="DataTransacao" HeaderText="Data" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
        <asp:TemplateField HeaderText="Ações">
            <ItemTemplate>
                <asp:Button ID="btnAprovar" runat="server" CommandName="Aprovar" CommandArgument='<%# Eval("TransacaoId") %>'
                    Text="Aprovar" CssClass="btn btn-success btn-sm" />
                <asp:Button ID="btnRejeitar" runat="server" CommandName="Rejeitar" CommandArgument='<%# Eval("TransacaoId") %>'
                    Text="Rejeitar" CssClass="btn btn-danger btn-sm" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

<hr />

<!-- CRIAR / EDITAR CAMPEONATO -->
<div class="card mb-4">
    <div class="card-header">Criar / Editar Campeonato</div>
    <div class="card-body">
        <div class="row g-2">
            <div class="col-md-3">
                <asp:TextBox ID="txtNomeCampeonato" runat="server" CssClass="form-control" Placeholder="Nome do Campeonato" />
            </div>
            <div class="col-md-3">
                <asp:TextBox ID="txtPaisCampeonato" runat="server" CssClass="form-control" Placeholder="País" />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnCriarCampeonato" runat="server" Text="Criar" CssClass="btn btn-primary w-100"
                    OnClick="btnCriarCampeonato_Click" />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnEditarCampeonato" runat="server" Text="Editar Selecionado" CssClass="btn btn-warning w-100"
                    OnClick="btnEditarCampeonato_Click" />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnRemoverCampeonato" runat="server" Text="Remover Selecionado" CssClass="btn btn-danger w-100"
                    OnClick="btnRemoverCampeonato_Click" />
            </div>
        </div>
        <div class="mt-2">
            <asp:DropDownList ID="ddlCampeonatos" runat="server" CssClass="form-select" />
        </div>
    </div>
</div>

<!-- GRID CAMPEONATOS -->
<h4>Campeonatos</h4>
<asp:GridView ID="gvCampeonatos" runat="server" AutoGenerateColumns="False" CssClass="table table-striped" SelectedIndexChanged="gvCampeonatos_SelectedIndexChanged">
    <Columns>
        <asp:BoundField DataField="CampeonatoId" HeaderText="ID" />
        <asp:BoundField DataField="Nome" HeaderText="Nome" />
        <asp:BoundField DataField="Pais" HeaderText="País" />
        <asp:BoundField DataField="Ativo" HeaderText="Ativo" />
    </Columns>
</asp:GridView>

<hr />

<!-- CRIAR / EDITAR JOGO -->
<div class="card mb-4">
    <div class="card-header">Criar / Editar Jogo</div>
    <div class="card-body">
        <div class="row g-2">
            <div class="col-md-3">
                <asp:DropDownList ID="ddlCampeonatosJogos" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-2">
                <asp:TextBox ID="txtEquipaCasa" runat="server" CssClass="form-control" Placeholder="Equipa Casa" />
            </div>
            <div class="col-md-2">
                <asp:TextBox ID="txtEquipaFora" runat="server" CssClass="form-control" Placeholder="Equipa Fora" />
            </div>
            <div class="col-md-1">
                <asp:TextBox ID="txtOddCasa" runat="server" CssClass="form-control" Placeholder="Casa" />
            </div>
            <div class="col-md-1">
                <asp:TextBox ID="txtOddEmpate" runat="server" CssClass="form-control" Placeholder="Empate" />
            </div>
            <div class="col-md-1">
                <asp:TextBox ID="txtOddFora" runat="server" CssClass="form-control" Placeholder="Fora" />
            </div>
            <div class="col-md-2">
                <asp:TextBox ID="txtDataJogo" runat="server" CssClass="form-control" Placeholder="yyyy-MM-dd HH:mm" />
            </div>
            <div class="col-md-2 mt-2">
                <asp:Button ID="btnCriarJogo" runat="server" Text="Criar" CssClass="btn btn-success w-100" OnClick="btnCriarJogo_Click" />
            </div>
            <div class="col-md-2 mt-2">
                <asp:Button ID="btnEditarJogo" runat="server" Text="Editar Selecionado" CssClass="btn btn-warning w-100" OnClick="btnEditarJogo_Click" />
            </div>
            <div class="col-md-2 mt-2">
                <asp:Button ID="btnRemoverJogo" runat="server" Text="Remover Selecionado" CssClass="btn btn-danger w-100" OnClick="btnRemoverJogo_Click" />
            </div>
        </div>
    </div>
</div>

<!-- GRID JOGOS -->
<h4>Jogos</h4>
<asp:GridView ID="gvJogos" runat="server" AutoGenerateColumns="False" CssClass="table table-striped" SelectedIndexChanged="gvJogos_SelectedIndexChanged">
    <Columns>
        <asp:BoundField DataField="JogoId" HeaderText="ID" />
        <asp:BoundField DataField="Campeonato" HeaderText="Campeonato" />
        <asp:BoundField DataField="EquipaCasa" HeaderText="Casa" />
        <asp:BoundField DataField="EquipaFora" HeaderText="Fora" />
        <asp:BoundField DataField="OddCasa" HeaderText="Odd Casa" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="OddEmpate" HeaderText="Odd Empate" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="OddFora" HeaderText="Odd Fora" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="DataJogo" HeaderText="Data" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
        <asp:BoundField DataField="Estado" HeaderText="Estado" />
    </Columns>
</asp:GridView>

<hr />

<!-- GRID TRANSACOES -->
<h4>Transações</h4>
<asp:GridView ID="gvTransacoes" runat="server" AutoGenerateColumns="False" CssClass="table table-striped">
    <Columns>
        <asp:BoundField DataField="TransacaoId" HeaderText="ID" />
        <asp:BoundField DataField="Apostador" HeaderText="Apostador" />
        <asp:BoundField DataField="Tipo" HeaderText="Tipo" />
        <asp:BoundField DataField="Valor" HeaderText="Valor" DataFormatString="{0:N2}" />
        <asp:BoundField DataField="DataTransacao" HeaderText="Data" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
    </Columns>
</asp:GridView>

    <hr />

<!-- FILTROS -->
<div class="row mb-3">
    <div class="col-md-3">
        <asp:TextBox ID="txtFiltroApostador" runat="server" CssClass="form-control" Placeholder="Filtrar apostador" />
    </div>
    <div class="col-md-2">
        <asp:Button ID="btnFiltrarApostador" runat="server" Text="Filtrar" CssClass="btn btn-primary"
            OnClick="btnFiltrarApostador_Click" />
    </div>
</div>

<!-- GRID APOSTADORES -->
<h4>Apostadores</h4>
<asp:GridView ID="gvApostadores" runat="server" AutoGenerateColumns="False" CssClass="table table-striped">
    <Columns>
        <asp:BoundField DataField="ApostadorId" HeaderText="ID" />
        <asp:BoundField DataField="Nome" HeaderText="Nome" />
        <asp:BoundField DataField="Email" HeaderText="Email" />
        <asp:BoundField DataField="Telefone" HeaderText="Telefone" />
        <asp:BoundField DataField="EstadoConta" HeaderText="Estado" />
    </Columns>
</asp:GridView>

<hr />

</asp:Content>

