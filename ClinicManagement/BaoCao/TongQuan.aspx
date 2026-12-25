<%@ Page Title="Báo cáo" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TongQuan.aspx.cs" Inherits="ClinicManagement.BaoCao.TongQuan" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-3">Báo cáo</h1>

    <%-- Dùng thẻ HTML thường thay cho control của Web Forms: trang này không postback, mọi việc do bao-cao.js làm --%>
    <div id="baoCao" data-url="<%: ResolveUrl("~/BaoCao/TongQuan.aspx/LaySoLieu") %>">
        <div class="row g-2 align-items-end mb-3">
            <div class="col-6 col-md-3">
                <label for="txtTuNgay" class="form-label">Từ ngày</label>
                <input type="date" id="txtTuNgay" class="form-control" value="<%: DateTime.Today.AddDays(-29).ToString("yyyy-MM-dd") %>" />
            </div>
            <div class="col-6 col-md-3">
                <label for="txtDenNgay" class="form-label">Đến ngày</label>
                <input type="date" id="txtDenNgay" class="form-control" value="<%: DateTime.Today.ToString("yyyy-MM-dd") %>" />
            </div>
            <div class="col-auto">
                <button type="button" id="btnXem" class="btn btn-primary">Xem</button>
            </div>
        </div>

        <div id="thongBaoLoi" class="alert alert-danger d-none" role="alert"></div>
        <p id="tongSoLuot" class="text-muted" aria-live="polite"></p>

        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body p-4">
                <h2 class="h5 mb-3">Lượt khám theo ngày</h2>
                <div class="khung-bieu-do"><canvas id="bieuDoNgay" role="img" aria-label="Biểu đồ đường: số lượt khám theo ngày"></canvas></div>
            </div>
        </div>

        <div class="row g-3">
            <div class="col-lg-5">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body p-4">
                        <h2 class="h5 mb-3">Lượt khám theo khoa</h2>
                        <div class="khung-bieu-do"><canvas id="bieuDoKhoa" role="img" aria-label="Biểu đồ cột: số lượt khám theo khoa"></canvas></div>
                    </div>
                </div>
            </div>
            <div class="col-lg-7">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body p-4">
                        <h2 class="h5 mb-3">10 thuốc được kê nhiều nhất</h2>
                        <div class="table-responsive">
                            <table class="table table-sm align-middle mb-0">
                                <thead>
                                    <tr>
                                        <th>Thuốc</th>
                                        <th class="text-end">Số đơn</th>
                                        <th class="text-end">Tổng số lượng</th>
                                    </tr>
                                </thead>
                                <tbody id="bangThuoc"></tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- jQuery đã được ScriptManager của Site.Master nạp trước đó --%>
    <script src="<%: ResolveUrl("~/Scripts/chart.umd.js") %>"></script>
    <script src="<%: ResolveUrl("~/Scripts/bao-cao.js") %>"></script>

</asp:Content>
