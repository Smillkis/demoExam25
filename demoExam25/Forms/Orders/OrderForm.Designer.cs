namespace demoExam25.Forms.Orders
{
    partial class OrderForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label quantityLabel;
            System.Windows.Forms.Label dataOfSaleLabel;
            System.Windows.Forms.Label iDPartnerLabel;
            System.Windows.Forms.Label iDStatusPredoplatLabel;
            System.Windows.Forms.Label datePredoplatLabel;
            System.Windows.Forms.Label dateFullOplataLabel;
            System.Windows.Forms.Label prichinaOtmenaLabel;
            System.Windows.Forms.Label iDStatusOrderLabel;
            System.Windows.Forms.Label iDEmployeeLabel;
            System.Windows.Forms.Label iDOrderLabel;
            System.Windows.Forms.Label iDProductLabel;
            System.Windows.Forms.Label quantityLabel1;
            System.Windows.Forms.Label unitPriceLabel;
            System.Windows.Forms.Label plannedProctionDateLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderForm));
            this.dEMOExam25DataSet = new demoExam25.DEMOExam25DataSet();
            this.ordersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ordersTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.OrdersTableAdapter();
            this.tableAdapterManager = new demoExam25.DEMOExam25DataSetTableAdapters.TableAdapterManager();
            this.employeesTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.EmployeesTableAdapter();
            this.orderItemsTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.OrderItemsTableAdapter();
            this.partnersTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.PartnersTableAdapter();
            this.productsTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.ProductsTableAdapter();
            this.statusPredoplatsTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.StatusPredoplatsTableAdapter();
            this.statutsOrderTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.StatutsOrderTableAdapter();
            this.ordersBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ordersBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.ordersDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.partnersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.statusPredoplatsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.statutsOrderBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.employeesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quantityTextBox = new System.Windows.Forms.TextBox();
            this.dataOfSaleDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.iDPartnerComboBox = new System.Windows.Forms.ComboBox();
            this.iDStatusPredoplatComboBox = new System.Windows.Forms.ComboBox();
            this.datePredoplatDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.dateFullOplataDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.prichinaOtmenaTextBox = new System.Windows.Forms.TextBox();
            this.iDStatusOrderComboBox = new System.Windows.Forms.ComboBox();
            this.iDEmployeeComboBox = new System.Windows.Forms.ComboBox();
            this.orderItemsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.orderItemsDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.iDOrderComboBox = new System.Windows.Forms.ComboBox();
            this.iDProductComboBox = new System.Windows.Forms.ComboBox();
            this.quantityTextBox1 = new System.Windows.Forms.TextBox();
            this.unitPriceTextBox = new System.Windows.Forms.TextBox();
            this.plannedProctionDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.button7 = new System.Windows.Forms.Button();
            quantityLabel = new System.Windows.Forms.Label();
            dataOfSaleLabel = new System.Windows.Forms.Label();
            iDPartnerLabel = new System.Windows.Forms.Label();
            iDStatusPredoplatLabel = new System.Windows.Forms.Label();
            datePredoplatLabel = new System.Windows.Forms.Label();
            dateFullOplataLabel = new System.Windows.Forms.Label();
            prichinaOtmenaLabel = new System.Windows.Forms.Label();
            iDStatusOrderLabel = new System.Windows.Forms.Label();
            iDEmployeeLabel = new System.Windows.Forms.Label();
            iDOrderLabel = new System.Windows.Forms.Label();
            iDProductLabel = new System.Windows.Forms.Label();
            quantityLabel1 = new System.Windows.Forms.Label();
            unitPriceLabel = new System.Windows.Forms.Label();
            plannedProctionDateLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dEMOExam25DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingNavigator)).BeginInit();
            this.ordersBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.partnersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusPredoplatsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statutsOrderBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderItemsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderItemsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // quantityLabel
            // 
            quantityLabel.AutoSize = true;
            quantityLabel.Location = new System.Drawing.Point(46, 360);
            quantityLabel.Name = "quantityLabel";
            quantityLabel.Size = new System.Drawing.Size(81, 17);
            quantityLabel.TabIndex = 2;
            quantityLabel.Text = "Количество:";
            // 
            // dataOfSaleLabel
            // 
            dataOfSaleLabel.AutoSize = true;
            dataOfSaleLabel.Location = new System.Drawing.Point(46, 408);
            dataOfSaleLabel.Name = "dataOfSaleLabel";
            dataOfSaleLabel.Size = new System.Drawing.Size(82, 17);
            dataOfSaleLabel.TabIndex = 4;
            dataOfSaleLabel.Text = "Дата заказа:";
            // 
            // iDPartnerLabel
            // 
            iDPartnerLabel.AutoSize = true;
            iDPartnerLabel.Location = new System.Drawing.Point(69, 457);
            iDPartnerLabel.Name = "iDPartnerLabel";
            iDPartnerLabel.Size = new System.Drawing.Size(62, 17);
            iDPartnerLabel.TabIndex = 6;
            iDPartnerLabel.Text = "Партнер:";
            // 
            // iDStatusPredoplatLabel
            // 
            iDStatusPredoplatLabel.AutoSize = true;
            iDStatusPredoplatLabel.Location = new System.Drawing.Point(9, 510);
            iDStatusPredoplatLabel.Name = "iDStatusPredoplatLabel";
            iDStatusPredoplatLabel.Size = new System.Drawing.Size(124, 17);
            iDStatusPredoplatLabel.TabIndex = 8;
            iDStatusPredoplatLabel.Text = "Статус предоплаты:";
            // 
            // datePredoplatLabel
            // 
            datePredoplatLabel.AutoSize = true;
            datePredoplatLabel.Location = new System.Drawing.Point(24, 557);
            datePredoplatLabel.Name = "datePredoplatLabel";
            datePredoplatLabel.Size = new System.Drawing.Size(107, 34);
            datePredoplatLabel.TabIndex = 10;
            datePredoplatLabel.Text = "Дата получения \r\nпредоплаты:";
            // 
            // dateFullOplataLabel
            // 
            dateFullOplataLabel.AutoSize = true;
            dateFullOplataLabel.Location = new System.Drawing.Point(324, 557);
            dateFullOplataLabel.Name = "dateFullOplataLabel";
            dateFullOplataLabel.Size = new System.Drawing.Size(103, 34);
            dateFullOplataLabel.TabIndex = 12;
            dateFullOplataLabel.Text = "Дата получение\r\nполной оплаты:";
            // 
            // prichinaOtmenaLabel
            // 
            prichinaOtmenaLabel.AutoSize = true;
            prichinaOtmenaLabel.Location = new System.Drawing.Point(321, 312);
            prichinaOtmenaLabel.Name = "prichinaOtmenaLabel";
            prichinaOtmenaLabel.Size = new System.Drawing.Size(112, 17);
            prichinaOtmenaLabel.TabIndex = 14;
            prichinaOtmenaLabel.Text = "Причина отмены:";
            // 
            // iDStatusOrderLabel
            // 
            iDStatusOrderLabel.AutoSize = true;
            iDStatusOrderLabel.Location = new System.Drawing.Point(79, 312);
            iDStatusOrderLabel.Name = "iDStatusOrderLabel";
            iDStatusOrderLabel.Size = new System.Drawing.Size(48, 17);
            iDStatusOrderLabel.TabIndex = 16;
            iDStatusOrderLabel.Text = "Статус:";
            // 
            // iDEmployeeLabel
            // 
            iDEmployeeLabel.AutoSize = true;
            iDEmployeeLabel.Location = new System.Drawing.Point(337, 457);
            iDEmployeeLabel.Name = "iDEmployeeLabel";
            iDEmployeeLabel.Size = new System.Drawing.Size(75, 17);
            iDEmployeeLabel.TabIndex = 18;
            iDEmployeeLabel.Text = "Менеджер:";
            // 
            // iDOrderLabel
            // 
            iDOrderLabel.AutoSize = true;
            iDOrderLabel.Location = new System.Drawing.Point(684, 674);
            iDOrderLabel.Name = "iDOrderLabel";
            iDOrderLabel.Size = new System.Drawing.Size(96, 17);
            iDOrderLabel.TabIndex = 22;
            iDOrderLabel.Text = "Номер заявки:";
            // 
            // iDProductLabel
            // 
            iDProductLabel.AutoSize = true;
            iDProductLabel.Location = new System.Drawing.Point(704, 710);
            iDProductLabel.Name = "iDProductLabel";
            iDProductLabel.Size = new System.Drawing.Size(76, 17);
            iDProductLabel.TabIndex = 24;
            iDProductLabel.Text = "Продукция:";
            // 
            // quantityLabel1
            // 
            quantityLabel1.AutoSize = true;
            quantityLabel1.Location = new System.Drawing.Point(699, 748);
            quantityLabel1.Name = "quantityLabel1";
            quantityLabel1.Size = new System.Drawing.Size(81, 17);
            quantityLabel1.TabIndex = 26;
            quantityLabel1.Text = "Количество:";
            // 
            // unitPriceLabel
            // 
            unitPriceLabel.AutoSize = true;
            unitPriceLabel.Location = new System.Drawing.Point(699, 785);
            unitPriceLabel.Name = "unitPriceLabel";
            unitPriceLabel.Size = new System.Drawing.Size(80, 17);
            unitPriceLabel.TabIndex = 28;
            unitPriceLabel.Text = "Цена за ед.:";
            // 
            // plannedProctionDateLabel
            // 
            plannedProctionDateLabel.AutoSize = true;
            plannedProctionDateLabel.Location = new System.Drawing.Point(683, 822);
            plannedProctionDateLabel.Name = "plannedProctionDateLabel";
            plannedProctionDateLabel.Size = new System.Drawing.Size(97, 34);
            plannedProctionDateLabel.TabIndex = 30;
            plannedProctionDateLabel.Text = "Плановая дата\r\nпроиводства:";
            // 
            // dEMOExam25DataSet
            // 
            this.dEMOExam25DataSet.DataSetName = "DEMOExam25DataSet";
            this.dEMOExam25DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ordersBindingSource
            // 
            this.ordersBindingSource.DataMember = "Orders";
            this.ordersBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // ordersTableAdapter
            // 
            this.ordersTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ClassProductTableAdapter = null;
            this.tableAdapterManager.DeliveryTableAdapter = null;
            this.tableAdapterManager.EmployeesTableAdapter = this.employeesTableAdapter;
            this.tableAdapterManager.HistorySalesPartnerTableAdapter = null;
            this.tableAdapterManager.MaterialsTableAdapter = null;
            this.tableAdapterManager.OrderItemsTableAdapter = this.orderItemsTableAdapter;
            this.tableAdapterManager.OrdersTableAdapter = this.ordersTableAdapter;
            this.tableAdapterManager.PartnersTableAdapter = this.partnersTableAdapter;
            this.tableAdapterManager.ProductionTableAdapter = null;
            this.tableAdapterManager.ProductMaterialsTableAdapter = null;
            this.tableAdapterManager.ProductsTableAdapter = this.productsTableAdapter;
            this.tableAdapterManager.RolesTableAdapter = null;
            this.tableAdapterManager.StatusPredoplatsTableAdapter = this.statusPredoplatsTableAdapter;
            this.tableAdapterManager.StatutsOrderTableAdapter = this.statutsOrderTableAdapter;
            this.tableAdapterManager.StatutsProductionTableAdapter = null;
            this.tableAdapterManager.StockFinishedProductTableAdapter = null;
            this.tableAdapterManager.SuppliersTableAdapter = null;
            this.tableAdapterManager.TypesDeliveryTableAdapter = null;
            this.tableAdapterManager.TypesMaterialTableAdapter = null;
            this.tableAdapterManager.TypesOrgTableAdapter = null;
            this.tableAdapterManager.TypesProductTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = demoExam25.DEMOExam25DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // employeesTableAdapter
            // 
            this.employeesTableAdapter.ClearBeforeFill = true;
            // 
            // orderItemsTableAdapter
            // 
            this.orderItemsTableAdapter.ClearBeforeFill = true;
            // 
            // partnersTableAdapter
            // 
            this.partnersTableAdapter.ClearBeforeFill = true;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // statusPredoplatsTableAdapter
            // 
            this.statusPredoplatsTableAdapter.ClearBeforeFill = true;
            // 
            // statutsOrderTableAdapter
            // 
            this.statutsOrderTableAdapter.ClearBeforeFill = true;
            // 
            // ordersBindingNavigator
            // 
            this.ordersBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.ordersBindingNavigator.BindingSource = this.ordersBindingSource;
            this.ordersBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.ordersBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.ordersBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.ordersBindingNavigatorSaveItem});
            this.ordersBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.ordersBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.ordersBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.ordersBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.ordersBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.ordersBindingNavigator.Name = "ordersBindingNavigator";
            this.ordersBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.ordersBindingNavigator.Size = new System.Drawing.Size(1084, 25);
            this.ordersBindingNavigator.TabIndex = 0;
            this.ordersBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // ordersBindingNavigatorSaveItem
            // 
            this.ordersBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ordersBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("ordersBindingNavigatorSaveItem.Image")));
            this.ordersBindingNavigatorSaveItem.Name = "ordersBindingNavigatorSaveItem";
            this.ordersBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.ordersBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.ordersBindingNavigatorSaveItem.Click += new System.EventHandler(this.ordersBindingNavigatorSaveItem_Click);
            // 
            // ordersDataGridView
            // 
            this.ordersDataGridView.AutoGenerateColumns = false;
            this.ordersDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.ordersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ordersDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10});
            this.ordersDataGridView.DataSource = this.ordersBindingSource;
            this.ordersDataGridView.Location = new System.Drawing.Point(12, 69);
            this.ordersDataGridView.Name = "ordersDataGridView";
            this.ordersDataGridView.Size = new System.Drawing.Size(1043, 220);
            this.ordersDataGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "IDOrder";
            this.dataGridViewTextBoxColumn1.HeaderText = "Номер заказа";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Quantity";
            this.dataGridViewTextBoxColumn2.HeaderText = "Количество";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "DataOfSale";
            this.dataGridViewTextBoxColumn3.HeaderText = "Дата";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "IDPartner";
            this.dataGridViewTextBoxColumn4.DataSource = this.partnersBindingSource;
            this.dataGridViewTextBoxColumn4.DisplayMember = "NamePartner";
            this.dataGridViewTextBoxColumn4.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn4.HeaderText = "Партнер";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn4.ValueMember = "IDPartner";
            // 
            // partnersBindingSource
            // 
            this.partnersBindingSource.DataMember = "Partners";
            this.partnersBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "IDStatusPredoplat";
            this.dataGridViewTextBoxColumn5.DataSource = this.statusPredoplatsBindingSource;
            this.dataGridViewTextBoxColumn5.DisplayMember = "NameStatusPredoplat";
            this.dataGridViewTextBoxColumn5.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn5.HeaderText = "Статус предоплаты";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn5.ValueMember = "IDStatusPredoplat";
            // 
            // statusPredoplatsBindingSource
            // 
            this.statusPredoplatsBindingSource.DataMember = "StatusPredoplats";
            this.statusPredoplatsBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "DatePredoplat";
            this.dataGridViewTextBoxColumn6.HeaderText = "Дата получения предоплаты";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "DateFullOplata";
            this.dataGridViewTextBoxColumn7.HeaderText = "Дата получения полной предоплаты";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "PrichinaOtmena";
            this.dataGridViewTextBoxColumn8.HeaderText = "Причина отмены";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "IDStatusOrder";
            this.dataGridViewTextBoxColumn9.DataSource = this.statutsOrderBindingSource;
            this.dataGridViewTextBoxColumn9.DisplayMember = "NameStatusOrder";
            this.dataGridViewTextBoxColumn9.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn9.HeaderText = "Статус";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn9.ValueMember = "IDStatusOrder";
            // 
            // statutsOrderBindingSource
            // 
            this.statutsOrderBindingSource.DataMember = "StatutsOrder";
            this.statutsOrderBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "IDEmployee";
            this.dataGridViewTextBoxColumn10.DataSource = this.employeesBindingSource;
            this.dataGridViewTextBoxColumn10.DisplayMember = "FIO";
            this.dataGridViewTextBoxColumn10.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn10.HeaderText = "Менеджер";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn10.ValueMember = "IDEmployee";
            // 
            // employeesBindingSource
            // 
            this.employeesBindingSource.DataMember = "Employees";
            this.employeesBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // quantityTextBox
            // 
            this.quantityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ordersBindingSource, "Quantity", true));
            this.quantityTextBox.Location = new System.Drawing.Point(139, 357);
            this.quantityTextBox.Name = "quantityTextBox";
            this.quantityTextBox.Size = new System.Drawing.Size(161, 25);
            this.quantityTextBox.TabIndex = 3;
            // 
            // dataOfSaleDateTimePicker
            // 
            this.dataOfSaleDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.ordersBindingSource, "DataOfSale", true));
            this.dataOfSaleDateTimePicker.Location = new System.Drawing.Point(139, 402);
            this.dataOfSaleDateTimePicker.Name = "dataOfSaleDateTimePicker";
            this.dataOfSaleDateTimePicker.Size = new System.Drawing.Size(161, 25);
            this.dataOfSaleDateTimePicker.TabIndex = 5;
            // 
            // iDPartnerComboBox
            // 
            this.iDPartnerComboBox.CausesValidation = false;
            this.iDPartnerComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ordersBindingSource, "IDPartner", true));
            this.iDPartnerComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.ordersBindingSource, "IDPartner", true));
            this.iDPartnerComboBox.DataSource = this.partnersBindingSource;
            this.iDPartnerComboBox.DisplayMember = "NamePartner";
            this.iDPartnerComboBox.FormattingEnabled = true;
            this.iDPartnerComboBox.Location = new System.Drawing.Point(139, 454);
            this.iDPartnerComboBox.Name = "iDPartnerComboBox";
            this.iDPartnerComboBox.Size = new System.Drawing.Size(161, 25);
            this.iDPartnerComboBox.TabIndex = 7;
            this.iDPartnerComboBox.ValueMember = "IDPartner";
            // 
            // iDStatusPredoplatComboBox
            // 
            this.iDStatusPredoplatComboBox.CausesValidation = false;
            this.iDStatusPredoplatComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ordersBindingSource, "IDStatusPredoplat", true));
            this.iDStatusPredoplatComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.ordersBindingSource, "IDStatusPredoplat", true));
            this.iDStatusPredoplatComboBox.DataSource = this.statusPredoplatsBindingSource;
            this.iDStatusPredoplatComboBox.DisplayMember = "NameStatusPredoplat";
            this.iDStatusPredoplatComboBox.FormattingEnabled = true;
            this.iDStatusPredoplatComboBox.Location = new System.Drawing.Point(139, 507);
            this.iDStatusPredoplatComboBox.Name = "iDStatusPredoplatComboBox";
            this.iDStatusPredoplatComboBox.Size = new System.Drawing.Size(161, 25);
            this.iDStatusPredoplatComboBox.TabIndex = 9;
            this.iDStatusPredoplatComboBox.ValueMember = "IDStatusPredoplat";
            // 
            // datePredoplatDateTimePicker
            // 
            this.datePredoplatDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.ordersBindingSource, "DatePredoplat", true));
            this.datePredoplatDateTimePicker.Location = new System.Drawing.Point(139, 566);
            this.datePredoplatDateTimePicker.Name = "datePredoplatDateTimePicker";
            this.datePredoplatDateTimePicker.Size = new System.Drawing.Size(161, 25);
            this.datePredoplatDateTimePicker.TabIndex = 11;
            // 
            // dateFullOplataDateTimePicker
            // 
            this.dateFullOplataDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.ordersBindingSource, "DateFullOplata", true));
            this.dateFullOplataDateTimePicker.Location = new System.Drawing.Point(439, 566);
            this.dateFullOplataDateTimePicker.Name = "dateFullOplataDateTimePicker";
            this.dateFullOplataDateTimePicker.Size = new System.Drawing.Size(161, 25);
            this.dateFullOplataDateTimePicker.TabIndex = 13;
            // 
            // prichinaOtmenaTextBox
            // 
            this.prichinaOtmenaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ordersBindingSource, "PrichinaOtmena", true));
            this.prichinaOtmenaTextBox.Location = new System.Drawing.Point(439, 309);
            this.prichinaOtmenaTextBox.Name = "prichinaOtmenaTextBox";
            this.prichinaOtmenaTextBox.Size = new System.Drawing.Size(161, 25);
            this.prichinaOtmenaTextBox.TabIndex = 15;
            // 
            // iDStatusOrderComboBox
            // 
            this.iDStatusOrderComboBox.CausesValidation = false;
            this.iDStatusOrderComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ordersBindingSource, "IDStatusOrder", true));
            this.iDStatusOrderComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.ordersBindingSource, "IDStatusOrder", true));
            this.iDStatusOrderComboBox.DataSource = this.statutsOrderBindingSource;
            this.iDStatusOrderComboBox.DisplayMember = "NameStatusOrder";
            this.iDStatusOrderComboBox.FormattingEnabled = true;
            this.iDStatusOrderComboBox.Location = new System.Drawing.Point(139, 309);
            this.iDStatusOrderComboBox.Name = "iDStatusOrderComboBox";
            this.iDStatusOrderComboBox.Size = new System.Drawing.Size(161, 25);
            this.iDStatusOrderComboBox.TabIndex = 17;
            this.iDStatusOrderComboBox.ValueMember = "IDStatusOrder";
            // 
            // iDEmployeeComboBox
            // 
            this.iDEmployeeComboBox.CausesValidation = false;
            this.iDEmployeeComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ordersBindingSource, "IDEmployee", true));
            this.iDEmployeeComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.ordersBindingSource, "IDEmployee", true));
            this.iDEmployeeComboBox.DataSource = this.employeesBindingSource;
            this.iDEmployeeComboBox.DisplayMember = "FIO";
            this.iDEmployeeComboBox.FormattingEnabled = true;
            this.iDEmployeeComboBox.Location = new System.Drawing.Point(429, 454);
            this.iDEmployeeComboBox.Name = "iDEmployeeComboBox";
            this.iDEmployeeComboBox.Size = new System.Drawing.Size(161, 25);
            this.iDEmployeeComboBox.TabIndex = 19;
            this.iDEmployeeComboBox.ValueMember = "IDEmployee";
            // 
            // orderItemsBindingSource
            // 
            this.orderItemsBindingSource.DataMember = "OrderItems";
            this.orderItemsBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // orderItemsDataGridView
            // 
            this.orderItemsDataGridView.AutoGenerateColumns = false;
            this.orderItemsDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.orderItemsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderItemsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14,
            this.dataGridViewTextBoxColumn15,
            this.dataGridViewTextBoxColumn16});
            this.orderItemsDataGridView.DataSource = this.orderItemsBindingSource;
            this.orderItemsDataGridView.Location = new System.Drawing.Point(12, 646);
            this.orderItemsDataGridView.Name = "orderItemsDataGridView";
            this.orderItemsDataGridView.Size = new System.Drawing.Size(643, 289);
            this.orderItemsDataGridView.TabIndex = 20;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "IDOrderItem";
            this.dataGridViewTextBoxColumn11.HeaderText = "Код";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.DataPropertyName = "IDOrder";
            this.dataGridViewTextBoxColumn12.DataSource = this.ordersBindingSource;
            this.dataGridViewTextBoxColumn12.DisplayMember = "IDOrder";
            this.dataGridViewTextBoxColumn12.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn12.HeaderText = "Номер заказа";
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn12.ValueMember = "IDOrder";
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.DataPropertyName = "IDProduct";
            this.dataGridViewTextBoxColumn13.DataSource = this.productsBindingSource;
            this.dataGridViewTextBoxColumn13.DisplayMember = "Article";
            this.dataGridViewTextBoxColumn13.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn13.HeaderText = "Продукция";
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn13.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn13.ValueMember = "IDProduct";
            // 
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "Products";
            this.productsBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.DataPropertyName = "Quantity";
            this.dataGridViewTextBoxColumn14.HeaderText = "Количество";
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.DataPropertyName = "UnitPrice";
            this.dataGridViewTextBoxColumn15.HeaderText = "Цена за ед.";
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            // 
            // dataGridViewTextBoxColumn16
            // 
            this.dataGridViewTextBoxColumn16.DataPropertyName = "PlannedProctionDate";
            this.dataGridViewTextBoxColumn16.HeaderText = "Плановая дата производства";
            this.dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(12, 622);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 21);
            this.label1.TabIndex = 21;
            this.label1.Text = "Состав заявки";
            // 
            // iDOrderComboBox
            // 
            this.iDOrderComboBox.CausesValidation = false;
            this.iDOrderComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderItemsBindingSource, "IDOrder", true));
            this.iDOrderComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.orderItemsBindingSource, "IDOrder", true));
            this.iDOrderComboBox.DataSource = this.ordersBindingSource;
            this.iDOrderComboBox.DisplayMember = "IDOrder";
            this.iDOrderComboBox.FormattingEnabled = true;
            this.iDOrderComboBox.Location = new System.Drawing.Point(786, 671);
            this.iDOrderComboBox.Name = "iDOrderComboBox";
            this.iDOrderComboBox.Size = new System.Drawing.Size(154, 25);
            this.iDOrderComboBox.TabIndex = 23;
            this.iDOrderComboBox.ValueMember = "IDOrder";
            // 
            // iDProductComboBox
            // 
            this.iDProductComboBox.CausesValidation = false;
            this.iDProductComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderItemsBindingSource, "IDProduct", true));
            this.iDProductComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.orderItemsBindingSource, "IDProduct", true));
            this.iDProductComboBox.DataSource = this.productsBindingSource;
            this.iDProductComboBox.DisplayMember = "Article";
            this.iDProductComboBox.FormattingEnabled = true;
            this.iDProductComboBox.Location = new System.Drawing.Point(786, 707);
            this.iDProductComboBox.Name = "iDProductComboBox";
            this.iDProductComboBox.Size = new System.Drawing.Size(154, 25);
            this.iDProductComboBox.TabIndex = 25;
            this.iDProductComboBox.ValueMember = "IDProduct";
            // 
            // quantityTextBox1
            // 
            this.quantityTextBox1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderItemsBindingSource, "Quantity", true));
            this.quantityTextBox1.Location = new System.Drawing.Point(786, 745);
            this.quantityTextBox1.Name = "quantityTextBox1";
            this.quantityTextBox1.Size = new System.Drawing.Size(154, 25);
            this.quantityTextBox1.TabIndex = 27;
            // 
            // unitPriceTextBox
            // 
            this.unitPriceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderItemsBindingSource, "UnitPrice", true));
            this.unitPriceTextBox.Location = new System.Drawing.Point(786, 782);
            this.unitPriceTextBox.Name = "unitPriceTextBox";
            this.unitPriceTextBox.Size = new System.Drawing.Size(154, 25);
            this.unitPriceTextBox.TabIndex = 29;
            // 
            // plannedProctionDateDateTimePicker
            // 
            this.plannedProctionDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.orderItemsBindingSource, "PlannedProctionDate", true));
            this.plannedProctionDateDateTimePicker.Location = new System.Drawing.Point(786, 831);
            this.plannedProctionDateDateTimePicker.Name = "plannedProctionDateDateTimePicker";
            this.plannedProctionDateDateTimePicker.Size = new System.Drawing.Size(154, 25);
            this.plannedProctionDateDateTimePicker.TabIndex = 31;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button1.Location = new System.Drawing.Point(686, 312);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(146, 36);
            this.button1.TabIndex = 32;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button2.Location = new System.Drawing.Point(687, 360);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(146, 36);
            this.button2.TabIndex = 33;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button3.Location = new System.Drawing.Point(687, 408);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(146, 36);
            this.button3.TabIndex = 34;
            this.button3.Text = "Сохранить";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button4.Location = new System.Drawing.Point(769, 918);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(146, 36);
            this.button4.TabIndex = 37;
            this.button4.Text = "Сохранить";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button5.Location = new System.Drawing.Point(852, 876);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(146, 36);
            this.button5.TabIndex = 36;
            this.button5.Text = "Удалить";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button6.Location = new System.Drawing.Point(686, 876);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(146, 36);
            this.button6.TabIndex = 35;
            this.button6.Text = "Добавить";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.linkLabel1.Location = new System.Drawing.Point(941, 309);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(114, 20);
            this.linkLabel1.TabIndex = 38;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Статусы заявок";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button7.Location = new System.Drawing.Point(12, 28);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(146, 36);
            this.button7.TabIndex = 39;
            this.button7.Text = "Назад";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // OrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1084, 965);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(plannedProctionDateLabel);
            this.Controls.Add(this.plannedProctionDateDateTimePicker);
            this.Controls.Add(unitPriceLabel);
            this.Controls.Add(this.unitPriceTextBox);
            this.Controls.Add(quantityLabel1);
            this.Controls.Add(this.quantityTextBox1);
            this.Controls.Add(iDProductLabel);
            this.Controls.Add(this.iDProductComboBox);
            this.Controls.Add(iDOrderLabel);
            this.Controls.Add(this.iDOrderComboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.orderItemsDataGridView);
            this.Controls.Add(iDEmployeeLabel);
            this.Controls.Add(this.iDEmployeeComboBox);
            this.Controls.Add(iDStatusOrderLabel);
            this.Controls.Add(this.iDStatusOrderComboBox);
            this.Controls.Add(prichinaOtmenaLabel);
            this.Controls.Add(this.prichinaOtmenaTextBox);
            this.Controls.Add(dateFullOplataLabel);
            this.Controls.Add(this.dateFullOplataDateTimePicker);
            this.Controls.Add(datePredoplatLabel);
            this.Controls.Add(this.datePredoplatDateTimePicker);
            this.Controls.Add(iDStatusPredoplatLabel);
            this.Controls.Add(this.iDStatusPredoplatComboBox);
            this.Controls.Add(iDPartnerLabel);
            this.Controls.Add(this.iDPartnerComboBox);
            this.Controls.Add(dataOfSaleLabel);
            this.Controls.Add(this.dataOfSaleDateTimePicker);
            this.Controls.Add(quantityLabel);
            this.Controls.Add(this.quantityTextBox);
            this.Controls.Add(this.ordersDataGridView);
            this.Controls.Add(this.ordersBindingNavigator);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "OrderForm";
            this.Text = "Заказы";
            this.Load += new System.EventHandler(this.OrderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dEMOExam25DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingNavigator)).EndInit();
            this.ordersBindingNavigator.ResumeLayout(false);
            this.ordersBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.partnersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusPredoplatsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statutsOrderBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderItemsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderItemsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DEMOExam25DataSet dEMOExam25DataSet;
        private System.Windows.Forms.BindingSource ordersBindingSource;
        private DEMOExam25DataSetTableAdapters.OrdersTableAdapter ordersTableAdapter;
        private DEMOExam25DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator ordersBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton ordersBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView ordersDataGridView;
        private System.Windows.Forms.TextBox quantityTextBox;
        private System.Windows.Forms.DateTimePicker dataOfSaleDateTimePicker;
        private System.Windows.Forms.ComboBox iDPartnerComboBox;
        private System.Windows.Forms.ComboBox iDStatusPredoplatComboBox;
        private System.Windows.Forms.DateTimePicker datePredoplatDateTimePicker;
        private System.Windows.Forms.DateTimePicker dateFullOplataDateTimePicker;
        private System.Windows.Forms.TextBox prichinaOtmenaTextBox;
        private System.Windows.Forms.ComboBox iDStatusOrderComboBox;
        private System.Windows.Forms.ComboBox iDEmployeeComboBox;
        private DEMOExam25DataSetTableAdapters.StatutsOrderTableAdapter statutsOrderTableAdapter;
        private System.Windows.Forms.BindingSource statutsOrderBindingSource;
        private DEMOExam25DataSetTableAdapters.PartnersTableAdapter partnersTableAdapter;
        private System.Windows.Forms.BindingSource partnersBindingSource;
        private DEMOExam25DataSetTableAdapters.StatusPredoplatsTableAdapter statusPredoplatsTableAdapter;
        private System.Windows.Forms.BindingSource statusPredoplatsBindingSource;
        private DEMOExam25DataSetTableAdapters.EmployeesTableAdapter employeesTableAdapter;
        private System.Windows.Forms.BindingSource employeesBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn10;
        private DEMOExam25DataSetTableAdapters.OrderItemsTableAdapter orderItemsTableAdapter;
        private System.Windows.Forms.BindingSource orderItemsBindingSource;
        private System.Windows.Forms.DataGridView orderItemsDataGridView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox iDOrderComboBox;
        private System.Windows.Forms.ComboBox iDProductComboBox;
        private System.Windows.Forms.TextBox quantityTextBox1;
        private System.Windows.Forms.TextBox unitPriceTextBox;
        private System.Windows.Forms.DateTimePicker plannedProctionDateDateTimePicker;
        private DEMOExam25DataSetTableAdapters.ProductsTableAdapter productsTableAdapter;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button button7;
    }
}