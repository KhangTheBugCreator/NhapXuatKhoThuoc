# Hướng dẫn chạy và sử dụng ứng dụng Quản lý kho thuốc phòng khám

Tài liệu này hướng dẫn cách cài đặt, khởi chạy và sử dụng ứng dụng WinForms **Quản lý Kho – Nhập – Bán thuốc Phòng khám** (`QuanLyKhoThuoc`). Thông tin kỹ thuật chi tiết của dự án xem thêm trong [context.md](context.md).

## 1. Giới thiệu

- **Mục đích:** quản lý thuốc, lô thuốc, nhà cung cấp, nhập kho, bán thuốc theo nguyên tắc **FEFO** (lô hết hạn gần nhất xuất trước) và thống kê doanh thu/lợi nhuận cho phòng khám.
- **Công nghệ:** C# WinForms (.NET Framework 4.8), kiến trúc 3 lớp DAL/BLL/GUI, CSDL SQL Server (ADO.NET), giao diện tiếng Việt.
- **Thành phần chính trong thư mục dự án `D:\webbe\LTUD`:**

| Thành phần | Mô tả |
|---|---|
| `database.sql` | Script tạo CSDL `QL_KhoThuocPhongKham` (9 bảng) kèm dữ liệu mẫu |
| `QuanLyKhoThuoc.sln`, `QuanLyKhoThuoc\` | Solution và project C# WinForms |
| `SuaLoiKetNoi.cmd` | Công cụ tự động sửa lỗi kết nối SQL Server |
| `QuanLyKhoThuoc\bin\Debug\net48\QuanLyKhoThuoc.exe` | Ứng dụng đã build sẵn (chạy được ngay nếu CSDL đã tạo) |
| `context.md`, `skill.md` | Tài liệu trạng thái dự án và quy chuẩn kỹ thuật |

## 2. Yêu cầu môi trường

1. **Windows** (Windows 10/11 hoặc Windows Server).
2. **.NET Framework 4.8 Runtime** (Windows 10/11 thường đã có sẵn).
3. **SQL Server Express** với tên instance `.\SQLEXPRESS`, dịch vụ `MSSQL$SQLEXPRESS` đang chạy, và tài khoản Windows hiện tại có quyền truy cập CSDL (kết nối kiểu `Integrated Security=True` → xác thực Windows).
4. **SQL Server Management Studio (SSMS)** hoặc công cụ `sqlcmd` để chạy script CSDL.
5. *(Tùy chọn, chỉ khi cần build lại từ mã nguồn)* **.NET SDK** (đã thử với 10.0.402) hoặc **Visual Studio** cài workload .NET desktop development.

> **Lưu ý:** Ứng dụng kết nối theo chuỗi cố định trong `QuanLyKhoThuoc\DAL\ThaotacCSDL.cs`:
> `Data Source=.\SQLEXPRESS;Database=QL_KhoThuocPhongKham;Integrated Security=True`
> Nếu SQL Server của bạn dùng tên instance khác, sửa chuỗi này rồi build lại (mục 8).

## 3. Cài đặt lần đầu (tạo CSDL)

1. Mở `database.sql` bằng SSMS và kết nối tới `.\SQLEXPRESS`.
2. Chạy toàn bộ script (nút **Execute** / F5). Script sẽ:
   - Xóa CSDL `QL_KhoThuocPhongKham` nếu đã tồn tại (**mất toàn bộ dữ liệu hiện có**) rồi tạo lại.
   - Tạo 9 bảng: `NhanVien`, `LoaiThuoc`, `Thuoc`, `LoThuoc`, `NhaCungCap`, `PhieuNhap`, `ChiTietPhieuNhap`, `HoaDon`, `ChiTietHoaDon` cùng khóa, ràng buộc, index.
   - Nạp **dữ liệu mẫu**: 2 tài khoản, 4 nhóm thuốc, 3 nhà cung cấp, 10 loại thuốc, 15 lô thuốc, 2 phiếu nhập, 2 hóa đơn.
3. Script kết thúc bằng các truy vấn đối chiếu. Kết quả mong đợi: các bảng đúng số dòng, tổng tiền/tồn kho **Khớp**, và tình trạng hạn dùng có **2 Đã hết hạn, 4 Sắp hết hạn, 9 Còn hạn**.

> **Cảnh báo:** không chạy lại `database.sql` trên CSDL thật đang có dữ liệu nghiệp vụ nếu không muốn xóa sạch dữ liệu. Ngày giờ trong dữ liệu mẫu tính tương đối theo `GETDATE()` tại thời điểm chạy, nên hãy chạy lại script khi muốn dữ liệu mẫu luôn "tươi".

## 4. Chạy ứng dụng

### Cách A — Chạy bản đã build sẵn (nhanh nhất)

Mở thư mục `D:\webbe\LTUD\QuanLyKhoThuoc\bin\Debug\net48` và chạy `QuanLyKhoThuoc.exe` (nhấp đôi chuột).

### Cách B — Build và chạy từ mã nguồn

Mở terminal tại thư mục dự án `D:\webbe\LTUD`:

```powershell
dotnet build QuanLyKhoThuoc.sln -c Debug
```

Build thành công sẽ sinh `QuanLyKhoThuoc\bin\Debug\net48\QuanLyKhoThuoc.exe`. Chạy file này để mở ứng dụng.

Hoặc mở `QuanLyKhoThuoc.sln` trong Visual Studio, chọn cấu hình **Debug**, đặt startup project là `QuanLyKhoThuoc` rồi nhấn **F5** (hoặc Ctrl+F5).

### Nếu ứng dụng không kết nối được SQL Server (lỗi error 26, 4060...)

1. Chạy `SuaLoiKetNoi.cmd` ở thư mục dự án (nhấp đôi, hoặc chuột phải → **Run as administrator** nếu cần). Công cụ này sẽ:
   - Khởi động dịch vụ `MSSQL$SQLEXPRESS` nếu đang tắt.
   - Đặt mức integrity **Medium** cho thư mục dự án và thư mục `bin`/`obj` (nếu thư mục bị gán mức **Low**, file `.exe` sẽ chạy ở Low integrity và Windows chặn kết nối SQL Server → lỗi `error: 26`).
   - Kiểm tra kết nối tới CSDL `QL_KhoThuocPhongKham` bằng `sqlcmd` và báo kết quả.
2. Chạy lại `QuanLyKhoThuoc.exe` và đăng nhập.

> Nếu sau này môi trường/sandbox đặt lại workspace về mức Low, hãy chạy lại `SuaLoiKetNoi.cmd` trước khi mở ứng dụng.

## 5. Đăng nhập

1. Ứng dụng mở form **ĐĂNG NHẬP HỆ THỐNG**.
2. Nhập tên đăng nhập và mật khẩu, nhấn **Đăng nhập** (hoặc Enter). Nhấn **Thoát** để đóng ứng dụng.
3. Tài khoản demo (hiển thị ngay trên form):

| Tên đăng nhập | Mật khẩu | Vai trò | Menu được dùng |
|---|---|---|---|
| `admin` | `123456` | Quản lý kho | Cả 7 menu: Thuốc, Lô thuốc, Nhà cung cấp, Nhập thuốc, Lịch sử nhập, Bán thuốc, Thống kê |
| `duocsi` | `123456` | Dược sĩ bán thuốc | Chỉ **Bán thuốc** và **Thống kê** |

- Sai tài khoản/mật khẩu: hiện thông báo lỗi và xóa ô mật khẩu.
- Các menu không được phép sẽ bị **khóa (mờ)** theo vai trò.
- Phân quyền chỉ áp ở mức menu; muốn đổi thì sửa hàm `NhanVien.coQuyen` trong `BLL\NhanVien.cs` (không cần sửa form).

## 6. Màn hình chính và các chức năng

Sau khi đăng nhập, cửa sổ chính gồm:

- **Cột menu bên trái** (7 nút): Thuốc, Lô thuốc, Nhà cung cấp, Nhập thuốc, Lịch sử nhập, Bán thuốc, Thống kê.
- **Vùng nội dung bên phải**: form chức năng được nhúng vào đây.
- **Góc dưới trái**: hiển thị tên nhân viên và vai trò đang đăng nhập.

### 6.1. Thuốc

- Thêm/sửa/xóa thuốc bằng các nút trong khung **Thông tin**: nhập `Mã thuốc`, `Tên thuốc`, `Hoạt chất`, chọn nhóm thuốc, đơn vị tính, chế độ bảo hiểm, `Giá bán` rồi nhấn **Thêm** / **Sửa** / **Xóa** / **Làm mới**.
- **Tìm kiếm** theo tên/hoạt chất, lọc theo nhóm thuốc và chế độ BHYT (Tất cả / Bảo hiểm y tế / Dịch vụ / Cả hai).
- Chọn một dòng trong danh sách để đổ dữ liệu lên khung nhập; mã thuốc bị khóa khi sửa.
- Khi xóa thuốc đã có lô/phiếu nhập, ứng dụng báo lỗi ràng buộc thân thiện.

### 6.2. Lô thuốc

- Danh sách lô thuốc và trạng thái hạn sử dụng, có tô màu:
  - **MistyRose (hồng nhạt)** = Đã hết hạn.
  - **LightYellow (vàng nhạt)** = Sắp hết hạn (≤ 30 ngày).
- Nút lọc: **Tất cả lô**, **Sắp hết hạn ≤ 30 ngày**, **Đã hết hạn**; ô tìm kiếm theo tên thuốc.
- Nút **Xuất hủy**: đặt tồn kho = 0 cho toàn bộ lô đã hết hạn (có hộp xác nhận).

### 6.3. Nhà cung cấp

- Thêm/sửa/xóa mềm nhà cung cấp: nhập `Mã NCC`, `Tên NCC`, `Điện thoại`, `Địa chỉ` rồi **Thêm** / **Sửa** / **Xóa** / **Làm mới**; tìm kiếm theo mã/tên/điện thoại/địa chỉ.
- **Xóa mềm:** NCC bị ẩn khỏi danh sách và hộp chọn nhưng lịch sử phiếu nhập vẫn giữ nguyên. Nếu NCC đã có phiếu nhập, ứng dụng cảnh báo trước khi xóa.
- **Khôi phục:** thêm lại NCC với đúng mã đã xóa mềm — ứng dụng tự khôi phục. Nếu mã đang hoạt động, ứng dụng báo trùng mã.

### 6.4. Nhập thuốc

- Phần đầu phiếu: mã phiếu tự sinh (`PNxxx`), tên nhân viên đang đăng nhập, ngày nhập, chọn nhà cung cấp (chỉ NCC đang hoạt động), ghi chú.
- Khung **Thêm dòng**: chọn thuốc, nhập `Số lô`, chọn `Hạn sử dụng`, số lượng, `Giá nhập`, nhấn **Thêm vào phiếu**. Dòng vừa thêm hiện trên lưới, tổng tiền tự cộng dồn; nút **Xóa dòng** để bỏ dòng đang chọn.
- Không cho thêm trùng khóa `(Thuốc, Số lô, Hạn sử dụng)` trong cùng phiếu.
- Nhấn **Hoàn tất nhập kho** để lưu phiếu (dùng transaction):
  - Lô đã tồn tại (cùng thuốc + số lô + hạn dùng) → **cộng tồn kho**, giữ nguyên giá nhập của lô cũ.
  - Lô mới → tự cấp mã lô (`Lxxx`).
- Sau khi lưu thành công, giỏ tạm được xóa và mã phiếu được cấp mới.

### 6.5. Lịch sử nhập

- Lọc theo **Từ ngày – Đến ngày** (mặc định từ đầu tháng trước đến hôm nay) rồi nhấn **Lọc** / **Làm mới**.
- Lưới trên: danh sách phiếu nhập (tên NCC là **tên lúc lập phiếu**, không đổi khi NCC đổi tên/xóa mềm).
- Nhấp một phiếu → lưới dưới hiển thị chi tiết thuốc đã nhập kèm giá nhập lịch sử.

### 6.6. Bán thuốc (POS)

- **Bên trái:** tìm thuốc theo tên/hoạt chất, lọc chế độ (Tất cả / Bảo hiểm y tế / Dịch vụ; lọc BHYT hoặc Dịch vụ sẽ bao gồm cả thuốc "Cả hai"). Danh sách chỉ hiện thuốc còn tồn và chưa hết hạn. Chọn thuốc, nhập **Số lượng mua**, nhấn **Thêm vào giỏ**.
- **Giỏ hàng bên phải:** hệ thống tự phân bổ lô theo **FEFO** (hạn dùng gần nhất xuất trước), có thể tách nhiều lô cho một thuốc. Thêm cùng một thuốc nhiều lần sẽ tính lại phân bổ lô theo tổng số lượng.
- Chọn phương thức thanh toán (**Tiền mặt** / **Chuyển khoản**), kiểm tra **Tổng tiền** (màu đỏ), nhấn **Thanh toán & Xuất hóa đơn** để lưu hóa đơn và trừ tồn kho trong một transaction. Nút **Xóa dòng** để bỏ dòng đang chọn trong giỏ.
- Hệ thống chặn bán lô đã hết hạn, vượt quá tồn kho hoặc sai phương thức thanh toán.
- **Không có chức năng in** hóa đơn — dữ liệu chỉ hiển thị trên lưới/nhãn.

### 6.7. Thống kê

Gồm 2 tab:

1. **Lịch sử đơn hàng:** lọc theo khoảng ngày, xem danh sách hóa đơn (lưới trên); nhấp một hóa đơn để xem chi tiết thuốc đã bán (lưới dưới).
2. **Thống kê doanh thu:** chọn **Từ ngày – Đến ngày** rồi nhấn **Thống kê**; xem 3 số liệu lớn: **Tổng số hóa đơn**, **Tổng doanh thu bán hàng**, **Tổng lợi nhuận ước tính**, và bảng chi tiết theo ngày.
- Không có chức năng in báo cáo.

## 7. Dữ liệu mẫu và gợi ý kiểm thử

- **Tài khoản:** `admin` / `123456`, `duocsi` / `123456`.
- **Danh mục:** 4 nhóm thuốc, 3 nhà cung cấp, 10 thuốc (mã `T001`–`T010`), 15 lô (`L001`–`L015`).
- **Phiếu nhập:** `PN001` (2.054.000đ, 8 dòng), `PN002` (7.355.000đ, 7 dòng).
- **Hóa đơn:** `HD001` (180.000đ, Tiền mặt), `HD002` (240.000đ, Chuyển khoản); doanh thu mẫu 420.000đ, lợi nhuận gộp ước tính 136.000đ.
- **Lô quá hạn còn tồn:** `L001` (AMX01) và `L007` (PAR01) — dùng thử nút **Xuất hủy** ở màn Lô thuốc.
- **Lô sắp hết hạn ≤ 30 ngày:** `L002`, `L004`, `L008`, `L011`.
- **Thử FEFO tách lô:** ở màn Bán thuốc bán `T001` với số lượng **> 60** (lô `L002` chỉ còn 60) → hệ thống tự xuất tiếp lô `L003`.
- **Thử lọc "Cả hai":** chọn chế độ Bảo hiểm y tế hoặc Dịch vụ ở màn Bán thuốc/Thuốc, các thuốc chế độ "Cả hai" (`T002`, `T005`, `T007`, `T010`) vẫn hiện.

> Nên thử các thao tác ghi (thêm/sửa/xóa, nhập kho, thanh toán) trên bản sao CSDL hoặc sau khi sao lưu, vì các thao tác này ghi trực tiếp vào CSDL thật.

## 8. Cấu hình và khắc phục sự cố

### 8.1. Đổi chuỗi kết nối

Mở `QuanLyKhoThuoc\DAL\ThaotacCSDL.cs`, sửa dòng:

```csharp
string strCnn = "Data Source=.\\SQLEXPRESS;Database=QL_KhoThuocPhongKham;Integrated Security=True";
```

- Đổi `.\SQLEXPRESS` thành tên instance SQL Server của bạn nếu khác.
- Sau khi sửa, build lại (`dotnet build QuanLyKhoThuoc.sln -c Debug`) rồi chạy lại.

### 8.2. Các lỗi thường gặp

| Hiện tượng / lỗi | Nguyên nhân thường gặp | Cách xử lý |
|---|---|---|
| `error: 26 - Error Locating Server/Instance Specified` hoặc không kết nối được SQL | Dịch vụ `MSSQL$SQLEXPRESS` chưa chạy; hoặc thư mục dự án bị gán integrity **Low** khiến `.exe` chạy ở Low integrity và bị chặn kết nối | Chạy `SuaLoiKetNoi.cmd` (chuột phải → Run as administrator nếu cần), sau đó chạy lại ứng dụng |
| Lỗi 4060 / "Cannot open database" | Chưa chạy `database.sql` hoặc sai tên CSDL | Chạy `database.sql` trong SSMS; kiểm tra tên `QL_KhoThuocPhongKham` |
| Lỗi 18456 / "Login failed" | Tài khoản Windows hiện tại không có quyền truy cập SQL Server | Cấp quyền cho tài khoản Windows trên SQL Server hoặc chạy SSMS bằng tài khoản có quyền |
| Build lỗi thiếu .NET Framework 4.8 | Máy chưa cài .NET Framework 4.8 hoặc .NET SDK | Cài .NET Framework 4.8 Developer Pack / .NET SDK |
| Menu bị khóa | Đăng nhập bằng `duocsi` (chỉ được Bán thuốc, Thống kê) | Đăng nhập lại bằng `admin` nếu cần các chức năng kho |
| Không thấy dữ liệu mẫu trong Lịch sử nhập / Thống kê | Bộ lọc ngày mặc định không bao phủ ngày của dữ liệu | Mở rộng khoảng **Từ ngày – Đến ngày** rồi nhấn **Lọc** |

### 8.3. Ghi chú bảo mật

- Mật khẩu đang lưu dạng văn bản thô (không băm) trong bảng `NhanVien` — chỉ phù hợp cho đồ án/demo, **không dùng cho môi trường thật**.
- Chuỗi kết nối dùng xác thực Windows (`Integrated Security=True`), không chứa mật khẩu SQL.

## 9. Thao tác nhanh (tóm tắt)

1. Chạy `database.sql` trong SSMS (nếu chưa có CSDL).
2. Chạy `QuanLyKhoThuoc\bin\Debug\net48\QuanLyKhoThuoc.exe` (hoặc build rồi chạy; hoặc F5 trong Visual Studio).
3. Nếu lỗi kết nối → chạy `SuaLoiKetNoi.cmd` rồi thử lại.
4. Đăng nhập `admin` / `123456` (hoặc `duocsi` / `123456`).
5. Dùng các menu bên trái để quản lý thuốc, lô, nhà cung cấp, nhập kho, bán thuốc và xem thống kê.
