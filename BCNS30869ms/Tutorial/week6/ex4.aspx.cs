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
    public partial class ex4 : System.Web.UI.Page
    {
        private string _conString =
WebConfigurationManager.ConnectionStrings["MoviesCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Create Connection
            using (SqlConnection con = new SqlConnection(_conString))
            {
                // Create Command
                using (SqlCommand scmd = new SqlCommand())
                {
                    scmd.Connection = con;
                    scmd.CommandType = CommandType.Text;
                    // Add the appropriate sql statement
                    scmd.CommandText = "SELECT * FROM tblCategory tc INNER JOIN tblMovies tm ON tc.Category_Id = tm.Category_Id";
                    con.Open();
                    using (SqlDataReader dr = scmd.ExecuteReader())
                    {
                        while ( dr.Read() )
                        {
                            ListItem li = new ListItem();
                            li.Text = dr["Category_Name"].ToString() + " : " + dr["MovieName"].ToString() + ", $" + dr["BoxOfficeTotals"].ToString();
                            BulletedList1.Items.Add(li);
                        }
                    }
                }
            }
        }
    }
}