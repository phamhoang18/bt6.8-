CREATE DATABASE BilliardsDB;
GO
USE BilliardsDB;
GO

CREATE TABLE BanBida (
    MaBan INT PRIMARY KEY IDENTITY(1,1),
    TenBan NVARCHAR(50) NOT NULL,
    LoaiBan NVARCHAR(30), 
    GiaTheoGio DECIMAL(18,2) NOT NULL,
    TrangThai NVARCHAR(20) DEFAULT N'Trống' 
);

CREATE TABLE MenuDichVu (
    MaDV INT PRIMARY KEY IDENTITY(1,1),
    TenDV NVARCHAR(100) NOT NULL,
    LoaiDV NVARCHAR(30), 
    DonGia DECIMAL(18,2) NOT NULL,
    TonKho INT DEFAULT 0
);

CREATE TABLE HoaDon (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    MaBan INT FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau DATETIME NOT NULL,
    GioKetThuc DATETIME NULL,
    TienGioChoi DECIMAL(18,2) DEFAULT 0,
    TienDichVu DECIMAL(18,2) DEFAULT 0,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    TrangThai BIT DEFAULT 0 
);

CREATE TABLE ChiTietHoaDon (
    MaHD INT FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaDV INT FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong INT CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2),
    PRIMARY KEY (MaHD, MaDV)
);
GO

INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Lỗ 02', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Lỗ 03', N'Pool (Lỗ)', 60000, N'Bảo trì'),
(N'Bàn Carom 01', N'Carom (Phăng)', 80000, N'Trống'),
(N'Bàn Carom 02', N'Carom (Phăng)', 80000, N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker', 120000, N'Trống');

INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting Dâu', N'Đồ uống', 15000, 8),
(N'Bò húc (RedBull Thái)', N'Đồ uống', 18000, 7),
(N'Trà chanh giải nhiệt', N'Đồ uống', 15000, 50),
(N'Mì xào bò trứng', N'Đồ ăn', 35000, 5),
(N'Cơm chiên dương châu', N'Đồ ăn', 40000, 20),
(N'Thuê gậy Carbon Pro', N'Phụ kiện', 50000, 12),
(N'Phấn bida cao cấp', N'Phụ kiện', 10000, 30);

INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1, DATEADD(HOUR, -3, DATEADD(DAY, -1, GETDATE())), DATEADD(DAY, -1, GETDATE()), 180000, 65000, 0, 1),
(4, DATEADD(HOUR, -2, DATEADD(DAY, -1, GETDATE())), DATEADD(DAY, -1, GETDATE()), 160000, 30000, 10000, 1),
(6, DATEADD(HOUR, -4, GETDATE()), DATEADD(HOUR, -1, GETDATE()), 360000, 120000, 20000, 1);

INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(1, 1, 2, 15000), (1, 4, 1, 35000),
(2, 3, 2, 15000),
(3, 2, 2, 18000), (3, 4, 1, 35000), (3, 6, 1, 50000);
GO