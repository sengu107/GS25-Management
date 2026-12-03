
    /* ============================================================
    GS25 MANAGEMENT - DATABASE
    PHẦN KHO HÀNG, SẢN PHẨM, MÃ GIẢM GIÁ VÀ THANH TOÁN

    M4: DanhMucSanPham
    M5: SanPham
    M6: NhaCungCap
    M7: MaGiamGia
    POS: HoaDonBanHang
            ChiTietHoaDon
            ChiTietGiamGiaHoaDon

    Database: GS25
    Charset : utf8mb4
    Collation: utf8mb4_unicode_ci

    LƯU Ý:
    - Script này xóa và tạo lại các bảng thuộc phần trên.
    - Không xóa NhanVien và TaiKhoan.
    - Sao lưu dữ liệu trước khi chạy.
    ============================================================ */


    /* ============================================================
    0. KHỞI TẠO DATABASE
    ============================================================ */

    CREATE DATABASE IF NOT EXISTS GS25
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

    USE GS25;


    /* ============================================================
    1. XÓA CÁC BẢNG CŨ CỦA PHẦN KHO VÀ POS
    ============================================================ */

    SET FOREIGN_KEY_CHECKS = 0;

    DROP TABLE IF EXISTS ChiTietGiamGiaHoaDon;
    DROP TABLE IF EXISTS ChiTietHoaDon;
    DROP TABLE IF EXISTS HoaDonBanHang;
    DROP TABLE IF EXISTS MaGiamGia;

    DROP TABLE IF EXISTS SanPham;
    DROP TABLE IF EXISTS ChiTietPhieuNhap;
    DROP TABLE IF EXISTS PhieuNhapHang;
    DROP TABLE IF EXISTS DanhMucSanPham;
    DROP TABLE IF EXISTS NhaCungCap;

    SET FOREIGN_KEY_CHECKS = 1;


    /* ============================================================
    2. BẢNG DANH MỤC SẢN PHẨM
    ============================================================ */

    CREATE TABLE DanhMucSanPham (
        MaDM VARCHAR(10) NOT NULL,
        TenDM VARCHAR(100) NOT NULL,
        MoTa VARCHAR(255) NULL,

        PRIMARY KEY (MaDM),
        UNIQUE KEY UQ_DanhMuc_TenDM (TenDM)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;


    /* ============================================================
    3. BẢNG SẢN PHẨM
    ============================================================ */

    CREATE TABLE SanPham (
        MaSP VARCHAR(10) NOT NULL,
        MaVach VARCHAR(30) NULL,
        TenSP VARCHAR(150) NOT NULL,
        MaDM VARCHAR(10) NOT NULL,

        DonViTinh VARCHAR(20) NOT NULL DEFAULT 'Cái',

        GiaNhap DECIMAL(12,0) NOT NULL DEFAULT 0,
        GiaBan DECIMAL(12,0) NOT NULL DEFAULT 0,

        SoLuongTon INT NOT NULL DEFAULT 0,

        HanSuDung DATE NULL,

        TrangThai TINYINT(1) NOT NULL DEFAULT 1
        COMMENT '1: Đang kinh doanh, 0: Ngừng bán',

        PRIMARY KEY (MaSP),
        UNIQUE KEY UQ_SanPham_MaVach (MaVach),
        KEY idx_sanpham_madm (MaDM),

        CONSTRAINT FK_SanPham_DanhMuc
            FOREIGN KEY (MaDM)
            REFERENCES DanhMucSanPham(MaDM),

        CHECK (GiaNhap >= 0),
        CHECK (GiaBan >= 0),
        CHECK (SoLuongTon >= 0)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;


    /* ============================================================
    4. BẢNG NHÀ CUNG CẤP
    ============================================================ */

    CREATE TABLE NhaCungCap (
        MaNCC VARCHAR(10) NOT NULL,
        TenNCC VARCHAR(150) NOT NULL,
        SoDienThoai VARCHAR(15) NOT NULL,
        Email VARCHAR(100) NULL,
        DiaChi VARCHAR(250) NULL,
        NguoiLienHe VARCHAR(100) NULL,

        TrangThai TINYINT(1) NOT NULL DEFAULT 1
        COMMENT '1: Đang hợp tác, 0: Ngừng hợp tác',

        PRIMARY KEY (MaNCC)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;


/* ============================================================
4B. BẢNG PHIẾU NHẬP HÀNG & CHI TIẾT PHIẾU NHẬP 
    ============================================================ */

    CREATE TABLE PhieuNhapHang (
        MaPN VARCHAR(15) NOT NULL,
        NgayNhap DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
        MaNCC VARCHAR(10) NOT NULL,
        MaNhanVien VARCHAR(10) NOT NULL,
        TongTien DECIMAL(15,0) NOT NULL DEFAULT 0,
        GhiChu VARCHAR(255) NULL,

        PRIMARY KEY (MaPN),
        KEY idx_pn_mancc (MaNCC),
        KEY idx_pn_manv (MaNhanVien),
        KEY idx_pn_ngaynhap (NgayNhap),

        CONSTRAINT FK_PhieuNhap_NhaCungCap
            FOREIGN KEY (MaNCC)
            REFERENCES NhaCungCap(MaNCC),

        CHECK (TongTien >= 0)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;


    CREATE TABLE ChiTietPhieuNhap (
        MaPN VARCHAR(15) NOT NULL,
        MaSP VARCHAR(10) NOT NULL,
        SoLuong INT NOT NULL,
        DonGiaNhap DECIMAL(12,0) NOT NULL,
        ThanhTien DECIMAL(15,0) NOT NULL,

        PRIMARY KEY (MaPN, MaSP),
        KEY idx_ctpn_masp (MaSP),

        CONSTRAINT FK_CTPN_PhieuNhap
            FOREIGN KEY (MaPN)
            REFERENCES PhieuNhapHang(MaPN)
            ON DELETE CASCADE,

        CONSTRAINT FK_CTPN_SanPham
            FOREIGN KEY (MaSP)
            REFERENCES SanPham(MaSP),

        CHECK (SoLuong > 0),
        CHECK (DonGiaNhap >= 0),
        CHECK (ThanhTien >= 0)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;
    
    
    /* ============================================================
    5. BẢNG MÃ GIẢM GIÁ
    ============================================================ */

    CREATE TABLE MaGiamGia (
        MaGiamGia VARCHAR(20) NOT NULL,

        TenMaGiamGia VARCHAR(100) NOT NULL,

        LoaiGiamGia VARCHAR(20) NOT NULL
        COMMENT 'PhanTram hoặc SoTien',

        GiaTriGiam DECIMAL(15,0) NOT NULL,

        DonToiThieu DECIMAL(15,0) NOT NULL DEFAULT 0,

        GiamToiDa DECIMAL(15,0) NULL,

        SoLuong INT NOT NULL DEFAULT 0,

        SoLuongDaSuDung INT NOT NULL DEFAULT 0,

        NgayBatDau DATETIME NOT NULL,

        NgayKetThuc DATETIME NOT NULL,

        TrangThai TINYINT(1) NOT NULL DEFAULT 1
        COMMENT '1: Hoạt động, 0: Ngừng hoạt động',

        MoTa VARCHAR(255) NULL,

        PRIMARY KEY (MaGiamGia),

        KEY idx_magiamgia_trangthai (TrangThai),
        KEY idx_magiamgia_thoigian (NgayBatDau, NgayKetThuc),

        CHECK (LoaiGiamGia IN ('PhanTram', 'SoTien')),
        CHECK (GiaTriGiam >= 0),
        CHECK (DonToiThieu >= 0),
        CHECK (SoLuong >= 0),
        CHECK (SoLuongDaSuDung >= 0),
        CHECK (SoLuongDaSuDung <= SoLuong),
        CHECK (GiamToiDa IS NULL OR GiamToiDa >= 0),
        CHECK (NgayKetThuc >= NgayBatDau)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;


    /* ============================================================
    6. BẢNG HÓA ĐƠN BÁN HÀNG
    ============================================================ */

    CREATE TABLE HoaDonBanHang (
        MaHoaDon INT NOT NULL AUTO_INCREMENT,

        NgayLap DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

        MaNhanVien VARCHAR(10) NULL,

        SoDienThoaiKhachHang VARCHAR(15) NULL,

        TongTien DECIMAL(15,0) NOT NULL DEFAULT 0,

        TienGiam DECIMAL(15,0) NOT NULL DEFAULT 0,

        ThanhTien DECIMAL(15,0) NOT NULL DEFAULT 0,

        TrangThai VARCHAR(30) NOT NULL DEFAULT 'Đã thanh toán',

        GhiChu VARCHAR(255) NULL,

        PRIMARY KEY (MaHoaDon),

        KEY idx_hoadon_ngaylap (NgayLap),
        KEY idx_hoadon_trangthai (TrangThai),
        KEY idx_hoadon_sdt (SoDienThoaiKhachHang),
        KEY idx_hoadon_manv (MaNhanVien),

        CHECK (TongTien >= 0),
        CHECK (TienGiam >= 0),
        CHECK (ThanhTien >= 0)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;


    /* ============================================================
    7. BẢNG CHI TIẾT HÓA ĐƠN
    ============================================================ */

    CREATE TABLE ChiTietHoaDon (
        MaChiTiet INT NOT NULL AUTO_INCREMENT,

        MaHoaDon INT NOT NULL,

        MaSP VARCHAR(10) NOT NULL,

        SoLuong INT NOT NULL,

        DonGia DECIMAL(15,0) NOT NULL,

        GiamGiaSanPham DECIMAL(15,0) NOT NULL DEFAULT 0,

        ThanhTien DECIMAL(15,0) NOT NULL,

        PRIMARY KEY (MaChiTiet),

        KEY idx_cthd_masp (MaSP),
        KEY idx_cthd_mahoadon (MaHoaDon),

        CONSTRAINT FK_CTHD_HoaDon
            FOREIGN KEY (MaHoaDon)
            REFERENCES HoaDonBanHang(MaHoaDon)
            ON DELETE CASCADE,

        CONSTRAINT FK_CTHD_SanPham
            FOREIGN KEY (MaSP)
            REFERENCES SanPham(MaSP),

        CHECK (SoLuong > 0),
        CHECK (DonGia >= 0),
        CHECK (GiamGiaSanPham >= 0),
        CHECK (ThanhTien >= 0)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;


    /* ============================================================
    8. BẢNG CHI TIẾT MÃ GIẢM GIÁ TRÊN HÓA ĐƠN
    ============================================================ */

    CREATE TABLE ChiTietGiamGiaHoaDon (
        MaChiTietGG INT NOT NULL AUTO_INCREMENT,

        MaHoaDon INT NOT NULL,

        MaGiamGia VARCHAR(20) NOT NULL,

        TienGiam DECIMAL(15,0) NOT NULL DEFAULT 0,

        PRIMARY KEY (MaChiTietGG),

        KEY idx_ctgg_mahoadon (MaHoaDon),
        KEY idx_ctgg_magiamgia (MaGiamGia),

        CONSTRAINT FK_CTGG_HoaDon
            FOREIGN KEY (MaHoaDon)
            REFERENCES HoaDonBanHang(MaHoaDon)
            ON DELETE CASCADE,

        CONSTRAINT FK_CTGG_MaGiamGia
            FOREIGN KEY (MaGiamGia)
            REFERENCES MaGiamGia(MaGiamGia),

        CHECK (TienGiam >= 0)

    ) ENGINE=InnoDB
    DEFAULT CHARSET=utf8mb4
    COLLATE=utf8mb4_unicode_ci;


    /* ============================================================
    9. DỮ LIỆU MẪU DANH MỤC SẢN PHẨM
    ============================================================ */

    INSERT INTO DanhMucSanPham (MaDM, TenDM, MoTa) VALUES

    ('DM001', 'Đồ uống đóng chai',
    'Nước ngọt, trà xanh, nước khoáng, cà phê lon'),

    ('DM002', 'Đồ ăn nhanh & Cơm hộp',
    'Cơm nắm, kimbap, mì ly, bánh mì tươi'),

    ('DM003', 'Bánh kẹo & Snack',
    'Khoai tây chiên, bánh quy, kẹo dẻo, socola'),

    ('DM004', 'Sữa & Chế phẩm từ sữa',
    'Sữa tươi, sữa chua uống, phô mai'),

    ('DM005', 'Hàng tiêu dùng cá nhân',
    'Khăn giấy, bàn chải, khẩu trang, đồ dùng tiện lợi');


    /* ============================================================
    10. DỮ LIỆU MẪU SẢN PHẨM (30 SẢN PHẨM)
    ============================================================ */

    INSERT INTO SanPham
    (
        MaSP, MaVach, TenSP, MaDM, DonViTinh,
        GiaNhap, GiaBan, SoLuongTon, HanSuDung, TrangThai
    )
    VALUES

    -- DM001: ĐỒ UỐNG ĐÓNG CHAI

    ('SP001', '8934588012228', 'Nước ngọt Pepsi lon 320ml',
    'DM001', 'Lon', 7500, 11000, 120, '2027-06-15', 1),

    ('SP002', '8936036021110', 'Trà xanh Không Độ 455ml',
    'DM001', 'Chai', 7000, 10000, 95, '2027-05-20', 1),

    ('SP006', '8934588012235', 'Coca Cola lon 320ml',
    'DM001', 'Lon', 7500, 11000, 100, '2027-08-15', 1),

    ('SP007', '8934588012242', 'Sprite lon 320ml',
    'DM001', 'Lon', 7500, 11000, 85, '2027-08-20', 1),

    ('SP008', '8934588012259', 'Fanta cam lon 320ml',
    'DM001', 'Lon', 7500, 11000, 70, '2027-09-10', 1),

    ('SP009', '8934563123456', 'Nước khoáng Lavie 500ml',
    'DM001', 'Chai', 4000, 7000, 120, '2028-01-15', 1),

    ('SP010', '8934563123463', 'Trà ô long Tea Plus 455ml',
    'DM001', 'Chai', 7500, 11000, 90, '2027-07-20', 1),


    -- DM002: ĐỒ ĂN NHANH & CƠM HỘP

    ('SP003', '8938501234011', 'Cơm nắm cá hồi nướng Teriyaki',
    'DM002', 'Cái', 14000, 22000, 25, '2026-12-03', 1),

    ('SP011', '8938501234028', 'Cơm nắm thịt bò BBQ',
    'DM002', 'Cái', 15000, 25000, 30, '2026-12-05', 1),

    ('SP012', '8938501234035', 'Kimbap xúc xích',
    'DM002', 'Hộp', 18000, 29000, 25, '2026-12-04', 1),

    ('SP013', '8938501234042', 'Mì ly Hảo Hảo tôm chua cay',
    'DM002', 'Ly', 8500, 12000, 100, '2027-10-15', 1),

    ('SP014', '8938501234059', 'Bánh mì sandwich trứng',
    'DM002', 'Cái', 12000, 18000, 35, '2026-12-06', 1),

    ('SP015', '8938501234066', 'Mì ly Omachi bò hầm',
    'DM002', 'Ly', 11000, 16000, 75, '2027-11-20', 1),


    -- DM003: BÁNH KẸO & SNACK

    ('SP005', '8934804015521', 'Snack khoai tây O''Star tảo biển',
    'DM003', 'Gói', 8500, 12000, 60, '2027-04-01', 1),

    ('SP016', '8934673123456', 'Bánh Chocopie Orion hộp nhỏ',
    'DM003', 'Hộp', 22000, 30000, 45, '2027-09-15', 1),

    ('SP017', '8934673123463', 'Bánh quy Cosy Marie',
    'DM003', 'Gói', 12000, 18000, 55, '2027-10-10', 1),

    ('SP018', '8934673123470', 'Kẹo dẻo Playmore trái cây',
    'DM003', 'Gói', 9000, 14000, 80, '2027-12-20', 1),

    ('SP019', '8934673123487', 'Socola KitKat mini',
    'DM003', 'Thanh', 14000, 20000, 50, '2027-08-30', 1),

    ('SP020', '8934673123494', 'Snack Poca vị tự nhiên',
    'DM003', 'Gói', 8500, 12000, 65, '2027-07-25', 1),


    -- DM004: SỮA & CHẾ PHẨM TỪ SỮA

    ('SP004', '8934673101125', 'Sữa tươi Vinamilk ít đường 180ml',
    'DM004', 'Hộp', 6500, 9000, 80, '2027-03-10', 1),

    ('SP021', '8934673101132', 'Sữa tươi Vinamilk có đường 180ml',
    'DM004', 'Hộp', 6500, 9000, 75, '2027-03-15', 1),

    ('SP022', '8934673101149', 'Sữa chua uống Yakult',
    'DM004', 'Chai', 5000, 7000, 60, '2026-12-20', 1),

    ('SP023', '8934673101156', 'Sữa Milo hộp 180ml',
    'DM004', 'Hộp', 7000, 10000, 90, '2027-05-10', 1),

    ('SP024', '8934673101163', 'Phô mai Con Bò Cười',
    'DM004', 'Hộp', 24000, 32000, 35, '2027-04-20', 1),


    -- DM005: HÀNG TIÊU DÙNG CÁ NHÂN

    ('SP025', '8934567890123', 'Khăn giấy Bless You gói nhỏ',
    'DM005', 'Gói', 5000, 8000, 100, NULL, 1),

    ('SP026', '8934567890130', 'Khẩu trang y tế 4 lớp',
    'DM005', 'Hộp', 25000, 35000, 40, NULL, 1),

    ('SP027', '8934567890147', 'Bàn chải đánh răng Colgate',
    'DM005', 'Cái', 12000, 18000, 50, NULL, 1),

    ('SP028', '8934567890154', 'Kem đánh răng P/S 100g',
    'DM005', 'Tuýp', 18000, 25000, 45, NULL, 1),

    ('SP029', '8934567890161', 'Nước rửa tay Lifebuoy 250ml',
    'DM005', 'Chai', 28000, 35000, 30, NULL, 1),

    ('SP030', '8934567890178', 'Khăn ướt em bé',
    'DM005', 'Gói', 12000, 18000, 70, NULL, 1);


    /* ============================================================
    11. DỮ LIỆU MẪU NHÀ CUNG CẤP
    ============================================================ */

    INSERT INTO NhaCungCap
    (
        MaNCC, TenNCC, SoDienThoai,
        Email, DiaChi, NguoiLienHe, TrangThai
    )
    VALUES

    ('NCC001',
    'Công ty TNHH Nước Giải Khát Suntory PepsiCo',
    '02438551234',
    'kinhdoanh@pepsico.vn',
    'KCN Quang Minh, Mê Linh, Hà Nội',
    'Nguyễn Văn Hùng',
    1),

    ('NCC002',
    'Công ty CP Sữa Việt Nam (Vinamilk)',
    '02437246019',
    'cskh@vinamilk.com.vn',
    'Tòa nhà Vinamilk, Đống Đa, Hà Nội',
    'Trần Thị Mai',
    1),

    ('NCC003',
    'Công ty TNHH Thực Phẩm Orion Vina',
    '02435567890',
    'sales.hn@orionworld.com',
    'KCN Yên Phong, Bắc Ninh',
    'Lê Minh Tuấn',
    1),

    ('NCC004',
    'Nhà phân phối Thực phẩm tươi sống Hà Thành',
    '0912888999',
    'hathanhfood@gmail.com',
    'Chợ đầu mối Minh Khai, Bắc Từ Liêm, Hà Nội',
    'Phạm Thu Trang',
    1);


/* ============================================================
11B. DỮ LIỆU MẪU PHIẾU NHẬP HÀNG & CHI TIẾT PHIẾU NHẬP
    ============================================================ */

    INSERT INTO PhieuNhapHang (MaPN, NgayNhap, MaNCC, MaNhanVien, TongTien, GhiChu) VALUES
    ('PN001', '2026-11-28 08:30:00', 'NCC001', 'NV001', 1500000, 'Nhập bổ sung nước giải khát tuần 4'),
    ('PN002', '2026-12-01 09:15:00', 'NCC002', 'NV001', 1000000, 'Nhập sữa tươi và sữa chua uống đầu tháng');

    INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuong, DonGiaNhap, ThanhTien) VALUES
    ('PN001', 'SP001', 100, 7500, 750000),
    ('PN001', 'SP006', 100, 7500, 750000),
    ('PN002', 'SP004', 100, 6500, 650000),
    ('PN002', 'SP023', 50, 7000, 350000);
    /* ============================================================
    
    
    12. DỮ LIỆU MẪU MÃ GIẢM GIÁ
    ============================================================ */

    INSERT INTO MaGiamGia
    (
        MaGiamGia,
        TenMaGiamGia,
        LoaiGiamGia,
        GiaTriGiam,
        DonToiThieu,
        GiamToiDa,
        SoLuong,
        SoLuongDaSuDung,
        NgayBatDau,
        NgayKetThuc,
        TrangThai,
        MoTa
    )
    VALUES

    ('GS25SALE10',
    'Giảm 10%',
    'PhanTram',
    10,
    50000,
    30000,
    100,
    0,
    '2026-01-01 00:00:00',
    '2027-12-31 23:59:59',
    1,
    'Giảm 10% cho đơn hàng từ 50.000đ'),

    ('GS25SALE20',
    'Giảm 20%',
    'PhanTram',
    20,
    100000,
    50000,
    50,
    0,
    '2026-01-01 00:00:00',
    '2027-12-31 23:59:59',
    1,
    'Giảm 20% cho đơn hàng từ 100.000đ'),

    ('GS25GIAM15K',
    'Giảm 15.000đ',
    'SoTien',
    15000,
    50000,
    15000,
    100,
    0,
    '2026-01-01 00:00:00',
    '2027-12-31 23:59:59',
    1,
    'Giảm trực tiếp 15.000đ'),

    ('GS25GIAM30K',
    'Giảm 30.000đ',
    'SoTien',
    30000,
    150000,
    30000,
    50,
    0,
    '2026-01-01 00:00:00',
    '2027-12-31 23:59:59',
    1,
    'Giảm trực tiếp 30.000đ cho đơn từ 150.000đ'),

    ('NEWCUSTOMER',
    'Ưu đãi khách hàng mới',
    'PhanTram',
    15,
    80000,
    25000,
    200,
    0,
    '2026-01-01 00:00:00',
    '2027-12-31 23:59:59',
    1,
    'Giảm 15% cho khách hàng mới');


    /* ============================================================
    13. KIỂM TRA DỮ LIỆU
    ============================================================ */

    -- Kiểm tra danh mục
    SELECT * FROM DanhMucSanPham;


    -- Kiểm tra sản phẩm
    SELECT
        sp.MaSP,
        sp.MaVach,
        sp.TenSP,
        dm.TenDM,
        sp.DonViTinh,
        sp.GiaNhap,
        sp.GiaBan,
        sp.SoLuongTon,
        sp.HanSuDung,
        sp.TrangThai
    FROM SanPham sp
    INNER JOIN DanhMucSanPham dm
        ON sp.MaDM = dm.MaDM
    ORDER BY sp.MaSP;


    -- Kiểm tra nhà cung cấp
    SELECT * FROM NhaCungCap;


    -- Kiểm tra mã giảm giá
    SELECT * FROM MaGiamGia;


    -- Đếm sản phẩm theo danh mục
    SELECT
        dm.MaDM,
        dm.TenDM,
        COUNT(sp.MaSP) AS SoLuongSanPham
    FROM DanhMucSanPham dm
    LEFT JOIN SanPham sp
        ON dm.MaDM = sp.MaDM
    GROUP BY dm.MaDM, dm.TenDM
    ORDER BY dm.MaDM;


    -- Tổng số sản phẩm
    SELECT COUNT(*) AS TongSoSanPham
    FROM SanPham;


    -- Kiểm tra bảng hóa đơn
    SHOW TABLES LIKE 'HoaDonBanHang';


    -- Kiểm tra bảng chi tiết hóa đơn
    SHOW TABLES LIKE 'ChiTietHoaDon';


    -- Kiểm tra bảng chi tiết giảm giá
    SHOW TABLES LIKE 'ChiTietGiamGiaHoaDon';


    -- Kiểm tra toàn bộ cấu trúc mã giảm giá
    DESCRIBE MaGiamGia;


    /* ============================================================
    KẾT THÚC SCRIPT GS25
    ============================================================ */
