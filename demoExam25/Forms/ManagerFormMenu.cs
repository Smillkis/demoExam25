using demoExam25.Forms.Delivery;
using demoExam25.Forms.Materials;
using demoExam25.Forms.Orders;
using demoExam25.Forms.Partners;
using demoExam25.Forms.Production;
using demoExam25.Forms.Products;
using demoExam25.Forms.Suppliers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoExam25.Forms
{
    public partial class ManagerFormMenu : Form
    {
        public ManagerFormMenu()
        {
            InitializeComponent();
        }

        private void ManagerFormMenu_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm();
            orderForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProductionForm productionForm = new ProductionForm();
            productionForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ProductsForm productsForm = new ProductsForm();
            productsForm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PartnersForm partnersForm = new PartnersForm();
            partnersForm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SupplierForm supplierForm = new SupplierForm();
            supplierForm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DeliveryForm deliveryForm = new DeliveryForm();
            deliveryForm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MaterialForm materialForm = new MaterialForm();
            materialForm.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
