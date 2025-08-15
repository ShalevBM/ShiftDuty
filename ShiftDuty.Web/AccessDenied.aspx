<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AccessDenied.aspx.cs" Inherits="ShiftDuty.Web.AccessDenied" %>
<!DOCTYPE html>
<html lang="he" dir="rtl">
<head runat="server"><meta charset="utf-8" /><title>אין הרשאה</title></head>
<body>
    <form id="form1" runat="server">
        <div style="font-family:Arial;max-width:560px;margin:60px auto;background:#fff;padding:24px;border-radius:12px;box-shadow:0 6px 20px rgba(0,0,0,.08)">
            <h2 style="margin-top:0">אין לך הרשאה</h2>
            <p>אין לך הרשאה לצפות בעמוד זה.</p>
            <a href="<%: ResolveClientUrl("~/Login.aspx") %>">חזור להתחברות</a>
        </div>
    </form>
</body>
</html>
