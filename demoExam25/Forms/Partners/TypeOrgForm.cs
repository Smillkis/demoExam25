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
    public partial class TypeOrgForm : Form
    {
        public TypeOrgForm()
        {
            InitializeComponent();
        }

        private void typesOrgBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.typesOrgBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void TypeOrgForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.TypesOrg". При необходимости она может быть перемещена или удалена.
            this.typesOrgTableAdapter.Fill(this.dEMOExam25DataSet.TypesOrg);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            typesOrgBindingSource.AddNew();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            typesOrgBindingSource.RemoveCurrent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.typesOrgBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
