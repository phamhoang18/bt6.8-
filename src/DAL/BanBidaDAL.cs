using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using Billiardsclubmanagement.DTO;

namespace Billiardsclubmanagement.DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> GetDanhSachBan()
        {
            List<BanBidaDTO> list = new List<BanBidaDTO>();
            string query = @"
                SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai,
                       (SELECT TOP 1 GioBatDau FROM HoaDon h WHERE h.MaBan = b.MaBan AND h.TrangThai = 0) AS GioBatDau
                FROM BanBida b";

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new BanBidaDTO
                        {
                            MaBan = (int)reader["MaBan"],
                            TenBan = reader["TenBan"].ToString(),
                            LoaiBan = reader["LoaiBan"].ToString(),
                            GiaTheoGio = (decimal)reader["GiaTheoGio"],
                            TrangThai = reader["TrangThai"].ToString(),
                            GioBatDauHienTai = reader["GioBatDau"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["GioBatDau"])
                        });
                    }
                }
            }
            return list;
        }

        public bool MoBan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlInsertHD = "INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (@MaBan, GETDATE(), 0)";
                    SqlCommand cmd1 = new SqlCommand(sqlInsertHD, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaBan", maBan);
                    cmd1.ExecuteNonQuery();

                    string sqlUpdateBan = "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan";
                    SqlCommand cmd2 = new SqlCommand(sqlUpdateBan, conn, tran);
                    cmd2.Parameters.AddWithValue("@MaBan", maBan);
                    cmd2.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public bool ChuyenBan(int maBanCu, int maBanMoi)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlHD = "UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaBan = @MaBanCu AND TrangThai = 0";
                    SqlCommand cmd1 = new SqlCommand(sqlHD, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmd1.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmd1.ExecuteNonQuery();

                    string sqlBanCu = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu";
                    SqlCommand cmd2 = new SqlCommand(sqlBanCu, conn, tran);
                    cmd2.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmd2.ExecuteNonQuery();

                    string sqlBanMoi = "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi";
                    SqlCommand cmd3 = new SqlCommand(sqlBanMoi, conn, tran);
                    cmd3.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmd3.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public bool CapNhatTrangThaiBaoTri(int maBan, string trangThai)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE BanBida SET TrangThai = @TrangThai WHERE MaBan = @MaBan";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
