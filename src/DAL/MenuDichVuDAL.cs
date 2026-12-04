using Billiardsclubmanagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using Billiardsclubmanagement.DTO;

namespace Billiardsclubmanagement.DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> GetAllMenu()
        {
            List<MenuDichVuDTO> list = new List<MenuDichVuDTO>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM MenuDichVu", conn);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new MenuDichVuDTO
                        {
                            MaDV = (int)r["MaDV"],
                            TenDV = r["TenDV"].ToString(),
                            LoaiDV = r["LoaiDV"].ToString(),
                            DonGia = (decimal)r["DonGia"],
                            TonKho = (int)r["TonKho"]
                        });
                    }
                }
            }
            return list;
        }

        public DataTable GetMenuTable()
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MenuDichVu", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES (@Ten, @Loai, @Gia, @Ton)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ten", dv.TenDV);
                cmd.Parameters.AddWithValue("@Loai", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@Gia", dv.DonGia);
                cmd.Parameters.AddWithValue("@Ton", dv.TonKho);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaDichVu(MenuDichVuDTO dv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE MenuDichVu SET TenDV=@Ten, LoaiDV=@Loai, DonGia=@Gia, TonKho=@Ton WHERE MaDV=@Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", dv.MaDV);
                cmd.Parameters.AddWithValue("@Ten", dv.TenDV);
                cmd.Parameters.AddWithValue("@Loai", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@Gia", dv.DonGia);
                cmd.Parameters.AddWithValue("@Ton", dv.TonKho);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaDichVu(int maDV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM MenuDichVu WHERE MaDV=@Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", maDV);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}