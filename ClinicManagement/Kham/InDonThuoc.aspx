<%@ Page Title="Đơn thuốc" Language="C#" AutoEventWireup="true" CodeBehind="InDonThuoc.aspx.cs" Inherits="ClinicManagement.Kham.InDonThuoc" %>
<%@ Import Namespace="ClinicManagement.Infrastructure" %>

<%-- Trang chỉ để xem và in: không dùng Site.Master, không có form vì không cần postback --%>
<!DOCTYPE html>

<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title><%: Page.Title %></title>
    <link href="~/Content/InDonThuoc.css" rel="stylesheet" />
    <link href="~/favicon.ico" rel="shortcut icon" type="image/x-icon" />
</head>
<body>
    <asp:Panel ID="pnlKhongTimThay" runat="server" Visible="false" CssClass="to-giay">
        <p>Không tìm thấy đơn thuốc hoặc bạn không có quyền xem.</p>
        <p><a runat="server" href="~/Kham/DanhSachCho">Về danh sách chờ khám</a></p>
    </asp:Panel>

    <asp:Panel ID="pnlDon" runat="server">
        <div class="thanh-nut">
            <button type="button" onclick="window.print()">In</button>
            <a href="<%: ResolveUrl("~/Kham/KhamBenh?id=" + LuotKham.LuotKhamId) %>">Về trang khám</a>
        </div>

        <main class="to-giay">
            <header>
                <strong>PHÒNG KHÁM MINI</strong><br />
                Số 1, đường Mẫu, TP. Cần Thơ (địa chỉ giả lập)
            </header>

            <h1>ĐƠN THUỐC</h1>
            <p class="ma-don">Mã đơn: <%: DonThuoc.DonThuocId %></p>

            <p>Họ tên: <strong><%: LuotKham.HoTenBenhNhan %></strong> (<%: LuotKham.MaBN %>)</p>
            <p>
                Ngày sinh: <%: LuotKham.NgaySinh.ToString("dd/MM/yyyy") %>
                (<%: DinhDang.TinhTuoi(LuotKham.NgaySinh, LuotKham.NgayKham) %> tuổi)
                <span class="cach">Giới tính: <%: LuotKham.GioiTinh %></span>
            </p>
            <p>Địa chỉ: <%: DiaChi ?? "Không có" %></p>
            <p>Số thẻ BHYT: <%: LuotKham.SoTheBHYT ?? "Không có" %></p>
            <p>Khoa: <%: LuotKham.TenKhoa %></p>
            <p>Chẩn đoán: <strong><%: LuotKham.ChanDoan %></strong> (<%: LuotKham.MaICD %>)</p>

            <table>
                <thead>
                    <tr>
                        <th>STT</th>
                        <th>Tên thuốc</th>
                        <th>Số lượng</th>
                        <th>Cách dùng</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptThuoc" runat="server" ItemType="ClinicManagement.Models.DongDonThuoc">
                        <ItemTemplate>
                            <tr>
                                <td><%# Container.ItemIndex + 1 %></td>
                                <td><%#: Item.TenThuoc %></td>
                                <td><%#: Item.SoLuong + " " + Item.DonViTinh.ToLower() %></td>
                                <td><%#: Item.CachDung %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

            <p>Lời dặn: <%: DonThuoc.LoiDan ?? "Không có" %></p>

            <div class="chu-ky">
                Ngày <%: DonThuoc.NgayKe.ToString("dd") %> tháng <%: DonThuoc.NgayKe.ToString("MM") %> năm <%: DonThuoc.NgayKe.Year %><br />
                <strong>Bác sĩ khám bệnh</strong>
                <div class="cho-ky"></div>
                <strong><%: LuotKham.TenBacSi %></strong>
            </div>

            <footer>Đơn minh họa, dữ liệu giả lập, không có giá trị sử dụng.</footer>
        </main>
    </asp:Panel>
</body>
</html>
