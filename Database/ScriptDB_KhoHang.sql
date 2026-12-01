/* =========================================================
   GS25 - Phần Kho hàng & Sản phẩm (M4: DanhMucSanPham, M5: SanPham)
   Chạy trên cùng CSDL GS25 với các phần khác (App.config: Database=GS25)
   Chỉ xóa / tạo lại các bảng của phần này, không đụng bảng thành viên khác.
   ========================================================= */
CREATE DATABASE IF NOT EXISTS GS25 CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE GS25;

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS SanPham;
DROP TABLE IF EXISTS DanhMucSanPham;
DROP TABLE IF EXISTS NhaCungCap;
SET FOREIGN_KEY_CHECKS = 1;

/* ===== M4: DANH MỤC SẢN PHẨM ===== */
CREATE TABLE DanhMucSanPham (
    MaDM        VARCHAR(10)     PRIMARY KEY,
    TenDM       VARCHAR(100)    NOT NULL UNIQUE,
    MoTa        VARCHAR(255)    NULL
);

/* ===== M5: SẢN PHẨM ===== */
CREATE TABLE SanPham (
    MaSP            VARCHAR(10)     PRIMARY KEY,
    MaVach          VARCHAR(30)     NULL UNIQUE,
    TenSP           VARCHAR(150)    NOT NULL,
    MaDM            VARCHAR(10)     NOT NULL,
    DonViTinh       VARCHAR(20)     NOT NULL DEFAULT 'Cái',
    GiaNhap         DECIMAL(12,0)   NOT NULL DEFAULT 0,
    GiaBan          DECIMAL(12,0)   NOT NULL DEFAULT 0,
    SoLuongTon      INT             NOT NULL DEFAULT 0,
    HanSuDung       DATE            NULL,
    TrangThai       TINYINT(1)      NOT NULL DEFAULT 1, -- 1: Đang kinh doanh, 0: Ngừng bán
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDM) REFERENCES DanhMucSanPham(MaDM)
);

CREATE TABLE NhaCungCap (
    MaNCC           VARCHAR(10)     PRIMARY KEY,
    TenNCC          VARCHAR(150)    NOT NULL,
    SoDienThoai     VARCHAR(15)     NOT NULL,
    Email           VARCHAR(100)    NULL,
    DiaChi          VARCHAR(250)    NULL,
    NguoiLienHe     VARCHAR(100)    NULL,
    TrangThai       TINYINT(1)      NOT NULL DEFAULT 1 -- 1: Đang hợp tác, 0: Ngừng hợp tác
);

/* ===== DỮ LIỆU MẪU ===== */
INSERT INTO DanhMucSanPham (MaDM, TenDM, MoTa) VALUES
('DM001', 'Đồ uống đóng chai', 'Nước ngọt, trà xanh, nước khoáng, cà phê lon'),
('DM002', 'Đồ ăn nhanh & Cơm hộp', 'Cơm nắm tam giác, kimbap, mì ly, bánh mì tươi'),
('DM003', 'Bánh kẹo & Snack', 'Khoai tây chiên, bánh quy, kẹo dẻo, socola'),
('DM004', 'Sữa & Chế phẩm từ sữa', 'Sữa tươi tiệt trùng, sữa chua uống, phô mai'),
('DM005', 'Hàng tiêu dùng cá nhân', 'Khăn giấy, bàn chải, khẩu trang, đồ dùng tiện lợi');

INSERT INTO SanPham (MaSP, MaVach, TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, HanSuDung, TrangThai) VALUES
('SP001', '8934588012228', 'Nước ngọt Pepsi lon 320ml',      'DM001', 'Lon',  7500,  11000, 120, '2027-06-15', 1),
('SP002', '8936036021110', 'Trà xanh Không Độ 455ml',        'DM001', 'Chai', 7000,  10000, 95,  '2027-05-20', 1),
('SP003', '8938501234011', 'Cơm nắm cá hồi nướng Teriyaki',  'DM002', 'Cái',  14000, 22000, 25,  '2026-12-03', 1),
('SP004', '8934673101125', 'Sữa tươi Vinamilk ít đường 180ml','DM004', 'Hộp',  6500,  9000,  80,  '2027-03-10', 1),
('SP005', '8934804015521', 'Snack khoai tây O''Star tảo biển','DM003', 'Gói',  8500,  12000, 60,  '2027-04-01', 1);

/* ===== DỮ LIỆU MẪU NHÀ CUNG CẤP ===== */
INSERT INTO NhaCungCap (MaNCC, TenNCC, SoDienThoai, Email, DiaChi, NguoiLienHe, TrangThai) VALUES
('NCC001', 'Công ty TNHH Nước Giải Khát Suntory PepsiCo', '02438551234', 'kinhdoanh@pepsico.vn', 'KCN Quang Minh, Mê Linh, Hà Nội', 'Nguyễn Văn Hùng', 1),
('NCC002', 'Công ty CP Sữa Việt Nam (Vinamilk)', '02437246019', 'cskh@vinamilk.com.vn', 'Tòa nhà Vinamilk, Đống Đa, Hà Nội', 'Trần Thị Mai', 1),
('NCC003', 'Công ty TNHH Thực Phẩm Orion Vina', '02435567890', 'sales.hn@orionworld.com', 'KCN Yên Phong, Bắc Ninh', 'Lê Minh Tuấn', 1),
('NCC004', 'Nhà phân phối Thực phẩm tươi sống Hà Thành', '0912888999', 'hathanhfood@gmail.com', 'Chợ đầu mối Minh Khai, Bắc Từ Liêm, Hà Nội', 'Phạm Thu Trang', 1);