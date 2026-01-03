using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SUPER_SHOP_MANAGEMENT_SYSTEM
{
    public partial class Text : Form
    {
        public Text()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string input = textBox3.Text;

            // Remove non-digit characters
            string digitsOnly = "";
            foreach (char c in input)
            {
                if (char.IsDigit(c))
                    digitsOnly += c;
            }

            // Limit to 11 digits
            if (digitsOnly.Length > 11)
            {
                MessageBox.Show("Phone number cannot exceed 11 digits");
                digitsOnly = digitsOnly.Substring(0, 11);
            }

            textBox3.Text = digitsOnly;
            textBox3.SelectionStart = textBox3.Text.Length; // keep cursor at end
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Clear all textboxes
            textBox2.Clear(); // Customer Name
            textBox3.Clear(); // Phone
            textBox4.Clear(); // Product Name
            textBox6.Clear(); // Quantity
            textBox7.Clear(); // Price
            textBox8.Clear(); // Amount
            

            // Reset combo boxes
            comboBox1.SelectedIndex = -1; // Payment Method
            //comboBox2.SelectedIndex = -1; // any other combo box

            // Reset DateTimePickers
            dateTimePicker1.Value = DateTime.Now;

            

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "         SUPER SHOP MANAGEMENT SYSTEM   ";


        }

        private void label8_Click(object sender, EventArgs e)
        {
            

        }

        private void label2_Click_1(object sender, EventArgs e)
        {
           
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtPrice_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click_2(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
          
            string input = textBox2.Text;

            // Remove any digits or symbols
            string lettersOnly = "";
            foreach (char c in input)
            {
                if (char.IsLetter(c) || char.IsWhiteSpace(c)) // letters + space
                    lettersOnly += c;
            }

            textBox2.Text = lettersOnly;
            textBox2.SelectionStart = textBox2.Text.Length; // keep cursor at end
        }

        

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            int qty;

            // only check when input is a num and negative
            if (int.TryParse(textBox6.Text, out qty) && qty < 0)
            {
                MessageBox.Show("Quantity must be a positive ");
                textBox6.Text = "";
            }
            CalculateAmount();

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

      
            int price;

            // if valid numbr AND negative
            if (int.TryParse(textBox7.Text, out price) && price < 0)
            {
                MessageBox.Show("Price must be a positive ");
                textBox7.Text = "";
            }
            CalculateAmount();
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            int qty, price;

            if (int.TryParse(textBox6.Text, out qty) &&
                int.TryParse(textBox7.Text, out price))
            {
                textBox8.Text = (qty * price).ToString();
            }
            else
            {
                textBox8.Text = "";
            }
            
        }


        private void CalculateAmount()
        {
            int qty, price;

            if (int.TryParse(textBox6.Text, out qty) &&
                int.TryParse(textBox7.Text, out price))
            {
                textBox8.Text = (qty * price).ToString();
            }
            else
            {
                textBox8.Text = "";
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
         
            string input = textBox4.Text;

            // Keep only letters and spaces
            string lettersOnly = "";
            foreach (char c in input)
            {
                if (char.IsLetter(c) || char.IsWhiteSpace(c))
                    lettersOnly += c;
            }

            textBox4.Text = lettersOnly;
            textBox4.SelectionStart = textBox4.Text.Length; // keep cursor at end
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}





