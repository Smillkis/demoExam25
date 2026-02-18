using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms.Production
{
    public partial class ProductionForm : Form
    {
        public ProductionForm()
        {
            InitializeComponent();
        }

        private void productionBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.productionBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void ProductionForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.StatutsProduction". При необходимости она может быть перемещена или удалена.
            this.statutsProductionTableAdapter.Fill(this.dEMOExam25DataSet.StatutsProduction);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.dEMOExam25DataSet.Products);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.OrderItems". При необходимости она может быть перемещена или удалена.
            this.orderItemsTableAdapter.Fill(this.dEMOExam25DataSet.OrderItems);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Production". При необходимости она может быть перемещена или удалена.
            this.productionTableAdapter.Fill(this.dEMOExam25DataSet.Production);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            productionBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            productionBindingSource.RemoveCurrent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.productionBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ProductionStatusForm productionStatusForm = new ProductionStatusForm();
            productionStatusForm.ShowDialog();
        }
    }
}
