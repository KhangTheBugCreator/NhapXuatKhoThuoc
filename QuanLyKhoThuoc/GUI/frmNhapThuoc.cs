using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmNhapThuoc : Form
    {
        PhieuNhap phieuNhap = new PhieuNhap();
        NhaCungCap nhaCungCap = new NhaCungCap();
        Thuoc thuoc = new Thuoc();

        DataTable dtChiTiet;
        string maPNMoi = "";

        public frmNhapThuoc()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        private void CaiDatGiaoDienChuan()
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Font = f10;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            grpThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            foreach (Control c in grpThongTin.Controls) c.Font = f10;
            grpThemDong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            foreach (Control c in grpThemDong.Controls) c.Font = f10;
            grpChiTiet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            dgvChiTietNhap.Font = f10;
            dgvChiTietNhap.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvChiTietNhap.ColumnHeadersHeight = 34;
            dgvChiTietNhap.RowTemplate.Height = 30;
            dgvChiTietNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietNhap.MultiSelect = false;
            dgvChiTietNhap.ReadOnly = true;
            dgvChiTietNhap.AllowUserToAddRows = false;
            dgvChiTietNhap.RowHeadersVisible = false;
            dgvChiTietNhap.AllowUserToResizeRows = false;

            lblTongTienNhap.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnHoanTatNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void frmNhapThuoc_Load(object sender, EventArgs e)
        {
            txtNhanVien.Text = frmMain.TenNV;
            dtpNgayNhap.Value = DateTime.Today;
            dtpHanSuDung.Value = DateTime.Today.AddYears(1);

            try
            {
                KhoiTaoLuoiTam();
                LoadThuoc();
                LoadNhaCungCap();
                CapNhatMaPN();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu cho phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            CapNhatTongTien();
        }

        private void KhoiTaoLuoiTam()
        {
            dtChiTiet = new DataTable();
            dtChiTiet.Columns.Add("MaThuoc", typeof(string));
            dtChiTiet.Columns.Add("TenThuoc", typeof(string));
            dtChiTiet.Columns.Add("SoLo", typeof(string));
            dtChiTiet.Columns.Add("HanSuDung", typeof(DateTime));
            dtChiTiet.Columns.Add("SoLuongNhap", typeof(int));
            dtChiTiet.Columns.Add("GiaNhap", typeof(decimal));
            DataColumn cotThanhTien = dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));
            cotThanhTien.Expression = "SoLuongNhap * GiaNhap";
            dgvChiTietNhap.DataSource = dtChiTiet;
        }

        private void LoadThuoc()
        {
            DataTable dt = thuoc.getDSThuoc();
            cb_Thuoc.DataSource = dt;
            cb_Thuoc.ValueMember = dt.Columns[0].ColumnName;
            cb_Thuoc.DisplayMember = dt.Columns[1].ColumnName;
        }

        private void LoadNhaCungCap()
        {
            DataTable dt = nhaCungCap.getDSNhaCungCap();
            cb_NhaCungCap.DataSource = dt;
            cb_NhaCungCap.ValueMember = dt.Columns[0].ColumnName;
            cb_NhaCungCap.DisplayMember = dt.Columns[1].ColumnName;
        }

        private void CapNhatMaPN()
        {
            maPNMoi = phieuNhap.getMaPNMoi();
            lblMaPN.Text = "Mã phiếu: " + maPNMoi;
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            if (dtChiTiet != null)
            {
                foreach (DataRow row in dtChiTiet.Rows)
                {
                    int soLuong = Convert.ToInt32(row["SoLuongNhap"]);
                    decimal giaNhap = Convert.ToDecimal(row["GiaNhap"]);
                    tong += soLuong * Math.Round(giaNhap, 2, MidpointRounding.AwayFromZero);
                }
            }
            tong = Math.Round(tong, 2, MidpointRounding.AwayFromZero);
            lblTongTienNhap.Text = "Tổng tiền nhập: " + tong.ToString("N0") + " đ";
        }

        private void DinhDangCot()
        {
            if (dgvChiTietNhap.Columns["MaThuoc"] != null) dgvChiTietNhap.Columns["MaThuoc"].HeaderText = "Mã thuốc";
            if (dgvChiTietNhap.Columns["TenThuoc"] != null) dgvChiTietNhap.Columns["TenThuoc"].HeaderText = "Tên thuốc";
            if (dgvChiTietNhap.Columns["SoLo"] != null) dgvChiTietNhap.Columns["SoLo"].HeaderText = "Số lô NSX";
            if (dgvChiTietNhap.Columns["HanSuDung"] != null)
            {
                dgvChiTietNhap.Columns["HanSuDung"].HeaderText = "Hạn sử dụng";
                dgvChiTietNhap.Columns["HanSuDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvChiTietNhap.Columns["SoLuongNhap"] != null)
            {
                dgvChiTietNhap.Columns["SoLuongNhap"].HeaderText = "Số lượng nhập";
                dgvChiTietNhap.Columns["SoLuongNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTietNhap.Columns["GiaNhap"] != null)
            {
                dgvChiTietNhap.Columns["GiaNhap"].HeaderText = "Giá nhập (đ)";
                dgvChiTietNhap.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
                dgvChiTietNhap.Columns["GiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTietNhap.Columns["ThanhTien"] != null)
            {
                dgvChiTietNhap.Columns["ThanhTien"].HeaderText = "Thành tiền (đ)";
                dgvChiTietNhap.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvChiTietNhap.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvChiTietNhap_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCot();
        }

        private bool DocGiaNhap(string vanBan, out decimal giaNhap)
        {
            if (!decimal.TryParse(vanBan, NumberStyles.Any, CultureInfo.CurrentCulture, out giaNhap))
            {
                if (!decimal.TryParse(vanBan, NumberStyles.Any, CultureInfo.InvariantCulture, out giaNhap))
                    return false;
            }
            giaNhap = Math.Round(giaNhap, 2, MidpointRounding.AwayFromZero);
            return true;
        }

        private void btnThemVaoPhieu_Click(object sender, EventArgs e)
        {
            if (cb_Thuoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maThuoc = cb_Thuoc.SelectedValue.ToString();
            string tenThuoc = cb_Thuoc.Text;
            string soLo = txtSoLo.Text.Trim();
            DateTime hanSuDung = dtpHanSuDung.Value.Date;
            int soLuong = (int)nudSoLuong.Value;

            if (soLo == "")
            {
                MessageBox.Show("Vui lòng nhập số lô sản xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLo.Focus();
                return;
            }
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng nhập phải lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal giaNhap;
            if (!DocGiaNhap(txtGiaNhap.Text.Trim(), out giaNhap))
            {
                MessageBox.Show("Giá nhập không hợp lệ. Vui lòng nhập số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaNhap.Focus();
                return;
            }
            if (giaNhap < 0)
            {
                MessageBox.Show("Giá nhập phải không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row["MaThuoc"].ToString() == maThuoc &&
                    row["SoLo"].ToString() == soLo &&
                    Convert.ToDateTime(row["HanSuDung"]).Date == hanSuDung)
                {
                    MessageBox.Show("Thuốc này đã có trong phiếu với cùng số lô và hạn sử dụng. Vui lòng gộp số lượng trước khi lưu.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            DataRow dongMoi = dtChiTiet.NewRow();
            dongMoi["MaThuoc"] = maThuoc;
            dongMoi["TenThuoc"] = tenThuoc;
            dongMoi["SoLo"] = soLo;
            dongMoi["HanSuDung"] = hanSuDung;
            dongMoi["SoLuongNhap"] = soLuong;
            dongMoi["GiaNhap"] = giaNhap;
            dtChiTiet.Rows.Add(dongMoi);

            CapNhatTongTien();
            txtSoLo.Clear();
            txtGiaNhap.Clear();
            nudSoLuong.Value = 1;
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTietNhap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView drv = dgvChiTietNhap.CurrentRow.DataBoundItem as DataRowView;
            if (drv != null)
            {
                dtChiTiet.Rows.Remove(drv.Row);
                CapNhatTongTien();
            }
        }

        private void btnHoanTatNhap_Click(object sender, EventArgs e)
        {
            if (dtChiTiet == null || dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Phiếu nhập chưa có dòng thuốc nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(frmMain.MaNV))
            {
                MessageBox.Show("Chưa có thông tin nhân viên đăng nhập. Vui lòng đăng nhập lại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cb_NhaCungCap.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(maPNMoi)) CapNhatMaPN();
                string maPN = maPNMoi;
                string maNCC = cb_NhaCungCap.SelectedValue.ToString();

                phieuNhap.nhapKho(maPN, dtpNgayNhap.Value, frmMain.MaNV, maNCC, txtGhiChu.Text.Trim(), dtChiTiet);

                dtChiTiet.Rows.Clear();
                txtSoLo.Clear();
                txtGiaNhap.Clear();
                nudSoLuong.Value = 1;
                txtGhiChu.Clear();
                dtpNgayNhap.Value = DateTime.Today;
                LoadNhaCungCap();
                LoadThuoc();
                CapNhatMaPN();
                CapNhatTongTien();

                MessageBox.Show("Nhập kho thành công! Phiếu nhập: " + maPN, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Dữ liệu nhập kho không hợp lệ: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Không thể nhập kho: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Mã phiếu nhập hoặc lô thuốc bị trùng. Vui lòng thử lại.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nhập kho: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
