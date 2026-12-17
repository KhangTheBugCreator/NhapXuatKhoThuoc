using System;
using System.Data;

namespace QuanLyKhoThuoc
{
    class NhanVien
    {
        ThaotacCSDL db;

        public NhanVien()
        {
            db = new ThaotacCSDL();
        }

        public DataTable dangNhap(string tenDangNhap, string matKhau)
        {
            tenDangNhap = tenDangNhap.Replace("'", "''");
            matKhau = matKhau.Replace("'", "''");
            string sql = string.Format("SELECT MaNV, TenNV, VaiTro FROM NhanVien WHERE TenDangNhap = N'{0}' AND MatKhau = N'{1}'", tenDangNhap, matKhau);
            return db.Execute(sql);
        }

        public DataTable getDSNhanVien()
        {
            string sql = "SELECT MaNV, TenNV, TenDangNhap, VaiTro FROM NhanVien ORDER BY MaNV";
            return db.Execute(sql);
        }

        // Phân quyền menu theo tài khoản đang đăng nhập (dựa trên VaiTro):
        // - Quản lý kho: được tất cả các menu.
        // - Dược sĩ bán thuốc: chỉ được Bán thuốc và Thống kê.
        public bool coQuyen(string vaiTro, string maChucNang)
        {
            if (vaiTro == "Quản lý kho")
                return true;

            if (vaiTro == "Dược sĩ bán thuốc")
            {
                switch (maChucNang)
                {
                    case "BanThuoc":
                    case "ThongKe":
                        return true;
                    default:
                        return false;
                }
            }

            return false;
        }
    }
}
