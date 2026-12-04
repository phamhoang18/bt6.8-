using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Billiardsclubmanagement.DTO;
using Billiardsclubmanagement.BUS;

namespace Billiardsclubmanagement.GUI
{
    public partial class frmMain : Form
    {
        private readonly BanBidaBUS banBUS = new BanBidaBUS();
        private readonly HoaDonBUS hdBUS = new HoaDonBUS();
        private readonly MenuDichVuBUS menuBUS = new MenuDichVuBUS();

        private BanBidaDTO banDangChon = null;
        private HoaDonDTO hoaDonHienTai = null;
        private List<BanBidaDTO> danhSachBan = new List<BanBidaDTO>();
        private Dictionary<int, Button> dictBanButtons = new Dictionary<int, Button>();

        public frmMain()
        {
            InitializeComponent();
            dgvChiTietHD.AutoGenerateColumns = false;
            colDonGia.DefaultCellStyle.Format = "N0";
            colThanhTien.DefaultCellStyle.Format = "N0";
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            LoadMenuDichVu();
            LoadSoDoBan();
            tmrDemGio.Start();
        }

        private void LoadMenuDichVu()
        {
            cboDichVu.DataSource = menuBUS.LayDanhSachMenu();
            cboDichVu.DisplayMember = "TenDV";
            cboDichVu.ValueMember = "MaDV";
        }

        private void LoadSoDoBan()
        {
            flpBanBida.Controls.Clear();
            dictBanButtons.Clear();
            danhSachBan = banBUS.LayDanhSachBan();

            foreach (var ban in danhSachBan)
            {
                Button btn = new Button
                {
                    Width = 155,
                    Height = 115,
                    Margin = new Padding(10),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Tag = ban,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                CapNhatGiaoDienNutBan(btn, ban);
                btn.Click += BtnBan_Click;

                flpBanBida.Controls.Add(btn);
                dictBanButtons[ban.MaBan] = btn;
            }

            cboBanChuyenDen.DataSource = danhSachBan.Where(b => b.TrangThai == "Trống").ToList();
            cboBanChuyenDen.DisplayMember = "TenBan";
            cboBanChuyenDen.ValueMember = "MaBan";

            if (banDangChon != null)
            {
                banDangChon = danhSachBan.FirstOrDefault(b => b.MaBan == banDangChon.MaBan);
                HienThiThongTinBan(banDangChon);
            }
        }

        private void CapNhatGiaoDienNutBan(Button btn, BanBidaDTO ban)
        {
            if (ban.TrangThai == "Trống")
            {
                btn.BackColor = Color.FromArgb(40, 167, 69);
                btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\n{ban.GiaTheoGio:N0} đ/h\n[TRỐNG]";
            }
            else if (ban.TrangThai == "Đang chơi")
            {
                btn.BackColor = Color.FromArgb(220, 53, 69);
                string thoiGian = "00:00:00";
                if (ban.GioBatDauHienTai.HasValue)
                {
                    TimeSpan ts = DateTime.Now - ban.GioBatDauHienTai.Value;
                    thoiGian = $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
                }
                btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\nĐANG CHƠI\n⏱ {thoiGian}";
            }
            else
            {
                btn.BackColor = Color.FromArgb(108, 117, 125);
                btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\n[BẢO TRÌ]";
            }
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            banDangChon = btn.Tag as BanBidaDTO;
            HienThiThongTinBan(banDangChon);
        }

        private void HienThiThongTinBan(BanBidaDTO ban)
        {
            if (ban == null) return;

            lblTenBanDangChon.Text = $"{ban.TenBan} - [{ban.TrangThai.ToUpper()}]";
            lblLoaiVaGia.Text = $"Loại bàn: {ban.LoaiBan} | Đơn giá: {ban.GiaTheoGio:N0} đ/giờ";

            bool dangChoi = ban.TrangThai == "Đang chơi";
            btnMoBan.Enabled = (ban.TrangThai == "Trống");
            btnBaoTri.Enabled = !dangChoi;
            btnChuyenBan.Enabled = dangChoi;
            grpGoiDichVu.Enabled = dangChoi;
            btnThanhToan.Enabled = dangChoi;

            if (dangChoi)
            {
                hoaDonHienTai = hdBUS.LayHoaDonDangMo(ban.MaBan);
                if (hoaDonHienTai != null)
                {
                    lblGioBatDau.Text = $"Giờ bắt đầu: {hoaDonHienTai.GioBatDau:HH:mm:ss dd/MM}";
                    LoadChiTietHoaDon(hoaDonHienTai.MaHD);
                }
            }
            else
            {
                hoaDonHienTai = null;
                lblGioBatDau.Text = "Giờ bắt đầu: --:--:--";
                lblThoiGianChoi.Text = "Thời gian đã chơi: 00:00:00";
                dgvChiTietHD.DataSource = null;
                lblTongTienTamTinh.Text = "Tiền dịch vụ: 0 đ";
            }
        }

        private void LoadChiTietHoaDon(int maHD)
        {
            DataTable dt = hdBUS.LayChiTietHoaDon(maHD);
            dgvChiTietHD.DataSource = dt;

            decimal tongDV = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongDV += Convert.ToDecimal(row["ThanhTien"]);
            }
            lblTongTienTamTinh.Text = $"Tiền dịch vụ: {tongDV:N0} đ";
        }

        private void tmrDemGio_Tick(object sender, EventArgs e)
        {
            foreach (var ban in danhSachBan)
            {
                if (ban.TrangThai == "Đang chơi" && dictBanButtons.ContainsKey(ban.MaBan))
                {
                    CapNhatGiaoDienNutBan(dictBanButtons[ban.MaBan], ban);
                }
            }

            if (banDangChon != null && banDangChon.TrangThai == "Đang chơi" && hoaDonHienTai != null)
            {
                TimeSpan ts = DateTime.Now - hoaDonHienTai.GioBatDau;
                lblThoiGianChoi.Text = $"Thời gian đã chơi: {(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
            }
        }

        private void btnMoBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (banBUS.MoBan(banDangChon))
                {
                    LoadSoDoBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBaoTri_Click(object sender, EventArgs e)
        {
            try
            {
                if (banDangChon == null) return;
                if (banBUS.DoiTrangThaiBaoTri(banDangChon))
                {
                    LoadSoDoBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            try
            {
                BanBidaDTO banDich = cboBanChuyenDen.SelectedItem as BanBidaDTO;
                if (banBUS.ChuyenBan(banDangChon, banDich))
                {
                    MessageBox.Show($"Đã chuyển từ {banDangChon.TenBan} sang {banDich.TenBan}!", "Thành công");
                    banDangChon = banDich;
                    LoadSoDoBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            try
            {
                if (hoaDonHienTai == null) return;
                MenuDichVuDTO dv = cboDichVu.SelectedItem as MenuDichVuDTO;
                int soLuong = (int)nudSoLuong.Value;

                int daCo = 0;
                if (dgvChiTietHD.DataSource is DataTable dt)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        if (Convert.ToInt32(r["MaDV"]) == dv.MaDV)
                        {
                            daCo = Convert.ToInt32(r["SoLuong"]);
                            break;
                        }
                    }
                }

                hdBUS.GoiMon(hoaDonHienTai.MaHD, dv, soLuong, daCo);
                LoadChiTietHoaDon(hoaDonHienTai.MaHD);
                nudSoLuong.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGiamMon_Click(object sender, EventArgs e)
        {
            if (hoaDonHienTai == null || dgvChiTietHD.CurrentRow == null) return;
            int maDV = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells["colMaDV"].Value);
            hdBUS.GiamOrXoaMon(hoaDonHienTai.MaHD, maDV, 1);
            LoadChiTietHoaDon(hoaDonHienTai.MaHD);
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (hoaDonHienTai == null || dgvChiTietHD.CurrentRow == null) return;
            int maDV = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells["colMaDV"].Value);
            int sl = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells["colSoLuong"].Value);
            hdBUS.GiamOrXoaMon(hoaDonHienTai.MaHD, maDV, sl);
            LoadChiTietHoaDon(hoaDonHienTai.MaHD);
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null || hoaDonHienTai == null) return;

            DataTable dtCT = dgvChiTietHD.DataSource as DataTable;
            using (frmThanhToan f = new frmThanhToan(banDangChon, hoaDonHienTai, dtCT))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadMenuDichVu();
                    LoadSoDoBan();
                }
            }
        }

        private void btnQuanLyMenu_Click(object sender, EventArgs e)
        {
            using (frmQuanLyMenu f = new frmQuanLyMenu())
            {
                f.ShowDialog();
                LoadMenuDichVu();
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            using (frmStatistics f = new frmStatistics())
            {
                f.ShowDialog();
            }
        }
    }
}