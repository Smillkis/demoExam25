using demoExam25.Forms.Partners;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms.Suppliers
{
    public partial class SupplierForm : Form
    {
        public SupplierForm()
        {
            InitializeComponent();
        }

        private void suppliersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.suppliersBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.TypesOrg". При необходимости она может быть перемещена или удалена.
            this.typesOrgTableAdapter.Fill(this.dEMOExam25DataSet.TypesOrg);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Suppliers". При необходимости она может быть перемещена или удалена.
            this.suppliersTableAdapter.Fill(this.dEMOExam25DataSet.Suppliers);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            suppliersBindingSource.AddNew();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            suppliersBindingSource.RemoveCurrent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.suppliersBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TypeOrgForm typeOrgForm = new TypeOrgForm();
            typeOrgForm.ShowDialog();
        }
    }
}
