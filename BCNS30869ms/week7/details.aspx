<%@ Page Title="" Language="C#" MasterPageFile="~/guest.Master" AutoEventWireup="true" CodeBehind="details.aspx.cs" Inherits="BCNS30869ms.week7.details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headcontent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="maincontent" runat="server">


    <asp:DetailsView ID="DetailsView1" AutoGenerateRows="false" runat="server" Height="50px" Width="125px">

        <Fields>
            
            <asp:ImageField DataImageUrlField="Poster"
                DataImageUrlFormatString="~/images/{0}" 
                SortExpression="Poster"
                ControlStyle-Width="100" />

            <asp:TemplateField>
                
                <ItemTemplate>
                    <strong>
                        <%# Eval("moviename") %>
                    </strong>
                    <br />
                    <em>
                        <%# Eval("Description") %>
                    </em>
                </ItemTemplate>

            </asp:TemplateField>

            <asp:CheckBoxField DataField="status"/>

            <asp:ButtonField Text="Subscribe" ControlStyle-CssClass="btn btn-outline-warning"/>

            <asp:CommandField 
                ControlStyle-CssClass="btn btn-success fa-pull-right m-1" 
                ShowDeleteButton="True" ShowEditButton="True" ShowSelectButton="True"/>


        </Fields>

    </asp:DetailsView>


</asp:Content>
