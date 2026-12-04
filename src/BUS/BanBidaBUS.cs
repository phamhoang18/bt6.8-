using System;
using System.Collections.Generic;
using System.Text;
using Billiardsclubmanagement.DAL;
using Billiardsclubmanagement.DTO;
using System.Linq;

namespace Billiardsclubmanagement.BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL banDAL = new BanBidaDAL();

        public List<BanBidaDTO> LayDanhSachBan() => banDAL.GetDanhSachBan();

        public List<BanBidaDTO> LayDanhSachBanTrong() =>
            banDAL.GetDanhSachBan().Where(b => b.TrangThai == "Trống").ToList();

        public bool MoBan(BanBidaDTO ban)
        {
            if (ban == null) throw new Exception("Vui lòng chọn bàn.");
            if (ban.TrangThai != "Trống")
                throw new Exception($"Bàn '{ban.TenBan}' đang ở trạng thái '{ban.TrangThai}', không thể mở!");
            return banDAL.MoBan(ban.MaBan);
        }

        public bool ChuyenBan(BanBidaDTO banCu, BanBidaDTO banMoi)
        {
            if (banCu == null || banCu.TrangThai != "Đang chơi")
                throw new Exception("Vui lòng chọn bàn đang chơi cần chuyển.");
            if (banMoi == null || banMoi.TrangThai != "Trống")
                throw new Exception("Bàn đích phải là bàn đang trống.");
            return banDAL.ChuyenBan(banCu.MaBan, banMoi.MaBan);
        }

        public bool DoiTrangThaiBaoTri(BanBidaDTO ban)
        {
            if (ban.TrangThai == "Đang chơi")
                throw new Exception("Không thể bảo trì bàn đang có khách chơi!");
            string trangThaiMoi = ban.TrangThai == "Bảo trì" ? "Trống" : "Bảo trì";
            return banDAL.CapNhatTrangThaiBaoTri(ban.MaBan, trangThaiMoi);
        }
    }
}
