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
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.UnobtrusiveValidationMode = System.Web.UI.UnobtrusiveValidationMode.None;
            if (!IsPostBack) return;

            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = "SELECT COUNT(*) FROM [Table] WHERE [Username] = @uname";
                cmd.Parameters.AddWithValue("@uname", Text1.Text);
                int count = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                if (count == 1) Response.Write("user already exists");
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            var newguid = Guid.NewGuid().ToString();
            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = "INSERT INTO [Table] ([id], [Username], [E-Mail], [Password]) VALUES (@id,@uname,@email,@password)";
                cmd.Parameters.AddWithValue("@id", newguid.ToString());
                cmd.Parameters.AddWithValue("@uname", Text1.Text);
                cmd.Parameters.AddWithValue("@email", Text2.Text);
                cmd.Parameters.AddWithValue("@password", Text3.Text.ToString());
                cmd.ExecuteNonQuery();
                Response.Redirect("WebForm2.aspx");
            }
        }
    }
}