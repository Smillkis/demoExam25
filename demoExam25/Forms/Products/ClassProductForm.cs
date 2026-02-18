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
    public partial class ClassProductForm : Form
    {
        public ClassProductForm()
        {
            InitializeComponent();
        }

        private void classProductBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.classProductBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void ClassProductForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.ClassProduct". При необходимости она может быть перемещена или удалена.
            this.classProductTableAdapter.Fill(this.dEMOExam25DataSet.ClassProduct);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            classProductBindingSource.AddNew();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            classProductBindingSource.RemoveCurrent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.classProductBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
