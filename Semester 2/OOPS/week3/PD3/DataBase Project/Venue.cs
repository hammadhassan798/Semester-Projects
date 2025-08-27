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
    public partial class Venue : Form
    {
        public Venue()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }
    }
}
