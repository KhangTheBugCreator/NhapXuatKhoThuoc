using System;
using System.Data;

namespace QuanLyKhoThuoc
{
    class LoaiThuoc
    {
        ThaotacCSDL db;

        public LoaiThuoc()
        {
            db = new ThaotacCSDL();
        }

        public DataTable getDSLoaiThuoc()
        {
            string sql = "SELECT MaLoai, TenLoai, MoTa FROM LoaiThuoc ORDER BY MaLoai";
            return db.Execute(sql);
        }

        public void addLoaiThuoc(string maLoai, string tenLoai, string moTa)
        {
            maLoai = maLoai.Replace("'", "''");
            tenLoai = tenLoai.Replace("'", "''");
            moTa = moTa.Replace("'", "''");
            string sql = string.Format("INSERT INTO LoaiThuoc VALUES('{0}', N'{1}', N'{2}')", maLoai, tenLoai, moTa);
            db.ExecuteNonQuery(sql);
        }

        public void updateLoaiThuoc(string maLoai, string tenLoai, string moTa)
        {
            maLoai = maLoai.Replace("'", "''");
            tenLoai = tenLoai.Replace("'", "''");
            moTa = moTa.Replace("'", "''");
            string sql = string.Format("UPDATE LoaiThuoc SET TenLoai = N'{1}', MoTa = N'{2}' WHERE MaLoai = '{0}'", maLoai, tenLoai, moTa);
            db.ExecuteNonQuery(sql);
        }

        public void deleteLoaiThuoc(string maLoai)
        {
            maLoai = maLoai.Replace("'", "''");
            string sql = string.Format("DELETE FROM LoaiThuoc WHERE MaLoai = '{0}'", maLoai);
            db.ExecuteNonQuery(sql);
        }
    }
}
