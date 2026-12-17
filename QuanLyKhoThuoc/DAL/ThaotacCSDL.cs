using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyKhoThuoc
{
    class ThaotacCSDL
    {
        SqlConnection sqlConn;

        public ThaotacCSDL()
        {
            // Đã chốt dùng instance SQLEXPRESS trên máy (thay cho Data Source=. trong skill.md)
            string strCnn = "Data Source=.\\SQLEXPRESS;Database=QL_KhoThuocPhongKham;Integrated Security=True";
            sqlConn = new SqlConnection(strCnn);
        }

        // Dùng cho câu lệnh SELECT trả về bảng dữ liệu
        public DataTable Execute(string sqlStr)
        {
            SqlDataAdapter da = new SqlDataAdapter(sqlStr, sqlConn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds.Tables[0];
        }

        // Dùng cho câu lệnh Thêm, Xóa, Sửa đơn lẻ (INSERT, UPDATE, DELETE)
        public void ExecuteNonQuery(string strSQL)
        {
            SqlCommand sqlcmd = new SqlCommand(strSQL, sqlConn);
            sqlConn.Open();
            sqlcmd.ExecuteNonQuery();
            sqlConn.Close();
        }

        // Dùng khi cần lưu nhiều bảng cùng lúc (Lập phiếu nhập / Thanh toán hóa đơn)
        public void ExecuteTransaction(List<string> dsCauLenhSQL)
        {
            sqlConn.Open();
            SqlTransaction trans = sqlConn.BeginTransaction();
            try
            {
                foreach (string sql in dsCauLenhSQL)
                {
                    SqlCommand cmd = new SqlCommand(sql, sqlConn, trans);
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
