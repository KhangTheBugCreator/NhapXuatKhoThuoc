using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace QuanLyKhoThuoc
{
    class PhieuNhap
    {
        ThaotacCSDL db;

        public PhieuNhap()
        {
            db = new ThaotacCSDL();
        }

        // Định dạng tiền cho câu lệnh SQL, không phụ thuộc locale của máy
        private string Tien(decimal giaTri)
        {
            return Math.Round(giaTri, 2, MidpointRounding.AwayFromZero).ToString("0.##", CultureInfo.InvariantCulture);
        }

        public DataTable getDSPhieuNhap(DateTime tuNgay, DateTime denNgay)
        {
            // TenNCC: ưu tiên ảnh chụp tên NCC lúc lập phiếu; phiếu cũ chưa có snapshot thì lấy tên NCC hiện tại
            string sql = string.Format(@"SELECT p.MaPN, p.NgayNhap, p.MaNV, n.TenNV, p.MaNCC, ISNULL(p.TenNCC, c.TenNCC) AS TenNCC, p.TongTien, p.GhiChu
                                         FROM PhieuNhap p
                                         INNER JOIN NhanVien n ON p.MaNV = n.MaNV
                                         INNER JOIN NhaCungCap c ON p.MaNCC = c.MaNCC
                                         WHERE p.NgayNhap >= '{0}' AND p.NgayNhap <= '{1}'
                                         ORDER BY p.NgayNhap DESC, p.MaPN DESC",
                tuNgay.ToString("yyyy-MM-dd"), denNgay.ToString("yyyy-MM-dd"));
            return db.Execute(sql);
        }

        // Giá nhập trả về là giá lịch sử đã lưu trên ChiTietPhieuNhap tại thời điểm nhập
        public DataTable getChiTietPhieuNhap(string maPN)
        {
            maPN = (maPN ?? "").Replace("'", "''");
            string sql = string.Format(@"SELECT ct.MaPN, ct.MaThuoc, t.TenThuoc, ct.SoLo, ct.HanSuDung, ct.SoLuongNhap, ct.GiaNhap,
                                                ct.SoLuongNhap * ct.GiaNhap AS ThanhTien
                                         FROM ChiTietPhieuNhap ct
                                         INNER JOIN Thuoc t ON ct.MaThuoc = t.MaThuoc
                                         WHERE ct.MaPN = '{0}'
                                         ORDER BY t.TenThuoc, ct.HanSuDung, ct.SoLo", maPN);
            return db.Execute(sql);
        }

        public string getMaPNMoi()
        {
            string sql = "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaPN, 3, LEN(MaPN) - 2) AS INT)), 0) FROM PhieuNhap WHERE MaPN LIKE 'PN%'";
            int max = Convert.ToInt32(db.Execute(sql).Rows[0][0]);
            return "PN" + (max + 1).ToString("D3");
        }

        // Lưu phiếu nhập + chi tiết + cộng tồn kho trong MỘT transaction.
        // chiTiet cần các cột: MaThuoc, SoLo, HanSuDung, SoLuongNhap, GiaNhap (các cột khác bỏ qua).
        public void nhapKho(string maPN, DateTime ngayNhap, string maNV, string maNCC, string ghiChu, DataTable chiTiet)
        {
            if (chiTiet == null || chiTiet.Rows.Count == 0)
                throw new ArgumentException("Chi tiết phiếu nhập không được rỗng.");

            string[] cotBatBuoc = { "MaThuoc", "SoLo", "HanSuDung", "SoLuongNhap", "GiaNhap" };
            foreach (string cot in cotBatBuoc)
            {
                if (!chiTiet.Columns.Contains(cot))
                    throw new ArgumentException("Chi tiết phiếu nhập thiếu cột " + cot + ".");
            }

            // Kiểm tra dữ liệu và khóa trùng (MaThuoc, SoLo, HanSuDung) trước khi dựng SQL
            HashSet<string> khoaDaCo = new HashSet<string>();
            foreach (DataRow row in chiTiet.Rows)
            {
                string maThuoc = row["MaThuoc"].ToString();
                string soLo = row["SoLo"].ToString();
                DateTime hanSuDung = Convert.ToDateTime(row["HanSuDung"]);
                int soLuongNhap = Convert.ToInt32(row["SoLuongNhap"]);
                decimal giaNhap = Convert.ToDecimal(row["GiaNhap"]);

                if (soLuongNhap <= 0)
                    throw new ArgumentException("Số lượng nhập phải lớn hơn 0.");
                if (giaNhap < 0)
                    throw new ArgumentException("Giá nhập phải không âm.");

                string khoa = maThuoc + "|" + soLo + "|" + hanSuDung.ToString("yyyy-MM-dd");
                if (!khoaDaCo.Add(khoa))
                    throw new ArgumentException("Chi tiết phiếu nhập bị trùng thuốc, số lô và hạn sử dụng. Vui lòng gộp dòng trước khi lưu.");
            }

            // Tổng tiền phiếu = tổng (Số lượng nhập * Giá nhập), giá nhập làm tròn 2 chữ số cho khớp DECIMAL(18,2)
            decimal tongTien = 0;
            foreach (DataRow row in chiTiet.Rows)
            {
                int soLuongNhap = Convert.ToInt32(row["SoLuongNhap"]);
                decimal giaNhap = Math.Round(Convert.ToDecimal(row["GiaNhap"]), 2, MidpointRounding.AwayFromZero);
                tongTien += soLuongNhap * giaNhap;
            }
            tongTien = Math.Round(tongTien, 2, MidpointRounding.AwayFromZero);

            string maPN_Esc = (maPN ?? "").Replace("'", "''");
            string maNV_Esc = (maNV ?? "").Replace("'", "''");
            string maNCC_Esc = (maNCC ?? "").Replace("'", "''");
            string ghiChu_Esc = (ghiChu ?? "").Replace("'", "''");

            // Lấy tên NCC tại thời điểm nhập để lưu snapshot vào phiếu nhập (xem lại lịch sử sau này)
            string sqlNCC = string.Format("SELECT TenNCC FROM NhaCungCap WHERE MaNCC = '{0}' AND Deleted = 0", maNCC_Esc);
            DataTable dtNCC = db.Execute(sqlNCC);
            if (dtNCC.Rows.Count == 0)
                throw new ArgumentException(string.Format("Nhà cung cấp {0} không tồn tại hoặc đã bị xóa.", maNCC ?? ""));
            string tenNCC_Esc = dtNCC.Rows[0]["TenNCC"].ToString().Replace("'", "''");

            List<string> dsSql = new List<string>();

            // 1. Lưu phiếu nhập
            dsSql.Add(string.Format("INSERT INTO PhieuNhap (MaPN, NgayNhap, MaNV, MaNCC, TenNCC, TongTien, GhiChu) VALUES ('{0}', '{1}', '{2}', '{3}', N'{4}', {5}, N'{6}')",
                maPN_Esc, ngayNhap.ToString("yyyy-MM-dd"), maNV_Esc, maNCC_Esc, tenNCC_Esc, Tien(tongTien), ghiChu_Esc));

            // 2. Lưu chi tiết phiếu nhập
            foreach (DataRow row in chiTiet.Rows)
            {
                string maThuoc = row["MaThuoc"].ToString().Replace("'", "''");
                string soLo = row["SoLo"].ToString().Replace("'", "''");
                string hanSuDung = Convert.ToDateTime(row["HanSuDung"]).ToString("yyyy-MM-dd");
                int soLuongNhap = Convert.ToInt32(row["SoLuongNhap"]);
                decimal giaNhap = Math.Round(Convert.ToDecimal(row["GiaNhap"]), 2, MidpointRounding.AwayFromZero);

                dsSql.Add(string.Format("INSERT INTO ChiTietPhieuNhap (MaPN, MaThuoc, SoLo, HanSuDung, SoLuongNhap, GiaNhap) VALUES ('{0}', '{1}', N'{2}', '{3}', {4}, {5})",
                    maPN_Esc, maThuoc, soLo, hanSuDung, soLuongNhap, Tien(giaNhap)));
            }

            // 3. Cộng tồn kho vào lô trùng (MaThuoc, SoLo, HanSuDung) hoặc thêm lô mới.
            //    MaLo mới được cấp tuần tự trong cùng phiếu (lấy max một lần trước khi tăng).
            int maxLo = -1;
            foreach (DataRow row in chiTiet.Rows)
            {
                string maThuoc = row["MaThuoc"].ToString().Replace("'", "''");
                string soLo = row["SoLo"].ToString().Replace("'", "''");
                string hanSuDung = Convert.ToDateTime(row["HanSuDung"]).ToString("yyyy-MM-dd");
                int soLuongNhap = Convert.ToInt32(row["SoLuongNhap"]);
                decimal giaNhap = Math.Round(Convert.ToDecimal(row["GiaNhap"]), 2, MidpointRounding.AwayFromZero);

                string sqlLo = string.Format("SELECT MaLo FROM LoThuoc WHERE MaThuoc = '{0}' AND SoLo = N'{1}' AND HanSuDung = '{2}'",
                    maThuoc, soLo, hanSuDung);
                DataTable dtLo = db.Execute(sqlLo);

                if (dtLo.Rows.Count > 0)
                {
                    // Lô đã có (kể cả lô đang tồn 0): cộng tồn, giữ nguyên GiaNhap của lô
                    string maLo = dtLo.Rows[0]["MaLo"].ToString().Replace("'", "''");
                    dsSql.Add(string.Format("UPDATE LoThuoc SET SoLuongTon = SoLuongTon + {0} WHERE MaLo = '{1}'",
                        soLuongNhap, maLo));
                }
                else
                {
                    if (maxLo < 0)
                    {
                        string sqlMax = "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaLo, 2, LEN(MaLo) - 1) AS INT)), 0) FROM LoThuoc WHERE MaLo LIKE 'L%'";
                        maxLo = Convert.ToInt32(db.Execute(sqlMax).Rows[0][0]);
                    }
                    maxLo++;
                    string maLoMoi = "L" + maxLo.ToString("D3");
                    dsSql.Add(string.Format("INSERT INTO LoThuoc (MaLo, MaThuoc, SoLo, HanSuDung, SoLuongTon, GiaNhap) VALUES ('{0}', '{1}', N'{2}', '{3}', {4}, {5})",
                        maLoMoi, maThuoc, soLo, hanSuDung, soLuongNhap, Tien(giaNhap)));
                }
            }

            db.ExecuteTransaction(dsSql);
        }
    }
}
