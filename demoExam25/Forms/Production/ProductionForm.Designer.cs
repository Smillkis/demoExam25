namespace demoExam25.Forms.Production
{
    partial class ProductionForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductionForm));
            System.Windows.Forms.Label iDOrderItemLabel;
            System.Windows.Forms.Label iDProductLabel;
            System.Windows.Forms.Label iDStatusProductionLabel;
            System.Windows.Forms.Label quantityProducedLabel;
            System.Windows.Forms.Label startDateLabel;
            System.Windows.Forms.Label endDateLabel;
            this.dEMOExam25DataSet = new demoExam25.DEMOExam25DataSet();
            this.productionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productionTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.ProductionTableAdapter();
            this.tableAdapterManager = new demoExam25.DEMOExam25DataSetTableAdapters.TableAdapterManager();
            this.productionBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.productionBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.productionDataGridView = new System.Windows.Forms.DataGridView();
            this.iDOrderItemComboBox = new System.Windows.Forms.ComboBox();
            this.iDProductComboBox = new System.Windows.Forms.ComboBox();
            this.iDStatusProductionComboBox = new System.Windows.Forms.ComboBox();
            this.quantityProducedTextBox = new System.Windows.Forms.TextBox();
            this.startDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.endDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.orderItemsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.orderItemsTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.OrderItemsTableAdapter();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productsTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.ProductsTableAdapter();
            this.statutsProductionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.statutsProductionTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.StatutsProductionTableAdapter();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.button4 = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            iDOrderItemLabel = new System.Windows.Forms.Label();
            iDProductLabel = new System.Windows.Forms.Label();
            iDStatusProductionLabel = new System.Windows.Forms.Label();
            quantityProducedLabel = new System.Windows.Forms.Label();
            startDateLabel = new System.Windows.Forms.Label();
            endDateLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dEMOExam25DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingNavigator)).BeginInit();
            this.productionBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productionDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderItemsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statutsProductionBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dEMOExam25DataSet
            // 
            this.dEMOExam25DataSet.DataSetName = "DEMOExam25DataSet";
            this.dEMOExam25DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // productionBindingSource
            // 
            this.productionBindingSource.DataMember = "Production";
            this.productionBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // productionTableAdapter
            // 
            this.productionTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ClassProductTableAdapter = null;
            this.tableAdapterManager.DeliveryTableAdapter = null;
            this.tableAdapterManager.EmployeesTableAdapter = null;
            this.tableAdapterManager.HistorySalesPartnerTableAdapter = null;
            this.tableAdapterManager.MaterialsTableAdapter = null;
            this.tableAdapterManager.OrderItemsTableAdapter = this.orderItemsTableAdapter;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.PartnersTableAdapter = null;
            this.tableAdapterManager.ProductionTableAdapter = this.productionTableAdapter;
            this.tableAdapterManager.ProductMaterialsTableAdapter = null;
            this.tableAdapterManager.ProductsTableAdapter = this.productsTableAdapter;
            this.tableAdapterManager.RolesTableAdapter = null;
            this.tableAdapterManager.StatusPredoplatsTableAdapter = null;
            this.tableAdapterManager.StatutsOrderTableAdapter = null;
            this.tableAdapterManager.StatutsProductionTableAdapter = this.statutsProductionTableAdapter;
            this.tableAdapterManager.StockFinishedProductTableAdapter = null;
            this.tableAdapterManager.SuppliersTableAdapter = null;
            this.tableAdapterManager.TypesDeliveryTableAdapter = null;
            this.tableAdapterManager.TypesMaterialTableAdapter = null;
            this.tableAdapterManager.TypesOrgTableAdapter = null;
            this.tableAdapterManager.TypesProductTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = demoExam25.DEMOExam25DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // productionBindingNavigator
            // 
            this.productionBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.productionBindingNavigator.BindingSource = this.productionBindingSource;
            this.productionBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.productionBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.productionBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.productionBindingNavigatorSaveItem});
            this.productionBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.productionBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.productionBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.productionBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.productionBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.productionBindingNavigator.Name = "productionBindingNavigator";
            this.productionBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.productionBindingNavigator.Size = new System.Drawing.Size(776, 25);
            this.productionBindingNavigator.TabIndex = 0;
            this.productionBindingNavigator.Text = "bindingNavigator1";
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
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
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
            // productionBindingNavigatorSaveItem
            // 
            this.productionBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.productionBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("productionBindingNavigatorSaveItem.Image")));
            this.productionBindingNavigatorSaveItem.Name = "productionBindingNavigatorSaveItem";
            this.productionBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.productionBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.productionBindingNavigatorSaveItem.Click += new System.EventHandler(this.productionBindingNavigatorSaveItem_Click);
            // 
            // productionDataGridView
            // 
            this.productionDataGridView.AutoGenerateColumns = false;
            this.productionDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.productionDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productionDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7});
            this.productionDataGridView.DataSource = this.productionBindingSource;
            this.productionDataGridView.Location = new System.Drawing.Point(12, 38);
            this.productionDataGridView.Name = "productionDataGridView";
            this.productionDataGridView.Size = new System.Drawing.Size(744, 220);
            this.productionDataGridView.TabIndex = 1;
            // 
            // iDOrderItemLabel
            // 
            iDOrderItemLabel.AutoSize = true;
            iDOrderItemLabel.Location = new System.Drawing.Point(22, 271);
            iDOrderItemLabel.Name = "iDOrderItemLabel";
            iDOrderItemLabel.Size = new System.Drawing.Size(101, 34);
            iDOrderItemLabel.TabIndex = 2;
            iDOrderItemLabel.Text = "Номер\r\nсостава заявки:";
            iDOrderItemLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // iDOrderItemComboBox
            // 
            this.iDOrderItemComboBox.CausesValidation = false;
            this.iDOrderItemComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "IDOrderItem", true));
            this.iDOrderItemComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productionBindingSource, "IDOrderItem", true));
            this.iDOrderItemComboBox.DataSource = this.orderItemsBindingSource;
            this.iDOrderItemComboBox.DisplayMember = "IDOrderItem";
            this.iDOrderItemComboBox.FormattingEnabled = true;
            this.iDOrderItemComboBox.Location = new System.Drawing.Point(129, 280);
            this.iDOrderItemComboBox.Name = "iDOrderItemComboBox";
            this.iDOrderItemComboBox.Size = new System.Drawing.Size(154, 25);
            this.iDOrderItemComboBox.TabIndex = 3;
            this.iDOrderItemComboBox.ValueMember = "IDOrderItem";
            // 
            // iDProductLabel
            // 
            iDProductLabel.AutoSize = true;
            iDProductLabel.Location = new System.Drawing.Point(47, 329);
            iDProductLabel.Name = "iDProductLabel";
            iDProductLabel.Size = new System.Drawing.Size(76, 17);
            iDProductLabel.TabIndex = 4;
            iDProductLabel.Text = "Продукция:";
            // 
            // iDProductComboBox
            // 
            this.iDProductComboBox.CausesValidation = false;
            this.iDProductComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "IDProduct", true));
            this.iDProductComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productionBindingSource, "IDProduct", true));
            this.iDProductComboBox.DataSource = this.productsBindingSource;
            this.iDProductComboBox.DisplayMember = "Article";
            this.iDProductComboBox.FormattingEnabled = true;
            this.iDProductComboBox.Location = new System.Drawing.Point(129, 326);
            this.iDProductComboBox.Name = "iDProductComboBox";
            this.iDProductComboBox.Size = new System.Drawing.Size(154, 25);
            this.iDProductComboBox.TabIndex = 5;
            this.iDProductComboBox.ValueMember = "IDProduct";
            // 
            // iDStatusProductionLabel
            // 
            iDStatusProductionLabel.AutoSize = true;
            iDStatusProductionLabel.Location = new System.Drawing.Point(75, 376);
            iDStatusProductionLabel.Name = "iDStatusProductionLabel";
            iDStatusProductionLabel.Size = new System.Drawing.Size(48, 17);
            iDStatusProductionLabel.TabIndex = 6;
            iDStatusProductionLabel.Text = "Статус:";
            // 
            // iDStatusProductionComboBox
            // 
            this.iDStatusProductionComboBox.CausesValidation = false;
            this.iDStatusProductionComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "IDStatusProduction", true));
            this.iDStatusProductionComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productionBindingSource, "IDStatusProduction", true));
            this.iDStatusProductionComboBox.DataSource = this.statutsProductionBindingSource;
            this.iDStatusProductionComboBox.DisplayMember = "NameStatusProduction";
            this.iDStatusProductionComboBox.FormattingEnabled = true;
            this.iDStatusProductionComboBox.Location = new System.Drawing.Point(129, 373);
            this.iDStatusProductionComboBox.Name = "iDStatusProductionComboBox";
            this.iDStatusProductionComboBox.Size = new System.Drawing.Size(154, 25);
            this.iDStatusProductionComboBox.TabIndex = 7;
            this.iDStatusProductionComboBox.ValueMember = "IDStatusProduction";
            // 
            // quantityProducedLabel
            // 
            quantityProducedLabel.AutoSize = true;
            quantityProducedLabel.Location = new System.Drawing.Point(289, 271);
            quantityProducedLabel.Name = "quantityProducedLabel";
            quantityProducedLabel.Size = new System.Drawing.Size(110, 34);
            quantityProducedLabel.TabIndex = 8;
            quantityProducedLabel.Text = "Количество\r\nпроизведенного:";
            quantityProducedLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // quantityProducedTextBox
            // 
            this.quantityProducedTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "QuantityProduced", true));
            this.quantityProducedTextBox.Location = new System.Drawing.Point(405, 280);
            this.quantityProducedTextBox.Name = "quantityProducedTextBox";
            this.quantityProducedTextBox.Size = new System.Drawing.Size(155, 25);
            this.quantityProducedTextBox.TabIndex = 9;
            // 
            // startDateLabel
            // 
            startDateLabel.AutoSize = true;
            startDateLabel.Location = new System.Drawing.Point(314, 326);
            startDateLabel.Name = "startDateLabel";
            startDateLabel.Size = new System.Drawing.Size(85, 17);
            startDateLabel.TabIndex = 10;
            startDateLabel.Text = "Дата начала:";
            // 
            // startDateDateTimePicker
            // 
            this.startDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productionBindingSource, "StartDate", true));
            this.startDateDateTimePicker.Location = new System.Drawing.Point(405, 326);
            this.startDateDateTimePicker.Name = "startDateDateTimePicker";
            this.startDateDateTimePicker.Size = new System.Drawing.Size(155, 25);
            this.startDateDateTimePicker.TabIndex = 11;
            // 
            // endDateLabel
            // 
            endDateLabel.AutoSize = true;
            endDateLabel.Location = new System.Drawing.Point(292, 379);
            endDateLabel.Name = "endDateLabel";
            endDateLabel.Size = new System.Drawing.Size(107, 17);
            endDateLabel.TabIndex = 12;
            endDateLabel.Text = "Дата окончания:";
            // 
            // endDateDateTimePicker
            // 
            this.endDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productionBindingSource, "EndDate", true));
            this.endDateDateTimePicker.Location = new System.Drawing.Point(405, 373);
            this.endDateDateTimePicker.Name = "endDateDateTimePicker";
            this.endDateDateTimePicker.Size = new System.Drawing.Size(155, 25);
            this.endDateDateTimePicker.TabIndex = 13;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button3.Location = new System.Drawing.Point(610, 370);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(146, 36);
            this.button3.TabIndex = 37;
            this.button3.Text = "Сохранить";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button2.Location = new System.Drawing.Point(610, 322);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(146, 36);
            this.button2.TabIndex = 36;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button1.Location = new System.Drawing.Point(609, 274);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(146, 36);
            this.button1.TabIndex = 35;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // orderItemsBindingSource
            // 
            this.orderItemsBindingSource.DataMember = "OrderItems";
            this.orderItemsBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // orderItemsTableAdapter
            // 
            this.orderItemsTableAdapter.ClearBeforeFill = true;
            // 
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "Products";
            this.productsBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // statutsProductionBindingSource
            // 
            this.statutsProductionBindingSource.DataMember = "StatutsProduction";
            this.statutsProductionBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // statutsProductionTableAdapter
            // 
            this.statutsProductionTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "IDProduction";
            this.dataGridViewTextBoxColumn1.HeaderText = "Номер производства";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "IDOrderItem";
            this.dataGridViewTextBoxColumn2.DataSource = this.orderItemsBindingSource;
            this.dataGridViewTextBoxColumn2.DisplayMember = "IDOrderItem";
            this.dataGridViewTextBoxColumn2.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn2.HeaderText = "Номер состава заявки";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn2.ValueMember = "IDOrderItem";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "IDProduct";
            this.dataGridViewTextBoxColumn3.DataSource = this.productsBindingSource;
            this.dataGridViewTextBoxColumn3.DisplayMember = "Article";
            this.dataGridViewTextBoxColumn3.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn3.HeaderText = "Продукция";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn3.ValueMember = "IDProduct";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "QuantityProduced";
            this.dataGridViewTextBoxColumn4.HeaderText = "Количество";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "StartDate";
            this.dataGridViewTextBoxColumn5.HeaderText = "Дата начала";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "EndDate";
            this.dataGridViewTextBoxColumn6.HeaderText = "Дата окончания";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "IDStatusProduction";
            this.dataGridViewTextBoxColumn7.DataSource = this.statutsProductionBindingSource;
            this.dataGridViewTextBoxColumn7.DisplayMember = "NameStatusProduction";
            this.dataGridViewTextBoxColumn7.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn7.HeaderText = "Статус";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn7.ValueMember = "IDStatusProduction";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button4.Location = new System.Drawing.Point(12, 421);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(146, 36);
            this.button4.TabIndex = 38;
            this.button4.Text = "Назад";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(577, 443);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(179, 17);
            this.linkLabel1.TabIndex = 39;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Типы статусов производства";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // ProductionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(776, 469);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(endDateLabel);
            this.Controls.Add(this.endDateDateTimePicker);
            this.Controls.Add(startDateLabel);
            this.Controls.Add(this.startDateDateTimePicker);
            this.Controls.Add(quantityProducedLabel);
            this.Controls.Add(this.quantityProducedTextBox);
            this.Controls.Add(iDStatusProductionLabel);
            this.Controls.Add(this.iDStatusProductionComboBox);
            this.Controls.Add(iDProductLabel);
            this.Controls.Add(this.iDProductComboBox);
            this.Controls.Add(iDOrderItemLabel);
            this.Controls.Add(this.iDOrderItemComboBox);
            this.Controls.Add(this.productionDataGridView);
            this.Controls.Add(this.productionBindingNavigator);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ProductionForm";
            this.Text = "Производство";
            this.Load += new System.EventHandler(this.ProductionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dEMOExam25DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingNavigator)).EndInit();
            this.productionBindingNavigator.ResumeLayout(false);
            this.productionBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productionDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderItemsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statutsProductionBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DEMOExam25DataSet dEMOExam25DataSet;
        private System.Windows.Forms.BindingSource productionBindingSource;
        private DEMOExam25DataSetTableAdapters.ProductionTableAdapter productionTableAdapter;
        private DEMOExam25DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator productionBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton productionBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView productionDataGridView;
        private System.Windows.Forms.ComboBox iDOrderItemComboBox;
        private System.Windows.Forms.ComboBox iDProductComboBox;
        private System.Windows.Forms.ComboBox iDStatusProductionComboBox;
        private System.Windows.Forms.TextBox quantityProducedTextBox;
        private System.Windows.Forms.DateTimePicker startDateDateTimePicker;
        private System.Windows.Forms.DateTimePicker endDateDateTimePicker;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private DEMOExam25DataSetTableAdapters.OrderItemsTableAdapter orderItemsTableAdapter;
        private System.Windows.Forms.BindingSource orderItemsBindingSource;
        private DEMOExam25DataSetTableAdapters.ProductsTableAdapter productsTableAdapter;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private DEMOExam25DataSetTableAdapters.StatutsProductionTableAdapter statutsProductionTableAdapter;
        private System.Windows.Forms.BindingSource statutsProductionBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}