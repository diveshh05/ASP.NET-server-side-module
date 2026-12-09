using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BCNS30869ms.week7
{
    public partial class manageMovies : System.Web.UI.Page
    {

        private string _conString =
WebConfigurationManager.ConnectionStrings["MoviesCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {


            if (!Page.IsPostBack)
            {
                BindMovieData();
                BindCategory();
                ListItem li = new ListItem("Select Category", "-1");
                ddlcat.Items.Insert(0, li);
            }



        }


        private void BindCategory()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT * FROM tblCategory";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //Create a DataTable

            DataTable dt = new DataTable();

            using (da)
            {
                //Populate the DataTable
                da.Fill(dt);

            }
            //Set the DataTable as the DataSource
            ddlcat.DataSource = dt;
            //assign the FIELD values to the dropdown
            ddlcat.DataTextField = "Category_Name";
            ddlcat.DataValueField = "Category_Id";
            ddlcat.DataBind();
        }



        private void BindMovieData()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT * FROM tblMovies";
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

        protected void gvs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvs.PageIndex = e.NewPageIndex;
            BindMovieData();
        }

        protected void gvs_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            Image1.Visible = true;
            Image2.Visible = true;
            //Retrieve the Primary Key MovieId from the GridView


            txtMovieId.Text =
(gvs.DataKeys[gvs.SelectedIndex].
Value.ToString());


            //Retrieve the Moviename from the GridView

            txtmoviename.Text =
((Label)gvs.SelectedRow.FindControl("lblMovieName")).Text;

            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            //create the movieid parameter
            cmd.Parameters.AddWithValue("@mid", txtMovieId.Text);
            //assign the parameter to the sql statement
            cmd.CommandText = "SELECT * FROM tblMovies where Movie_Id =@mid";
            SqlDataReader dr;
            con.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                //retrieving FIELD values and assign the form controls
                ddlcat.SelectedIndex = Convert.ToInt32(dr["category_id"]);
                txtdirector.Text = dr["Director"].ToString();
                txtdesc.Text = dr["description"].ToString();
                txtbox.Text = dr["boxofficetotals"].ToString();
                chkstatus.Checked = (Boolean)dr["status"];
                Image1.ImageUrl = "~/images/" + dr["poster"].ToString();
                Image2.ImageUrl = "~/images/" +
               dr["schedule"].ToString().Substring(12);
            }
            con.Close();
            btnAddmovies.Visible = false;
            btnupdate.Visible = true;
            btndelete.Visible = true;
            btncancel.Visible = true;
            }

        protected void btnAddmovies_Click(object sender, EventArgs e)
        {

        }

        protected void btnupdate_Click(object sender, EventArgs e)
        {

        }

        protected void btndelete_Click(object sender, EventArgs e)
        {
            String filen = "avatar.jpg";
            String fileshe = "avatar2.jpg";
            //check if the fileupload contains a file before uploading
            if ()
            {
                filen = Path.GetFileName(fuposter.PostedFile.FileName);
                fuposter.PostedFile.SaveAs(Server.MapPath("~/images/") + filen);
            }
            //check if the fileupload contains a file before uploading
            if ( )
            {
                fileshe = Path.GetFileName(fuschedule.PostedFile.FileName);
                fuschedule.PostedFile.SaveAs(Server.MapPath("~/images/") +
               fileshe);
            }
            //set the IsAdded flag to false
            Boolean IsAdded = ;
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            //add INSERT statement to create new movie
            cmd.CommandText = "INSERT INTO Movies (Category_Id, Moviename, Description, Director, " +
                "BoxOfficeTotals, Poster, Schedule, Status, Admin) VALUES (@cid," +
                " @mname, @desc, @direc, @box, @poster, @schedule, @status, @admin)";
            //create Parameterized query to prevent sql injection by
            cmd.Parameters.AddWithValue("@cid", ddlcat.SelectedValue);
            cmd.Parameters.AddWithValue("@mname", txtmoviename.Text.Trim());
            cmd.Parameters.AddWithValue("@desc", txtdesc.Text.Trim());
            cmd.Parameters.AddWithValue("@direc", txtdirector.Text.Trim());
            cmd.Parameters.AddWithValue("@box", txtbox.Text.Trim());
            cmd.Parameters.AddWithValue("@poster", filen);
            cmd.Parameters.AddWithValue("@schedule", "../../images/" + fileshe);
            cmd.Parameters.AddWithValue("@status", chkstatus.Checked);
            cmd.Parameters.AddWithValue("@admin", 1);
            cmd.Connection = con;
            con.Open();
            //use Command method to execute INSERT statement and return
            //Boolean true if number of records inserted is greater than zero
            IsAdded = > 0;
            con.Close();
            if (IsAdded)
            {
                lblMsg.Text = txtmoviename.Text + " movie added successfully!";
                lblMsg.ForeColor = System.Drawing.Color.Green;
                //Refresh the GridView by calling the BindMovieData()

            }
            else
            {
                lblMsg.Text = "Error while adding movie " + txtmoviename.Text;
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            ResetAll();
        }

        protected void btncancel_Click(object sender, EventArgs e)
        {
            ResetAll();
        }


        private void ResetAll()
        {
            btnAddmovies.Visible = true;
            btncancel.Visible = false;
            btndelete.Visible = false;
            ddlcat.SelectedIndex = 0;
            txtmoviename.Text = "";
            txtdirector.Text = "";
            txtdesc.Text = "";
            txtbox.Text = "";
            chkstatus.Checked = false;
            Image1.ImageUrl = "";
            Image2.ImageUrl = "";
        }

    }
}