# HỆ THỐNG QUẢN LÝ CỬA HÀNG TIỆN LỢI GS25

Báo cáo kết thúc môn **Lập trình .NET**: ứng dụng desktop C# WinForms (.NET 10), kiến trúc 3 lớp, cơ sở dữ liệu MySQL.

## 1. Giới thiệu đề tài

Ứng dụng hỗ trợ vận hành một cửa hàng tiện lợi theo mô hình GS25, gồm 3 phần:

- **Hệ thống & Nhân sự:** đăng nhập, phân quyền Admin / Thu ngân, quản lý tài khoản và nhân viên.
- **Kho hàng:** danh mục, sản phẩm, nhà cung cấp, nhập hàng và tự động cộng tồn kho.
- **Bán hàng & Báo cáo:** bán hàng tại quầy (POS), mã giảm giá, quản lý hóa đơn, thống kê doanh thu.

| Thành phần | Lựa chọn |
|---|---|
| Ngôn ngữ / Framework | C# WinForms (.NET 10, `net10.0-windows`) |
| CSDL | MySQL 8.0 (thư viện `MySql.Data`) |
| Kiến trúc | 3 lớp: GUI → BUS → DAL, dữ liệu truyền qua DTO |
| Truy cập dữ liệu | ADO.NET, câu lệnh SQL có tham số, `MySqlTransaction` |
| Giao diện | Thiết kế bằng Toolbox, màu sắc theo trang [gs25.com.vn](https://gs25.com.vn/vi/store) |
| IDE | Visual Studio |

## 2. Thành viên nhóm

- **Lớp:** D19QTANM1
- **Môn:** Lập trình .NET

| STT | Họ và tên | Mã sinh viên | Phụ trách |
|---|---|---|---|
| 1 | Lê Minh Dũng | 24810320213 | Hệ thống & Nhân sự |
| 2 | Nguyễn Tự Tiến Đạt | 24810320260 | Kho hàng |
| 3 | Hoàng Kim Sang | 24810320037 | Bán hàng & Báo cáo |

## 3. Phân công công việc

### Lê Minh Dũng: Hệ thống & Nhân sự

- **M1 – Đăng nhập & phân quyền:** bảng `TaiKhoan`, mật khẩu băm SHA-256, ẩn menu theo vai trò, kiểm tra dữ liệu nhập bằng `ErrorProvider`.
- **M2 – Quản lý tài khoản:** thêm / sửa / xóa, khóa / mở khóa, gán vai trò và nhân viên, đổi mật khẩu.
- **M3 – Quản lý nhân viên:** bảng `NhanVien`, thêm / sửa / xóa, tìm kiếm, phân ca làm việc.
- **Việc chung:** menu Hệ Thống, Nhân Sự và thanh trạng thái trên màn hình chính; giao diện chung của ứng dụng.
- **Đầu ra:** `frmLogin`, `frmTaiKhoan`, `frmDoiMatKhau`, `frmNhanVien`.

### Nguyễn Tự Tiến Đạt: Kho hàng

- **M4 – Danh mục sản phẩm:** bảng `DanhMucSanPham`, thêm / sửa / xóa, tìm kiếm.
- **M5 – Sản phẩm:** bảng `SanPham`, thêm / sửa / xóa, tìm kiếm, lọc theo danh mục.
- **M6 – Nhà cung cấp & Nhập hàng:** bảng `NhaCungCap`, `PhieuNhapHang`, `ChiTietPhieuNhap`; lưu phiếu nhập và cộng tồn kho trong cùng một transaction; người lập phiếu tự lấy theo tài khoản đang đăng nhập.
- **Xử lý lỗi:** mất kết nối CSDL thì báo lỗi bằng tiếng Việt, không làm dừng chương trình; có kết nối lại thì bấm Làm mới để nạp lại dữ liệu.
- **Đầu ra:** `frmDanhMuc`, `frmSanPham`, `frmNhaCungCap`, `frmPhieuNhap`.

### Hoàng Kim Sang: Bán hàng & Báo cáo

- **M7 – Bán hàng (POS):** bảng `HoaDonBanHang`, `ChiTietHoaDon`, `MaGiamGia`; giỏ hàng, mã giảm giá (xem mục 8), 3 phương thức thanh toán, trừ tồn kho trong transaction (rollback nếu thiếu hàng), hiển thị tổng thanh toán ngay dưới giỏ hàng.
- **Bàn phím số trên màn hình POS:** bấm vào ô tìm kiếm hoặc ô số điện thoại thì số được nhập vào ô đó; chọn một dòng trong giỏ hàng thì số được nhập vào số lượng của dòng đó (không vượt tồn kho); nút ⌫ xóa chữ số cuối, nút C đưa số lượng về 0.
- **M8 – Quản lý hóa đơn:** tra cứu theo mã hóa đơn, số điện thoại hoặc mã nhân viên; xem chi tiết, in, xóa hoặc hoàn hàng; chỉ Admin được xóa hóa đơn; mở nhanh từ menu Quản Lý Hoá Đơn.
- **M9 – Thống kê & báo cáo:** doanh thu theo khoảng ngày, sản phẩm bán chạy, xuất Excel / CSV; chỉ Admin được xem; mở nhanh từ menu Bán Hàng → Thống kê - Báo cáo (menu này ẩn với Thu ngân).
- **Việc chung:** khởi tạo solution, màn hình chính `frmMain` (MDI) và menu Bán Hàng.
- **Đầu ra:** `frmPOS`, gồm 3 tab: Bán hàng, Hóa đơn, Thống kê - Báo cáo.

## 4. Các file từng người đã làm

Đường dẫn tính từ thư mục `LastTermC#/LastTermC#/`. Mỗi form gồm 3 file: `.cs`, `.Designer.cs` và `.resx`.

### Lê Minh Dũng

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/TaiKhoanDTO.cs` | Dữ liệu tài khoản (mã, tên đăng nhập, mật khẩu băm, vai trò, trạng thái) |
| DTO | `DTO/NhanVienDTO.cs` | Dữ liệu nhân viên (họ tên, giới tính, ngày sinh, chức vụ, ca làm việc, trạng thái) |
| DAL | `DAL/TaiKhoanDAL.cs` | Lấy tài khoản theo tên đăng nhập; tra cứu, thêm, sửa, xóa; đổi mật khẩu |
| DAL | `DAL/NhanVienDAL.cs` | Tra cứu, thêm, sửa, xóa nhân viên; chặn xóa khi nhân viên đã có tài khoản |
| BUS | `BUS/TaiKhoanBUS.cs` | Băm mật khẩu SHA-256, đăng nhập / đăng xuất, kiểm tra dữ liệu, đổi mật khẩu; chặn tự khóa / tự xóa / tự hạ quyền |
| BUS | `BUS/NhanVienBUS.cs` | Kiểm tra dữ liệu nhân viên (họ tên, số điện thoại, đủ 16 tuổi, chức vụ, ca); không cho nghỉ việc người đang đăng nhập |
| GUI | `GUI/frmLogin` | Form đăng nhập, điểm khởi động ứng dụng |
| GUI | `GUI/frmTaiKhoan` | Quản lý tài khoản: thêm / sửa / xóa, tìm kiếm, gán vai trò và nhân viên, khóa / mở khóa, đặt lại mật khẩu |
| GUI | `GUI/frmDoiMatKhau` | Đổi mật khẩu của tài khoản đang đăng nhập |
| GUI | `GUI/frmNhanVien` | Quản lý nhân viên: thêm / sửa / xóa, tìm kiếm, phân ca và lọc theo ca |
| GUI | `GUI/frmMain.HeThong.cs` | Gắn logo, menu Hệ Thống, menu Nhân Sự, thanh trạng thái và phân quyền vào `frmMain` |
| GUI | `GUI/GiaoDien.cs` | Giao diện dùng chung cho mọi form: bảng màu GS25, cách vẽ nút, bảng, tab và menu |
| Tài nguyên | `Resources/GS25_Logo.png` | Logo GS25 (nhúng vào file exe) |
| CSDL | `Database/ScriptDB_HeThong_NhanSu.sql` (ở thư mục gốc) | Bảng `NhanVien`, `TaiKhoan`, dữ liệu mẫu và user MySQL `gs25app` |
| Chung | `Program.cs` | Gọi `frmLogin.ChayUngDung()` để khởi động ứng dụng |

### Nguyễn Tự Tiến Đạt

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/DanhMucSanPhamDTO.cs` | Dữ liệu danh mục (mã, tên, mô tả) |
| DTO | `DTO/SanPhamDTO.cs` | Dữ liệu sản phẩm (mã SP, mã vạch, tên, danh mục, đơn vị tính, giá nhập, giá bán, tồn kho, hạn sử dụng, trạng thái) |
| DTO | `DTO/NhaCungCapDTO.cs` | Dữ liệu nhà cung cấp (mã, tên, số điện thoại, email, địa chỉ, người liên hệ, trạng thái) |
| DTO | `DTO/PhieuNhapHangDTO.cs` | Dữ liệu phiếu nhập và chi tiết phiếu nhập |
| DAL | `DAL/DanhMucSanPhamDAL.cs` | Tra cứu, thêm, sửa, xóa danh mục; kiểm tra trùng tên và ràng buộc với sản phẩm |
| DAL | `DAL/SanPhamDAL.cs` | Tra cứu, tìm kiếm / lọc theo danh mục, sinh mã tự động, kiểm tra trùng mã vạch, thêm / sửa / xóa |
| DAL | `DAL/NhaCungCapDAL.cs` | Tra cứu, tìm kiếm, sinh mã tự động, thêm / sửa / xóa nhà cung cấp |
| DAL | `DAL/PhieuNhapHangDAL.cs` | Tra cứu phiếu nhập; lưu phiếu trong `MySqlTransaction`, cộng `SoLuongTon` và cập nhật `GiaNhap` |
| BUS | `BUS/DanhMucSanPhamBUS.cs` | Kiểm tra dữ liệu danh mục trước khi lưu; báo lỗi CSDL |
| BUS | `BUS/SanPhamBUS.cs` | Kiểm tra dữ liệu sản phẩm (giá bán ≥ giá nhập, tồn kho không âm, không trùng mã vạch); báo lỗi CSDL, chặn xóa sản phẩm đã có hóa đơn / phiếu nhập |
| BUS | `BUS/NhaCungCapBUS.cs` | Kiểm tra dữ liệu nhà cung cấp (tên, số điện thoại, email); báo lỗi CSDL, chặn xóa nhà cung cấp đã có phiếu nhập |
| BUS | `BUS/PhieuNhapHangBUS.cs` | Kiểm tra phiếu nhập (nhà cung cấp, nhân viên, danh sách hàng, số lượng và đơn giá > 0), tính tổng tiền; báo lỗi CSDL |
| GUI | `GUI/frmDanhMuc` | Quản lý danh mục: thêm / sửa / xóa, tìm kiếm |
| GUI | `GUI/frmSanPham` | Quản lý sản phẩm: thêm / sửa / xóa, tìm kiếm, lọc theo danh mục; Làm mới nạp lại cả danh mục |
| GUI | `GUI/frmNhaCungCap` | Quản lý nhà cung cấp: thêm / sửa / xóa, tìm kiếm, trạng thái hợp tác |
| GUI | `GUI/frmPhieuNhap` | Lập phiếu nhập hàng (tự điền mã nhân viên đang đăng nhập), tra cứu lịch sử phiếu nhập; Làm mới nạp lại nhà cung cấp, sản phẩm và lịch sử |
| GUI | `GUI/frmMain.KhoHang.cs` | Gắn menu Kho Hàng vào `frmMain` |
| CSDL | `Database/ScriptDB_KhoHang.sql` (ở thư mục gốc) | Các bảng kho hàng và bán hàng, kèm dữ liệu mẫu |

### Hoàng Kim Sang

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/HoaDonBanHangDTO.cs` | Dữ liệu hóa đơn bán hàng |
| DTO | `DTO/ChiTietHoaDonDTO.cs` | Dữ liệu chi tiết hóa đơn (thành tiền tính theo số lượng, đơn giá, giảm giá) |
| DTO | `DTO/MaGiamGiaDTO.cs`, `DTO/GiamGiaDTO.cs` | Dữ liệu mã giảm giá |
| DAL | `DAL/HoaDonBanHangDAL.cs` | Lập hóa đơn trong transaction (trừ tồn kho và lượt mã giảm giá); tra cứu; xóa hóa đơn, có thể hoàn tồn kho và trả lại lượt mã giảm giá |
| DAL | `DAL/MaGiamGiaDAL.cs` | Tra cứu, thêm, sửa, xóa mã giảm giá |
| DAL | `DAL/BaoCaoDAL.cs` | Thống kê doanh thu theo ngày, sản phẩm bán chạy |
| BUS | `BUS/HoaDonBanHangBUS.cs` | Kiểm tra hóa đơn và mã giảm giá; tính tổng tiền, tiền giảm, thành tiền |
| GUI | `GUI/frmPOS-HoaDon-BaoCao` | Form `frmPOS` gồm 3 tab: Bán hàng, Hóa đơn, Thống kê - Báo cáo; phân quyền Admin / Thu ngân trong form |
| GUI | `GUI/frmMain.cs`, `frmMain.Designer.cs` | Màn hình chính (MDI), menu Bán Hàng: POS, Quản Lý Hoá Đơn (mở thẳng tab Hóa đơn) và Thống kê - Báo cáo (mở thẳng tab Thống kê, chỉ Admin) |
| CSDL | `Database/ScriptDB_KhoHang.sql` (phần bán hàng) | Bảng `HoaDonBanHang`, `ChiTietHoaDon`, `MaGiamGia` và 5 mã giảm giá mẫu |
| Chung | `LastTermC#.slnx`, `LastTermC#.csproj`, `App.config`, `.gitignore` | Khởi tạo solution, project và cấu hình |

## 5. Cấu trúc thư mục dự án

```
GS25-Management/
├── Database/
│   ├── ScriptDB_HeThong_NhanSu.sql
│   └── ScriptDB_KhoHang.sql
├── LastTermC#/
│   ├── LastTermC#.slnx
│   └── LastTermC#/
│       ├── LastTermC#.csproj
│       ├── App.config
│       ├── Program.cs
│       ├── DTO/
│       ├── DAL/
│       ├── BUS/
│       ├── GUI/
│       └── Resources/
├── .gitignore
└── README.md
```

| Thư mục | Vai trò |
|---|---|
| `DTO/` | Lớp dữ liệu thuần (`TaiKhoanDTO`, `HoaDonBanHangDTO`...) |
| `DAL/` | Truy cập MySQL: mở kết nối, chạy SQL có tham số, transaction |
| `BUS/` | Kiểm tra dữ liệu, xử lý nghiệp vụ rồi gọi xuống DAL |
| `GUI/` | Các form WinForms và giao diện dùng chung |
| `Resources/` | Hình ảnh nhúng vào ứng dụng |
| `Database/` | Script tạo bảng và dữ liệu mẫu |

Màn hình chính `frmMain` là partial class chia thành 3 file để mỗi thành viên gắn menu của mình mà không xung đột: `frmMain.cs` (Sang), `frmMain.HeThong.cs` (Dũng) và `frmMain.KhoHang.cs` (Đạt).

## 6. Hướng dẫn cài đặt & chạy

### Cài lần đầu

1. **Cài phần mềm:** Visual Studio (workload .NET Desktop, .NET 10 SDK) và MySQL Server 8.0 kèm MySQL Workbench.
2. **Tạo CSDL:** mở MySQL Workbench, đăng nhập bằng tài khoản `root` của máy mình rồi chạy cả 2 file trong thư mục `Database/`.
3. **Chạy:** mở `LastTermC#/LastTermC#.slnx` bằng Visual Studio, nhấn **F5**. Thư viện `MySql.Data` được tải tự động.

   Hoặc dùng dòng lệnh từ thư mục gốc của dự án:
   ```
   dotnet run --project "LastTermC#/LastTermC#/LastTermC#.csproj"
   ```

Không cần sửa `App.config`. Ứng dụng kết nối bằng user MySQL `gs25app`, do `ScriptDB_HeThong_NhanSu.sql` tạo sẵn và chỉ có quyền trên CSDL `GS25`. Không ghi mật khẩu `root` của mình vào `App.config`.

### Đã có CSDL `GS25` từ trước

> **Cảnh báo:** chạy lại cả file script sẽ **xóa dữ liệu đang có** rồi tạo lại dữ liệu mẫu.

Nếu muốn giữ dữ liệu, chỉ chạy 2 lệnh sau bằng tài khoản `root`:

```sql
CREATE USER IF NOT EXISTS 'gs25app'@'localhost' IDENTIFIED BY 'gs25app@123';
GRANT ALL PRIVILEGES ON GS25.* TO 'gs25app'@'localhost';
```

## 7. Tài khoản demo

| Tên đăng nhập | Mật khẩu | Vai trò | Quyền |
|---|---|---|---|
| `admin` | `admin123` | Admin | Dùng được tất cả chức năng |
| `thungan1` | `123456` | Thu ngân | Chỉ bán hàng và tra cứu hóa đơn; không xóa được hóa đơn, không xem được thống kê, kho hàng, nhân sự và tài khoản |
| `thungan2` | `123456` | Thu ngân | Tài khoản đã khóa, dùng để thử thông báo khi đăng nhập |

## 8. Mã giảm giá demo

Trên tab Bán hàng, gõ một mã trong bảng dưới vào ô mã giảm giá rồi bấm nút **Nhập Mã Giảm Giá**. Dữ liệu có sẵn trong `ScriptDB_KhoHang.sql`.

| Mã | Tên | Loại | Giảm | Đơn tối thiểu | Giảm tối đa | Số lượt |
|---|---|---|---|---|---|---|
| `GS25SALE10` | Giảm 10% | Phần trăm | 10% | 50.000đ | 30.000đ | 100 |
| `GS25SALE20` | Giảm 20% | Phần trăm | 20% | 100.000đ | 50.000đ | 50 |
| `GS25GIAM15K` | Giảm 15.000đ | Số tiền | 15.000đ | 50.000đ | 15.000đ | 100 |
| `GS25GIAM30K` | Giảm 30.000đ | Số tiền | 30.000đ | 150.000đ | 30.000đ | 50 |
| `NEWCUSTOMER` | Ưu đãi khách hàng mới | Phần trăm | 15% | 80.000đ | 25.000đ | 200 |

Hiệu lực từ 01/01/2026 đến 31/12/2027, tất cả đang hoạt động. Mỗi hóa đơn thanh toán thành công trừ 1 lượt của mã đã dùng; xóa hóa đơn thì lượt đó được trả lại.
