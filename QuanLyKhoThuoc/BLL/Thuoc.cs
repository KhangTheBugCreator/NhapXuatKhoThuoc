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

        public DataTable getDSThuoc()
        {
            string sql = @"SELECT t.MaThuoc, t.TenThuoc, t.HoatChat, l.TenLoai, t.DonViTinh, t.GiaBan, t.CheDoBHYT, t.MaLoai 
                           FROM Thuoc t INNER JOIN LoaiThuoc l ON t.MaLoai = l.MaLoai 
                           ORDER BY t.MaThuoc";
            return db.Execute(sql);
        }

        public DataTable timKiemThuoc(string tuKhoa, string cheDo, string maLoai)
        {
            tuKhoa = tuKhoa.Replace("'", "''");
            cheDo = cheDo.Replace("'", "''");
            maLoai = maLoai.Replace("'", "''");
            string sql = string.Format(@"SELECT t.MaThuoc, t.TenThuoc, t.HoatChat, l.TenLoai, t.DonViTinh, t.GiaBan, t.CheDoBHYT, t.MaLoai 
                                       FROM Thuoc t INNER JOIN LoaiThuoc l ON t.MaLoai = l.MaLoai 
                                       WHERE (t.TenThuoc LIKE N'%{0}%' OR t.HoatChat LIKE N'%{0}%')", tuKhoa);
            if (cheDo != "" && cheDo != "Tất cả")
            {
                sql += string.Format(" AND t.CheDoBHYT = N'{0}'", cheDo);
            }
            if (maLoai != "Tất cả" && maLoai != "")
            {
                sql += string.Format(" AND t.MaLoai = '{0}'", maLoai);
            }
            sql += " ORDER BY t.MaThuoc";
            return db.Execute(sql);
        }

        public DataTable getDSThuocKhaDung(string tuKhoa, string cheDo)
        {
            tuKhoa = tuKhoa.Replace("'", "''");
            cheDo = cheDo.Replace("'", "''");
            string sql = string.Format(@"SELECT t.MaThuoc, t.TenThuoc, t.HoatChat, l.TenLoai, t.DonViTinh, t.GiaBan, t.CheDoBHYT, t.MaLoai,
          (SELECT ISNULL(SUM(lo.SoLuongTon), 0) FROM LoThuoc lo WHERE lo.MaThuoc = t.MaThuoc AND lo.SoLuongTon > 0 AND lo.HanSuDung > CAST(GETDATE() AS DATE)) AS SoLuongKhaDung
          FROM Thuoc t INNER JOIN LoaiThuoc l ON t.MaLoai = l.MaLoai
          WHERE EXISTS (SELECT 1 FROM LoThuoc lo WHERE lo.MaThuoc = t.MaThuoc AND lo.SoLuongTon > 0 AND lo.HanSuDung > CAST(GETDATE() AS DATE))
          AND (t.TenThuoc LIKE N'%{0}%' OR t.HoatChat LIKE N'%{0}%')", tuKhoa);
            if (cheDo == "Bảo hiểm y tế" || cheDo == "Dịch vụ")
            {
                sql += string.Format(" AND (t.CheDoBHYT = N'{0}' OR t.CheDoBHYT = N'Cả hai')", cheDo);
            }
            else if (cheDo == "Cả hai")
            {
                sql += " AND t.CheDoBHYT = N'Cả hai'";
            }
            sql += " ORDER BY t.TenThuoc";
            return db.Execute(sql);
        }

        public void addThuoc(string maThuoc, string tenThuoc, string hoatChat, string donViTinh, decimal giaBan, string cheDoBHYT, string maLoai)
        {
            tenThuoc = tenThuoc.Replace("'", "''");
            hoatChat = hoatChat.Replace("'", "''");
            donViTinh = donViTinh.Replace("'", "''");
            cheDoBHYT = cheDoBHYT.Replace("'", "''");
            maThuoc = maThuoc.Replace("'", "''");
            maLoai = maLoai.Replace("'", "''");
            string sql = string.Format("INSERT INTO Thuoc VALUES('{0}', N'{1}', N'{2}', N'{3}', {4}, N'{5}', '{6}')", 
                maThuoc, tenThuoc, hoatChat, donViTinh, giaBan, cheDoBHYT, maLoai);
            db.ExecuteNonQuery(sql);
        }

        public void updateThuoc(string maThuoc, string tenThuoc, string hoatChat, string donViTinh, decimal giaBan, string cheDoBHYT, string maLoai)
        {
            tenThuoc = tenThuoc.Replace("'", "''");
            hoatChat = hoatChat.Replace("'", "''");
            donViTinh = donViTinh.Replace("'", "''");
            cheDoBHYT = cheDoBHYT.Replace("'", "''");
            maThuoc = maThuoc.Replace("'", "''");
            maLoai = maLoai.Replace("'", "''");
            string sql = string.Format(@"UPDATE Thuoc SET TenThuoc = N'{1}', HoatChat = N'{2}', DonViTinh = N'{3}', 
                                       GiaBan = {4}, CheDoBHYT = N'{5}', MaLoai = '{6}' WHERE MaThuoc = '{0}'", 
                maThuoc, tenThuoc, hoatChat, donViTinh, giaBan, cheDoBHYT, maLoai);
            db.ExecuteNonQuery(sql);
        }

        public void deleteThuoc(string maThuoc)
        {
            maThuoc = maThuoc.Replace("'", "''");
            string sql = string.Format("DELETE FROM Thuoc WHERE MaThuoc = '{0}'", maThuoc);
            db.ExecuteNonQuery(sql);
        }
    }
}
