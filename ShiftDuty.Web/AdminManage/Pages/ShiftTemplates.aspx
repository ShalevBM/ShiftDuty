<%@ Page Title="תבניות משמרת" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true" CodeBehind="ShiftTemplates.aspx.cs" Inherits="ShiftDuty.Web.AdminManage.Pages.ShiftTemplates" %>
<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="PageTitle" runat="server">תבניות משמרת</asp:Content>
<asp:Content ID="ContentBreadcrumb" ContentPlaceHolderID="Breadcrumb" runat="server">תבניות משמרת</asp:Content>
<asp:Content ID="ContentActions" ContentPlaceHolderID="PageActions" runat="server">
    <a href="<%: ResolveClientUrl("~/AdminManage/Pages/ShiftTemplateAddEdit.aspx") %>" class="btn btn-primary">הוספת תבנית</a>
</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainCnt" runat="server">
    <div class="card shadow">
        <div class="card-body">
            <asp:GridView ID="gvTemplates" runat="server"
                CssClass="table table-bordered table-striped table-hover"
                AutoGenerateColumns="False"
                DataKeyNames="Id"
                OnRowCommand="gvTemplates_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Name" HeaderText="שם תבנית" />
                    <asp:BoundField DataField="StartTimeStr" HeaderText="שעת התחלה" />
                    <asp:BoundField DataField="EndTimeStr" HeaderText="שעת סיום" />
                    <asp:BoundField DataField="DurationHours" HeaderText="שעות" DataFormatString="{0:0.##}" />
                    <asp:CheckBoxField DataField="IsActive" HeaderText="פעיל" ReadOnly="True" />
                    <asp:TemplateField HeaderText="ניהול">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-info"
                                CommandName="editRow" CommandArgument='<%# Eval("Id") %>'>עריכה</asp:LinkButton>
                            <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger"
                                CommandName="deleteRow" CommandArgument='<%# Eval("Id") %>'
                                OnClientClick="return confirm('למחוק את התבנית?');">מחיקה</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>אין תבניות משמרת עדיין.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
