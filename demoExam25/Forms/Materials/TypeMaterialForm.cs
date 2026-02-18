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
    public partial class TypeMaterialForm : Form
    {
        public TypeMaterialForm()
        {
            InitializeComponent();
        }

        private void typesMaterialBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.typesMaterialBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dEMOExam25DataSet);

        }

        private void TypeMaterialForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dEMOExam25DataSet.TypesMaterial". При необходимости она может быть перемещена или удалена.
            this.typesMaterialTableAdapter.Fill(this.dEMOExam25DataSet.TypesMaterial);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            typesMaterialBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            typesMaterialBindingSource.RemoveCurrent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Validate();

            this.typesMaterialBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(dEMOExam25DataSet);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
