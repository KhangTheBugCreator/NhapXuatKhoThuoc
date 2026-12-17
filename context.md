# Context — Quản lý Kho - Nhập - Bán thuốc Phòng khám

> Tài liệu bàn giao trạng thái dự án. Khi bắt đầu phiên mới: đọc [skill.md](skill.md) (quy chuẩn đầy đủ) trước, sau đó đọc file này. Không tự chuyển giai đoạn khi chưa có xác nhận của anh/chị.

| Mục | Giá trị |
|---|---|
| Cập nhật lần cuối | 2026-12-17 (Giai đoạn 5 hoàn tất code — chờ nghiệm thu) |
| Thư mục dự án | `D:\webbe\LTUD` |
| Trạng thái | **Giai đoạn 5/5 hoàn tất code** (chờ nghiệm thu) — đã tạo 5 form GĐ5 `frmNhaCungCap`, `frmNhapThuoc`, `frmLichSuNhap`, `frmBanThuoc`, `frmThongKe` (kèm `.Designer.cs`), thay 5 placeholder trong `frmMain`, giữ nguyên `.csproj` SDK-style (tự gom file `.cs` mới); build **0 lỗi/0 cảnh báo**; harness UI + ghi trên DB test **152/152 PASS** (FEFO tách lô, lọc `Cả hai`, xóa mềm/khôi phục NCC, nhập kho, thanh toán, thống kê, phân quyền menu); 2 lần giao subagent đều lỗi `TRANSPORT`, lead trực tiếp hoàn thiện; DB thật không bị ghi (3 NCC, 2 phiếu nhập, 2 hóa đơn, 15 lô, 10 thuốc) |
| Giai đoạn tiếp theo | Chờ anh/chị nghiệm thu Giai đoạn 5 và tổng kết dự án (không tự chuyển) |
| Tài liệu chuẩn | [skill.md](skill.md) — 391 dòng, không được sửa |
| CSDL | `database.sql` đã chạy thành công trên SSMS; Giai đoạn 4 bổ sung `NhaCungCap.Deleted` và snapshot `PhieuNhap.TenNCC` vào script + đã chạy `ALTER TABLE`/backfill trên DB thật. DB `QL_KhoThuocPhongKham` nằm trên `.\SQLEXPRESS`; dữ liệu mẫu còn nguyên (2 phiếu nhập, 2 hóa đơn, 15 lô, 3 NCC, tất cả `Deleted=0`; PN001/PN002 có `TenNCC` snapshot). Nhãn integrity của workspace/bin hiện là **Medium** (xem 5.6) |
| Sản phẩm hiện có | [database.sql](database.sql), [QuanLyKhoThuoc.sln](QuanLyKhoThuoc.sln), [SuaLoiKetNoi.cmd](SuaLoiKetNoi.cmd), project `QuanLyKhoThuoc\` (DAL + 7 BLL + 9 form GUI, `Program.cs`), `context.md`, `skill.md` |
| Project C# | `QuanLyKhoThuoc.sln`; `QuanLyKhoThuoc\QuanLyKhoThuoc.csproj` (.NET Framework 4.8, WinForms, SDK-style); đã build thành công 0 lỗi/0 cảnh báo |
| Tổng hợp sau mỗi giai đoạn | **Bắt buộc** — xem quy tắc tại mục 1 và nội dung tại mục 10 |

---

## 1. Quy tắc làm việc bắt buộc

- **Chỉ dùng 1 subagent local, chạy tuần tự.** Không mở nhiều subagent song song để tránh tràn ngữ cảnh và xung đột file `.csproj`.
- **Vai trò:** Lead lập kế hoạch, chia việc nhỏ, kiểm tra chất lượng và tổng hợp; subagent viết SQL/code trực tiếp ra file.
- **Checkpoint bắt buộc:** hoàn thành mỗi giai đoạn phải **DỪNG**, báo cáo ngắn gọn và chờ anh/chị kiểm tra, xác nhận rồi mới sang giai đoạn kế tiếp.
- **Tổng hợp sau mỗi giai đoạn:** khi kết thúc mỗi giai đoạn (tại checkpoint) phải tổng hợp ngắn gọn theo 4 phần: (1) **Đã làm** — file/hàm đã tạo, nội dung chính; (2) **Kiểm tra** — đã kiểm tra gì, chưa kiểm tra gì; (3) **Sẽ làm tiếp** — công việc của giai đoạn kế tiếp; (4) **Cần xác nhận**. Bản tổng hợp phải được ghi vào `context.md` (mục 10 — Tổng hợp sau mỗi giai đoạn) và báo ngắn gọn trong chat; không in lại toàn bộ nội dung file.
- **Tiết kiệm token:** ghi toàn bộ SQL/code vào file trên đĩa; không in lại toàn bộ nội dung file dài ra chat; chỉ liệt kê file đã tạo và tóm tắt cấu trúc/tên hàm.
- **Không sửa `skill.md`.** Mọi code phải bám sát chuẩn trong đó.
- **Kiểm tra thực tế file trên đĩa** sau khi subagent báo xong; không tin báo cáo suông.
- **Báo cáo trung thực:** nói rõ đã kiểm tra gì, chưa kiểm tra gì; không tuyên bố đã test runtime khi chưa chạy.
- **Không tự ý chuyển giai đoạn** hoặc mở rộng phạm vi ngoài yêu cầu.

---

## 2. Đã làm — Giai đoạn 1: `database.sql`

### 2.1. Công việc đã thực hiện

- Đọc toàn bộ [skill.md](skill.md), nắm kiến trúc 3 lớp ADO.NET không DTO, quy chuẩn giao diện WinForms và các quy tắc SQL.
- Chốt lộ trình 5 giai đoạn, mỗi giai đoạn có checkpoint.
- Tạo duy nhất [database.sql](database.sql): ban đầu **411 dòng, 18.913 byte, UTF-8 BOM, CRLF**, SHA-256 `264EA24F0DC06D4F6807B6F991F7554D1FC6AFB73E256154259BE7B34B73FC08`. Giai đoạn 4 bổ sung cột `NhaCungCap.Deleted` → **412 dòng, 18.997 byte**, SHA-256 `8C7D485EBFB455EC38F301D3A2B7FA7891A7A8137F3568560CAB85A90D8CC997`; bổ sung snapshot `PhieuNhap.TenNCC` → hiện **413 dòng, 19.243 byte, UTF-8 BOM, CRLF**, SHA-256 `138466B3EFE75A879A45A66203DD70443AE1ED843B9FDDE62EA4C1594213BA20`.
- Kiểm tra tĩnh toàn bộ script (cấu trúc bảng/cột, khóa, số dòng, tổng tiền, tồn kho, FEFO, encoding, tiền tố `N'...'`).
- **Chưa tạo file C# nào; chưa thực thi script trên SQL Server** — đang chờ anh/chị chạy trong SSMS.
- Thư mục dự án hiện chỉ có `skill.md`, `database.sql`, `context.md` (không phát sinh file rác).

### 2.2. Sơ đồ 9 bảng

| # | Bảng | Cột (khóa) | Quan hệ |
|---|---|---|---|
| 1 | `NhanVien` | `MaNV` (PK), `TenNV`, `TenDangNhap` (UQ), `MatKhau`, `VaiTro` | — |
| 2 | `LoaiThuoc` | `MaLoai` (PK), `TenLoai` (UQ), `MoTa` | — |
| 3 | `Thuoc` | `MaThuoc` (PK), `TenThuoc`, `HoatChat`, `DonViTinh`, `GiaBan`, `CheDoBHYT`, `MaLoai` | `MaLoai` → `LoaiThuoc` |
| 4 | `LoThuoc` | `MaLo` (PK), `MaThuoc`, `SoLo`, `HanSuDung`, `SoLuongTon`, `GiaNhap` | `MaThuoc` → `Thuoc`; UQ `(MaThuoc, SoLo, HanSuDung)` |
| 5 | `NhaCungCap` | `MaNCC` (PK), `TenNCC`, `DienThoai`, `DiaChi`, `Deleted` (BIT, mặc định 0 — xóa mềm) | — |
| 6 | `PhieuNhap` | `MaPN` (PK), `NgayNhap`, `MaNV`, `MaNCC`, `TenNCC` (snapshot tên NCC lúc lập phiếu), `TongTien`, `GhiChu` | `MaNV` → `NhanVien`; `MaNCC` → `NhaCungCap` |
| 7 | `ChiTietPhieuNhap` | `MaPN`, `MaThuoc`, `SoLo`, `HanSuDung`, `SoLuongNhap`, `GiaNhap`; PK `(MaPN, MaThuoc, SoLo, HanSuDung)` | `MaPN` → `PhieuNhap`; `MaThuoc` → `Thuoc` |
| 8 | `HoaDon` | `MaHD` (PK), `NgayLap`, `MaNV`, `PhuongThucTT`, `TongTien` | `MaNV` → `NhanVien` |
| 9 | `ChiTietHoaDon` | `MaHD`, `MaLo`, `SoLuongBan`, `DonGiaBan`, `ThanhTien`; PK `(MaHD, MaLo)` | `MaHD` → `HoaDon`; `MaLo` → `LoThuoc` |

### 2.3. Ràng buộc, kiểu dữ liệu, index

- **9 PK, 9 FK, 3 UQ** (`TenDangNhap`, `TenLoai`, `(MaThuoc, SoLo, HanSuDung)`); khóa ngoại không dùng `ON DELETE CASCADE`.
- **4 index:** `IX_LoThuoc_MaThuoc_HanSuDung`, `IX_PhieuNhap_NgayNhap`, `IX_HoaDon_NgayLap`, `IX_ChiTietHoaDon_MaLo`.
- **CHECK:** `VaiTro` ∈ {Quản lý kho, Dược sĩ bán thuốc}; `DonViTinh` ∈ {Viên, Ống, Gói, Chai, Hộp}; `CheDoBHYT` ∈ {Bảo hiểm y tế, Dịch vụ, Cả hai}; `PhuongThucTT` ∈ {Tiền mặt, Chuyển khoản}; số lượng nhập/bán > 0; tồn kho, giá bán, giá nhập, tổng tiền, thành tiền ≥ 0; `ThanhTien = SoLuongBan * DonGiaBan`.
- **Kiểu dữ liệu:** mọi chuỗi dùng `NVARCHAR`; tiền `DECIMAL(18,2)`; số lượng `INT`; ngày `DATE`.
- **Vị trí cột:** các bảng danh mục `NhanVien`, `LoaiThuoc`, `Thuoc`, `NhaCungCap` có cột Mã ở vị trí 1 và cột Tên ở vị trí 2 để khớp `ComboBox.Columns[0]` / `Columns[1]`.
- **Xóa mềm NCC (Giai đoạn 4):** thêm `Deleted BIT NOT NULL CONSTRAINT DF_NhaCungCap_Deleted DEFAULT (0)`; không thêm bảng/khóa/index; `Deleted = 1` nghĩa là đã xóa mềm, `getDSNhaCungCap`/`timKiemNhaCungCap` lọc `Deleted = 0`, còn `PhieuNhap` vẫn JOIN để hiển thị lịch sử. DB thật đã chạy `ALTER TABLE dbo.NhaCungCap ADD Deleted BIT NOT NULL CONSTRAINT DF_NhaCungCap_Deleted DEFAULT (0)` (3 NCC hiện `Deleted=0`).
- **Snapshot NCC trong phiếu nhập (bổ sung theo xác nhận của anh/chị):** thêm `PhieuNhap.TenNCC NVARCHAR(150) NULL` lưu tên NCC tại thời điểm lập phiếu; phiếu cũ chưa có snapshot được backfill từ `NhaCungCap`; `getDSPhieuNhap` dùng `ISNULL(p.TenNCC, c.TenNCC)`. DB thật đã chạy `ALTER TABLE dbo.PhieuNhap ADD TenNCC NVARCHAR(150) NULL` + cập nhật 2 phiếu mẫu (PN001, PN002); `database.sql` mẫu đã ghi sẵn `TenNCC` cho PN001/PN002.
- **Ngày:** `NgayNhap`, `NgayLap` mặc định `CAST(GETDATE() AS DATE)`; toàn bộ ngày mẫu và hạn sử dụng tính tương đối theo `GETDATE()` khi chạy để các lô quá hạn/sắp hết hạn luôn đúng.
- **Tái tạo an toàn:** `USE master` → nếu DB tồn tại thì `ALTER DATABASE ... SET SINGLE_USER WITH ROLLBACK IMMEDIATE` → `DROP DATABASE` → `CREATE DATABASE` → `USE` lại.
- Script dùng `TRY/CATCH` + `THROW` nên cần **SQL Server 2012 trở lên**.
- Mật khẩu demo lưu văn bản (chưa băm) — chỉ phù hợp đồ án demo.

### 2.4. Dữ liệu mẫu

- **Tài khoản:** `admin` / `123456` (Quản lý kho), `duocsi` / `123456` (Dược sĩ bán thuốc).
- **Danh mục:** 4 nhóm thuốc, 3 nhà cung cấp, 10 loại thuốc:
  - Bảo hiểm y tế: `T001`, `T004`, `T008`.
  - Dịch vụ: `T003`, `T006`, `T009`.
  - Cả hai: `T002`, `T005`, `T007`, `T010`.
- **Lô thuốc:** 15 lô, tồn kho hiện tại = số nhập − số bán:
  - Quá hạn: `L001` (AMX01, −10 ngày), `L007` (PAR01, −15 ngày) — vẫn còn tồn (40 và 100) để test **Xuất hủy lô hết hạn**.
  - Sắp hết hạn ≤ 30 ngày: `L002` (+20), `L004` (+25), `L008` (+15), `L011` (+18).
  - Còn hạn dài: 9 lô còn lại.
- **Phiếu nhập:** `PN001` = 2.054.000đ (8 dòng), `PN002` = 7.355.000đ (7 dòng); tổng 15 dòng `ChiTietPhieuNhap`.
- **Hóa đơn:** `HD001` = 180.000đ (Tiền mặt), `HD002` = 240.000đ (Chuyển khoản); tổng 6 dòng `ChiTietHoaDon`.
- **FEFO mẫu:**
  - `HD001` xuất `L002`, `L008`, `L004`.
  - `HD002` xuất `L011`, `L006`, `L015`.
  - Không hóa đơn nào bán lô quá hạn; lô bán là lô còn hạn gần nhất của từng thuốc.
  - Gợi ý test tách lô khi làm POS: bán `T001` với số lượng > 60 (L002 chỉ còn 60) để FEFO lấy tiếp `L003`.
- **Doanh thu mẫu:** 420.000đ; **lợi nhuận gộp ước tính:** 136.000đ (dùng kiểm thử tab Thống kê).
- **Truy vấn kiểm tra cuối script:** 4.1 số dòng 9 bảng; 4.2 đối chiếu tổng tiền phiếu nhập; 4.3 đối chiếu tổng tiền hóa đơn; 4.4 tình trạng hạn sử dụng; 4.5 đối chiếu tồn kho = tổng nhập − tổng bán.

### 2.5. Kết quả kiểm tra tĩnh (đã đạt)

- Encoding UTF-8 BOM (`EF BB BF`), toàn bộ xuống dòng CRLF.
- Đủ 9 bảng, đúng thứ tự cột; 9 PK, 9 FK, 3 UQ; 9 câu `INSERT`; 0 chuỗi thiếu tiền tố `N'...'`.
- Số dòng: `NhanVien 2`, `LoaiThuoc 4`, `Thuoc 10`, `LoThuoc 15`, `NhaCungCap 3`, `PhieuNhap 2`, `ChiTietPhieuNhap 15`, `HoaDon 2`, `ChiTietHoaDon 6`.
- Tổng tiền phiếu/hóa đơn khớp chi tiết; tồn kho khớp nhập − bán; FEFO hợp lệ; 2 lô quá hạn, 4 lô sắp hết hạn, 9 lô hạn dài.
- **Chưa chạy runtime** trên SQL Server. Khi chạy SSMS, kỳ vọng 5 truy vấn cuối script: các bảng đúng số dòng; đối chiếu tổng tiền và tồn kho đều **Khớp**; 4.4 có **2 Đã hết hạn, 4 Sắp hết hạn, 9 Còn hạn**.
- Giai đoạn 4: script mới (có `Deleted`, `TenNCC` snapshot) đã được dùng để tạo DB test `QL_KhoThuocPhongKham_Test` thành công; DB thật đã `ALTER TABLE` thêm cột + backfill snapshot (mục 4.3, 5.4).

### 2.6. Xác nhận hoàn tất Giai đoạn 1

- Anh/chị đã xác nhận chạy [database.sql](database.sql) thành công trên SSMS (2026-12-17); không có thông báo lỗi nào được gửi.
- Lead chưa tự chạy lại script hay truy vấn dữ liệu thật; các kết quả ở mục 2.5 là kiểm tra tĩnh.
- **Giai đoạn 2 hoàn tất — anh/chị đã cho tiếp tục Giai đoạn 3; xem mục 3. Giai đoạn 4 hoàn tất code — xem mục 5.**

---

## 3. Đã làm — Giai đoạn 2: DAL + BLL Hệ thống & Kho (hoàn tất; đã chuyển sang Giai đoạn 3)

### 3.1. Cấu trúc thư mục dự án

```text
D:\webbe\LTUD\
├── database.sql
├── skill.md                  (không sửa)
├── context.md
├── SuaLoiKetNoi.cmd          (sửa lỗi kết nối SQL / đặt integrity Medium — Giai đoạn 4)
├── QuanLyKhoThuoc.sln
└── QuanLyKhoThuoc\
    ├── QuanLyKhoThuoc.csproj (net48, WinForms, SDK-style)
    ├── Program.cs            (khởi động frmDangNhap — Giai đoạn 4)
    ├── DAL\
    │   └── ThaotacCSDL.cs
    ├── BLL\
    │   ├── NhanVien.cs
    │   ├── LoaiThuoc.cs
    │   ├── Thuoc.cs
    │   ├── LoThuoc.cs
    │   ├── NhaCungCap.cs     (Giai đoạn 3)
    │   ├── PhieuNhap.cs      (Giai đoạn 3)
    │   └── HoaDon.cs         (Giai đoạn 3)
    └── GUI\
        ├── frmDangNhap.cs + frmDangNhap.Designer.cs   (Giai đoạn 4)
        ├── frmMain.cs + frmMain.Designer.cs           (Giai đoạn 4)
        ├── frmThuoc.cs + frmThuoc.Designer.cs         (Giai đoạn 4)
        ├── frmLoThuoc.cs + frmLoThuoc.Designer.cs     (Giai đoạn 4)
        ├── frmNhaCungCap.cs + frmNhaCungCap.Designer.cs (Giai đoạn 5)
        ├── frmNhapThuoc.cs + frmNhapThuoc.Designer.cs   (Giai đoạn 5)
        ├── frmLichSuNhap.cs + frmLichSuNhap.Designer.cs (Giai đoạn 5)
        ├── frmBanThuoc.cs + frmBanThuoc.Designer.cs     (Giai đoạn 5)
        └── frmThongKe.cs + frmThongKe.Designer.cs       (Giai đoạn 5)
```

- Mọi lớp dùng chung namespace `QuanLyKhoThuoc` (file nằm trong `DAL/`, `BLL/`, `GUI/` nhưng không đổi namespace).
- Project dùng SDK-style nên tự động gom mọi file `.cs`; không cần liệt kê thủ công trong `.csproj` như dự kiến cũ. Khi thêm form ở Giai đoạn 4–5 vẫn kiểm tra lại `.csproj`.
- `Program.cs` đã được thay ở Giai đoạn 4: khởi động `frmDangNhap` (không còn form thông báo tạm).
- 3 file BLL mới của Giai đoạn 3 được mô tả chi tiết ở mục 4.
- 4 form GUI, phân quyền và xóa mềm NCC của Giai đoạn 4 được mô tả chi tiết ở mục 5.
- `SuaLoiKetNoi.cmd` và lỗi đăng nhập error 26 (do integrity label Low) được mô tả ở mục 5.6 và mục 9.

### 3.2. File đã tạo và danh sách hàm

**`DAL\ThaotacCSDL.cs`** — `class ThaotacCSDL`; chuỗi kết nối ban đầu theo skill.md là `Data Source=.;Database=QL_KhoThuocPhongKham;Integrated Security=True`; theo xác nhận của anh/chị (2026-12-17) đã đổi thành `Data Source=.\SQLEXPRESS;Database=QL_KhoThuocPhongKham;Integrated Security=True`.

- `public DataTable Execute(string sqlStr)`
- `public void ExecuteNonQuery(string strSQL)`
- `public void ExecuteTransaction(List<string> dsCauLenhSQL)`

**`BLL\NhanVien.cs`** — `class NhanVien`, có field `ThaotacCSDL db` + constructor `public NhanVien()`:

- `public DataTable dangNhap(string tenDangNhap, string matKhau)` — trả `MaNV, TenNV, VaiTro`; `DataTable` rỗng nếu sai tài khoản.
- `public DataTable getDSNhanVien()` — trả `MaNV, TenNV, TenDangNhap, VaiTro`.
- `public bool coQuyen(string vaiTro, string maChucNang)` *(bổ sung ở Giai đoạn 4)* — phân quyền menu theo `VaiTro`: `Quản lý kho` được tất cả; `Dược sĩ bán thuốc` chỉ được `BanThuoc` và `ThongKe`; vai trò khác/rỗng → không có quyền.

**`BLL\LoaiThuoc.cs`** — `class LoaiThuoc`, có `db` + constructor:

- `public DataTable getDSLoaiThuoc()` — `MaLoai, TenLoai, MoTa` (cột 0/1 khớp ComboBox).
- `public void addLoaiThuoc(string maLoai, string tenLoai, string moTa)`
- `public void updateLoaiThuoc(string maLoai, string tenLoai, string moTa)`
- `public void deleteLoaiThuoc(string maLoai)`

**`BLL\Thuoc.cs`** — `class Thuoc`, có `db` + constructor:

- `public DataTable getDSThuoc()`
- `public DataTable timKiemThuoc(string tuKhoa, string cheDo, string maLoai)` — lọc tên/hoạt chất, chế độ khớp chính xác theo mẫu skill.md, lọc nhóm thuốc.
- `public DataTable getDSThuocKhaDung(string tuKhoa, string cheDo)` — chỉ trả thuốc có lô `SoLuongTon > 0` và `HanSuDung > CAST(GETDATE() AS DATE)`; có thêm cột cuối `SoLuongKhaDung`; khi chọn "Bảo hiểm y tế"/"Dịch vụ" bao gồm cả thuốc "Cả hai".
- `public void addThuoc(string maThuoc, string tenThuoc, string hoatChat, string donViTinh, decimal giaBan, string cheDoBHYT, string maLoai)`
- `public void updateThuoc(string maThuoc, string tenThuoc, string hoatChat, string donViTinh, decimal giaBan, string cheDoBHYT, string maLoai)`
- `public void deleteThuoc(string maThuoc)`

**`BLL\LoThuoc.cs`** — `class LoThuoc`, có `db` + constructor:

- `public DataTable getDSLoThuoc()` — cột `MaLo, TenThuoc, SoLo, HanSuDung, SoLuongTon, TrangThaiHSD` (`Đã hết hạn` / `Sắp hết hạn` / `Còn hạn`).
- `public DataTable timKiemLoThuoc(string tuKhoa, string boLocHSD)` — `boLocHSD` nhận `"Đã hết hạn"`, `"Sắp hết hạn"` hoặc `"Sắp hết hạn <= 30 ngày"`; rỗng/giá trị khác = tất cả.
- `public void xuatHuyLoHetHan()` — đặt `SoLuongTon = 0` cho lô quá hạn còn tồn.
- `public string getMaLoMoi()` — dạng `Lxxx`; với dữ liệu mẫu hiện tại trả `L016`.

### 3.3. Kiểm tra đã thực hiện

- **Build:** `dotnet build QuanLyKhoThuoc.sln -c Debug` thành công, **0 warning / 0 error**; sinh `QuanLyKhoThuoc\bin\Debug\net48\QuanLyKhoThuoc.exe`.
- **Encoding:** toàn bộ file `.cs` (DAL, BLL và `Program.cs`) được lưu UTF-8 có BOM; build đọc tiếng Việt đúng.
- **Kiểm tra tĩnh SQL:** 4 lớp BLL đều có field `db` + constructor và gọi `db.Execute`/`db.ExecuteNonQuery` (không dùng static); chuỗi người dùng được `.Replace("'", "''")`; chuỗi tiếng Việt dùng `N'...'`; số `decimal` không bị bọc nháy đơn; các điều kiện lọc nằm trước `ORDER BY`; `LIKE N'%...%'` đúng; `getDSThuocKhaDung` dùng `EXISTS` + truy vấn con (không còn `SUM` thiếu `GROUP BY`).
- **Subagent:** Giai đoạn 2 giao đúng 1 subagent `dev`, chạy tuần tự. Subagent tạo đủ 5 file nhưng cần 2 vòng chỉnh sửa vẫn còn lỗi (gọi static, thiếu `db`/constructor, `Thuoc.getDSThuocKhaDung` thiếu `string.Format`, `LoThuoc.timKiemLoThuoc` đặt `ORDER BY` trước `AND` và thiếu `%`, chuỗi nhiều dòng không verbatim, thiếu escape). Lead đã sửa trực tiếp các lỗi còn lại, đọc lại toàn bộ file và build đạt.
- **Chưa kiểm tra runtime:** chưa gọi thử bất kỳ hàm BLL nào, chưa kết nối CSDL từ ứng dụng. Thử `sqlcmd` trong môi trường hiện tại báo lỗi ODBC 17 `"Encryption not supported on the client"` nên không dùng được để đối chiếu SQL; các câu SQL mới được kiểm tra tĩnh. Chưa có giao diện.

---

## 4. Đã làm — Giai đoạn 3: BLL Nhập & Bán (hoàn tất; đã chuyển sang Giai đoạn 4)

### 4.1. File đã tạo và danh sách hàm

Cả 3 file nằm trong `QuanLyKhoThuoc\BLL\`, namespace `QuanLyKhoThuoc`, dùng `class` internal + field `ThaotacCSDL db;` + constructor, không DTO; SQL ghép bằng `string.Format`, tiền định dạng `CultureInfo.InvariantCulture`, ngày `yyyy-MM-dd`, file UTF-8 BOM + CRLF.

**`BLL\NhaCungCap.cs`**

- `public DataTable getDSNhaCungCap()` — `MaNCC, TenNCC, DienThoai, DiaChi` của NCC đang hoạt động (`Deleted = 0`), `ORDER BY MaNCC` (cột 0/1 khớp ComboBox).
- `public DataTable timKiemNhaCungCap(string tuKhoa)` — LIKE trên `MaNCC`/`TenNCC`/`DienThoai`/`DiaChi`, chỉ NCC `Deleted = 0`.
- `public void addNhaCungCap(string maNCC, string tenNCC, string dienThoai, string diaChi)` — thêm NCC mới; nếu mã đã tồn tại ở trạng thái `Deleted = 1` thì **khôi phục** (cập nhật thông tin, `Deleted = 0`); nếu mã đang hoạt động thì ném `ArgumentException`.
- `public void updateNhaCungCap(string maNCC, string tenNCC, string dienThoai, string diaChi)` — cập nhật NCC đang hoạt động (`Deleted = 0`).
- `public int getSoPhieuNhapTheoNCC(string maNCC)` — đếm số phiếu nhập đang tham chiếu nhà cung cấp.
- `public void deleteNhaCungCap(string maNCC)` — **xóa mềm**: `UPDATE NhaCungCap SET Deleted = 1`; bản ghi NCC vẫn còn để `PhieuNhap` JOIN giữ lịch sử phiếu nhập + giá nhập lịch sử. (Hành vi "chặn xóa" ban đầu đã được thay bằng xóa mềm ở Giai đoạn 4 — xem mục 5.3.)

**`BLL\PhieuNhap.cs`** — có helper private `Tien(decimal)` làm tròn 2 chữ số + định dạng invariant.

- `public DataTable getDSPhieuNhap(DateTime tuNgay, DateTime denNgay)` — cột `MaPN, NgayNhap, MaNV, TenNV, MaNCC, TenNCC, TongTien, GhiChu`; `TenNCC` lấy **snapshot lúc lập phiếu** `ISNULL(p.TenNCC, c.TenNCC)` (phiếu cũ chưa có snapshot thì fallback tên NCC hiện tại); lấy `p.TongTien`/`p.GhiChu` (không cộng lại chi tiết); JOIN `NhanVien`, `NhaCungCap`; `ORDER BY NgayNhap DESC, MaPN DESC`.
- `public DataTable getChiTietPhieuNhap(string maPN)` — cột `MaPN, MaThuoc, TenThuoc, SoLo, HanSuDung, SoLuongNhap, GiaNhap, ThanhTien`.
- `public string getMaPNMoi()` — `PNxxx` (max hiện có + 1; dữ liệu mẫu → `PN003`).
- `public void nhapKho(string maPN, DateTime ngayNhap, string maNV, string maNCC, string ghiChu, DataTable chiTiet)`:
  - `chiTiet` cần cột `MaThuoc, SoLo, HanSuDung, SoLuongNhap, GiaNhap` (cột khác bỏ qua); kiểm tra rỗng, số lượng > 0, giá ≥ 0, trùng khóa `(MaThuoc, SoLo, HanSuDung)` → `ArgumentException` tiếng Việt.
  - Trước khi lập phiếu: tra `NhaCungCap` theo `MaNCC` (chỉ `Deleted = 0`) để lấy `TenNCC` lưu **snapshot** vào phiếu nhập; NCC không tồn tại/đã xóa mềm → `ArgumentException` (không ghi dữ liệu).
  - Tự tính `TongTien = SUM(SoLuongNhap * GiaNhap)`; dựng `List<string>` theo thứ tự: `INSERT PhieuNhap` → các `INSERT ChiTietPhieuNhap` → `UPDATE/INSERT LoThuoc`.
  - Lô trùng `(MaThuoc, SoLo, HanSuDung)` (kể cả lô đang tồn 0): cộng `SoLuongTon`, giữ nguyên `GiaNhap` lô cũ. Lô mới: cấp `MaLo` tuần tự (`L016`, `L017`...); max `L...` chỉ truy vấn **một lần** trước khi tăng bộ đếm.
  - Gọi `db.ExecuteTransaction(dsSql)` đúng **một lần**; không tự mở transaction, không nuốt lỗi.

**`BLL\HoaDon.cs`** — có helper private `Tien(decimal)`.

- `public DataTable getDSHoaDon(DateTime tuNgay, DateTime denNgay)` — cột `MaHD, NgayLap, MaNV, TenNV, PhuongThucTT, TongTien`; JOIN `NhanVien`; `ORDER BY NgayLap DESC, MaHD DESC`.
- `public DataTable getChiTietHoaDon(string maHD)` — cột `MaHD, MaLo, MaThuoc, TenThuoc, SoLo, HanSuDung, SoLuongBan, DonGiaBan, ThanhTien`.
- `public string getMaHDMoi()` — `HDxxx` (dữ liệu mẫu → `HD003`).
- `public DataTable getDSLoFEFO(string maThuoc, int soLuong)` — lấy lô `SoLuongTon > 0` và `HanSuDung > CAST(GETDATE() AS DATE)`, `ORDER BY HanSuDung, MaLo`; phân bổ tiếp sang lô kế tiếp nếu thiếu; trả cột `MaLo, MaThuoc, TenThuoc, CheDoBHYT, SoLo, HanSuDung, DonGiaBan, SoLuongBan, ThanhTien`; nếu tổng khả dụng < yêu cầu → `InvalidOperationException` nêu yêu cầu/khả dụng.
- `public void thanhToan(string maHD, DateTime ngayLap, string maNV, string phuongThucTT, DataTable chiTiet)`:
  - `chiTiet` cần cột `MaLo, SoLuongBan, DonGiaBan`; chỉ nhận `Tiền mặt`/`Chuyển khoản`.
  - Gộp các dòng trùng `MaLo` (cộng số lượng; cùng lô khác đơn giá → `ArgumentException`); kiểm tra từng lô tồn tại/chưa hết hạn/đủ tồn → `InvalidOperationException`.
  - Tự tính `ThanhTien = SoLuongBan * DonGiaBan`, `TongTien = SUM(ThanhTien)`; dựng `List<string>`: `INSERT HoaDon` → các `INSERT ChiTietHoaDon` → các `UPDATE LoThuoc` giảm tồn; gọi `db.ExecuteTransaction(dsSql)` đúng **một lần**.
- `public DataTable thongKeTongQuan(DateTime tuNgay, DateTime denNgay)` — 1 dòng `TongSoHoaDon, TongDoanhThu, TongLoiNhuan` (dùng truy vấn con, không JOIN chi tiết làm nhân đôi doanh thu).
- `public DataTable thongKeTheoNgay(DateTime tuNgay, DateTime denNgay)` — cột `NgayLap, SoHoaDon, DoanhThu, LoiNhuan`; chỉ trả ngày có hóa đơn; `ORDER BY NgayLap`.

### 4.2. Quyết định nghiệp vụ/kỹ thuật đã chốt

- Tiền làm tròn 2 chữ số (`MidpointRounding.AwayFromZero`) trước khi tính/ghi; ghép SQL bằng `CultureInfo.InvariantCulture` (tránh lỗi dấu phẩy thập phân theo locale) nhưng vẫn không bọc nháy đơn cho số.
- FEFO chỉ lấy lô chưa hết hạn theo `HanSuDung > CAST(GETDATE() AS DATE)` (khớp `Thuoc.getDSThuocKhaDung` và skill.md); bỏ lô quá hạn/hết hàng.
- `getDSLoFEFO` trả cột `SoLuongBan`/`DonGiaBan` trùng tên cột `chiTiet` của `thanhToan` để GUI đưa thẳng vào giỏ.
- Nhập lô trùng: cộng tồn, giữ `GiaNhap` lô cũ; `GiaNhap` thực tế vẫn lưu ở `ChiTietPhieuNhap`. Lô tồn 0 vẫn được cộng lại (không tạo lô mới trùng khóa UQ).
- **NCC đã có phiếu nhập:** sau điều chỉnh của anh/chị ở Giai đoạn 4, xóa NCC là **xóa mềm** (`Deleted = 1`, xem mục 5.3) — NCC vẫn còn trong DB để lịch sử phiếu nhập và giá nhập lịch sử không bị mất; các danh sách/ComboBox chỉ hiện `Deleted = 0`.
- **Snapshot NCC trong phiếu nhập (chốt theo yêu cầu anh/chị):** `PhieuNhap.TenNCC` lưu tên NCC tại thời điểm lập phiếu; đổi tên/khôi phục NCC với tên mới không làm thay đổi tên trên phiếu cũ; phiếu mới lấy tên NCC hiện tại (đang hoạt động). `nhapKho` chặn NCC không tồn tại/đã xóa mềm. DB thật đã `ALTER TABLE PhieuNhap ADD TenNCC` + backfill 2 phiếu mẫu.
- **Giá nhập lịch sử:** `ChiTietPhieuNhap.GiaNhap` lưu giá tại thời điểm nhập và không bị ghi đè; `getChiTietPhieuNhap`/`getDSPhieuNhap` trả đúng dữ liệu lịch sử. Khi nhập bổ sung cùng lô với giá mới: `LoThuoc.GiaNhap` giữ giá lần nhập đầu (giá vốn ước tính), phiếu cũ giữ giá cũ, phiếu mới lưu giá mới.
- **Chuỗi kết nối:** `DAL\ThaotacCSDL.cs` đã đổi sang `Data Source=.\SQLEXPRESS;Database=QL_KhoThuocPhongKham;Integrated Security=True` theo xác nhận của anh/chị (khác `Data Source=.` ghi trong skill.md; không sửa skill.md).
- Không dùng `@param`/truy vấn tham số vì `ThaotacCSDL` hiện chỉ nhận chuỗi SQL hoàn chỉnh (đúng skill.md).
- Hình thức triển khai: xem ghi chú subagent ở mục 4.4 và mục 9; chưa tạo form nào ở Giai đoạn 3.

### 4.3. Kiểm tra đã thực hiện

- **Build:** `dotnet build QuanLyKhoThuoc.sln -c Debug` → **0 warning / 0 error**.
- **Rà soát tĩnh:** 3 file đủ hàm/đúng chữ ký; không còn `@param`, `ExecuteQuery`, `ExecuteScalar`, `SqlClient`; `ExecuteTransaction` gọi đúng 1 lần/file ở `PhieuNhap.nhapKho` và `HoaDon.thanhToan`; `db.ExecuteNonQuery` chỉ dùng cho CRUD NCC; đã escape `'`, dùng `N'...'`, ngày `yyyy-MM-dd`, `ORDER BY` sau điều kiện; 3 file UTF-8 BOM + CRLF; `DAL\ThaotacCSDL.cs` không đổi.
- **Kiểm thử runtime trên bản sao CSDL:** tạo DB `QL_KhoThuocPhongKham_Test` từ `database.sql` trên `.\SQLEXPRESS`; copy DAL (chỉ đổi connection string sang DB test) + 7 BLL + harness tạm; chạy **245 kiểm tra, PASS 245 / FAIL 0**. Nội dung: đọc dữ liệu mẫu (NCC, phiếu nhập, hóa đơn, FEFO, thống kê); CRUD NCC (kể cả dấu nháy đơn/tiếng Việt); `nhapKho` (lô trùng, lô mới `L016`/`L017`, tổng tiền 246.013,75, rollback khi FK `MaNV` lỗi); `thanhToan` (FEFO tách lô, gộp lô trùng, rollback khi PK `MaHD` lỗi — tồn kho không bị trừ); chặn lô hết hạn/vượt tồn/sai phương thức TT; FEFO sau bán; đối chiếu thống kê (ban đầu 2 HĐ / 420.000 / 136.000; sau test 4 HĐ / 1.235.000 / 377.000; theo ngày khớp).
- **Kiểm thử bổ sung sau điều chỉnh (theo hành vi lúc đó — chặn xóa NCC; sau này đổi sang xóa mềm ở GĐ4, xem mục 5.4):** (a) trên bản sao CSDL mới: **49/49 PASS** — `getSoPhieuNhapTheoNCC` (NCC01 = 1, NCC02 = 1, NCC03 = 0); `deleteNhaCungCap("NCC01")` bị chặn, NCC01/2 phiếu nhập/giá nhập cũ còn nguyên; NCC mới không có phiếu nhập xóa được; nhập bổ sung lô `L002` (giá cũ 3500) với giá mới 3600.75: `PN003` lưu 3600.75, `PN001` vẫn 3500, `L002.GiaNhap` vẫn 3500, tồn 60→65; lô mới `L016` (IBU02, 2500.25); FEFO `T001` 70 → `L002` 65 + `L003` 5; thống kê vẫn 2 HĐ/420.000/136.000. (b) trên **DB thật** qua đúng DAL mới (chỉ đọc): **20/20 PASS** — kết nối `LAPTOP-PI5HJ2KQ\SQLEXPRESS` / `QL_KhoThuocPhongKham`, dữ liệu mẫu đúng, FEFO `T001` 70 → `L002` 60 + `L003` 10, `deleteNhaCungCap("NCC01")` bị chặn trước khi chạm `DELETE`, số dòng các bảng không đổi.
- **Kiểm thử snapshot NCC (sau khi chốt yêu cầu):** tạo DB test mới từ `database.sql` (413 dòng): **27/27 PASS** — PN001/PN002 có `TenNCC` snapshot đúng; đổi tên NCC01 lần 1 → `getDSPhieuNhap` PN001 vẫn tên cũ; `nhapKho` PN003 lưu tên NCC lúc nhập (tên mới); đổi tên NCC01 lần 2 → PN001 & PN003 vẫn giữ tên lúc nhập; xóa mềm NCC01 → cả 3 phiếu vẫn hiển thị snapshot, `getDSNhaCungCap` còn 2 NCC; `nhapKho` với NCC đã xóa hoặc không tồn tại (`NCC999`) → `ArgumentException`, không tạo phiếu/lô; hồi quy giá nhập lịch sử (3500), FEFO `T001` 70 → `L002` 65 + `L003` 5, thống kê 2 HĐ/420.000/136.000. **DB thật:** đã `ALTER TABLE dbo.PhieuNhap ADD TenNCC NVARCHAR(150) NULL` + backfill PN001/PN002; đọc lại thấy snapshot đúng; dữ liệu nghiệp vụ không đổi.
- **DB thật không bị ghi dữ liệu nghiệp vụ:** sau test, `QL_KhoThuocPhongKham` vẫn 2 phiếu nhập, 2 hóa đơn, 15 lô, 3 NCC, 10 thuốc; chỉ thêm cột `Deleted`, `TenNCC` + backfill snapshot. DB test đã `DROP`, harness tạm đã xóa.
- **Chưa kiểm tra (ở thời điểm Giai đoạn 3):** chưa chạy ứng dụng WinForms (khi đó chưa có form); chưa test luồng người dùng thật qua GUI (các thao tác ghi chỉ test trên bản sao CSDL). Giai đoạn 4 đã bổ sung form và kiểm thử UI — xem mục 5.4.

### 4.4. Ghi chú về subagent

- Đã giao đúng 1 subagent `dev` tạo 3 file. Subagent bị lỗi nhà cung cấp **RATE_LIMIT (HTTP 429) hai lần**, không hoàn tất và để lại `HoaDon.cs` không compile cùng một file sai `BLL\ThaotacCSDL.cs`. Lead đã kiểm tra file thực tế, xóa file sai, trực tiếp viết lại/hoàn thiện cả 3 file, build và kiểm thử như mục 4.3. Chi tiết ở mục 9.

---

## 5. Đã làm — Giai đoạn 4: GUI Khung chính & Kho + phân quyền + NCC Deleted + snapshot NCC (hoàn tất; đã sửa lỗi đăng nhập, đã chuyển sang GĐ5)

### 5.1. File đã tạo/thay đổi

- **`GUI\frmDangNhap.cs` + `.Designer.cs`:** đăng nhập qua `NhanVien.dangNhap`; kiểm tra rỗng; sai tài khoản → báo lỗi, xóa mật khẩu; đúng → gán `frmMain.MaNV`, `frmMain.TenNV`, `frmMain.VaiTro` rồi mở `frmMain` (`ShowDialog`); `AcceptButton = btnDangNhap`, `CancelButton = btnThoat`; có gợi ý tài khoản demo. **Sau checkpoint, anh/chị bổ sung:** bắt riêng `SqlException` + `LayThongBaoLoiSQL` (4060/18456/-1/2/53), tách `MoFormChinh()` khỏi try/catch đăng nhập, gợi ý chạy `SuaLoiKetNoi.cmd` khi không kết nối được (mục 5.6).
- **`GUI\frmMain.cs` + `.Designer.cs`:** `1280 x 760`, `CenterScreen`; `pnlMenu` `Dock = Left`, rộng `220`; `lblMenuTitle` + 7 nút `Dock = Top`, cao `45`: `btnThuoc`, `btnLoThuoc`, `btnNhaCungCap`, `btnNhapThuoc`, `btnLichSuNhap`, `btnBanThuoc`, `btnThongKe`; `lblNguoiDung` (`Dock = Bottom`) hiển thị nhân viên/vai trò; `pnlContent` `Dock = Fill`; nhúng form con bằng `MoFormCon` (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`). Mở được `frmThuoc`, `frmLoThuoc`; 5 menu còn lại hiện thông báo "sẽ được xây dựng ở Giai đoạn 5" (placeholder — thay ở GĐ5).
- **`GUI\frmThuoc.cs` + `.Designer.cs`:** `lblTieuDe` 16pt Bold; `grpThongTin` (~230px, 2 cột) gồm `txtMaThuoc`, `txtTenThuoc`, `txtHoatChat`, `cb_LoaiThuoc`, `cb_DonViTinh`, `txtGiaBan`, `cb_CheDo`, `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi`; `grpDanhSach` gồm `txtTimKiem`, `cb_LocLoaiThuoc` (Tất cả + 4 nhóm), `cb_LocCheDo` (Tất cả/BHYT/Dịch vụ/Cả hai), `dgvThuoc`. CRUD đầy đủ: kiểm tra dữ liệu nhập, gọi BLL, bắt `SqlException` (2627/2601 trùng mã; 547 khóa ngoại) báo thân thiện; chọn dòng → đổ dữ liệu + khóa `txtMaThuoc`; `Làm mới` reset form + bộ lọc; lọc realtime; tiêu đề cột tiếng Việt + định dạng giá.
- **`GUI\frmLoThuoc.cs` + `.Designer.cs`:** `lblTieuDe` 16pt Bold; `grpBoLoc` gồm `txtTimKiem`, `btnTatCaLo`, `btnSapHetHan` ("Sắp hết hạn <= 30 ngày"), `btnDaHetHan`, `btnXuatHuy`; `dgvLoThuoc`; tô màu trong `DataBindingComplete` (duyệt dòng): `Color.MistyRose` cho "Đã hết hạn", `Color.LightYellow` cho "Sắp hết hạn", còn lại `Color.Empty`; `Xuất hủy` có xác nhận, gọi `LoThuoc.xuatHuyLoHetHan`; tiêu đề cột + định dạng ngày `dd/MM/yyyy`.
- **`Program.cs`:** khởi động `frmDangNhap`.
- **`database.sql`:** `NhaCungCap` thêm `Deleted BIT NOT NULL CONSTRAINT DF_NhaCungCap_Deleted DEFAULT (0)`; đã chạy `ALTER TABLE` trên DB thật.
- **`BLL\NhaCungCap.cs`:** xóa mềm / khôi phục / lọc `Deleted = 0` (mục 5.3).
- **`BLL\NhanVien.cs`:** thêm `coQuyen(vaiTro, maChucNang)` (mục 5.2).
- **`SuaLoiKetNoi.cmd`** *(thêm sau checkpoint)*: kiểm tra/khởi động service `MSSQL$SQLEXPRESS`; đặt integrity label Medium cho `D:\webbe\LTUD`, `QuanLyKhoThuoc\bin`, `QuanLyKhoThuoc\obj`; kiểm tra kết nối bằng `sqlcmd`; in hướng dẫn (mục 5.6).
- **`QuanLyKhoThuoc.csproj.user`:** Visual Studio tự sinh (đánh dấu 4 form GUI là `Form`), không ảnh hưởng build.
- Không dùng thư viện UI ngoài, không `OwnerDraw`/`Paint`; các form không chứa câu SQL nào.

### 5.2. Phân quyền menu theo tài khoản

| Vai trò | Menu được `Enabled = true` |
|---|---|
| `Quản lý kho` | Tất cả 7: Thuốc, Lô thuốc, Nhà cung cấp, Nhập thuốc, Lịch sử nhập, Bán thuốc, Thống kê |
| `Dược sĩ bán thuốc` | Bán thuốc, Thống kê |
| Khác / rỗng | Không có (tất cả menu `Enabled = false`) |

- `NhanVien.coQuyen(vaiTro, maChucNang)` quyết định quyền; `frmMain` gán `btnX.Enabled = nhanVien.coQuyen(VaiTro, key)` trong `ApDungPhanQuyenMenu()` (gọi ở `Load`).
- Các nút menu khởi tạo `Enabled = false`; chỉ bật khi `Load` xác nhận; click handler còn kiểm tra lại `KiemTraQuyen` trước khi mở form.
- Phiên đăng nhập: static `frmMain.MaNV`, `frmMain.TenNV`, `frmMain.VaiTro` (do `frmDangNhap` gán sau khi đăng nhập thành công).
- Muốn đổi quyền: sửa mapping trong `NhanVien.coQuyen` (không cần sửa form).

### 5.3. NCC `Deleted` (xóa mềm)

- **DB:** `database.sql` thêm cột `Deleted`; DB thật đã `ALTER TABLE dbo.NhaCungCap ADD Deleted BIT NOT NULL CONSTRAINT DF_NhaCungCap_Deleted DEFAULT (0)` (3 NCC hiện `Deleted = 0`).
- **BLL:** `getDSNhaCungCap`/`timKiemNhaCungCap` lọc `Deleted = 0`; `deleteNhaCungCap` = `UPDATE NhaCungCap SET Deleted = 1`; `addNhaCungCap` khi mã đã tồn tại ở trạng thái `Deleted = 1` → khôi phục (cập nhật thông tin, `Deleted = 0`), mã đang hoạt động → `ArgumentException`; `updateNhaCungCap` chỉ cập nhật NCC `Deleted = 0`.
- **Giữ lịch sử:** `PhieuNhap` JOIN `NhaCungCap` không lọc `Deleted`, nên phiếu nhập cũ vẫn hiển thị tên NCC đã xóa mềm; `ChiTietPhieuNhap.GiaNhap` vẫn là giá lịch sử lúc nhập; `LoThuoc.GiaNhap` không bị ghi đè khi nhập bổ sung.
- **Lưu ý (đã chốt & triển khai):** lịch sử phiếu nhập hiển thị **tên NCC tại thời điểm lập phiếu** nhờ snapshot `PhieuNhap.TenNCC` (mục 4.1); đổi tên/khôi phục NCC với tên mới không làm thay đổi tên trên phiếu cũ; phiếu mới lấy tên NCC hiện tại (đang hoạt động). Hiện chỉ snapshot tên NCC; nếu cần cả điện thoại/địa chỉ NCC lịch sử thì bổ sung cột tương tự.

### 5.4. Kiểm tra đã thực hiện

- **Build:** `dotnet build QuanLyKhoThuoc.sln -c Debug` → **0 warning / 0 error**.
- **Rà soát tĩnh:** 8 file GUI (+Designer) không chứa chuỗi SQL (`SELECT`/`INSERT`/`UPDATE`/`DELETE FROM`); form chỉ gọi BLL; không dùng thư viện UI ngoài, không `OwnerDraw`/`Paint`; font Segoe UI 16/11/10pt, nút 110–170×35 (menu 220×45), dgv header 34/row 30; file UTF-8 BOM + CRLF; `.csproj` không cần sửa (SDK-style tự gom file mới).
- **BLL harness trên bản sao DB** (tạo DB test từ `database.sql` mới; copy DAL đổi connection string + 8 BLL): **49/49 PASS** — xóa mềm NCC01 (active 3→2, `Deleted=1`, PN001 + giá 3500 còn nguyên), NCC99 thêm/xóa mềm/khôi phục, trùng mã đang hoạt động → `ArgumentException`, khôi phục NCC01 (active 3, `Deleted=0`, 1 phiếu nhập), `coQuyen` cho 2 vai trò + vai trò lạ, `dangNhap` admin/duocsi/sai mật khẩu/SQL injection, FEFO `T001` 70 → `L002` 60 + `L003` 10, thống kê 2 HĐ/420.000/136.000.
- **UI harness trên DB thật (chỉ đọc):** **84/84 PASS** — đăng nhập BLL; cấu trúc/font `frmDangNhap`; `frmMain` 1280×760, `pnlMenu` 220 + `pnlContent` 1060, thứ tự 7 menu, admin bật đủ 7 nút, dược sĩ chỉ bật `btnBanThuoc` + `btnThongKe`, vai trò lạ khóa hết; nhúng `frmThuoc` (10 thuốc, font/nút/lưới/tiêu đề cột, lọc "Amoxicillin"→1, "Dịch vụ"→3, nhóm `LOAI01`→3, bỏ lọc→10); nhúng `frmLoThuoc` (15 lô, màu `L001`/`L007` MistyRose, `L002`/`L004`/`L008`/`L011` LightYellow, `L003` không tô; lọc "Đã hết hạn"→2, "Sắp hết hạn"→4, tất cả→15; tìm "Paracetamol"→3).
- **Kiểm thử luồng đăng nhập (DB thật, chỉ đọc):** **6/6 PASS** — nhập `admin`/`123456` trên `frmDangNhap`, bấm `btnDangNhap` → mở `frmMain` qua `ShowDialog`; `frmDangNhap` ẩn; phiên được gán `MaNV=NV001`, `TenNV=Nguyễn Văn An`, `VaiTro=Quản lý kho`; menu `btnThuoc` bật; đóng `frmMain` → `frmDangNhap` tự đóng, không còn form mở.
- **Kiểm tra lại sau khi sửa lỗi đăng nhập (mục 5.6):** build 0 lỗi/0 cảnh báo; chạy **thật** `D:\webbe\LTUD\QuanLyKhoThuoc\bin\Debug\net48\QuanLyKhoThuoc.exe` (nhãn Medium), đăng nhập `admin`/`123456` → mở `frmMain` với đủ 7 menu, `lblNguoiDung` hiển thị "Nguyễn Văn An / Quản lý kho"; chạy `SuaLoiKetNoi.cmd --no-pause` báo service đang chạy + kết nối CSDL thành công; nhãn integrity workspace/bin/exe hiện là Medium.
- **DB thật không bị ghi:** vẫn 3 NCC (`Deleted=0`), 2 phiếu nhập, 2 hóa đơn, 15 lô, 10 thuốc. DB test đã `DROP`, harness tạm đã xóa.
- **Chưa kiểm tra:** chưa bấm các luồng CRUD có `MessageBox` (Thêm/Sửa/Xóa thuốc, Xuất hủy) trên GUI; chưa test đăng nhập sai qua form (mới test BLL sai mật khẩu); chưa thao tác chuột thực tế toàn bộ vòng đời app; các menu Giai đoạn 5 còn là placeholder. Phần BLL CRUD đã được kiểm thử ở Giai đoạn 3 (245/245).

### 5.5. Ghi chú triển khai

- Giai đoạn 4 do lead trực tiếp viết (không giao subagent, do subagent `dev` ở Giai đoạn 3 bị RATE_LIMIT và chưa ổn định); đã kiểm thử bằng harness như mục 5.4. Chi tiết sự cố ở mục 9.

### 5.6. Sự cố đăng nhập sau checkpoint (đã sửa)

- **Hiện tượng:** chạy `QuanLyKhoThuoc.exe` trong `D:\webbe\LTUD\QuanLyKhoThuoc\bin\Debug\net48` rồi đăng nhập → hộp thoại "Lỗi đăng nhập: ... (provider: SQL Network Interfaces, error: 26 - Error Locating Server/Instance Specified)".
- **Nguyên nhân:** thư mục dự án `D:\webbe\LTUD` bị gán **Mandatory Label Low** (do sandbox/ACL của môi trường DSH trước đó). `QuanLyKhoThuoc.exe` kế thừa nhãn Low nên tiến trình chạy ở **Low integrity** (kiểm chứng: `whoami /groups` của tiến trình chạy từ workspace là `Low Mandatory Level`, bản copy ra `C:\Users\Acer\AppData\Local\Temp\...` là `Medium`). Low integrity bị chặn kết nối SQL Server và ghi ra ngoài workspace → SQL client báo error 26. Cùng file exe copy ra ngoài workspace chạy Medium đăng nhập thành công; chạy từ workspace kể cả qua Task Scheduler (ngoài phiên DSH) vẫn Low → lỗi (nên không phụ thuộc cách mở app).
- **Cách sửa:** đặt lại nhãn integrity **Medium** cho thư mục dự án và thư mục build (`icacls <thư mục> /setintegritylevel "(OI)(CI)Medium"`); anh/chị đã thực hiện (workspace, `QuanLyKhoThuoc\bin`, `bin\Debug\net48`, exe hiện đều Medium). Lead bổ sung `SuaLoiKetNoi.cmd` ở thư mục dự án để: kiểm tra/khởi động service `MSSQL$SQLEXPRESS`, đặt Medium cho workspace/bin/obj, kiểm tra kết nối `sqlcmd`, in hướng dẫn.
- **Cải thiện code của anh/chị trong `frmDangNhap.cs`:** bắt riêng `SqlException` + `LayThongBaoLoiSQL` (4060 → chưa chạy `database.sql`; 18456 → tài khoản Windows không có quyền SQL; -1/2/53 → không kết nối được, gợi ý chạy `SuaLoiKetNoi.cmd`); tách `MoFormChinh()` khỏi try/catch đăng nhập để lỗi của `frmMain` không bị báo nhầm là "Lỗi đăng nhập"; luôn `Close()` form đăng nhập trong `finally`.
- **Kiểm tra lại:** build 0 lỗi; chạy thật exe trong workspace (label Medium), đăng nhập `admin`/`123456` vào `frmMain` OK; `SuaLoiKetNoi.cmd --no-pause` OK; DB thật không đổi dữ liệu. Chi tiết mục 9.
- **Lưu ý:** nếu sandbox/ACL reset lại workspace về Low, chạy `SuaLoiKetNoi.cmd` (chuột phải → Run as administrator nếu cần) trước khi chạy app.

---

## 6. Kế hoạch Giai đoạn 5

| Giai đoạn | Trạng thái | File đầu ra chính | Nội dung | Checkpoint |
|---|---|---|---|---|
| 3 | Hoàn tất code | `NhaCungCap.cs`, `PhieuNhap.cs`, `HoaDon.cs` | BLL Nhập & Bán, Transaction, FEFO — chi tiết mục 4 | Dừng kiểm tra |
| 4 | Hoàn tất (đã chuyển sang GĐ5) | `frmDangNhap`, `frmMain`, `frmThuoc`, `frmLoThuoc` (+ `.Designer.cs`), `Program.cs`; phân quyền menu; NCC `Deleted`; `SuaLoiKetNoi.cmd` | GUI Khung chính & Kho, phân quyền theo tài khoản, xóa mềm NCC — chi tiết mục 5 | Dừng kiểm tra |
| 5 | Hoàn tất code — chờ nghiệm thu | `frmNhaCungCap`, `frmNhapThuoc`, `frmLichSuNhap`, `frmBanThuoc`, `frmThongKe` (kèm `.Designer.cs`); thay placeholder trong `frmMain`; giữ `.csproj` SDK-style (tự gom file) | GUI Nhập, Bán POS, Thống kê; nghiệm thu | Dừng nghiệm thu |

> Form GUI đặt trong `QuanLyKhoThuoc\GUI` (mỗi form gồm `.cs` + `.Designer.cs`, chỉ thêm `.resx` nếu thực sự cần). Project dùng SDK-style nên file mới tự được gom khi build; vẫn kiểm tra lại `.csproj` khi thêm form.

> Giai đoạn 3 và 4 đã hoàn tất code; đặc tả chi tiết ở mục 4 và mục 5 (không lặp lại ở đây).

> **Đã chốt với anh/chị:** (1) phân quyền giữ ở mức menu — `Quản lý kho` = 7 menu, `Dược sĩ bán thuốc` = `Bán thuốc` + `Thống kê` (đúng ý); (2) lưu snapshot `PhieuNhap.TenNCC` để xem lịch sử NCC; (3) **không in** hóa đơn/phiếu nhập — chỉ đổ dữ liệu lên `DataGridView`.

### Giai đoạn 5 — GUI Nhập, Bán POS & Thống kê

**File:** `frmNhaCungCap`, `frmNhapThuoc`, `frmLichSuNhap`, `frmBanThuoc`, `frmThongKe` (mỗi form `.cs` + `.Designer.cs`); thay 5 placeholder trong `frmMain`; cập nhật `.csproj` nếu cần.

- **`frmNhaCungCap`:** CRUD NCC + tìm kiếm; xóa mềm (`Deleted`); nếu NCC đã có phiếu nhập thì xác nhận "xóa sẽ ẩn khỏi danh sách nhưng giữ lịch sử" (`getSoPhieuNhapTheoNCC`); thêm lại mã đã xóa mềm sẽ khôi phục; bắt `ArgumentException` khi trùng mã đang hoạt động; thay placeholder `btnNhaCungCap`.
- **`frmNhapThuoc`:**
  - Khung thông tin phiếu: nhân viên lập lấy `frmMain.TenNV`/`MaNV`, `dtpNgayNhap`, `cb_NhaCungCap` (từ `NhaCungCap.getDSNhaCungCap()` — đã lọc `Deleted = 0`), `txtGhiChu`; `MaPN` lấy `PhieuNhap.getMaPNMoi()`.
  - Khung thêm dòng: `cb_Thuoc`, `txtSoLo`, `dtpHanSuDung`, `nudSoLuong`, `txtGiaNhap`, nút `Thêm vào phiếu`.
  - `dgvChiTietNhap` dùng `DataTable` tạm trên RAM với cột bắt buộc `MaThuoc, SoLo, HanSuDung, SoLuongNhap, GiaNhap` (+ cột hiển thị); nút `Xóa dòng`; `lblTongTienNhap` tự cộng dồn; nút in đậm `Hoàn tất nhập kho` gọi `PhieuNhap.nhapKho` (transaction); chặn trùng khóa trong giỏ.
  - Sau khi lưu: làm mới, xóa giỏ tạm, thông báo thành công; bắt lỗi `ArgumentException`/`SqlException`.
- **`frmLichSuNhap`:** `SplitContainer` ngang; lọc từ ngày − đến ngày; lưới trên danh sách `PhieuNhap` (cột `TenNCC` là snapshot tên NCC lúc nhập — hiển thị đúng lịch sử kể cả khi NCC đổi tên/xóa mềm); `CellClick` một phiếu thì lưới dưới hiển thị `ChiTietPhieuNhap` (giá nhập lịch sử). Không in phiếu nhập — chỉ hiển thị lưới.
- **`frmBanThuoc`:**
  - `SplitContainer` dọc 45% / 55%.
  - Trái: tìm theo tên/hoạt chất, lọc chế độ (`Tất cả`, `Bảo hiểm y tế`, `Dịch vụ`), `dgvThuocKhaDung` (chỉ thuốc còn tồn, chưa hết hạn), `nudSoLuongMua`, nút `Thêm vào giỏ`. Khi lọc `Bảo hiểm y tế` hoặc `Dịch vụ` phải bao gồm cả thuốc chế độ `Cả hai`.
  - Phải: `dgvGioHang` (Mã lô, Tên thuốc, Chế độ, Số lô xuất theo FEFO, Đơn giá bán, Số lượng, Thành tiền); `cb_PhuongThuc`; `lblTongTien` 16pt Bold, `ForeColor = Color.DarkRed`; nút in đậm `Thanh toán & Xuất hóa đơn` gọi `HoaDon.thanhToan` (transaction); nhân viên lập lấy `frmMain.MaNV`.
  - Giỏ hàng dùng `DataTable` cột `MaLo, SoLuongBan, DonGiaBan` (+ hiển thị) từ `HoaDon.getDSLoFEFO`; nếu thêm cùng thuốc nhiều lần: tính tổng số lượng thuốc trong giỏ, gọi lại `getDSLoFEFO(maThuoc, tong)` và thay các dòng cũ của thuốc; không cho bán lô quá hạn/hết hàng; cập nhật tồn kho và làm mới sau khi thanh toán.
- **`frmThongKe`:** `TabControl` 2 tab:
  - Tab 1 — Lịch sử đơn hàng: lọc ngày, danh sách hóa đơn trên (`getDSHoaDon`) và chi tiết thuốc đã bán dưới (`getChiTietHoaDon`).
  - Tab 2 — Thống kê doanh thu: từ ngày − đến ngày; 3 nhãn số liệu lớn (14pt Bold): Tổng số hóa đơn, Tổng doanh thu bán hàng, Tổng lợi nhuận ước tính; bảng chi tiết theo ngày (`thongKeTongQuan`, `thongKeTheoNgay`).
  - **Không in** hóa đơn/báo cáo — chỉ hiển thị trên lưới.
- **`frmMain`:** thay 5 placeholder bằng mở form thật (`MoFormCon`); giữ nguyên `ApDungPhanQuyenMenu`/`KiemTraQuyen`; Dược sĩ chỉ mở được Bán thuốc/Thống kê.
- **Không làm chức năng in ấn:** toàn bộ dữ liệu (phiếu nhập, hóa đơn, lịch sử, thống kê) chỉ đổ lên `DataGridView`/nhãn theo xác nhận của anh/chị.
- **Cập nhật `.csproj`:** kiểm tra file mới được gom (SDK-style); đảm bảo build; `Program.cs` vẫn khởi động `frmDangNhap`.
- **Nghiệm thu:** build thành công; rà soát không SQL trong form; chạy thử các luồng chính nếu môi trường cho phép (gồm FEFO tách lô, lọc thuốc `Cả hai`, xóa mềm NCC, phân quyền); báo cáo và chờ anh/chị nghiệm thu cuối.
- **Checkpoint:** DỪNG, nghiệm thu.

### Kết quả triển khai Giai đoạn 5 (hoàn tất code — chờ nghiệm thu)

- **File mới:** `GUI\frmNhaCungCap.cs` + `.Designer.cs`, `GUI\frmNhapThuoc.cs` + `.Designer.cs`, `GUI\frmLichSuNhap.cs` + `.Designer.cs`, `GUI\frmBanThuoc.cs` + `.Designer.cs`, `GUI\frmThongKe.cs` + `.Designer.cs` (không tạo `.resx`). Tất cả UTF-8 BOM + CRLF, font `Segoe UI`, `AutoScaleMode.None`, màu mặc định Windows (chỉ `lblTongTien` của `frmBanThuoc` dùng `Color.DarkRed`); form không chứa chuỗi SQL.
- **`frmNhaCungCap`:** `lblTieuDe`; `grpThongTin` (`txtMaNCC`, `txtTenNCC`, `txtDienThoai`, `txtDiaChi`, `btnThem/Sua/Xoa/LamMoi`); `grpDanhSach` (`txtTimKiem`, `dgvNhaCungCap`). Tải `getDSNhaCungCap`/tìm realtime `timKiemNhaCungCap`; chọn dòng đổ dữ liệu + khóa `txtMaNCC`; thêm gọi `addNhaCungCap`, bắt `ArgumentException` (trùng mã đang hoạt động, gợi ý khôi phục mã đã xóa mềm); sửa `updateNhaCungCap`; xóa gọi `getSoPhieuNhapTheoNCC` → xác nhận nêu rõ "ẩn khỏi danh sách nhưng vẫn giữ lịch sử phiếu nhập" nếu có phiếu, rồi `deleteNhaCungCap` (xóa mềm); bắt `SqlException` 2627/2601.
- **`frmNhapThuoc`:** `lblTieuDe`, `lblMaPN`; thông tin phiếu (`txtNhanVien` readonly = `frmMain.TenNV`, `dtpNgayNhap`, `cb_NhaCungCap`, `txtGhiChu`); khung thêm dòng (`cb_Thuoc`, `txtSoLo`, `dtpHanSuDung`, `nudSoLuong`, `txtGiaNhap`, `btnThemVaoPhieu`, `btnXoaDong`); `dgvChiTietNhap` bind `DataTable` tạm có cột `MaThuoc, TenThuoc, SoLo, HanSuDung, SoLuongNhap, GiaNhap` + cột biểu thức `ThanhTien = SoLuongNhap * GiaNhap`; chặn trùng khóa `(MaThuoc, SoLo, HanSuDung)`; `lblTongTienNhap` 14pt Bold tự cộng dồn; `btnHoanTatNhap` in đậm gọi `PhieuNhap.nhapKho` (transaction), sau khi lưu xóa giỏ, cập nhật `getMaPNMoi`, nạp lại NCC/thuốc; bắt `ArgumentException`/`InvalidOperationException`/`SqlException`.
- **`frmLichSuNhap`:** `lblTieuDe`; `grpBoLoc` (`dtpTuNgay`, `dtpDenNgay`, `btnLoc`, `btnLamMoi`, mặc định từ ngày đầu tháng trước đến hôm nay để thấy dữ liệu mẫu); `SplitContainer` ngang: trên `dgvPhieuNhap` (`getDSPhieuNhap`, hiển thị `TenNCC` snapshot), dưới `dgvChiTietPhieuNhap` (`getChiTietPhieuNhap`); `CellClick` phiếu → nạp chi tiết; định dạng ngày/tiền; không in.
- **`frmBanThuoc`:** `lblTieuDe`; `SplitContainer` dọc (~45/55, `FixedPanel = Panel1`, `SplitterDistance = 466`); trái: `txtTimKiem`, `cb_LocCheDo` (Tất cả/BHYT/Dịch vụ), `dgvThuocKhaDung` (`getDSThuocKhaDung`; lọc BHYT/Dịch vụ do BLL bao gồm `Cả hai`; ẩn cột nội bộ `MaLoai`), `nudSoLuongMua`, `btnThemVaoGio`; phải: `dgvGioHang` (ẩn `MaThuoc`/`HanSuDung`; hiển thị Mã lô, Tên thuốc, Chế độ, Số lô xuất, Đơn giá bán, Số lượng, Thành tiền), `cb_PhuongThuc` (Tiền mặt/Chuyển khoản), `btnXoaDongGio`, `lblTongTien` 16pt Bold `DarkRed`, `btnThanhToan` in đậm. Giỏ dùng `DataTable` cột `MaLo, MaThuoc, TenThuoc, CheDoBHYT, SoLo, HanSuDung, DonGiaBan, SoLuongBan, ThanhTien` từ `getDSLoFEFO`; thêm cùng thuốc nhiều lần → tính tổng số lượng thuốc trong giỏ, gọi lại `getDSLoFEFO(maThuoc, tổng)` rồi thay các dòng cũ của thuốc (giữ giỏ cũ nếu lỗi); thanh toán gọi `getMaHDMoi` + `thanhToan`, sau thành công xóa giỏ, làm mới thuốc khả dụng; bắt `ArgumentException`/`InvalidOperationException`/`SqlException`; không in hóa đơn.
- **`frmThongKe`:** `lblTieuDe`; `TabControl` 2 tab: **Lịch sử đơn hàng** (`dtpTuNgay`/`dtpDenNgay`/`btnLoc`; `SplitContainer` ngang: `dgvHoaDon` trên, `dgvChiTietHoaDon` dưới; `CellClick` hóa đơn → nạp chi tiết) và **Thống kê doanh thu** (`dtpTuNgayTK`/`dtpDenNgayTK`/`btnThongKe`; 3 nhãn 14pt Bold `lblTongSoHoaDon`, `lblTongDoanhThu`, `lblTongLoiNhuan` từ `thongKeTongQuan`; `dgvThongKeTheoNgay` từ `thongKeTheoNgay`); mặc định lọc từ ngày đầu tháng trước đến hôm nay; không in báo cáo.
- **`frmMain`:** thay 5 placeholder `ThongBaoChuaXayDung(...)` bằng `MoFormCon(new frmNhaCungCap()/frmNhapThuoc()/frmLichSuNhap()/frmBanThuoc()/frmThongKe())`; xóa hàm placeholder; giữ nguyên `ApDungPhanQuyenMenu`/`KiemTraQuyen`.
- **`.csproj`:** giữ nguyên SDK-style (không `EnableDefaultCompileItems`, không liệt kê `<Compile Include>`); mọi file `.cs` mới tự được gom khi build. Đã thử liệt kê tường minh 27 file rồi bỏ lại theo yêu cầu của anh/chị (2026-12-17); build sau khi bỏ → 0 lỗi/0 cảnh báo.
- **Kiểm tra:** (1) build `dotnet build QuanLyKhoThuoc.sln -c Debug` → **0 lỗi/0 cảnh báo**; (2) rà soát tĩnh: không chuỗi SQL trong GUI, `AutoScaleMode.None`, font Segoe UI 16/11/10/14pt, nút cao 35, lưới header 34/row 30, file UTF-8 BOM + CRLF, `frmMain` không còn placeholder; (3) harness UI + ghi trên bản sao DB `QL_KhoThuocPhongKham_Test` (MessageBox tự động đóng) → **152/152 PASS**: NCC (thêm/tìm/chọn/sửa/xóa mềm có giữ phiếu nhập/khôi phục mã đã xóa/trùng mã), Nhập thuốc (DataTable tạm, chặn trùng, xóa dòng, tổng tiền, lưu PN003 + snapshot NCC + tạo lô mới), Lịch sử nhập (3 phiếu, chi tiết PN001 8 dòng/PN003 1 dòng, lọc hôm nay, làm mới), Bán thuốc (lọc BHYT/Dịch vụ gồm `Cả hai`, tìm kiếm, FEFO 70 → L002 60 + L003 10, thêm cùng thuốc → 75 → L002 60 + L003 15, xóa dòng, thanh toán HD003 350.000đ, tồn L002=0/L003=140, giỏ/tổng tiền reset), Thống kê (3 hóa đơn, doanh thu 770.000, lợi nhuận 241.000, lọc hôm nay 1 HĐ/350.000/105.000), `frmMain` (admin mở đủ 7 form, dược sĩ chỉ mở Bán thuốc/Thống kê, nút khóa không mở form); (4) DB thật chỉ đọc, dữ liệu nghiệp vụ không đổi (3 NCC, 2 phiếu nhập, 2 hóa đơn, 15 lô, 10 thuốc); đã `DROP` DB test và xóa harness tạm. **Chưa kiểm tra:** chưa thao tác chuột trực tiếp trên giao diện thật (các form được dựng bằng harness WinForms, MessageBox được auto-click), chưa bấm luồng trên DB thật (mọi thao tác ghi chỉ chạy trên bản sao). **Subagent:** 2 lần giao (cả 5 form, rồi 2 form) đều lỗi `TRANSPORT`, không ghi được file; lead trực tiếp hoàn thiện (mục 9).

---

## 7. Quy ước kỹ thuật & giao diện sẽ áp dụng

### Kiến trúc & SQL

- **3 lớp, không DTO/Entity, không Entity Framework/Dapper:**
  - `ThaotacCSDL` (DAL) chỉ lo kết nối và thực thi SQL.
  - `<TenBang>.cs` (BLL) nhận tham số rời/`DataTable` từ GUI, ghép SQL bằng `string.Format`, gọi `ThaotacCSDL`.
  - `frm<TenForm>.cs` (GUI) chỉ lấy dữ liệu từ control, gọi BLL, đổ `DataTable` lên `DataGridView`/`ComboBox`; **tuyệt đối không viết SQL trong Form**.
- Quy tắc chuỗi: tiếng Việt dùng `N'...'`; mã/ngày dùng `'...'`; số không bọc nháy đơn; escape `'` bằng `.Replace("'", "''")`; ngày luôn `.ToString("yyyy-MM-dd")`.
- `SELECT` cho ComboBox trả **cột Mã đầu tiên, cột Tên thứ hai**.
- Lưu nhiều bảng (nhập kho, thanh toán) bắt buộc dùng `List<string>` + `ExecuteTransaction`.
- Thao tác xóa cần kiểm tra ràng buộc khóa ngoại và báo lỗi thân thiện, không để ứng dụng crash.

### Phiên đăng nhập & sinh mã

- **Phiên đăng nhập (đã triển khai):** static `frmMain.MaNV`, `frmMain.TenNV`, `frmMain.VaiTro`; `frmDangNhap` gán sau khi đăng nhập thành công; các form con đọc lại. Không tạo thêm DTO.
- **Mã tự sinh (đã có trong BLL):** `PhieuNhap.getMaPNMoi()` → `PNxxx`, `HoaDon.getMaHDMoi()` → `HDxxx`, `LoThuoc.getMaLoMoi()` → `Lxxx`. Trong `PhieuNhap.nhapKho`, các lô mới của cùng phiếu được cấp `MaLo` tuần tự (`L016`, `L017`...) bằng max `L...` lấy một lần. `MaThuoc`, `MaLoai`, `MaNCC` do người dùng nhập.
- **Trùng lô khi nhập (đã chốt):** cộng `SoLuongTon` (kể cả lô đang tồn 0), giữ nguyên `GiaNhap` của lô hiện có; giá nhập thực tế vẫn lưu ở `ChiTietPhieuNhap`.
- **Phân quyền (đã triển khai, anh/chị đã xác nhận đúng ý):** `NhanVien.coQuyen(vaiTro, maChucNang)` quyết định; `frmMain.ApDungPhanQuyenMenu()` gán `Enabled` cho 7 nút menu (mặc định tất cả `false`; chỉ bật khi tài khoản được phép); `btn*_Click` còn kiểm tra lại `KiemTraQuyen`. `Quản lý kho` = tất cả 7 menu; `Dược sĩ bán thuốc` = `BanThuoc` + `ThongKe`; vai trò khác = khóa hết. Giữ phân quyền ở mức menu (không chặn thêm thao tác bên trong form). Giai đoạn 5 dùng `frmMain.MaNV`/`TenNV`/`VaiTro` khi lập phiếu/hóa đơn; muốn đổi quyền thì sửa mapping trong `NhanVien.coQuyen`.
- **API BLL cho GUI (đã sẵn sàng):**
  - `NhaCungCap`: `getDSNhaCungCap()` (chỉ `Deleted = 0`), `timKiemNhaCungCap(tuKhoa)`, `addNhaCungCap` (mã đã xóa mềm → khôi phục; trùng mã đang hoạt động → `ArgumentException`), `updateNhaCungCap`, `getSoPhieuNhapTheoNCC(maNCC)`, `deleteNhaCungCap` (xóa mềm `Deleted = 1`).
  - `PhieuNhap`: `getDSPhieuNhap(tuNgay, denNgay)` (cột `TenNCC` là snapshot tên NCC lúc nhập), `getChiTietPhieuNhap(maPN)`, `getMaPNMoi()`, `nhapKho(maPN, ngayNhap, maNV, maNCC, ghiChu, chiTiet)` — `chiTiet` cần cột `MaThuoc, SoLo, HanSuDung, SoLuongNhap, GiaNhap`; `nhapKho` tự lưu snapshot `TenNCC` và ném `ArgumentException` nếu NCC không tồn tại/đã xóa mềm.
  - `HoaDon`: `getDSHoaDon`, `getChiTietHoaDon`, `getMaHDMoi()`, `getDSLoFEFO(maThuoc, soLuong)`, `thanhToan(maHD, ngayLap, maNV, phuongThucTT, chiTiet)` — `chiTiet` cần cột `MaLo, SoLuongBan, DonGiaBan`; `thongKeTongQuan`, `thongKeTheoNgay`.
  - Dùng kèm: `Thuoc.getDSThuocKhaDung`, `LoThuoc.getMaLoMoi`, `NhanVien.dangNhap`, `NhanVien.coQuyen`.
- **Giỏ hàng POS (Giai đoạn 5):** khi thêm cùng thuốc nhiều lần, nên tính tổng số lượng thuốc đó trong giỏ rồi gọi lại `getDSLoFEFO(maThuoc, tongSoLuong)` và thay các dòng cũ của thuốc, để phân bổ lô luôn khớp tồn hiện tại. `thanhToan` sẽ gộp dòng trùng `MaLo`, kiểm tra lại hạn sử dụng/tồn kho và rollback nếu lỗi.
- **Xóa NCC & lịch sử:** NCC bị xóa mềm (`Deleted = 1`), ẩn khỏi `getDSNhaCungCap`/`timKiemNhaCungCap` nhưng vẫn còn trong DB; tên NCC lịch sử lấy từ snapshot `PhieuNhap.TenNCC` (không phụ thuộc NCC hiện tại/đổi tên), giá nhập lịch sử lấy từ `ChiTietPhieuNhap`; thêm lại đúng mã sẽ khôi phục. GUI Giai đoạn 5 nên gọi `getSoPhieuNhapTheoNCC` để cảnh báo "xóa sẽ ẩn khỏi danh sách nhưng giữ lịch sử" trước khi xóa mềm.
- **Giá nhập lịch sử:** `getChiTietPhieuNhap`/`getDSPhieuNhap` trả giá đã lưu tại thời điểm nhập; nhập bổ sung cùng lô không ghi đè giá cũ của phiếu cũ hay `LoThuoc.GiaNhap`.
- **Bắt lỗi ở GUI:** `nhapKho`/`thanhToan` có thể ném `ArgumentException`, `InvalidOperationException` hoặc `SqlException` (trong đó `nhapKho` ném `ArgumentException` nếu NCC không tồn tại/đã xóa mềm); `addNhaCungCap` ném `ArgumentException` khi trùng mã đang hoạt động; form cần `try/catch` để báo lỗi thân thiện, không để app crash. `frmThuoc` đã bắt `SqlException` 2627/2601 (trùng mã) và 547 (khóa ngoại).
- **Không in ấn (đã chốt):** không làm chức năng in hóa đơn/phiếu nhập; mọi dữ liệu chỉ đổ lên `DataGridView`/nhãn.
- **Chuỗi kết nối:** `DAL\ThaotacCSDL.cs` đã đổi sang `Data Source=.\SQLEXPRESS;Database=QL_KhoThuocPhongKham;Integrated Security=True` theo xác nhận; đã kết nối thật thành công (kiểm tra chỉ đọc). `skill.md` vẫn ghi `Data Source=.` nhưng không được sửa.

### Giao diện

- Chỉ dùng font **Segoe UI**; màu mặc định của Windows; không thư viện UI ngoài, không `OwnerDraw`/`Paint`.
- Tiêu đề form 16pt Bold; tiêu đề nhóm 11pt Bold; nhãn/ô nhập/nút 10pt; tiêu đề cột bảng 10pt Bold; dữ liệu bảng 10pt; tổng tiền 14–16pt Bold.
- Nút chuẩn cao 35px, rộng 110–135px; khoảng cách dòng nhập 35–40px; padding 12–15px; TextBox đơn dòng không kéo giãn chiều cao.
- `dgv`: `AutoSizeColumnsMode = Fill`, `SelectionMode = FullRowSelect`, `MultiSelect = false`, `ReadOnly = true`, `AllowUserToAddRows = false`, `RowHeadersVisible = false`; header cao 34, row cao 30.
- Màu cảnh báo duy nhất: `MistyRose` (quá hạn), `LightYellow` (sắp hết hạn ≤ 30 ngày); `lblTongTien` dùng `DarkRed`.
- Form chức năng nhúng vào `pnlContent` của `frmMain`; đặt tên control theo đúng `skill.md` (`txt...`, `dtp...`, `nud...`, `cb_...`, `btn...`, `dgv...`, `lbl...`, `grp...`).
- `frmThuoc` hai cột nhập; `frmNhapThuoc` lưới tạm; `frmLichSuNhap` `SplitContainer` ngang; `frmBanThuoc` `SplitContainer` dọc 45/55; `frmThongKe` `TabControl` 2 tab.

---

## 8. Cần xác nhận trước khi tiếp tục

Các câu hỏi trước đã được anh/chị chốt:

- **Phân quyền:** đúng ý — `Quản lý kho` = 7 menu; `Dược sĩ bán thuốc` = `Bán thuốc` + `Thống kê`; vai trò khác = khóa hết. Giữ phân quyền ở mức menu (không chặn thêm thao tác bên trong form).
- **NCC lịch sử:** đã lưu snapshot `PhieuNhap.TenNCC` tại thời điểm lập phiếu (mục 4.1, 5.3); DB thật đã `ALTER TABLE` + backfill; `getDSPhieuNhap` trả tên NCC lúc nhập.
- **In ấn:** không cần in hóa đơn/phiếu nhập; chỉ đổ dữ liệu lên `DataGridView`.

Còn lại:

1. **Nghiệm thu Giai đoạn 5:** kiểm tra 5 form mới (`frmNhaCungCap`, `frmNhapThuoc`, `frmLichSuNhap`, `frmBanThuoc`, `frmThongKe`), 5 placeholder đã được thay trong `frmMain`, `.csproj` giữ SDK-style, kết quả build/harness (mục 6 — Kết quả triển khai GĐ5, mục 10) và xác nhận kết thúc dự án.
2. **Tùy chọn (mặc định làm theo hiện tại nếu không có ý kiến khác):** giữ phân quyền ở mức menu (không chặn thao tác bên trong form); chỉ snapshot tên NCC (không thêm SĐT/địa chỉ NCC lịch sử); không in ấn.
3. **Môi trường:** workspace/bin đang Medium; nếu sandbox/ACL reset về Low, chạy `SuaLoiKetNoi.cmd` trước khi chạy app.

Giai đoạn 5 đã hoàn tất code và đang chờ nghiệm thu; không tự mở rộng phạm vi ngoài yêu cầu.

---

## 9. Sự cố & môi trường

- **Subagent Giai đoạn 1:** đã giao cho đúng một subagent local (`dev`). Subagent không xử lý được đặc tả: sau 2 lần gửi chỉ dẫn, nó chỉ ghi placeholder `"Updated file"` (12 byte) và trả lời lạc đề. Lead đã không mở thêm subagent nào khác mà trực tiếp ghi đè hoàn chỉnh `database.sql` để không chặn tiến độ. **Bài học:** luôn kiểm tra file thực tế trên đĩa; nếu subagent lỗi ở giai đoạn sau, báo anh/chị rõ trước khi xử lý tiếp.
- **Subagent Giai đoạn 3:** đã giao đúng một subagent local (`dev`) tạo `NhaCungCap.cs`, `PhieuNhap.cs`, `HoaDon.cs`. Subagent bị lỗi nhà cung cấp **RATE_LIMIT (HTTP 429) hai lần** (lần đầu giữa chừng sau khi viết sai kiến trúc; lần hai sau khi nhận chỉ dẫn sửa, không kịp ghi gì thêm), để lại `HoaDon.cs` không compile và file sai `BLL\ThaotacCSDL.cs`. Lead đã xóa file sai, trực tiếp viết lại/hoàn thiện cả 3 file, build và kiểm thử (mục 4.3–4.4).
- **Giai đoạn 4:** lead trực tiếp viết 4 form (+ `.Designer.cs`), phân quyền và `Deleted` (không giao subagent, do `dev` ở Giai đoạn 3 bị RATE_LIMIT và chưa ổn định). Đã chạy `ALTER TABLE dbo.NhaCungCap ADD Deleted ...` trên DB thật (lần đầu gộp `ALTER` + `SELECT` trong cùng batch bị lỗi compile `Invalid column name 'Deleted'`; chạy tách batch thành công). Đã kiểm thử bằng harness (mục 5.4); chưa chạy app ở chế độ tương tác đầy đủ.
- **Subagent Giai đoạn 5:** đã giao 2 lần — (1) một subagent cho cả 5 form, (2) một subagent cho 2 form đầu (`frmNhaCungCap`, `frmNhapThuoc`) — nhưng cả hai đều thất bại mã **TRANSPORT** ngay khi bắt đầu, không để lại thông điệp/file nào (đã kiểm tra thư mục `GUI` và `.csproj` không đổi). Lead trực tiếp viết 5 form + `.Designer.cs`, sửa `frmMain`, giữ nguyên `.csproj` (SDK-style tự gom), build và chạy harness 152/152 PASS trên bản sao DB. Đã xóa DB test + harness tạm.
- **Lỗi đăng nhập error 26 (sau checkpoint, đã sửa):** chi tiết ở mục 5.6. Nguyên nhân: workspace `D:\webbe\LTUD` bị gán **Low integrity** (sandbox/ACL của DSH trước đó) → `QuanLyKhoThuoc.exe` chạy ở Low integrity → SQL client không kết nối được `.\SQLEXPRESS` (bằng chứng: `whoami /groups` của tiến trình chạy từ workspace là Low, bản copy ra `C:` là Medium; chạy từ workspace kể cả qua Task Scheduler vẫn lỗi; copy ra `C:` đăng nhập thành công). Anh/chị đã đặt lại **Medium** cho workspace + `bin`/`obj`; lead thêm `SuaLoiKetNoi.cmd`; kiểm tra lại: build 0 lỗi, chạy thật exe trong workspace đăng nhập `admin/123456` → `frmMain` OK. **Lưu ý:** nếu sandbox/ACL reset workspace về Low, chạy `SuaLoiKetNoi.cmd` trước khi chạy app.
- **Snapshot NCC (sau khi chốt yêu cầu):** đã chạy `ALTER TABLE dbo.PhieuNhap ADD TenNCC NVARCHAR(150) NULL` + backfill PN001/PN002 trên DB thật; cập nhật `database.sql` (413 dòng, SHA-256 `138466B3EFE75A879A45A66203DD70443AE1ED843B9FDDE62EA4C1594213BA20`); `PhieuNhap.nhapKho` lưu snapshot `TenNCC` và chặn NCC không tồn tại/đã xóa mềm; `getDSPhieuNhap` dùng `ISNULL(p.TenNCC, c.TenNCC)`. Kiểm thử **27/27 PASS** trên bản sao DB; DB thật không đổi dữ liệu nghiệp vụ (chỉ thêm cột + backfill).
- **Quyền Windows:** PowerShell ban đầu bị chặn quyền tại `D:\webbe\LTUD`. Đã chạy lệnh sửa quyền có phê duyệt: chỉ thêm quyền toàn quyền cho tài khoản đang đăng nhập trên thư mục này; không đổi nội dung/chủ sở hữu file; đã xác minh lại quyền ghi. Báo cáo: `D:\webbe\acl-recovery\acl-report-71e378c8beb74d2691fd6923faba23b1.jsonl`. Bản sao lưu/khôi phục: `D:\webbe\acl-recovery\acl-backup-e4e0a039c98d4400ab10248a16fc410c.json.ps1`.
- **Công cụ hiện có:** `dotnet` SDK 10.0.402 (đã build thành công project `net48` WinForms), `sqlcmd` (ODBC 17 — phiên này chạy được với `-S .\SQLEXPRESS -E`), `SqlLocalDB`; Visual Studio Community đã cài (MSBuild nằm trong thư mục Visual Studio; `msbuild` không có trên PATH). Service SQL Server đang chạy: `MSSQL$SQLEXPRESS`; không thấy instance mặc định.
- **Chuỗi kết nối:** `DAL\ThaotacCSDL.cs` đã đổi sang `Data Source=.\SQLEXPRESS;Database=QL_KhoThuocPhongKham;Integrated Security=True` theo xác nhận; harness chỉ đọc qua đúng DAL kết nối thành công tới `LAPTOP-PI5HJ2KQ\SQLEXPRESS` / `QL_KhoThuocPhongKham` (20/20 PASS ở GĐ3; 84/84 PASS UI ở GĐ4). `skill.md` vẫn ghi `Data Source=.` nhưng không được sửa.
- **Trạng thái kiểm thử:** build C# thành công 0 lỗi/0 cảnh báo; CSDL đã được anh/chị chạy thành công trên SSMS. Kiểm thử runtime: **245/245** (bản sao, Giai đoạn 3), **49/49** (bản sao, Giai đoạn 3 điều chỉnh + Giai đoạn 4 BLL: Deleted/khôi phục/phân quyền/đăng nhập), **20/20** (DB thật, chỉ đọc ở GĐ3), **84/84** (DB thật, chỉ đọc: dựng 4 form, phân quyền, lọc/màu/font GĐ4), **6/6** (DB thật, chỉ đọc: luồng đăng nhập `frmDangNhap` → `frmMain`), **27/27** (bản sao DB tạo từ `database.sql` mới: snapshot NCC + giữ lịch sử khi đổi tên/xóa mềm + hồi quy FEFO/thống kê), **152/152** (bản sao DB `QL_KhoThuocPhongKham_Test` tạo từ `database.sql`, GĐ5: 5 form mới + `frmMain`, có thao tác ghi NCC/nhập kho/thanh toán, FEFO tách lô, lọc `Cả hai`, xóa mềm/khôi phục NCC, phân quyền; MessageBox được harness tự động đóng). **Chạy thật app trong workspace:** sau khi đặt integrity label Medium, đăng nhập `admin/123456` mở được `frmMain` (7 menu, "Nguyễn Văn An / Quản lý kho"). DB thật `QL_KhoThuocPhongKham` không bị ghi dữ liệu nghiệp vụ (vẫn 2 phiếu nhập, 2 hóa đơn, 15 lô, 10 thuốc, 3 NCC `Deleted=0`); chỉ thêm cột `Deleted`, `TenNCC` + backfill snapshot 2 phiếu mẫu. Đã `DROP` DB test, xóa harness và các file chẩn đoán tạm (`_diag*`, thư mục temp). **Chưa kiểm tra:** chưa thao tác chuột thực tế trên giao diện (các form GĐ5 dựng bằng harness, MessageBox auto-click), chưa bấm các luồng CRUD của 4 form GĐ4 có `MessageBox` qua GUI, chưa test đăng nhập sai qua form; chưa test thao tác ghi trên DB thật.

Nếu cần hoàn tác thay đổi quyền Windows:

```powershell
pwsh -NoProfile -File 'D:\webbe\acl-recovery\acl-backup-e4e0a039c98d4400ab10248a16fc410c.json.ps1' -Path 'D:\webbe\LTUD' -AllowRoot 'D:\webbe\LTUD' -Restore 'D:\webbe\acl-recovery\acl-backup-e4e0a039c98d4400ab10248a16fc410c.json'
```

> Lệnh trên chỉ hoàn tác ACL; **không** hoàn tác nhãn integrity Medium đã đặt cho workspace/bin (nếu cần đặt lại Medium, chạy `SuaLoiKetNoi.cmd`).

---

## 10. Tổng hợp sau mỗi giai đoạn

> Mục này **bắt buộc cập nhật sau mỗi giai đoạn** (tại checkpoint), theo quy tắc ở mục 1. Mỗi giai đoạn gồm: **Đã làm**, **Kiểm tra**, **Sẽ làm tiếp**, **Cần xác nhận**. Với giai đoạn chưa thực hiện, ghi rõ kế hoạch sẽ làm.

### Giai đoạn 1 — `database.sql` (hoàn tất, đã xác nhận chạy)

- **Đã làm:** tạo [database.sql](database.sql) gồm 9 bảng, 9 PK, 9 FK, 3 UQ, 4 index và dữ liệu mẫu; kiểm tra tĩnh toàn bộ script (mục 2).
- **Kiểm tra:** anh/chị đã chạy thành công trên SSMS; lead chưa tự chạy lại. Không có lỗi runtime nào báo lại.
- **Sẽ làm tiếp:** Giai đoạn 2 — tạo project, DAL và BLL Hệ thống & Kho.
- **Cần xác nhận:** không còn.

### Giai đoạn 2 — DAL + BLL Hệ thống & Kho (hoàn tất; đã chuyển sang Giai đoạn 3)

- **Đã làm:** tạo solution/project `QuanLyKhoThuoc` (net48, WinForms, SDK-style), `Program.cs` tạm, `ThaotacCSDL.cs` và 4 lớp BLL `NhanVien.cs`, `LoaiThuoc.cs`, `Thuoc.cs`, `LoThuoc.cs`; chi tiết file/hàm ở mục 3.
- **Kiểm tra:** `dotnet build QuanLyKhoThuoc.sln -c Debug` thành công 0 lỗi/0 cảnh báo; đã rà SQL tĩnh (escape, `N'...'`, `LIKE`, `ORDER BY`, điều kiện tồn/chưa hết hạn); **chưa test runtime** ứng dụng/BLL ở thời điểm Giai đoạn 2; `sqlcmd` báo lỗi ODBC 17 nên chưa đối chiếu SQL thật (mục 3.3, 9). Sang Giai đoạn 3, `sqlcmd` đã chạy được trên `.\SQLEXPRESS`.
- **Sẽ làm tiếp:** Giai đoạn 3 — tạo `NhaCungCap.cs`, `PhieuNhap.cs` (nhập kho bằng transaction, cấp `MaLo` tuần tự), `HoaDon.cs` (FEFO, thanh toán bằng transaction, thống kê doanh thu/lợi nhuận); sau đó kiểm tra SQL, logic FEFO/transaction, đối chiếu dữ liệu mẫu và build. **(Đã hoàn tất — xem mục Giai đoạn 3 dưới đây.)**
- **Cần xác nhận:** không còn (đã chốt chuỗi kết nối `.\SQLEXPRESS` ở Giai đoạn 3).

### Giai đoạn 3 — BLL Nhập & Bán (hoàn tất; đã chuyển sang Giai đoạn 4)

- **Đã làm:** tạo `BLL\NhaCungCap.cs`, `BLL\PhieuNhap.cs`, `BLL\HoaDon.cs` (chi tiết hàm ở mục 4.1): CRUD NCC; nhập kho bằng `List<string>` + `ExecuteTransaction` (lô trùng cộng tồn, lô mới cấp `MaLo` tuần tự); FEFO `getDSLoFEFO` (bỏ lô quá hạn/hết hàng, tách lô); thanh toán bằng `ExecuteTransaction` (gộp lô trùng, kiểm tra hạn/tồn, trừ kho trong cùng transaction); thống kê tổng quan và theo ngày. Subagent `dev` được giao tạo 3 file nhưng bị RATE_LIMIT 2 lần; lead kiểm tra file thực tế và hoàn thiện trực tiếp (mục 4.4, 9). **Điều chỉnh theo xác nhận của anh/chị:** đổi `DAL\ThaotacCSDL.cs` sang `Data Source=.\SQLEXPRESS`; thêm `getSoPhieuNhapTheoNCC`; giữ giá nhập lịch sử trong `ChiTietPhieuNhap`, không ghi đè `LoThuoc.GiaNhap` khi nhập trùng lô. Hành vi xóa NCC được chuyển sang **xóa mềm** (`Deleted`) ở Giai đoạn 4 (mục 5.3) để vẫn giữ lịch sử phiếu nhập.
- **Kiểm tra:** build `dotnet build QuanLyKhoThuoc.sln -c Debug` → 0 lỗi/0 cảnh báo; rà soát tĩnh SQL/escape/ngày/BOM/transaction; kiểm thử runtime trên bản sao `QL_KhoThuocPhongKham_Test` → **245/245 PASS** (FEFO tách lô, gộp lô trùng, rollback transaction khi lỗi FK/PK, chặn lô hết hạn/vượt tồn/sai phương thức, đối chiếu thống kê với dữ liệu mẫu) và **49/49 PASS** cho phần điều chỉnh GĐ3 (giữ lịch sử PN001/giá 3500, nhập bổ sung lô L002 giá 3600.75 → L002.GiaNhap vẫn 3500, PN003 lưu 3600.75, lô mới L016; hành vi chặn xóa NCC lúc đó đã được thay bằng xóa mềm ở GĐ4); **20/20 PASS** trên DB thật qua đúng DAL mới (chỉ đọc, kết nối `LAPTOP-PI5HJ2KQ\SQLEXPRESS`). DB thật không bị ghi; đã xóa DB test + harness. **Chưa kiểm tra (ở thời điểm GĐ3):** chưa có form GUI; chưa test thao tác ghi trên DB thật.
- **Sẽ làm tiếp:** Giai đoạn 4 — **đã hoàn tất** (xem mục Giai đoạn 4).
- **Cần xác nhận:** không còn (đã chuyển sang Giai đoạn 4).

### Giai đoạn 4 — GUI Khung chính & Kho + phân quyền + NCC Deleted + snapshot NCC (hoàn tất; đã sửa lỗi đăng nhập, đã chuyển sang GĐ5)

- **Đã làm:** tạo `GUI\frmDangNhap`, `frmMain`, `frmThuoc`, `frmLoThuoc` (kèm `.Designer.cs`); cập nhật `Program.cs` khởi động `frmDangNhap`; phân quyền menu theo tài khoản (`NhanVien.coQuyen` + `frmMain.ApDungPhanQuyenMenu`/`KiemTraQuyen`); thêm cột `NhaCungCap.Deleted` vào `database.sql` + `ALTER TABLE` DB thật; BLL NCC xóa mềm/khôi phục/lọc `Deleted = 0`; form không chứa SQL. Chi tiết mục 5. **Sau checkpoint:** anh/chị tinh chỉnh `frmDangNhap` (bắt `SqlException` riêng + `LayThongBaoLoiSQL`, tách `MoFormChinh`), đặt lại integrity label **Medium** cho workspace/bin để sửa lỗi đăng nhập error 26; lead thêm `SuaLoiKetNoi.cmd` và kiểm tra lại (mục 5.6). **Bổ sung theo chốt yêu cầu:** snapshot `PhieuNhap.TenNCC` (ALTER DB thật + backfill; `nhapKho` lưu snapshot, chặn NCC đã xóa; `getDSPhieuNhap` trả tên lúc nhập; `database.sql` cập nhật 413 dòng).
- **Kiểm tra:** build 0 lỗi/0 cảnh báo; rà soát tĩnh (không SQL trong form, không thư viện UI ngoài, font/màu/kích thước); harness BLL trên bản sao DB → **49/49 PASS** (xóa mềm/khôi phục NCC, giữ lịch sử/giá nhập, trùng mã, phân quyền, đăng nhập, FEFO/thống kê); harness UI trên DB thật (chỉ đọc) → **84/84 PASS** (dựng 4 form, phân quyền admin/duocsi/vai trò lạ, bố cục 1280×760, font/nút/lưới, lọc `frmThuoc`, màu + lọc `frmLoThuoc`); luồng đăng nhập thật → **6/6 PASS** (`frmDangNhap` → `frmMain`, gán phiên, ẩn form đăng nhập, đóng main thì tự thoát); snapshot NCC → **27/27 PASS** (bản sao DB: đổi tên/xóa mềm NCC vẫn giữ tên lúc nhập, chặn NCC đã xóa, hồi quy FEFO/thống kê); **chạy thật app trong workspace** sau khi sửa integrity label → đăng nhập `admin/123456` mở `frmMain` OK; `SuaLoiKetNoi.cmd` chạy OK; DB thật không bị ghi dữ liệu nghiệp vụ; đã `DROP` DB test, xóa harness + file chẩn đoán tạm. **Chưa kiểm tra (ở thời điểm GĐ4):** chưa bấm các luồng CRUD có `MessageBox` qua GUI, chưa test đăng nhập sai qua form; 5 menu GĐ5 còn là placeholder (đã được thay bằng form thật ở GĐ5).
- **Sẽ làm tiếp:** Giai đoạn 5 — **đã hoàn tất code** (xem mục Giai đoạn 5 dưới đây).
- **Cần xác nhận:** đã được xác nhận để chuyển sang GĐ5; các câu hỏi phân quyền/snapshot NCC/in ấn đã chốt (mục 8).

### Giai đoạn 5 — GUI Nhập, Bán POS & Thống kê (hoàn tất code; chờ nghiệm thu)

- **Đã làm:** tạo 5 cặp file `GUI\frmNhaCungCap`, `frmNhapThuoc`, `frmLichSuNhap`, `frmBanThuoc`, `frmThongKe` (`.cs` + `.Designer.cs`, không `.resx`); thay 5 placeholder trong `frmMain` bằng `MoFormCon`; giữ nguyên `.csproj` SDK-style nên file `.cs` mới tự động được gom khi build (đã thử liệt kê tường minh rồi bỏ theo yêu cầu); giữ phân quyền menu và `frmMain.MaNV/TenNV/VaiTro`; không in ấn — chỉ đổ lưới/nhãn. Chi tiết file/hành vi ở mục 6 — "Kết quả triển khai Giai đoạn 5". Subagent giao 2 lần đều lỗi `TRANSPORT`, lead trực tiếp hoàn thiện (mục 9).
- **Kiểm tra:** build `dotnet build QuanLyKhoThuoc.sln -c Debug` → **0 lỗi/0 cảnh báo**; rà soát tĩnh: GUI không có chuỗi SQL, `.csproj` giữ SDK-style (không liệt kê thủ công), `AutoScaleMode.None`, font Segoe UI đúng phân cấp, nút cao 35, header lưới 34/row 30, file UTF-8 BOM + CRLF, `frmMain` không còn placeholder; harness UI + ghi trên bản sao `QL_KhoThuocPhongKham_Test` (tạo từ `database.sql`; MessageBox auto-click) → **152/152 PASS** (chi tiết các luồng ở mục 6 — Kết quả triển khai GĐ5); DB thật chỉ đọc, dữ liệu nghiệp vụ không đổi (3 NCC, 2 phiếu nhập, 2 hóa đơn, 15 lô, 10 thuốc); đã `DROP` DB test và xóa harness tạm. **Chưa kiểm tra:** chưa thao tác chuột thực tế trên giao diện thật (form dựng bằng harness, MessageBox tự động đóng), chưa test ghi trên DB thật.
- **Sẽ làm tiếp:** không còn hạng mục code theo kế hoạch 5 giai đoạn; chờ anh/chị nghiệm thu, chỉ chỉnh sửa nếu có phản hồi.
- **Cần xác nhận:** nghiệm thu Giai đoạn 5 (5 form mới, `frmMain`, `.csproj`, build + harness 152/152) và xác nhận kết thúc dự án.
