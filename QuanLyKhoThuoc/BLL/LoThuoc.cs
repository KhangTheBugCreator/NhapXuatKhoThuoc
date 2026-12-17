using System;
using System.Data;

namespace QuanLyKhoThuoc
{
    class LoThuoc
    {
        ThaotacCSDL db;

        public LoThuoc()
        {
            db = new ThaotacCSDL();
        }

        public DataTable getDSLoThuoc()
        {
            string sql = @"
                SELECT l.MaLo, t.TenThuoc, l.SoLo, l.HanSuDung, l.SoLuongTon, 
                CASE 
                    WHEN l.HanSuDung < CAST(GETDATE() AS DATE) THEN N'Đã hết hạn' 
                    WHEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) <= 30 THEN N'Sắp hết hạn' 
                    ELSE N'Còn hạn' 
                END AS TrangThaiHSD 
                FROM LoThuoc l 
                INNER JOIN Thuoc t ON l.MaThuoc = t.MaThuoc 
                ORDER BY l.HanSuDung, l.MaLo";
            return db.Execute(sql);
        }

        public DataTable timKiemLoThuoc(string tuKhoa, string boLocHSD)
        {
            tuKhoa = tuKhoa.Replace("'", "''");
            string sql = string.Format(@"SELECT l.MaLo, t.TenThuoc, l.SoLo, l.HanSuDung, l.SoLuongTon, 
                           CASE 
                               WHEN l.HanSuDung < CAST(GETDATE() AS DATE) THEN N'Đã hết hạn' 
                               WHEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) <= 30 THEN N'Sắp hết hạn' 
                               ELSE N'Còn hạn' 
                           END AS TrangThaiHSD 
                           FROM LoThuoc l 
                           INNER JOIN Thuoc t ON l.MaThuoc = t.MaThuoc 
                           WHERE t.TenThuoc LIKE N'%{0}%'", tuKhoa);
            if (boLocHSD == "Đã hết hạn")
            {
                sql += " AND l.HanSuDung < CAST(GETDATE() AS DATE)";
            }
            else if (boLocHSD == "Sắp hết hạn" || boLocHSD == "Sắp hết hạn <= 30 ngày")
            {
                sql += " AND l.HanSuDung >= CAST(GETDATE() AS DATE) AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) <= 30";
            }
            sql += " ORDER BY l.HanSuDung, l.MaLo";
            return db.Execute(sql);
        }

        public void xuatHuyLoHetHan()
        {
            string sql = "UPDATE LoThuoc SET SoLuongTon = 0 WHERE HanSuDung < CAST(GETDATE() AS DATE) AND SoLuongTon > 0";
            db.ExecuteNonQuery(sql);
        }

        public string getMaLoMoi()
        {
            string sql = "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaLo, 2, LEN(MaLo) - 1) AS INT)), 0) FROM LoThuoc WHERE MaLo LIKE 'L%'";
            int maxSo = Convert.ToInt32(db.Execute(sql).Rows[0][0]);
            maxSo += 1;
            return "L" + maxSo.ToString("D3");
        }
    }
}
