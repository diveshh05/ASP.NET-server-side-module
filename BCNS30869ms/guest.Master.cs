using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BCNS30869ms
{
    public partial class guest : System.Web.UI.MasterPage
    {

        private string _conString =
WebConfigurationManager.ConnectionStrings["MoviesCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            //verify if session username is not null
            if ( Session["username"] != null )
            {
                pnllog.Style.Add("visibility", "hidden");
                Page.Controls.Remove(pnllog);
                lgregis.CssClass = "nav navbar-nav navbar-right";
                lbllgged.CssClass = "btn btn-outline-success text-white";
                //add the session name
                lbllgged.Text = "Welcome " + Session["username"];

                btnlgout.Visible = true;
                pnlprofile.Visible = true;
                hyregister.Visible = false;
                //Retrieve the User Id Session
                //int user_id = Convert.ToInt32( );

                //hyuser.Attributes["href"]=ResolveUrl("~/tutorials/week5/updateprofile?id="
                // + user_id + "");

            }

        }


        void lgout()
        {
            if (Session["username"] != null || Session["adminuname"] != null)
            {
                //Remove all session
                //Destroy all Session objects
                Session.Abandon();
                //Redirect to homepage or login page
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnlgout_Click(object sender, EventArgs e)
        {
            lgout();
        }
    }
}