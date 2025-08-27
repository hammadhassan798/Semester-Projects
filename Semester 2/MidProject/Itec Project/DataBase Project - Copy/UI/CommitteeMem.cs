using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataBase_Project
{
    public partial class CommitteeMem : Form
    {
        public CommitteeMem()
        {
            InitializeComponent();
            this.Load += new EventHandler(Load_CommitteeMem);
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
        public void Load_CommitteeMem(object sender,EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
        }
        public void ShowRows()
        {
            List<CommitteeMemBL> members = CommitteeMemDL.GetAll();
            dataGridView1.DataSource = members;
            dataGridView1.Refresh();
        }
        private void Add_Click(object sender, EventArgs e)
        {
            int memid = int.Parse(OldId.Text);
            int comid = int.Parse(OldComID.Text);
            string name = OldName.Text;
            int roleid = -1;
            if (OldcomboBox1 != null)
            {
                string selectedrol = OldcomboBox1.SelectedItem.ToString();
                if (selectedrol == "Faculty Advisor")
                {
                    roleid = 16;
                }
                else if (selectedrol == "Student Lead")
                {
                    roleid = 17;
                }
                else if (selectedrol == "Volunteer")
                {
                    roleid = 18;
                }
            }
            CommitteeMemBL member = new CommitteeMemBL(comid, memid, name, roleid);
            CommitteeMemDL.addcomit(member);
            ShowRows();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int oldid = int.Parse(OldId.Text);
            CommitteeMemDL.delcom(oldid);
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
                int oldid = int.Parse(OldId.Text);
                int oldcomid = int.Parse(OldComID.Text);
                string oldname = OldName.Text;
                List<CommitteeMemBL> members = CommitteeMemDL.GetAll();
                bool state = false;
                foreach (CommitteeMemBL member in members)
                {
                    if (member.memberid == oldid)
                    {
                        state = true;
                        panel3.Visible = true;
                        panel3.BringToFront();
                        panel3.Refresh();
                        break;
                    }
                }
                if (!state)
                {
                    MessageBox.Show("Member not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            ShowRows();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
            int newid = int.Parse(NewId.Text);
            int newcomid = int.Parse(NewComId.Text);
            string newname = NewName.Text;
            int newroleid = -1;
            int oldid = int.Parse(OldId.Text);
            if (comboBox2 != null)
            {
                string selectedrol = comboBox2.SelectedItem.ToString();
                if (selectedrol == "Faculty Advisor")
                {
                    newroleid = 16;
                }
                else if (selectedrol == "Student Lead")
                {
                    newroleid = 17;
                }
                else if (selectedrol == "Volunteer")
                {
                    newroleid = 18;
                }
            }
            CommitteeMemBL member = new CommitteeMemBL(newcomid, newid, newname, newroleid);
            CommitteeMemDL.update(member, oldid);
            ShowRows();
        }
    }
}
