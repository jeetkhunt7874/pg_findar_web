using System;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Booking : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Set default move-in date if empty
                if (string.IsNullOrEmpty(txtMoveInDate.Text))
                {
                    txtMoveInDate.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                }

                // Restore previous booking session if present
                if (Session["CurrentBooking"] is BookingModel existingBooking)
                {
                    txtFullName.Text = existingBooking.FullName;
                    txtPhone.Text = existingBooking.Phone;
                    txtEmail.Text = existingBooking.Email;
                    txtMoveInDate.Text = existingBooking.MoveInDate;

                    if (ddlDuration.Items.FindByValue(existingBooking.DurationMonths.ToString()) != null)
                    {
                        ddlDuration.SelectedValue = existingBooking.DurationMonths.ToString();
                    }

                    if (ddlRoomType.Items.FindByValue(existingBooking.RoomType) != null)
                    {
                        ddlRoomType.SelectedValue = existingBooking.RoomType;
                    }

                    if (ddlGender.Items.FindByValue(existingBooking.Gender) != null)
                    {
                        ddlGender.SelectedValue = existingBooking.Gender;
                    }
                }
            }
        }

        protected void btnProceedPay_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string moveInDate = txtMoveInDate.Text.Trim();
            string roomType = ddlRoomType.SelectedValue;
            string gender = ddlGender.SelectedValue;

            int duration = 1;
            int.TryParse(ddlDuration.SelectedValue, out duration);
            if (duration < 1) duration = 1;

            // Server-side validation
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email))
            {
                lblBookingError.Text = "Please fill in all required tenant details.";
                lblBookingError.Visible = true;
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                lblBookingError.Text = "Please provide a valid email address.";
                lblBookingError.Visible = true;
                return;
            }

            lblBookingError.Visible = false;

            // Create and store booking state in server session
            BookingModel booking = new BookingModel
            {
                PGName = "Green Nest PG",
                PGLocation = "Rajkot, Gujarat",
                FullName = fullName,
                Phone = phone,
                Email = email,
                Gender = gender,
                RoomType = roomType,
                MoveInDate = string.IsNullOrWhiteSpace(moveInDate) ? DateTime.Today.ToString("yyyy-MM-dd") : moveInDate,
                DurationMonths = duration
            };

            Session["CurrentBooking"] = booking;

            // Secure server-side redirect to payment step
            Response.Redirect("~/Pages/Payment.aspx?duration=" + duration);
        }
    }
}
