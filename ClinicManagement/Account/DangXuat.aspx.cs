using System;
using System.Web.Security;
using System.Web.UI;

namespace ClinicManagement.Account
{
    /// <summary>Không có giao diện: xóa cookie đăng nhập rồi về trang đăng nhập.</summary>
    public partial class DangXuat : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect(FormsAuthentication.LoginUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
