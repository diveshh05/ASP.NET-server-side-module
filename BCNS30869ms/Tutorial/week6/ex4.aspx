<%@ Page Title="" Language="C#" MasterPageFile="~/guest.Master" AutoEventWireup="true" CodeBehind="ex4.aspx.cs" Inherits="BCNS30869ms.Tutorial.week6.ex4" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headcontent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="maincontent" runat="server">

    <div class="floater">
        <h1>List of Movies and Box Office Totals: </h1>
        <asp:BulletedList
            ID="BulletedList1"
            runat="server">
        </asp:BulletedList>
    </div>


</asp:Content>
