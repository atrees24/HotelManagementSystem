using System;
using System.ComponentModel;
using System.Windows.Forms;
using MetroFramework.Forms;
using HotelManagementSystem.Context.FrontendReservation;
using HotelManagementSystem.Entities.FrontendReservation;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.UI
{
    public partial class FinalizePayment : MetroForm
    {
        public FinalizePayment()
        {
            InitializeComponent();
            CenterToParent();
        }

        public int totalAmountFromFrontend = 0;
        public int foodBill = 0;

        private double finalTotalFinalized = 0.0;
        private string paymentType;

        private Reservation _reservation;

        public FinalizePayment(Reservation reservation = null)
        {
            InitializeComponent();
            CenterToParent();
            _reservation = reservation;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double FinalTotalFinalized
        {
            get { return finalTotalFinalized; }
            set { finalTotalFinalized = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PaymentType
        {
            get { return paymentType; }
            set { paymentType = value; }
        }

        private string paymentCardNumber;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PaymentCardNumber
        {
            get { return paymentCardNumber; }
            set { paymentCardNumber = value; }
        }

        private string MM_YY_Of_Card;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MM_YY_Of_Card1
        {
            get { return MM_YY_Of_Card; }
            set { MM_YY_Of_Card = value; }
        }

        private string CVC_Of_Card;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CVC_Of_Card1
        {
            get { return CVC_Of_Card; }
            set { CVC_Of_Card = value; }
        }

        private string CardType;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CardType1
        {
            get { return CardType; }
            set { CardType = value; }
        }

        private void FinalizePayment_Load(object sender, EventArgs e)
        {
            double tax = Convert.ToDouble(totalAmountFromFrontend) * 0.07;
            double finalTotal = Convert.ToDouble(totalAmountFromFrontend) + tax + foodBill;

            currentBillAmount.Text = "$" + totalAmountFromFrontend + " USD";
            foodBillAmount.Text = "$" + foodBill + " USD";
            taxAmount.Text = "$" + tax + " USD";
            totalAmount.Text = "$" + finalTotal + " USD";

            FinalTotalFinalized = finalTotal;
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            try
            {
                PaymentType = paymentComboBox.Text;
                PaymentCardNumber = phoneNComboBox.Text;
                MM_YY_Of_Card1 = monthComboBox.SelectedItem.ToString() + "/" + yearComboBox.SelectedItem.ToString();
                CVC_Of_Card1 = cvcComboBox.Text;
                CardType1 = cardTypeView.Text;

                if (_reservation != null)
                {
                    using (var context = new FrontendReservationContext())
                    {
                        _reservation.PaymentType = PaymentType;
                        _reservation.CardNumber = PaymentCardNumber;
                        _reservation.CardExp = MM_YY_Of_Card1;
                        _reservation.CardCvc = CVC_Of_Card;
                        _reservation.CardType = CardType;

                        _reservation.TotalBill = FinalTotalFinalized;

                        context.Reservations.Attach(_reservation);
                        context.Entry(_reservation).State = EntityState.Modified;
                        context.SaveChanges();
                    }
                }

                this.Hide();
            }
            catch (Exception)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    "Error Closing the window",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void monthComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (phoneNComboBox.Text.Length > 0)
            {
                if (phoneNComboBox.Text.StartsWith("3"))
                    cardTypeView.Text = "AmericanExpress";
                else if (phoneNComboBox.Text.StartsWith("4"))
                    cardTypeView.Text = "Visa";
                else if (phoneNComboBox.Text.StartsWith("5"))
                    cardTypeView.Text = "MasterCard";
                else if (phoneNComboBox.Text.StartsWith("6"))
                    cardTypeView.Text = "Discover";
                else
                    cardTypeView.Text = "Unknown";
            }
        }

        private void phoneNComboBox_Leave(object sender, EventArgs e)
        {
            if (long.TryParse(phoneNComboBox.Text, out long getphn))
            {
                string formatString = String.Format("{0:0000-0000-0000-0000}", getphn);
                phoneNComboBox.Text = formatString;
            }
        }
    }
}