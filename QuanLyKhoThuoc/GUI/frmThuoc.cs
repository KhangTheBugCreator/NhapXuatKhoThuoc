using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmThuoc : Form
    {
        // Khai báo đối tượng nghiệp vụ
        Thuoc thuoc = new Thuoc();
        LoaiThuoc loaiThuoc = new LoaiThuoc();

        bool dangChonDong = false;
        bool dangKhoiTao = false;

        public frmThuoc()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        // Đồng bộ font Segoe UI, kích thước chữ và cấu hình bảng mặc định
        private void CaiDatGiaoDienChuan()
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Font = f10;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            grpThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpDanhSach.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            foreach (Control c in grpThongTin.Controls) c.Font = f10;
            foreach (Control c in grpDanhSach.Controls) c.Font = f10;

            dgvThuoc.Font = f10;
            dgvThuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvThuoc.ColumnHeadersHeight = 34;
            dgvThuoc.RowTemplate.Height = 30;
            dgvThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThuoc.MultiSelect = false;
            dgvThuoc.ReadOnly = true;
            dgvThuoc.AllowUserToAddRows = false;
            dgvThuoc.RowHeadersVisible = false;
            dgvThuoc.AllowUserToResizeRows = false;
        }

        private void frmThuoc_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            LoadComboBox();
            dangKhoiTao = false;
            LoadDanhSach();
        }

        private void LoadComboBox()
        {
            DataTable dtLoai = loaiThuoc.getDSLoaiThuoc();
            cb_LoaiThuoc.DataSource = dtLoai;
            cb_LoaiThuoc.ValueMember = dtLoai.Columns[0].ColumnName;
            cb_LoaiThuoc.DisplayMember = dtLoai.Columns[1].ColumnName;

            DataTable dtLoc = loaiThuoc.getDSLoaiThuoc();
            DataRow dongTatCa = dtLoc.NewRow();
            dongTatCa["MaLoai"] = "Tất cả";
            dongTatCa["TenLoai"] = "Tất cả";
            dongTatCa["MoTa"] = DBNull.Value;
            dtLoc.Rows.InsertAt(dongTatCa, 0);
            cb_LocLoaiThuoc.DataSource = dtLoc;
            cb_LocLoaiThuoc.ValueMember = "MaLoai";
            cb_LocLoaiThuoc.DisplayMember = "TenLoai";

            cb_DonViTinh.Items.Clear();
            cb_DonViTinh.Items.AddRange(new object[] { "Viên", "Ống", "Gói", "Chai", "Hộp" });
            cb_DonViTinh.SelectedIndex = 0;

            cb_CheDo.Items.Clear();
            cb_CheDo.Items.AddRange(new object[] { "Bảo hiểm y tế", "Dịch vụ", "Cả hai" });
            cb_CheDo.SelectedIndex = 0;

            cb_LocCheDo.Items.Clear();
            cb_LocCheDo.Items.AddRange(new object[] { "Tất cả", "Bảo hiểm y tế", "Dịch vụ", "Cả hai" });
            cb_LocCheDo.SelectedIndex = 0;

            if (cb_LoaiThuoc.Items.Count > 0) cb_LoaiThuoc.SelectedIndex = 0;
            if (cb_LocLoaiThuoc.Items.Count > 0) cb_LocLoaiThuoc.SelectedIndex = 0;
        }

        private void LoadDanhSach()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                string cheDo = cb_LocCheDo.SelectedItem == null ? "Tất cả" : cb_LocCheDo.Text;
                string maLoai = cb_LocLoaiThuoc.SelectedValue == null ? "Tất cả" : cb_LocLoaiThuoc.SelectedValue.ToString();
                dgvThuoc.DataSource = thuoc.timKiemThuoc(tuKhoa, cheDo, maLoai);
                dangChonDong = false;
                txtMaThuoc.ReadOnly = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách thuốc: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCot()
        {
            if (dgvThuoc.Columns["MaThuoc"] != null) dgvThuoc.Columns["MaThuoc"].HeaderText = "Mã thuốc";
            if (dgvThuoc.Columns["TenThuoc"] != null) dgvThuoc.Columns["TenThuoc"].HeaderText = "Tên thuốc";
            if (dgvThuoc.Columns["HoatChat"] != null) dgvThuoc.Columns["HoatChat"].HeaderText = "Hoạt chất";
            if (dgvThuoc.Columns["TenLoai"] != null) dgvThuoc.Columns["TenLoai"].HeaderText = "Nhóm thuốc";
            if (dgvThuoc.Columns["DonViTinh"] != null) dgvThuoc.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
            if (dgvThuoc.Columns["GiaBan"] != null)
            {
                dgvThuoc.Columns["GiaBan"].HeaderText = "Giá bán (đ)";
                dgvThuoc.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                dgvThuoc.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvThuoc.Columns["CheDoBHYT"] != null) dgvThuoc.Columns["CheDoBHYT"].HeaderText = "Chế độ";
            if (dgvThuoc.Columns["MaLoai"] != null) dgvThuoc.Columns["MaLoai"].HeaderText = "Mã nhóm";
        }

        private void dgvThuoc_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCot();
            dgvThuoc.ClearSelection();
        }

        private void dgvThuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvThuoc.Rows[e.RowIndex];
            txtMaThuoc.Text = Convert.ToString(row.Cells["MaThuoc"].Value);
            txtTenThuoc.Text = Convert.ToString(row.Cells["TenThuoc"].Value);
            txtHoatChat.Text = Convert.ToString(row.Cells["HoatChat"].Value);
            cb_DonViTinh.Text = Convert.ToString(row.Cells["DonViTinh"].Value);
            txtGiaBan.Text = Convert.ToString(row.Cells["GiaBan"].Value);
            cb_CheDo.Text = Convert.ToString(row.Cells["CheDoBHYT"].Value);

            object maLoai = row.Cells["MaLoai"].Value;
            if (maLoai != null && maLoai != DBNull.Value)
                cb_LoaiThuoc.SelectedValue = maLoai.ToString();

            dangChonDong = true;
            txtMaThuoc.ReadOnly = true;
        }

        private void ThongBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool LayDuLieuThuoc(out string maThuoc, out string tenThuoc, out string hoatChat, out string donViTinh, out decimal giaBan, out string cheDo, out string maLoai)
        {
            maThuoc = txtMaThuoc.Text.Trim();
            tenThuoc = txtTenThuoc.Text.Trim();
            hoatChat = txtHoatChat.Text.Trim();
            donViTinh = cb_DonViTinh.Text;
            cheDo = cb_CheDo.Text;
            maLoai = cb_LoaiThuoc.SelectedValue == null ? "" : cb_LoaiThuoc.SelectedValue.ToString();
            giaBan = 0;

            if (maThuoc == "") { ThongBao("Vui lòng nhập mã thuốc."); txtMaThuoc.Focus(); return false; }
            if (tenThuoc == "") { ThongBao("Vui lòng nhập tên thuốc."); txtTenThuoc.Focus(); return false; }
            if (hoatChat == "") { ThongBao("Vui lòng nhập hoạt chất chính."); txtHoatChat.Focus(); return false; }
            if (maLoai == "" || maLoai == "Tất cả") { ThongBao("Vui lòng chọn nhóm thuốc."); cb_LoaiThuoc.Focus(); return false; }
            if (donViTinh == "") { ThongBao("Vui lòng chọn đơn vị tính."); cb_DonViTinh.Focus(); return false; }
            if (!decimal.TryParse(txtGiaBan.Text.Trim(), out giaBan) || giaBan < 0)
            {
                ThongBao("Giá bán không hợp lệ (phải là số không âm).");
                txtGiaBan.Focus();
                return false;
            }
            if (cheDo == "") { ThongBao("Vui lòng chọn chế độ áp dụng."); cb_CheDo.Focus(); return false; }

            return true;
        }

        private void BaoLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
                ThongBao("Mã thuốc đã tồn tại. Vui lòng nhập mã khác.");
            else if (ex.Number == 547)
                ThongBao("Không thể xóa thuốc vì đang được tham chiếu bởi lô thuốc hoặc phiếu nhập.");
            else
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LamMoi()
        {
            dangKhoiTao = true;
            txtMaThuoc.ReadOnly = false;
            txtMaThuoc.Clear();
            txtTenThuoc.Clear();
            txtHoatChat.Clear();
            txtGiaBan.Clear();
            if (cb_LoaiThuoc.Items.Count > 0) cb_LoaiThuoc.SelectedIndex = 0;
            if (cb_DonViTinh.Items.Count > 0) cb_DonViTinh.SelectedIndex = 0;
            if (cb_CheDo.Items.Count > 0) cb_CheDo.SelectedIndex = 0;
            txtTimKiem.Clear();
            if (cb_LocLoaiThuoc.Items.Count > 0) cb_LocLoaiThuoc.SelectedIndex = 0;
            if (cb_LocCheDo.Items.Count > 0) cb_LocCheDo.SelectedIndex = 0;
            dangChonDong = false;
            dangKhoiTao = false;
            LoadDanhSach();
            txtMaThuoc.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChonDong)
            {
                ThongBao("Đang chọn thuốc để sửa. Vui lòng nhấn Làm mới trước khi thêm thuốc mới.");
                return;
            }

            string ma, ten, hoatChat, dvt, cheDo, maLoai;
            decimal giaBan;
            if (!LayDuLieuThuoc(out ma, out ten, out hoatChat, out dvt, out giaBan, out cheDo, out maLoai))
                return;

            try
            {
                thuoc.addThuoc(ma, ten, hoatChat, dvt, giaBan, cheDo, maLoai);
                MessageBox.Show("Thêm thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (SqlException ex) { BaoLoiSql(ex); }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChonDong)
            {
                ThongBao("Vui lòng chọn thuốc cần sửa trên bảng.");
                return;
            }

            string ma, ten, hoatChat, dvt, cheDo, maLoai;
            decimal giaBan;
            if (!LayDuLieuThuoc(out ma, out ten, out hoatChat, out dvt, out giaBan, out cheDo, out maLoai))
                return;

            try
            {
                thuoc.updateThuoc(ma, ten, hoatChat, dvt, giaBan, cheDo, maLoai);
                MessageBox.Show("Cập nhật thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (SqlException ex) { BaoLoiSql(ex); }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChonDong)
            {
                ThongBao("Vui lòng chọn thuốc cần xóa trên bảng.");
                return;
            }

            string ma = txtMaThuoc.Text.Trim();
            if (ma == "")
            {
                ThongBao("Vui lòng chọn thuốc cần xóa trên bảng.");
                return;
            }

            DialogResult kq = MessageBox.Show("Bạn có chắc muốn xóa thuốc " + ma + " không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                thuoc.deleteThuoc(ma);
                MessageBox.Show("Xóa thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (SqlException ex) { BaoLoiSql(ex); }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) LoadDanhSach();
        }

        private void cb_LocLoaiThuoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) LoadDanhSach();
        }

        private void cb_LocCheDo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) LoadDanhSach();
        }
    }
}
