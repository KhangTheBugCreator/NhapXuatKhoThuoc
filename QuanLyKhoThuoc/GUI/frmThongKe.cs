using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmThongKe : Form
    {
        HoaDon hoaDon = new HoaDon();

        public frmThongKe()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        private void CaiDatGiaoDienChuan()
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Font = f10;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            tabControl1.Font = f10;
            tabPageLichSu.Font = f10;
            tabPageThongKe.Font = f10;

            CaiDatLuoi(dgvHoaDon);
            CaiDatLuoi(dgvChiTietHoaDon);
            CaiDatLuoi(dgvThongKeTheoNgay);

            lblTongSoHoaDon.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTongDoanhThu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTongLoiNhuan.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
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

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            DateTime dauThang = new DateTime(homNay.Year, homNay.Month, 1).AddMonths(-1);

            dtpTuNgay.Value = dauThang;
            dtpDenNgay.Value = homNay;
            dtpTuNgayTK.Value = dauThang;
            dtpDenNgayTK.Value = homNay;

            LoadLichSu();
            LoadThongKe();
        }

        private bool KiemTraKhoangNgay(DateTimePicker tu, DateTimePicker den)
        {
            if (tu.Value.Date > den.Value.Date)
            {
                MessageBox.Show("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void LoadLichSu()
        {
            if (!KiemTraKhoangNgay(dtpTuNgay, dtpDenNgay)) return;

            try
            {
                dgvHoaDon.DataSource = hoaDon.getDSHoaDon(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);
                dgvChiTietHoaDon.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được lịch sử hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadThongKe()
        {
            if (!KiemTraKhoangNgay(dtpTuNgayTK, dtpDenNgayTK)) return;

            try
            {
                DataTable dt = hoaDon.thongKeTongQuan(dtpTuNgayTK.Value.Date, dtpDenNgayTK.Value.Date);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int soHoaDon = Convert.ToInt32(row["TongSoHoaDon"]);
                    decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                    decimal loiNhuan = Convert.ToDecimal(row["TongLoiNhuan"]);

                    lblTongSoHoaDon.Text = "Tổng số hóa đơn: " + soHoaDon.ToString("N0");
                    lblTongDoanhThu.Text = "Tổng doanh thu: " + doanhThu.ToString("N0") + " đ";
                    lblTongLoiNhuan.Text = "Tổng lợi nhuận ước tính: " + loiNhuan.ToString("N0") + " đ";
                }
                else
                {
                    lblTongSoHoaDon.Text = "Tổng số hóa đơn: 0";
                    lblTongDoanhThu.Text = "Tổng doanh thu: 0 đ";
                    lblTongLoiNhuan.Text = "Tổng lợi nhuận ước tính: 0 đ";
                }

                dgvThongKeTheoNgay.DataSource = hoaDon.thongKeTheoNgay(dtpTuNgayTK.Value.Date, dtpDenNgayTK.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được thống kê doanh thu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCotHoaDon()
        {
            if (dgvHoaDon.Columns["MaHD"] != null) dgvHoaDon.Columns["MaHD"].HeaderText = "Mã hóa đơn";
            if (dgvHoaDon.Columns["NgayLap"] != null)
            {
                dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
                dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvHoaDon.Columns["MaNV"] != null) dgvHoaDon.Columns["MaNV"].HeaderText = "Mã NV";
            if (dgvHoaDon.Columns["TenNV"] != null) dgvHoaDon.Columns["TenNV"].HeaderText = "Nhân viên lập";
            if (dgvHoaDon.Columns["PhuongThucTT"] != null) dgvHoaDon.Columns["PhuongThucTT"].HeaderText = "Phương thức thanh toán";
            if (dgvHoaDon.Columns["TongTien"] != null)
            {
                dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền (đ)";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void DinhDangCotChiTietHoaDon()
        {
            if (dgvChiTietHoaDon.Columns["MaHD"] != null) dgvChiTietHoaDon.Columns["MaHD"].HeaderText = "Mã hóa đơn";
            if (dgvChiTietHoaDon.Columns["MaLo"] != null) dgvChiTietHoaDon.Columns["MaLo"].HeaderText = "Mã lô";
            if (dgvChiTietHoaDon.Columns["MaThuoc"] != null) dgvChiTietHoaDon.Columns["MaThuoc"].HeaderText = "Mã thuốc";
            if (dgvChiTietHoaDon.Columns["TenThuoc"] != null) dgvChiTietHoaDon.Columns["TenThuoc"].HeaderText = "Tên thuốc";
            if (dgvChiTietHoaDon.Columns["SoLo"] != null) dgvChiTietHoaDon.Columns["SoLo"].HeaderText = "Số lô";
            if (dgvChiTietHoaDon.Columns["HanSuDung"] != null)
            {
                dgvChiTietHoaDon.Columns["HanSuDung"].HeaderText = "Hạn sử dụng";
                dgvChiTietHoaDon.Columns["HanSuDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvChiTietHoaDon.Columns["SoLuongBan"] != null)
            {
                dgvChiTietHoaDon.Columns["SoLuongBan"].HeaderText = "Số lượng bán";
                dgvChiTietHoaDon.Columns["SoLuongBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTietHoaDon.Columns["DonGiaBan"] != null)
            {
                dgvChiTietHoaDon.Columns["DonGiaBan"].HeaderText = "Đơn giá bán (đ)";
                dgvChiTietHoaDon.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
                dgvChiTietHoaDon.Columns["DonGiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTietHoaDon.Columns["ThanhTien"] != null)
            {
                dgvChiTietHoaDon.Columns["ThanhTien"].HeaderText = "Thành tiền (đ)";
                dgvChiTietHoaDon.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvChiTietHoaDon.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void DinhDangCotThongKe()
        {
            if (dgvThongKeTheoNgay.Columns["NgayLap"] != null)
            {
                dgvThongKeTheoNgay.Columns["NgayLap"].HeaderText = "Ngày";
                dgvThongKeTheoNgay.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvThongKeTheoNgay.Columns["SoHoaDon"] != null)
            {
                dgvThongKeTheoNgay.Columns["SoHoaDon"].HeaderText = "Số hóa đơn";
                dgvThongKeTheoNgay.Columns["SoHoaDon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvThongKeTheoNgay.Columns["DoanhThu"] != null)
            {
                dgvThongKeTheoNgay.Columns["DoanhThu"].HeaderText = "Doanh thu (đ)";
                dgvThongKeTheoNgay.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
                dgvThongKeTheoNgay.Columns["DoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvThongKeTheoNgay.Columns["LoiNhuan"] != null)
            {
                dgvThongKeTheoNgay.Columns["LoiNhuan"].HeaderText = "Lợi nhuận ước tính (đ)";
                dgvThongKeTheoNgay.Columns["LoiNhuan"].DefaultCellStyle.Format = "N0";
                dgvThongKeTheoNgay.Columns["LoiNhuan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvHoaDon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCotHoaDon();
            dgvHoaDon.ClearSelection();
        }

        private void dgvChiTietHoaDon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCotChiTietHoaDon();
            dgvChiTietHoaDon.ClearSelection();
        }

        private void dgvThongKeTheoNgay_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCotThongKe();
            dgvThongKeTheoNgay.ClearSelection();
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string maHD = Convert.ToString(dgvHoaDon.Rows[e.RowIndex].Cells["MaHD"].Value);
            try
            {
                dgvChiTietHoaDon.DataSource = hoaDon.getChiTietHoaDon(maHD);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được chi tiết hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadLichSu();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }
    }
}
