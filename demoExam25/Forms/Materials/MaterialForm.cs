using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms.Materials
{
    public partial class MaterialForm : Form
    {
        public MaterialForm()
        {
            InitializeComponent();
        }

        private void materialsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.materialsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void MaterialForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.dEMOExam25DataSet.Products);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Suppliers". При необходимости она может быть перемещена или удалена.
            this.suppliersTableAdapter.Fill(this.dEMOExam25DataSet.Suppliers);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.TypesMaterial". При необходимости она может быть перемещена или удалена.
            this.typesMaterialTableAdapter.Fill(this.dEMOExam25DataSet.TypesMaterial);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.ProductMaterials". При необходимости она может быть перемещена или удалена.
            this.productMaterialsTableAdapter.Fill(this.dEMOExam25DataSet.ProductMaterials);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Materials". При необходимости она может быть перемещена или удалена.
            this.materialsTableAdapter.Fill(this.dEMOExam25DataSet.Materials);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            materialsBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            materialsBindingSource.RemoveCurrent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.materialsBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            productMaterialsBindingSource.AddNew();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            productMaterialsBindingSource.RemoveCurrent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.productMaterialsBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TypeMaterialForm typeMaterialForm = new TypeMaterialForm();
            typeMaterialForm.ShowDialog();
        }
    }
}
