using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Billiardsclubmanagement.BUS;

namespace Billiardsclubmanagement.GUI
{
    public partial class frmStatistics : Form
    {
        private readonly ThongKeBUS tkBUS = new ThongKeBUS();

        public frmStatistics()
        {
            InitializeComponent();
        }

        private void frmStatistics_Load(object sender, EventArgs e)
        {
            cboLoaiBan.SelectedIndex = 0;
            dtpTuNgay.Value = DateTime.Now.AddDays(-7);
            dtpDenNgay.Value = DateTime.Now;
            NapTatCaBaoCao();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            NapTatCaBaoCao();
        }

        private void NapTatCaBaoCao()
        {
            DateTime tu = dtpTuNgay.Value.Date;
            DateTime den = dtpDenNgay.Value.Date;
            string loaiBan = cboLoaiBan.SelectedItem.ToString();

            DataTable dtNgay = tkBUS.LayDoanhThuTheoNgay(tu, den, loaiBan);
            decimal tongDT = 0, tongGio = 0, tongDV = 0;
            int tongLuot = 0;

            chartDoanhThuNgay.Series.Clear();
            Series sGio = new Series("Tiền giờ chơi") { ChartType = SeriesChartType.StackedColumn, Color = Color.FromArgb(46, 105, 198) };
            Series sDV = new Series("Tiền dịch vụ & đồ uống") { ChartType = SeriesChartType.StackedColumn, Color = Color.FromArgb(245, 124, 32) };

            foreach (DataRow r in dtNgay.Rows)
            {
                string ngayStr = Convert.ToDateTime(r["Ngay"]).ToString("dd/MM");
                decimal tGio = Convert.ToDecimal(r["TongTienGio"]);
                decimal tDV = Convert.ToDecimal(r["TongTienDV"]);
                decimal thucThu = Convert.ToDecimal(r["ThucThu"]);
                int luot = Convert.ToInt32(r["SoHoaDon"]);

                tongDT += thucThu;
                tongGio += tGio;
                tongDV += tDV;
                tongLuot += luot;

                sGio.Points.AddXY(ngayStr, tGio);
                sDV.Points.AddXY(ngayStr, tDV);
            }
            chartDoanhThuNgay.Series.Add(sGio);
            chartDoanhThuNgay.Series.Add(sDV);

            lblKpiTongDoanhThu.Text = $"{tongDT:N0} đ";
            lblKpiTienGio.Text = $"{tongGio:N0} đ";
            lblKpiTienDV.Text = $"{tongDV:N0} đ";
            lblKpiSoLuot.Text = $"{tongLuot} Hóa đơn";

            DataTable dtLoai = tkBUS.LayTyTrongLoaiBan(tu, den);
            chartTyTrongLoaiBan.Series.Clear();
            Series sPie = new Series("LoaiBan") { ChartType = SeriesChartType.Pie };
            sPie["PieLabelStyle"] = "Outside";
            foreach (DataRow r in dtLoai.Rows)
            {
                sPie.Points.AddXY(r["LoaiBan"].ToString(), Convert.ToDecimal(r["DoanhThu"]));
            }
            chartTyTrongLoaiBan.Series.Add(sPie);

            dgvHieuSuatBan.DataSource = tkBUS.LayHieuSuatBan(tu, den, loaiBan);

            DataTable dtTop5 = tkBUS.LayTop5DichVu(tu, den);
            chartTop5DichVu.Series.Clear();
            Series sTop = new Series("Số lượng bán") { ChartType = SeriesChartType.Bar, IsValueShownAsLabel = true, Color = Color.FromArgb(220, 53, 69) };
            foreach (DataRow r in dtTop5.Rows)
            {
                sTop.Points.AddXY(r["TenDV"].ToString(), Convert.ToInt32(r["TongSoLuong"]));
            }
            chartTop5DichVu.Series.Add(sTop);

            DataTable dtGio = tkBUS.LayPhanBoKhungGio(tu, den);
            chartKhungGio.Series.Clear();
            Series sKhungGio = new Series("Số lượt mở bàn") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, Color = Color.FromArgb(40, 167, 69) };
            foreach (DataRow r in dtGio.Rows)
            {
                sKhungGio.Points.AddXY(r["KhungGio"].ToString(), Convert.ToInt32(r["SoLuot"]));
            }
            chartKhungGio.Series.Add(sKhungGio);

            dgvCanhBaoTonKho.DataSource = tkBUS.LayCanhBaoTonKho();
        }

        private void dgvCanhBaoTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCanhBaoTonKho.Rows[e.RowIndex];
            string loaiDV = row.Cells["LoaiDV"].Value?.ToString();
            int tonKho = Convert.ToInt32(row.Cells["TonKho"].Value ?? 0);

            if (loaiDV != "Phụ kiện" && tonKho <= 10)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 224);
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
                row.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(225, 245, 225);
                row.DefaultCellStyle.ForeColor = Color.DarkGreen;
            }
        }

        private void btnXuatCSV_Click(object sender, EventArgs e)
        {
            ExportDataGridViewToCSV(dgvHieuSuatBan, "BaoCao_HieuSuatBan.csv");
        }

        private void btnXuatNhapKhoCSV_Click(object sender, EventArgs e)
        {
            ExportDataGridViewToCSV(dgvCanhBaoTonKho, "PhieuCanhBao_NhapKho.csv");
        }

        private void ExportDataGridViewToCSV(DataGridView dgv, string defaultFileName)
        {
            if (dgv.Rows.Count == 0) return;
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = defaultFileName })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        sb.Append(dgv.Columns[i].HeaderText + (i < dgv.Columns.Count - 1 ? "," : ""));
                    }
                    sb.AppendLine();

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            string val = row.Cells[i].Value?.ToString().Replace(",", " ") ?? "";
                            sb.Append(val + (i < dgv.Columns.Count - 1 ? "," : ""));
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất file CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
