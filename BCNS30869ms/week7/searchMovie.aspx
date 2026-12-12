<%@ Page Title="" Language="C#" MasterPageFile="~/guest.Master" AutoEventWireup="true" CodeBehind="searchMovie.aspx.cs" Inherits="BCNS30869ms.week7.searchMovie" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headcontent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="maincontent" runat="server">


    <div class="row">
        <div class="col-lg-4 bg-light">
            <h5>Search Movies </h5>
            <div class="my-3">
                <asp:TextBox ID="txtmovieid" Placeholder="Movie Id"
                    CssClass="form-control" OnTextChanged="txtmovieid_TextChanged" runat="server" AutoPostBack="true"></asp:TextBox>
            </div>
            <div class="my-3">
                <asp:TextBox ID="txtmovietitle" Placeholder="Movie Title"
                    CssClass="form-control" runat="server" AutoPostBack="true"></asp:TextBox>
            </div>
            <div class="my-3">
                <asp:TextBox ID="txtdirector" Placeholder="Director"
                    CssClass="form-control" runat="server" AutoPostBack="true"></asp:TextBox>
            </div>
            <div class="my-3">
                <asp:DropDownList ID="ddlcategory" CssClass="form-control"
                    runat="server" AutoPostBack="true">
                    <asp:ListItem>All Categories</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
        <div class="col-lg-5 offset-lg-1">
            <asp:GridView ID="gvs" runat="server" AutoGenerateColumns="false" CellPadding="10"
                CssClass="border border-0 mt-4 bg-light" HeaderStyle-HorizontalAlign="Center">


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
                        DataNavigateUrlFormatString="~/week7/details.aspx?id={0}"
                        HeaderText="Read More" />

                </Columns>

            </asp:GridView>
        </div>
    </div>



</asp:Content>
