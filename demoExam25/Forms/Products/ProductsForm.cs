using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms.Products
{
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();
        }

        private void productionBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.productionBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.StockFinishedProduct". При необходимости она может быть перемещена или удалена.
            this.stockFinishedProductTableAdapter.Fill(this.dEMOExam25DataSet.StockFinishedProduct);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.dEMOExam25DataSet.Products);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Production". При необходимости она может быть перемещена или удалена.
            this.productionTableAdapter.Fill(this.dEMOExam25DataSet.Production);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            productsBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            productsBindingSource.RemoveCurrent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.productsBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            stockFinishedProductBindingSource.AddNew();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            stockFinishedProductBindingSource.RemoveCurrent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.stockFinishedProductBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TypeProductForm typeProductForm = new TypeProductForm();
            typeProductForm.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ClassProductForm classProductForm = new ClassProductForm();
            classProductForm.ShowDialog();
        }
    }
}
