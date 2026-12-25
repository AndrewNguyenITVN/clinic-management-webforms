using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.Kham
{
    /// <summary>Lượt chờ khám và đang khám hôm nay. Bác sĩ chỉ thấy khoa của mình, admin thấy mọi khoa.</summary>
    public partial class DanhSachCho : Page
    {
        private readonly LuotKhamService _service = new LuotKhamService();
        private readonly NguoiDung _nguoiDung = AuthHelper.LayNguoiDungHienTai();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                NapDanhSach();
            }
        }

        // Tên và lý do khám không cần giữ trong ViewState. Riêng nút Gọi khám vẫn bật ViewState
        // để nhớ đúng mã lượt khám: danh sách có thể đã thay đổi từ lúc trang được mở.
        protected void grvDanhSach_RowCreated(object sender, GridViewRowEventArgs e)
        {
            e.Row.ViewStateMode = ViewStateMode.Disabled;
        }

        protected void grvDanhSach_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "GoiKham")
            {
                return;
            }

            int luotKhamId = int.Parse((string)e.CommandArgument);
            if (_service.GoiKham(luotKhamId, _nguoiDung))
            {
                Response.Redirect("~/Kham/KhamBenh?id=" + luotKhamId, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            Master.HienThongBao("Không gọi được: lượt khám này vừa được bác sĩ khác gọi hoặc không còn chờ.",
                LoaiThongBao.CanhBao);
            NapDanhSach();
        }

        // Chỉ để hiện đúng nút. Quyền thật được kiểm tra trong usp_LuotKham_GoiKham.
        protected bool DuocGoi(LuotKhamChiTiet luotKham)
        {
            return luotKham.TrangThai == TrangThaiLuotKham.ChoKham && _nguoiDung.TenVaiTro == VaiTro.BacSi;
        }

        protected bool LaBacSiDangKham(LuotKhamChiTiet luotKham)
        {
            return luotKham.TrangThai == TrangThaiLuotKham.DangKham && luotKham.BacSiId == _nguoiDung.NguoiDungId;
        }

        private void NapDanhSach()
        {
            List<LuotKhamChiTiet> danhSach = _service.LayDanhSachCho(_nguoiDung);

            grvDanhSach.Columns[0].Visible = _nguoiDung.TenVaiTro == VaiTro.Admin;
            grvDanhSach.DataSource = danhSach;
            grvDanhSach.DataBind();
            if (grvDanhSach.HeaderRow != null)
            {
                grvDanhSach.HeaderRow.TableSection = TableRowSection.TableHeader;
            }

            int dangCho = danhSach.Count(x => x.TrangThai == TrangThaiLuotKham.ChoKham);
            litTomTat.Text = "Hôm nay " + DateTime.Today.ToString("dd/MM/yyyy") + ": "
                + dangCho + " người đang chờ, " + (danhSach.Count - dangCho) + " người đang khám.";
        }
    }
}
