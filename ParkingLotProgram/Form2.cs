using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkingLotProgram
{
    public partial class Form2 : Form
    {
        public static string[] yea = { null, null, null };

        public Form2()
        {
            InitializeComponent();
        }

        private void mainTitle_Click(object sender, EventArgs e)
        {

        }

        private void licensePlate_TextChanged(object sender, EventArgs e)
        {
            yea[0] = licensePlate.Text;
        }

        private void owner_TextChanged(object sender, EventArgs e)
        {
            yea[1] = owner.Text;
        }

        private void name_TextChanged(object sender, EventArgs e)
        {
            yea[2] = name.Text;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Console.WriteLine("LICENSE PLATE: " + yea[0] + "\nOWNER: " + yea[1] + "\nREPORTER NAME: " + yea[2]);
            Thread.Sleep(2000);
            this.Close();
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
