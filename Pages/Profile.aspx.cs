using System;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        // Method to load user data from database and Session
        private void LoadUserProfile()
        {
            string email = Session["UserEmail"] != null ? Session["UserEmail"].ToString() : "";
            int userId = Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : 0;

            if (!string.IsNullOrEmpty(email) || userId > 0)
            {
                try
                {
                    SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                    con.Open();
                    string query = "SELECT UserID, Username, Email, phone, gender FROM Users WHERE UserID = @UserID OR Email = @Email";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Email", email);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtFullName.Text = reader["Username"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtPhone.Text = reader["phone"] != DBNull.Value ? reader["phone"].ToString() : "";

                        string gender = reader["gender"] != DBNull.Value ? reader["gender"].ToString() : "Male";
                        if (ddlGender.Items.FindByValue(gender) != null)
                        {
                            ddlGender.SelectedValue = gender;
                        }

                        lblDisplayName.Text = txtFullName.Text;
                        lblDisplayEmail.Text = txtEmail.Text;
                        lblDisplayPhone.Text = txtPhone.Text;
                    }
                    reader.Close();
                    con.Close();
                }
                catch
                {
                    // Fallback to session
                    LoadFromSession();
                }
            }
            else
            {
                LoadFromSession();
            }
        }

        private void LoadFromSession()
        {
            if (Session["UserName"] != null)
                txtFullName.Text = Session["UserName"].ToString();
            if (Session["UserEmail"] != null)
                txtEmail.Text = Session["UserEmail"].ToString();
            if (Session["UserPhone"] != null)
                txtPhone.Text = Session["UserPhone"].ToString();
            if (Session["UserAddress"] != null)
                txtAddress.Text = Session["UserAddress"].ToString();
            if (Session["UserGender"] != null)
            {
                string gender = Session["UserGender"].ToString();
                if (ddlGender.Items.FindByValue(gender) != null)
                    ddlGender.SelectedValue = gender;
            }
            lblDisplayName.Text = txtFullName.Text;
            lblDisplayEmail.Text = txtEmail.Text;
            lblDisplayPhone.Text = txtPhone.Text;
        }

        // Event handler for Update Information button
        protected void btnUpdateInfo_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string gender = ddlGender.SelectedValue;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone))
            {
                lblInfoMsg.Text = "Please fill in all required personal information fields.";
                lblInfoMsg.CssClass = "alert-box alert-danger";
                lblInfoMsg.Visible = true;
                return;
            }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                string query = "UPDATE Users SET Username = @Username, phone = @Phone, gender = @Gender WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
                con.Close();

                // Save updated info in Session variables
                Session["UserName"] = name;
                Session["UserEmail"] = email;
                Session["UserPhone"] = phone;
                Session["UserAddress"] = address;
                Session["UserGender"] = gender;

                // Update top hero card
                lblDisplayName.Text = name;
                lblDisplayEmail.Text = email;
                lblDisplayPhone.Text = phone;

                // Show success message
                lblInfoMsg.Text = "Personal information updated successfully in database!";
                lblInfoMsg.CssClass = "alert-box alert-success";
                lblInfoMsg.Visible = true;

                Response.Write("<script>alert('Profile Updated Successfully');</script>");
            }
            catch (Exception ex)
            {
                lblInfoMsg.Text = "Database Error: " + ex.Message;
                lblInfoMsg.CssClass = "alert-box alert-danger";
                lblInfoMsg.Visible = true;
            }
        }

        // Event handler for Update Password button
        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string currentPass = txtCurrentPassword.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();
            string confirmPass = txtConfirmPassword.Text.Trim();
            string email = Session["UserEmail"] != null ? Session["UserEmail"].ToString() : txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(currentPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                lblPassMsg.Text = "Please enter all password fields.";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            if (newPass.Length < 8)
            {
                lblPassMsg.Text = "New password must be at least 8 characters long.";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            if (newPass != confirmPass)
            {
                lblPassMsg.Text = "New password and Confirm password do not match.";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();

                // Verify current password
                string verifyQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email AND password = @Password";
                SqlCommand verifyCmd = new SqlCommand(verifyQuery, con);
                verifyCmd.Parameters.AddWithValue("@Email", email);
                verifyCmd.Parameters.AddWithValue("@Password", currentPass);
                int valid = Convert.ToInt32(verifyCmd.ExecuteScalar());

                if (valid > 0)
                {
                    string updateQuery = "UPDATE Users SET password = @NewPassword WHERE Email = @Email";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@NewPassword", newPass);
                    updateCmd.Parameters.AddWithValue("@Email", email);
                    updateCmd.ExecuteNonQuery();

                    con.Close();

                    txtCurrentPassword.Text = string.Empty;
                    txtNewPassword.Text = string.Empty;
                    txtConfirmPassword.Text = string.Empty;

                    lblPassMsg.Text = "Password changed successfully in database!";
                    lblPassMsg.CssClass = "alert-box alert-success";
                    lblPassMsg.Visible = true;

                    Response.Write("<script>alert('Password Changed Successfully');</script>");
                }
                else
                {
                    con.Close();
                    lblPassMsg.Text = "Current password is incorrect.";
                    lblPassMsg.CssClass = "alert-box alert-danger";
                    lblPassMsg.Visible = true;
                    Response.Write("<script>alert('Current password is incorrect.');</script>");
                }
            }
            catch (Exception ex)
            {
                lblPassMsg.Text = "Database Error: " + ex.Message;
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
            }
        }
    }
}
