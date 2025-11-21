create table NhaCungCap(
	MaNCC nvarchar(10) not null primary key,
	TenNCC nvarchar(100) not null
);

create table SanPham(
	MaSP nvarchar(10) not null primary key,
	TenSP nvarchar(100)  not null,
	DonGia decimal(18, 2) not null default 0
);

create table PhieuNhap(
	MaPN nvarchar(10) not null primary key,
	NgayNhap date not null,
	MaNCC nvarchar(10)  not null,
	ThanhTien decimal(18, 2)  not null default 0,
	constraint FK_PhieuNhap_NhaCungCap foreign key (MaNCC) references NhaCungCap(MaNCC)
);

create table ChiTietPhieuNhap(
	MaPN nvarchar(10) not null,
	MaSP nvarchar(10) not null,
	SoLuong int not null default 1,
	DonGia decimal(18, 2) not null,
	constraint PK_ChiTietPhieuNhap primary key (MaPN, MaSP),
	constraint FK_ChiTiet_PhieuNhap foreign key (MaPN) references PhieuNhap(MaPN),
	constraint FK_ChiTiet_SanPham foreign key (MaSP) references SanPham(MaSP)
);
USE QLPNH;
GO
INSERT INTO NhaCungCap (MaNCC, TenNCC)
VALUES
    ('NCC01', N'Điện máy Chợ Lớn'),
    ('NCC02', N'Điện máy Nguyễn Kim'),
    ('NCC03', N'Điện máy Xanh'),
    ('NCC04', N'Thiên Hòa'),
    ('NCC05', N'Phong Vũ'),
    ('NCC06', N'FPT Shop'),
    ('NCC07', N'Thế Giới Di Động'),
    ('NCC08', N'CellS'),
    ('NCC09', N'Hoàng Hà Mobile'),
    ('NCC10', N'Phúc Anh Computer'),
    ('NCC11', N'An Phát Computer'),
    ('NCC12', N'Samsung Official Store');

go
insert into SanPham (MaSP, TenSP, DonGia)
values
    ('SP001', N'TIVI SONY 32inch', 5400000),
    ('SP002', N'TỦ LẠNH TOSHIBA', 7600000),
    ('SP003', N'MÁY GIẶT LG 9KG', 8500000),
    ('SP004', N'ĐIỀU HÒA PANASONIC 1HP', 10200000),
    ('SP005', N'LAPTOP DELL INSPIRON', 15700000),
    ('SP006', N'IPHONE 15 PRO MAX', 32000000),
    ('SP007', N'NỒI CƠM ĐIỆN CUCKOO', 4100000),
    ('SP008', N'MÁY HÚT BỤI DYSON V12', 17500000),
    ('SP009', N'LOA BLUETOOTH MARSHALL', 6800000),
    ('SP010', N'BÀN PHÍM CƠ LOGITECH', 3200000),
    ('SP011', N'MÀN HÌNH LG ULTRAGEAR 27INCH', 7900000),
    ('SP012', N'TAI NGHE SONY WH-1000XM5', 8990000);
go



CREATE PROCEDURE sp_PhieuNhap_UpdateThanhTien
    @MaPN NVARCHAR(15)
AS
BEGIN
    DECLARE @TongTien DECIMAL(18, 2);
    SELECT @TongTien = SUM(SoLuong * DonGia)
    FROM ChiTietPhieuNhap
    WHERE MaPN = @MaPN;
    UPDATE PhieuNhap
    SET ThanhTien = ISNULL(@TongTien, 0) 
    WHERE MaPN = @MaPN;
END
GO

-- Lấy tất cả Nhà cung cấp cho ComboBox
CREATE PROCEDURE sp_NhaCungCap_GetAll
AS
BEGIN
    SELECT MaNCC, TenNCC FROM NhaCungCap;
END
GO

-- Lấy tất cả Sản phẩm cho ComboBox
CREATE PROCEDURE sp_SanPham_GetAll
AS
BEGIN
    SELECT MaSP, TenSP FROM SanPham;
END
GO
ALTER PROCEDURE sp_SanPham_GetAll
AS
BEGIN
    -- Sửa lại: Thêm cột DonGia vào
    SELECT MaSP, TenSP, DonGia FROM SanPham;
END
GO

-- Lấy tất cả Mã Phiếu Nhập cho ComboBox
CREATE PROCEDURE sp_PhieuNhap_GetAllMaPN
AS
BEGIN
    SELECT MaPN FROM PhieuNhap ORDER BY NgayNhap DESC;
END
GO
ALTER PROCEDURE sp_PhieuNhap_GetAllMaPN
AS
BEGIN
    -- Phiên bản này trả về 4 cột, khớp với code C#
    SELECT MaPN, NgayNhap, MaNCC, ThanhTien 
    FROM PhieuNhap 
    ORDER BY NgayNhap DESC;
END
GO

CREATE PROCEDURE sp_ChiTietPhieuNhap_GetByMaPN
    @MaPN NVARCHAR(15)
AS
BEGIN
    SELECT MaPN, MaSP, DonGia, SoLuong 
    FROM ChiTietPhieuNhap 
    WHERE MaPN = @MaPN;
END
GO

-- Lấy Đơn giá khi chọn Mã Sản Phẩm
CREATE PROCEDURE sp_SanPham_GetDonGiaById
    @MaSP NVARCHAR(10)
AS
BEGIN
    SELECT DonGia FROM SanPham WHERE MaSP = @MaSP;
END
GO

-- Lấy thông tin 1 Phiếu Nhập (để hiển thị lên groupbox "Phiếu nhập")
CREATE PROCEDURE sp_PhieuNhap_GetById
    @MaPN NVARCHAR(15)
AS
BEGIN
    SELECT MaPN, NgayNhap, MaNCC, ThanhTien 
    FROM PhieuNhap 
    WHERE MaPN = @MaPN;
END
GO

-- Lấy chi tiết của 1 Phiếu Nhập (để hiển thị lên DataGridView)
CREATE PROCEDURE sp_ChiTietPhieuNhap_GetByMaPN
    @MaPN NVARCHAR(15)
AS
BEGIN
    SELECT MaPN, MaSP, DonGia, SoLuong 
    FROM ChiTietPhieuNhap 
    WHERE MaPN = @MaPN;
END
GO

CREATE PROCEDURE sp_ChiTietPhieuNhap_GetAllPN
AS
BEGIN
    SELECT c.MaPN, c.MaSP, c.DonGia, c.SoLuong 
    FROM ChiTietPhieuNhap c
   JOIN 
        PhieuNhap p ON p.MaPN = c.MaPN;
END
GO

--INSERT_PhieuNhap
CREATE PROCEDURE sp_PhieuNhap_Insert
    @MaPN NVARCHAR(15),
    @NgayNhap DATE,
    @MaNCC NVARCHAR(10)
AS
BEGIN
    INSERT INTO PhieuNhap (MaPN, NgayNhap, MaNCC, ThanhTien)
    VALUES (@MaPN, @NgayNhap, @MaNCC, 0);
END
GO

ALTER PROCEDURE sp_PhieuNhap_Insert
    @MaPhieuNhap NVARCHAR(15),  -- Đổi tên cho khớp C#
    @NgayNhap DATE,
    @MaNhaCungCap NVARCHAR(10), -- Đổi tên cho khớp C#
    @ThanhTien DECIMAL(18, 2)  -- Thêm tham số còn thiếu
AS
BEGIN
    INSERT INTO PhieuNhap (MaPN, NgayNhap, MaNCC, ThanhTien)
    VALUES (@MaPhieuNhap, @NgayNhap, @MaNhaCungCap, @ThanhTien);
END
GO



delete from ChiTietPhieuNhap;
go
delete from PhieuNhap;
go
SELECT * FROM PhieuNhap;
SELECT * FROM ChiTietPhieuNhap;
COMMIT;
GO

EXEC sp_PhieuNhap_Insert 
    @MaPhieuNhap = 'PN01',
    @NgayNhap = '2025-01-01',
    @MaNhaCungCap = 'NCC01',
    @ThanhTien = 0;

EXEC sp_ChiTietPhieuNhap_Upsert 
    @MaPN = 'PN01',
    @MaSP = 'SP001',
    @SoLuong = 2,
    @DonGia = 5400000;

SELECT * FROM ChiTietPhieuNhap WHERE MaPN = 'PN01';
SELECT * FROM PhieuNhap WHERE MaPN = 'PN01';

--USPERT
CREATE PROCEDURE sp_ChiTietPhieuNhap_Upsert
    @MaPN NVARCHAR(15),
    @MaSP NVARCHAR(10),
    @SoLuong INT,
    @DonGia DECIMAL(18, 2)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaPN = @MaPN AND MaSP = @MaSP)
    BEGIN
        UPDATE ChiTietPhieuNhap
        SET SoLuong = @SoLuong,
            DonGia = @DonGia 
        WHERE MaPN = @MaPN AND MaSP = @MaSP;
    END
    ELSE
    BEGIN
        INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuong, DonGia)
        VALUES (@MaPN, @MaSP, @SoLuong, @DonGia);
    END

    EXEC sp_PhieuNhap_UpdateThanhTien @MaPN = @MaPN;
END
GO

--DELETE 
CREATE PROCEDURE sp_ChiTietPhieuNhap_Delete
    @MaPN NVARCHAR(15),
    @MaSP NVARCHAR(10)
AS
BEGIN
    DELETE FROM ChiTietPhieuNhap
    WHERE MaPN = @MaPN AND MaSP = @MaSP;
    EXEC sp_PhieuNhap_UpdateThanhTien @MaPN = @MaPN;
END
GO

ALTER PROCEDURE sp_PhieuNhap_GetAllMaPN
AS
BEGIN
    SELECT MaPN, NgayNhap, MaNCC, ThanhTien 
    FROM PhieuNhap 
    ORDER BY NgayNhap DESC;
END
GO
