using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Billiardsclubmanagement.DAL;
using Billiardsclubmanagement.DTO;

namespace Billiardsclubmanagement.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL hdDAL = new HoaDonDAL();

        public HoaDonDTO LayHoaDonDangMo(int maBan) => hdDAL.GetHoaDonChuaThanhToan(maBan);

        public DataTable LayChiTietHoaDon(int maHD) => hdDAL.GetChiTietHoaDonDisconnected(maHD);

        public void GoiMon(int maHD, MenuDichVuDTO dv, int soLuong, int soLuongDaCoTrongHD)
        {
            if (soLuong <= 0) throw new Exception("Số lượng gọi phải lớn hơn 0.");

            if (dv.LoaiDV == "Đồ ăn" || dv.LoaiDV == "Đồ uống")
            {
                if (soLuong + soLuongDaCoTrongHD > dv.TonKho)
                    throw new Exception($"Mặt hàng '{dv.TenDV}' không đủ tồn kho! (Tồn: {dv.TonKho}, Đã gọi: {soLuongDaCoTrongHD})");
            }
            hdDAL.ThemHoacCapNhatMon(maHD, dv.MaDV, soLuong, dv.DonGia);
        }

        public void GiamOrXoaMon(int maHD, int maDV, int soLuongGiam)
        {
            if (soLuongGiam <= 0) throw new Exception("Số lượng giảm không hợp lệ.");
            hdDAL.GiamHoacXoaMon(maHD, maDV, soLuongGiam);
        }

        public decimal TinhTienGioChoi(DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio, out double soGioTinhTien)
        {
            double tongPhut = (gioKetThuc - gioBatDau).TotalMinutes;
            if (tongPhut <= 0) tongPhut = 1;

            int blocks = (int)Math.Ceiling(tongPhut / 15.0);
            if (blocks < 1) blocks = 1;

            soGioTinhTien = blocks * 0.25;
            return (decimal)soGioTinhTien * giaTheoGio;
        }

        public bool ThanhToan(int maHD, int maBan, DateTime gioKetThuc, decimal tienGio, decimal tienDV, decimal giamGia)
        {
            if (giamGia < 0) throw new Exception("Tiền giảm giá không được âm.");
            if (giamGia > tienGio + tienDV) throw new Exception("Giảm giá không được lớn hơn tổng hóa đơn.");
            return hdDAL.ThanhToanHoaDon(maHD, maBan, gioKetThuc, tienGio, tienDV, giamGia);
        }
    }
}
