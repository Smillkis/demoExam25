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
    public partial class TypeDeliveryForm : Form
    {
        public TypeDeliveryForm()
        {
            InitializeComponent();
        }

        private void typesDeliveryBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.typesDeliveryBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void TypeDeliveryForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.TypesDelivery". При необходимости она может быть перемещена или удалена.
            this.typesDeliveryTableAdapter.Fill(this.dEMOExam25DataSet.TypesDelivery);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            typesDeliveryBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            typesDeliveryBindingSource.RemoveCurrent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.typesDeliveryBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
