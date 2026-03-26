using System;
using System.ComponentModel;
using System.Windows.Forms;
using MetroFramework.Forms;
using HotelManagementSystem.Context.FrontendReservation;
using HotelManagementSystem.Entities.FrontendReservation;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.UI
{
    public partial class FoodMenu : MetroForm
    {
        private Reservation _reservation;

        public FoodMenu(Reservation reservation = null)
        {
            InitializeComponent();
            _reservation = reservation;
        }

        private int lunchQ = 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int LunchQ
        {
            get { return lunchQ; }
            set { lunchQ = value; }
        }

        private int breakfastQ = 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BreakfastQ
        {
            get { return breakfastQ; }
            set { breakfastQ = value; }
        }

        private int dinnerQ = 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int DinnerQ
        {
            get { return dinnerQ; }
            set { dinnerQ = value; }
        }

        private string cleaning = "";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Cleaning
        {
            get { return cleaning; }
            set { cleaning = value; }
        }

        private string towel = "";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Towel
        {
            get { return towel; }
            set { towel = value; }
        }

        private string surprise = "";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Surprise
        {
            get { return surprise; }
            set { surprise = value; }
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            // -------- VALIDATION + ASSIGN --------

            if (breakfastCheckBox.Checked && int.TryParse(breakfastQTY.Text, out int bq))
                BreakfastQ = bq;
            else
                BreakfastQ = 0;

            if (lunchCheckBox.Checked && int.TryParse(lunchQTY.Text, out int lq))
                LunchQ = lq;
            else
                LunchQ = 0;

            if (dinnerCheckBox.Checked && int.TryParse(dinnerQTY.Text, out int dq))
                DinnerQ = dq;
            else
                DinnerQ = 0;

            Cleaning = cleaningCheckBox.Checked ? "1" : "0";
            Towel = towelsCheckBox.Checked ? "1" : "0";
            Surprise = surpriseCheckBox.Checked ? "1" : "0";

            // -------- EF SAVE --------

            if (_reservation != null)
            {
                _reservation.BreakFast = BreakfastQ;
                _reservation.Lunch = LunchQ;
                _reservation.Dinner = DinnerQ;

                _reservation.Cleaning = cleaningCheckBox.Checked;
                _reservation.Towel = towelsCheckBox.Checked;
                _reservation.SSurprise = surpriseCheckBox.Checked;

                // Constants for pricing
                const int breakfastPrice = 7;
                const int lunchPrice = 15;
                const int dinnerPrice = 15;

                _reservation.FoodBill =
                    (_reservation.BreakFast * breakfastPrice) +
                    (_reservation.Lunch * lunchPrice) +
                    (_reservation.Dinner * dinnerPrice);

                using (var context = new FrontendReservationContext())
                {
                    context.Reservations.Attach(_reservation);
                    context.Entry(_reservation).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }

            this.Hide();
        }

        private void breakfastCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            breakfastQTY.Enabled = breakfastCheckBox.Checked;
        }

        private void lunchCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            lunchQTY.Enabled = lunchCheckBox.Checked;
        }

        private void dinnerCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            dinnerQTY.Enabled = dinnerCheckBox.Checked;
        }
    }
}