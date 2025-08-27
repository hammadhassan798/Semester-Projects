using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace DataBase_Project
{
    public partial class AdminMainPage : Form
    {
        public AdminMainPage()
        {
            InitializeComponent();
        }

        private void ParcipantPage_Load(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            Participant form = new Participant();
            form.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Edition form = new Edition();
            form.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Committee form = new Committee();
            form.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Event form = new Event();
            form.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            //Report form = new Report();
            //form.Show();
            //this.Hide()
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Finanace form = new Finanace();
            form.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Venue form = new Venue();
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {
            Role form = new Role();
            form.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Users form = new Users();
            form.Show();
            this.Close();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            Vendor form = new Vendor();
            form.Show();
            this.Close();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            Sponcer form = new Sponcer();
            form.SuspendLayout();
            form.Show();
            form.ResumeLayout();
            this.Close();
            form.BeginInvoke(new Action(() => form.ShowRows())); // Ensure DataGridView operations are delayed

        }

        private void label14_Click(object sender, EventArgs e)
        {
            CommitteeMem form = new CommitteeMem();
            form.Show();
            this.Close();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            teams form = new teams();
            form.Show();
            this.Close();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            VenueAllo form = new VenueAllo();
            form.Show();
            this.Close();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Duty form = new Duty();
            form.Show();
            this.Close();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            EventPart form = new EventPart();
            form.Show();
            this.Close();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            TeamPart teamPart = new TeamPart();
            teamPart.Show();
            this.Close();
        }

        private void label20_Click(object sender, EventArgs e)
        {
            EventCat form = new EventCat();
            form.Show();
            this.Close();
        }

        private void label21_Click(object sender, EventArgs e)
        {
            EventRes form = new EventRes();
            form.Show();
            this.Close();
        }
    }

}
