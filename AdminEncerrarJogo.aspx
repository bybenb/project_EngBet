<%@ Page Title="Encerrar Jogo"
    Language="C#"
    MasterPageFile="~/MasterPagePrincipal.master"
    AutoEventWireup="true"
    CodeFile="AdminEncerrarJogo.aspx.cs"
    Inherits="Casa_de_Apostas.AdminEncerrarJogo" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<h3>Encerrar Jogo</h3>

<asp:DropDownList ID="ddlJogos" runat="server" CssClass="form-select mb-2" />

<asp:DropDownList ID="ddlResultado" runat="server" CssClass="form-select mb-2">
    <asp:ListItem Text="Casa" />
    <asp:ListItem Text="Empate" />
    <asp:ListItem Text="Fora" />
</asp:DropDownList>

<asp:Button ID="btnEncerrar" runat="server"
    CssClass="btn btn-danger"
    Text="Encerrar Jogo"
    OnClick="btnEncerrar_Click" />

<asp:Label ID="lblMsg" runat="server" />

</asp:Content>
