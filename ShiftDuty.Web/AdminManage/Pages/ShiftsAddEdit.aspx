<%@ Page Title="הוספה/עריכת משמרת" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true" CodeBehind="ShiftsAddEdit.aspx.cs" Inherits="ShiftDuty.Web.AdminManage.Pages.ShiftsAddEdit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">הוספה/עריכת משמרת</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainCnt" runat="server">
    <asp:HiddenField ID="hfId" runat="server" />
    <div class="card shadow">
        <div class="card-body row">
            <div class="form-group col-md-6">
                <label>תבנית משמרת</label>
                <asp:DropDownList ID="ddlTemplate" runat="server" CssClass="form-control" />
                <small class="form-text text-muted">השעות יילקחו מהתבנית.</small>
            </div>
            <div class="form-group col-md-6">
                <label>תאריך המשמרת</label>
                <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" placeholder="dd/MM/yyyy" />
            </div>
            <div class="form-group col-md-6">
                <label>מיקום (אופציונלי)</label>
                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group col-md-6">
                <label>הערות</label>
                <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
            </div>
            <div class="form-group col-md-12">
                <asp:CheckBox ID="chkIsActive" runat="server" Text="פעיל" />
            </div>
        </div>
        <div class="card-footer d-flex justify-content-between">
            <a href="<%: ResolveClientUrl("~/AdminManage/Pages/Shifts.aspx") %>" class="btn btn-secondary">חזרה לרשימה</a>
            <asp:Button ID="btnSave" runat="server" CssClass="btn btn-success" Text="שמירה" OnClick="btnSave_Click" />
        </div>
    </div>
</asp:Content>
