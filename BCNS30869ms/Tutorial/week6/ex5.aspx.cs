using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace BCNS30869ms.Tutorial.week6
{
    public partial class ex5 : System.Web.UI.Page
    {

        private string _conString = WebConfigurationManager.ConnectionStrings["MoviesCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            GetMoviesCount();
            GetCategoriesCount();
        }

        private void GetMoviesCount()
        {
            using (SqlConnection conn = new SqlConnection(_conString))
            {

                using (SqlCommand scmd = new SqlCommand())
                {
                    scmd.Connection = conn;
                    scmd.CommandType = CommandType.Text;
                    scmd.CommandText = "SELECT COUNT(*) FROM tblmovies";
                    conn.Open();

                    hy1.Text = scmd.ExecuteScalar().ToString();
                }
            }
        }

        private void GetCategoriesCount()
        {
            using (SqlConnection conn = new SqlConnection(_conString))
            {

                using (SqlCommand scmd = new SqlCommand())
                {
                    scmd.Connection = conn;
                    scmd.CommandType = CommandType.Text;
                    scmd.CommandText = "SELECT COUNT(*) FROM tblCategory";
                    conn.Open();


                    hy2.Text = scmd.ExecuteScalar().ToString();
                }
            }
        }

    }
}