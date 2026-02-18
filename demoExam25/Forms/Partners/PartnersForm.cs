using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms.Partners
{
    public partial class PartnersForm : Form
    {
        public PartnersForm()
        {
            InitializeComponent();
        }

        private void partnersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.partnersBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void PartnersForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.dEMOExam25DataSet.Products);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.HistorySalesPartner". При необходимости она может быть перемещена или удалена.
            this.historySalesPartnerTableAdapter.Fill(this.dEMOExam25DataSet.HistorySalesPartner);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.TypesOrg". При необходимости она может быть перемещена или удалена.
            this.typesOrgTableAdapter.Fill(this.dEMOExam25DataSet.TypesOrg);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.Partners". При необходимости она может быть перемещена или удалена.
            this.partnersTableAdapter.Fill(this.dEMOExam25DataSet.Partners);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            partnersBindingSource.AddNew();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            partnersBindingSource.RemoveCurrent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.partnersBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            historySalesPartnerBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            historySalesPartnerBindingSource.RemoveCurrent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.historySalesPartnerBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TypeOrgForm typeOrgForm = new TypeOrgForm();
            typeOrgForm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
