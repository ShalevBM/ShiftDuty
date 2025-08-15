<%@ Page Title="ניהול משמרות" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Shifts.aspx.cs" Inherits="ShiftDuty.Web.AdminManage.Pages.Shifts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"><%-- CSS/JS ייעודי לראש העמוד --%>
    <link rel="stylesheet" href="<%: ResolveClientUrl("~/AdminManage/css/dataTables.bootstrap4.css") %>" /><%-- קישור ל-CSS של הדאטה-טייבל --%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitle" runat="server">ניהול משמרות</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="PageActions" runat="server">
    <a href="<%: ResolveClientUrl("~/AdminManage/Pages/ShiftsAddEdit.aspx") %>" class="btn btn-info">הוספת משמרת</a>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="MainCnt" runat="server">
    <asp:GridView ID="gvShifts" runat="server" CssClass="table table-bordered table-striped table-hover"
        AutoGenerateColumns="False" DataKeyNames="Id" OnRowCommand="gvShifts_RowCommand">
        <Columns>
            <asp:BoundField DataField="ShiftDate" HeaderText="תאריך" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="TemplateName" HeaderText="תבנית" />
            <asp:TemplateField HeaderText="שעות">
                <ItemTemplate>
                    <%# string.Format("{0:hh\\:mm}-{1:hh\\:mm}", Eval("StartTime"), Eval("EndTime")) %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="LocationName" HeaderText="מיקום" />
            <asp:BoundField DataField="Notes" HeaderText="הערות" />
            <asp:CheckBoxField DataField="IsActive" HeaderText="פעיל" />
            <asp:TemplateField HeaderText="ניהול">
                <ItemTemplate>
                    <a class="btn btn-sm btn-primary" href='<%# ResolveClientUrl("~/AdminManage/Pages/ShiftsAddEdit.aspx?id=" + Eval("Id")) %>'>עריכה</a>
                    <asp:LinkButton ID="btnDel" runat="server" CssClass="btn btn-sm btn-danger" CommandName="Del" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('למחוק את המשמרת?');">מחיקה</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
