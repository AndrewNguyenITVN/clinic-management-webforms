<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ClinicManagement._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-1">Tổng quan hôm nay</h1>
    <p class="text-muted"><asp:Literal ID="litNgay" runat="server" /></p>

    <div class="row g-3">
        <div class="col-md-4">
            <div class="card h-100 shadow-sm border-0 border-start border-4 border-primary">
                <div class="card-body">
                    <div class="text-muted">Lượt khám hôm nay</div>
                    <div class="display-5 fw-semibold"><asp:Literal ID="litLuotKhamHomNay" runat="server" /></div>
                    <div class="small text-muted">Không tính lượt đã hủy</div>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card h-100 shadow-sm border-0 border-start border-4 border-warning">
                <div class="card-body">
                    <div class="text-muted">Đang chờ khám</div>
                    <div class="display-5 fw-semibold"><asp:Literal ID="litDangCho" runat="server" /></div>
                    <div class="small text-muted">Trong ngày hôm nay</div>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card h-100 shadow-sm border-0 border-start border-4 border-success">
                <div class="card-body">
                    <div class="text-muted">Bệnh nhân mới</div>
                    <div class="display-5 fw-semibold"><asp:Literal ID="litBenhNhanMoi" runat="server" /></div>
                    <div class="small text-muted">Đăng ký trong tháng này</div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
