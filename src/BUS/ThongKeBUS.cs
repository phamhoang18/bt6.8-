using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Billiardsclubmanagement.DAL;


namespace Billiardsclubmanagement.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        public DataTable LayDoanhThuTheoNgay(DateTime tu, DateTime den, string loaiBan)
            => dal.GetDoanhThuTheoNgay(tu, den, loaiBan);

        public DataTable LayTyTrongLoaiBan(DateTime tu, DateTime den)
            => dal.GetTyTrongTheoLoaiBan(tu, den);

        public DataTable LayHieuSuatBan(DateTime tu, DateTime den, string loaiBan)
            => dal.GetHieuSuatTungBan(tu, den, loaiBan);

        public DataTable LayPhanBoKhungGio(DateTime tu, DateTime den)
            => dal.GetPhanBoKhungGio(tu, den);

        public DataTable LayTop5DichVu(DateTime tu, DateTime den)
            => dal.GetTop5DichVu(tu, den);

        public DataTable LayCanhBaoTonKho()
            => dal.GetCanhBaoTonKho();
    }
}
