<%@ Page Title="" Language="C#" MasterPageFile="~/guest.Master" AutoEventWireup="true" CodeBehind="ex1.aspx.cs" Inherits="BCNS30869ms.week7.ex1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headcontent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="maincontent" runat="server">


    <div>
        <h3>List of Movies</h3>
        <asp:GridView
            ID="GrdView1"
            AutoGenerateColumns="false"
            AllowPaging="true"
            PageSize="2"
            OnPageIndexChanging="GrdView1_PageIndexChanging"
            CellPadding="20"
            runat="server">

            <Columns>
                <asp:ImageField DataImageUrlField="Poster"
                    DataImageUrlFormatString="~/images/{0}" HeaderText="Poster"
                    SortExpression="Poster"
                    ControlStyle-Width="100" />

                <asp:TemplateField HeaderText="Box Office Totals">
                    <ItemTemplate>
                        <h5>
                            <%# Eval("boxofficetotals", "{0:C}") %>
                        </h5>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="Director" HeaderText="Director" />

                <asp:HyperLinkField
                    DataTextField="Moviename"
                    DataNavigateUrlFields="Movie_ID"
                    DataNavigateUrlFormatString="~/Tutorial/week7/details.aspx?id={0}"
                    HeaderText="Read More" />

            </Columns>


        </asp:GridView>
    </div>


</asp:Content>
