using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelManagementSystem.Context.FrontendReservation;
using Dapper;
using Microsoft.Data.SqlClient;
namespace HotelManagementSystem.UI
{
    public partial class Kitchen : MetroForm
    {
        string cleaning, towel, surprise;
        int breakfast, lunch, dinner, foodBill;
        public Int32 primaryID;
        double totalBill;
        bool supply_status = false;


   
        public Kitchen()
        {
            InitializeComponent();

        }
        private void kitchen_Load(object sender, EventArgs e)
        {
            LoadForDataGridView();
            listBoxFromDataBase();
        }

        private void LoadForDataGridView()
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["FrontendReservationConnection"].ConnectionString;

                using (IDbConnection db = new SqlConnection(connStr))
                {
                       var data = db.Query(@"
                        SELECT 
                            id,
                            first_name,
                            last_name,
                            phone_number,
                            room_type,
                            room_floor,
                            room_number,
                            break_fast,
                            lunch,
                            dinner,
                            cleaning,
                            towel,
                            s_surprise,
                            supply_status,
                            food_bill,
                            total_bill
                        FROM reservation
                        WHERE check_in = 1 AND supply_status = 0
                    ").ToList();
                    overviewDataGridView.DataSource = data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void resetEntries(Control controls)
        {
            foreach (Control control in controls.Controls)
            {
                if (control is TextBox)
                    ((TextBox)control).Clear();

                if (control.HasChildren)
                    resetEntries(control);
            }
        }

        private void listBoxFromDataBase()
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["FrontendReservationConnection"].ConnectionString;

                using (IDbConnection db = new SqlConnection(connStr))
                {
                    var list = db.Query(@"
                SELECT 
                    id AS Id,
                    first_name AS FirstName,
                    last_name AS LastName,
                    phone_number AS PhoneNumber
                FROM reservation
                WHERE check_in = 1 AND supply_status = 0
            ").ToList();

                    queueListBox.Items.Clear();

                    foreach (var item in list)
                    {
                        queueListBox.Items.Add(
                            $"{item.Id} | {item.FirstName} {item.LastName} | {item.PhoneNumber}"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void queueListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (queueListBox.SelectedItem == null) return;

                resetEntries(this);

                string selectedText = queueListBox.SelectedItem.ToString();
                string idString = selectedText.Split('|')[0].Trim();

                if (!int.TryParse(idString, out int id))
                    return;

                using (var db = new FrontendReservationContext())
                {
                    var data = db.Reservations.FirstOrDefault(r => r.Id == id);
                    if (data == null) return;

                    // ========= BASIC INFO =========
                    firstNameTextBox.Text = data.FirstName;
                    lastNameTextBox.Text = data.LastName;
                    phoneNTextBox.Text = data.PhoneNumber;

                    roomTypeTextBox.Text = data.RoomType;
                    floorNTextBox.Text = data.RoomFloor;
                    roomNTextBox.Text = data.RoomNumber;

                    // ========= FOOD =========
                    breakfast = data.BreakFast  ;
                    lunch = data.Lunch ;
                    dinner = data.Dinner ;

                    breakfastTextBox.Text = breakfast > 0 ? breakfast.ToString() : "NONE";
                    lunchTextBox.Text = lunch > 0 ? lunch.ToString() : "NONE";
                    dinnerTextBox.Text = dinner > 0 ? dinner.ToString() : "NONE";

                    foodBill = data.FoodBill ;

                    // ========= CHECKBOXES =========
                    cleaning = data.Cleaning ? "1" : "0";
                    towel = data.Towel ? "1" : "0";
                    surprise = data.SSurprise ? "1" : "0";

                    cleaningCheckBox.Checked = data.Cleaning;
                    towelCheckBox.Checked = data.Towel;
                    surpriseCheckBox.Checked = data.SSurprise;

                    supplyCheckBox.Checked = data.SupplyStatus;

                    // ========= BILL =========
                    totalBill = data.TotalBill ;
                    totalBill -= foodBill;

                    primaryID = data.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Selection Error: " + ex.Message);
            }
        }


        private void foodSelectionButton_Click(object sender, EventArgs e)
        {
            FoodMenu food_menu = new FoodMenu();
            food_menu.needPanel.Visible = false;

            food_menu.ShowDialog();

            breakfast = food_menu.BreakfastQ;
            lunch = food_menu.LunchQ;
            dinner = food_menu.DinnerQ;

            int bfast = 0, Lnch = 0, di_ner = 0;

            if (breakfast > 0)
                bfast = 7 * breakfast;

            if (lunch > 0)
                Lnch = 15 * lunch;

            if (dinner > 0)
                di_ner = 15 * dinner;

            foodBill += (bfast + Lnch + di_ner);
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (primaryID <= 0)
                {
                    MetroFramework.MetroMessageBox.Show(this, "Selected ID doesn't exist.", "Error", MessageBoxButtons.RetryCancel);
                    return;
                }

                using (var db = new FrontendReservationContext())
                {
                    var data = db.Reservations.FirstOrDefault(r => r.Id == primaryID);

                    if (data == null)
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Record not found.", "Error");
                        return;
                    }

                    // ========= UPDATE VALUES =========
                    data.BreakFast = breakfast;
                    data.Lunch = lunch;
                    data.Dinner = dinner;

                    data.FoodBill = foodBill;

                    data.TotalBill = totalBill + foodBill;

                    data.Cleaning = cleaning == "1";
                    data.Towel = towel == "1";
                    data.SSurprise = surprise == "1";

                    data.SupplyStatus = supply_status;

                    // ========= SAVE =========
                    db.SaveChanges();
                }

                MetroFramework.MetroMessageBox.Show(
                    this,
                    $"Entry successfully updated. USER ID: {primaryID}",
                    "Report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Question
                );

                // refresh UI
                listBoxFromDataBase();
                LoadForDataGridView();
                resetEntries(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void supplyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            cleaningCheckBox.Checked = false;
            cleaningCheckBox.Text = "Cleaned";
            towelCheckBox.Checked = false;
            towelCheckBox.Text = "Toweled";
            surpriseCheckBox.Checked = false;
            surpriseCheckBox.Text = "Surprised";
            supply_status = true;
        }
        private void kitchen_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
        
    }
}
