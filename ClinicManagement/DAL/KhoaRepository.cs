using System.Collections.Generic;
using System.Data;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Đọc bảng Khoa.</summary>
    public class KhoaRepository
    {
        public List<Khoa> LayTatCa()
        {
            var danhSach = new List<Khoa>();
            foreach (DataRow dong in DbHelper.ExecuteDataTable("dbo.usp_Khoa_LayTatCa").Rows)
            {
                danhSach.Add(new Khoa
                {
                    KhoaId = (int)dong["KhoaId"],
                    TenKhoa = (string)dong["TenKhoa"]
                });
            }
            return danhSach;
        }
    }
}
