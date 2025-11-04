create database QL_SPHoaDon
CREATE TABLE tbl_KhachHang (
    MaKhachHang NVARCHAR(10) NOT NULL,
    TenKH NVARCHAR(100),
    DiaChi NVARCHAR(255),
    SoDienThoai VARCHAR(15),
	MatKhau varchar(50),
    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKhachHang)
);

CREATE TABLE tbl_SanPham (
    MaSanPham NVARCHAR(10) NOT NULL,
    TenSP NVARCHAR(100),
    DonGia INT,
    HinhAnh NVARCHAR(255),
    MoTa NVARCHAR(500),
    SoLuongTon INT,
    CONSTRAINT PK_SanPham PRIMARY KEY (MaSanPham)
);

CREATE TABLE tbl_HoaDon (
    MaHoaDon NVARCHAR(10) NOT NULL,
    NgayHoaDon DATETIME,
    MaKH NVARCHAR(10),
    CONSTRAINT PK_HoaDon PRIMARY KEY (MaHoaDon),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKH) REFERENCES tbl_KhachHang(MaKhachHang)
);

CREATE TABLE tbl_ChiTiet (
    MaHD NVARCHAR(10) NOT NULL,
    MaSP NVARCHAR(10) NOT NULL,
    SoLuong INT,
    CONSTRAINT PK_ChiTiet PRIMARY KEY (MaHD, MaSP), 
    CONSTRAINT FK_ChiTiet_HoaDon FOREIGN KEY (MaHD) REFERENCES tbl_HoaDon(MaHoaDon),
    CONSTRAINT FK_ChiTiet_SanPham FOREIGN KEY (MaSP) REFERENCES tbl_SanPham(MaSanPham)
);

INSERT INTO tbl_KhachHang (MaKhachHang, TenKH, DiaChi, SoDienThoai, MatKhau) VALUES
(N'KH01', N'Nguyễn Văn An', N'123 Giải Phóng, Hà Nội', '0901234567','123'),
(N'KH02', N'Trần Thị Bình', N'456 Lê Lợi, TPHCM', '0918765432','123'),
(N'KH03', N'Lê Hoàng Cường', N'789 Hùng Vương, Đà Nẵng', '0988888888','123');

INSERT INTO tbl_SanPham (MaSanPham, TenSP, DonGia, HinhAnh, MoTa, SoLuongTon) VALUES
(N'SP01', N'Sách "AI Căn Bản"', 150000, 's1.jpg', N'Sách về Trí tuệ nhân tạo', 100),
(N'SP02', N'Bàn phím cơ', 1200000, 's2.jpg', N'Bàn phím cơ TKL, Blue switch', 50),
(N'SP03', N'Chuột quang không dây', 350000, 's3.jpg', N'Chuột 6 nút bấm, 1600 DPI', 75),
(N'SP04', N'Màn hình LCD 24 inch', 4500000, 's4.jpg', N'Màn hình 144Hz, Full HD', 20);

INSERT INTO tbl_HoaDon (MaHoaDon, NgayHoaDon, MaKH) VALUES
(N'HD001', '2025-11-01', N'KH01'), 
(N'HD002', '2025-11-02', N'KH02'), 
(N'HD003', '2025-11-03', N'KH01'); 



INSERT INTO tbl_ChiTiet (MaHD, MaSP, SoLuong) VALUES
(N'HD001', N'SP01', 2),
(N'HD001', N'SP03', 1);


INSERT INTO tbl_ChiTiet (MaHD, MaSP, SoLuong) VALUES
(N'HD002', N'SP02', 1);


INSERT INTO tbl_ChiTiet (MaHD, MaSP, SoLuong) VALUES
(N'HD003', N'SP04', 1),
(N'HD003', N'SP02', 1);