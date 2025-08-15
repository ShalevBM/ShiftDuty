<%@ Page Title="ניהול עובדים" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true"
    CodeBehind="Employees.aspx.cs" Inherits="ShiftDuty.Web.AdminManage.Pages.Employees" %> <%-- דף WebForms עם מאסטר וקוד-מאחורי --%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"> <%-- אזור head של המאסטר --%>
    <style> .action-col { width: 180px; } </style> <%-- עיצוב קטן לעמודת הפעולות --%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainCnt" runat="server"> <%-- אזור תוכן מרכזי --%>
    <h1 class="mb-4">ניהול עובדים</h1> <%-- כותרת עמוד --%>

    <a href="<%: ResolveClientUrl("~/AdminManage/Pages/EmployeeAddEdit.aspx") %>" class="btn btn-info mb-3">הוספת עובד</a> <%-- כפתור מעבר להוספת עובד --%>

    <asp:GridView ID="gvEmployees" runat="server" CssClass="table table-bordered table-striped table-hover"
        AutoGenerateColumns="false" DataKeyNames="Id" OnRowCommand="gvEmployees_RowCommand"> <%-- GridView ללא יצירת עמודות אוטומטית עם מפתח Id ואירוע פקודות --%>

        <Columns> <%-- הגדרת עמודות ידנית --%>
            <asp:BoundField DataField="FullName" HeaderText="שם מלא" /> <%-- שם העובד --%>
            <asp:BoundField DataField="Phone" HeaderText="טלפון" /> <%-- טלפון --%>
            <asp:BoundField DataField="Email" HeaderText="אימייל" /> <%-- אימייל --%>
            <asp:BoundField DataField="DepartmentName" HeaderText="מחלקה" /> <%-- שם מחלקה מה-Join --%>
            <asp:BoundField DataField="RoleName" HeaderText="תפקיד" /> <%-- שם תפקיד מה-Join --%>
            <asp:CheckBoxField DataField="IsActive" HeaderText="פעיל" ReadOnly="true" /> <%-- האם פעיל כתיבה בלבד --%>

            <asp:TemplateField HeaderText="ניהול" ItemStyle-CssClass="action-col"> <%-- עמודת פעולות --%>
                <ItemTemplate> <%-- תבנית תא --%>
                    <a class="btn btn-sm btn-primary"
                       href='<%# ResolveClientUrl("~/AdminManage/Pages/EmployeeAddEdit.aspx?id=" + Eval("Id")) %>'>עריכה</a> <%-- קישור לעריכת העובד --%>
                    <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger"
                        CommandName="Del" CommandArgument='<%# Eval("Id") %>'
                        OnClientClick="return confirm('למחוק את העובד הזה?');">מחיקה</asp:LinkButton> <%-- כפתור מחיקה עם אישור --%>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
