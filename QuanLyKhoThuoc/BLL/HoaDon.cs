using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace QuanLyKhoThuoc
{
    class HoaDon
    {
        ThaotacCSDL db;

        public HoaDon()
        {
            db = new ThaotacCSDL();
        }

        // Định dạng tiền cho câu lệnh SQL, không phụ thuộc locale của máy
        private string Tien(decimal giaTri)
        {
            return Math.Round(giaTri, 2, MidpointRounding.AwayFromZero).ToString("0.##", CultureInfo.InvariantCulture);
        }

        public DataTable getDSHoaDon(DateTime tuNgay, DateTime denNgay)
        {
            string sql = string.Format(@"SELECT h.MaHD, h.NgayLap, h.MaNV, n.TenNV, h.PhuongThucTT, h.TongTien
                                         FROM HoaDon h
                                         INNER JOIN NhanVien n ON h.MaNV = n.MaNV
                                         WHERE h.NgayLap >= '{0}' AND h.NgayLap <= '{1}'
                                         ORDER BY h.NgayLap DESC, h.MaHD DESC",
                tuNgay.ToString("yyyy-MM-dd"), denNgay.ToString("yyyy-MM-dd"));
            return db.Execute(sql);
        }

        public DataTable getChiTietHoaDon(string maHD)
        {
            maHD = (maHD ?? "").Replace("'", "''");
            string sql = string.Format(@"SELECT ct.MaHD, ct.MaLo, l.MaThuoc, t.TenThuoc, l.SoLo, l.HanSuDung,
                                                ct.SoLuongBan, ct.DonGiaBan, ct.ThanhTien
                                         FROM ChiTietHoaDon ct
                                         INNER JOIN LoThuoc l ON ct.MaLo = l.MaLo
                                         INNER JOIN Thuoc t ON l.MaThuoc = t.MaThuoc
                                         WHERE ct.MaHD = '{0}'
                                         ORDER BY t.TenThuoc, l.HanSuDung, l.SoLo", maHD);
            return db.Execute(sql);
        }

        public string getMaHDMoi()
        {
            string sql = "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaHD, 3, LEN(MaHD) - 2) AS INT)), 0) FROM HoaDon WHERE MaHD LIKE 'HD%'";
            int max = Convert.ToInt32(db.Execute(sql).Rows[0][0]);
            return "HD" + (max + 1).ToString("D3");
        }

        // Phân bổ lô theo FEFO: lô còn hàng, chưa hết hạn, hạn sử dụng gần nhất trước.
        // Trả về DataTable các dòng phân bổ: MaLo, MaThuoc, TenThuoc, CheDoBHYT, SoLo, HanSuDung, DonGiaBan, SoLuongBan, ThanhTien.
        public DataTable getDSLoFEFO(string maThuoc, int soLuong)
        {
            if (soLuong <= 0)
                throw new ArgumentException("Số lượng bán phải lớn hơn 0.");

            string maThuocGoc = maThuoc ?? "";
            string maThuoc_Esc = maThuocGoc.Replace("'", "''");

            string sql = string.Format(@"SELECT l.MaLo, l.SoLo, l.HanSuDung, l.SoLuongTon, t.MaThuoc, t.TenThuoc, t.CheDoBHYT, t.GiaBan
                                         FROM LoThuoc l
                                         INNER JOIN Thuoc t ON l.MaThuoc = t.MaThuoc
                                         WHERE l.MaThuoc = '{0}'
                                           AND l.SoLuongTon > 0
                                           AND l.HanSuDung > CAST(GETDATE() AS DATE)
                                         ORDER BY l.HanSuDung ASC, l.MaLo ASC", maThuoc_Esc);

            DataTable loThuoc = db.Execute(sql);

            DataTable dt = new DataTable();
            dt.Columns.Add("MaLo", typeof(string));
            dt.Columns.Add("MaThuoc", typeof(string));
            dt.Columns.Add("TenThuoc", typeof(string));
            dt.Columns.Add("CheDoBHYT", typeof(string));
            dt.Columns.Add("SoLo", typeof(string));
            dt.Columns.Add("HanSuDung", typeof(DateTime));
            dt.Columns.Add("DonGiaBan", typeof(decimal));
            dt.Columns.Add("SoLuongBan", typeof(int));
            dt.Columns.Add("ThanhTien", typeof(decimal));

            int conLai = soLuong;
            int tongKhaDung = 0;
            string tenThuoc = maThuocGoc;

            foreach (DataRow row in loThuoc.Rows)
            {
                tenThuoc = row["TenThuoc"].ToString();
                int soLuongTon = Convert.ToInt32(row["SoLuongTon"]);
                tongKhaDung += soLuongTon;

                if (conLai <= 0)
                    continue;

                int soLuongLay = Math.Min(soLuongTon, conLai);
                conLai -= soLuongLay;

                decimal donGiaBan = Math.Round(Convert.ToDecimal(row["GiaBan"]), 2, MidpointRounding.AwayFromZero);
                decimal thanhTien = Math.Round(soLuongLay * donGiaBan, 2, MidpointRounding.AwayFromZero);

                dt.Rows.Add(
                    row["MaLo"].ToString(),
                    row["MaThuoc"].ToString(),
                    row["TenThuoc"].ToString(),
                    row["CheDoBHYT"].ToString(),
                    row["SoLo"].ToString(),
                    Convert.ToDateTime(row["HanSuDung"]),
                    donGiaBan,
                    soLuongLay,
                    thanhTien);
            }

            if (conLai > 0)
                throw new InvalidOperationException(string.Format("Không đủ hàng tồn kho cho thuốc {0} ({1}). Yêu cầu: {2}, khả dụng: {3}.",
                    maThuocGoc, tenThuoc, soLuong, tongKhaDung));

            return dt;
        }

        // Lưu hóa đơn + chi tiết + trừ tồn kho trong MỘT transaction.
        // chiTiet cần các cột: MaLo, SoLuongBan, DonGiaBan (các cột khác bỏ qua).
        public void thanhToan(string maHD, DateTime ngayLap, string maNV, string phuongThucTT, DataTable chiTiet)
        {
            if (chiTiet == null || chiTiet.Rows.Count == 0)
                throw new ArgumentException("Chi tiết thanh toán không được rỗng.");

            if (phuongThucTT != "Tiền mặt" && phuongThucTT != "Chuyển khoản")
                throw new ArgumentException("Phương thức thanh toán chỉ nhận 'Tiền mặt' hoặc 'Chuyển khoản'.");

            string[] cotBatBuoc = { "MaLo", "SoLuongBan", "DonGiaBan" };
            foreach (string cot in cotBatBuoc)
            {
                if (!chiTiet.Columns.Contains(cot))
                    throw new ArgumentException("Chi tiết thanh toán thiếu cột " + cot + ".");
            }

            // Gộp các dòng trùng MaLo (cùng lô có thể xuất hiện nhiều lần trong giỏ)
            Dictionary<string, int> soLuongTheoLo = new Dictionary<string, int>();
            Dictionary<string, decimal> donGiaTheoLo = new Dictionary<string, decimal>();

            foreach (DataRow row in chiTiet.Rows)
            {
                string maLo = row["MaLo"].ToString().Trim();
                int soLuongBan = Convert.ToInt32(row["SoLuongBan"]);
                decimal donGiaBan = Math.Round(Convert.ToDecimal(row["DonGiaBan"]), 2, MidpointRounding.AwayFromZero);

                if (soLuongBan <= 0)
                    throw new ArgumentException("Số lượng bán phải lớn hơn 0.");
                if (donGiaBan < 0)
                    throw new ArgumentException("Đơn giá bán phải không âm.");

                if (soLuongTheoLo.ContainsKey(maLo))
                {
                    if (donGiaTheoLo[maLo] != donGiaBan)
                        throw new ArgumentException(string.Format("Mã lô {0} có đơn giá bán khác nhau.", maLo));
                    soLuongTheoLo[maLo] += soLuongBan;
                }
                else
                {
                    soLuongTheoLo[maLo] = soLuongBan;
                    donGiaTheoLo[maLo] = donGiaBan;
                }
            }

            // Kiểm tra lô tồn tại, chưa hết hạn và đủ tồn kho
            foreach (KeyValuePair<string, int> item in soLuongTheoLo)
            {
                string maLo = item.Key;
                int soLuongBan = item.Value;
                string maLo_Esc = maLo.Replace("'", "''");

                string sqlCheck = string.Format(@"SELECT SoLuongTon,
                                                         CASE WHEN HanSuDung > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS ConHan
                                                  FROM LoThuoc
                                                  WHERE MaLo = '{0}'", maLo_Esc);
                DataTable dtLo = db.Execute(sqlCheck);

                if (dtLo.Rows.Count == 0)
                    throw new InvalidOperationException(string.Format("Không tìm thấy mã lô {0} trong LoThuoc.", maLo));

                int soLuongTon = Convert.ToInt32(dtLo.Rows[0]["SoLuongTon"]);
                int conHan = Convert.ToInt32(dtLo.Rows[0]["ConHan"]);

                if (conHan == 0)
                    throw new InvalidOperationException(string.Format("Mã lô {0} đã hết hạn sử dụng.", maLo));
                if (soLuongTon < soLuongBan)
                    throw new InvalidOperationException(string.Format("Mã lô {0} chỉ còn {1} hàng, cần bán {2}.", maLo, soLuongTon, soLuongBan));
            }

            // Tính tổng tiền hóa đơn
            decimal tongTien = 0;
            foreach (KeyValuePair<string, int> item in soLuongTheoLo)
            {
                decimal thanhTien = Math.Round(item.Value * donGiaTheoLo[item.Key], 2, MidpointRounding.AwayFromZero);
                tongTien += thanhTien;
            }
            tongTien = Math.Round(tongTien, 2, MidpointRounding.AwayFromZero);

            string maHD_Esc = (maHD ?? "").Replace("'", "''");
            string maNV_Esc = (maNV ?? "").Replace("'", "''");
            string phuongThuc_Esc = phuongThucTT.Replace("'", "''");

            List<string> dsSql = new List<string>();

            // 1. Lưu hóa đơn
            dsSql.Add(string.Format("INSERT INTO HoaDon (MaHD, NgayLap, MaNV, PhuongThucTT, TongTien) VALUES ('{0}', '{1}', '{2}', N'{3}', {4})",
                maHD_Esc, ngayLap.ToString("yyyy-MM-dd"), maNV_Esc, phuongThuc_Esc, Tien(tongTien)));

            // 2. Lưu chi tiết hóa đơn (mỗi lô một dòng)
            foreach (KeyValuePair<string, int> item in soLuongTheoLo)
            {
                string maLo = item.Key;
                int soLuongBan = item.Value;
                decimal donGiaBan = donGiaTheoLo[maLo];
                decimal thanhTien = Math.Round(soLuongBan * donGiaBan, 2, MidpointRounding.AwayFromZero);

                dsSql.Add(string.Format("INSERT INTO ChiTietHoaDon (MaHD, MaLo, SoLuongBan, DonGiaBan, ThanhTien) VALUES ('{0}', '{1}', {2}, {3}, {4})",
                    maHD_Esc, maLo.Replace("'", "''"), soLuongBan, Tien(donGiaBan), Tien(thanhTien)));
            }

            // 3. Trừ tồn kho (nằm trong cùng transaction)
            foreach (KeyValuePair<string, int> item in soLuongTheoLo)
            {
                dsSql.Add(string.Format("UPDATE LoThuoc SET SoLuongTon = SoLuongTon - {0} WHERE MaLo = '{1}'",
                    item.Value, item.Key.Replace("'", "''")));
            }

            db.ExecuteTransaction(dsSql);
        }

        // Tổng số hóa đơn, tổng doanh thu, tổng lợi nhuận ước tính (Doanh thu - Giá vốn nhập)
        public DataTable thongKeTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            string tu = tuNgay.ToString("yyyy-MM-dd");
            string den = denNgay.ToString("yyyy-MM-dd");
            string sql = string.Format(@"SELECT
                    (SELECT COUNT(*) FROM HoaDon WHERE NgayLap >= '{0}' AND NgayLap <= '{1}') AS TongSoHoaDon,
                    ISNULL((SELECT SUM(TongTien) FROM HoaDon WHERE NgayLap >= '{0}' AND NgayLap <= '{1}'), 0) AS TongDoanhThu,
                    ISNULL((SELECT SUM(ct.ThanhTien - ct.SoLuongBan * l.GiaNhap)
                            FROM ChiTietHoaDon ct
                            INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                            INNER JOIN LoThuoc l ON ct.MaLo = l.MaLo
                            WHERE hd.NgayLap >= '{0}' AND hd.NgayLap <= '{1}'), 0) AS TongLoiNhuan",
                tu, den);
            return db.Execute(sql);
        }

        // Doanh thu và lợi nhuận ước tính theo từng ngày có hóa đơn
        public DataTable thongKeTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string tu = tuNgay.ToString("yyyy-MM-dd");
            string den = denNgay.ToString("yyyy-MM-dd");
            string sql = string.Format(@"SELECT hd.NgayLap,
                                                COUNT(hd.MaHD) AS SoHoaDon,
                                                ISNULL(SUM(hd.TongTien), 0) AS DoanhThu,
                                                ISNULL(SUM(ln.LoiNhuan), 0) AS LoiNhuan
                                         FROM HoaDon hd
                                         LEFT JOIN (SELECT ct.MaHD, SUM(ct.ThanhTien - ct.SoLuongBan * l.GiaNhap) AS LoiNhuan
                                                    FROM ChiTietHoaDon ct
                                                    INNER JOIN LoThuoc l ON ct.MaLo = l.MaLo
                                                    GROUP BY ct.MaHD) ln ON ln.MaHD = hd.MaHD
                                         WHERE hd.NgayLap >= '{0}' AND hd.NgayLap <= '{1}'
                                         GROUP BY hd.NgayLap
                                         ORDER BY hd.NgayLap",
                tu, den);
            return db.Execute(sql);
        }
    }
}
