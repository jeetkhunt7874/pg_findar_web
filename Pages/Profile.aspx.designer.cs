namespace pg_findar.Pages
{
    public partial class Profile
    {
        // Profile picture image control
        protected global::System.Web.UI.WebControls.Image imgAvatar;

        // Hidden file upload input (triggered by clicking avatar or button)
        protected global::System.Web.UI.WebControls.FileUpload fuPhoto;

        // Hidden button that triggers server-side upload handler
        protected global::System.Web.UI.WebControls.Button btnUploadPhoto;

        protected global::System.Web.UI.WebControls.Label lblDisplayName;
        protected global::System.Web.UI.WebControls.Label lblDisplayEmail;
        protected global::System.Web.UI.WebControls.Label lblDisplayPhone;

        protected global::System.Web.UI.WebControls.Label lblSavedCount;
        protected global::System.Web.UI.WebControls.Label lblSavedNames;
        protected global::System.Web.UI.WebControls.Label lblBookingsCount;
        protected global::System.Web.UI.WebControls.Label lblReviewsCount;

        protected global::System.Web.UI.WebControls.Label lblInfoMsg;
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvFullName;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revFullName;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEmail;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPhone;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revPhone;
        protected global::System.Web.UI.WebControls.DropDownList ddlGender;
        protected global::System.Web.UI.WebControls.TextBox txtAddress;
        protected global::System.Web.UI.WebControls.Button btnUpdateInfo;

        protected global::System.Web.UI.WebControls.Label lblPassMsg;
        protected global::System.Web.UI.WebControls.TextBox txtCurrentPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCurrentPassword;
        protected global::System.Web.UI.WebControls.TextBox txtNewPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvNewPassword;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revNewPassword;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvConfirmPassword;
        protected global::System.Web.UI.WebControls.CompareValidator cmpNewPassword;
        protected global::System.Web.UI.WebControls.Button btnUpdatePassword;
    }
}
