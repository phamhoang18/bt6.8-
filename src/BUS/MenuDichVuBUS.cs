using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Billiardsclubmanagement.DAL; 
using Billiardsclubmanagement.DTO;

namespace Billiardsclubmanagement.BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL dal = new MenuDichVuDAL();

        public List<MenuDichVuDTO> LayDanhSachMenu() => dal.GetAllMenu();

        public DataTable LayBangMenu() => dal.GetMenuTable();

        public bool Them(MenuDichVuDTO dv)
        {
            Validate(dv);
            return dal.ThemDichVu(dv);
        }

        public bool Sua(MenuDichVuDTO dv)
        {
            Validate(dv);
            return dal.SuaDichVu(dv);
        }

        public bool Xoa(int maDV) => dal.XoaDichVu(maDV);

        private void Validate(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV))
                throw new Exception("Tên dịch vụ không được để trống.");
            if (dv.DonGia < 0)
                throw new Exception("Đơn giá không hợp lệ.");
            if (dv.TonKho < 0)
                throw new Exception("Số lượng tồn kho không được âm.");
        }
    }
}
