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
    public partial class ProductionStatusForm : Form
    {
        public ProductionStatusForm()
        {
            InitializeComponent();
        }

        private void statutsProductionBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.statutsProductionBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void ProductionStatusForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.StatutsProduction". При необходимости она может быть перемещена или удалена.
            this.statutsProductionTableAdapter.Fill(this.dEMOExam25DataSet.StatutsProduction);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            statutsProductionBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            statutsProductionBindingSource.RemoveCurrent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.statutsProductionBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
