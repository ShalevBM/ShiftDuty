<%@ Page Title="שיבוץ עובדים למשמרות" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Assignments.aspx.cs" Inherits="ShiftDuty.Web.AdminManage.Pages.Assignments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">שיבוץ עובדים למשמרות</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageActions" runat="server">
    <a href="<%: ResolveClientUrl("~/AdminManage/Pages/AssignmentsAddEdit.aspx") %>" class="btn btn-info">שיבוץ חדש</a>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainCnt" runat="server">
    <asp:GridView ID="gvAssign" runat="server" CssClass="table table-striped" AutoGenerateColumns="False" OnRowCommand="gvAssign_RowCommand"> <%-- גריד ידני ללא IsActive --%>
        <Columns> <%-- עמודות מוצגות --%>
            <asp:BoundField DataField="ShiftDate" HeaderText="תאריך" DataFormatString="{0:dd/MM/yyyy}" /> <%-- תאריך משמרת --%>
            <asp:BoundField DataField="TemplateName" HeaderText="תבנית" /> <%-- שם תבנית --%>
            <asp:BoundField DataField="StartTime" HeaderText="התחלה" /> <%-- שעת התחלה --%>
            <asp:BoundField DataField="EndTime" HeaderText="סיום" /> <%-- שעת סיום --%>
            <asp:BoundField DataField="EmployeeName" HeaderText="עובד" /> <%-- שם עובד --%>
            <asp:BoundField DataField="LocationName" HeaderText="מיקום" /> <%-- מיקום (אם קיים) --%>
            <asp:BoundField DataField="AssignedBy" HeaderText="שובץ ע&quot;י" /> <%-- מי שיבץ (קידוד גרשיים) --%>
            <asp:BoundField DataField="AssignedOn" HeaderText="זמן שיבוץ" DataFormatString="{0:dd/MM/yyyy HH:mm}" /> <%-- מועד השיבוץ --%>
            <asp:TemplateField HeaderText="ניהול"> <%-- פעולות --%>
                <ItemTemplate>
                    <a class="btn btn-sm btn-primary"
                       href='<%# ResolveClientUrl("~/AdminManage/Pages/AssignmentsAddEdit.aspx?id=" + Eval("Id")) %>'>עריכה</a> <%-- קישור לעריכה --%>
                    <asp:LinkButton ID="btnDel" runat="server" CssClass="btn btn-sm btn-danger"
                                    CommandName="Del" CommandArgument='<%# Eval("Id") %>'
                                    OnClientClick="return confirm('למחוק את השיבוץ?');">מחיקה</asp:LinkButton> <%-- מחיקה --%>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
