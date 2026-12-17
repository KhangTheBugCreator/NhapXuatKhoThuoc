/*
    ============================================================
    ĐỒ ÁN: QUẢN LÝ KHO - NHẬP - BÁN THUỐC PHÒNG KHÁM
    File: database.sql
    Hệ quản trị: SQL Server (chạy trong SSMS)
    Database: QL_KhoThuocPhongKham
    Mô tả: Tạo 9 bảng, khóa chính/khóa ngoại/ràng buộc và dữ liệu mẫu.
    ------------------------------------------------------------
    TÀI KHOẢN DEMO:
      - admin  / 123456 : Quản lý kho
      - duocsi / 123456 : Dược sĩ bán thuốc
    (Mật khẩu đang lưu dạng văn bản chỉ để phục vụ đồ án demo.)
    ------------------------------------------------------------
    GHI CHÚ VỀ DỮ LIỆU NGÀY:
      Tất cả ngày nhập, ngày lập hóa đơn và hạn sử dụng được tính
      tương đối theo GETDATE() tại thời điểm chạy script. Nhờ vậy,
      sau khi chạy lại, các lô quá hạn / sắp hết hạn luôn đúng với
      thời điểm hiện tại để kiểm thử cảnh báo màu và FEFO.
    ------------------------------------------------------------
    CÁCH CHẠY: Mở file trong SSMS, chọn New Query trên master
    (hoặc database bất kỳ), nhấn F5. Script có thể chạy lại nhiều lần.
    ============================================================
*/

SET NOCOUNT ON;
GO

USE master;
GO

-- Xóa database cũ (nếu có) một cách an toàn rồi tạo lại từ đầu
IF DB_ID(N'QL_KhoThuocPhongKham') IS NOT NULL
BEGIN
    ALTER DATABASE [QL_KhoThuocPhongKham] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [QL_KhoThuocPhongKham];
END
GO

CREATE DATABASE [QL_KhoThuocPhongKham];
GO

USE [QL_KhoThuocPhongKham];
GO

/* ============================================================
   1. TẠO CÁC BẢNG
   ============================================================ */

-- 1.1. Nhân viên
CREATE TABLE dbo.NhanVien
(
    MaNV        NVARCHAR(10)  NOT NULL,
    TenNV       NVARCHAR(100) NOT NULL,
    TenDangNhap NVARCHAR(50)  NOT NULL,
    MatKhau     NVARCHAR(100) NOT NULL,
    VaiTro      NVARCHAR(50)  NOT NULL,
    CONSTRAINT PK_NhanVien PRIMARY KEY (MaNV),
    CONSTRAINT UQ_NhanVien_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN (N'Quản lý kho', N'Dược sĩ bán thuốc'))
);
GO

-- 1.2. Loại thuốc (nhóm thuốc)
CREATE TABLE dbo.LoaiThuoc
(
    MaLoai NVARCHAR(10)  NOT NULL,
    TenLoai NVARCHAR(100) NOT NULL,
    MoTa   NVARCHAR(255) NULL,
    CONSTRAINT PK_LoaiThuoc PRIMARY KEY (MaLoai),
    CONSTRAINT UQ_LoaiThuoc_TenLoai UNIQUE (TenLoai)
);
GO

-- 1.3. Thuốc
CREATE TABLE dbo.Thuoc
(
    MaThuoc   NVARCHAR(10)  NOT NULL,
    TenThuoc  NVARCHAR(100) NOT NULL,
    HoatChat  NVARCHAR(150) NOT NULL,
    DonViTinh NVARCHAR(20)  NOT NULL,
    GiaBan    DECIMAL(18,2) NOT NULL,
    CheDoBHYT NVARCHAR(30)  NOT NULL,
    MaLoai    NVARCHAR(10)  NOT NULL,
    CONSTRAINT PK_Thuoc PRIMARY KEY (MaThuoc),
    CONSTRAINT FK_Thuoc_LoaiThuoc FOREIGN KEY (MaLoai) REFERENCES dbo.LoaiThuoc (MaLoai),
    CONSTRAINT CK_Thuoc_DonViTinh CHECK (DonViTinh IN (N'Viên', N'Ống', N'Gói', N'Chai', N'Hộp')),
    CONSTRAINT CK_Thuoc_GiaBan CHECK (GiaBan >= 0),
    CONSTRAINT CK_Thuoc_CheDoBHYT CHECK (CheDoBHYT IN (N'Bảo hiểm y tế', N'Dịch vụ', N'Cả hai'))
);
GO

-- 1.4. Lô thuốc
CREATE TABLE dbo.LoThuoc
(
    MaLo       NVARCHAR(10)  NOT NULL,
    MaThuoc    NVARCHAR(10)  NOT NULL,
    SoLo       NVARCHAR(50)  NOT NULL,
    HanSuDung  DATE          NOT NULL,
    SoLuongTon INT           NOT NULL,
    GiaNhap    DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_LoThuoc PRIMARY KEY (MaLo),
    CONSTRAINT FK_LoThuoc_Thuoc FOREIGN KEY (MaThuoc) REFERENCES dbo.Thuoc (MaThuoc),
    CONSTRAINT UQ_LoThuoc_MaThuoc_SoLo_HSD UNIQUE (MaThuoc, SoLo, HanSuDung),
    CONSTRAINT CK_LoThuoc_SoLuongTon CHECK (SoLuongTon >= 0),
    CONSTRAINT CK_LoThuoc_GiaNhap CHECK (GiaNhap >= 0)
);
GO

-- 1.5. Nhà cung cấp
CREATE TABLE dbo.NhaCungCap
(
    MaNCC     NVARCHAR(10)  NOT NULL,
    TenNCC    NVARCHAR(150) NOT NULL,
    DienThoai NVARCHAR(20)  NOT NULL,
    DiaChi    NVARCHAR(255) NOT NULL,
    Deleted   BIT           NOT NULL CONSTRAINT DF_NhaCungCap_Deleted DEFAULT (0),
    CONSTRAINT PK_NhaCungCap PRIMARY KEY (MaNCC)
);
GO

-- 1.6. Phiếu nhập kho
CREATE TABLE dbo.PhieuNhap
(
    MaPN     NVARCHAR(10)  NOT NULL,
    NgayNhap DATE          NOT NULL CONSTRAINT DF_PhieuNhap_NgayNhap DEFAULT (CAST(GETDATE() AS DATE)),
    MaNV     NVARCHAR(10)  NOT NULL,
    MaNCC    NVARCHAR(10)  NOT NULL,
    TenNCC   NVARCHAR(150) NULL, -- Ảnh chụp tên NCC tại thời điểm lập phiếu (giữ lịch sử khi NCC đổi tên/xóa mềm)
    TongTien DECIMAL(18,2) NOT NULL,
    GhiChu   NVARCHAR(255) NULL,
    CONSTRAINT PK_PhieuNhap PRIMARY KEY (MaPN),
    CONSTRAINT FK_PhieuNhap_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien (MaNV),
    CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES dbo.NhaCungCap (MaNCC),
    CONSTRAINT CK_PhieuNhap_TongTien CHECK (TongTien >= 0)
);
GO

-- 1.7. Chi tiết phiếu nhập
CREATE TABLE dbo.ChiTietPhieuNhap
(
    MaPN        NVARCHAR(10)  NOT NULL,
    MaThuoc     NVARCHAR(10)  NOT NULL,
    SoLo        NVARCHAR(50)  NOT NULL,
    HanSuDung   DATE          NOT NULL,
    SoLuongNhap INT           NOT NULL,
    GiaNhap     DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPN, MaThuoc, SoLo, HanSuDung),
    CONSTRAINT FK_ChiTietPhieuNhap_PhieuNhap FOREIGN KEY (MaPN) REFERENCES dbo.PhieuNhap (MaPN),
    CONSTRAINT FK_ChiTietPhieuNhap_Thuoc FOREIGN KEY (MaThuoc) REFERENCES dbo.Thuoc (MaThuoc),
    CONSTRAINT CK_ChiTietPhieuNhap_SoLuongNhap CHECK (SoLuongNhap > 0),
    CONSTRAINT CK_ChiTietPhieuNhap_GiaNhap CHECK (GiaNhap >= 0)
);
GO

-- 1.8. Hóa đơn bán thuốc
CREATE TABLE dbo.HoaDon
(
    MaHD         NVARCHAR(10)  NOT NULL,
    NgayLap      DATE          NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT (CAST(GETDATE() AS DATE)),
    MaNV         NVARCHAR(10)  NOT NULL,
    PhuongThucTT NVARCHAR(30)  NOT NULL,
    TongTien     DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_HoaDon PRIMARY KEY (MaHD),
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien (MaNV),
    CONSTRAINT CK_HoaDon_PhuongThucTT CHECK (PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản')),
    CONSTRAINT CK_HoaDon_TongTien CHECK (TongTien >= 0)
);
GO

-- 1.9. Chi tiết hóa đơn
CREATE TABLE dbo.ChiTietHoaDon
(
    MaHD        NVARCHAR(10)  NOT NULL,
    MaLo        NVARCHAR(10)  NOT NULL,
    SoLuongBan  INT           NOT NULL,
    DonGiaBan   DECIMAL(18,2) NOT NULL,
    ThanhTien   DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaLo),
    CONSTRAINT FK_ChiTietHoaDon_HoaDon FOREIGN KEY (MaHD) REFERENCES dbo.HoaDon (MaHD),
    CONSTRAINT FK_ChiTietHoaDon_LoThuoc FOREIGN KEY (MaLo) REFERENCES dbo.LoThuoc (MaLo),
    CONSTRAINT CK_ChiTietHoaDon_SoLuongBan CHECK (SoLuongBan > 0),
    CONSTRAINT CK_ChiTietHoaDon_DonGiaBan CHECK (DonGiaBan >= 0),
    CONSTRAINT CK_ChiTietHoaDon_ThanhTien CHECK (ThanhTien >= 0 AND ThanhTien = SoLuongBan * DonGiaBan)
);
GO

/* ============================================================
   2. CHỈ MỤC HỖ TRỢ TRUY VẤN
   ============================================================ */

CREATE INDEX IX_LoThuoc_MaThuoc_HanSuDung ON dbo.LoThuoc (MaThuoc, HanSuDung);
CREATE INDEX IX_PhieuNhap_NgayNhap ON dbo.PhieuNhap (NgayNhap);
CREATE INDEX IX_HoaDon_NgayLap ON dbo.HoaDon (NgayLap);
CREATE INDEX IX_ChiTietHoaDon_MaLo ON dbo.ChiTietHoaDon (MaLo);
GO

/* ============================================================
   3. DỮ LIỆU MẪU
   ============================================================ */

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    -- 3.1. Nhân viên (mật khẩu demo: 123456)
    INSERT INTO dbo.NhanVien (MaNV, TenNV, TenDangNhap, MatKhau, VaiTro)
    VALUES
        (N'NV001', N'Nguyễn Văn An', N'admin',  N'123456', N'Quản lý kho'),
        (N'NV002', N'Trần Thị Bình', N'duocsi', N'123456', N'Dược sĩ bán thuốc');

    -- 3.2. Nhóm thuốc
    INSERT INTO dbo.LoaiThuoc (MaLoai, TenLoai, MoTa)
    VALUES
        (N'LOAI01', N'Kháng sinh',            N'Thuốc điều trị nhiễm khuẩn'),
        (N'LOAI02', N'Giảm đau - Hạ sốt',     N'Thuốc giảm đau, hạ sốt, kháng viêm'),
        (N'LOAI03', N'Vitamin & Khoáng chất', N'Bổ sung vitamin và khoáng chất'),
        (N'LOAI04', N'Vật tư y tế',           N'Bông băng, gạc, khẩu trang và vật tư tiêu hao');

    -- 3.3. Thuốc (10 loại, phủ đủ 3 chế độ: BHYT / Dịch vụ / Cả hai)
    INSERT INTO dbo.Thuoc (MaThuoc, TenThuoc, HoatChat, DonViTinh, GiaBan, CheDoBHYT, MaLoai)
    VALUES
        (N'T001', N'Amoxicillin 500mg',     N'Amoxicillin',       N'Viên', 5000,  N'Bảo hiểm y tế', N'LOAI01'),
        (N'T002', N'Azithromycin 500mg',    N'Azithromycin',      N'Viên', 18000, N'Cả hai',        N'LOAI01'),
        (N'T003', N'Cefixime 200mg',        N'Cefixime',          N'Viên', 12000, N'Dịch vụ',       N'LOAI01'),
        (N'T004', N'Paracetamol 500mg',     N'Paracetamol',       N'Viên', 2000,  N'Bảo hiểm y tế', N'LOAI02'),
        (N'T005', N'Ibuprofen 400mg',       N'Ibuprofen',         N'Viên', 3500,  N'Cả hai',        N'LOAI02'),
        (N'T006', N'Vitamin C 500mg',       N'Ascorbic acid',     N'Viên', 3000,  N'Dịch vụ',       N'LOAI03'),
        (N'T007', N'Vitamin B Complex',     N'Vitamin B1, B6, B12', N'Viên', 4000, N'Cả hai',       N'LOAI03'),
        (N'T008', N'Kẽm Gluconate 10mg',    N'Zinc gluconate',    N'Gói',  6000,  N'Bảo hiểm y tế', N'LOAI03'),
        (N'T009', N'Bông y tế tiệt trùng',  N'Bông hấp tiệt trùng', N'Hộp', 15000, N'Dịch vụ',      N'LOAI04'),
        (N'T010', N'Khẩu trang y tế 4 lớp', N'Vải không dệt',     N'Hộp',  45000, N'Cả hai',        N'LOAI04');

    -- 3.4. Nhà cung cấp
    INSERT INTO dbo.NhaCungCap (MaNCC, TenNCC, DienThoai, DiaChi)
    VALUES
        (N'NCC01', N'Công ty TNHH Dược phẩm An Khang',      N'02838221111', N'12 Nguyễn Văn Cừ, Phường 4, Quận 5, TP. Hồ Chí Minh'),
        (N'NCC02', N'Công ty Cổ phần Dược phẩm Bình Minh',  N'02838222222', N'45 Lý Thường Kiệt, Phường 9, Quận 10, TP. Hồ Chí Minh'),
        (N'NCC03', N'Công ty TNHH Vật tư Y tế Sài Gòn',     N'02838223333', N'88 Cách Mạng Tháng Tám, Phường 6, Quận 3, TP. Hồ Chí Minh');

    -- 3.5. Phiếu nhập kho
    INSERT INTO dbo.PhieuNhap (MaPN, NgayNhap, MaNV, MaNCC, TenNCC, TongTien, GhiChu)
    VALUES
        (N'PN001', DATEADD(DAY, -45, @Today), N'NV001', N'NCC01', N'Công ty TNHH Dược phẩm An Khang', 2054000, N'Nhập thuốc và vật tư tháng trước'),
        (N'PN002', DATEADD(DAY, -20, @Today), N'NV001', N'NCC02', N'Công ty Cổ phần Dược phẩm Bình Minh', 7355000, N'Nhập bổ sung kháng sinh, vitamin và vật tư y tế');

    -- 3.6. Chi tiết phiếu nhập
    INSERT INTO dbo.ChiTietPhieuNhap (MaPN, MaThuoc, SoLo, HanSuDung, SoLuongNhap, GiaNhap)
    VALUES
        -- Phiếu PN001: 2.054.000 đồng
        (N'PN001', N'T001', N'AMX01',   DATEADD(DAY, -10, @Today), 40,  3500),
        (N'PN001', N'T001', N'AMX02',   DATEADD(DAY, 20, @Today),  70,  3500),
        (N'PN001', N'T001', N'AMX03',   DATEADD(DAY, 300, @Today), 150, 3500),
        (N'PN001', N'T004', N'PAR01',   DATEADD(DAY, -15, @Today), 100, 1200),
        (N'PN001', N'T004', N'PAR02',   DATEADD(DAY, 15, @Today),  70,  1200),
        (N'PN001', N'T004', N'PAR03',   DATEADD(DAY, 365, @Today), 300, 1200),
        (N'PN001', N'T005', N'IBU01',   DATEADD(DAY, 200, @Today), 120, 2500),
        (N'PN001', N'T007', N'VTB01',   DATEADD(DAY, 270, @Today), 100, 2800),
        -- Phiếu PN002: 7.355.000 đồng
        (N'PN002', N'T002', N'AZI01',   DATEADD(DAY, 25, @Today),  35,  13000),
        (N'PN002', N'T002', N'AZI02',   DATEADD(DAY, 450, @Today), 80,  13000),
        (N'PN002', N'T003', N'CEF01',   DATEADD(DAY, 540, @Today), 110, 8000),
        (N'PN002', N'T006', N'VTC01',   DATEADD(DAY, 18, @Today),  90,  2000),
        (N'PN002', N'T008', N'ZNC01',   DATEADD(DAY, 330, @Today), 150, 4000),
        (N'PN002', N'T009', N'BONG01',  DATEADD(DAY, 720, @Today), 60,  10000),
        (N'PN002', N'T010', N'KHANG01', DATEADD(DAY, 180, @Today), 120, 30000);

    -- 3.7. Lô thuốc - tồn kho HIỆN TẠI sau 2 hóa đơn mẫu
    --      (SoLuongTon = SoLuongNhap trong ChiTietPhieuNhap - SoLuongBan trong ChiTietHoaDon)
    --      L001, L007: đã hết hạn; L002, L004, L008, L011: sắp hết hạn (<= 30 ngày); còn lại hạn dài.
    INSERT INTO dbo.LoThuoc (MaLo, MaThuoc, SoLo, HanSuDung, SoLuongTon, GiaNhap)
    VALUES
        (N'L001', N'T001', N'AMX01',   DATEADD(DAY, -10, @Today), 40,  3500),
        (N'L002', N'T001', N'AMX02',   DATEADD(DAY, 20, @Today),  60,  3500),
        (N'L003', N'T001', N'AMX03',   DATEADD(DAY, 300, @Today), 150, 3500),
        (N'L004', N'T002', N'AZI01',   DATEADD(DAY, 25, @Today),  30,  13000),
        (N'L005', N'T002', N'AZI02',   DATEADD(DAY, 450, @Today), 80,  13000),
        (N'L006', N'T003', N'CEF01',   DATEADD(DAY, 540, @Today), 100, 8000),
        (N'L007', N'T004', N'PAR01',   DATEADD(DAY, -15, @Today), 100, 1200),
        (N'L008', N'T004', N'PAR02',   DATEADD(DAY, 15, @Today),  50,  1200),
        (N'L009', N'T004', N'PAR03',   DATEADD(DAY, 365, @Today), 300, 1200),
        (N'L010', N'T005', N'IBU01',   DATEADD(DAY, 200, @Today), 120, 2500),
        (N'L011', N'T006', N'VTC01',   DATEADD(DAY, 18, @Today),  80,  2000),
        (N'L012', N'T007', N'VTB01',   DATEADD(DAY, 270, @Today), 100, 2800),
        (N'L013', N'T008', N'ZNC01',   DATEADD(DAY, 330, @Today), 150, 4000),
        (N'L014', N'T009', N'BONG01',  DATEADD(DAY, 720, @Today), 60,  10000),
        (N'L015', N'T010', N'KHANG01', DATEADD(DAY, 180, @Today), 118, 30000);

    -- 3.8. Hóa đơn bán thuốc
    INSERT INTO dbo.HoaDon (MaHD, NgayLap, MaNV, PhuongThucTT, TongTien)
    VALUES
        (N'HD001', DATEADD(DAY, -5, @Today), N'NV002', N'Tiền mặt',     180000),
        (N'HD002', DATEADD(DAY, -2, @Today), N'NV002', N'Chuyển khoản', 240000);

    -- 3.9. Chi tiết hóa đơn (các lô được chọn theo FEFO - hạn gần nhất còn hàng, chưa hết hạn)
    INSERT INTO dbo.ChiTietHoaDon (MaHD, MaLo, SoLuongBan, DonGiaBan, ThanhTien)
    VALUES
        -- HD001: 180.000 đồng
        (N'HD001', N'L002', 10, 5000,  50000),   -- T001 - Amoxicillin (lô AMX02, hạn +20 ngày)
        (N'HD001', N'L008', 20, 2000,  40000),   -- T004 - Paracetamol (lô PAR02, hạn +15 ngày)
        (N'HD001', N'L004', 5,  18000, 90000),   -- T002 - Azithromycin (lô AZI01, hạn +25 ngày)
        -- HD002: 240.000 đồng
        (N'HD002', N'L011', 10, 3000,  30000),   -- T006 - Vitamin C (lô VTC01, hạn +18 ngày)
        (N'HD002', N'L006', 10, 12000, 120000),  -- T003 - Cefixime (lô CEF01, hạn +540 ngày)
        (N'HD002', N'L015', 2,  45000, 90000);   -- T010 - Khẩu trang (lô KHANG01, hạn +180 ngày)

    COMMIT TRANSACTION;
    PRINT N'Đã tạo dữ liệu mẫu thành công.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;
    THROW;
END CATCH;
GO

/* ============================================================
   4. TRUY VẤN KIỂM TRA DỮ LIỆU MẪU
   ============================================================ */

-- 4.1. Số dòng của 9 bảng
SELECT TenBang, SoDong
FROM (
    SELECT 1 AS ThuTu, N'NhanVien'         AS TenBang, COUNT(*) AS SoDong FROM dbo.NhanVien
    UNION ALL SELECT 2, N'LoaiThuoc',        COUNT(*) FROM dbo.LoaiThuoc
    UNION ALL SELECT 3, N'Thuoc',            COUNT(*) FROM dbo.Thuoc
    UNION ALL SELECT 4, N'LoThuoc',          COUNT(*) FROM dbo.LoThuoc
    UNION ALL SELECT 5, N'NhaCungCap',       COUNT(*) FROM dbo.NhaCungCap
    UNION ALL SELECT 6, N'PhieuNhap',        COUNT(*) FROM dbo.PhieuNhap
    UNION ALL SELECT 7, N'ChiTietPhieuNhap', COUNT(*) FROM dbo.ChiTietPhieuNhap
    UNION ALL SELECT 8, N'HoaDon',           COUNT(*) FROM dbo.HoaDon
    UNION ALL SELECT 9, N'ChiTietHoaDon',    COUNT(*) FROM dbo.ChiTietHoaDon
) AS KQ
ORDER BY ThuTu;

-- 4.2. Đối chiếu tổng tiền phiếu nhập
SELECT
    pn.MaPN,
    pn.TongTien AS TongTienPhieuNhap,
    SUM(ct.SoLuongNhap * ct.GiaNhap) AS TongTienChiTiet,
    CASE
        WHEN pn.TongTien = SUM(ct.SoLuongNhap * ct.GiaNhap) THEN N'Khớp'
        ELSE N'Lệch'
    END AS KetQua
FROM dbo.PhieuNhap AS pn
INNER JOIN dbo.ChiTietPhieuNhap AS ct ON ct.MaPN = pn.MaPN
GROUP BY pn.MaPN, pn.TongTien
ORDER BY pn.MaPN;

-- 4.3. Đối chiếu tổng tiền hóa đơn
SELECT
    hd.MaHD,
    hd.TongTien AS TongTienHoaDon,
    SUM(ct.SoLuongBan * ct.DonGiaBan) AS TongTienChiTiet,
    CASE
        WHEN hd.TongTien = SUM(ct.SoLuongBan * ct.DonGiaBan) THEN N'Khớp'
        ELSE N'Lệch'
    END AS KetQua
FROM dbo.HoaDon AS hd
INNER JOIN dbo.ChiTietHoaDon AS ct ON ct.MaHD = hd.MaHD
GROUP BY hd.MaHD, hd.TongTien
ORDER BY hd.MaHD;

-- 4.4. Tình trạng hạn sử dụng các lô (2 lô quá hạn, 4 lô sắp hết hạn, còn lại hạn dài)
SELECT
    l.MaLo,
    t.TenThuoc,
    l.SoLo,
    l.HanSuDung,
    DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) AS SoNgayConLai,
    l.SoLuongTon,
    CASE
        WHEN l.HanSuDung < CAST(GETDATE() AS DATE) THEN N'Đã hết hạn'
        WHEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) <= 30 THEN N'Sắp hết hạn'
        ELSE N'Còn hạn'
    END AS TrangThaiHSD
FROM dbo.LoThuoc AS l
INNER JOIN dbo.Thuoc AS t ON t.MaThuoc = l.MaThuoc
ORDER BY l.HanSuDung, l.MaLo;

-- 4.5. Đối chiếu tồn kho: SoLuongTon = tổng nhập - tổng bán theo từng lô
SELECT
    l.MaLo,
    t.TenThuoc,
    l.SoLo,
    ISNULL(nh.SoLuongDaNhap, 0) AS SoLuongDaNhap,
    ISNULL(bn.SoLuongDaBan, 0)  AS SoLuongDaBan,
    l.SoLuongTon,
    CASE
        WHEN l.SoLuongTon = ISNULL(nh.SoLuongDaNhap, 0) - ISNULL(bn.SoLuongDaBan, 0) THEN N'Khớp'
        ELSE N'Lệch'
    END AS KetQua
FROM dbo.LoThuoc AS l
INNER JOIN dbo.Thuoc AS t ON t.MaThuoc = l.MaThuoc
LEFT JOIN (
    SELECT MaThuoc, SoLo, HanSuDung, SUM(SoLuongNhap) AS SoLuongDaNhap
    FROM dbo.ChiTietPhieuNhap
    GROUP BY MaThuoc, SoLo, HanSuDung
) AS nh
    ON nh.MaThuoc = l.MaThuoc
   AND nh.SoLo = l.SoLo
   AND nh.HanSuDung = l.HanSuDung
LEFT JOIN (
    SELECT MaLo, SUM(SoLuongBan) AS SoLuongDaBan
    FROM dbo.ChiTietHoaDon
    GROUP BY MaLo
) AS bn ON bn.MaLo = l.MaLo
ORDER BY l.MaLo;

PRINT N'Hoàn tất: database QL_KhoThuocPhongKham đã sẵn sàng để sử dụng.';
GO
