using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
namespace WebApplication1
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.UnobtrusiveValidationMode = System.Web.UI.UnobtrusiveValidationMode.None;
            if (!IsPostBack) return;

            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            using (var cmd = conn.CreateCommand())
            using (var cmd1 = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = "SELECT COUNT(*) FROM [Table] WHERE [Username] = @uname";
                cmd.Parameters.AddWithValue("@uname", TextBox1.Text);
                int count = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

                if (count == 1)
                {
                    cmd1.CommandText = "SELECT [Password] FROM [Table] WHERE [Username] = @uname";
                    cmd1.Parameters.AddWithValue("@uname", TextBox1.Text);
                    var obj = cmd1.ExecuteScalar();
                    if (obj == null)
                    {
                        Response.Write("User record missing or password column NULL");
                    }
                    else
                    {
                        string password = obj.ToString().Replace(" ","");
                        if (password == TextBox2.Text) { Session["new"] = TextBox1.Text; Response.Write("All good"); Response.Redirect("WebForm4.aspx"); }
                        else { Response.Write("Incorrect password"); }
                    }
                }
                else
                {
                    Response.Write("Username does not exist");
                }
            }
        }
    } }