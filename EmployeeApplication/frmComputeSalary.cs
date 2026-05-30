using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNamespace;

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
            lblFirstName.Text = "";
            lblLastName.Text = "";
            lblSalary.Text = "";

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                PartTimeEmployee employee = new PartTimeEmployee(
                    txtFirstName.Text,
                    txtLastName.Text,
                    txtDepartment.Text,
                    txtJobTitle.Text
                );

                int hoursWorked = Convert.ToInt32(txtHoursWorked.Text);
                double ratePerHour = Convert.ToDouble(txtRatePerHour.Text);

                employee.computeSalary(hoursWorked, ratePerHour);

                lblFirstName.Text = "First Name <" + employee.FirstName + ">";
                lblLastName.Text = "Last Name <" + employee.LastName + ">";
                lblSalary.Text = "Basic Salary " +
                                 employee.BasicSalary.ToString("N2");
            }
            catch
            {
                MessageBox.Show("Please enter valid inputs.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}
