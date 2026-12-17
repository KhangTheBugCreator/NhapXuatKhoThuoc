using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmLoThuoc : Form
    {
        LoThuoc loThuoc = new LoThuoc();

        bool dangKhoiTao = false;
        string boLocHienTai = "";

        public frmLoThuoc()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        private void CaiDatGiaoDienChuan()
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Font = f10;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            grpBoLoc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            foreach (Control c in grpBoLoc.Controls) c.Font = f10;

            dgvLoThuoc.Font = f10;
            dgvLoThuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvLoThuoc.ColumnHeadersHeight = 34;
            dgvLoThuoc.RowTemplate.Height = 30;
            dgvLoThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoThuoc.MultiSelect = false;
            dgvLoThuoc.ReadOnly = true;
            dgvLoThuoc.AllowUserToAddRows = false;
            dgvLoThuoc.RowHeadersVisible = false;
            dgvLoThuoc.AllowUserToResizeRows = false;
        }

        private void frmLoThuoc_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            txtTimKiem.Clear();
            boLocHienTai = "";
            dangKhoiTao = false;
            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                dgvLoThuoc.DataSource = loThuoc.timKiemLoThuoc(txtTimKiem.Text.Trim(), boLocHienTai);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách lô thuốc: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCot()
        {
            if (dgvLoThuoc.Columns["MaLo"] != null) dgvLoThuoc.Columns["MaLo"].HeaderText = "Mã lô";
            if (dgvLoThuoc.Columns["TenThuoc"] != null) dgvLoThuoc.Columns["TenThuoc"].HeaderText = "Tên thuốc";
            if (dgvLoThuoc.Columns["SoLo"] != null) dgvLoThuoc.Columns["SoLo"].HeaderText = "Số lô NSX";
            if (dgvLoThuoc.Columns["HanSuDung"] != null)
            {
                dgvLoThuoc.Columns["HanSuDung"].HeaderText = "Ngày hết hạn";
                dgvLoThuoc.Columns["HanSuDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvLoThuoc.Columns["SoLuongTon"] != null)
            {
                dgvLoThuoc.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
                dgvLoThuoc.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvLoThuoc.Columns["TrangThaiHSD"] != null) dgvLoThuoc.Columns["TrangThaiHSD"].HeaderText = "Trạng thái HSD";
        }

        // Tô nền cảnh báo: MistyRose cho lô đã hết hạn, LightYellow cho lô sắp hết hạn (<= 30 ngày)
        private void ToMauCanhBao()
        {
            foreach (DataGridViewRow row in dgvLoThuoc.Rows)
            {
                string trangThai = Convert.ToString(row.Cells["TrangThaiHSD"].Value);
                if (trangThai == "Đã hết hạn")
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                else if (trangThai == "Sắp hết hạn")
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else
                    row.DefaultCellStyle.BackColor = Color.Empty;
            }
        }

        private void dgvLoThuoc_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCot();
            ToMauCanhBao();
            dgvLoThuoc.ClearSelection();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) LoadDanhSach();
        }

        private void btnTatCaLo_Click(object sender, EventArgs e)
        {
            boLocHienTai = "";
            LoadDanhSach();
        }

        private void btnSapHetHan_Click(object sender, EventArgs e)
        {
            boLocHienTai = "Sắp hết hạn <= 30 ngày";
            LoadDanhSach();
        }

        private void btnDaHetHan_Click(object sender, EventArgs e)
        {
            boLocHienTai = "Đã hết hạn";
            LoadDanhSach();
        }

        private void btnXuatHuy_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Đặt số lượng tồn = 0 cho tất cả lô đã hết hạn không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                loThuoc.xuatHuyLoHetHan();
                LoadDanhSach();
                MessageBox.Show("Đã xuất hủy các lô hết hạn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất hủy lô hết hạn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
