using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Web.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace BCNS30869ms.Tutorial.week5
{
    public partial class login : System.Web.UI.Page
    {
        private string _conString =
WebConfigurationManager.ConnectionStrings["MoviesCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Verify if uname and pw cookies are not null

                if ( Request.Cookies["username"] != null && Request.Cookies["password"] != null )
                {
                    //Populate the Username and Password Textboxes by retrieving the values from
                    //the cookies

                    ucuserlogin.Username = Request.Cookies["username"].Value;
                    ucuserlogin.Password = Request.Cookies["password"].Value;


                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            //get the value of username, password fields and state of checkbox from login
            //form
            string username = ucuserlogin.Username;
            string password = ucuserlogin.Password;
            bool chk = ucuserlogin.Chk;

            using (SqlConnection con = new SqlConnection(_conString))
            {
                // Create Command
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                //searching for a record containing matching username
                cmd.CommandText = "SELECT user_id, pwd, status FROM tbluser WHERE username = @un";
             cmd.Parameters.AddWithValue("@un", username);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                // use the Read() to check if the DataReader contains a record
                if (dr.Read())
                {
                    //fetch the password from the database and convert to string
                    string storedHash = dr["pwd"].ToString();
                    //fetch the status from the database and convert to integer

                    int status = Convert.ToInt32(dr["status"]);
                    //check status and hashed password
                    if (status == 1 && PasswordHelper.VerifyPassword(password, storedHash))
                    {
                        //create a memory cookie to store username and pwd

                        Response.Cookies["username"].Value = username;

                        Response.Cookies["password"].Value = password;

                        if (chk)
                        {
                            //if checkbox is checked, make cookies persistent

                            Response.Cookies["username"].Expires = DateTime.Now.AddDays(100);
                            Response.Cookies["password"].Expires = DateTime.Now.AddDays(100);
                        }
                        else
                        {
                            //delete the cookies if checkbox is unchecked

                            Response.Cookies["username"].Expires = DateTime.Now.AddDays(-100);
                            Response.Cookies["password"].Expires = DateTime.Now.AddDays(-100);

                            //delete content of password field
                        }
                        //check if role type is admin or user - optional
                        //create and save username in a session variable
                        Session["username"] = username;

                        //create and save userid in a session variable
                        Session["userid"] = dr["user_id"];

                        //redirect to the corresponding page

                        Response.Redirect("updateprofile");

                    }
                    else
                    {
                        lblmsg.Text = "Invalid username or password!";
                        return;
                    }
                }
                else
                {
                    //delete content of password field

                    lblmsg.Text = "Invalid username or password!";
                }
            }
        }
    }
            
}