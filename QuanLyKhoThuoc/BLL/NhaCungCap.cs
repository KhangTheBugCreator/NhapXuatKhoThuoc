using System;
using System.Data;

namespace QuanLyKhoThuoc
{
    class NhaCungCap
    {
        ThaotacCSDL db;

        public NhaCungCap()
        {
            db = new ThaotacCSDL();
        }

        // Cột 0 là Mã, Cột 1 là Tên để tự động khớp ComboBox
        public DataTable getDSNhaCungCap()
        {
            string sql = "SELECT MaNCC, TenNCC, DienThoai, DiaChi FROM NhaCungCap WHERE Deleted = 0 ORDER BY MaNCC";
            return db.Execute(sql);
        }

        public DataTable timKiemNhaCungCap(string tuKhoa)
        {
            tuKhoa = (tuKhoa ?? "").Replace("'", "''");
            string sql = string.Format(@"SELECT MaNCC, TenNCC, DienThoai, DiaChi
                                         FROM NhaCungCap
                                         WHERE Deleted = 0
                                           AND (MaNCC LIKE N'%{0}%' OR TenNCC LIKE N'%{0}%'
                                             OR DienThoai LIKE N'%{0}%' OR DiaChi LIKE N'%{0}%')
                                         ORDER BY MaNCC", tuKhoa);
            return db.Execute(sql);
        }

        public void addNhaCungCap(string maNCC, string tenNCC, string dienThoai, string diaChi)
        {
            string maNCCGoc = maNCC ?? "";
            string maNCC_Esc = maNCCGoc.Replace("'", "''");
            tenNCC = (tenNCC ?? "").Replace("'", "''");
            dienThoai = (dienThoai ?? "").Replace("'", "''");
            diaChi = (diaChi ?? "").Replace("'", "''");

            // Nếu mã đã tồn tại: đang hoạt động thì báo trùng; đã xóa mềm thì khôi phục lại
            string sqlKiemTra = string.Format("SELECT Deleted FROM NhaCungCap WHERE MaNCC = '{0}'", maNCC_Esc);
            DataTable dt = db.Execute(sqlKiemTra);
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToBoolean(dt.Rows[0]["Deleted"]))
                {
                    string sqlKhoiPhuc = string.Format("UPDATE NhaCungCap SET TenNCC = N'{1}', DienThoai = N'{2}', DiaChi = N'{3}', Deleted = 0 WHERE MaNCC = '{0}'",
                        maNCC_Esc, tenNCC, dienThoai, diaChi);
                    db.ExecuteNonQuery(sqlKhoiPhuc);
                    return;
                }
                throw new ArgumentException(string.Format("Mã nhà cung cấp {0} đã tồn tại.", maNCCGoc));
            }

            string sql = string.Format("INSERT INTO NhaCungCap (MaNCC, TenNCC, DienThoai, DiaChi, Deleted) VALUES ('{0}', N'{1}', N'{2}', N'{3}', 0)",
                maNCC_Esc, tenNCC, dienThoai, diaChi);
            db.ExecuteNonQuery(sql);
        }

        public void updateNhaCungCap(string maNCC, string tenNCC, string dienThoai, string diaChi)
        {
            maNCC = (maNCC ?? "").Replace("'", "''");
            tenNCC = (tenNCC ?? "").Replace("'", "''");
            dienThoai = (dienThoai ?? "").Replace("'", "''");
            diaChi = (diaChi ?? "").Replace("'", "''");
            string sql = string.Format("UPDATE NhaCungCap SET TenNCC = N'{0}', DienThoai = N'{1}', DiaChi = N'{2}' WHERE MaNCC = '{3}' AND Deleted = 0",
                tenNCC, dienThoai, diaChi, maNCC);
            db.ExecuteNonQuery(sql);
        }

        public void deleteNhaCungCap(string maNCC)
        {
            string maNCCGoc = maNCC ?? "";
            string maNCC_Esc = maNCCGoc.Replace("'", "''");
            // Xóa mềm: giữ lại dòng NCC để lịch sử phiếu nhập và giá nhập lúc nhập không bị mất
            string sql = string.Format("UPDATE NhaCungCap SET Deleted = 1 WHERE MaNCC = '{0}'", maNCC_Esc);
            db.ExecuteNonQuery(sql);
        }

        // Đếm số phiếu nhập đang tham chiếu nhà cung cấp (dùng để kiểm tra trước khi xóa)
        public int getSoPhieuNhapTheoNCC(string maNCC)
        {
            maNCC = (maNCC ?? "").Replace("'", "''");
            string sql = string.Format("SELECT COUNT(*) FROM PhieuNhap WHERE MaNCC = '{0}'", maNCC);
            return Convert.ToInt32(db.Execute(sql).Rows[0][0]);
        }
    }
}
