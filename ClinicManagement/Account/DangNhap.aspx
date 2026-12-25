<%@ Page Title="Đăng nhập" Language="C#" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="ClinicManagement.Account.DangNhap" %>

<!DOCTYPE html>

<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng nhập - Phòng khám mini</title>
    <webopt:bundlereference runat="server" path="~/Content/css" />
    <link href="~/favicon.ico" rel="shortcut icon" type="image/x-icon" />
</head>
<body class="bg-light">
    <%-- defaultbutton: nhấn Enter trong ô nhập cũng là bấm nút Đăng nhập --%>
    <form id="frmDangNhap" runat="server" defaultbutton="btnDangNhap">
        <main class="container py-5">
            <div class="row justify-content-center">
                <div class="col-sm-10 col-md-7 col-lg-5 col-xl-4">
                    <div class="card shadow-sm border-0">
                        <div class="card-body p-4">
                            <h1 class="h4 mb-1">Phòng khám mini</h1>
                            <p class="text-muted">Đăng nhập để tiếp tục</p>

                            <asp:Panel ID="pnlKhongCoQuyen" runat="server" Visible="false" EnableViewState="false" CssClass="alert alert-warning" role="alert">
                                Tài khoản của bạn không có quyền vào trang này.
                                <a runat="server" href="~/" class="alert-link">Về trang chủ</a>
                                hoặc đăng nhập bằng tài khoản khác.
                            </asp:Panel>
                            <asp:Panel ID="pnlLoi" runat="server" Visible="false" EnableViewState="false" CssClass="alert alert-danger" role="alert">
                                <asp:Literal ID="litLoi" runat="server" Mode="Encode" EnableViewState="false" />
                            </asp:Panel>

                            <div class="mb-3">
                                <asp:Label runat="server" AssociatedControlID="txtTenDangNhap" CssClass="form-label">Tên đăng nhập</asp:Label>
                                <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" MaxLength="50" autocomplete="username" autofocus="autofocus" />
                                <asp:RequiredFieldValidator ID="rfvTenDangNhap" runat="server" ControlToValidate="txtTenDangNhap"
                                    ErrorMessage="Vui lòng nhập tên đăng nhập." CssClass="text-danger small" Display="Dynamic" />
                            </div>
                            <div class="mb-4">
                                <asp:Label runat="server" AssociatedControlID="txtMatKhau" CssClass="form-label">Mật khẩu</asp:Label>
                                <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" autocomplete="current-password" />
                                <asp:RequiredFieldValidator ID="rfvMatKhau" runat="server" ControlToValidate="txtMatKhau"
                                    ErrorMessage="Vui lòng nhập mật khẩu." CssClass="text-danger small" Display="Dynamic" />
                            </div>
                            <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" CssClass="btn btn-primary w-100" OnClick="btnDangNhap_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </main>
    </form>
</body>
</html>
