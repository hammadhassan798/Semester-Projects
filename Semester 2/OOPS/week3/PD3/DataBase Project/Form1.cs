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
        }
    }
}
