<%@ Page Title="Apostar"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="Apostar.aspx.cs"
    Inherits="Casa_de_Apostas.Apostar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<div class="d-flex justify-content-end mb-3">
    <asp:Button ID="btnMinhasApostas"
        runat="server"
        Text="Minhas Apostas"
        CssClass="btn btn-outline-primary"
        OnClick="btnMinhasApostas_Click" />
</div>


    <!-- HIDDEN FIELDS -->
    <asp:HiddenField ID="hfJogo" runat="server" />
    <asp:HiddenField ID="hfEscolha" runat="server" />
    <asp:HiddenField ID="hfOdd" runat="server" />

    <div class="container mt-4">

        <h4 class="mb-3 fw-bold">Apostas</h4>

        <asp:Label ID="lblMensagem" runat="server"></asp:Label>

        <!-- LISTA DE JOGOS -->
        <asp:Repeater ID="rptJogos" runat="server">
            <ItemTemplate>

                <!-- CAMPEONATO -->
                <div class="bg-light px-3 py-2 fw-bold small text-uppercase border">
                    <%# Eval("Campeonato") %>
                </div>

                <!-- JOGO -->
                <div class="row align-items-center border-bottom py-3 px-2">

                    <!-- INFO JOGO -->
                    <div class="col-md-6 col-12">
                        <div class="fw-semibold">
                            <%# Eval("EquipaCasa") %> vs <%# Eval("EquipaFora") %>
                        </div>
                        <div class="text-muted small">
                            <%# Eval("DataJogo", "{0:dd/MM/yyyy HH:mm}") %>
                        </div>
                    </div>

                    <!-- ODDS -->
                    <div class="col-md-6 col-12 mt-2 mt-md-0">
                        <div class="row text-center g-2">

                            <!-- CASA -->
                            <div class="col-4">
                                <asp:Button runat="server"
    Text='<%# Eval("OddCasa", "{0:0.00}") %>'
    CssClass='<%# ClasseOdd(Eval("JogoId"), "Casa") %>'
    CommandArgument='<%# Eval("JogoId") + "|" + Eval("EquipaCasa") + "|" + Eval("EquipaFora") + "|Casa|" + Eval("OddCasa", "{0:0.00}") %>'
    OnClick="SelecionarOdd" />

                            </div>

                            <!-- EMPATE -->
                            <div class="col-4">
                                <asp:Button runat="server"
    Text='<%# Eval("OddEmpate", "{0:0.00}") %>'
    CssClass='<%# ClasseOdd(Eval("JogoId"), "Empate") %>'
    CommandArgument='<%# Eval("JogoId") + "|" + Eval("EquipaCasa") + "|" + Eval("EquipaFora") + "|Empate|" + Eval("OddEmpate", "{0:0.00}") %>'
    OnClick="SelecionarOdd" />

                            </div>

                            <!-- FORA -->
                            <div class="col-4">
                                <asp:Button runat="server"
    Text='<%# Eval("OddFora", "{0:0.00}") %>'
    CssClass='<%# ClasseOdd(Eval("JogoId"), "Fora") %>'
    CommandArgument='<%# Eval("JogoId") + "|" + Eval("EquipaCasa") + "|" + Eval("EquipaFora") + "|Fora|" + Eval("OddFora", "{0:0.00}") %>'
    OnClick="SelecionarOdd" />

                            </div>

                        </div>
                    </div>

                </div>

            </ItemTemplate>
        </asp:Repeater>

        <!-- BILHETE -->
        <h5 class="mt-4">FICHA</h5>

            <asp:Repeater ID="rptBilhete" runat="server">
                <ItemTemplate>
                    <div class="border p-2 mb-2">
                        <b><%# Eval("Jogo") %></b><br />
                        <%# Eval("Escolha") %> | Odd <%# Eval("Odd") %>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <div class="mt-3">
                Odd Total: <b><asp:Label ID="lblOddTotal" runat="server" Text="0.00" /></b><br />
                Ganho: <b><asp:Label ID="lblGanho" runat="server" Text="0.00" /></b>
            </div>

            <asp:TextBox ID="txtValor" runat="server"
                CssClass="form-control mt-2"
                AutoPostBack="true"
                OnTextChanged="txtValor_TextChanged"
                placeholder="Valor da aposta" />

            <asp:Button ID="btnConfirmar" runat="server"
                CssClass="btn btn-success w-100 mt-2"
                Text="Confirmar Aposta"
                OnClick="btnConfirmar_Click" />

        </div>


<style>
    .odd-btn {
        font-weight: 600;
        border-radius: 6px;
    }

    .odd-btn.selected {
        background-color: #198754 !important;
        color: #fff !important;
        border-color: #198754 !important;
    }
</style>


</asp:Content>
