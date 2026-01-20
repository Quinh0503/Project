CREATE DATABASE QLHocTapSinhVien
USE QLHocTapSinhVien

CREATE TABLE khoa (
    makhoa NVARCHAR(10) PRIMARY KEY,
    tenkhoa NVARCHAR(100)
);
drop table khoa

CREATE TABLE bomon (
    mabomon NVARCHAR(10) PRIMARY KEY,
    tenbomon NVARCHAR(100),
    makhoa NVARCHAR(10),
    FOREIGN KEY (makhoa) REFERENCES khoa(makhoa)
);
drop table bomon

CREATE TABLE chuyennganh (
    machuyennganh NVARCHAR(10) PRIMARY KEY,
    tenchuyennganh NVARCHAR(100),
    makhoa NVARCHAR(10),
    FOREIGN KEY (makhoa) REFERENCES khoa(makhoa)
);
drop table chuyennganh

CREATE TABLE giangvien (
    magv NVARCHAR(10) PRIMARY KEY,
    hotengv NVARCHAR(50),
    ngaysinh DATE,
    sdt VARCHAR(15),
    email NVARCHAR(100),
    gioitinh NVARCHAR(10),
    anhdaidien NVARCHAR(200),
    mabomon NVARCHAR(10), 
    FOREIGN KEY (mabomon) REFERENCES bomon(mabomon)
);
drop table giangvien


CREATE TABLE lop (
    malop NVARCHAR(10) PRIMARY KEY,
    tenlop NVARCHAR(50),
    machuyennganh NVARCHAR(10),
    magvchunhiem NVARCHAR(10),
    FOREIGN KEY (machuyennganh) REFERENCES chuyennganh(machuyennganh),
    FOREIGN KEY (magvchunhiem) REFERENCES giangvien(magv)
);
drop table lop

CREATE TABLE sinhvien (
    masv NVARCHAR(10) PRIMARY KEY,
    hoten NVARCHAR(50),
    ngaysinh DATE,
    gioitinh NVARCHAR(10),
    dienthoai VARCHAR(15),
    email NVARCHAR(100),
    bacdaotao NVARCHAR(50),
    anhdaidien NVARCHAR(200),
    diemtb FLOAT,
    malop NVARCHAR(10),
    FOREIGN KEY (malop) REFERENCES lop(malop)
);
drop table sinhvien

CREATE TABLE monhoc (
    mamon NVARCHAR(10) PRIMARY KEY,
    tenmon NVARCHAR(100),
    sotinchi INT,
    sotiet_lt INT,
    sotiet_th INT,
    mabomon NVARCHAR(10),
    FOREIGN KEY (mabomon) REFERENCES bomon(mabomon)
);
drop table monhoc

CREATE TABLE users (
    userid NVARCHAR(10) PRIMARY KEY,
    username NVARCHAR(50),
    password NVARCHAR(500),
    role NVARCHAR(20),
    email NVARCHAR(100)
);
drop table users

ALTER TABLE users
ADD trangthai NVARCHAR(20) DEFAULT N'Hoạt động' NOT NULL;

CREATE TABLE lophocphan (
    malophp NVARCHAR(10) PRIMARY KEY,
    mamon NVARCHAR(10),
    magv NVARCHAR(10),
    sotinchi INT,
    hocky_nienhoc NVARCHAR(50),
    FOREIGN KEY (mamon) REFERENCES monhoc(mamon),
    FOREIGN KEY (magv) REFERENCES giangvien(magv)
);
drop table lophocphan

CREATE TABLE ketqua (
    masv NVARCHAR(10),
    malophp NVARCHAR(10),
    diemtx FLOAT,
    diemck FLOAT,
    diemtongket AS (diemtx * 0.3 + diemck * 0.7),
    PRIMARY KEY (masv, malophp),
    FOREIGN KEY (masv) REFERENCES sinhvien(masv),
    FOREIGN KEY (malophp) REFERENCES lophocphan(malophp)
);
GO
drop table ketqua


-- trigger cập nhật điểm tb của bảng sinh viên
DROP TRIGGER ketqua ON DATABASE
CREATE TRIGGER trg_CapNhatDiemTB
ON ketqua
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE sv
    SET
        diemtb = ISNULL((
            SELECT SUM(
                (CASE
                    WHEN kq.diemtongket >= 8.5 THEN 4.0
                    WHEN kq.diemtongket >= 8.0 THEN 3.5
                    WHEN kq.diemtongket >= 7.0 THEN 3.0
                    WHEN kq.diemtongket >= 6.5 THEN 2.5
                    WHEN kq.diemtongket >= 5.5 THEN 2.0
                    WHEN kq.diemtongket >= 5.0 THEN 1.5 
                    WHEN kq.diemtongket >= 4.0 THEN 1.0
                    ELSE 0.0
                END) * lhp.sotinchi 
            ) / SUM(lhp.sotinchi)
            FROM ketqua AS kq
            JOIN lophocphan AS lhp ON kq.malophp = lhp.malophp
            WHERE kq.masv = sv.masv
        ), 0) 
    FROM sinhvien AS sv
    WHERE sv.masv IN (
        SELECT masv FROM inserted
        UNION
        SELECT masv FROM deleted
    );
END;

-- =========================================================
-- BẢNG KHÔNG PHỤ THUỘC (Hoặc phụ thuộc ít)
-- =========================================================

-- 1. Bảng KHOA (10 bản ghi)
INSERT INTO khoa (makhoa, tenkhoa) VALUES
('K01', N'Công nghệ thông tin'),
('K02', N'Kinh tế'),
('K03', N'Cơ khí'),
('K04', N'Điện - Điện tử'),
('K05', N'Xây dựng'),
('K06', N'Ngoại ngữ'),
('K07', N'Luật'),
('K08', N'Y Dược'),
('K09', N'Nông nghiệp'),
('K10', N'Khoa học Xã hội');

-- 2. Bảng USERS (10 bản ghi)
-- Mật khẩu nên được HASH trong thực tế
INSERT INTO users (userid, username, password, role, email) VALUES
('admin', N'Quản trị viên', 'admin123', N'Admin', 'admin@uit.edu.vn'),
('pgv', N'Phòng Giáo Vụ', 'pgv123', N'GiaoVu', 'giaovu@uit.edu.vn'),
('GV001', N'Trần Thị B', 'gv001pass', N'GiangVien', 'tranb@uit.edu.vn'),
('GV002', N'Nguyễn Văn Hùng', 'gv002pass', N'GiangVien', 'hungnv@uit.edu.vn'),
('GV003', N'Lê Văn Dũng', 'gv003pass', N'GiangVien', 'dunglv@uit.edu.vn'),
('SV001', N'Nguyễn Văn An', 'sv001pass', N'SinhVien', 'annv.sv@uit.edu.vn'),
('SV002', N'Lê Thị Cẩm', 'sv002pass', N'SinhVien', 'camlt.sv@uit.edu.vn'),
('SV003', N'Trần Văn Đức', 'sv003pass', N'SinhVien', 'ductv.sv@uit.edu.vn'),
('SV004', N'Phạm Hoàng', 'sv004pass', N'SinhVien', 'hoangp.sv@uit.edu.vn'),
('GV005', N'Đỗ Thái Hậu', 'gv005pass', N'GiangVien', 'haudt@uit.edu.vn');

-- 3. Bảng BỘ MÔN (10 bản ghi - Phụ thuộc KHOA)
INSERT INTO bomon (mabomon, tenbomon, makhoa) VALUES
('BM01', N'Kỹ thuật phần mềm', 'K01'),
('BM02', N'Hệ thống thông tin', 'K01'),
('BM03', N'Kế toán', 'K02'),
('BM04', N'Mạng máy tính và Truyền thông', 'K01'),
('BM05', N'Cơ khí Chế tạo máy', 'K03'),
('BM06', N'Tự động hóa', 'K04'),
('BM07', N'Xây dựng Cầu đường', 'K05'),
('BM08', N'Tiếng Anh', 'K06'),
('BM09', N'Luật Dân sự', 'K07'),
('BM10', N'Dược học', 'K08');

-- 4. Bảng CHUYÊN NGÀNH (10 bản ghi - Phụ thuộc KHOA)
INSERT INTO chuyennganh (machuyennganh, tenchuyennganh, makhoa) VALUES
('CN01', N'Công nghệ phần mềm', 'K01'),
('CN02', N'Quản trị kinh doanh', 'K02'),
('CN03', N'Hệ thống thông tin', 'K01'),
('CN04', N'Kỹ thuật Cơ khí', 'K03'),
('CN05', N'Kỹ thuật Điện', 'K04'),
('CN06', N'Kỹ thuật Xây dựng', 'K05'),
('CN07', N'Ngôn ngữ Anh', 'K06'),
('CN08', N'Luật kinh tế', 'K07'),
('CN09', N'Dược', 'K08'),
('CN10', N'Marketing', 'K02');

-- =========================================================
-- BẢNG PHỤ THUỘC CẤP 1
-- =========================================================

-- 5. Bảng GIẢNG VIÊN (10 bản ghi - Phụ thuộc BỘ MÔN)
INSERT INTO giangvien (magv, hotengv, ngaysinh, sdt, email, gioitinh, anhdaidien, mabomon) VALUES
('GV001', N'Trần Thị B', '1980-05-15', '0905123456', N'tranb@uit.edu.vn', N'Nữ', NULL, 'BM01'),
('GV002', N'Nguyễn Văn Hùng', '1975-11-20', '0913123123', N'hungnv@uit.edu.vn', N'Nam', NULL, 'BM02'),
('GV003', N'Lê Văn Dũng', '1982-01-10', '0989456789', N'dunglv@uit.edu.vn', N'Nam', NULL, 'BM01'),
('GV004', N'Phạm Thị Mai', '1985-03-03', '0912345678', N'maipt@uit.edu.vn', N'Nữ', NULL, 'BM03'),
('GV005', N'Đỗ Thái Hậu', '1978-08-25', '0905111222', N'haudt@uit.edu.vn', N'Nam', NULL, 'BM04'),
('GV006', N'Vũ Đình Bảo', '1981-12-01', '0905333444', N'baovd@uit.edu.vn', N'Nam', NULL, 'BM05'),
('GV007', N'Hoàng Thị Lan', '1988-06-30', '0905555666', N'lanht@uit.edu.vn', N'Nữ', NULL, 'BM06'),
('GV008', N'Lý Minh Tuấn', '1979-02-14', '0905777888', N'tuanlm@uit.edu.vn', N'Nam', NULL, 'BM07'),
('GV009', N'Trịnh Hoài An', '1990-10-10', '0905999000', N'antha@uit.edu.vn', N'Nữ', NULL, 'BM08'),
('GV010', N'Ngô Bảo Châu', '1972-04-01', '0905123987', N'chaunb@uit.edu.vn', N'Nam', NULL, 'BM09');

-- 6. Bảng MÔN HỌC (10 bản ghi - Phụ thuộc BỘ MÔN)
INSERT INTO monhoc (mamon, tenmon, sotinchi, sotiet_lt, sotiet_th, mabomon) VALUES
('MH001', N'Cơ sở dữ liệu', 3, 30, 15, 'BM02'),
('MH002', N'Lập trình hướng đối tượng', 3, 30, 30, 'BM01'),
('MH003', N'Nguyên lý kế toán', 3, 45, 0, 'BM03'),
('MH004', N'Mạng máy tính', 3, 30, 15, 'BM04'),
('MH005', N'Cấu trúc dữ liệu và giải thuật', 3, 45, 15, 'BM01'),
('MH006', N'Cơ sở kỹ thuật điện', 2, 30, 0, 'BM06'),
('MH007', N'Sức bền vật liệu', 3, 45, 0, 'BM05'),
('MH008', N'Tiếng Anh 1', 2, 30, 0, 'BM08'),
('MH009', N'Luật La Mã', 2, 30, 0, 'BM09'),
('MH010', N'Phân tích thiết kế HTTT', 3, 30, 15, 'BM02');

-- 7. Bảng LỚP (10 bản ghi - Phụ thuộc CHUYÊN NGÀNH và GIẢNG VIÊN)
INSERT INTO lop (malop, tenlop, machuyennganh, magvchunhiem) VALUES
('L001', N'CNTT K62', 'CN01', 'GV001'),
('L002', N'QTKD K63', 'CN02', 'GV004'),
('L003', N'HTTT K62', 'CN03', 'GV002'),
('L004', N'Cơ khí K61', 'CN04', 'GV006'),
('L005', N'Điện K62', 'CN05', 'GV007'),
('L006', N'Xây dựng K61', 'CN06', 'GV008'),
('L007', N'Ngôn ngữ Anh K63', 'CN07', 'GV009'),
('L008', N'Luật K62', 'CN08', 'GV010'),
('L009', N'Dược K61', 'CN09', 'GV001'),
('L010', N'Marketing K63', 'CN10', 'GV004');

-- =========================================================
-- BẢNG PHỤ THUỘC CẤP 2
-- =========================================================

-- 8. Bảng SINH VIÊN (10 bản ghi - Phụ thuộc LỚP)
INSERT INTO sinhvien (masv, hoten, ngaysinh, gioitinh, dienthoai, email, bacdaotao, anhdaidien, diemtb, malop) VALUES
('SV001', N'Nguyễn Văn An', '2004-01-20', N'Nam', '0987654321', N'annv.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L001'),
('SV002', N'Lê Thị Cẩm', '2004-03-15', N'Nữ', '0912345678', N'camlt.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L001'),
('SV003', N'Trần Văn Đức', '2005-07-10', N'Nam', '0934567890', N'ductv.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L002'),
('SV004', N'Phạm Thị Hoàng', '2004-02-11', N'Nữ', '0911111111', N'hoangpt.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L003'),
('SV005', N'Đặng Văn Lan', '2003-05-05', N'Nam', '0922222222', N'landv.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L004'),
('SV006', N'Hồ Văn Minh', '2004-08-19', N'Nam', '0933333333', N'minhhv.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L005'),
('SV007', N'Bùi Thị Ngọc', '2003-11-23', N'Nữ', '0944444444', N'ngocbt.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L006'),
('SV008', N'Mai Văn Phúc', '2005-01-30', N'Nam', '0955555555', N'phucmv.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L007'),
('SV009', N'Ngô Thị Quyên', '2004-12-12', N'Nữ', '0966666666', N'quyennt.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L008'),
('SV010', N'Lê Bá Sơn', '2003-10-17', N'Nam', '0977777777', N'sonlb.sv@uit.edu.vn', N'Đại học', NULL, 0, 'L009');


-- 9. Bảng LỚP HỌC PHẦN (10 bản ghi - Phụ thuộc MÔN HỌC, GIẢNG VIÊN)
INSERT INTO lophocphan (malophp, mamon, magv, sotinchi, hocky_nienhoc) VALUES
('LHP001', 'MH001', 'GV002', 3, N'Học kỳ 1 - 2025-2026'),
('LHP002', 'MH002', 'GV001', 3, N'Học kỳ 1 - 2025-2026'),
('LHP003', 'MH002', 'GV003', 3, N'Học kỳ 1 - 2025-2026'),
('LHP004', 'MH003', 'GV004', 3, N'Học kỳ 1 - 2025-2026'),
('LHP005', 'MH004', 'GV005', 3, N'Học kỳ 1 - 2025-2026'),
('LHP006', 'MH005', 'GV001', 3, N'Học kỳ 2 - 2025-2026'),
('LHP007', 'MH006', 'GV007', 2, N'Học kỳ 2 - 2025-2026'),
('LHP008', 'MH007', 'GV006', 3, N'Học kỳ 1 - 2025-2026'),
('LHP009', 'MH008', 'GV009', 2, N'Học kỳ 1 - 2025-2026'),
('LHP010', 'MH010', 'GV002', 3, N'Học kỳ 2 - 2025-2026');

-- =========================================================
-- BẢNG PHỤ THUỘC CẤP 3 (Bảng quan hệ)
-- =========================================================

-- 10. Bảng KẾT QUẢ (10 bản ghi - Phụ thuộc SINH VIÊN, LOPHOCPHAN)
-- Khi INSERT vào đây, TRIGGER sẽ tự động tính lại điểm trung bình cho SINHVIEN
INSERT INTO ketqua (masv, malophp, diemtx, diemck) VALUES
('SV001', 'LHP001', 8.0, 7.5), 
('SV001', 'LHP002', 9.0, 9.5), 
('SV002', 'LHP001', 7.0, 6.0), 
('SV003', 'LHP004', 5.0, 7.0),
('SV004', 'LHP001', 9.0, 8.0), 
('SV004', 'LHP010', 8.5, 9.0),
('SV005', 'LHP008', 6.0, 7.0), 
('SV006', 'LHP007', 7.0, 8.0), 
('SV008', 'LHP009', 10.0, 9.0),
('SV002', 'LHP006', 8.0, 8.0);
GO


--///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////// Việt Anh

IF OBJECT_ID('sp_ValidateUser', 'P') IS NOT NULL
    DROP PROCEDURE sp_ValidateUser;
GO
CREATE PROCEDURE sp_ValidateUser
    @Username NVARCHAR(50),
    @HashedPassword NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        userid, 
        role, 
		trangthai
    FROM 
        users
    WHERE 
        username = @Username 
        AND password = @HashedPassword;
END
GO

CREATE PROCEDURE sp_ValidateUser
    @Username NVARCHAR(50),
    @HashedPassword NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        userid, 
        role, 
        trangthai 
    FROM 
        dbo.users 
    WHERE 
        username = @Username 
        AND password = @HashedPassword;
END
IF OBJECT_ID('sp_CheckEmailExists', 'P') IS NOT NULL
    DROP PROCEDURE sp_CheckEmailExists;
GO
CREATE PROCEDURE sp_CheckEmailExists
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM users WHERE email = @Email)
        SELECT 1;
    ELSE
        SELECT 0;
END
GO

IF OBJECT_ID('sp_UpdatePasswordByEmail', 'P') IS NOT NULL
    DROP PROCEDURE sp_UpdatePasswordByEmail;
GO
CREATE PROCEDURE sp_UpdatePasswordByEmail
    @Email NVARCHAR(100),
    @HashedPassword NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE users
    SET 
        password = @HashedPassword
    WHERE 
        email = @Email;
    SELECT @@ROWCOUNT;
END
GO

IF OBJECT_ID('sp_ChangePassword', 'P') IS NOT NULL
    DROP PROCEDURE sp_ChangePassword;
GO
CREATE PROCEDURE sp_ChangePassword
    @UserID NVARCHAR(10), 
    @OldHashedPassword NVARCHAR(500),
    @NewHashedPassword NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentPassword NVARCHAR(500);

    SELECT @CurrentPassword = password 
    FROM users 
    WHERE userid = @UserID;

    IF @CurrentPassword IS NULL
    BEGIN
        SELECT -1; 
        RETURN;
    END

    IF @CurrentPassword != @OldHashedPassword
    BEGIN
        SELECT 0;
        RETURN;
    END

    UPDATE users
    SET 
        password = @NewHashedPassword
    WHERE 
        userid = @UserID;
    SELECT 1; 
END
GO

-- 1. SP lấy danh sách học kỳ đã học của sinh viên
IF OBJECT_ID('sp_GetHocKyDaHoc', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetHocKyDaHoc;
GO
CREATE PROCEDURE sp_GetHocKyDaHoc
    @MaSV NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT 
        lp.hocky_nienhoc
    FROM 
        ketqua kq
    JOIN 
        lophocphan lp ON kq.malophp = lp.malophp
    WHERE 
        kq.masv = @MaSV
    ORDER BY
        lp.hocky_nienhoc DESC; 
END
GO

-- 2. SP lấy các môn học của sinh viên theo học kỳ
IF OBJECT_ID('sp_GetMonHocByMaSVAndHocKy', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetMonHocByMaSVAndHocKy;
GO
CREATE PROCEDURE sp_GetMonHocByMaSVAndHocKy
    @MaSV NVARCHAR(10),
    @HocKy NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        mh.tenmon,
        mh.sotinchi,
        mh.sotiet_lt,
        mh.sotiet_th
    FROM 
        ketqua kq
    JOIN 
        lophocphan lp ON kq.malophp = lp.malophp
    JOIN 
        monhoc mh ON lp.mamon = mh.mamon
    WHERE 
        kq.masv = @MaSV 
        AND lp.hocky_nienhoc = @HocKy;
END
GO

IF OBJECT_ID('sp_GetChuongTrinhKhungBySV', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetChuongTrinhKhungBySV;
GO
CREATE PROCEDURE sp_GetChuongTrinhKhungBySV
    @MaSV NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaKhoa NVARCHAR(10);

    SELECT 
        @MaKhoa = cn.makhoa
    FROM 
        sinhvien sv
    JOIN 
        lop l ON sv.malop = l.malop
    JOIN 
        chuyennganh cn ON l.machuyennganh = cn.machuyennganh
    WHERE 
        sv.masv = @MaSV;

    SELECT 
        m.mamon, 
        m.tenmon, 
        m.sotinchi, 
        m.sotiet_lt, 
        m.sotiet_th 
    FROM 
        monhoc m
    JOIN 
        bomon b ON m.mabomon = b.mabomon
    WHERE 
        b.makhoa = @MaKhoa
    ORDER BY
        m.mamon;
END
GO

-- 1. SP lấy thông tin chi tiết của sinh viên (bao gồm cả GPA)
IF OBJECT_ID('sp_GetSinhVienByMaSV', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetSinhVienByMaSV;
GO
CREATE PROCEDURE sp_GetSinhVienByMaSV
    @MaSV NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        sv.masv,
        sv.hoten,
        sv.ngaysinh,
        sv.gioitinh,
        k.tenkhoa,   
        l.tenlop,     
        cn.tenchuyennganh, 
        sv.bacdaotao,
        sv.email,
        sv.dienthoai,
        ISNULL(sv.diemtb, 0) AS DiemTB, 
        sv.anhdaidien,
        sv.malop
    FROM 
        sinhvien sv
    JOIN 
        lop l ON sv.malop = l.malop
    JOIN 
        chuyennganh cn ON l.machuyennganh = cn.machuyennganh
    JOIN 
        khoa k ON cn.makhoa = k.makhoa
    WHERE 
        sv.masv = @MaSV;
END
GO

IF OBJECT_ID('sp_UpdateSinhVien', 'P') IS NOT NULL
    DROP PROCEDURE sp_UpdateSinhVien;
GO
CREATE PROCEDURE sp_UpdateSinhVien
    @MaSV NVARCHAR(10),
    @HoTen NVARCHAR(50),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @DienThoai VARCHAR(15),
    @Email NVARCHAR(100),
    @BacDaoTao NVARCHAR(50),
    @AnhDaiDien NVARCHAR(200),
    @MaLop NVARCHAR(10)
AS
BEGIN
    UPDATE sinhvien
    SET 
        hoten = @HoTen,
        ngaysinh = @NgaySinh,
        gioitinh = @GioiTinh,
        dienthoai = @DienThoai,
        email = @Email,
        bacdaotao = @BacDaoTao,
        anhdaidien = @AnhDaiDien,
        malop = @MaLop
    WHERE 
        masv = @MaSV;
END
GO

-- 2. SP lấy tổng tín chỉ trong chương trình khung của sinh viên
IF OBJECT_ID('sp_GetTongTinChiChuongTrinhKhungBySV', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetTongTinChiChuongTrinhKhungBySV;
GO
CREATE PROCEDURE sp_GetTongTinChiChuongTrinhKhungBySV
    @MaSV NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MaKhoa NVARCHAR(10);
    SELECT @MaKhoa = cn.makhoa
    FROM sinhvien sv
    JOIN lop l ON sv.malop = l.malop
    JOIN chuyennganh cn ON l.machuyennganh = cn.machuyennganh
    WHERE sv.masv = @MaSV;
    SELECT ISNULL(SUM(m.sotinchi), 0) AS TongTinChi
    FROM monhoc m
    JOIN bomon b ON m.mabomon = b.mabomon
    WHERE b.makhoa = @MaKhoa;
END
GO

-- 3. SP lấy tổng số tín chỉ sinh viên đã đạt (pass)
IF OBJECT_ID('sp_GetSoTinChiDaDat', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetSoTinChiDaDat;
GO
CREATE PROCEDURE sp_GetSoTinChiDaDat
    @MaSV NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(SUM(mh.sotinchi), 0) AS TinChiDaDat
    FROM ketqua kq
    JOIN lophocphan lhp ON kq.malophp = lhp.malophp
    JOIN monhoc mh ON lhp.mamon = mh.mamon
    WHERE 
        kq.masv = @MaSV
        AND kq.diemtongket >= 4.0; 
END
GO

drop procedure sp_GetBangDiemByHocKy

CREATE PROCEDURE sp_GetBangDiemByHocKy
    @MaSV NVARCHAR(50),
    @HocKy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        mh.tenmon,
        mh.sotinchi,
        kq.diemtx,   
        kq.diemck,     
        kq.diemtongket 
    FROM 
        ketqua kq
    JOIN 
        lophocphan lp ON kq.malophp = lp.malophp
    JOIN 
        monhoc mh ON lp.mamon = mh.mamon
    WHERE 
        kq.masv = @MaSV 
        AND lp.hocky_nienhoc = @HocKy;
END



---/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////Quỳnh
--SP lấy thông tin chi tiết của giảng viên
CREATE PROCEDURE sp_GetGiangVienInfo
    @MaGV NVARCHAR(50)
AS
BEGIN
    SELECT 
        gv.magv,
        gv.hotengv,
        gv.ngaysinh,
        gv.gioitinh,
        gv.email,
        gv.sdt,         
        gv.anhdaidien,  
        gv.mabomon,
        bm.tenbomon    
    FROM 
        giangvien gv
    LEFT JOIN 
        bomon bm ON gv.mabomon = bm.mabomon
    WHERE 
        gv.magv = @MaGV;
END

--- SP thống kê xếp loại sinh viên cho giảng viên
CREATE PROCEDURE sp_GetThongKeXepLoai
    @MaGV NVARCHAR(50)
AS
BEGIN
    SELECT 
        CASE
            WHEN kq.diemtongket >= 8.5 THEN N'A'
            WHEN kq.diemtongket >= 8.0 THEN N'B+'
            WHEN kq.diemtongket >= 7.0 THEN N'B'
            WHEN kq.diemtongket >= 6.5 THEN N'C+'
            WHEN kq.diemtongket >= 6.0 THEN N'C'
            WHEN kq.diemtongket >= 5.0 THEN N'D'
            ELSE N'F'
        END AS XepLoai,
        COUNT(kq.masv) AS SoLuong
    FROM 
        ketqua kq
    JOIN 
        lophocphan lhp ON kq.malophp = lhp.malophp
    WHERE 
        lhp.magv = @MaGV
    GROUP BY
        CASE
            WHEN kq.diemtongket >= 8.5 THEN N'A'
            WHEN kq.diemtongket >= 8.0 THEN N'B+'
            WHEN kq.diemtongket >= 7.0 THEN N'B'
            WHEN kq.diemtongket >= 6.5 THEN N'C+'
            WHEN kq.diemtongket >= 6.0 THEN N'C'
            WHEN kq.diemtongket >= 5.0 THEN N'D'
            ELSE N'F'
        END;
END

-- 1. SP lấy danh sách HỌC KỲ mà giảng viên đã dạy
CREATE PROCEDURE sp_GV_GetHocKy
    @MaGV NVARCHAR(50)
AS
BEGIN
    SELECT DISTINCT hocky_nienhoc
    FROM lophocphan
    WHERE magv = @MaGV
    ORDER BY hocky_nienhoc DESC;
END
GO

-- 2. SP lấy MÔN HỌC theo HỌC KỲ
CREATE PROCEDURE sp_GV_GetMonHoc
    @MaGV NVARCHAR(50),
    @HocKy NVARCHAR(50)
AS
BEGIN
    SELECT DISTINCT m.mamon, m.tenmon
    FROM lophocphan lhp
    JOIN monhoc m ON lhp.mamon = m.mamon
    WHERE lhp.magv = @MaGV AND lhp.hocky_nienhoc = @HocKy;
END
GO

-- 3. SP lấy LỚP HỌC PHẦN theo HỌC KỲ và MÔN HỌC
CREATE PROCEDURE sp_GV_GetLopHocPhan
    @MaGV NVARCHAR(50),
    @HocKy NVARCHAR(50),
    @MaMonHoc NVARCHAR(50)
AS
BEGIN
    SELECT malophp
    FROM lophocphan
    WHERE magv = @MaGV 
      AND hocky_nienhoc = @HocKy 
      AND mamon = @MaMonHoc;
END
GO

-- 4. SP lấy BẢNG ĐIỂM chi tiết của một LỚP HỌC PHẦN
CREATE PROCEDURE sp_GV_GetKetQua
    @MaLopHP NVARCHAR(50)
AS
BEGIN
    SELECT 
        sv.masv AS N'Mã SV',
        sv.hoten AS N'Họ tên',
        l.tenlop AS N'Lớp',
        kq.diemtx AS N'Điểm TX',
        kq.diemck AS N'Điểm CK',
        kq.diemtongket AS N'Tổng kết',
        CASE
            WHEN kq.diemtongket >= 8.5 THEN N'A'
            WHEN kq.diemtongket >= 8.0 THEN N'B+'
            WHEN kq.diemtongket >= 7.0 THEN N'B'
            WHEN kq.diemtongket >= 6.5 THEN N'C+'
            WHEN kq.diemtongket >= 6.0 THEN N'C'
            WHEN kq.diemtongket >= 5.0 THEN N'D'
            ELSE N'F'
        END AS N'Xếp loại'
    FROM ketqua kq
    JOIN sinhvien sv ON kq.masv = sv.masv
	LEFT JOIN lop l ON sv.malop = l.malop
    WHERE kq.malophp = @MaLopHP
    ORDER BY sv.hoten;
END
GO

CREATE PROCEDURE sp_GV_GetMonHocDaDay
    @MaGV NVARCHAR(50),
    @HocKy NVARCHAR(50)
AS
BEGIN
    SELECT 
        lhp.malophp AS N'Mã Lớp HP',
        m.tenmon AS N'Tên Môn Học',
        m.sotinchi AS N'Số TC'
    FROM lophocphan lhp
    JOIN monhoc m ON lhp.mamon = m.mamon
    WHERE 
        lhp.magv = @MaGV 
        AND lhp.hocky_nienhoc = @HocKy
    ORDER BY 
        m.tenmon;
END
GO

--1. SP lấy Lớp Học Phần (theo Học kỳ)
CREATE PROCEDURE sp_GV_GetLopHocPhanByHocKy
    @MaGV NVARCHAR(50),
    @HocKy NVARCHAR(50)
AS
BEGIN
    SELECT 
        lhp.malophp,
        m.tenmon + N' (' + lhp.malophp + N')' AS TenHienThi
    FROM lophocphan lhp
    JOIN monhoc m ON lhp.mamon = m.mamon
    WHERE lhp.magv = @MaGV AND lhp.hocky_nienhoc = @HocKy
    ORDER BY m.tenmon;
END
GO

--2. SP lấy Bảng Điểm (để chỉnh sửa)
CREATE PROCEDURE sp_GV_GetBangDiem_Editable
    @MaLopHP NVARCHAR(50)
AS
BEGIN
    SELECT 
        sv.masv,
        sv.hoten,
        kq.diemtx,
        kq.diemck,
        kq.diemtongket
    FROM ketqua kq
    JOIN sinhvien sv ON kq.masv = sv.masv
    WHERE kq.malophp = @MaLopHP
    ORDER BY sv.hoten;
END
GO
---3. SP Cập Nhật Điểm (Nút "Lưu")
CREATE PROCEDURE sp_GV_UpdateDiem
    @MaLopHP NVARCHAR(50),
    @MaSV NVARCHAR(50),
    @DiemTX FLOAT,
    @DiemCK FLOAT
AS
BEGIN
    UPDATE ketqua
    SET 
        diemtx = @DiemTX,
        diemck = @DiemCK
    WHERE 
        malophp = @MaLopHP AND masv = @MaSV;
END

-- 1. SP lấy danh sách TẤT CẢ bộ môn (để_nạp vào ComboBox)
CREATE PROCEDURE sp_GetAllBoMon
AS
BEGIN
    SELECT mabomon, tenbomon FROM bomon ORDER BY tenbomon;
END
GO

-- 2. SP lấy thông tin chi tiết của 1 giảng viên (để_nạp lên form)
CREATE PROCEDURE sp_GetGiangVienDetails
    @MaGV NVARCHAR(50)
AS
BEGIN
    SELECT magv, hotengv, gioitinh, ngaysinh, email, sdt, anhdaidien, mabomon
    FROM giangvien
    WHERE magv = @MaGV;
END
GO

-- 3. SP cập nhật (lưu) thông tin giảng viên
CREATE PROCEDURE sp_UpdateGiangVien
    @MaGV NVARCHAR(50),
    @HoTen NVARCHAR(100),
    @GioiTinh NVARCHAR(10),
    @NgaySinh DATE,
    @Email NVARCHAR(100),
    @SoDienThoai NVARCHAR(20),
    @AnhDaiDien NVARCHAR(200),
    @MaBoMon NVARCHAR(50)
AS
BEGIN
    UPDATE giangvien
    SET hotengv = @HoTen,
        gioitinh = @GioiTinh,
        ngaysinh = @NgaySinh,
        email = @Email,
        sdt = @SoDienThoai,
        anhdaidien = @AnhDaiDien,
        mabomon = @MaBoMon
    WHERE magv = @MaGV;
END
GO

ALTER PROCEDURE sp_UpdateGiangVien
    @MaGV NVARCHAR(50),
    @HoTen NVARCHAR(100),
    @GioiTinh NVARCHAR(10),
    @NgaySinh DATE,
    @Email NVARCHAR(100),
    @SoDienThoai NVARCHAR(20),
    @AnhDaiDien NVARCHAR(200),
    @MaBoMon NVARCHAR(50)
AS
BEGIN
    UPDATE giangvien
    SET hotengv = @HoTen,
        gioitinh = @GioiTinh,
        ngaysinh = @NgaySinh,
        email = @Email,
        sdt = @SoDienThoai,
        anhdaidien = @AnhDaiDien,
        mabomon = @MaBoMon
    WHERE magv = @MaGV;
END
---------------------------------------------------------------------------------------------------------------------Nghĩa
--1. SP lấy các thông số
CREATE PROCEDURE sp_AD_GetDashboardStats
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @LatestSemester NVARCHAR(50);
    SET @LatestSemester = (SELECT MAX(hocky_nienhoc) FROM lophocphan);

    SELECT
        (SELECT COUNT(*) FROM sinhvien) AS TotalStudents,
        (SELECT COUNT(*) FROM giangvien) AS TotalTeachers,
        (SELECT COUNT(*) FROM lophocphan WHERE hocky_nienhoc = @LatestSemester) AS TotalCourseSections,
        @LatestSemester AS CurrentSemester;
END

--2. SP lấy danh sách Cảnh báo học tập
CREATE PROCEDURE sp_AD_GetAcademicWarnings
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @WarningThreshold FLOAT = 2.0;
    SELECT
        sv.masv AS N'Mã SV',
        sv.hoten AS N'Họ tên',
        l.tenlop AS N'Lớp',
        sv.diemtb AS N'Điểm TB Tích Lũy'
    FROM 
        sinhvien sv
    LEFT JOIN 
        lop l ON sv.malop = l.malop
    WHERE
        sv.diemtb < @WarningThreshold
    ORDER BY
        sv.diemtb ASC; 
END

drop procedure sp_AD_GetStudentDetails
CREATE PROCEDURE sp_AD_GetStudentDetails
    @MaSV NVARCHAR(50)
AS
BEGIN
    SELECT 
        masv, hoten, ngaysinh, gioitinh, dienthoai, email, malop
    FROM 
        dbo.sinhvien 
    WHERE 
        masv = @MaSV;
END
---1. Lấy toàn bộ Sinh viên (cho bảng chính ADQuanLySinhVien)
drop procedure sp_AD_GetAllStudents
CREATE PROCEDURE sp_AD_GetAllStudents
AS
BEGIN
    SELECT 
        sv.masv AS N'Mã SV',
        sv.hoten AS N'Họ tên',
        sv.ngaysinh AS N'Ngày sinh',
        sv.gioitinh AS N'Giới tính',
        l.tenlop AS N'Lớp',
        sv.dienthoai AS N'Điện thoại',
        sv.email AS N'Email'
    FROM 
        dbo.sinhvien sv 
    LEFT JOIN 
        dbo.lop l ON sv.malop = l.malop 
    ORDER BY sv.hoten;
END
EXEC sp_AD_GetAllStudents
-- 2. Thêm Sinh viên (cho nút "Lưu" trên form pop-up frmAddEditStudent)
ALTER PROCEDURE sp_AD_InsertStudent
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @DienThoai NVARCHAR(20),
    @Email NVARCHAR(100),
    @MaLop NVARCHAR(50),
    @HashedPassword NVARCHAR(64) 
AS
BEGIN
    DECLARE @NewMaSV NVARCHAR(50);
    SET @NewMaSV = dbo.func_GetNextStudentID();
    INSERT INTO dbo.sinhvien (masv, hoten, ngaysinh, gioitinh, dienthoai, email, malop)
    VALUES (@NewMaSV, @HoTen, @NgaySinh, @GioiTinh, @DienThoai, @Email, @MaLop);
    INSERT INTO dbo.users (userid, username, password, role, email, trangthai)
    VALUES (@NewMaSV, @HoTen, @HashedPassword, 'sinhvien', @Email, N'Hoạt động');
END

ALTER PROCEDURE sp_AD_InsertStudent
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @DienThoai NVARCHAR(20),
    @Email NVARCHAR(100),
    @MaLop NVARCHAR(50),
    @HashedPassword NVARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NewMaSV NVARCHAR(50);
    SET @NewMaSV = dbo.func_GetNextStudentID();
    INSERT INTO dbo.sinhvien (masv, hoten, ngaysinh, gioitinh, dienthoai, email, malop)
    VALUES (@NewMaSV, @HoTen, @NgaySinh, @GioiTinh, @DienThoai, @Email, @MaLop);
    INSERT INTO dbo.users (
        userid, 
        username,       
        password, 
        role, 
        email, 
        trangthai
    )
    VALUES (
        @NewMaSV,         
        @NewMaSV,        
        @HashedPassword,
        'SinhVien',
        @Email,
        N'Hoạt động'
    );
END
-- 3. Cập nhật Sinh viên (cho nút "Lưu" trên form pop-up frmAddEditStudent)
CREATE PROCEDURE sp_AD_UpdateStudent
    @MaSV NVARCHAR(50),
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @DienThoai NVARCHAR(20),
    @Email NVARCHAR(100),
    @MaLop NVARCHAR(50)
AS
BEGIN
    UPDATE sinhvien
    SET hoten = @HoTen,
        ngaysinh = @NgaySinh,
        gioitinh = @GioiTinh,
        dienthoai = @DienThoai,
        email = @Email,
        malop = @MaLop
    WHERE masv = @MaSV;
END
GO

-- 4. Xóa Sinh viên (cho nút "Xóa" trên bảng)
CREATE PROCEDURE sp_AD_DeleteStudent
    @MaSV NVARCHAR(50)
AS
BEGIN
    DELETE FROM dbo.ketqua WHERE masv = @MaSV;
    DELETE FROM dbo.sinhvien WHERE masv = @MaSV;
    DELETE FROM dbo.users WHERE userid = @MaSV;
END

-- Lấy toàn bộ Lớp học (cho ComboBox trong pop-up)
CREATE PROCEDURE sp_AD_GetAllLop
AS
BEGIN
    SELECT malop, tenlop FROM lop ORDER BY tenlop;
END
GO

-- Tìm kiếm Sinh viên (nếu bạn muốn dùng nút "Tìm" thay vì lọc)
CREATE PROCEDURE sp_AD_SearchStudent
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT 
        sv.masv AS N'Mã SV',
        sv.hoten AS N'Họ tên',
        sv.ngaysinh AS N'Ngày sinh',
        sv.gioitinh AS N'Giới tính',
        l.tenlop AS N'Lớp',
        sv.dienthoai AS N'Điện thoại',
        sv.email AS N'Email'
    FROM sinhvien sv
    LEFT JOIN lop l ON sv.malop = l.malop
    WHERE sv.masv LIKE '%' + @Keyword + '%' OR sv.hoten LIKE '%' + @Keyword + '%'
    ORDER BY sv.hoten;
END
GO

CREATE PROCEDURE sp_AD_GetAllTeachers
AS
BEGIN
    SELECT 
        gv.magv AS N'Mã GV',
        gv.hotengv AS N'Họ tên',
        gv.gioitinh AS N'Giới tính',
        bm.tenbomon AS N'Bộ môn',
        gv.email AS N'Email',
        gv.sdt AS N'Điện thoại'
    FROM 
        dbo.giangvien gv
    LEFT JOIN 
        dbo.bomon bm ON gv.mabomon = bm.mabomon
    ORDER BY 
        gv.hotengv;
END

drop procedure sp_AD_GetGiangVienDetails
CREATE PROCEDURE sp_AD_GetGiangVienDetails
    @MaGV NVARCHAR(50)
AS
BEGIN
    SELECT magv, hotengv, gioitinh, ngaysinh, email, sdt, mabomon
    FROM dbo.giangvien
    WHERE magv = @MaGV;
END


-- 3. Lấy TẤT CẢ bộ môn (cho ComboBox)
ALTER PROCEDURE sp_GetAllBoMon
AS
BEGIN
    SELECT mabomon, tenbomon FROM dbo.bomon ORDER BY tenbomon;
END
GO

-- 4. THÊM giảng viên mới (cho pop-up Thêm)
ALTER PROCEDURE sp_AD_InsertTeacher
    @HoTen NVARCHAR(100),
    @GioiTinh NVARCHAR(10),
    @NgaySinh DATE,
    @Email NVARCHAR(100),
    @SoDienThoai NVARCHAR(20),
    @MaBoMon NVARCHAR(50),
    @HashedPassword NVARCHAR(200) 
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NewMaGV NVARCHAR(50);
    SET @NewMaGV = dbo.func_GetNextTeacherID();
    INSERT INTO dbo.giangvien (
        magv, 
        hotengv, 
        gioitinh, 
        ngaysinh, 
        email, 
        sdt, 
        mabomon
    )
    VALUES (
        @NewMaGV, 
        @HoTen, 
        @GioiTinh, 
        @NgaySinh, 
        @Email, 
        @SoDienThoai, 
        @MaBoMon
    );

    INSERT INTO dbo.users (
        userid, 
        username,        
        password, 
        role, 
        email, 
        trangthai
    )
    VALUES (
        @NewMaGV,        
        @NewMaGV,        
        @HashedPassword,  
        'GiangVien',
        @Email,
        N'Hoạt động'    
    );
END
GO

-- 5. CẬP NHẬT giảng viên (cho pop-up Sửa)
CREATE PROCEDURE sp_UpdateGiangVien
    @MaGV NVARCHAR(50),
    @HoTen NVARCHAR(100),
    @GioiTinh NVARCHAR(10),
    @NgaySinh DATE,
    @Email NVARCHAR(100),
    @SoDienThoai NVARCHAR(20),
    @MaBoMon NVARCHAR(50)
AS
BEGIN
    UPDATE dbo.giangvien
    SET 
        hotengv = @HoTen, 
        gioitinh = @GioiTinh,
        ngaysinh = @NgaySinh,
        email = @Email,
        sdt = @SoDienThoai,
        mabomon = @MaBoMon
    WHERE 
        magv = @MaGV;
    UPDATE dbo.users
    SET 
        username = @MaGV,
        email = @Email
    WHERE 
        userid = @MaGV;
END
GO
-- 6. XÓA giảng viên
CREATE PROCEDURE sp_AD_DeleteTeacher
    @MaGV NVARCHAR(50)
AS
BEGIN
    -- Xóa_khỏi_bảng 'users' trước
    DELETE FROM dbo.users WHERE userid = @MaGV;
    
    -- Xóa_khỏi_bảng 'giangvien'
    DELETE FROM dbo.giangvien WHERE magv = @MaGV;
END
GO


-- 1. Lấy tất cả tài khoản
CREATE PROCEDURE sp_AD_GetAllUsers
AS
BEGIN
    SELECT 
        userid AS N'Mã TK',
        username AS N'Tên hiển thị',
        role AS N'Vai trò',
        trangthai AS N'Trạng thái'
    FROM 
        dbo.users
END
GO

-- 2. Reset mật khẩu (SP này nhận mật khẩu ĐÃ BĂM)
CREATE PROCEDURE sp_AD_ResetPassword
    @UserID NVARCHAR(50),
    @HashedPassword NVARCHAR(MAX)
AS
BEGIN
    UPDATE dbo.users
    SET password = @HashedPassword
    WHERE userid = @UserID;
END
GO

-- 4. Khóa/Mở tài khoản
CREATE PROCEDURE sp_AD_ToggleLockUser
    @UserID NVARCHAR(50)
AS
BEGIN
    UPDATE dbo.users
    SET trangthai = CASE
        WHEN trangthai = N'Hoạt động' THEN N'Bị khóa'
        ELSE N'Hoạt động'
    END
    WHERE userid = @UserID;
END
GO

CREATE PROCEDURE sp_AD_DeleteUserAndProfile
    @UserID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Role NVARCHAR(20);
    SELECT @Role = role FROM dbo.users WHERE userid = @UserID;
    DELETE FROM dbo.users WHERE userid = @UserID;
    IF @Role = 'sinhvien'
    BEGIN
        EXEC sp_AD_DeleteStudent @MaSV = @UserID;
    END
    IF @Role = 'giangvien'
    BEGIN
        EXEC sp_AD_DeleteTeacher @MaGV = @UserID;
    END
END

-- HÀM SINH MÃ SINH VIÊN MỚI
CREATE FUNCTION func_GetNextStudentID()
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @MaxID INT;
    DECLARE @NewID NVARCHAR(50);
    SELECT @MaxID = ISNULL(MAX(CAST(RIGHT(masv, 3) AS INT)), 0)
    FROM dbo.sinhvien;
    SET @MaxID = @MaxID + 1;
    SET @NewID = 'SV' + RIGHT('000' + CAST(@MaxID AS VARCHAR(3)), 3);
    RETURN @NewID;
END
GO

-- HÀM SINH MÃ GIẢNG VIÊN MỚI
CREATE FUNCTION func_GetNextTeacherID()
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @MaxID INT;
    DECLARE @NewID NVARCHAR(50);
    SELECT @MaxID = ISNULL(MAX(CAST(RIGHT(magv, 3) AS INT)), 0)
    FROM dbo.giangvien;
    SET @MaxID = @MaxID + 1;
    SET @NewID = 'GV' + RIGHT('000' + CAST(@MaxID AS VARCHAR(3)), 3);
    RETURN @NewID;
END
GO


--/////////////////////////////////////////////////////////////////////////////////////////////////////Hao
CREATE PROCEDURE sp_GetAllMonHoc
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        m.mamon,
        m.tenmon,
        m.sotinchi,
        m.sotiet_lt,
        m.sotiet_th,
		m.mabomon,
        b.tenbomon,
        k.tenkhoa
    FROM monhoc m
    LEFT JOIN bomon b ON m.mabomon = b.mabomon
    LEFT JOIN khoa k ON b.makhoa = k.makhoa
    ORDER BY m.mamon;
END;
GO
EXEC sp_GetAllMonHoc;

CREATE PROCEDURE sp_InsertMonHoc
    @MaMon NVARCHAR(10),
    @TenMon NVARCHAR(100),
    @SoTinChi INT,
    @SoTiet_LT INT,
    @SoTiet_TH INT,
    @MaBoMon NVARCHAR(10)
AS
BEGIN
    INSERT INTO MonHoc (mamon, tenmon, sotinchi, sotiet_lt, sotiet_th, mabomon)
    VALUES (@MaMon, @TenMon, @SoTinChi, @SoTiet_LT, @SoTiet_TH, @MaBoMon);
END

CREATE PROCEDURE sp_UpdateMonHoc
    @MaMon NVARCHAR(10),
    @TenMon NVARCHAR(100),
    @SoTinChi INT,
    @SoTiet_LT INT,
    @SoTiet_TH INT,
    @MaBoMon NVARCHAR(10)
AS
BEGIN
    UPDATE MonHoc
    SET tenmon = @TenMon,
        sotinchi = @SoTinChi,
        sotiet_lt = @SoTiet_LT,
        sotiet_th = @SoTiet_TH,
        mabomon = @MaBoMon
    WHERE mamon = @MaMon;
END

CREATE PROCEDURE sp_DeleteMonHoc
    @MaMon NVARCHAR(10)
AS
BEGIN
    DELETE FROM MonHoc WHERE mamon = @MaMon;
END

CREATE PROCEDURE sp_SearchMonHoc
    @Keyword NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        m.mamon,
        m.tenmon,
        m.sotinchi,
        m.sotiet_lt,
        m.sotiet_th,
        m.mabomon,
        b.tenbomon,
        k.tenkhoa
    FROM monhoc m
    LEFT JOIN bomon b ON m.mabomon = b.mabomon
    LEFT JOIN khoa k ON b.makhoa = k.makhoa
    WHERE m.tenmon LIKE N'%' + @Keyword + N'%'
       OR m.mamon LIKE N'%' + @Keyword + N'%'
       OR b.tenbomon LIKE N'%' + @Keyword + N'%'
       OR k.tenkhoa LIKE N'%' + @Keyword + N'%'
    ORDER BY m.mamon;
END;
GO
-- ========================
--LOPHOCPHAN
--======
CREATE PROCEDURE sp_GetAllLopHocPhan
AS
BEGIN
	SET NOCOUNT ON;

    SELECT 
        lhp.malophp,
        lhp.mamon,
        m.tenmon,
        lhp.magv,
        gv.hotengv,
        lhp.sotinchi,
        lhp.hocky_nienhoc
    FROM lophocphan lhp
    LEFT JOIN monhoc m ON lhp.mamon = m.mamon
    LEFT JOIN giangvien gv ON lhp.magv = gv.magv
    ORDER BY lhp.malophp;
END;
GO

CREATE PROCEDURE sp_InsertLopHocPhan
    @MaLopHP NVARCHAR(10),
    @MaMon NVARCHAR(10),
    @MaGV NVARCHAR(10),
    @SoTinChi INT,
    @HocKy_NienHoc NVARCHAR(50)
AS
BEGIN
    INSERT INTO lophocphan (malophp, mamon, magv, sotinchi, hocky_nienhoc)
    VALUES (@MaLopHP, @MaMon, @MaGV, @SoTinChi, @HocKy_NienHoc);
END;

CREATE PROCEDURE sp_UpdateLopHocPhan
    @MaLopHP NVARCHAR(10),
    @MaMon NVARCHAR(10),
    @MaGV NVARCHAR(10),
    @SoTinChi INT,
    @HocKy_NienHoc NVARCHAR(50)
AS
BEGIN
    UPDATE lophocphan
    SET mamon = @MaMon,
        magv = @MaGV,
        sotinchi = @SoTinChi,
        hocky_nienhoc = @HocKy_NienHoc
    WHERE malophp = @MaLopHP;
END;


CREATE PROCEDURE sp_DeleteLopHocPhan
    @MaLopHP NVARCHAR(10)
AS
BEGIN
    DELETE FROM lophocphan
    WHERE malophp = @MaLopHP;
END;

CREATE PROCEDURE sp_SearchLopHocPhan
    @Keyword NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        lhp.malophp,
        lhp.mamon,
        m.tenmon,
        lhp.magv,
        gv.hotengv,
        lhp.sotinchi,
        lhp.hocky_nienhoc
    FROM lophocphan lhp
    LEFT JOIN monhoc m ON lhp.mamon = m.mamon
    LEFT JOIN giangvien gv ON lhp.magv = gv.magv
    WHERE 
        lhp.malophp LIKE N'%' + @Keyword + N'%'
        OR m.tenmon LIKE N'%' + @Keyword + N'%'
        OR gv.hotengv LIKE N'%' + @Keyword + N'%'
        OR lhp.hocky_nienhoc LIKE N'%' + @Keyword + N'%'
    ORDER BY lhp.malophp;
END;
GO


-- =========================
-- THỐNG KÊ / TỔNG HỢP
-- =========================
CREATE PROCEDURE sp_TongSoSinhVien
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS TongSoSinhVien FROM sinhvien;
END;
GO

CREATE PROCEDURE sp_TongSoGiangVien
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS TongSoGiangVien FROM giangvien;
END;
GO

CREATE PROCEDURE sp_TongSoMonHoc
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS TongSoMonHoc FROM monhoc;
END;
GO

CREATE PROCEDURE sp_TongSoLopHoc
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS TongSoLopHoc FROM lophocphan;
END;
GO

CREATE PROCEDURE sp_ThongKeTheoMonHoc
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        m.tenmon AS TenMon,
        AVG(k.diemtongket) AS DiemTB
    FROM ketqua k
    JOIN lophocphan lhp ON k.malophp = lhp.malophp
    JOIN monhoc m ON lhp.mamon = m.mamon
    GROUP BY m.tenmon
    ORDER BY m.tenmon;
END;
GO

CREATE PROCEDURE sp_ThongKeTheoLopHoc
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        lhp.malophp AS LopHocPhan,
        AVG(k.diemtongket) AS DiemTB
    FROM ketqua k
    JOIN lophocphan lhp ON k.malophp = lhp.malophp
    GROUP BY lhp.malophp
    ORDER BY lhp.malophp;
END;
GO
