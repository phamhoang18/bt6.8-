using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Billiardsclubmanagement.BUS;
using Billiardsclubmanagement.DTO;

namespace Billiardsclubmanagement.GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS hdBUS = new HoaDonBUS();
        private readonly BanBidaDTO ban;
        private readonly HoaDonDTO hoaDon;
        private readonly DateTime gioKetThuc;
        private decimal tienGioChoi;
        private decimal tienDichVu;

        public frmThanhToan(BanBidaDTO ban, HoaDonDTO hoaDon, DataTable dtDichVu)
        {
            InitializeComponent();
            this.ban = ban;
            this.hoaDon = hoaDon;
            this.gioKetThuc = DateTime.Now;

            TinhToanBanDau(dtDichVu);
        }

        private void TinhToanBanDau(DataTable dtDichVu)
        {
            double soGioTinhTien;
            tienGioChoi = hdBUS.TinhTienGioChoi(hoaDon.GioBatDau, gioKetThuc, ban.GiaTheoGio, out soGioTinhTien);

            tienDichVu = 0;
            if (dtDichVu != null)
            {
                dgvDichVuPay.DataSource = dtDichVu;
                foreach (DataRow r in dtDichVu.Rows)
                {
                    tienDichVu += Convert.ToDecimal(r["ThanhTien"]);
                }
            }

            lblThongTinChung.Text = $"Bàn: {ban.TenBan} ({ban.LoaiBan}) - Giá: {ban.GiaTheoGio:N0} đ/giờ";
            lblThoiGian.Text = $"Bắt đầu: {hoaDon.GioBatDau:HH:mm} | Kết thúc: {gioKetThuc:HH:mm} | Làm tròn: {soGioTinhTien} giờ";
            lblTienGio.Text = $"Tiền giờ chơi: {tienGioChoi:N0} đ";
            lblTienDV.Text = $"Tiền dịch vụ: {tienDichVu:N0} đ";
            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            decimal giamGia = nudGiamGia.Value;
            decimal tong = tienGioChoi + tienDichVu - giamGia;
            if (tong < 0) tong = 0;
            lblTongThanhToan.Text = $"TỔNG CẦN TRẢ: {tong:N0} VNĐ";
        }

        private void nudGiamGia_ValueChanged(object sender, EventArgs e)
        {
            CapNhatTongTien();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                decimal giamGia = nudGiamGia.Value;
                bool ok = hdBUS.ThanhToan(hoaDon.MaHD, ban.MaBan, gioKetThuc, tienGioChoi, tienDichVu, giamGia);
                if (ok)
                {
                    MessageBox.Show("Thanh toán thành công! Đã cập nhật tồn kho và trả bàn.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Giao dịch thất bại (Đã Rollback):\n{ex.Message}", "Lỗi Thanh Toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
