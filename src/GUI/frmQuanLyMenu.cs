using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Billiardsclubmanagement.DTO;
using Billiardsclubmanagement.BUS;

namespace Billiardsclubmanagement.GUI
{
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS bus = new MenuDichVuBUS();
        private int selectedMaDV = -1;

        public frmQuanLyMenu()
        {
            InitializeComponent();
        }

        private void frmQuanLyMenu_Load(object sender, EventArgs e)
        {
            cboLoaiDV.SelectedIndex = 0;
            LoadData();
        }

        private void LoadData()
        {
            dgvMenu.DataSource = bus.LayBangMenu();
        }

        private void dgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvMenu.Rows[e.RowIndex];
            selectedMaDV = Convert.ToInt32(row.Cells["MaDV"].Value);
            txtTenDV.Text = row.Cells["TenDV"].Value.ToString();
            cboLoaiDV.SelectedItem = row.Cells["LoaiDV"].Value.ToString();
            nudDonGia.Value = Convert.ToDecimal(row.Cells["DonGia"].Value);
            nudTonKho.Value = Convert.ToInt32(row.Cells["TonKho"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var dv = new MenuDichVuDTO
                {
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem.ToString(),
                    DonGia = nudDonGia.Value,
                    TonKho = (int)nudTonKho.Value
                };
                if (bus.Them(dv))
                {
                    LoadData();
                    MessageBox.Show("Thêm dịch vụ thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMaDV < 0) return;
                var dv = new MenuDichVuDTO
                {
                    MaDV = selectedMaDV,
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem.ToString(),
                    DonGia = nudDonGia.Value,
                    TonKho = (int)nudTonKho.Value
                };
                if (bus.Sua(dv))
                {
                    LoadData();
                    MessageBox.Show("Cập nhật thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMaDV < 0) return;
                if (MessageBox.Show("Xóa mặt hàng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (bus.Xoa(selectedMaDV))
                    {
                        LoadData();
                        selectedMaDV = -1;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Không thể xóa dịch vụ đã có trong hóa đơn.\n" + ex.Message); }
        }
    }
}