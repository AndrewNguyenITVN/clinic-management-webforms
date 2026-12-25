<%@ Page Title="Thuốc" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Thuoc.aspx.cs" Inherits="ClinicManagement.QuanTri.QuanLyThuoc" %>
<%@ Import Namespace="ClinicManagement.Services" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="h3 mb-3">Thuốc</h1>

    <asp:Panel ID="pnlThem" runat="server" DefaultButton="btnThem" CssClass="card border-0 shadow-sm mb-3">
        <div class="card-body p-4">
            <h2 class="h5 mb-3">Thêm thuốc</h2>
            <div class="row g-3">
                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="txtTenThuoc" CssClass="form-label">Tên thuốc <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtTenThuoc" runat="server" CssClass="form-control" MaxLength="150" placeholder="Paracetamol 500mg" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvTenThuoc" runat="server" ControlToValidate="txtTenThuoc" ValidationGroup="ThemThuoc"
                        ErrorMessage="Vui lòng nhập tên thuốc." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="txtHoatChat" CssClass="form-label">Hoạt chất <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtHoatChat" runat="server" CssClass="form-control" MaxLength="150" placeholder="Paracetamol" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvHoatChat" runat="server" ControlToValidate="txtHoatChat" ValidationGroup="ThemThuoc"
                        ErrorMessage="Vui lòng nhập hoạt chất." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtDonViTinh" CssClass="form-label">Đơn vị tính <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtDonViTinh" runat="server" CssClass="form-control" MaxLength="20" placeholder="Viên" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvDonViTinh" runat="server" ControlToValidate="txtDonViTinh" ValidationGroup="ThemThuoc"
                        ErrorMessage="Vui lòng nhập đơn vị tính." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtDonGia" CssClass="form-label">Đơn giá (đ) <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtDonGia" runat="server" CssClass="form-control" MaxLength="11" placeholder="1.500" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="rfvDonGia" runat="server" ControlToValidate="txtDonGia" ValidationGroup="ThemThuoc"
                        ErrorMessage="Vui lòng nhập đơn giá." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revDonGia" runat="server" ControlToValidate="txtDonGia" ValidationGroup="ThemThuoc"
                        ErrorMessage="Nhập số nguyên đồng, ví dụ 1500 hoặc 1.500." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtTonKho" CssClass="form-label">Tồn kho <span class="text-danger">*</span></asp:Label>
                    <asp:TextBox ID="txtTonKho" runat="server" CssClass="form-control" TextMode="Number" />
                    <asp:RequiredFieldValidator ID="rfvTonKho" runat="server" ControlToValidate="txtTonKho" ValidationGroup="ThemThuoc"
                        ErrorMessage="Vui lòng nhập tồn kho." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RangeValidator ID="rgvTonKho" runat="server" ControlToValidate="txtTonKho" ValidationGroup="ThemThuoc" Type="Integer"
                        ErrorMessage="Tồn kho phải là số nguyên, không âm." CssClass="text-danger small" Display="Dynamic" />
                </div>
            </div>
            <div class="mt-3">
                <asp:Button ID="btnThem" runat="server" Text="Thêm thuốc" CssClass="btn btn-success" OnClick="btnThem_Click" ValidationGroup="ThemThuoc" />
            </div>
        </div>
    </asp:Panel>

    <div class="d-flex justify-content-between align-items-center mb-2">
        <span class="text-muted"><asp:Literal ID="litKetQua" runat="server" Mode="Encode" /></span>
        <asp:CheckBox ID="chkSapHet" runat="server" Text="Chỉ xem thuốc sắp hết" AutoPostBack="true" CausesValidation="false" OnCheckedChanged="chkSapHet_CheckedChanged" CssClass="o-chon" />
    </div>

    <div class="table-responsive bg-white shadow-sm rounded">
        <%-- DataKeyNames giữ TonKho lúc bảng được nạp, để khi lưu biết kho có bị thay đổi trong lúc đang sửa không --%>
        <asp:GridView ID="grvThuoc" runat="server" AutoGenerateColumns="false" ItemType="ClinicManagement.Models.Thuoc" DataKeyNames="ThuocId,TenThuoc,TonKho"
            OnRowEditing="grvThuoc_RowEditing" OnRowCancelingEdit="grvThuoc_RowCancelingEdit" OnRowUpdating="grvThuoc_RowUpdating"
            CssClass="table table-hover align-middle mb-0" GridLines="None" EmptyDataText="Không có thuốc nào.">
            <EmptyDataRowStyle CssClass="text-center text-muted" />
            <Columns>
                <asp:BoundField DataField="TenThuoc" HeaderText="Tên thuốc" ReadOnly="true" />
                <asp:BoundField DataField="HoatChat" HeaderText="Hoạt chất" ReadOnly="true" />
                <asp:BoundField DataField="DonViTinh" HeaderText="Đơn vị" ReadOnly="true" />
                <asp:TemplateField HeaderText="Đơn giá">
                    <HeaderStyle CssClass="text-end" />
                    <ItemStyle CssClass="text-end text-nowrap" />
                    <ItemTemplate><%#: Item.DonGia.ToString("N0") %> đ</ItemTemplate>
                    <EditItemTemplate>
                        <%-- Panel có DefaultButton: nhấn Enter là bấm Lưu của dòng này, không phải nút Thêm thuốc ở trên --%>
                        <asp:Panel runat="server" DefaultButton="btnLuu">
                            <asp:TextBox ID="txtSuaDonGia" runat="server" Text='<%# Item.DonGia.ToString("0.##") %>' MaxLength="11"
                                CssClass="form-control form-control-sm text-end o-sua" aria-label="Đơn giá" autocomplete="off" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSuaDonGia" ValidationGroup="SuaThuoc"
                                ErrorMessage="Nhập đơn giá." CssClass="text-danger small" Display="Dynamic" />
                            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtSuaDonGia" ValidationGroup="SuaThuoc"
                                ValidationExpression="<%# ThuocService.MauDonGia %>" ErrorMessage="Ví dụ 1500 hoặc 1.500." CssClass="text-danger small" Display="Dynamic" />
                        </asp:Panel>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tồn kho">
                    <HeaderStyle CssClass="text-end" />
                    <ItemStyle CssClass="text-end text-nowrap" />
                    <ItemTemplate>
                        <asp:PlaceHolder runat="server" Visible="<%# ThuocService.LaSapHet(Item) %>"><span class="badge text-bg-warning me-1">Sắp hết</span></asp:PlaceHolder>
                        <%#: Item.TonKho.ToString("N0") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Panel runat="server" DefaultButton="btnLuu">
                            <asp:TextBox ID="txtSuaTonKho" runat="server" Text="<%# Item.TonKho %>" TextMode="Number"
                                CssClass="form-control form-control-sm text-end o-sua" aria-label="Tồn kho" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSuaTonKho" ValidationGroup="SuaThuoc"
                                ErrorMessage="Nhập tồn kho." CssClass="text-danger small" Display="Dynamic" />
                            <asp:RangeValidator runat="server" ControlToValidate="txtSuaTonKho" ValidationGroup="SuaThuoc" Type="Integer"
                                MinimumValue="0" MaximumValue="<%# ThuocService.TonKhoToiDa %>" ErrorMessage="Số nguyên, không âm." CssClass="text-danger small" Display="Dynamic" />
                        </asp:Panel>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemStyle CssClass="text-nowrap" />
                    <%-- CommandName Edit, Update, Cancel là tên có sẵn: GridView tự gọi RowEditing, RowUpdating, RowCancelingEdit --%>
                    <ItemTemplate>
                        <asp:Button runat="server" CommandName="Edit" Text="Sửa" CausesValidation="false" CssClass="btn btn-sm btn-outline-primary" />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Button ID="btnLuu" runat="server" CommandName="Update" Text="Lưu" ValidationGroup="SuaThuoc" CssClass="btn btn-sm btn-primary" />
                        <asp:Button runat="server" CommandName="Cancel" Text="Hủy" CausesValidation="false" CssClass="btn btn-sm btn-outline-secondary" />
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
