# HỆ THỐNG QUẢN LÝ CỬA HÀNG TIỆN LỢI GS25

Báo cáo kết thúc môn **Lập trình .NET** — ứng dụng desktop C# WinForms (.NET 10) theo kiến trúc 3 lớp, CSDL MySQL.

## 1. Giới thiệu đề tài

Ứng dụng hỗ trợ vận hành một cửa hàng tiện lợi theo mô hình GS25:

- **Hệ thống & nhân sự:** đăng nhập, phân quyền Admin / Thu ngân, quản lý tài khoản và nhân viên.
- **Kho hàng:** danh mục sản phẩm, sản phẩm, nhà cung cấp, nhập hàng và tự động cập nhật tồn kho.
- **Bán hàng & báo cáo:** bán hàng tại quầy (POS), quản lý hóa đơn, mã giảm giá, thống kê doanh thu.

| Thành phần | Lựa chọn |
|---|---|
| Ngôn ngữ / Framework | C# WinForms (.NET 10, `net10.0-windows`) |
| CSDL | MySQL 8.0 (thư viện `MySql.Data`) |
| Kiến trúc | 3 lớp: DTO – DAL – BUS – GUI |
| Truy cập dữ liệu | ADO.NET, câu lệnh SQL có tham số, `MySqlTransaction` |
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

### Lê Minh Dũng — Hệ thống & Nhân sự

- **M1 – Đăng nhập & phân quyền:** bảng `TaiKhoan`, mật khẩu lưu dạng băm SHA-256, ẩn menu theo vai trò (Admin / Thu ngân), kiểm tra dữ liệu nhập bằng `ErrorProvider`.
- **M2 – Quản lý tài khoản:** thêm / sửa / khóa tài khoản, đổi mật khẩu, gán quyền.
- **M3 – Quản lý nhân viên:** bảng `NhanVien`, thêm / sửa / xóa, phân ca làm việc.
- **Việc chung:** màn hình chính `frmMain` (MDI + menu gọi các form).
- **Đầu ra:** `frmLogin`, `frmTaiKhoan`, `frmNhanVien`.

### Nguyễn Tự Tiến Đạt — Kho hàng

- **M4 – Danh mục sản phẩm:** bảng `DanhMucSanPham`, thêm / sửa / xóa.
- **M5 – Sản phẩm:** bảng `SanPham`, thêm / sửa / xóa, tìm kiếm / lọc, cảnh báo tồn thấp và sắp hết hạn.
- **M6 – Nhà cung cấp & Nhập hàng:** bảng `NhaCungCap`, `PhieuNhapHang`, `ChiTietPhieuNhap`; tự động cập nhật tồn kho trong transaction.
- **Đầu ra:** `frmDanhMuc`, `frmSanPham`, `frmNhaCungCap`, `frmPhieuNhap`.

### Hoàng Kim Sang — Bán hàng & Báo cáo

- **M7 – Bán hàng (POS):** bảng `HoaDonBanHang`, `ChiTietHoaDon`; giỏ hàng, tính tổng tiền, áp dụng mã giảm giá, trừ tồn kho trong transaction (rollback nếu thiếu hàng).
- **M8 – Quản lý hóa đơn:** tra cứu / lọc theo ngày, nhân viên; xem chi tiết; hủy hóa đơn.
- **M9 – Thống kê & báo cáo:** doanh thu, sản phẩm bán chạy, biểu đồ (Chart), xuất Excel / CSV.
- **Đầu ra:** `frmPOS` (file `frmPOS-HoaDon-BaoCao`, gộp 3 tab: Bán hàng, Hóa đơn, Thống kê báo cáo).

## 4. Các file từng người đã làm

Đường dẫn tính từ thư mục `LastTermC#/LastTermC#/`.

### Lê Minh Dũng

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/TaiKhoanDTO.cs` | Dữ liệu tài khoản (mã, tên đăng nhập, mật khẩu băm, vai trò, trạng thái) |
| DAL | `DAL/TaiKhoanDAL.cs` | Lấy tài khoản theo tên đăng nhập; tra cứu, thêm, sửa, xóa tài khoản; đổi mật khẩu |
| DTO | `DTO/NhanVienDTO.cs` | Dữ liệu nhân viên (họ tên, giới tính, ngày sinh, chức vụ, ca làm việc, trạng thái) |
| DAL | `DAL/NhanVienDAL.cs` | Tra cứu, thêm, sửa, xóa nhân viên; chặn xóa khi đã có tài khoản / chứng từ |
| BUS | `BUS/TaiKhoanBUS.cs` | Băm mật khẩu SHA-256, đăng nhập / đăng xuất; kiểm tra dữ liệu tài khoản; chặn tự khóa / tự xóa / tự hạ quyền; đổi mật khẩu |
| BUS | `BUS/NhanVienBUS.cs` | Kiểm tra dữ liệu nhân viên (họ tên, số điện thoại, đủ 16 tuổi, chức vụ, ca); không cho nghỉ việc người đang đăng nhập |
| GUI | `GUI/frmLogin.cs`, `frmLogin.Designer.cs`, `frmLogin.resx` | Form đăng nhập (`ErrorProvider`), điểm khởi động ứng dụng |
| GUI | `GUI/frmTaiKhoan.cs`, `frmTaiKhoan.Designer.cs`, `frmTaiKhoan.resx` | Quản lý tài khoản: thêm / sửa / xóa, tìm kiếm, gán vai trò và nhân viên, khóa / mở khóa, đặt lại mật khẩu (`DataGridView`, `BindingSource`, `ErrorProvider`) |
| GUI | `GUI/frmDoiMatKhau.cs`, `frmDoiMatKhau.Designer.cs`, `frmDoiMatKhau.resx` | Đổi mật khẩu của tài khoản đang đăng nhập |
| GUI | `GUI/frmNhanVien.cs`, `frmNhanVien.Designer.cs`, `frmNhanVien.resx` | Quản lý nhân viên: thêm / sửa / xóa, tìm kiếm, phân ca và lọc theo ca (`RadioButton`, `DateTimePicker`, `ComboBox`, `DataGridView`, `BindingSource`, `ErrorProvider`) |
| GUI | `GUI/frmMain.HeThong.cs` | Gắn logo GS25, menu Hệ Thống (Quản lý tài khoản, Đổi mật khẩu, Đăng xuất, Thoát), Nhân Sự, thanh trạng thái và phân quyền vào `frmMain` |
| Tài nguyên | `Resources/GS25_Logo.png` | Logo GS25 hiển thị ở góc trái thanh menu (nhúng vào file exe) |
| CSDL | `Database/ScriptDB_HeThong_NhanSu.sql` (ở thư mục gốc) | Bảng `NhanVien`, `TaiKhoan` và dữ liệu mẫu |
| Chung | `Program.cs` | Gọi `frmLogin.ChayUngDung()` để khởi động ứng dụng |
| Chung | `README.md` (ở thư mục gốc) | Tài liệu dự án |

### Nguyễn Tự Tiến Đạt

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/DanhMucSanPhamDTO.cs` | Dữ liệu danh mục sản phẩm (mã danh mục, tên danh mục, mô tả) |
| DTO | `DTO/SanPhamDTO.cs` | Dữ liệu sản phẩm (mã SP, mã vạch, tên SP, danh mục, đơn vị tính, giá nhập, giá bán, tồn kho, hạn sử dụng, trạng thái) |
| DTO | `DTO/NhaCungCapDTO.cs` | Dữ liệu nhà cung cấp (mã NCC, tên NCC, số điện thoại, email, địa chỉ, người liên hệ, trạng thái) |
| DTO | `DTO/PhieuNhapHangDTO.cs` | Dữ liệu phiếu nhập hàng (`PhieuNhapHangDTO`) và chi tiết phiếu nhập (`ChiTietPhieuNhapDTO`) |
| DAL | `DAL/DanhMucSanPhamDAL.cs` | Tra cứu, thêm, sửa, xóa danh mục sản phẩm; kiểm tra trùng tên và ràng buộc sản phẩm |
| DAL | `DAL/SanPhamDAL.cs` | Tra cứu, tìm kiếm / lọc theo danh mục, sinh mã tự động, kiểm tra trùng mã vạch, thêm / sửa / xóa sản phẩm |
| DAL | `DAL/NhaCungCapDAL.cs` | Tra cứu, tìm kiếm, sinh mã tự động, thêm / sửa / xóa nhà cung cấp |
| DAL | `DAL/PhieuNhapHangDAL.cs` | Tra cứu phiếu nhập và chi tiết phiếu nhập; lưu phiếu nhập dùng `MySqlTransaction` tự động cộng dồn `SoLuongTon` và cập nhật `GiaNhap` |
| BUS | `BUS/DanhMucSanPhamBUS.cs` | Kiểm tra dữ liệu danh mục sản phẩm trước khi lưu |
| BUS | `BUS/SanPhamBUS.cs` | Kiểm tra dữ liệu sản phẩm (giá bán $\ge$ giá nhập, tồn kho không âm, trùng mã vạch) |
| BUS | `BUS/NhaCungCapBUS.cs` | Kiểm tra dữ liệu nhà cung cấp (tên, định dạng số điện thoại, email) |
| BUS | `BUS/PhieuNhapHangBUS.cs` | Kiểm tra hợp lệ phiếu nhập (nhà cung cấp, nhân viên, danh sách mặt hàng, số lượng & đơn giá $> 0$) và tính tổng tiền |
| GUI | `GUI/frmDanhMuc.cs`, `frmDanhMuc.Designer.cs`, `frmDanhMuc.resx` | Quản lý danh mục sản phẩm: thêm / sửa / xóa, tìm kiếm (`DataGridView`, `BindingSource`, `ErrorProvider`) |
| GUI | `GUI/frmSanPham.cs`, `frmSanPham.Designer.cs`, `frmSanPham.resx` | Quản lý sản phẩm: thêm / sửa / xóa, tìm kiếm, lọc theo danh mục, tô màu cảnh báo hàng tồn thấp và sắp hết hạn |
| GUI | `GUI/frmNhaCungCap.cs`, `frmNhaCungCap.Designer.cs`, `frmNhaCungCap.resx` | Quản lý nhà cung cấp: thêm / sửa / xóa, tìm kiếm, quản lý trạng thái hợp tác |
| GUI | `GUI/frmPhieuNhap.cs`, `frmPhieuNhap.Designer.cs`, `frmPhieuNhap.resx` | Lập phiếu nhập hàng (giỏ hàng tạm, tự động tính tổng tiền, lưu cập nhật tồn kho) và tra cứu lịch sử phiếu nhập |
| GUI | `GUI/frmMain.KhoHang.cs` | Gắn menu Kho Hàng (Quản lý Danh mục, Sản phẩm, Nhà cung cấp, Nhập hàng) vào `frmMain` |
| CSDL | `Database/ScriptDB_KhoHang.sql` (ở thư mục gốc) | Tạo bảng và dữ liệu mẫu cho `DanhMucSanPham`, `SanPham`, `NhaCungCap`, `PhieuNhapHang`, `ChiTietPhieuNhap` (cùng các bảng POS liên quan) |

### Hoàng Kim Sang

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/HoaDonBanHangDTO.cs` | Dữ liệu hóa đơn bán hàng |
| DTO | `DTO/ChiTietHoaDonDTO.cs` | Dữ liệu chi tiết hóa đơn (thành tiền tính theo số lượng, đơn giá, giảm giá) |
| DTO | `DTO/MaGiamGiaDTO.cs`, `DTO/GiamGiaDTO.cs` | Dữ liệu mã giảm giá |
| DAL | `DAL/HoaDonBanHangDAL.cs` | Lập hóa đơn trong transaction (kiểm tra và trừ tồn kho, trừ lượt mã giảm giá), tra cứu hóa đơn và chi tiết, xóa / hủy hóa đơn (có thể hoàn tồn kho) |
| DAL | `DAL/BaoCaoDAL.cs` | Thống kê doanh thu theo ngày, top sản phẩm bán chạy |
| DAL | `DAL/MaGiamGiaDAL.cs` | Thêm / sửa / xóa / tra cứu mã giảm giá |
| BUS | `BUS/HoaDonBanHangBUS.cs` | Kiểm tra mã giảm giá, tính tổng tiền, tiền giảm, thành tiền |
| GUI | `GUI/frmPOS-HoaDon-BaoCao.cs`, `frmPOS-HoaDon-BaoCao.Designer.cs`, `frmPOS-HoaDon-BaoCao.resx` | Form `frmPOS` gồm 3 tab: Bán hàng (giỏ hàng, mã giảm giá, thanh toán), Hóa đơn (tra cứu, xem chi tiết, in, xóa / hủy), Thống kê báo cáo (doanh thu, top sản phẩm, xuất CSV / Excel) |
| GUI | `GUI/frmMain.cs`, `frmMain.Designer.cs` | Màn hình chính (MDI) và menu Bán Hàng |
| Chung | `LastTermC#.slnx`, `LastTermC#.csproj`, `App.config`, `.gitignore` | Khởi tạo solution, project và chuỗi kết nối |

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
│       └── GUI/
├── .gitignore
├── CLAUDE.md
└── README.md
```

| Thư mục | Vai trò |
|---|---|
| `DTO/` | Lớp dữ liệu thuần, mỗi bảng một class (`TaiKhoanDTO`, `HoaDonBanHangDTO`...) |
| `DAL/` | Truy cập MySQL: mở kết nối, chạy SQL có tham số, transaction |
| `BUS/` | Kiểm tra dữ liệu, xử lý nghiệp vụ rồi gọi xuống DAL |
| `GUI/` | Các form WinForms thiết kế bằng Toolbox |
| `Database/` | Script tạo bảng và dữ liệu mẫu, mỗi phần một file |

Mỗi thành viên viết code trong file riêng của mình. Phần Hệ thống & Nhân sự gắn vào màn hình chính qua `GUI/frmMain.HeThong.cs` (partial class), không sửa `frmMain.cs` / `frmMain.Designer.cs`.

## 6. Hướng dẫn cài đặt & chạy

1. **Cài đặt:** Visual Studio (có workload .NET Desktop, .NET 10 SDK) và MySQL Server 8.0 (kèm MySQL Workbench).
2. **Tạo CSDL:** mở MySQL Workbench, đăng nhập bằng tài khoản `root` của máy mình, chạy lần lượt các file trong thư mục `Database/`. Tất cả dùng chung CSDL `GS25`.
3. **Chuỗi kết nối:** không cần sửa gì. Script `ScriptDB_HeThong_NhanSu.sql` tạo sẵn user MySQL `gs25app` (mật khẩu `gs25app@123`, chỉ có quyền trên CSDL `GS25`), và `App.config` dùng đúng user này:
   ```xml
   <add name="GS25DB" connectionString="Server=localhost;Database=GS25;Uid=gs25app;Pwd=gs25app@123" providerName="MySql.Data.MySqlClient" />
   ```
   Không ghi mật khẩu `root` của mình vào `App.config`.
4. **Chạy:** mở `LastTermC#/LastTermC#.slnx` bằng Visual Studio, nhấn **F5** (NuGet `MySql.Data` được tải tự động).
   Hoặc dùng dòng lệnh trong thư mục `LastTermC#/`:
   ```
   dotnet run --project LastTermC#/LastTermC#.csproj
   ```

## 7. Tài khoản demo

| Tên đăng nhập | Mật khẩu | Vai trò | Ghi chú |
|---|---|---|---|
| `admin` | `admin123` | Admin | Dùng được tất cả chức năng |
| `thungan1` | `123456` | Thu ngân | Chỉ bán hàng: không thấy menu Tài khoản, Nhân sự, Kho Hàng; trong POS không xóa / hủy được hóa đơn và không có tab Thống kê |
| `thungan2` | `123456` | Thu ngân | Tài khoản đã khóa, không đăng nhập được |

## 8. Hình ảnh các chức năng chính

*(Bổ sung ảnh chụp màn hình khi hoàn thiện từng module.)*
