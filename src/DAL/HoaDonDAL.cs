using Billiardsclubmanagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Billiardsclubmanagement.DAL
{
    public class HoaDonDAL
    {
        public HoaDonDTO GetHoaDonChuaThanhToan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = "SELECT TOP 1 * FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = 0";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new HoaDonDTO
                        {
                            MaHD = (int)r["MaHD"],
                            MaBan = (int)r["MaBan"],
                            GioBatDau = Convert.ToDateTime(r["GioBatDau"]),
                            TienGioChoi = (decimal)r["TienGioChoi"],
                            TienDichVu = (decimal)r["TienDichVu"],
                            GiamGia = (decimal)r["GiamGia"],
                            TrangThai = (bool)r["TrangThai"]
                        };
                    }
                }
            }
            return null;
        }

        public DataTable GetChiTietHoaDonDisconnected(int maHD)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = @"
                    SELECT ct.MaHD, ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, ct.DonGia,
                           (ct.SoLuong * ct.DonGia) AS ThanhTien
                    FROM ChiTietHoaDon ct
                    INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                    WHERE ct.MaHD = @MaHD";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void ThemHoacCapNhatMon(int maHD, int maDV, int soLuongThem, decimal donGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sqlCheck = "SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
                SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                cmdCheck.Parameters.AddWithValue("@MaHD", maHD);
                cmdCheck.Parameters.AddWithValue("@MaDV", maDV);
                int exists = (int)cmdCheck.ExecuteScalar();

                if (exists > 0)
                {
                    string sqlUpdate = "UPDATE ChiTietHoaDon SET SoLuong = SoLuong + @SL WHERE MaHD = @MaHD AND MaDV = @MaDV";
                    SqlCommand cmdUpd = new SqlCommand(sqlUpdate, conn);
                    cmdUpd.Parameters.AddWithValue("@SL", soLuongThem);
                    cmdUpd.Parameters.AddWithValue("@MaHD", maHD);
                    cmdUpd.Parameters.AddWithValue("@MaDV", maDV);
                    cmdUpd.ExecuteNonQuery();
                }
                else
                {
                    string sqlInsert = "INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, @MaDV, @SL, @Gia)";
                    SqlCommand cmdIns = new SqlCommand(sqlInsert, conn);
                    cmdIns.Parameters.AddWithValue("@MaHD", maHD);
                    cmdIns.Parameters.AddWithValue("@MaDV", maDV);
                    cmdIns.Parameters.AddWithValue("@SL", soLuongThem);
                    cmdIns.Parameters.AddWithValue("@Gia", donGia);
                    cmdIns.ExecuteNonQuery();
                }
            }
        }

        public void GiamHoacXoaMon(int maHD, int maDV, int soLuongGiam)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sqlGet = "SELECT SoLuong FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
                SqlCommand cmdGet = new SqlCommand(sqlGet, conn);
                cmdGet.Parameters.AddWithValue("@MaHD", maHD);
                cmdGet.Parameters.AddWithValue("@MaDV", maDV);
                object result = cmdGet.ExecuteScalar();
                if (result == null) return;

                int currentSL = Convert.ToInt32(result);
                if (currentSL - soLuongGiam <= 0)
                {
                    string sqlDel = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
                    SqlCommand cmdDel = new SqlCommand(sqlDel, conn);
                    cmdDel.Parameters.AddWithValue("@MaHD", maHD);
                    cmdDel.Parameters.AddWithValue("@MaDV", maDV);
                    cmdDel.ExecuteNonQuery();
                }
                else
                {
                    string sqlUpd = "UPDATE ChiTietHoaDon SET SoLuong = SoLuong - @SL WHERE MaHD = @MaHD AND MaDV = @MaDV";
                    SqlCommand cmdUpd = new SqlCommand(sqlUpd, conn);
                    cmdUpd.Parameters.AddWithValue("@SL", soLuongGiam);
                    cmdUpd.Parameters.AddWithValue("@MaHD", maHD);
                    cmdUpd.Parameters.AddWithValue("@MaDV", maDV);
                    cmdUpd.ExecuteNonQuery();
                }
            }
        }

        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGio, decimal tienDV, decimal giamGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string sqlUpdateHD = @"
                        UPDATE HoaDon
                        SET GioKetThuc = @GioKetThuc,
                            TienGioChoi = @TienGio,
                            TienDichVu = @TienDV,
                            GiamGia = @GiamGia,
                            TrangThai = 1
                        WHERE MaHD = @MaHD";
                    SqlCommand cmdHD = new SqlCommand(sqlUpdateHD, conn, transaction);
                    cmdHD.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                    cmdHD.Parameters.AddWithValue("@TienGio", tienGio);
                    cmdHD.Parameters.AddWithValue("@TienDV", tienDV);
                    cmdHD.Parameters.AddWithValue("@GiamGia", giamGia);
                    cmdHD.Parameters.AddWithValue("@MaHD", maHD);
                    cmdHD.ExecuteNonQuery();

                    string sqlGetCT = @"
                        SELECT ct.MaDV, ct.SoLuong, m.LoaiDV, m.TonKho, m.TenDV
                        FROM ChiTietHoaDon ct
                        INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                        WHERE ct.MaHD = @MaHD";
                    SqlCommand cmdCT = new SqlCommand(sqlGetCT, conn, transaction);
                    cmdCT.Parameters.AddWithValue("@MaHD", maHD);

                    DataTable dtCT = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmdCT))
                    {
                        da.Fill(dtCT);
                    }

                    foreach (DataRow row in dtCT.Rows)
                    {
                        string loaiDV = row["LoaiDV"].ToString();
                        if (!loaiDV.Equals("Phụ kiện", StringComparison.OrdinalIgnoreCase))
                        {
                            int maDV = Convert.ToInt32(row["MaDV"]);
                            int soLuong = Convert.ToInt32(row["SoLuong"]);
                            int tonKho = Convert.ToInt32(row["TonKho"]);
                            string tenDV = row["TenDV"].ToString();

                            if (tonKho < soLuong)
                            {
                                throw new Exception($"Mặt hàng '{tenDV}' không đủ tồn kho để thanh toán (Còn {tonKho}, cần {soLuong}).");
                            }

                            string sqlTruKho = "UPDATE MenuDichVu SET TonKho = TonKho - @SoLuong WHERE MaDV = @MaDV";
                            SqlCommand cmdKho = new SqlCommand(sqlTruKho, conn, transaction);
                            cmdKho.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdKho.Parameters.AddWithValue("@MaDV", maDV);
                            cmdKho.ExecuteNonQuery();
                        }
                    }

                    string sqlUpdateBan = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
                    SqlCommand cmdBan = new SqlCommand(sqlUpdateBan, conn, transaction);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
