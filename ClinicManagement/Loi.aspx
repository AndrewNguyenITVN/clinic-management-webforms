<%@ Page Title="Có lỗi" Language="C#" AutoEventWireup="true" CodeBehind="Loi.aspx.cs" Inherits="ClinicManagement.Loi" EnableViewState="false" %>

<%-- Không dùng Site.Master và không gọi database, để vẫn hiện được khi những phần đó bị lỗi --%>
<!DOCTYPE html>

<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title><%: TieuDe %> - Phòng khám mini</title>
    <webopt:bundlereference runat="server" path="~/Content/css" />
</head>
<body class="bg-light">
    <main class="container py-5">
        <div class="row justify-content-center">
            <div class="col-md-8 col-lg-6">
                <div class="card shadow-sm border-0">
                    <div class="card-body p-4 text-center">
                        <h1 class="h4 mb-3"><%: TieuDe %></h1>
                        <p><%: NoiDung %></p>
                        <% if (MaLoi != null) { %>
                        <p>Mã lỗi: <strong id="maLoi"><%: MaLoi %></strong></p>
                        <% } %>
                        <button type="button" class="btn btn-outline-secondary" onclick="history.back()">Quay lại</button>
                        <a class="btn btn-primary" href="<%: ResolveUrl("~/") %>">Về trang chủ</a>
                    </div>
                </div>
            </div>
        </div>
    </main>
</body>
</html>
