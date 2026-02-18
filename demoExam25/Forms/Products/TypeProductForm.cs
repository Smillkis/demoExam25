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
    public partial class TypeProductForm : Form
    {
        public TypeProductForm()
        {
            InitializeComponent();
        }

        private void typesProductBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.typesProductBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void TypeProductForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.TypesProduct". При необходимости она может быть перемещена или удалена.
            this.typesProductTableAdapter.Fill(this.dEMOExam25DataSet.TypesProduct);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            typesProductBindingSource.AddNew();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            typesProductBindingSource.RemoveCurrent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.typesProductBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
