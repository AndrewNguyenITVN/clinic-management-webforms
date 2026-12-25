using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Đọc và ghi bảng Thuoc.</summary>
    public class ThuocRepository
    {
        public List<Thuoc> LayTatCa()
        {
            var danhSach = new List<Thuoc>();
            foreach (DataRow dong in DbHelper.ExecuteDataTable("dbo.usp_Thuoc_LayTatCa").Rows)
            {
                danhSach.Add(new Thuoc
                {
                    ThuocId = (int)dong["ThuocId"],
                    TenThuoc = (string)dong["TenThuoc"],
                    HoatChat = (string)dong["HoatChat"],
                    DonViTinh = (string)dong["DonViTinh"],
                    DonGia = (decimal)dong["DonGia"],
                    TonKho = (int)dong["TonKho"]
                });
            }
            return danhSach;
        }

        /// <summary>Trả về false nếu đã có thuốc trùng tên.</summary>
        public bool Them(Thuoc thuoc)
        {
            return DbHelper.ExecuteNonQuery("dbo.usp_Thuoc_Them",
                new SqlParameter("@TenThuoc", SqlDbType.NVarChar, 150) { Value = thuoc.TenThuoc },
                new SqlParameter("@HoatChat", SqlDbType.NVarChar, 150) { Value = thuoc.HoatChat },
                new SqlParameter("@DonViTinh", SqlDbType.NVarChar, 20) { Value = thuoc.DonViTinh },
                TaoThamSoGia(thuoc.DonGia),
                new SqlParameter("@TonKho", SqlDbType.Int) { Value = thuoc.TonKho }) > 0;
        }

        /// <summary>Trả về false, không ghi gì, nếu tồn kho trong database không còn bằng tonKhoCu.</summary>
        public bool CapNhat(int thuocId, decimal donGia, int tonKho, int tonKhoCu)
        {
            return DbHelper.ExecuteNonQuery("dbo.usp_Thuoc_CapNhat",
                new SqlParameter("@ThuocId", SqlDbType.Int) { Value = thuocId },
                TaoThamSoGia(donGia),
                new SqlParameter("@TonKho", SqlDbType.Int) { Value = tonKho },
                new SqlParameter("@TonKhoCu", SqlDbType.Int) { Value = tonKhoCu }) > 0;
        }

        private static SqlParameter TaoThamSoGia(decimal donGia)
        {
            return new SqlParameter("@DonGia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = donGia };
        }

        /// <summary>
        /// Trừ kho cho một dòng thuốc và gán đơn giá hiện tại vào dòng đó.
        /// Trả về false nếu không đủ hàng; tonKho là số còn trong kho.
        /// </summary>
        public bool TruTonKho(SqlTransaction giaoDich, ChiTietDonThuoc dong, out int tonKho)
        {
            var thamSoGia = new SqlParameter("@DonGia", SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 2,
                Direction = ParameterDirection.Output
            };
            var thamSoTon = new SqlParameter("@TonKho", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            DbHelper.ExecuteNonQuery(giaoDich, "dbo.usp_Thuoc_TruTonKho",
                new SqlParameter("@ThuocId", SqlDbType.Int) { Value = dong.ThuocId },
                new SqlParameter("@SoLuong", SqlDbType.Int) { Value = dong.SoLuong },
                thamSoGia,
                thamSoTon);

            tonKho = thamSoTon.Value as int? ?? 0;
            var donGia = thamSoGia.Value as decimal?;
            if (donGia == null)
            {
                return false;
            }

            dong.DonGia = donGia.Value;
            return true;
        }
    }
}
