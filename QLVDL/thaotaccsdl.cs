using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLVDL
{
    internal class thaotaccsdl
    {
        //cach thao tac vs csdl( ssms)
        private readonly string strKetNoi = @"Data Source=.;Initial Catalog=QLNCT;Integrated Security=True;TrustServerCertificate=True";

        public thaotaccsdl()
        {
        }

        // cau lenh select tu csdl
        public DataTable execute(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection ketnoi = new SqlConnection(strKetNoi))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, ketnoi))
            {
                da.Fill(dt);
            }
            return dt;
        }

        // cau lenh insert, update, delete tu csdl
        public void executeNonQuery(string sql)
        {
            using (SqlConnection conn = new SqlConnection(strKetNoi))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void kiemTraKetNoi()
        {
            using (SqlConnection ketnoi = new SqlConnection(strKetNoi))
            {
                ketnoi.Open();
            }
        }
        //public thaotaccsdl()
        //{
        //    string ketnoi = @"Data Source=.;Initial Catalog=QLNCT;Integrated Security=True;TrustServerCertificate=True";

        //    this.ketnoi = new SqlConnection(ketnoi);

        //}
        //cau lenh select tu csdl
        //public DataTable execute(string sql)
        //{
        //    da = new SqlDataAdapter(sql, ketnoi);
        //    ds = new DataSet();
        //    da.Fill(ds);
        //    return ds.Tables[0];

        //}
        // cau lenh insert, update, delete tu csdl
        //public void executeNonQuery(string sql)
        //{
        //    try
        //    {
        //        ketnoi.Open();
        //        lenh = new SqlCommand(sql, ketnoi);
        //        lenh.ExecuteNonQuery();
        //    }
        //    finally
        //    {
        //        if (ketnoi.State == ConnectionState.Open)
        //        {
        //            ketnoi.Close();
        //        }
        //    }
        //}
        //public void kiemTraKetNoi()
        //{
        //    try
        //    {
        //        ketnoi.Open();
        //    }
        //    finally
        //    {
        //        if (ketnoi.State == ConnectionState.Open)
        //        {
        //            ketnoi.Close();
        //        }
        //    }
        //}
    }
}
