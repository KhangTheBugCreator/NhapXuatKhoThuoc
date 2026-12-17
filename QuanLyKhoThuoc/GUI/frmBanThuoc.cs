using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmBanThuoc : Form
    {
        Thuoc thuoc = new Thuoc();
        HoaDon hoaDon = new HoaDon();

        DataTable dtGioHang;
        bool dangKhoiTao = false;

        public frmBanThuoc()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        private void CaiDatGiaoDienChuan()
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Font = f10;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            CaiDatLuoi(dgvThuocKhaDung);
            CaiDatLuoi(dgvGioHang);

            lblTongTien.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.DarkRed;
            btnThanhToan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void CaiDatLuoi(DataGridView dgv)
        {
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
            dgv.AllowUserToResizeRows = false;
        }

        private void frmBanThuoc_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            cb_LocCheDo.SelectedIndex = 0;
            cb_PhuongThuc.SelectedIndex = 0;
            dangKhoiTao = false;

            KhoiTaoGioHang();
            LoadThuocKhaDung();
            CapNhatTongTien();
        }

        private void KhoiTaoGioHang()
        {
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaLo", typeof(string));
            dtGioHang.Columns.Add("MaThuoc", typeof(string));
            dtGioHang.Columns.Add("TenThuoc", typeof(string));
            dtGioHang.Columns.Add("CheDoBHYT", typeof(string));
            dtGioHang.Columns.Add("SoLo", typeof(string));
            dtGioHang.Columns.Add("HanSuDung", typeof(DateTime));
            dtGioHang.Columns.Add("DonGiaBan", typeof(decimal));
            dtGioHang.Columns.Add("SoLuongBan", typeof(int));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
            dgvGioHang.DataSource = dtGioHang;
        }

        private void LoadThuocKhaDung()
        {
            try
            {
                string cheDo = "Tất cả";
                if (cb_LocCheDo.SelectedItem != null) cheDo = cb_LocCheDo.SelectedItem.ToString();
                dgvThuocKhaDung.DataSource = thuoc.getDSThuocKhaDung(txtTimKiem.Text.Trim(), cheDo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách thuốc khả dụng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCotThuoc()
        {
            if (dgvThuocKhaDung.Columns["MaThuoc"] != null) dgvThuocKhaDung.Columns["MaThuoc"].HeaderText = "Mã thuốc";
            if (dgvThuocKhaDung.Columns["TenThuoc"] != null) dgvThuocKhaDung.Columns["TenThuoc"].HeaderText = "Tên thuốc";
            if (dgvThuocKhaDung.Columns["HoatChat"] != null) dgvThuocKhaDung.Columns["HoatChat"].HeaderText = "Hoạt chất";
            if (dgvThuocKhaDung.Columns["TenLoai"] != null) dgvThuocKhaDung.Columns["TenLoai"].HeaderText = "Nhóm thuốc";
            if (dgvThuocKhaDung.Columns["DonViTinh"] != null) dgvThuocKhaDung.Columns["DonViTinh"].HeaderText = "ĐVT";
            if (dgvThuocKhaDung.Columns["GiaBan"] != null)
            {
                dgvThuocKhaDung.Columns["GiaBan"].HeaderText = "Giá bán (đ)";
                dgvThuocKhaDung.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                dgvThuocKhaDung.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvThuocKhaDung.Columns["CheDoBHYT"] != null) dgvThuocKhaDung.Columns["CheDoBHYT"].HeaderText = "Chế độ";
            if (dgvThuocKhaDung.Columns["MaLoai"] != null) dgvThuocKhaDung.Columns["MaLoai"].Visible = false;
            if (dgvThuocKhaDung.Columns["SoLuongKhaDung"] != null)
            {
                dgvThuocKhaDung.Columns["SoLuongKhaDung"].HeaderText = "Tồn khả dụng";
                dgvThuocKhaDung.Columns["SoLuongKhaDung"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvThuocKhaDung_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCotThuoc();
        }

        private void DinhDangCotGioHang()
        {
            if (dgvGioHang.Columns["MaLo"] != null) dgvGioHang.Columns["MaLo"].HeaderText = "Mã lô";
            if (dgvGioHang.Columns["MaThuoc"] != null) dgvGioHang.Columns["MaThuoc"].Visible = false;
            if (dgvGioHang.Columns["TenThuoc"] != null) dgvGioHang.Columns["TenThuoc"].HeaderText = "Tên thuốc";
            if (dgvGioHang.Columns["CheDoBHYT"] != null) dgvGioHang.Columns["CheDoBHYT"].HeaderText = "Chế độ";
            if (dgvGioHang.Columns["SoLo"] != null) dgvGioHang.Columns["SoLo"].HeaderText = "Số lô xuất";
            if (dgvGioHang.Columns["HanSuDung"] != null) dgvGioHang.Columns["HanSuDung"].Visible = false;
            if (dgvGioHang.Columns["DonGiaBan"] != null)
            {
                dgvGioHang.Columns["DonGiaBan"].HeaderText = "Đơn giá bán (đ)";
                dgvGioHang.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["DonGiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvGioHang.Columns["SoLuongBan"] != null)
            {
                dgvGioHang.Columns["SoLuongBan"].HeaderText = "Số lượng";
                dgvGioHang.Columns["SoLuongBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvGioHang.Columns["ThanhTien"] != null)
            {
                dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền (đ)";
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvGioHang_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCotGioHang();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) LoadThuocKhaDung();
        }

        private void cb_LocCheDo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) LoadThuocKhaDung();
        }

        private decimal TinhTongTienGio()
        {
            decimal tong = 0;
            if (dtGioHang != null)
            {
                foreach (DataRow row in dtGioHang.Rows)
                    tong += Convert.ToDecimal(row["ThanhTien"]);
            }
            return Math.Round(tong, 2, MidpointRounding.AwayFromZero);
        }

        private void CapNhatTongTien()
        {
            lblTongTien.Text = "Tổng tiền: " + TinhTongTienGio().ToString("N0") + " đ";
        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (dgvThuocKhaDung.CurrentRow == null || dgvThuocKhaDung.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn thuốc cần bán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maThuoc = Convert.ToString(dgvThuocKhaDung.CurrentRow.Cells["MaThuoc"].Value);
            int soLuongThem = (int)nudSoLuongMua.Value;
            int tongSoLuong = soLuongThem;

            foreach (DataRow row in dtGioHang.Rows)
            {
                if (row["MaThuoc"].ToString() == maThuoc)
                    tongSoLuong += Convert.ToInt32(row["SoLuongBan"]);
            }

            DataTable phanBo;
            try
            {
                phanBo = hoaDon.getDSLoFEFO(maThuoc, tongSoLuong);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm vào giỏ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            for (int i = dtGioHang.Rows.Count - 1; i >= 0; i--)
            {
                if (dtGioHang.Rows[i]["MaThuoc"].ToString() == maThuoc)
                    dtGioHang.Rows.RemoveAt(i);
            }

            foreach (DataRow row in phanBo.Rows)
            {
                dtGioHang.Rows.Add(
                    row["MaLo"].ToString(),
                    row["MaThuoc"].ToString(),
                    row["TenThuoc"].ToString(),
                    row["CheDoBHYT"].ToString(),
                    row["SoLo"].ToString(),
                    Convert.ToDateTime(row["HanSuDung"]),
                    Convert.ToDecimal(row["DonGiaBan"]),
                    Convert.ToInt32(row["SoLuongBan"]),
                    Convert.ToDecimal(row["ThanhTien"]));
            }

            CapNhatTongTien();
        }

        private void btnXoaDongGio_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa trong giỏ hàng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView drv = dgvGioHang.CurrentRow.DataBoundItem as DataRowView;
            if (drv != null)
            {
                dtGioHang.Rows.Remove(drv.Row);
                CapNhatTongTien();
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtGioHang == null || dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng chưa có thuốc nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(frmMain.MaNV))
            {
                MessageBox.Show("Chưa có thông tin nhân viên đăng nhập. Vui lòng đăng nhập lại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cb_PhuongThuc.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maHD = hoaDon.getMaHDMoi();
                decimal tongTien = TinhTongTienGio();
                hoaDon.thanhToan(maHD, DateTime.Now, frmMain.MaNV, cb_PhuongThuc.Text, dtGioHang);

                dtGioHang.Rows.Clear();
                CapNhatTongTien();
                LoadThuocKhaDung();

                MessageBox.Show("Thanh toán thành công! Hóa đơn: " + maHD + "\r\nTổng tiền: " + tongTien.ToString("N0") + " đ",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Dữ liệu thanh toán không hợp lệ: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Không thể thanh toán: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Mã hóa đơn bị trùng. Vui lòng thử lại.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
