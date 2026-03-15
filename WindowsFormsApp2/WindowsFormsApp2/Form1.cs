using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {

        int prod = 0;
        int display = 0;
        int prod2 = 0;
        int display2 = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel1.Enabled = false;
            txtchanger.Text = string.Empty;
            txtchange.Text = string.Empty;
            rdo200.Checked = false;
            rdo300.Checked = false;
            rdo250.Checked = false;
            txttotalamount.Text = string.Empty;
            txtpayment.Text = string.Empty;
            chk100.Checked = false;
            chk20.Checked = false;
            chk50.Checked = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int bayad = int.Parse(txtpayment.Text);
         

        

            if (rdo200.Checked)
            { 
                prod = 200;
                display = 200;
            }
            else if (rdo250.Checked)
            {
                prod = 250;
                display = 250;
            }
            else if (rdo300.Checked)
            {
                prod = 300;
                display = 300;
            }

      

            if (chk20.Checked)
            {
                prod2 = prod += 20;
                display2 = display += 20;
            }
            if (chk50.Checked)
            { 
                prod2 = prod += 50;
                display2 = display += 50;
            }
            if (chk100.Checked)
            {
                prod2 = prod += 100;
                display2 = display += 100;
            }

            txttotalamount.Text = "" + display2 ;

            int sukli = bayad - prod2;

            txtchange.Text = "" + sukli;

            int lahat = int.Parse(txtorder.Text);

            txtchanger.Text = "" + sukli * lahat;






        }

        private void btncomputeall_Click(object sender, EventArgs e)
        {

            // 1. Kunin ang mga input
            int bayad = int.Parse(txtpayment.Text);
            int multi = int.Parse(txtorder.Text);

            // 2. Ang 'display2' o 'prod2' ay ang presyo ng ISANG item (Base + Add-ons)
            // Siguraduhin na ang variables na ito ay "Global" (nasa labas ng functions)
            int totalPriceNgLahat = prod2 * multi;

            // 3. Compute para sa Sukli ng bawat isa (Optional display)
            int sukliPerItem = bayad - prod2;
            txtchange.Text = sukliPerItem.ToString();

            // 4. Compute para sa PINAKAMAHALAGANG output (txtchanger)
            // Ito ang sukli base sa kabuuang binili
            int finalSukli = bayad - totalPriceNgLahat;

            // I-display ang tamang sukli
            txtchanger.Text = finalSukli.ToString();
        }
    }
}
