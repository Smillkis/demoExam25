using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms.Delivery
{
    public partial class DeliveryForm : Form
    {
        public DeliveryForm()
        {
            InitializeComponent();
        }

        private void deliveryBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveryBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void DeliveryForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.TypesDelivery". При необходимости она может быть перемещена или удалена.
            this.typesDeliveryTableAdapter.Fill(this.dEMOExam25DataSet.TypesDelivery);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Orders". При необходимости она может быть перемещена или удалена.
            this.ordersTableAdapter.Fill(this.dEMOExam25DataSet.Orders);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Delivery". При необходимости она может быть перемещена или удалена.
            this.deliveryTableAdapter.Fill(this.dEMOExam25DataSet.Delivery);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            deliveryBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            deliveryBindingSource.RemoveCurrent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.deliveryBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TypeDeliveryForm typeDeliveryForm = new TypeDeliveryForm();
            typeDeliveryForm.ShowDialog();
        }
    }
}
