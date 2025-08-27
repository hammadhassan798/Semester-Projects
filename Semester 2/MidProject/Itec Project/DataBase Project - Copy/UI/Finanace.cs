using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataBase_Project;

namespace DataBase_Project
{
    public partial class Finanace : Form
    {
        private List<int> itecIds = new List<int>();

        public Finanace()
        {
            InitializeComponent();
            LoadItecIds();
        }

        private void LoadItecIds()
        {
            string query = "SELECT * FROM itec_editions";
            comboBoxitec.DataSource = DataBaseHelpper.GetDataTable(query);
            comboBoxitec.ValueMember = "itec_id";
            comboBoxitec.DisplayMember = "itec_id";

            string query2 = "Select *From itec_events";
            comboBoxevent.DataSource = DataBaseHelpper.GetDataTable(query2);
            comboBoxevent.ValueMember = "event_id";
            comboBoxevent.DisplayMember = "event_id";


            string text = "Sponsorship";
            string text2 = "Ticket Sales";
            string text4 = "Expense";

            string query3 = $"Select * From lookup WHERE value= '{text}' OR value='{text2}'  OR value='{text4}'";
            comboBoxtype.DataSource = DataBaseHelpper.GetDataTable(query3);
            comboBoxtype.ValueMember = "lookup_id";
            comboBoxtype.DisplayMember = "lookup_id";

            ShowRows();
        }

        public void ShowRows()
        {
            List<FinanceBL> list = FinanceDL.GetAll();
            dataGridView1.DataSource = list;
            dataGridView1.Refresh();

        }

        private void Add_Click(object sender, EventArgs e)
        {
            int oldtransid = int.Parse(OldTranId.Text);
            float oldamount = float.Parse(OldAmount.Text);
            string text = olddes.Text;
            string datetime = dateTimePicker2.Value.ToString("yyyy-MM-dd");
            int itecid = int.Parse(comboBoxitec.SelectedValue.ToString());
            int eventid = int.Parse((comboBoxevent.SelectedValue).ToString());

            int typeid = int.Parse((comboBoxtype.SelectedValue).ToString());
            int fromentityid = int.Parse(comboBoxentityid.SelectedValue.ToString());
            int toentityid = int.Parse((comboBoxentityid.SelectedValue).ToString());
            string entitytype = comboboxenitytyp.SelectedItem.ToString();
            string toentitytype = comboBoxdelivertyp.SelectedItem.ToString();


            FinanceBL obj = new FinanceBL(oldtransid, itecid, eventid, typeid, oldamount, entitytype, fromentityid, toentitytype, toentityid, text, datetime);
            FinanceDL.AddFin(obj);
            ShowRows();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboboxenitytyp.SelectedItem != null)
            {
                string selectoption = comboboxenitytyp.SelectedItem.ToString();
                if (selectoption == "User")
                {
                    string query4 = "Select * From users ";
                    comboBoxentityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    comboBoxentityid.ValueMember = "user_id";
                    comboBoxentityid.DisplayMember = "user_id";
                }
                if (selectoption == "Sponsor")
                {
                    string query4 = "Select * From sponsors ";
                    comboBoxentityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    comboBoxentityid.ValueMember = "sponsor_id";
                    comboBoxentityid.DisplayMember = "sponsor_id";
                }
                if (selectoption == "Committee")
                {
                    string query4 = "Select * From committees ";
                    comboBoxentityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    comboBoxentityid.ValueMember = "committee_id";
                    comboBoxentityid.DisplayMember = "committee_id";
                }
                if (selectoption == "Vendor")
                {
                    string query4 = "Select * From vendors ";
                    comboBoxentityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    comboBoxentityid.ValueMember = "vendor_id";
                    comboBoxentityid.DisplayMember = "vendor_id";
                }

            }
            else
            {
                MessageBox.Show("Select the entitytype");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboboxenitytyp.SelectedItem != null)
            {
                string selectoption = comboBoxdelivertyp.SelectedItem.ToString();
                if (selectoption == "User")
                {
                    string query4 = "Select * From users ";
                    comboBoxdeliverid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    comboBoxdeliverid.ValueMember = "user_id";
                    comboBoxdeliverid.DisplayMember = "user_id";
                }
                if (selectoption == "Sponsor")
                {
                    string query4 = "Select * From Sponsors ";
                    comboBoxdeliverid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    comboBoxdeliverid.ValueMember = "sponsor_id";
                    comboBoxdeliverid.DisplayMember = "sponsor_id";
                }
                if (selectoption == "Committee")
                {
                    string query4 = "Select * From committees ";
                    comboBoxdeliverid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    comboBoxdeliverid.ValueMember = "committee_id";
                    comboBoxentityid.DisplayMember = "committee_id";
                }
                if (selectoption == "Vendor")
                {
                    string query4 = "Select * From vendors ";
                    comboBoxdeliverid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    comboBoxdeliverid.ValueMember = "vendor_id";
                    comboBoxdeliverid.DisplayMember = "vendor_id";
                }

            }
            else
            {
                MessageBox.Show("Select the entitytype");
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int transid = int.Parse(OldTranId.Text);
            FinanceDL.DeleteFin(transid);
            ShowRows();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int oldfinance = int.Parse(OldTranId.Text);
                List<FinanceBL> all = FinanceDL.GetAll();
                bool state = false;
                foreach (FinanceBL finance in all)
                {
                    if (finance.transid == oldfinance)
                    {
                        MessageBox.Show("Data Exist");
                        panel2.Visible = true;
                        panel2.BringToFront();
                        panel2.Refresh();
                        state = true;
                        break;
                    }
                }
                if (!state)
                {
                    MessageBox.Show("Entered Transaction id do not match existing records");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error!" + ex.Message);
            }
            ShowRows();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            int oldtransid = int.Parse(OldTranId.Text);
            int newtransid = int.Parse(NewTranId.Text);
            float newamount = float.Parse(NewAmount.Text);
            string text = NewDes.Text;
            string datetime = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            int itecid = int.Parse(comboBoxitec.SelectedValue.ToString());
            int eventid = int.Parse((comboBoxevent.SelectedValue).ToString());
            int typeid = int.Parse((comboBoxtype.SelectedValue).ToString());

            int newfromentityid = int.Parse(NewEntityid.SelectedValue.ToString());
            int toentityid = int.Parse((NewDeliverentityid.SelectedValue).ToString());
            string newentitytype = NewEntitytype.SelectedItem.ToString();
            string newdelientitytype = Newdeliverentitytyp.SelectedItem.ToString();


            FinanceBL obj = new FinanceBL(newtransid, itecid, eventid, typeid, newamount, newentitytype, newfromentityid, newdelientitytype, toentityid, text, datetime);
            FinanceDL.UpdateFin(oldtransid,obj);
            ShowRows();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (NewEntitytype.SelectedItem != null)
            {
                string selectoption = NewEntitytype.SelectedItem.ToString();
                if (selectoption == "User")
                {
                    string query4 = "Select * From users ";
                    NewEntityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    NewEntityid.ValueMember = "user_id";
                    NewEntityid.DisplayMember = "user_id";
                }
                if (selectoption == "Sponsor")
                {
                    string query4 = "Select * From sponsors ";
                    NewEntityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    NewEntityid.ValueMember = "sponsor_id";
                    NewEntityid.DisplayMember = "sponsor_id";
                }
                if (selectoption == "Committee")
                {
                    string query4 = "Select * From committees ";
                    NewEntityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    NewEntityid.ValueMember = "committee_id";
                    NewEntityid.DisplayMember = "committee_id";
                }
                if (selectoption == "Vendor")
                {
                    string query4 = "Select * From vendors ";
                    NewEntityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    NewEntityid.ValueMember = "vendor_id";
                    NewEntityid.DisplayMember = "vendor_id";
                }

            }
            else
            {
                MessageBox.Show("Select the entitytype");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Newdeliverentitytyp.SelectedItem != null)
            {
                string selectoption = Newdeliverentitytyp.SelectedItem.ToString();
                if (selectoption == "User")
                {
                    string query4 = "Select * From users ";
                    NewDeliverentityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    NewDeliverentityid.ValueMember = "user_id";
                    NewDeliverentityid.DisplayMember = "user_id";
                }
                if (selectoption == "Sponsor")
                {
                    string query4 = "Select * From Sponsors ";
                    NewDeliverentityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    NewDeliverentityid.ValueMember = "sponsor_id";
                    NewDeliverentityid.DisplayMember = "sponsor_id";
                }
                if (selectoption == "Committee")
                {
                    string query4 = "Select * From committees ";
                    NewDeliverentityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    NewDeliverentityid.ValueMember = "committee_id";
                    NewDeliverentityid.DisplayMember = "committee_id";
                }
                if (selectoption == "Vendor")
                {
                    string query4 = "Select * From vendors ";
                    NewDeliverentityid.DataSource = DataBaseHelpper.GetDataTable(query4);
                    NewDeliverentityid.ValueMember = "vendor_id";
                    NewDeliverentityid.DisplayMember = "vendor_id";
                }

            }
            else
            {
                MessageBox.Show("Select the entitytype");
            }
        }
    }
}



