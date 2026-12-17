---
name: Xuat_nhap_kho_thuoc
description: Quy chuẩn toàn diện về thiết kế giao diện Windows Forms (màu mặc định, chuẩn font/kích thước) và kiến trúc lập trình 3 lớp ADO.NET không DTO (chuẩn giáo trình) cho đồ án sinh viên CNTT về hệ thống Quản lý Kho - Nhập - Bán thuốc phòng khám.
---

# Quy Chuẩn Giao Diện WinForms & Kiến Trúc Code 3 Lớp ADO.NET (Quản Lý Kho Thuốc Phòng Khám)

---

## 1. Triết Lý Thiết Kế Giao Diện (UI Philosophy)
- **Giữ nguyên màu sắc mặc định của Windows:** Không sử dụng thư viện giao diện bên thứ ba (Guna, Bunifu, DevExpress...), không tự phối bảng màu phức tạp, không vẽ lại control (`OwnerDraw`/`Paint`). Giữ nguyên `BackColor` và `ForeColor` mặc định của Form và Control (`SystemColors.Control`, `SystemColors.Window`, `SystemColors.ControlText`).
- **Tập trung vào Font chữ, Kích thước chữ và Khoảng cách:** Tạo sự sạch sẽ, thẳng hàng và dễ đọc bằng cách đồng bộ một kiểu chữ duy nhất, phân cấp cỡ chữ rõ ràng và căn lề đều nhau.
- **Ngoại lệ duy nhất về màu sắc (phục vụ cảnh báo nghiệp vụ):**
  - Trên bảng quản lý Lô thuốc (`dgvLoThuoc`), tô nền nhẹ cho các dòng cảnh báo hạn sử dụng (HSD):
    - Thuốc **đã hết hạn**: `Color.MistyRose` (đỏ nhạt).
    - Thuốc **sắp hết hạn** (còn dưới 30 ngày): `Color.LightYellow` (vàng nhạt).
  - Nhãn hiển thị **Tổng tiền thanh toán** ở màn hình bán thuốc dùng `ForeColor = Color.DarkRed` kết hợp chữ in đậm để dễ quan sát.

---

## 2. Quy Chuẩn Font Chữ & Kích Thước (Typography)
Sử dụng duy nhất font **`Segoe UI`** cho toàn bộ ứng dụng (hiển thị tiếng Việt có dấu sắc nét và có sẵn trên mọi máy Windows).

| Thành phần giao diện | Control điển hình | Font Family | Kích thước (Size) | Kiểu chữ (Style) |
| :--- | :--- | :--- | :--- | :--- |
| **Tiêu đề Form / Màn hình** | `lblTieuDe` | `Segoe UI` | `16pt` – `18pt` | `Bold` |
| **Tiêu đề khung nhóm** | `GroupBox`, `lblNhom` | `Segoe UI` | `11pt` | `Bold` |
| **Nhãn nhập liệu thông thường** | `Label` | `Segoe UI` | `10pt` | `Regular` |
| **Ô nhập liệu & Chọn lựa** | `TextBox`, `ComboBox`, `DateTimePicker`, `NumericUpDown` | `Segoe UI` | `10pt` | `Regular` |
| **Nút bấm chức năng thường** | `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi` | `Segoe UI` | `10pt` | `Regular` |
| **Nút bấm hành động chính** | `btnLuu`, `btnHoanTatNhap`, `btnThanhToan` | `Segoe UI` | `10pt` | `Bold` |
| **Tiêu đề cột bảng dữ liệu** | `DataGridView.ColumnHeadersDefaultCellStyle` | `Segoe UI` | `10pt` | `Bold` |
| **Dữ liệu trong bảng** | `DataGridView.DefaultCellStyle` | `Segoe UI` | `10pt` | `Regular` |
| **Tổng tiền / Số liệu nổi bật** | `lblTongTien` | `Segoe UI` | `14pt` – `16pt` | `Bold` |

---

## 3. Quy Chuẩn Kích Thước Control & Bố Cục Form (Layout)
- **Kích thước Form:**
  - Form chính (`frmMain`): `1280 x 760` (`StartPosition = CenterScreen`), chia 2 phần bằng `Panel`: menu điều hướng bên trái (`Width = 220`, dùng các `Button` xếp dọc `Dock = Top`, cao `45px`) và vùng hiển thị nội dung bên phải (`pnlContent`, `Dock = Fill`).
  - Các Form chức năng con nhúng vào `pnlContent` với thuộc tính `TopLevel = false`, `FormBorderStyle = FormBorderStyle.None`, `Dock = DockStyle.Fill`.
- **Kích thước Control & Khoảng cách:**
  - Chiều cao `TextBox`, `ComboBox`, `DateTimePicker`, `NumericUpDown`: tự động theo font `10pt` (khoảng `27px – 29px`). Không kéo giãn chiều cao `TextBox` đơn dòng.
  - Kích thước `Button` chuẩn: `Width = 110` đến `135`, `Height = 35`.
  - Khoảng cách giữa các dòng nhập liệu theo chiều dọc: `35px – 40px`. Khoảng cách từ mép Form/GroupBox vào control (`Padding`): `12px – 15px`.
- **Hàm cấu hình giao diện chuẩn đặt trong mọi Form (`CaiDatGiaoDienChuan()`):**
  ```csharp
  private void CaiDatGiaoDienChuan(DataGridView dgv)
  {
      this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
      if (lblTieuDe != null)
          lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

      dgv.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
      dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
      dgv.ColumnHeadersHeight = 34;
      dgv.RowTemplate.Height = 30;
      dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
      dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
      dgv.MultiSelect = false;
      dgv.ReadOnly = true;
      dgv.AllowUserToAddRows = false;
      dgv.RowHeadersVisible = false;
  }
  ```

---

## 4. Kiến Trúc "3 Lớp" Chuẩn Giáo Trình (Không Dùng DTO/Entity)

Dự án được tổ chức thành 3 tầng độc lập trong cùng một Project, **không sử dụng Entity Framework, Dapper, và không tạo các lớp DTO/Entity chứa thuộc tính `get; set;`**:

| Tầng | Tên file / Class | Vai trò & Trách nhiệm |
| :--- | :--- | :--- |
| **Tầng Dữ liệu (DAL)** | `ThaotacCSDL.cs` *(Duy nhất 1 file)* | Quản lý chuỗi kết nối (`SqlConnection`) và cung cấp các phương thức tổng quát thực thi SQL thô: `Execute(sqlStr)`, `ExecuteNonQuery(strSQL)` (và `ExecuteTransaction(List<string> sqlList)` khi lưu nhiều bảng cùng lúc). Không chứa nghiệp vụ của bất kỳ bảng nào. |
| **Tầng Nghiệp vụ (BLL)** | `<TenBang>.cs` *(VD: `Thuoc.cs`, `LoaiThuoc.cs`, `LoThuoc.cs`, `NhaCungCap.cs`, `PhieuNhap.cs`, `HoaDon.cs`, `NhanVien.cs`)* | Khai báo đối tượng `ThaotacCSDL db` bên trong. Tiếp nhận tham số rời từ giao diện, ghép câu lệnh SQL bằng `string.Format` và gọi `db` thực thi. |
| **Tầng Trình bày (GUI)** | `frm<TenForm>.cs` *(VD: `frmThuoc.cs`, `frmLoThuoc.cs`, `frmNhapThuoc.cs`, `frmBanThuoc.cs`)* | Khai báo đối tượng của tầng nghiệp vụ, lấy dữ liệu từ Control trên Form truyền thẳng vào các hàm của lớp nghiệp vụ và đổ `DataTable` lên `DataGridView` / `ComboBox`. **Tuyệt đối không viết câu SQL trên Form.** |

### Luồng đi của dữ liệu
* **Chiều ghi:** `Form (GUI)` $\rightarrow$ `Lớp nghiệp vụ (<TenBang>)` $\rightarrow$ `ThaotacCSDL` $\rightarrow$ `SQL Server`.
* **Chiều đọc:** `SQL Server` $\rightarrow$ `ThaotacCSDL.Execute()` trả về `DataTable` $\rightarrow$ `Lớp nghiệp vụ` $\rightarrow$ Gán vào `.DataSource` của `DataGridView` / `ComboBox`.

### Quy ước đặt tên (Naming Conventions)
1. **Tên Class & Phương thức:**
   - Class kết nối chung: `ThaotacCSDL`
     - Truy vấn (`SELECT`): `public DataTable Execute(string sqlStr)`
     - Cập nhật (`INSERT`, `UPDATE`, `DELETE`): `public void ExecuteNonQuery(string strSQL)`
     - Cập nhật nhiều lệnh an toàn (Giao dịch): `public void ExecuteTransaction(List<string> dsSql)`
   - Class đối tượng nghiệp vụ (đặt trùng tên bảng trong CSDL, VD: `Thuoc`, `LoThuoc`, `PhieuNhap`, `HoaDon`):
     - Lấy danh sách: `getDS<TenBang>()` $\rightarrow$ Trả về `DataTable` *(VD: `getDSThuoc()`, `getDSLoaiThuoc()`)*
     - Tìm kiếm / Lọc: `timKiem<TenBang>(...)` hoặc `loc<TenBang>(...)` $\rightarrow$ Trả về `DataTable`
     - Thêm mới: `add<TenBang>(tham_so_1, tham_so_2, ...)` $\rightarrow$ Kiểu `void`
     - Sửa / Cập nhật: `update<TenBang>(tham_so_1, tham_so_2, ...)` $\rightarrow$ Kiểu `void`
     - Xóa: `delete<TenBang>(khoa_chinh)` $\rightarrow$ Kiểu `void`
2. **Tên Form & Control trên Giao diện:**
   - **Form:** `frm` + Tên chức năng *(VD: `frmMain`, `frmThuoc`, `frmLoThuoc`, `frmNhapThuoc`, `frmBanThuoc`, `frmThongKe`)*.
   - **TextBox:** `txt` + Tên trường *(VD: `txtMaThuoc`, `txtTenThuoc`, `txtHoatChat`, `txtGiaBan`, `txtTimKiem`)*.
   - **DateTimePicker:** `dtp` + Tên trường *(VD: `dtpHanSuDung`, `dtpNgayNhap`)*.
   - **NumericUpDown:** `nud` + Tên trường *(VD: `nudSoLuong`)*.
   - **ComboBox:** `cb_` + Tên đối tượng *(VD: `cb_LoaiThuoc`, `cb_CheDo`, `cb_DonViTinh`, `cb_NhaCungCap`)*.
   - **Button:** `btn` + Chức năng *(VD: `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi`, `btnHoanTat`, `btnThanhToan`)*.
   - **DataGridView:** `dgv` + Tên đối tượng *(VD: `dgvThuoc`, `dgvLoThuoc`, `dgvChiTiet`)*.
   - **Label & GroupBox:** `lbl` + Tên *(VD: `lblTieuDe`, `lblTongTien`)*; `grp` + Tên *(VD: `grpThongTin`, `grpDanhSach`)*.

---

## 5. Quy Tắc Kỹ Thuật Bắt Buộc Khi Viết Code ADO.NET

1. **Định dạng ngày tháng cho SQL Server:**
   - Không dùng `.ToShortDateString()` khi ghép chuỗi SQL vì Windows tiếng Việt (`dd/MM/yyyy`) sẽ gây lỗi `Conversion failed when converting date and/or time from character string`.
   - Luôn ép kiểu `.ToString("yyyy-MM-dd")` trước khi truyền vào câu lệnh SQL.
2. **Quy tắc dấu nháy đơn và tiền tố `N` trong `string.Format`:**
   - Kiểu số (`int`, `float`, `decimal`): Viết trực tiếp `{2}`, **không** bọc trong dấu nháy đơn.
   - Kiểu chuỗi không dấu / mã / ngày tháng (`char`, `varchar`, `date`): Bọc trong dấu nháy đơn `'{0}'`.
   - Kiểu chuỗi tiếng Việt có dấu (`nchar`, `nvarchar`): Bắt buộc thêm chữ `N` phía trước dấu nháy đơn `N'{1}'`.
3. **Chống lỗi cú pháp khi người dùng nhập dấu nháy đơn (`'`):**
   - Trước khi đưa chuỗi văn bản vào `string.Format`, gọi `.Replace("'", "''")` (ví dụ: `tenThuoc = tenThuoc.Replace("'", "''");`).
4. **Thứ tự cột cho `ComboBox`:**
   - Vì giao diện gán động `Columns[0]` cho `ValueMember` và `Columns[1]` cho `DisplayMember`, câu lệnh `SELECT` trong các hàm `getDS...()` dùng cho ComboBox luôn phải trả về **cột Mã (Khóa chính) ở vị trí đầu tiên (`Columns[0]`)** và **cột Tên hiển thị ở vị trí thứ hai (`Columns[1]`)**.
5. **Tách biệt hoàn toàn SQL khỏi Form:**
   - Toàn bộ biến `string sql` chỉ được phép nằm trong các class nghiệp vụ (`Thuoc.cs`, `LoThuoc.cs`, `PhieuNhap.cs`, `HoaDon.cs`...). Không khai báo chuỗi SQL trong file `.cs` của `Form`.
6. **Toàn vẹn dữ liệu khi lưu nhiều bảng (Nhập kho / Thanh toán hóa đơn):**
   - Khi bấm **"Hoàn tất nhập kho"** hoặc **"Thanh toán & Xuất hóa đơn"**, gom các câu lệnh `INSERT` và `UPDATE` vào một `List<string>` ở tầng nghiệp vụ và gọi `db.ExecuteTransaction(dsSql)` để đảm bảo nếu lỗi giữa chừng sẽ `Rollback()` toàn bộ, không làm lệch tồn kho.

---

## 6. Đặc Tả Giao Diện & Nghiệp Vụ 3 Phân Hệ Cốt Lõi

### Phân hệ 1: Kho thuốc (`frmThuoc` & `frmLoThuoc`)
- **Form Danh mục Thuốc (`frmThuoc`):**
  - **Khung trên (`grpThongTin`, cao ~220px):** Chia 2 cột nhập liệu gồm: Mã thuốc (`txtMaThuoc`), Tên thuốc (`txtTenThuoc`), Hoạt chất chính (`txtHoatChat`), Nhóm thuốc (`cb_LoaiThuoc`), Đơn vị tính (`cb_DonViTinh`: `Viên`, `Ống`, `Gói`, `Chai`, `Hộp`), Giá bán niêm yết (`txtGiaBan`), và **Chế độ áp dụng** (`cb_CheDo`: `Bảo hiểm y tế`, `Dịch vụ`, `Cả hai`). Bên dưới là hàng nút: `Thêm`, `Sửa`, `Xóa`, `Làm mới`.
  - **Khung dưới (`grpDanhSach`, `Dock = Fill`):** Ô tìm kiếm theo Tên/Hoạt chất (`txtTimKiem`) + ComboBox lọc theo Nhóm thuốc & Chế độ (`Tất cả`, `Bảo hiểm y tế`, `Dịch vụ`, `Cả hai`), bên dưới là `dgvThuoc`.
- **Form Quản lý Lô & Hạn sử dụng (`frmLoThuoc`):**
  - Thanh lọc phía trên: Tìm theo tên thuốc, các nút lọc nhanh (`Tất cả lô`, `Sắp hết hạn <= 30 ngày`, `Đã hết hạn`), nút `Xuất hủy lô hết hạn` (cập nhật `SoLuongTon = 0` cho lô quá hạn).
  - Bảng `dgvLoThuoc` hiển thị: Mã lô, Tên thuốc, Số lô NSX, Ngày hết hạn, Số lượng tồn, Trạng thái HSD. Dùng sự kiện `CellFormatting` (hoặc duyệt dòng sau khi load) để tô nền `Color.MistyRose` cho lô đã hết hạn và `Color.LightYellow` cho lô còn dưới 30 ngày.

### Phân hệ 2: Nhập thuốc (`frmNhapThuoc` & `frmLichSuNhap`)
- **Form Lập Phiếu Nhập Kho (`frmNhapThuoc`):**
  - **Khung thông tin phiếu (phía trên):** Nhân viên lập (hiển thị từ tài khoản đăng nhập), Ngày nhập (`dtpNgayNhap`), Nhà cung cấp (`cb_NhaCungCap`), Ghi chú (`txtGhiChu`).
  - **Khung thêm dòng thuốc (ở giữa):** Chọn thuốc (`cb_Thuoc`), Số lô sản xuất (`txtSoLo`), Hạn sử dụng (`dtpHanSuDung`), Số lượng nhập (`nudSoLuong`), Giá vốn nhập (`txtGiaNhap`), nút `Thêm vào phiếu`.
  - **Lưới chi tiết tạm (`dgvChiTietNhap`):** Dùng `DataTable` lưu tạm trên RAM các thuốc chuẩn bị nhập. Có nút `Xóa dòng` nếu nhập nhầm.
  - **Thanh tổng kết (dưới cùng):** Hiển thị `lblTongTienNhap` (tự cộng dồn `Số lượng * Giá nhập`) và nút in đậm `Hoàn tất nhập kho` (gọi tầng nghiệp vụ thực thi `ExecuteTransaction`: lưu `PhieuNhap` $\rightarrow$ lưu `ChiTietPhieuNhap` $\rightarrow$ cộng tồn kho vào `LoThuoc` nếu trùng Mã thuốc + Số lô + HSD, hoặc thêm dòng `LoThuoc` mới).
- **Form Lịch sử Phiếu Nhập (`frmLichSuNhap`):**
  - Dùng `SplitContainer` chia ngang (trên/dưới): Lưới trên hiển thị danh sách `PhieuNhap` (lọc từ ngày - đến ngày); khi `CellClick` vào 1 phiếu, lưới dưới tự động hiển thị `ChiTietPhieuNhap` của phiếu đó.

### Phân hệ 3: Bán thuốc POS & Thống kê (`frmBanThuoc` & `frmThongKe`)
- **Form Bán Thuốc (`frmBanThuoc`):**
  - Dùng `SplitContainer` chia 2 cột trái/phải (45% / 55%):
    - **Cột trái (Chọn thuốc):** Ô tìm nhanh theo Tên thuốc hoặc Hoạt chất, ComboBox lọc nhanh chế độ (`Tất cả`, `Bảo hiểm y tế`, `Dịch vụ`), bảng `dgvThuocKhaDung` chỉ hiện các thuốc **còn tồn kho (`SoLuongTon > 0`) và chưa hết hạn (`HanSuDung > GETDATE()`)**. Bên dưới là `nudSoLuongMua` và nút `Thêm vào giỏ`.
    - **Cột phải (Hóa đơn thanh toán):**
      - Lưới `dgvGioHang` hiển thị: Mã lô, Tên thuốc, Chế độ (BHYT/Dịch vụ), Số lô xuất (tự động lấy lô có **Hạn sử dụng gần nhất còn hàng — nguyên tắc FEFO**), Đơn giá bán, Số lượng, Thành tiền.
      - Khung thanh toán phía dưới: Chọn phương thức thanh toán (`cb_PhuongThuc`: `Tiền mặt`, `Chuyển khoản`), nhãn `lblTongTien` cỡ `16pt Bold` (`Color.DarkRed`), nút in đậm `Thanh toán & Xuất hóa đơn` (gọi tầng nghiệp vụ chạy `ExecuteTransaction`: tạo `HoaDon`, lưu `ChiTietHoaDon`, trừ `SoLuongTon` trong `LoThuoc`).
- **Form Lịch sử Hóa Đơn & Thống Kê (`frmThongKe`):**
  - Dùng `TabControl` gồm 2 tab:
    - **Tab 1 - Lịch sử đơn hàng:** Lọc theo ngày, xem danh sách hóa đơn ở lưới trên và chi tiết thuốc đã bán ở lưới dưới.
    - **Tab 2 - Thống kê doanh thu:** Chọn `Từ ngày` - `Đến ngày`, hiển thị 3 nhãn số liệu lớn (`14pt Bold`): Tổng số hóa đơn, Tổng doanh thu bán hàng, Tổng lợi nhuận ước tính (`Doanh thu - Giá vốn nhập`) kèm bảng chi tiết theo ngày.

---

## 7. Bộ Code Mẫu Chuẩn Toàn Diện (DAL $\rightarrow$ BLL $\rightarrow$ GUI)

### Bước 1: Tầng Dữ Liệu — `ThaotacCSDL.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyKhoThuoc
{
    class ThaotacCSDL
    {
        SqlConnection sqlConn;
        SqlDataAdapter da;
        DataSet ds;

        public ThaotacCSDL()
        {
            string strCnn = "Data Source=.;Database=QL_KhoThuocPhongKham;Integrated Security=True";
            sqlConn = new SqlConnection(strCnn);
        }

        // Dùng cho câu lệnh SELECT trả về bảng dữ liệu
        public DataTable Execute(string sqlStr)
        {
            da = new SqlDataAdapter(sqlStr, sqlConn);
            ds = new DataSet();
            da.Fill(ds);
            return ds.Tables[0];
        }

        // Dùng cho câu lệnh Thêm, Xóa, Sửa đơn lẻ (INSERT, UPDATE, DELETE)
        public void ExecuteNonQuery(string strSQL)
        {
            SqlCommand sqlcmd = new SqlCommand(strSQL, sqlConn);
            sqlConn.Open();
            sqlcmd.ExecuteNonQuery();
            sqlConn.Close();
        }

        // Dùng khi cần lưu nhiều bảng cùng lúc (Lập phiếu nhập / Thanh toán hóa đơn)
        public void ExecuteTransaction(List<string> dsCauLenhSQL)
        {
            sqlConn.Open();
            SqlTransaction trans = sqlConn.BeginTransaction();
            try
            {
                foreach (string sql in dsCauLenhSQL)
                {
                    SqlCommand cmd = new SqlCommand(sql, sqlConn, trans);
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
```

### Bước 2: Tầng Nghiệp Vụ — `Thuoc.cs` (Không DTO, dùng `string.Format`)
```csharp
using System;
using System.Data;

namespace QuanLyKhoThuoc
{
    class Thuoc
    {
        ThaotacCSDL db;

        public Thuoc()
        {
            db = new ThaotacCSDL();
        }

        // Cột 0 là Mã, Cột 1 là Tên để tự động khớp ComboBox
        public DataTable getDSThuoc()
        {
            string sql = @"SELECT t.MaThuoc, t.TenThuoc, t.HoatChat, l.TenLoai, t.DonViTinh, t.GiaBan, t.CheDoBHYT, t.MaLoai
                           FROM Thuoc t INNER JOIN LoaiThuoc l ON t.MaLoai = l.MaLoai";
            return db.Execute(sql);
        }

        public DataTable timKiemThuoc(string tuKhoa, string cheDo)
        {
            tuKhoa = tuKhoa.Replace("'", "''");
            string sql = string.Format(@"SELECT t.MaThuoc, t.TenThuoc, t.HoatChat, l.TenLoai, t.DonViTinh, t.GiaBan, t.CheDoBHYT, t.MaLoai
                                         FROM Thuoc t INNER JOIN LoaiThuoc l ON t.MaLoai = l.MaLoai
                                         WHERE (t.TenThuoc LIKE N'%{0}%' OR t.HoatChat LIKE N'%{0}%')", tuKhoa);
            if (cheDo != "Tất cả")
            {
                sql += string.Format(" AND t.CheDoBHYT = N'{0}'", cheDo);
            }
            return db.Execute(sql);
        }

        public void addThuoc(string maThuoc, string tenThuoc, string hoatChat, string donViTinh, decimal giaBan, string cheDoBHYT, string maLoai)
        {
            tenThuoc = tenThuoc.Replace("'", "''");
            hoatChat = hoatChat.Replace("'", "''");
            string sql = string.Format("INSERT INTO Thuoc VALUES('{0}', N'{1}', N'{2}', N'{3}', {4}, N'{5}', '{6}')",
                maThuoc, tenThuoc, hoatChat, donViTinh, giaBan, cheDoBHYT, maLoai);
            db.ExecuteNonQuery(sql);
        }

        public void updateThuoc(string maThuoc, string tenThuoc, string hoatChat, string donViTinh, decimal giaBan, string cheDoBHYT, string maLoai)
        {
            tenThuoc = tenThuoc.Replace("'", "''");
            hoatChat = hoatChat.Replace("'", "''");
            string sql = string.Format(@"UPDATE Thuoc SET TenThuoc = N'{1}', HoatChat = N'{2}', DonViTinh = N'{3}', 
                                         GiaBan = {4}, CheDoBHYT = N'{5}', MaLoai = '{6}' WHERE MaThuoc = '{0}'",
                maThuoc, tenThuoc, hoatChat, donViTinh, giaBan, cheDoBHYT, maLoai);
            db.ExecuteNonQuery(sql);
        }

        public void deleteThuoc(string maThuoc)
        {
            string sql = string.Format("DELETE FROM Thuoc WHERE MaThuoc = '{0}'", maThuoc);
            db.ExecuteNonQuery(sql);
        }
    }
}
```

### Bước 3: Tầng Trình Bày — `frmThuoc.cs` (Chuẩn Font/Kích thước + Không viết SQL)
```csharp
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmThuoc : Form
    {
        // Khai báo đối tượng nghiệp vụ
        Thuoc thuoc = new Thuoc();
        LoaiThuoc loaiThuoc = new LoaiThuoc();

        public frmThuoc()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        // Đồng bộ font Segoe UI, kích thước chữ và cấu hình bảng mặc định
        private void CaiDatGiaoDienChuan()
        {
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            dgvThuoc.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgvThuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvThuoc.ColumnHeadersHeight = 34;
            dgvThuoc.RowTemplate.Height = 30;
            dgvThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThuoc.MultiSelect = false;
            dgvThuoc.ReadOnly = true;
            dgvThuoc.AllowUserToAddRows = false;
            dgvThuoc.RowHeadersVisible = false;
        }

        private void frmThuoc_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadDanhSach();
        }

        private void LoadComboBox()
        {
            DataTable dtLoai = loaiThuoc.getDSLoaiThuoc();
            cb_LoaiThuoc.DataSource = dtLoai;
            cb_LoaiThuoc.ValueMember = dtLoai.Columns[0].ColumnName;
            cb_LoaiThuoc.DisplayMember = dtLoai.Columns[1].ColumnName;

            cb_DonViTinh.Items.Clear();
            cb_DonViTinh.Items.AddRange(new string[] { "Viên", "Ống", "Gói", "Chai", "Hộp" });
            cb_DonViTinh.SelectedIndex = 0;

            cb_CheDo.Items.Clear();
            cb_CheDo.Items.AddRange(new string[] { "Bảo hiểm y tế", "Dịch vụ", "Cả hai" });
            cb_CheDo.SelectedIndex = 0;
        }

        private void LoadDanhSach()
        {
            dgvThuoc.DataSource = thuoc.getDSThuoc();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaThuoc.Text.Trim();
            string ten = txtTenThuoc.Text.Trim();
            string hoatChat = txtHoatChat.Text.Trim();
            string dvt = cb_DonViTinh.Text;
            decimal giaBan = decimal.Parse(txtGiaBan.Text.Trim());
            string cheDo = cb_CheDo.Text;
            string maLoai = cb_LoaiThuoc.SelectedValue.ToString();

            thuoc.addThuoc(ma, ten, hoatChat, dvt, giaBan, cheDo, maLoai);
            LoadDanhSach();
            MessageBox.Show("Thêm thuốc thành công!", "Thông báo");
        }

        private void dgvThuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvThuoc.Rows[e.RowIndex];
                txtMaThuoc.Text = row.Cells[0].Value.ToString();
                txtTenThuoc.Text = row.Cells[1].Value.ToString();
                txtHoatChat.Text = row.Cells[2].Value.ToString();
                cb_DonViTinh.Text = row.Cells[4].Value.ToString();
                txtGiaBan.Text = row.Cells[5].Value.ToString();
                cb_CheDo.Text = row.Cells[6].Value.ToString();
                cb_LoaiThuoc.SelectedValue = row.Cells[7].Value.ToString();
            }
        }
    }
}
```