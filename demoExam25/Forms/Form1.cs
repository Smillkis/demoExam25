using demoExam25.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void employeesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.employeesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Roles". При необходимости она может быть перемещена или удалена.
            this.rolesTableAdapter.Fill(this.dEMOExam25DataSet.Roles);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Employees". При необходимости она может быть перемещена или удалена.
            this.employeesTableAdapter.Fill(this.dEMOExam25DataSet.Employees);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(iDRoleComboBox.SelectedValue?.ToString(), out int role))
            {
                string password = textBox1.Text;

                var employeeCheck = dEMOExam25DataSet.Employees.FirstOrDefault(emp => emp.IDRole == role && emp.Password == password);

                if (employeeCheck != null)
                {
                    MessageBox.Show("Успешно!");

                    if (role == 1)
                    {
                        AdministratorFormMenu administratorFormMenu = new AdministratorFormMenu();
                        this.Hide();
                        administratorFormMenu.ShowDialog();
                        this.Show();
                    }
                    else if (role == 2)
                    {
                        ManagerFormMenu managerFormMenu = new ManagerFormMenu();
                        this.Hide();
                        managerFormMenu.ShowDialog();
                        this.Show();
                    }
                    
                    else
                    {
                        MessageBox.Show("У вас нет доступа к этому приложению");
                    }
                }
                else
                {
                    MessageBox.Show("Неверные данные");
                }
            }
            else
            {
                MessageBox.Show("Неверный формат роли");
            }
        }
    }
}
