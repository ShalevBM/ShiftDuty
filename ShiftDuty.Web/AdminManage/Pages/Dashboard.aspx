<%@ Page Title="דאשבורד עובדים" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ShiftDuty.Web.Employee.Pages.Dashboard" %>
  <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        (function () {
            function addScript(src, onload) { var s = document.createElement('script'); s.src = src; s.onload = onload; document.head.appendChild(s); }

            function initTiny() {
                try { tinymce.remove('#<%= txtNote.ClientID %>'); } catch (e) { }
                tinymce.init({
                    selector: '#<%= txtNote.ClientID %>',
                    height: 280,
                    directionality: 'rtl',
                    menubar: false, branding: false, promotion: false,
                    forced_root_block: 'p',
                    plugins: 'directionality lists link image table code charmap autolink',
                    toolbar: 'undo redo | bold italic underline | alignright aligncenter alignleft | bullist numlist | link image table | ltr rtl | removeformat | code',
                    content_style: 'body{font-size:16px;line-height:1.7;}',
                    setup: function (ed) { ed.on('init', function () { ed.getBody().setAttribute('dir', 'rtl'); }); }
                });
            }

            function boot() {
                if (window.tinymce && typeof tinymce.init === 'function') { initTiny(); return; }
                // קודם מקומי
                addScript('<%= ResolveClientUrl("~/AdminManage/js/tinymce/tinymce.min.js") %>', function () {
                    if (window.tinymce) { initTiny(); }
                    else { // פולבאק ל-CDN אם מקומי לא נטען
                        addScript('https://cdn.tiny.cloud/1/no-api-key/tinymce/7/tinymce.min.js', initTiny);
                    }
                });
            }

            document.addEventListener('DOMContentLoaded', boot);

            if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                    if (window.tinymce && typeof tinymce.init === 'function') { initTiny(); }
                });
            }
        })();
    </script>

    <!-- שאר ה-CSS כמו בסעיף 1 -->
    <style>
        #<%= txtNote.ClientID %> { width:100%; min-height:280px; }
        .tox.tox-tinymce { width:100% !important; }
        .week-grid { display:grid; grid-template-columns:repeat(7,1fr); gap:12px; }
        .day-card { background:#fff; border:1px solid #e5e7eb; border-radius:12px; padding:10px; box-shadow:0 1px 3px rgba(0,0,0,.06); }
        .day-header { display:flex; justify-content:space-between; align-items:baseline; margin-bottom:8px; }
        .day-title { font-weight:700; }
        .shift-group { border-top:1px dashed #e5e7eb; padding-top:6px; margin-top:6px; }
        .shift-title { font-size:.95rem; font-weight:600; margin-bottom:4px; }
        .shift-item { background:#f1f5f9; border-radius:8px; padding:6px 8px; margin-bottom:6px; }
        .shift-item strong { font-weight:700; }
        .legend { font-size:.9rem; color:#64748b; }
        .note-image      { max-width:100%; width:560px; height:auto; border-radius:8px; box-shadow:0 1px 3px rgba(0,0,0,.15); }
        .note-image-wrap { display:flex; align-items:center; gap:12px; flex-wrap:wrap; }
        @media (max-width:1200px){ .week-grid{ grid-template-columns:repeat(3,1fr);} }
        @media (max-width:768px){ .week-grid{ grid-template-columns:1fr;} }
    </style>
</asp:Content>


<asp:Content ID="ContentTitle" ContentPlaceHolderID="PageTitle" runat="server">
    דאשבורד עובדים
</asp:Content>

<asp:Content ID="ContentBreadcrumb" ContentPlaceHolderID="Breadcrumb" runat="server">
    בית / דאשבורד עובדים
</asp:Content>

<asp:Content ID="ContentActions" ContentPlaceHolderID="PageActions" runat="server">
    <asp:Button ID="btnPrevWeek" runat="server" CssClass="btn btn-light" Text="&larr; שבוע קודם" OnClick="btnPrevWeek_Click" />
    <asp:Button ID="btnNextWeek" runat="server" CssClass="btn btn-light" Text="שבוע הבא &rarr;" OnClick="btnNextWeek_Click" />
</asp:Content>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainCnt" runat="server">
    <asp:HiddenField ID="hfWeekStart" runat="server" />

    <div class="card shadow-sm mb-3"><div class="card-body">
        <div class="d-flex justify-content-between align-items-center">
            <h4 class="mb-0">משמרות לפי שבוע: <asp:Label ID="lblWeekRange" runat="server" /></h4>
            <span class="legend">קבוצות: בוקר · צהריים · לילה</span>
        </div>
    </div></div>

    <asp:PlaceHolder ID="phWeek" runat="server"></asp:PlaceHolder>

    <div class="card shadow-sm mt-4">
        <div class="card-body">
            <h5 class="mb-3">הערות ועדכונים לשבוע</h5>

            <asp:TextBox ID="txtNote" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>

            <div class="mt-3">
                <label class="form-label">העלאת תמונה (אופציונלי)</label>
                <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control-file" />

                <div class="note-image-wrap mt-2">
                    <asp:Image ID="imgPreview" runat="server" CssClass="note-image d-block" Visible="false" />
                    <asp:Button ID="btnDeleteImage" runat="server" CssClass="btn btn-outline-danger btn-sm" Text="מחק תמונה" OnClick="btnDeleteImage_Click" />
                </div>
            </div>

            <asp:Button ID="btnSaveNote" runat="server" CssClass="btn btn-primary mt-3" Text="שמור הערה/תמונה" OnClick="btnSaveNote_Click" />
            <asp:Label ID="lblMsg" runat="server" CssClass="d-block mt-2"></asp:Label>
        </div>
    </div>
</asp:Content>
