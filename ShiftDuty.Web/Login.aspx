<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ShiftDuty.Web.Login" %> <!-- דף לוגין בשורש -->

<!doctype html> <!-- HTML5 -->
<html lang="he" dir="rtl"> <!-- עברית ו-RTL -->
<head runat="server"> <!-- מאפשר ResolveClientUrl -->
    <meta charset="utf-8" /> <!-- קידוד תווים -->
    <meta name="viewport" content="width=device-width, initial-scale=1" /> <!-- רספונסיביות -->
    <title>כניסה למערכת</title> <!-- כותרת הדף -->

    <!-- (אופציונלי) אם קיימים אצלך – ישפר טיפוגרפיה וסידור -->
    <link rel="stylesheet" href="<%: ResolveClientUrl("~/css/app-light.css") %>" /> <!-- TinyDash (לא חובה) -->
    <link rel="stylesheet" href="<%: ResolveClientUrl("~/css/feather.css") %>" />   <!-- אייקונים (לא חובה) -->

    <style>
        /* ===== בסיס עיצוב כללי ===== */
        :root { --bg:#0ea5e9; --bg2:#6366f1; --card:#ffffff; --muted:#6b7280; --text:#0f172a; --primary:#4f46e5; --primary-600:#4338ca; }
        *{ box-sizing:border-box; } /* קופסה תקינה */
        html,body{ height:100%; }   /* גובה מלא */
        body{
            margin:0; /* בלי שוליים */
            font-family: 'Overpass', system-ui, -apple-system, Segoe UI, Roboto, 'Helvetica Neue', Arial, 'Noto Sans Hebrew', 'Segoe UI Emoji', 'Segoe UI Symbol'; /* גופן נעים */
            color:var(--text); /* צבע טקסט */
            /* גרדיאנט רקע עדין */
            background: radial-gradient(1200px 800px at 100% -10%, rgba(255,255,255,.35) 0%, rgba(255,255,255,0) 60%),
                        linear-gradient(135deg, var(--bg) 0%, var(--bg2) 100%);
        }

        /* ===== פריסת מרכז מסך ===== */
        .wrap{ display:flex; align-items:center; justify-content:center; height:100%; padding:24px; } /* מרכז אנכי/אופקי */
        .card{
            width:100%; max-width:430px; /* רוחב הכרטיס */
            background:var(--card); border-radius:16px; /* פינות מעוגלות */
            box-shadow: 0 10px 30px rgba(2,6,23,.25); /* צל יפה */
            overflow:hidden; /* בלי גלישה */
        }

        /* ===== אזור עליון עם לוגו/שם ===== */
        .card-head{
            display:flex; align-items:center; justify-content:space-between; /* פריסה */
            padding:18px 20px; background:linear-gradient(90deg, rgba(79,70,229,.08), rgba(14,165,233,.08)); /* רקע עדין */
            border-bottom:1px solid rgba(15,23,42,.06); /* קו תחתון */
        }
        .brand{
            display:flex; align-items:center; gap:10px; /* מרווח בין לוגו לטקסט */
            font-weight:800; letter-spacing:.2px; /* מודרני */
        }
        .logo{
            width:42px; height:42px; border-radius:12px; /* אייקון */
            display:grid; place-items:center; color:#fff;
            background:linear-gradient(135deg, var(--primary), var(--bg2));
            box-shadow:0 6px 16px rgba(79,70,229,.35);
        }
        .brand small{ display:block; color:var(--muted); font-weight:600; font-size:.8rem; }

        /* ===== גוף הכרטיס ===== */
        .card-body{ padding:22px; }
        .title{ margin:0 0 6px 0; font-size:1.35rem; font-weight:800; } /* כותרת "התחברות" */
        .subtitle{ margin:0 0 18px 0; color:var(--muted); font-size:.95rem; } /* תת-כותרת */

        /* ===== טופס ===== */
        .form-group{ margin-bottom:14px; } /* מרווח בין שדות */
        .label{ display:block; margin-bottom:6px; font-weight:700; font-size:.9rem; } /* תווית */
        .tb{
            width:100%; padding:12px 14px; border:1px solid #e5e7eb; border-radius:10px; /* שדה קלט */
            font-size:1rem; outline:none; background:#fff;
            transition: border-color .15s ease, box-shadow .15s ease;
        }
        .tb:focus{ border-color:var(--primary); box-shadow:0 0 0 4px rgba(79,70,229,.12); } /* פוקוס יפה */

        .row-inline{ display:flex; align-items:center; justify-content:space-between; gap:12px; margin-top:6px; } /* שורה עם צ'קבוקס וכפתור */
        .remember{ display:flex; align-items:center; gap:8px; color:var(--muted); font-size:.9rem; } /* "השאר אותי מחובר" */

        .btn{
            display:inline-flex; align-items:center; justify-content:center; gap:8px;
            width:100%; padding:12px 16px; border:0; border-radius:10px; cursor:pointer;
            color:#fff; background:linear-gradient(135deg, var(--primary), var(--primary-600));
            box-shadow:0 10px 18px rgba(67,56,202,.35); font-weight:800; letter-spacing:.2px;
            transition: transform .06s ease, filter .2s ease;
        }
        .btn:hover{ filter:brightness(1.06); }
        .btn:active{ transform: translateY(1px); }

        /* הודעת שגיאה/מידע */
        .msg{ margin:6px 0 10px; min-height:20px; font-weight:700; color:#dc2626; } /* שגיאה באדום */

        /* פוטר קטן */
        .card-foot{ padding:14px 20px; border-top:1px solid rgba(15,23,42,.06); color:var(--muted); font-size:.85rem; display:flex; justify-content:space-between; align-items:center; }
        .hint{ font-size:.85rem; color:var(--muted); }
    </style>
</head>

<body>
<form id="form1" runat="server"> <!-- טופס ASP.NET כדי שפקדים יעבדו -->
    <div class="wrap"> <!-- מרכז המסך -->
        <div class="card"> <!-- כרטיס הלוגין -->

            <!-- ראש כרטיס: לוגו + שם המערכת -->
            <div class="card-head">
                <div class="brand"> <!-- בלוק מותג -->
                    <div class="logo"> <!-- לוגו ריבועי -->
                        <!-- אפשר להחליף ל-SVG שלך -->
                        <span class="fe fe-zap"></span> <!-- אייקון Feather אם קיים -->
                    </div>
                    <div> <!-- טקסט ליד הלוגו -->
                        <div>ShiftDuty</div> <!-- שם מערכת -->
                        <small>ניהול משמרות</small> <!-- תיאור קצר -->
                    </div>
                </div>
                <div class="hint">ברוך הבא</div> <!-- טקסט קטן -->
            </div>

            <!-- גוף הכרטיס -->
            <div class="card-body">
                <h1 class="title">התחברות למערכת</h1> <!-- כותרת -->
                <p class="subtitle">נא להזין שם משתמש וסיסמה.</p> <!-- תת-כותרת -->

                <asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label> <!-- הודעות מהשרת -->

                <div class="form-group"> <!-- שם משתמש -->
                    <label for="txtUser" class="label">שם משתמש</label> <!-- תווית -->
                    <asp:TextBox ID="txtUser" runat="server" CssClass="tb" placeholder="לדוגמה: admin" /> <!-- קלט -->
                </div>

                <div class="form-group"> <!-- סיסמה -->
                    <label for="txtPass" class="label">סיסמה</label> <!-- תווית -->
                    <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="tb" placeholder="••••••" /> <!-- קלט -->
                </div>

                <div class="row-inline"> <!-- שורה תחתונה של הטופס -->
                    <label class="remember"><input type="checkbox" id="cbRemember" /> השאר אותי מחובר</label> <!-- צ'קבוקס (לא ממומש כרגע) -->
                </div>

                <div class="form-group" style="margin-top:14px;"> <!-- כפתור כניסה -->
                    <asp:Button ID="btnLogin" runat="server" CssClass="btn" Text="כניסה" OnClick="btnLogin_Click" /> <!-- מפעיל את הקוד מאחורי -->
                </div>
            </div>

            <!-- פוטר הכרטיס -->
            <div class="card-foot">
                <span>© <%= DateTime.Now.Year %> ShiftDuty</span> <!-- שנת זכויות -->
                <a href="#" style="text-decoration:none; color:var(--muted);">תמיכה</a> <!-- לינק קטן (לא חובה) -->
            </div>
        </div>
    </div>
</form>
</body>
</html>
