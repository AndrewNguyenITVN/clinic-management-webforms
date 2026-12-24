using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ClinicManagement.DAL
{
    /// <summary>
    /// Nơi duy nhất mở kết nối tới SQL Server. Chỉ gọi stored procedure, không nhận câu SQL tự viết.
    /// </summary>
    public static class DbHelper
    {
        private const string TenKetNoi = "ClinicDb";

        /// <summary>Chạy procedure và trả về bảng kết quả.</summary>
        public static DataTable ExecuteDataTable(string tenProcedure, params SqlParameter[] thamSo)
        {
            using (var ketNoi = new SqlConnection(LayChuoiKetNoi()))
            using (var lenh = TaoLenh(ketNoi, tenProcedure, thamSo))
            using (var adapter = new SqlDataAdapter(lenh))
            {
                var bang = new DataTable();
                adapter.Fill(bang);     // Fill tự mở và đóng kết nối
                return bang;
            }
        }

        /// <summary>
        /// Chạy procedure thêm, sửa, xóa và trả về số dòng bị ảnh hưởng.
        /// Procedure có SET NOCOUNT ON thì luôn trả về -1.
        /// </summary>
        public static int ExecuteNonQuery(string tenProcedure, params SqlParameter[] thamSo)
        {
            using (var ketNoi = new SqlConnection(LayChuoiKetNoi()))
            using (var lenh = TaoLenh(ketNoi, tenProcedure, thamSo))
            {
                ketNoi.Open();
                return lenh.ExecuteNonQuery();
            }
        }

        /// <summary>Trả về ô đầu tiên của dòng đầu tiên; null nếu không có dòng nào.</summary>
        public static object ExecuteScalar(string tenProcedure, params SqlParameter[] thamSo)
        {
            using (var ketNoi = new SqlConnection(LayChuoiKetNoi()))
            using (var lenh = TaoLenh(ketNoi, tenProcedure, thamSo))
            {
                ketNoi.Open();
                return lenh.ExecuteScalar();
            }
        }

        private static SqlCommand TaoLenh(SqlConnection ketNoi, string tenProcedure, SqlParameter[] thamSo)
        {
            var lenh = new SqlCommand(tenProcedure, ketNoi);
            // StoredProcedure: chuỗi truyền vào chỉ được hiểu là tên procedure, không phải câu SQL.
            lenh.CommandType = CommandType.StoredProcedure;
            if (thamSo != null)
            {
                lenh.Parameters.AddRange(thamSo);
            }
            return lenh;
        }

        private static string LayChuoiKetNoi()
        {
            var cauHinh = ConfigurationManager.ConnectionStrings[TenKetNoi];
            if (cauHinh == null)
            {
                throw new ConfigurationErrorsException(
                    "Không tìm thấy chuỗi kết nối '" + TenKetNoi + "' trong ConnectionStrings.config.");
            }
            return cauHinh.ConnectionString;
        }
    }
}
