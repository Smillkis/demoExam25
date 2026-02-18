using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms.Employees
{
    public partial class EmployeeForm : Form
    {
        public EmployeeForm()
        {
            InitializeComponent();
        }

        private void employeesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.employeesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Roles". При необходимости она может быть перемещена или удалена.
            this.rolesTableAdapter.Fill(this.dEMOExam25DataSet.Roles);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Employees". При необходимости она может быть перемещена или удалена.
            this.employeesTableAdapter.Fill(this.dEMOExam25DataSet.Employees);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            employeesBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            employeesBindingSource.RemoveCurrent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.employeesBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            rolesBindingSource.AddNew();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            rolesBindingSource.RemoveCurrent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.rolesBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
