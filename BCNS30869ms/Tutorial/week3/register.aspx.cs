using Antlr.Runtime.Tree;
using BCNS30869ms.Tutorial.week5;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Configuration;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BCNS30869ms.Tutorial.week3
{
    public partial class register : System.Web.UI.Page
    {

        private string _conString = WebConfigurationManager.ConnectionStrings["MoviesCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            rvdob.MinimumValue = DateTime.Now.AddYears(-45).ToShortDateString();
            rvdob.MaximumValue = DateTime.Now.AddYears(-18).ToShortDateString();
            rvdob.Type = ValidationDataType.Date;

            if (!Page.IsPostBack)  // check if the page is loaded for the first time
            {

                GetCountrylist();  // call the method to get the country list

                txtfname.Focus();  // set focus to the first name text box

                //string physicalPath = Server.MapPath("~/app_data/country.xml");
                //DataSet ds = new DataSet();
                //ds.ReadXml(physicalPath); // read the XML file into the DataSet


                ListItem lidefefault = new ListItem("Choose Country", "-1"); // create a default ListItem

                ddlcountry.Items.Insert(0, lidefefault); // add a default item to the DropDownList
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            

            if (Page.IsValid) // check if the page is valid
            {

                string filen = "avatar.jpg";
                //Check whether the fileupload contains a file
                if ( fupProfilepic.HasFile )
                {
                    if (CheckFileType(fupProfilepic.FileName))
                    {
                        filen = Path.GetFileName(fupProfilepic.PostedFile.FileName);
                        fupProfilepic.PostedFile.SaveAs(Server.MapPath("~/Images/") +
                        filen);
                    }
                }
                // Create Connection
                SqlConnection con = new SqlConnection(_conString);
                // Create Command
                SqlCommand scmd = new SqlCommand();
                scmd.CommandType = CommandType.Text;
                scmd.Connection = con;
                //create a parameterized query for the username

                scmd.Parameters.AddWithValue("@un", txtusername.Text.Trim());

                //search for username from tbluser
                scmd.CommandText = "SELECT * FROM tbluser where username=@un";


                //Create DataReader
                SqlDataReader dr;
                con.Open();
                dr = scmd.ExecuteReader();
                //Check if username already exists in the DB
                if (dr.HasRows)
                {
                    lblmsg.Text = "Username Already Exist, Please Choose Another";
                    lblmsg.ForeColor = System.Drawing.Color.Red;
                    txtusername.Focus();
                    dr.Close();
                    con.Close();
                }
                else
                {
                    //Ensure the DataReader is closed

                    dr.Close();

                    string gender = "";
                    if (radMr.Checked == true)
                    {
                        gender = "M";
                    }
                    else
                    {
                        gender = "F";
                    }

                    string strDate = txtdob.Text;
                    //DateTime dt = Convert.ToDateTime(strDate);
                    // Create another Command object for the insert statement
                    SqlCommand icmd = new SqlCommand();
                    icmd.Connection = con;
                    icmd.CommandText = @"INSERT INTO tbluser(firstname, lastname,
               gender, country_id, street, mobilenum, DOB, imageurl, email, username, pwd, status) VALUES(@firstname, @lastname, @gender, @country, @street, @mob,@dob, @imgname, @email, @username, @pwd, @status)";
                icmd.Parameters.AddWithValue("@firstname", txtfname.Text);
                    icmd.Parameters.AddWithValue("@lastname", txtlname.Text);
                    icmd.Parameters.AddWithValue("@gender", gender);
                    //retrieve the country dropdown list value
                    icmd.Parameters.AddWithValue("@country", ddlcountry.SelectedValue);
                    icmd.Parameters.AddWithValue("@street", txtstreet.Text);
                    icmd.Parameters.AddWithValue("@mob", txtmob.Text);
                    icmd.Parameters.AddWithValue("@dob", strDate);
                    icmd.Parameters.AddWithValue("@imgname", filen);
                    icmd.Parameters.AddWithValue("@email", txtemail.Text);
                    icmd.Parameters.AddWithValue("@username", txtusername.Text);
                    //add a method to hash your password
                    icmd.Parameters.AddWithValue("@pwd", PasswordHelper.HashPassword(txtpassword.Text));
                    //set the status to active or inactive
                    icmd.Parameters.AddWithValue("@status", chk1agreement.Checked);

                    icmd.CommandType = CommandType.Text;
                    icmd.ExecuteNonQuery();
                    //call the sendemail method
                    sendemail();
                    con.Close();
                    Response.Redirect("~/Tutorial/week5/login");
                }

            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtfname.Text = "";
            txtlname.Text = "";
            txtdob.Text = "";
            ddlcountry.SelectedIndex = 0;
            txtstreet.Text = "";
            txtmob.Text = "";
            txtemail.Text = "";
            txtusername.Text = "";
            txtpassword.Text = "";
            txtconfirmpassword.Text = "";
            chk1agreement.Checked = false;
        }

        protected void txtafavmovies_TextChanged(object sender, EventArgs e)
        {
            int count = txtafavmovies.Text.Length; // get the length of the text in the TextBox
            notif.InnerText = count.ToString(); // set the inner text of the span to the count
        }

        protected void chk1agreement_CheckedChanged(object sender, EventArgs e)
        {
            if (chk1agreement.Checked)
            {
                imgsmiley.Visible = true;
                imgsmiley.ImageUrl = "~/images/smiley.jpg";
            }
            else
            {
                imgsmiley.Visible = false;
                imgsmiley.ImageUrl = "~/images/sad.jpg";
            }
        }

        protected void ddlcountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblmsg.Text = "You have chosen " + ddlcountry.SelectedItem.Text;
        }



        private void GetCountrylist()
        {
            using (SqlConnection conn = new SqlConnection(_conString))
            {

                using (SqlCommand scmd = new SqlCommand())
                {
                    scmd.Connection = conn;
                    scmd.CommandType = CommandType.Text;
                    scmd.CommandText = "SELECT * FROM tblCountry";
                    conn.Open();
                    using (SqlDataReader reader = scmd.ExecuteReader())
                    {
                        // Bind the data to the DropDownList
                        ddlcountry.DataSource = reader;
                        ddlcountry.DataTextField = "Country_Name";
                        ddlcountry.DataValueField = "Country_Id";
                        ddlcountry.DataBind();
                    }
                }
            }
        }


        //check file format before uploading
        bool CheckFileType(string fileName)
        {
            string ext = Path.GetExtension(fileName);
            switch (ext.ToLower())
            {
                case ".gif":
                    return true;
                case ".png":
                    return true;
                case ".jpg":
                    return true;
                case ".jpeg":
                    return true;
                default:
                    return false;
            }
        }

        //Sending an email to notify and welcome user
        private void sendemail()
        {
            string filen = "avatar.jpg";
            //Check whether the fileupload contains a file
            if (fupProfilepic.HasFile)
            {
                if (CheckFileType(fupProfilepic.FileName))
                {
                    filen = Path.GetFileName(fupProfilepic.PostedFile.FileName);
                }
            }
            SmtpSection smtpSection =
           (SmtpSection)ConfigurationManager.GetSection("system.net/mailSettings/smtp");
            using (MailMessage m = new MailMessage(smtpSection.From, txtemail.Text.Trim()))
            {
                SmtpClient sc = new SmtpClient();
                try
                {
                    m.Subject = "This is a Test Mail";
                    m.IsBodyHtml = true;
                    StringBuilder msgBody = new StringBuilder();
                    msgBody.Append("Dear " + txtusername.Text + ", your registration is successful, thank you for signing up...");
                    //msgBody.Append(txtbody.Text.Trim());
                    m.Attachments.Add(new Attachment(Server.MapPath("~/Images/") + filen));
                    msgBody.Append("<a href='https://" + HttpContext.Current.Request.Url.Authority + "/Tutorial/week5/login'>Click " +
                        "here to login to...</ a > ");
                   



                    m.Body = msgBody.ToString();
                    sc.Host = smtpSection.Network.Host;
                    sc.EnableSsl = smtpSection.Network.EnableSsl;
                    NetworkCredential networkCred = new
                   NetworkCredential(smtpSection.Network.UserName, smtpSection.Network.Password);
                    sc.UseDefaultCredentials = smtpSection.Network.DefaultCredentials;
                    sc.Credentials = networkCred;
                    sc.Port = smtpSection.Network.Port;
                    sc.Send(m);
                    Response.Write("Email Sent successfully");
 }
                catch (Exception ex)
                {
                    Response.Write(ex.Message);
                }
            }
        }


    }
}