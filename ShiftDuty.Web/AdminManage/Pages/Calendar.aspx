<%@ Page Title="לוח משמרות" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.Master"
    AutoEventWireup="true" CodeBehind="Calendar.aspx.cs"
    Inherits="ShiftDuty.Web.AdminManage.Pages.Calendar" %> <%-- דף לוח שנה --%>

<asp:Content ID="ContentTitle" ContentPlaceHolderID="PageTitle" runat="server">לוח משמרות</asp:Content> <%-- כותרת עמוד --%>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainCnt" runat="server"> <%-- תוכן מרכזי --%>

    <asp:Literal ID="lblMsg" runat="server" EnableViewState="false"></asp:Literal> <%-- הודעות Bootstrap --%>

    <div class="card shadow mb-3"> <%-- כרטיס עליון לניווט וסינון --%>
        <div class="card-body">
            <div class="row align-items-end"> <%-- שורת פקדים --%>

                <div class="col-md-4"> <%-- ניווט חודש --%>
                    <div class="d-flex align-items-center">
                        <asp:LinkButton ID="btnPrev" runat="server" CssClass="btn btn-light mr-2"
                            OnClick="btnPrev_Click">« חודש קודם</asp:LinkButton>
                        <asp:Label ID="lblMonthTitle" runat="server" CssClass="h5 mb-0 ml-3 mr-3"></asp:Label>
                        <asp:LinkButton ID="btnNext" runat="server" CssClass="btn btn-light ml-2"
                            OnClick="btnNext_Click">חודש הבא »</asp:LinkButton>
                    </div>
                </div>

                <div class="col-md-3"> <%-- סינון לפי עובד --%>
                    <label>עובד</label>
                    <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control"></asp:DropDownList>
                </div>

                <div class="col-md-3"> <%-- סינון לפי מיקום --%>
                    <label>מיקום</label>
                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control"></asp:DropDownList>
                </div>

                <div class="col-md-2"> <%-- כפתורי פעולה --%>
                    <asp:Button ID="btnApply" runat="server" CssClass="btn btn-primary btn-block" Text="החל סינון"
                        OnClick="btnApply_Click" />
                </div>

            </div>
        </div>
    </div>

    <div class="card shadow"> <%-- כרטיס הלוח עצמו --%>
        <div class="card-body">
            <asp:PlaceHolder ID="phCalendar" runat="server"></asp:PlaceHolder> <%-- לכאן מוזרק ה-HTML של הלוח --%>
        </div>
    </div>

    <asp:HiddenField ID="hfYear" runat="server" />
    <asp:HiddenField ID="hfMonth" runat="server" />

</asp:Content>
