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
    public partial class searchMovie : System.Web.UI.Page
    {
        private string _conString =
WebConfigurationManager.ConnectionStrings["MoviesCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void txtmovieid_TextChanged(object sender, EventArgs e)
        {
            // Add the following codes in a TextChanged event
 SqlConnection con = new SqlConnection(_conString);
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = con;
 cmd.CommandType = CommandType.Text;
 //create the movieid parameter

            //create the movieid parameter (stop if the box is empty or not a number)
            int movieId;
            if (!int.TryParse(txtmovieid.Text.Trim(), out movieId))
            {
                gvs.DataSource = null;
                gvs.DataBind();
                return;
            }
            cmd.Parameters.AddWithValue("@mid", movieId);

 cmd.CommandText = "SELECT * FROM tblMovies where movie_id=@mid";


 SqlDataAdapter da = new SqlDataAdapter(cmd);
 //Create a DataTable
 DataTable dt = new DataTable();
            using (da)
 {
                //Populate the DataTable
                da.Fill(dt);
 }
            //Set the DataTable as the DataSource
            gvs.DataSource = dt;
            gvs.DataBind();
        }
    }
}