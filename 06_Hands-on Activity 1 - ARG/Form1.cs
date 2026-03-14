using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _06_ELLMS_ACTIVITY_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string lastName = textBox1.Text; 
            string firstName = textBox2.Text; 
            string middleName = textBox3.Text; 

            
            string gender = radioButton1.Checked ? "Male" : "Female";

            
            string day = comboBox1.SelectedItem?.ToString() ?? "01";
            string month = comboBox2.SelectedItem?.ToString() ?? "01";
            string year = comboBox3.SelectedItem?.ToString() ?? "2000";
            string dateOfBirth = $"{month}/{day}/{year}";

            
            string program = comboBox4.SelectedItem?.ToString() ?? "Not Selected";

            
            string message = $"Student name: {firstName} {middleName} {lastName}\n" +
                             $"Gender: {gender}\n" +
                             $"Date of birth: {dateOfBirth}\n" +
                             $"Program: {program}";

            MessageBox.Show(message, "Student Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void Form1_Load_1(object sender, EventArgs e)
        {
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Populate Days
            for (int day = 1; day <= 31; day++)
            {
                comboBox1.Items.Add(day);
            }

            // Populate Months with names
            string[] months = {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };
            comboBox2.Items.AddRange(months); // More efficient way to add an array

            // Populate Years
            for (int year = 1950; year <= DateTime.Now.Year; year++)
            {
                comboBox3.Items.Add(year);
            }

            // Populate Programs
            comboBox4.Items.Add("Bachelor of Science in Computer Science");
            comboBox4.Items.Add("Bachelor of Science in Information Technology");
            comboBox4.Items.Add("Bachelor of Science in Information Systems");
            comboBox4.Items.Add("Bachelor of Science in Computer Engineering");
        }
    }
}