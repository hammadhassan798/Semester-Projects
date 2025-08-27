using BCrypt.Net;

namespace DataBase_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //string text = "Hammad";
            //string formatedtext = BCrypt.Net.BCrypt.HashPassword(text);
            //MessageBox.Show("Password is " + formatedtext);
        }

        private void InButton_Click(object sender, EventArgs e)
        {
            SignIN form = new SignIN();
            form.Show();
            this.Hide();
        }
        private void UpButton_Click(object sender, EventArgs e)
        {

        }

        private void UpButton_Click_1(object sender, EventArgs e)
        {
            SignUP form = new SignUP();
            form.Show();
            this.Hide();
            //SponsorMang form=new SponsorMang();
            //form.Show();
            //this.Hide();
            //Vendor
            //    form = new Vendor();
            //form.Show();
            //this.Hide();

        }
    }
}
