namespace Billiardsclubmanagement.GUI
{
    partial class frmStatistics
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Title title4 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnXuatCSV = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.cboLoaiBan = new System.Windows.Forms.ComboBox();
            this.lblLoaiBan = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.tabReport = new System.Windows.Forms.TabControl();
            this.tabDoanhThu = new System.Windows.Forms.TabPage();
            this.dgvHieuSuatBan = new System.Windows.Forms.DataGridView();
            this.chartTyTrongLoaiBan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDoanhThuNgay = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblKpiSoLuot = new System.Windows.Forms.Label();
            this.lblTitleKpi4 = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblKpiTienDV = new System.Windows.Forms.Label();
            this.lblTitleKpi3 = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblKpiTienGio = new System.Windows.Forms.Label();
            this.lblTitleKpi2 = new System.Windows.Forms.Label();
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblKpiTongDoanhThu = new System.Windows.Forms.Label();
            this.lblTitleKpi1 = new System.Windows.Forms.Label();
            this.tabDichVuTonKho = new System.Windows.Forms.TabPage();
            this.dgvCanhBaoTonKho = new System.Windows.Forms.DataGridView();
            this.btnXuatNhapKhoCSV = new System.Windows.Forms.Button();
            this.lblCanhBao = new System.Windows.Forms.Label();
            this.chartKhungGio = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTop5DichVu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlFilter.SuspendLayout();
            this.tabReport.SuspendLayout();
            this.tabDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTyTrongLoaiBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuNgay)).BeginInit();
            this.pnlKpi4.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.tabDichVuTonKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKhungGio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTop5DichVu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.btnXuatCSV);
            this.pnlFilter.Controls.Add(this.btnThongKe);
            this.pnlFilter.Controls.Add(this.cboLoaiBan);
            this.pnlFilter.Controls.Add(this.lblLoaiBan);
            this.pnlFilter.Controls.Add(this.dtpDenNgay);
            this.pnlFilter.Controls.Add(this.lblDenNgay);
            this.pnlFilter.Controls.Add(this.dtpTuNgay);
            this.pnlFilter.Controls.Add(this.lblTuNgay);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1184, 52);
            this.pnlFilter.TabIndex = 0;
            // 
            // btnXuatCSV
            // 
            this.btnXuatCSV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatCSV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnXuatCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatCSV.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuatCSV.ForeColor = System.Drawing.Color.White;
            this.btnXuatCSV.Location = new System.Drawing.Point(1008, 9);
            this.btnXuatCSV.Name = "btnXuatCSV";
            this.btnXuatCSV.Size = new System.Drawing.Size(160, 34);
            this.btnXuatCSV.TabIndex = 7;
            this.btnXuatCSV.Text = "Xuất Excel/CSV";
            this.btnXuatCSV.UseVisualStyleBackColor = false;
            this.btnXuatCSV.Click += new System.EventHandler(this.btnXuatCSV_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(858, 9);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(140, 34);
            this.btnThongKe.TabIndex = 6;
            this.btnThongKe.Text = "Thống Kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // cboLoaiBan
            // 
            this.cboLoaiBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiBan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLoaiBan.FormattingEnabled = true;
            this.cboLoaiBan.Items.AddRange(new object[] {
            "Tất cả bàn",
            "Pool (Lỗ)",
            "Carom (Phăng)",
            "Snooker"});
            this.cboLoaiBan.Location = new System.Drawing.Point(515, 14);
            this.cboLoaiBan.Name = "cboLoaiBan";
            this.cboLoaiBan.Size = new System.Drawing.Size(150, 25);
            this.cboLoaiBan.TabIndex = 5;
            // 
            // lblLoaiBan
            // 
            this.lblLoaiBan.AutoSize = true;
            this.lblLoaiBan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoaiBan.Location = new System.Drawing.Point(445, 17);
            this.lblLoaiBan.Name = "lblLoaiBan";
            this.lblLoaiBan.Size = new System.Drawing.Size(64, 17);
            this.lblLoaiBan.TabIndex = 4;
            this.lblLoaiBan.Text = "Loại bàn:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(300, 14);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 25);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDenNgay.Location = new System.Drawing.Point(225, 17);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(70, 17);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(80, 14);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 25);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuNgay.Location = new System.Drawing.Point(15, 17);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(61, 17);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // tabReport
            // 
            this.tabReport.Controls.Add(this.tabDoanhThu);
            this.tabReport.Controls.Add(this.tabDichVuTonKho);
            this.tabReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabReport.Location = new System.Drawing.Point(0, 52);
            this.tabReport.Name = "tabReport";
            this.tabReport.SelectedIndex = 0;
            this.tabReport.Size = new System.Drawing.Size(1184, 629);
            this.tabReport.TabIndex = 1;
            // 
            // tabDoanhThu
            // 
            this.tabDoanhThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabDoanhThu.Controls.Add(this.dgvHieuSuatBan);
            this.tabDoanhThu.Controls.Add(this.chartTyTrongLoaiBan);
            this.tabDoanhThu.Controls.Add(this.chartDoanhThuNgay);
            this.tabDoanhThu.Controls.Add(this.pnlKpi4);
            this.tabDoanhThu.Controls.Add(this.pnlKpi3);
            this.tabDoanhThu.Controls.Add(this.pnlKpi2);
            this.tabDoanhThu.Controls.Add(this.pnlKpi1);
            this.tabDoanhThu.Location = new System.Drawing.Point(4, 26);
            this.tabDoanhThu.Name = "tabDoanhThu";
            this.tabDoanhThu.Padding = new System.Windows.Forms.Padding(3);
            this.tabDoanhThu.Size = new System.Drawing.Size(1176, 599);
            this.tabDoanhThu.TabIndex = 0;
            this.tabDoanhThu.Text = "1. Báo Cáo Cơ Cấu Doanh Thu & Hiệu Suất Bàn";
            // 
            // dgvHieuSuatBan
            // 
            this.dgvHieuSuatBan.AllowUserToAddRows = false;
            this.dgvHieuSuatBan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHieuSuatBan.BackgroundColor = System.Drawing.Color.White;
            this.dgvHieuSuatBan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHieuSuatBan.Location = new System.Drawing.Point(15, 378);
            this.dgvHieuSuatBan.Name = "dgvHieuSuatBan";
            this.dgvHieuSuatBan.ReadOnly = true;
            this.dgvHieuSuatBan.Size = new System.Drawing.Size(1145, 208);
            this.dgvHieuSuatBan.TabIndex = 6;
            // 
            // chartTyTrongLoaiBan
            // 
            chartArea2.Name = "ChartArea1";
            this.chartTyTrongLoaiBan.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartTyTrongLoaiBan.Legends.Add(legend2);
            this.chartTyTrongLoaiBan.Location = new System.Drawing.Point(755, 102);
            this.chartTyTrongLoaiBan.Name = "chartTyTrongLoaiBan";
            this.chartTyTrongLoaiBan.Size = new System.Drawing.Size(405, 265);
            this.chartTyTrongLoaiBan.TabIndex = 5;
            this.chartTyTrongLoaiBan.Text = "chartTyTrongLoaiBan";
            title2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title2.Name = "Title1";
            title2.Text = "TỶ TRỌNG DOANH THU THEO LOẠI BÀN";
            this.chartTyTrongLoaiBan.Titles.Add(title2);
            // 
            // chartDoanhThuNgay
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThuNgay.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartDoanhThuNgay.Legends.Add(legend1);
            this.chartDoanhThuNgay.Location = new System.Drawing.Point(15, 102);
            this.chartDoanhThuNgay.Name = "chartDoanhThuNgay";
            this.chartDoanhThuNgay.Size = new System.Drawing.Size(725, 265);
            this.chartDoanhThuNgay.TabIndex = 4;
            this.chartDoanhThuNgay.Text = "chartDoanhThuNgay";
            title1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title1.Name = "Title1";
            title1.Text = "BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ VS. DỊCH VỤ)";
            this.chartDoanhThuNgay.Titles.Add(title1);
            // 
            // pnlKpi4
            // 
            this.pnlKpi4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(230)))));
            this.pnlKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi4.Controls.Add(this.lblKpiSoLuot);
            this.pnlKpi4.Controls.Add(this.lblTitleKpi4);
            this.pnlKpi4.Location = new System.Drawing.Point(885, 12);
            this.pnlKpi4.Name = "pnlKpi4";
            this.pnlKpi4.Size = new System.Drawing.Size(275, 78);
            this.pnlKpi4.TabIndex = 3;
            // 
            // lblKpiSoLuot
            // 
            this.lblKpiSoLuot.AutoSize = true;
            this.lblKpiSoLuot.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKpiSoLuot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(158)))), ((int)(((byte)(0)))));
            this.lblKpiSoLuot.Location = new System.Drawing.Point(12, 35);
            this.lblKpiSoLuot.Name = "lblKpiSoLuot";
            this.lblKpiSoLuot.Size = new System.Drawing.Size(102, 25);
            this.lblKpiSoLuot.TabIndex = 1;
            this.lblKpiSoLuot.Text = "0 Hóa đơn";
            // 
            // lblTitleKpi4
            // 
            this.lblTitleKpi4.AutoSize = true;
            this.lblTitleKpi4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleKpi4.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleKpi4.Location = new System.Drawing.Point(12, 10);
            this.lblTitleKpi4.Name = "lblTitleKpi4";
            this.lblTitleKpi4.Size = new System.Drawing.Size(106, 13);
            this.lblTitleKpi4.TabIndex = 0;
            this.lblTitleKpi4.Text = "TỔNG LƯỢT KHÁCH";
            // 
            // pnlKpi3
            // 
            this.pnlKpi3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(237)))), ((int)(((byte)(238)))));
            this.pnlKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi3.Controls.Add(this.lblKpiTienDV);
            this.pnlKpi3.Controls.Add(this.lblTitleKpi3);
            this.pnlKpi3.Location = new System.Drawing.Point(595, 12);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Size = new System.Drawing.Size(275, 78);
            this.pnlKpi3.TabIndex = 2;
            // 
            // lblKpiTienDV
            // 
            this.lblKpiTienDV.AutoSize = true;
            this.lblKpiTienDV.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKpiTienDV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblKpiTienDV.Location = new System.Drawing.Point(12, 35);
            this.lblKpiTienDV.Name = "lblKpiTienDV";
            this.lblKpiTienDV.Size = new System.Drawing.Size(39, 25);
            this.lblKpiTienDV.TabIndex = 1;
            this.lblKpiTienDV.Text = "0 đ";
            // 
            // lblTitleKpi3
            // 
            this.lblTitleKpi3.AutoSize = true;
            this.lblTitleKpi3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleKpi3.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleKpi3.Location = new System.Drawing.Point(12, 10);
            this.lblTitleKpi3.Name = "lblTitleKpi3";
            this.lblTitleKpi3.Size = new System.Drawing.Size(113, 13);
            this.lblTitleKpi3.TabIndex = 0;
            this.lblTitleKpi3.Text = "DOANH THU DỊCH VỤ";
            // 
            // pnlKpi2
            // 
            this.pnlKpi2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(248)))), ((int)(((byte)(238)))));
            this.pnlKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi2.Controls.Add(this.lblKpiTienGio);
            this.pnlKpi2.Controls.Add(this.lblTitleKpi2);
            this.pnlKpi2.Location = new System.Drawing.Point(305, 12);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Size = new System.Drawing.Size(275, 78);
            this.pnlKpi2.TabIndex = 1;
            // 
            // lblKpiTienGio
            // 
            this.lblKpiTienGio.AutoSize = true;
            this.lblKpiTienGio.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKpiTienGio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblKpiTienGio.Location = new System.Drawing.Point(12, 35);
            this.lblKpiTienGio.Name = "lblKpiTienGio";
            this.lblKpiTienGio.Size = new System.Drawing.Size(39, 25);
            this.lblKpiTienGio.TabIndex = 1;
            this.lblKpiTienGio.Text = "0 đ";
            // 
            // lblTitleKpi2
            // 
            this.lblTitleKpi2.AutoSize = true;
            this.lblTitleKpi2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleKpi2.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleKpi2.Location = new System.Drawing.Point(12, 10);
            this.lblTitleKpi2.Name = "lblTitleKpi2";
            this.lblTitleKpi2.Size = new System.Drawing.Size(116, 13);
            this.lblTitleKpi2.TabIndex = 0;
            this.lblTitleKpi2.Text = "DOANH THU TIỀN GIỜ";
            // 
            // pnlKpi1
            // 
            this.pnlKpi1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.pnlKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi1.Controls.Add(this.lblKpiTongDoanhThu);
            this.pnlKpi1.Controls.Add(this.lblTitleKpi1);
            this.pnlKpi1.Location = new System.Drawing.Point(15, 12);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Size = new System.Drawing.Size(275, 78);
            this.pnlKpi1.TabIndex = 0;
            // 
            // lblKpiTongDoanhThu
            // 
            this.lblKpiTongDoanhThu.AutoSize = true;
            this.lblKpiTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKpiTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblKpiTongDoanhThu.Location = new System.Drawing.Point(12, 35);
            this.lblKpiTongDoanhThu.Name = "lblKpiTongDoanhThu";
            this.lblKpiTongDoanhThu.Size = new System.Drawing.Size(39, 25);
            this.lblKpiTongDoanhThu.TabIndex = 1;
            this.lblKpiTongDoanhThu.Text = "0 đ";
            // 
            // lblTitleKpi1
            // 
            this.lblTitleKpi1.AutoSize = true;
            this.lblTitleKpi1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleKpi1.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleKpi1.Location = new System.Drawing.Point(12, 10);
            this.lblTitleKpi1.Name = "lblTitleKpi1";
            this.lblTitleKpi1.Size = new System.Drawing.Size(98, 13);
            this.lblTitleKpi1.TabIndex = 0;
            this.lblTitleKpi1.Text = "TỔNG DOANH THU";
            // 
            // tabDichVuTonKho
            // 
            this.tabDichVuTonKho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabDichVuTonKho.Controls.Add(this.dgvCanhBaoTonKho);
            this.tabDichVuTonKho.Controls.Add(this.btnXuatNhapKhoCSV);
            this.tabDichVuTonKho.Controls.Add(this.lblCanhBao);
            this.tabDichVuTonKho.Controls.Add(this.chartKhungGio);
            this.tabDichVuTonKho.Controls.Add(this.chartTop5DichVu);
            this.tabDichVuTonKho.Location = new System.Drawing.Point(4, 26);
            this.tabDichVuTonKho.Name = "tabDichVuTonKho";
            this.tabDichVuTonKho.Padding = new System.Windows.Forms.Padding(3);
            this.tabDichVuTonKho.Size = new System.Drawing.Size(1176, 599);
            this.tabDichVuTonKho.TabIndex = 1;
            this.tabDichVuTonKho.Text = "2. Top Dịch Vụ Bán Chạy & Cảnh Báo Tồn Kho";
            // 
            // dgvCanhBaoTonKho
            // 
            this.dgvCanhBaoTonKho.AllowUserToAddRows = false;
            this.dgvCanhBaoTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCanhBaoTonKho.BackgroundColor = System.Drawing.Color.White;
            this.dgvCanhBaoTonKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCanhBaoTonKho.Location = new System.Drawing.Point(15, 370);
            this.dgvCanhBaoTonKho.Name = "dgvCanhBaoTonKho";
            this.dgvCanhBaoTonKho.ReadOnly = true;
            this.dgvCanhBaoTonKho.Size = new System.Drawing.Size(1145, 215);
            this.dgvCanhBaoTonKho.TabIndex = 4;
            this.dgvCanhBaoTonKho.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCanhBaoTonKho_CellFormatting);
            // 
            // btnXuatNhapKhoCSV
            // 
            this.btnXuatNhapKhoCSV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnXuatNhapKhoCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatNhapKhoCSV.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuatNhapKhoCSV.ForeColor = System.Drawing.Color.White;
            this.btnXuatNhapKhoCSV.Location = new System.Drawing.Point(940, 332);
            this.btnXuatNhapKhoCSV.Name = "btnXuatNhapKhoCSV";
            this.btnXuatNhapKhoCSV.Size = new System.Drawing.Size(220, 32);
            this.btnXuatNhapKhoCSV.TabIndex = 3;
            this.btnXuatNhapKhoCSV.Text = "Xuất Phiếu Nhập Kho (CSV)";
            this.btnXuatNhapKhoCSV.UseVisualStyleBackColor = false;
            this.btnXuatNhapKhoCSV.Click += new System.EventHandler(this.btnXuatNhapKhoCSV_Click);
            // 
            // lblCanhBao
            // 
            this.lblCanhBao.AutoSize = true;
            this.lblCanhBao.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCanhBao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblCanhBao.Location = new System.Drawing.Point(15, 340);
            this.lblCanhBao.Name = "lblCanhBao";
            this.lblCanhBao.Size = new System.Drawing.Size(427, 19);
            this.lblCanhBao.TabIndex = 2;
            this.lblCanhBao.Text = "⚠ DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (TonKho <= 10)";
            // 
            // chartKhungGio
            // 
            chartArea4.Name = "ChartArea1";
            this.chartKhungGio.ChartAreas.Add(chartArea4);
            this.chartKhungGio.Location = new System.Drawing.Point(595, 15);
            this.chartKhungGio.Name = "chartKhungGio";
            this.chartKhungGio.Size = new System.Drawing.Size(565, 305);
            this.chartKhungGio.TabIndex = 1;
            this.chartKhungGio.Text = "chartKhungGio";
            title4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title4.Name = "Title1";
            title4.Text = "PHÂN BỐ LƯỢT KHÁCH THEO KHUNG GIỜ TRONG NGÀY";
            this.chartKhungGio.Titles.Add(title4);
            // 
            // chartTop5DichVu
            // 
            chartArea3.Name = "ChartArea1";
            this.chartTop5DichVu.ChartAreas.Add(chartArea3);
            this.chartTop5DichVu.Location = new System.Drawing.Point(15, 15);
            this.chartTop5DichVu.Name = "chartTop5DichVu";
            this.chartTop5DichVu.Size = new System.Drawing.Size(565, 305);
            this.chartTop5DichVu.TabIndex = 0;
            this.chartTop5DichVu.Text = "chartTop5DichVu";
            title3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title3.Name = "Title1";
            title3.Text = "TOP 5 DỊCH VỤ & ĐỒ UỐNG BÁN CHẠY NHẤT";
            this.chartTop5DichVu.Titles.Add(title3);
            // 
            // frmStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 681);
            this.Controls.Add(this.tabReport);
            this.Controls.Add(this.pnlFilter);
            this.Name = "frmStatistics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo Cáo & Thống Kê Kinh Doanh (frmStatistics)";
            this.Load += new System.EventHandler(this.frmStatistics_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.tabReport.ResumeLayout(false);
            this.tabDoanhThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTyTrongLoaiBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuNgay)).EndInit();
            this.pnlKpi4.ResumeLayout(false);
            this.pnlKpi4.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.tabDichVuTonKho.ResumeLayout(false);
            this.tabDichVuTonKho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKhungGio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTop5DichVu)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblLoaiBan;
        private System.Windows.Forms.ComboBox cboLoaiBan;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnXuatCSV;
        private System.Windows.Forms.TabControl tabReport;
        private System.Windows.Forms.TabPage tabDoanhThu;
        private System.Windows.Forms.TabPage tabDichVuTonKho;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpiTongDoanhThu;
        private System.Windows.Forms.Label lblTitleKpi1;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpiTienGio;
        private System.Windows.Forms.Label lblTitleKpi2;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpiTienDV;
        private System.Windows.Forms.Label lblTitleKpi3;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblKpiSoLuot;
        private System.Windows.Forms.Label lblTitleKpi4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThuNgay;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTyTrongLoaiBan;
        private System.Windows.Forms.DataGridView dgvHieuSuatBan;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTop5DichVu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKhungGio;
        private System.Windows.Forms.Label lblCanhBao;
        private System.Windows.Forms.Button btnXuatNhapKhoCSV;
        private System.Windows.Forms.DataGridView dgvCanhBaoTonKho;
    }
}