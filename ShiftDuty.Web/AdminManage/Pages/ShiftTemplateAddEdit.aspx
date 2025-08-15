<%@ Page Title="תבנית משמרת" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true" CodeBehind="ShiftTemplateAddEdit.aspx.cs" Inherits="ShiftDuty.Web.AdminManage.Pages.ShiftTemplateAddEdit" %>
<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="PageTitle" runat="server">תבנית משמרת</asp:Content>
<asp:Content ID="ContentBreadcrumb" ContentPlaceHolderID="Breadcrumb" runat="server">תבניות משמרת / הוספה/עריכה</asp:Content>
<asp:Content ID="ContentActions" ContentPlaceHolderID="PageActions" runat="server">
    <a href="<%: ResolveClientUrl("~/AdminManage/Pages/ShiftTemplates.aspx") %>" class="btn btn-secondary">חזרה לרשימה</a>
</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainCnt" runat="server">
    <asp:HiddenField ID="hfId" runat="server" /> <!-- מזהה GUID לעריכה -->
    <div class="card shadow">
        <div class="card-body">
            <div class="form-row">
                <div class="form-group col-md-6">
                    <label for="txtName">שם תבנית</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" CssClass="text-danger" ErrorMessage="שם תבנית חובה" Display="Dynamic" />
                </div>
                <div class="form-group col-md-3">
                    <label for="txtStart">שעת התחלה (HH:mm)</label>
                    <asp:TextBox ID="txtStart" runat="server" CssClass="form-control" placeholder="08:00"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvStart" runat="server" ControlToValidate="txtStart" CssClass="text-danger" ErrorMessage="שעת התחלה חובה" Display="Dynamic" />
                </div>
                <div class="form-group col-md-3">
                    <label for="txtEnd">שעת סיום (HH:mm)</label>
                    <asp:TextBox ID="txtEnd" runat="server" CssClass="form-control" placeholder="16:00"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvEnd" runat="server" ControlToValidate="txtEnd" CssClass="text-danger" ErrorMessage="שעת סיום חובה" Display="Dynamic" />
                </div>
            </div>

            <div class="form-row">
                <div class="form-group col-md-3">
                    <div class="custom-control custom-switch">
                        <asp:CheckBox ID="chkActive" runat="server" CssClass="custom-control-input" />
                        <label class="custom-control-label" for="chkActive">פעיל</label>
                    </div>
                </div>
            </div>

            <asp:ValidationSummary ID="valSummary" runat="server" CssClass="text-danger" />

            <div class="mt-3">
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="שמור" OnClick="btnSave_Click" />
                <a class="btn btn-light" href="<%: ResolveClientUrl("~/AdminManage/Pages/ShiftTemplates.aspx") %>">ביטול</a>
            </div>

            <asp:Label ID="lblMsg" runat="server" CssClass="mt-3 d-block"></asp:Label> <!-- הודעה למשתמש -->
        </div>
    </div>
</asp:Content>
