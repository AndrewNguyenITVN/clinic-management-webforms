<%@ Page Title="Báo cáo" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TongQuan.aspx.cs" Inherits="ClinicManagement.BaoCao.TongQuan" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-3">Báo cáo</h1>

    <%-- Nút Xem do bao-cao.js xử lý, không postback. Nút Xuất Excel postback, vì trình duyệt cần nhận về một file.
         ClientIDMode="Static": giữ nguyên id để bao-cao.js tìm được ô ngày --%>
    <div id="baoCao" data-url="<%: ResolveUrl("~/BaoCao/TongQuan.aspx/LaySoLieu") %>">
        <div class="row g-2 align-items-end mb-3">
            <div class="col-6 col-md-3">
                <asp:Label runat="server" AssociatedControlID="txtTuNgay" CssClass="form-label">Từ ngày</asp:Label>
                <asp:TextBox ID="txtTuNgay" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="form-control" />
            </div>
            <div class="col-6 col-md-3">
                <asp:Label runat="server" AssociatedControlID="txtDenNgay" CssClass="form-label">Đến ngày</asp:Label>
                <asp:TextBox ID="txtDenNgay" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="form-control" />
            </div>
            <div class="col-auto">
                <button type="button" id="btnXem" class="btn btn-primary">Xem</button>
                <%-- UseSubmitBehavior="false": nhấn Enter trong ô ngày không tự tải file --%>
                <asp:Button ID="btnXuatExcel" runat="server" Text="Xuất Excel" CssClass="btn btn-outline-primary" UseSubmitBehavior="false" OnClick="btnXuatExcel_Click" />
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
