using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace BCNS30869ms.week7
{
    public partial class ex1 : System.Web.UI.Page
    {
        private string _conString =
WebConfigurationManager.ConnectionStrings["MoviesCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                getMovielist();
            }
        }

        private void getMovielist()
        {
            // Create Connection
            SqlConnection con = new SqlConnection(_conString);
            // Create Command
            SqlCommand scmd = new SqlCommand();
            scmd.CommandText = "SELECT * FROM tblMovies";
            scmd.Connection = con;
            // Create DataAdapter (Refer to slide 8)


            SqlDataAdapter dad = new SqlDataAdapter(scmd);  

            DataTable dtmovies = new DataTable(); // dataTable read one single table from database
                                            // DataSet read multiple tables from database
            
            using(dad)
            {
                dad.Fill(dtmovies); // Fill the dataTable with the data from the database
            }

            GrdView1.DataSource = dtmovies;
            GrdView1.DataBind();

        }

        protected void GrdView1_PageIndexChanging(Object sender,
GridViewPageEventArgs e)
        {
            GrdView1.PageIndex = e.NewPageIndex;
            getMovielist();
        }

    }
}