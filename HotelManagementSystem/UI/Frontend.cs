using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Context.FrontendReservation;
using HotelManagementSystem.Entities.FrontendReservation;
using MetroFramework.Forms;


namespace HotelManagementSystem.UI
{
    public partial class Frontend : MetroForm
    {
        string AccountSid = "ACcb86dacb791bef978628a2e16b1f7a24";
        string AuthToken = "3f344a07336d2e0ac5e467f72a1e650d";
        string RecvPhoneNumber = "";
        public Frontend()
        {
            InitializeComponent();
            CenterToScreen();


        }

        private bool IsDesignMode()
        {
            return System.ComponentModel.LicenseManager.UsageMode ==
                   System.ComponentModel.LicenseUsageMode.Designtime;
        }

        private void Frontend_Load(object sender, EventArgs e)
        {
            if (IsDesignMode()) return;

            entryDatePicker.MinDate = DateTime.Today;
            depDatePicker.MinDate = DateTime.Today.AddDays(1);

            LoadForDataGridView();
            GetOccupiedRoom();
            ReservedRoom();
            getChecked();


            roomOccupiedListBox.DrawMode = DrawMode.OwnerDrawFixed;
            roomOccupiedListBox.DrawItem += roomOccupiedListBox_DrawItem;

            roomReservedListBox.DrawMode = DrawMode.OwnerDrawFixed;
            roomReservedListBox.DrawItem += roomReservedListBox_DrawItem;
        }

        private void roomOccupiedListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ListBox lb = sender as ListBox;

            lb.IntegralHeight = false;
            lb.ItemHeight = 25;

            e.DrawBackground();

            Font listBoxFont = new Font("Segoe UI Symbol", 12.0f, FontStyle.Regular);
            Brush brush = Brushes.Black;

            e.Graphics.DrawString(
                lb.Items[e.Index].ToString(),
                listBoxFont,
                brush,
                e.Bounds,
                StringFormat.GenericTypographic
            );
        }


        private void roomReservedListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ListBox lb = sender as ListBox;

            lb.IntegralHeight = false;
            lb.ItemHeight = 25;

            e.DrawBackground();

            Font listBoxFont = new Font("Segoe UI Symbol", 12.0f, FontStyle.Regular);
            Brush brush = Brushes.Black;

            e.Graphics.DrawString(
                lb.Items[e.Index].ToString(),
                listBoxFont,
                brush,
                e.Bounds,
                StringFormat.GenericTypographic
            );
        }

        private string getval;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Getval
        {
            get { return getval; }
            set { getval = value; }
        }

        public string towelS, cleaningS, surpriseS;

        public int foodBill;
        public string birthday = "";

        public string food_menu = "";
        public int totalAmount = 0;
        public int checkin = 0;
        public int foodStatus = 0;
        public int primartyID = 0;

        public bool taskFinder = false;
        public bool editClicked = false;

        public string FPayment, FCnumber, FcardExpOne, FcardExpTwo, FCardCVC;

        private double finalizedTotalAmount = 0.0;

        private string paymentType;
        private string paymentCardNumber;
        private string MM_YY_Of_Card;
        private string CVC_Of_Card;
        private string CardType;

        private int lunch = 0;
        private int breakfast = 0;
        private int dinner = 0;

        private string cleaning;
        private string towel;
        private string surprise;


        private void MainTab_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            foodSupplyCheckBox.Enabled = false;
        }

        public void foodMenuButton_Click(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            FoodMenu food_menu = new FoodMenu();

            if (taskFinder)
            {
                if (breakfast > 0)
                {
                    food_menu.breakfastCheckBox.Checked = true;
                    food_menu.breakfastQTY.Text = breakfast.ToString();
                }

                if (lunch > 0)
                {
                    food_menu.lunchCheckBox.Checked = true;
                    food_menu.lunchQTY.Text = lunch.ToString();
                }

                if (dinner > 0)
                {
                    food_menu.dinnerCheckBox.Checked = true;
                    food_menu.dinnerQTY.Text = dinner.ToString();
                }

                if (cleaning == "1")
                    food_menu.cleaningCheckBox.Checked = true;

                if (towel == "1")
                    food_menu.towelsCheckBox.Checked = true;

                if (surprise == "1")
                    food_menu.surpriseCheckBox.Checked = true;
            }

            food_menu.ShowDialog();

            breakfast = food_menu.BreakfastQ;
            lunch = food_menu.LunchQ;
            dinner = food_menu.DinnerQ;

            cleaning = NormalizeFlag(food_menu.Cleaning, "Cleaning");
            towel = NormalizeFlag(food_menu.Towel, "Towels");
            surprise = NormalizeFlag(food_menu.Surprise, "Sweetestsurprise");


            if (breakfast > 0 || lunch > 0 || dinner > 0)
            {
                int bfast = 7 * breakfast;
                int lnch = 15 * lunch;
                int dinnerCost = 15 * dinner;

                foodBill = bfast + lnch + dinnerCost;
            }
        }

        private string NormalizeFlag(string input, string expected)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "0";

            return input.Replace(" ", string.Empty) == expected ? "1" : "0";
        }


        private void roomTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            if (roomTypeComboBox.SelectedItem == null)
                return;

            string roomType = roomTypeComboBox.SelectedItem.ToString();

            switch (roomType)
            {
                case "Single":
                    totalAmount = 149;
                    floorComboBox.SelectedItem = "1";
                    break;

                case "Double":
                    totalAmount = 299;
                    floorComboBox.SelectedItem = "2";
                    break;

                case "Twin":
                    totalAmount = 349;
                    floorComboBox.SelectedItem = "3";
                    break;

                case "Duplex":
                    totalAmount = 399;
                    floorComboBox.SelectedItem = "4";
                    break;

                case "Suite":
                    totalAmount = 499;
                    floorComboBox.SelectedItem = "5";
                    break;
            }

            if (qtGuestComboBox.SelectedItem == null)
            {
                MetroFramework.MetroMessageBox.Show(this, "Enter # of guests first", "Error",
                    MessageBoxButtons.OK);
                return;
            }

            int selectedTemp;

            if (int.TryParse(qtGuestComboBox.SelectedItem.ToString(), out selectedTemp))
            {
                if (selectedTemp >= 3)
                {
                    totalAmount += (selectedTemp * 5);
                }
            }
            else
            {
                MetroFramework.MetroMessageBox.Show(this, "Invalid guests number", "Error",
                    MessageBoxButtons.OK);
            }
        }



        private void editButton_Click(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            editClicked = true;

            entryDatePicker.MinDate = new DateTime(2014, 4, 1);
            entryDatePicker.CustomFormat = "MM-dd-yyyy";
            entryDatePicker.Format = DateTimePickerFormat.Custom;

            depDatePicker.MinDate = new DateTime(2014, 4, 1);
            depDatePicker.CustomFormat = "MM-dd-yyyy";
            depDatePicker.Format = DateTimePickerFormat.Custom;

            submitButton.Visible = false;
            updateButton.Visible = true;
            deleteButton.Visible = true;
            resEditButton.Visible = true;

            ComboBoxItemsFromDataBase();
            LoadForDataGridView();
            reset_frontend();
        }



        private void finalizeButton_Click(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            if (breakfast == 0 && lunch == 0 && dinner == 0 &&
                cleaning == "0" && towel == "0" && surprise == "0")
            {
                foodSupplyCheckBox.Checked = true;
            }

            updateButton.Enabled = true;

            FinalizePayment finalizebil = new FinalizePayment();

            finalizebil.totalAmountFromFrontend = totalAmount;
            finalizebil.foodBill = foodBill;

            if (taskFinder)
            {
                finalizebil.paymentComboBox.SelectedItem = FPayment?.Replace(" ", string.Empty);
                finalizebil.phoneNComboBox.Text = FCnumber;
                finalizebil.monthComboBox.SelectedItem = FcardExpOne;
                finalizebil.yearComboBox.SelectedItem = FcardExpTwo;
                finalizebil.cvcComboBox.Text = FCardCVC;
            }

            finalizebil.ShowDialog();

            finalizedTotalAmount = finalizebil.FinalTotalFinalized;
            paymentType = finalizebil.PaymentType;
            paymentCardNumber = finalizebil.PaymentCardNumber;
            MM_YY_Of_Card = finalizebil.MM_YY_Of_Card1;
            CVC_Of_Card = finalizebil.CVC_Of_Card1;
            CardType = finalizebil.CardType1;

            if (!editClicked)
            {
                submitButton.Visible = true;
            }
        }

        private void SendSMS(int secondUserID)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            var twilio = new Twilio.TwilioRestClient(AccountSid, AuthToken);

            string name = firstNameTextBox.Text + " " + lastNameTextBox.Text;

            if (string.IsNullOrEmpty(paymentCardNumber))
                return;

            string end_num = paymentCardNumber.Substring(
                paymentCardNumber.Length - Math.Min(4, paymentCardNumber.Length));

            if (smsCheckBox.Checked)
            {
                string buildMesage =
                    $"Hello {name}! Your unique ID# {secondUserID} Total bill of ${finalizedTotalAmount} is charged on your card # ending-{end_num}";

                var message = twilio.SendMessage("+12034562736", RecvPhoneNumber, buildMesage, "");

                Console.WriteLine(message.Sid);

                smsCheckBox.Text = "SMS Sent";
            }
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            if (IsDesignMode()) return;

            try
            {
                // ========= VALIDATION =========
                if (qtGuestComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Please select number of guests");
                    return;
                }

                if (dayComboBox.SelectedItem == null ||
                    monthComboBox.SelectedItem == null ||
                    string.IsNullOrWhiteSpace(yearTextBox.Text))
                {
                    MessageBox.Show("Please enter full birth date");
                    return;
                }

                // ========= PARSE GUESTS =========
                int.TryParse(qtGuestComboBox.SelectedItem.ToString(), out int guests);

                // ========= PARSE BIRTH DATE =========
                int.TryParse(dayComboBox.SelectedItem.ToString(), out int day);
                int.TryParse(yearTextBox.Text, out int year);

                string monthName = monthComboBox.SelectedItem.ToString()?.Trim();

                Dictionary<string, int> months = new Dictionary<string, int>()
        {
            { "January", 1 }, { "February", 2 }, { "March", 3 },
            { "April", 4 }, { "May", 5 }, { "June", 6 },
            { "July", 7 }, { "August", 8 }, { "September", 9 },
            { "October", 10 }, { "November", 11 }, { "December", 12 }
        };

                if (!months.TryGetValue(monthName, out int month))
                {
                    MessageBox.Show("Invalid month name");
                    return;
                }

                DateTime birthDateTime = new DateTime(year, month, day);
                DateOnly birthDate = DateOnly.FromDateTime(birthDateTime);

                // ========= PAYMENT VALIDATION =========
                if (string.IsNullOrWhiteSpace(paymentType))
                {
                    MessageBox.Show("Please select payment type");
                    return;
                }

                // ========= GET PAYMENT FROM FINALIZE FORM =========
                string selectedPayment = paymentType; // أو finalizebil.paymentComboBox.SelectedItem?.ToString()

                // ========= INSERT =========
                using (var db = new FrontendReservationContext())
                {
                    var reservation = new Reservation
                    {
                        FirstName = firstNameTextBox.Text,
                        LastName = lastNameTextBox.Text,
                        PhoneNumber = phoneNumberTextBox.Text,
                        EmailAddress = emailTextBox.Text,
                        Gender = genderComboBox.SelectedItem?.ToString(),

                        BirthDay = birthDate.ToString("yyyy-MM-dd"),
                        NumberGuest = guests,

                        StreetAddress = addLabel.Text,
                        AptSuite = aptTextBox.Text,
                        City = cityTextBox.Text,
                        State = stateComboBox.SelectedItem?.ToString(),
                        ZipCode = zipComboBox.Text,

                        RoomType = roomTypeComboBox.SelectedItem?.ToString(),
                        RoomFloor = floorComboBox.SelectedItem?.ToString(),
                        RoomNumber = roomNComboBox.SelectedItem?.ToString(),

                        ArrivalTime = DateOnly.FromDateTime(entryDatePicker.Value),
                        LeavingTime = DateOnly.FromDateTime(depDatePicker.Value),

                        BreakFast = breakfast,
                        Lunch = lunch,
                        Dinner = dinner,
                        FoodBill = foodBill,

                        Cleaning = cleaning == "1",
                        Towel = towel == "1",
                        SSurprise = surprise == "1",
                        SupplyStatus = foodStatus == 1,
                        CheckIn = checkin == 1,

                        // ✅ الحل النهائي هنا
                        PaymentType = selectedPayment,
                        CardType = selectedPayment,

                        CardNumber = paymentCardNumber,
                        CardCvc = CVC_Of_Card,
                        CardExp = MM_YY_Of_Card
                    };

                    db.Reservations.Add(reservation);
                    db.SaveChanges();
                }

                MessageBox.Show("Reservation Added Successfully ✅");

                LoadForDataGridView();
                reset_frontend();
                GetOccupiedRoom();
                ReservedRoom();
                getChecked();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void newButton_Click(object sender, EventArgs e)
        {
            submitButton.Visible = false;
            updateButton.Visible = false;
            deleteButton.Visible = false;
            resEditButton.Visible = false;

            reset_frontend();
        }

        public void ClearAllTextBoxes(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }

                if (control.HasChildren)
                {
                    ClearAllTextBoxes(control);
                }
            }
        }

        public void ClearAllComboBox(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is ComboBox combo)
                {
                    // تجاهل roomTypeComboBox
                    if (combo == roomTypeComboBox)
                        continue;

                    combo.SelectedIndex = -1;
                }

                if (control.HasChildren)
                {
                    ClearAllComboBox(control);
                }
            }
        }

        private void reset_frontend()
        {
            try
            {
                resEditButton.Items.Clear();

                checkinCheckBox.Checked = false;
                foodSupplyCheckBox.Checked = false;

                ClearAllComboBox(this);
                ClearAllTextBoxes(this);


                ComboBoxItemsFromDataBase();
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    ex.ToString(),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void frontend_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            try
            {
                if (primartyID == 0)
                {
                    MessageBox.Show("Please select a reservation first");
                    return;
                }

                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this reservation?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                using (var db = new FrontendReservationContext())
                {
                    var reservation = db.Reservations.FirstOrDefault(r => r.Id == primartyID);

                    if (reservation == null)
                    {
                        MessageBox.Show("Reservation not found!");
                        return;
                    }

                    db.Reservations.Remove(reservation);
                    db.SaveChanges();
                }

                MessageBox.Show("Reservation Deleted Successfully ✅");

                // Refresh UI
                LoadForDataGridView();
                reset_frontend();
                GetOccupiedRoom();
                ReservedRoom();
                getChecked();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void updateButton_Click(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            try
            {
                using (var db = new FrontendReservationContext())
                {
                    var reservation = db.Reservations.FirstOrDefault(r => r.Id == primartyID);

                    if (reservation == null)
                    {
                        MessageBox.Show("Reservation not found!");
                        return;
                    }

                    // ========= PERSONAL INFO =========
                    reservation.FirstName = firstNameTextBox.Text;
                    reservation.LastName = lastNameTextBox.Text;
                    reservation.PhoneNumber = phoneNumberTextBox.Text;
                    reservation.EmailAddress = emailTextBox.Text;
                    reservation.Gender = genderComboBox.SelectedItem?.ToString();

                    // ========= GUESTS =========
                    if (qtGuestComboBox.SelectedItem != null)
                        reservation.NumberGuest = int.Parse(qtGuestComboBox.SelectedItem.ToString());

                    // ========= ADDRESS =========
                    reservation.StreetAddress = addLabel.Text;
                    reservation.AptSuite = aptTextBox.Text;
                    reservation.City = cityTextBox.Text;
                    reservation.State = stateComboBox.SelectedItem?.ToString();
                    reservation.ZipCode = zipComboBox.Text;

                    // ========= ROOM =========
                    reservation.RoomType = roomTypeComboBox.SelectedItem?.ToString();
                    reservation.RoomFloor = floorComboBox.SelectedItem?.ToString();
                    reservation.RoomNumber = roomNComboBox.SelectedItem?.ToString();

                    // ========= DATES =========
                    reservation.ArrivalTime = DateOnly.FromDateTime(entryDatePicker.Value);
                    reservation.LeavingTime = DateOnly.FromDateTime(depDatePicker.Value);

                    // ========= FOOD =========
                    reservation.BreakFast = breakfast;
                    reservation.Lunch = lunch;
                    reservation.Dinner = dinner;
                    reservation.FoodBill = foodBill;

                    reservation.Cleaning = cleaning == "1";
                    reservation.Towel = towel == "1";
                    reservation.SSurprise = surprise == "1";

                    reservation.SupplyStatus = foodStatus == 1;
                    reservation.CheckIn = checkin == 1;

                    // ========= PAYMENT =========
                    reservation.PaymentType = paymentType;
                    reservation.CardType = paymentType; // أو CardType لو عندك logic مختلف
                    reservation.CardNumber = paymentCardNumber;
                    reservation.CardCvc = CVC_Of_Card;
                    reservation.CardExp = MM_YY_Of_Card;

                    db.SaveChanges();
                }

                MessageBox.Show("Reservation Updated Successfully ✅");

                LoadForDataGridView();
                reset_frontend();
                GetOccupiedRoom();
                ReservedRoom();
                getChecked();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void checkinCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (checkinCheckBox.Checked)
            {
                checkinCheckBox.Text = "Checked in";
                checkin = 1;
            }
            else
            {
                checkin = 0;
                checkinCheckBox.Text = "Check in ?";
            }
        }

        private void resEditButton_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsDesignMode()) return;
            if (resEditButton.SelectedItem == null) return;

            try
            {
                // استخراج ID بشكل آمن
                string selectedText = resEditButton.SelectedItem.ToString();

                // الأفضل تقسيم النص بدل Substring
                string idPart = selectedText.Split('|')[0].Trim();

                if (!int.TryParse(idPart, out int id))
                    return;

                using (var db = new FrontendReservationContext())
                {
                    var data = db.Reservations.FirstOrDefault(r => r.Id == id);

                    if (data == null) return;

                    taskFinder = true;

                    // ========= PERSONAL INFO =========
                    firstNameTextBox.Text = data.FirstName;
                    lastNameTextBox.Text = data.LastName;
                    phoneNumberTextBox.Text = data.PhoneNumber;
                    emailTextBox.Text = data.EmailAddress;
                    genderComboBox.SelectedItem = data.Gender;

                    qtGuestComboBox.SelectedItem = data.NumberGuest;

                    addLabel.Text = data.StreetAddress;
                    aptTextBox.Text = data.AptSuite;
                    cityTextBox.Text = data.City;
                    stateComboBox.SelectedItem = data.State;
                    zipComboBox.Text = data.ZipCode;

                    // ========= ROOM =========
                    roomTypeComboBox.SelectedItem = data.RoomType?.Trim();
                    floorComboBox.SelectedItem = data.RoomFloor?.Trim();

                    roomNComboBox.Items.Clear();
                    roomNComboBox.Items.Add(data.RoomNumber);
                    roomNComboBox.SelectedItem = data.RoomNumber;

                    // ========= DATES =========
                    // ========= DATES =========
                    if (data.ArrivalTime != default(DateOnly))
                        entryDatePicker.Value = data.ArrivalTime.ToDateTime(TimeOnly.MinValue);
                    else
                        entryDatePicker.Value = DateTime.Today;

                    if (data.LeavingTime != default(DateOnly))
                        depDatePicker.Value = data.LeavingTime.ToDateTime(TimeOnly.MinValue);
                    else
                        depDatePicker.Value = DateTime.Today.AddDays(1);
                    // ========= FOOD =========
                    breakfast = data.BreakFast;
                    lunch = data.Lunch;
                    dinner = data.Dinner;

                    foodBill = data.FoodBill;

                    // ========= FLAGS =========
                    cleaning = data.Cleaning ? "1" : "0";
                    towel = data.Towel ? "1" : "0";
                    surprise = data.SSurprise ? "1" : "0";

                    foodSupplyCheckBox.Checked = data.SupplyStatus;

                    // ========= PAYMENT =========
                    FPayment = data.PaymentType;
                    FCnumber = data.CardNumber;
                    FCardCVC = data.CardCvc;

                    if (!string.IsNullOrEmpty(data.CardExp))
                    {
                        var exp = data.CardExp.Split('/');

                        if (exp.Length == 2)
                        {
                            FcardExpOne = exp[0];
                            FcardExpTwo = exp[1];
                        }
                    }

                    // ========= CHECKIN =========
                    checkinCheckBox.Checked = data.CheckIn;

                    primartyID = data.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void ComboBoxItemsFromDataBase()
        {
            try
            {
                using (var db = new FrontendReservationContext())
                {
                    var list = db.Reservations.ToList();

                    resEditButton.Items.Clear();

                    foreach (var item in list)
                    {
                        resEditButton.Items.Add(
                            item.Id + "  | " +
                            item.FirstName + " " +
                            item.LastName + " | " +
                            item.PhoneNumber
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadForDataGridView()
        {
            try
            {
                using (var db = new FrontendReservationContext())
                {
                    var data = db.Reservations.ToList();
                    resTotalDataGridView.DataSource = data;
                }
            }
            catch (Exception)
            {
                MetroFramework.MetroMessageBox.Show(this, "Error loading data", "Error",
                    MessageBoxButtons.RetryCancel, MessageBoxIcon.None);
            }
        }

        private void foodSupplyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (foodSupplyCheckBox.Checked)
            {
                foodSupplyCheckBox.Text = "Food/Supply: Complete";
                foodStatus = 1;
            }
            else
            {
                foodStatus = 0;
                foodSupplyCheckBox.Text = "Food/Supply status?";
            }
        }

        private void GetOccupiedRoom()
        {
            try
            {
                roomOccupiedListBox.Items.Clear();

                using (var db = new FrontendReservationContext())
                {
                    var list = db.Reservations.Where(r => r.CheckIn == true).ToList();

                    foreach (var item in list)
                    {
                        string text =
                            "[" + item.RoomNumber?.Replace(" ", "") + "] " +
                            item.RoomType?.Replace(" ", "") + " " +
                            item.Id + " [" +
                            item.FirstName?.Replace(" ", "") + " " +
                            item.LastName?.Replace(" ", "") + "] " +
                            item.PhoneNumber?.Replace(" ", "");

                        roomOccupiedListBox.Items.Add(text);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReservedRoom()
        {
            try
            {
                roomReservedListBox.Items.Clear();

                using (var db = new FrontendReservationContext())
                {
                    var list = db.Reservations.Where(r => r.CheckIn == false).ToList();

                    foreach (var item in list)
                    {
                        string arrival = item.ArrivalTime.ToString("MM-dd-yyyy");
                        string leaving = item.LeavingTime.ToString("MM-dd-yyyy");


                        string text =
                            "[" + item.RoomNumber?.Replace(" ", "") + "] " +
                            item.RoomType?.Replace(" ", "") + " " +
                            item.Id + " " +
                            item.FirstName + " " +
                            item.LastName + " " +
                            item.PhoneNumber + " " +
                            arrival + " " +
                            leaving;

                        roomReservedListBox.Items.Add(text);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void getChecked()
        {
            try
            {
                List<string> TakenRoomList = new List<string>();

                using (var db = new FrontendReservationContext())
                {
                    var rooms = db.Reservations
                                  .Where(r => r.CheckIn == true)
                                  .Select(r => r.RoomNumber)
                                  .ToList();

                    foreach (var room in rooms)
                    {
                        if (!string.IsNullOrEmpty(room))
                            TakenRoomList.Add(room.Replace(" ", ""));
                    }
                }

                foreach (string roomList in TakenRoomList)
                {
                    if (roomNComboBox.Items.Contains(roomList))
                    {
                        int temp = roomNComboBox.Items.IndexOf(roomList);
                        roomNComboBox.Items.RemoveAt(temp);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void phoneNumberTextBox_Leave(object sender, EventArgs e)
        {
            try
            {
                
                string rawPhone = new string(phoneNumberTextBox.Text.Where(char.IsDigit).ToArray());

                if (string.IsNullOrEmpty(rawPhone))
                    return;

                RecvPhoneNumber = "+1" + rawPhone;

                long getphn = Convert.ToInt64(rawPhone);

                string formatString = String.Format("{0:(000)000-0000}", getphn);

                phoneNumberTextBox.Text = formatString;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid phone number");
            }
        }
        private void searchButton_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = searchTextBox.Text.ToLower();

                using (var db = new FrontendReservationContext())
                {
                    var result = db.Reservations
                        .Where(r =>
                            r.Id.ToString().Contains(keyword) ||
                            r.FirstName.ToLower().Contains(keyword) ||
                            r.LastName.ToLower().Contains(keyword) ||
                            r.Gender.ToLower().Contains(keyword) ||
                            r.State.ToLower().Contains(keyword) ||
                            r.City.ToLower().Contains(keyword) ||
                            r.RoomNumber.ToLower().Contains(keyword) ||
                            r.RoomType.ToLower().Contains(keyword) ||
                            r.EmailAddress.ToLower().Contains(keyword) ||
                            r.PhoneNumber.ToLower().Contains(keyword)
                        )
                        .ToList();

                    searchDataGridView.DataSource = result;

                    if (result.Any())
                    {
                        searchButton.Location = new Point(752, 7);
                        searchTextBox.Location = new Point(68, 7);
                        searchDataGridView.Visible = true;
                        SearchError.Visible = false;
                    }
                    else
                    {
                        searchDataGridView.Visible = false;
                        SearchError.Visible = true;
                        SearchError.Text =
                            "SORRY DUDE :(\n" +
                            "I ran out of gas trying to search for " + searchTextBox.Text +
                            "\nI sure will find it next time.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void yearTextBox_Click(object sender, EventArgs e)
        {

        }

        private void dayComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void monthComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
