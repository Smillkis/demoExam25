using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms.Orders
{
    public partial class OrderForm : Form
    {
        public OrderForm()
        {
            InitializeComponent();
        }

        private void ordersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.ordersBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.dEMOExam25DataSet.Products);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.OrderItems". При необходимости она может быть перемещена или удалена.
            this.orderItemsTableAdapter.Fill(this.dEMOExam25DataSet.OrderItems);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Employees". При необходимости она может быть перемещена или удалена.
            this.employeesTableAdapter.Fill(this.dEMOExam25DataSet.Employees);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.StatusPredoplats". При необходимости она может быть перемещена или удалена.
            this.statusPredoplatsTableAdapter.Fill(this.dEMOExam25DataSet.StatusPredoplats);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Partners". При необходимости она может быть перемещена или удалена.
            this.partnersTableAdapter.Fill(this.dEMOExam25DataSet.Partners);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.StatutsOrder". При необходимости она может быть перемещена или удалена.
            this.statutsOrderTableAdapter.Fill(this.dEMOExam25DataSet.StatutsOrder);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Orders". При необходимости она может быть перемещена или удалена.
            this.ordersTableAdapter.Fill(this.dEMOExam25DataSet.Orders);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ordersBindingSource.RemoveCurrent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ordersBindingSource.AddNew();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.ordersBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            orderItemsBindingSource.RemoveCurrent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            orderItemsBindingSource.AddNew();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.orderItemsBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StatusOrderForm statusOrderForm = new StatusOrderForm();
            statusOrderForm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
