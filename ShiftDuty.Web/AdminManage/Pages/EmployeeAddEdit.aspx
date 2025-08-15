<%@ Page Title="עובד - הוספה/עריכה" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true"
    CodeBehind="EmployeeAddEdit.aspx.cs" Inherits="ShiftDuty.Web.AdminManage.Pages.EmployeeAddEdit" %> <%-- דף עריכת עובד --%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"> <%-- אזור head --%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainCnt" runat="server"> <%-- תוכן --%>
    <h1 class="mb-4">עובד – הוספה/עריכה</h1> <%-- כותרת --%>

    <asp:ValidationSummary ID="valSum" runat="server" CssClass="text-danger" /> <%-- תקציר שגיאות ולידציה --%>

    <div class="row"> <%-- פריסת טופס --%>
        <div class="col-md-6"> <%-- חצי עמוד --%>
            <div class="form-group">
                <label>שם מלא</label> <%-- תווית --%>
                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" /> <%-- שדה שם מלא --%>
                <asp:RequiredFieldValidator ID="reqFullName" runat="server" ControlToValidate="txtFullName" ErrorMessage="שם מלא חובה" CssClass="text-danger" Display="Dynamic" /> <%-- ולידציית חובה --%>
            </div>

            <div class="form-group">
                <label>טלפון</label> <%-- תווית --%>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" /> <%-- שדה טלפון --%>
            </div>

            <div class="form-group">
                <label>אימייל</label> <%-- תווית --%>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" /> <%-- שדה אימייל --%>
            </div>

            <div class="form-group">
                <label>מחלקה</label> <%-- תווית --%>
                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control" AppendDataBoundItems="true"> <%-- רשימת מחלקות --%>
                    <asp:ListItem Text="-- בחר מחלקה --" Value="" /> <%-- פריט ריק התחלתי --%>
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label>תפקיד</label> <%-- תווית --%>
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control" AppendDataBoundItems="true"> <%-- רשימת תפקידים --%>
                    <asp:ListItem Text="-- בחר תפקיד --" Value="" /> <%-- פריט ריק התחלתי --%>
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label>תאריך תחילת עבודה</label> <%-- תווית --%>
                <asp:TextBox ID="txtHireDate" runat="server" CssClass="form-control" placeholder="yyyy-mm-dd" /> <%-- שדה תאריך טקסטואלי --%>
            </div>

            <div class="form-group form-check">
                <asp:CheckBox ID="chkActive" runat="server" CssClass="form-check-input" Checked="true" /> <%-- תיבת סימון פעיל --%>
                <label class="form-check-label" for="chkActive">פעיל</label> <%-- תווית ל-Active --%>
            </div>

            <div class="form-group">
                <label>הערות</label> <%-- תווית --%>
                <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" /> <%-- שדה הערות --%>
            </div>

            <asp:Button ID="btnSave" runat="server" Text="שמירה" CssClass="btn btn-success" OnClick="btnSave_Click" /> <%-- כפתור שמירה --%>
            <a href="<%: ResolveClientUrl("~/AdminManage/Pages/Employees.aspx") %>" class="btn btn-secondary">חזרה</a> <%-- חזרה לרשימה --%>
        </div>
    </div>
</asp:Content>
<%--  --%>