<%@ Page Title="שיבוץ חדש / עריכת שיבוץ" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true" CodeBehind="AssignmentsAddEdit.aspx.cs" Inherits="ShiftDuty.Web.AdminManage.Pages.AssignmentsAddEdit" %> <%-- הגדרות הדף --%>

<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">שיבוץ חדש / עריכת שיבוץ</asp:Content> <%-- כותרת העמוד --%>

<asp:Content ID="Content2" ContentPlaceHolderID="MainCnt" runat="server"> <%-- תוכן מרכזי --%>
    <asp:HiddenField ID="hfId" runat="server" /> <%-- מזהה שיבוץ חבוי לעריכה --%>

    <!-- אזור הודעות -->
    <asp:Literal ID="lblMsg" runat="server" EnableViewState="false"></asp:Literal> <%-- מציג הודעות Bootstrap מה-code behind --%>

    <div class="card shadow"> <%-- כרטיס תצוגה --%>
        <div class="card-body row"> <%-- גוף הכרטיס ברשת עמודות --%>

            <div class="form-group col-md-6"> <%-- בחירת משמרת --%>
                <label>משמרת</label> <%-- תווית --%>
                <asp:DropDownList ID="ddlShift" runat="server" CssClass="form-control"></asp:DropDownList> <%-- רשימת משמרות --%>
                <small class="form-text text-muted">השם כולל תאריך, תבנית ושעות.</small> <%-- טקסט עזרה --%>
            </div>

            <div class="form-group col-md-6"> <%-- בחירת עובד --%>
                <label>עובד</label> <%-- תווית --%>
                <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control"></asp:DropDownList> <%-- רשימת עובדים --%>
            </div>

            <div class="form-group col-md-6"> <%-- הערות --%>
                <label>הערות</label> <%-- תווית --%>
                <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox> <%-- תיבת טקסט מרובת שורות --%>
            </div>

            <div class="form-group col-md-6"> <%-- מי שיבץ --%>
                <label>שובץ ע"י</label> <%-- תווית --%>
                <asp:TextBox ID="txtAssignedBy" runat="server" CssClass="form-control"></asp:TextBox> <%-- תיבת טקסט --%>
            </div>

            <div class="form-group col-md-6"> <%-- תאריך/שעת שיבוץ --%>
                <label for="txtAssignedAt">תאריך ושעת שיבוץ</label> <%-- תווית --%>
                <asp:TextBox ID="txtAssignedAt" runat="server" CssClass="form-control"></asp:TextBox> <%-- קלט זמן --%>
                <small class="form-text text-muted">פורמט מומלץ: dd/MM/yyyy HH:mm. ריק = עכשיו.</small> <%-- טקסט עזרה --%>
            </div>

        </div> <%-- /card-body --%>

        <div class="card-footer d-flex justify-content-between"> <%-- אזור כפתורים --%>
            <a href="<%: ResolveClientUrl("~/AdminManage/Pages/Assignments.aspx") %>" class="btn btn-secondary">חזרה לרשימה</a> <%-- חזרה --%>
            <asp:Button ID="btnSave" runat="server" CssClass="btn btn-success" Text="שמירה" OnClick="btnSave_Click" /> <%-- שמירה --%>
        </div>
    </div>
</asp:Content>
