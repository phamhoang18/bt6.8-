namespace Billiardsclubmanagement.GUI
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnQuanLyMenu = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.flpBanBida = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlLeftHeader = new System.Windows.Forms.Panel();
            this.lblChuThich = new System.Windows.Forms.Label();
            this.lblSoDoBan = new System.Windows.Forms.Label();
            this.grpGoiDichVu = new System.Windows.Forms.GroupBox();
            this.dgvChiTietHD = new System.Windows.Forms.DataGridView();
            this.colMaDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.btnGiamMon = new System.Windows.Forms.Button();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.cboDichVu = new System.Windows.Forms.ComboBox();
            this.grpThongTinBan = new System.Windows.Forms.GroupBox();
            this.btnChuyenBan = new System.Windows.Forms.Button();
            this.cboBanChuyenDen = new System.Windows.Forms.ComboBox();
            this.btnBaoTri = new System.Windows.Forms.Button();
            this.btnMoBan = new System.Windows.Forms.Button();
            this.lblThoiGianChoi = new System.Windows.Forms.Label();
            this.lblGioBatDau = new System.Windows.Forms.Label();
            this.lblLoaiVaGia = new System.Windows.Forms.Label();
            this.lblTenBanDangChon = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.lblTongTienTamTinh = new System.Windows.Forms.Label();
            this.tmrDemGio = new System.Windows.Forms.Timer(this.components);
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.pnlLeftHeader.SuspendLayout();
            this.grpGoiDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.grpThongTinBan.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(54)))), ((int)(((byte)(97)))));
            this.pnlTop.Controls.Add(this.btnThongKe);
            this.pnlTop.Controls.Add(this.btnQuanLyMenu);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1234, 55);
            this.pnlTop.TabIndex = 0;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKe.ForeColor = System.Drawing.Color.Black;
            this.btnThongKe.Location = new System.Drawing.Point(1052, 10);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(165, 35);
            this.btnThongKe.TabIndex = 2;
            this.btnThongKe.Text = "Báo Cáo & Thống Kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnQuanLyMenu
            // 
            this.btnQuanLyMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuanLyMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnQuanLyMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyMenu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanLyMenu.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyMenu.Location = new System.Drawing.Point(878, 10);
            this.btnQuanLyMenu.Name = "btnQuanLyMenu";
            this.btnQuanLyMenu.Size = new System.Drawing.Size(165, 35);
            this.btnQuanLyMenu.TabIndex = 1;
            this.btnQuanLyMenu.Text = "Quản Lý Menu & Kho";
            this.btnQuanLyMenu.UseVisualStyleBackColor = false;
            this.btnQuanLyMenu.Click += new System.EventHandler(this.btnQuanLyMenu_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(542, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BILLIARDS CLUB MANAGEMENT SYSTEM - QUẢN LÝ BÀN & DỊCH VỤ";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 55);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.flpBanBida);
            this.splitContainer1.Panel1.Controls.Add(this.pnlLeftHeader);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel2.Controls.Add(this.grpGoiDichVu);
            this.splitContainer1.Panel2.Controls.Add(this.grpThongTinBan);
            this.splitContainer1.Panel2.Controls.Add(this.pnlBottom);
            this.splitContainer1.Panel2.Padding = new System.Windows.Forms.Padding(8);
            this.splitContainer1.Size = new System.Drawing.Size(1234, 656);
            this.splitContainer1.SplitterDistance = 680;
            this.splitContainer1.TabIndex = 1;
            // 
            // flpBanBida
            // 
            this.flpBanBida.AutoScroll = true;
            this.flpBanBida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.flpBanBida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBanBida.Location = new System.Drawing.Point(0, 42);
            this.flpBanBida.Name = "flpBanBida";
            this.flpBanBida.Padding = new System.Windows.Forms.Padding(12);
            this.flpBanBida.Size = new System.Drawing.Size(680, 614);
            this.flpBanBida.TabIndex = 1;
            // 
            // pnlLeftHeader
            // 
            this.pnlLeftHeader.BackColor = System.Drawing.Color.White;
            this.pnlLeftHeader.Controls.Add(this.lblChuThich);
            this.pnlLeftHeader.Controls.Add(this.lblSoDoBan);
            this.pnlLeftHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftHeader.Name = "pnlLeftHeader";
            this.pnlLeftHeader.Size = new System.Drawing.Size(680, 42);
            this.pnlLeftHeader.TabIndex = 0;
            // 
            // lblChuThich
            // 
            this.lblChuThich.AutoSize = true;
            this.lblChuThich.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChuThich.Location = new System.Drawing.Point(335, 13);
            this.lblChuThich.Name = "lblChuThich";
            this.lblChuThich.Size = new System.Drawing.Size(316, 15);
            this.lblChuThich.TabIndex = 1;
            this.lblChuThich.Text = "■ Xanh: Trống   ■ Đỏ cam: Đang chơi   ■ Xám: Bảo trì";
            // 
            // lblSoDoBan
            // 
            this.lblSoDoBan.AutoSize = true;
            this.lblSoDoBan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoDoBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(54)))), ((int)(((byte)(97)))));
            this.lblSoDoBan.Location = new System.Drawing.Point(14, 11);
            this.lblSoDoBan.Name = "lblSoDoBan";
            this.lblSoDoBan.Size = new System.Drawing.Size(214, 20);
            this.lblSoDoBan.TabIndex = 0;
            this.lblSoDoBan.Text = "SƠ ĐỒ BÀN BIDA TRỰC QUAN";
            // 
            // grpGoiDichVu
            // 
            this.grpGoiDichVu.Controls.Add(this.dgvChiTietHD);
            this.grpGoiDichVu.Controls.Add(this.btnXoaMon);
            this.grpGoiDichVu.Controls.Add(this.btnGiamMon);
            this.grpGoiDichVu.Controls.Add(this.btnThemMon);
            this.grpGoiDichVu.Controls.Add(this.nudSoLuong);
            this.grpGoiDichVu.Controls.Add(this.cboDichVu);
            this.grpGoiDichVu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGoiDichVu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGoiDichVu.Location = new System.Drawing.Point(8, 178);
            this.grpGoiDichVu.Name = "grpGoiDichVu";
            this.grpGoiDichVu.Size = new System.Drawing.Size(534, 402);
            this.grpGoiDichVu.TabIndex = 2;
            this.grpGoiDichVu.TabStop = false;
            this.grpGoiDichVu.Text = "GỌI ĐỒ UỐNG / ĐỒ ĂN / PHỤ KIỆN";
            // 
            // dgvChiTietHD
            // 
            this.dgvChiTietHD.AllowUserToAddRows = false;
            this.dgvChiTietHD.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChiTietHD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietHD.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTietHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietHD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaDV,
            this.colTenDV,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien});
            this.dgvChiTietHD.Location = new System.Drawing.Point(12, 105);
            this.dgvChiTietHD.Name = "dgvChiTietHD";
            this.dgvChiTietHD.ReadOnly = true;
            this.dgvChiTietHD.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietHD.Size = new System.Drawing.Size(510, 285);
            this.dgvChiTietHD.TabIndex = 5;
            // 
            // colMaDV
            // 
            this.colMaDV.DataPropertyName = "MaDV";
            this.colMaDV.FillWeight = 12F;
            this.colMaDV.HeaderText = "Mã";
            this.colMaDV.Name = "colMaDV";
            this.colMaDV.ReadOnly = true;
            // 
            // colTenDV
            // 
            this.colTenDV.DataPropertyName = "TenDV";
            this.colTenDV.FillWeight = 38F;
            this.colTenDV.HeaderText = "Tên dịch vụ / Món";
            this.colTenDV.Name = "colTenDV";
            this.colTenDV.ReadOnly = true;
            // 
            // colSoLuong
            // 
            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.FillWeight = 12F;
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.FillWeight = 18F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.FillWeight = 20F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            // 
            // btnXoaMon
            // 
            this.btnXoaMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnXoaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaMon.ForeColor = System.Drawing.Color.White;
            this.btnXoaMon.Location = new System.Drawing.Point(116, 65);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(95, 30);
            this.btnXoaMon.TabIndex = 4;
            this.btnXoaMon.Text = "Xóa món";
            this.btnXoaMon.UseVisualStyleBackColor = false;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            // 
            // btnGiamMon
            // 
            this.btnGiamMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnGiamMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiamMon.Location = new System.Drawing.Point(12, 65);
            this.btnGiamMon.Name = "btnGiamMon";
            this.btnGiamMon.Size = new System.Drawing.Size(95, 30);
            this.btnGiamMon.TabIndex = 3;
            this.btnGiamMon.Text = "- Giảm 1";
            this.btnGiamMon.UseVisualStyleBackColor = false;
            this.btnGiamMon.Click += new System.EventHandler(this.btnGiamMon_Click);
            // 
            // btnThemMon
            // 
            this.btnThemMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnThemMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMon.ForeColor = System.Drawing.Color.White;
            this.btnThemMon.Location = new System.Drawing.Point(342, 26);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(110, 30);
            this.btnThemMon.TabIndex = 2;
            this.btnThemMon.Text = "+ Thêm món";
            this.btnThemMon.UseVisualStyleBackColor = false;
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudSoLuong.Location = new System.Drawing.Point(268, 28);
            this.nudSoLuong.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(65, 25);
            this.nudSoLuong.TabIndex = 1;
            this.nudSoLuong.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cboDichVu
            // 
            this.cboDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDichVu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDichVu.FormattingEnabled = true;
            this.cboDichVu.Location = new System.Drawing.Point(12, 28);
            this.cboDichVu.Name = "cboDichVu";
            this.cboDichVu.Size = new System.Drawing.Size(248, 25);
            this.cboDichVu.TabIndex = 0;
            // 
            // grpThongTinBan
            // 
            this.grpThongTinBan.Controls.Add(this.btnChuyenBan);
            this.grpThongTinBan.Controls.Add(this.cboBanChuyenDen);
            this.grpThongTinBan.Controls.Add(this.btnBaoTri);
            this.grpThongTinBan.Controls.Add(this.btnMoBan);
            this.grpThongTinBan.Controls.Add(this.lblThoiGianChoi);
            this.grpThongTinBan.Controls.Add(this.lblGioBatDau);
            this.grpThongTinBan.Controls.Add(this.lblLoaiVaGia);
            this.grpThongTinBan.Controls.Add(this.lblTenBanDangChon);
            this.grpThongTinBan.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpThongTinBan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongTinBan.Location = new System.Drawing.Point(8, 8);
            this.grpThongTinBan.Name = "grpThongTinBan";
            this.grpThongTinBan.Size = new System.Drawing.Size(534, 170);
            this.grpThongTinBan.TabIndex = 1;
            this.grpThongTinBan.TabStop = false;
            this.grpThongTinBan.Text = "THÔNG TIN BÀN ĐANG CHỌN";
            // 
            // btnChuyenBan
            // 
            this.btnChuyenBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnChuyenBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenBan.ForeColor = System.Drawing.Color.White;
            this.btnChuyenBan.Location = new System.Drawing.Point(416, 114);
            this.btnChuyenBan.Name = "btnChuyenBan";
            this.btnChuyenBan.Size = new System.Drawing.Size(106, 36);
            this.btnChuyenBan.TabIndex = 7;
            this.btnChuyenBan.Text = "Chuyển bàn";
            this.btnChuyenBan.UseVisualStyleBackColor = false;
            this.btnChuyenBan.Click += new System.EventHandler(this.btnChuyenBan_Click);
            // 
            // cboBanChuyenDen
            // 
            this.cboBanChuyenDen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBanChuyenDen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBanChuyenDen.FormattingEnabled = true;
            this.cboBanChuyenDen.Location = new System.Drawing.Point(270, 119);
            this.cboBanChuyenDen.Name = "cboBanChuyenDen";
            this.cboBanChuyenDen.Size = new System.Drawing.Size(140, 25);
            this.cboBanChuyenDen.TabIndex = 6;
            // 
            // btnBaoTri
            // 
            this.btnBaoTri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnBaoTri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoTri.ForeColor = System.Drawing.Color.White;
            this.btnBaoTri.Location = new System.Drawing.Point(130, 114);
            this.btnBaoTri.Name = "btnBaoTri";
            this.btnBaoTri.Size = new System.Drawing.Size(128, 36);
            this.btnBaoTri.TabIndex = 5;
            this.btnBaoTri.Text = "Bảo trì / Mở lại";
            this.btnBaoTri.UseVisualStyleBackColor = false;
            this.btnBaoTri.Click += new System.EventHandler(this.btnBaoTri_Click);
            // 
            // btnMoBan
            // 
            this.btnMoBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnMoBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoBan.ForeColor = System.Drawing.Color.White;
            this.btnMoBan.Location = new System.Drawing.Point(12, 114);
            this.btnMoBan.Name = "btnMoBan";
            this.btnMoBan.Size = new System.Drawing.Size(110, 36);
            this.btnMoBan.TabIndex = 4;
            this.btnMoBan.Text = "MỞ BÀN";
            this.btnMoBan.UseVisualStyleBackColor = false;
            this.btnMoBan.Click += new System.EventHandler(this.btnMoBan_Click);
            // 
            // lblThoiGianChoi
            // 
            this.lblThoiGianChoi.AutoSize = true;
            this.lblThoiGianChoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThoiGianChoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblThoiGianChoi.Location = new System.Drawing.Point(255, 80);
            this.lblThoiGianChoi.Name = "lblThoiGianChoi";
            this.lblThoiGianChoi.Size = new System.Drawing.Size(183, 17);
            this.lblThoiGianChoi.TabIndex = 3;
            this.lblThoiGianChoi.Text = "Thời gian đã chơi: 00:00:00";
            // 
            // lblGioBatDau
            // 
            this.lblGioBatDau.AutoSize = true;
            this.lblGioBatDau.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGioBatDau.Location = new System.Drawing.Point(12, 80);
            this.lblGioBatDau.Name = "lblGioBatDau";
            this.lblGioBatDau.Size = new System.Drawing.Size(134, 17);
            this.lblGioBatDau.TabIndex = 2;
            this.lblGioBatDau.Text = "Giờ bắt đầu: --:--:--";
            // 
            // lblLoaiVaGia
            // 
            this.lblLoaiVaGia.AutoSize = true;
            this.lblLoaiVaGia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoaiVaGia.Location = new System.Drawing.Point(12, 54);
            this.lblLoaiVaGia.Name = "lblLoaiVaGia";
            this.lblLoaiVaGia.Size = new System.Drawing.Size(193, 17);
            this.lblLoaiVaGia.TabIndex = 1;
            this.lblLoaiVaGia.Text = "Loại bàn: --- | Đơn giá: 0 đ/giờ";
            // 
            // lblTenBanDangChon
            // 
            this.lblTenBanDangChon.AutoSize = true;
            this.lblTenBanDangChon.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenBanDangChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblTenBanDangChon.Location = new System.Drawing.Point(12, 24);
            this.lblTenBanDangChon.Name = "lblTenBanDangChon";
            this.lblTenBanDangChon.Size = new System.Drawing.Size(171, 23);
            this.lblTenBanDangChon.TabIndex = 0;
            this.lblTenBanDangChon.Text = "Chưa chọn bàn nào";
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlBottom.Controls.Add(this.btnThanhToan);
            this.pnlBottom.Controls.Add(this.lblTongTienTamTinh);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(8, 580);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(534, 68);
            this.pnlBottom.TabIndex = 0;
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(302, 11);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(220, 45);
            this.btnThanhToan.TabIndex = 1;
            this.btnThanhToan.Text = "TÍNH TIỀN & THANH TOÁN";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // lblTongTienTamTinh
            // 
            this.lblTongTienTamTinh.AutoSize = true;
            this.lblTongTienTamTinh.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTienTamTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(54)))), ((int)(((byte)(97)))));
            this.lblTongTienTamTinh.Location = new System.Drawing.Point(12, 22);
            this.lblTongTienTamTinh.Name = "lblTongTienTamTinh";
            this.lblTongTienTamTinh.Size = new System.Drawing.Size(134, 21);
            this.lblTongTienTamTinh.TabIndex = 0;
            this.lblTongTienTamTinh.Text = "Tiền dịch vụ: 0 đ";
            // 
            // tmrDemGio
            // 
            this.tmrDemGio.Interval = 1000;
            this.tmrDemGio.Tick += new System.EventHandler(this.tmrDemGio_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1234, 711);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Bàn Bida & Dịch Vụ Giải Trí";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.pnlLeftHeader.ResumeLayout(false);
            this.pnlLeftHeader.PerformLayout();
            this.grpGoiDichVu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.grpThongTinBan.ResumeLayout(false);
            this.grpThongTinBan.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnQuanLyMenu;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.FlowLayoutPanel flpBanBida;
        private System.Windows.Forms.Panel pnlLeftHeader;
        private System.Windows.Forms.Label lblSoDoBan;
        private System.Windows.Forms.Label lblChuThich;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Label lblTongTienTamTinh;
        private System.Windows.Forms.GroupBox grpThongTinBan;
        private System.Windows.Forms.Button btnChuyenBan;
        private System.Windows.Forms.ComboBox cboBanChuyenDen;
        private System.Windows.Forms.Button btnBaoTri;
        private System.Windows.Forms.Button btnMoBan;
        private System.Windows.Forms.Label lblThoiGianChoi;
        private System.Windows.Forms.Label lblGioBatDau;
        private System.Windows.Forms.Label lblLoaiVaGia;
        private System.Windows.Forms.Label lblTenBanDangChon;
        private System.Windows.Forms.GroupBox grpGoiDichVu;
        private System.Windows.Forms.DataGridView dgvChiTietHD;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Button btnGiamMon;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.ComboBox cboDichVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Timer tmrDemGio;
    }
}