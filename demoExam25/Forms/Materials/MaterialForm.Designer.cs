namespace demoExam25.Forms.Materials
{
    partial class MaterialForm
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
            System.Windows.Forms.Label nameMaterialLabel;
            System.Windows.Forms.Label iDSupplierLabel;
            System.Windows.Forms.Label quantityInPackLabel;
            System.Windows.Forms.Label descriptionLabel;
            System.Windows.Forms.Label costLabel;
            System.Windows.Forms.Label iDTypeMaterialLabel;
            System.Windows.Forms.Label skladQuantityLabel;
            System.Windows.Forms.Label iDProductLabel;
            System.Windows.Forms.Label iDMaterialLabel;
            System.Windows.Forms.Label quantityRequiredLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaterialForm));
            this.dEMOExam25DataSet = new demoExam25.DEMOExam25DataSet();
            this.materialsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.materialsTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.MaterialsTableAdapter();
            this.tableAdapterManager = new demoExam25.DEMOExam25DataSetTableAdapters.TableAdapterManager();
            this.productMaterialsTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.ProductMaterialsTableAdapter();
            this.productsTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.ProductsTableAdapter();
            this.suppliersTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.SuppliersTableAdapter();
            this.typesMaterialTableAdapter = new demoExam25.DEMOExam25DataSetTableAdapters.TypesMaterialTableAdapter();
            this.materialsBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.materialsBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.materialsDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.suppliersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.typesMaterialBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameMaterialTextBox = new System.Windows.Forms.TextBox();
            this.iDSupplierComboBox = new System.Windows.Forms.ComboBox();
            this.quantityInPackTextBox = new System.Windows.Forms.TextBox();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.costTextBox = new System.Windows.Forms.TextBox();
            this.iDTypeMaterialComboBox = new System.Windows.Forms.ComboBox();
            this.skladQuantityTextBox = new System.Windows.Forms.TextBox();
            this.productMaterialsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productMaterialsDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iDProductComboBox = new System.Windows.Forms.ComboBox();
            this.iDMaterialComboBox = new System.Windows.Forms.ComboBox();
            this.quantityRequiredTextBox = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            nameMaterialLabel = new System.Windows.Forms.Label();
            iDSupplierLabel = new System.Windows.Forms.Label();
            quantityInPackLabel = new System.Windows.Forms.Label();
            descriptionLabel = new System.Windows.Forms.Label();
            costLabel = new System.Windows.Forms.Label();
            iDTypeMaterialLabel = new System.Windows.Forms.Label();
            skladQuantityLabel = new System.Windows.Forms.Label();
            iDProductLabel = new System.Windows.Forms.Label();
            iDMaterialLabel = new System.Windows.Forms.Label();
            quantityRequiredLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dEMOExam25DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.materialsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.materialsBindingNavigator)).BeginInit();
            this.materialsBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.materialsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.suppliersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.typesMaterialBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productMaterialsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productMaterialsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // nameMaterialLabel
            // 
            nameMaterialLabel.AutoSize = true;
            nameMaterialLabel.Location = new System.Drawing.Point(12, 319);
            nameMaterialLabel.Name = "nameMaterialLabel";
            nameMaterialLabel.Size = new System.Drawing.Size(100, 17);
            nameMaterialLabel.TabIndex = 2;
            nameMaterialLabel.Text = "Наименование:";
            // 
            // iDSupplierLabel
            // 
            iDSupplierLabel.AutoSize = true;
            iDSupplierLabel.Location = new System.Drawing.Point(35, 405);
            iDSupplierLabel.Name = "iDSupplierLabel";
            iDSupplierLabel.Size = new System.Drawing.Size(77, 17);
            iDSupplierLabel.TabIndex = 4;
            iDSupplierLabel.Text = "Поставщик:";
            // 
            // quantityInPackLabel
            // 
            quantityInPackLabel.AutoSize = true;
            quantityInPackLabel.Location = new System.Drawing.Point(255, 319);
            quantityInPackLabel.Name = "quantityInPackLabel";
            quantityInPackLabel.Size = new System.Drawing.Size(150, 17);
            quantityInPackLabel.TabIndex = 6;
            quantityInPackLabel.Text = "Количество в упаковке:";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new System.Drawing.Point(43, 450);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new System.Drawing.Size(69, 17);
            descriptionLabel.TabIndex = 8;
            descriptionLabel.Text = "Описание:";
            // 
            // costLabel
            // 
            costLabel.AutoSize = true;
            costLabel.Location = new System.Drawing.Point(363, 362);
            costLabel.Name = "costLabel";
            costLabel.Size = new System.Drawing.Size(42, 17);
            costLabel.TabIndex = 10;
            costLabel.Text = "Цена:";
            // 
            // iDTypeMaterialLabel
            // 
            iDTypeMaterialLabel.AutoSize = true;
            iDTypeMaterialLabel.Location = new System.Drawing.Point(80, 362);
            iDTypeMaterialLabel.Name = "iDTypeMaterialLabel";
            iDTypeMaterialLabel.Size = new System.Drawing.Size(32, 17);
            iDTypeMaterialLabel.TabIndex = 12;
            iDTypeMaterialLabel.Text = "Тип:";
            // 
            // skladQuantityLabel
            // 
            skladQuantityLabel.AutoSize = true;
            skladQuantityLabel.Location = new System.Drawing.Point(285, 405);
            skladQuantityLabel.Name = "skladQuantityLabel";
            skladQuantityLabel.Size = new System.Drawing.Size(120, 17);
            skladQuantityLabel.TabIndex = 14;
            skladQuantityLabel.Text = "Остаток на складе:";
            // 
            // iDProductLabel
            // 
            iDProductLabel.AutoSize = true;
            iDProductLabel.Location = new System.Drawing.Point(488, 548);
            iDProductLabel.Name = "iDProductLabel";
            iDProductLabel.Size = new System.Drawing.Size(76, 17);
            iDProductLabel.TabIndex = 17;
            iDProductLabel.Text = "Продукция:";
            // 
            // iDMaterialLabel
            // 
            iDMaterialLabel.AutoSize = true;
            iDMaterialLabel.Location = new System.Drawing.Point(493, 589);
            iDMaterialLabel.Name = "iDMaterialLabel";
            iDMaterialLabel.Size = new System.Drawing.Size(71, 17);
            iDMaterialLabel.TabIndex = 19;
            iDMaterialLabel.Text = "Материал:";
            // 
            // quantityRequiredLabel
            // 
            quantityRequiredLabel.AutoSize = true;
            quantityRequiredLabel.Location = new System.Drawing.Point(472, 623);
            quantityRequiredLabel.Name = "quantityRequiredLabel";
            quantityRequiredLabel.Size = new System.Drawing.Size(92, 34);
            quantityRequiredLabel.TabIndex = 21;
            quantityRequiredLabel.Text = "Необходимое\r\nколичество:";
            // 
            // dEMOExam25DataSet
            // 
            this.dEMOExam25DataSet.DataSetName = "DEMOExam25DataSet";
            this.dEMOExam25DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // materialsBindingSource
            // 
            this.materialsBindingSource.DataMember = "Materials";
            this.materialsBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // materialsTableAdapter
            // 
            this.materialsTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ClassProductTableAdapter = null;
            this.tableAdapterManager.DeliveryTableAdapter = null;
            this.tableAdapterManager.EmployeesTableAdapter = null;
            this.tableAdapterManager.HistorySalesPartnerTableAdapter = null;
            this.tableAdapterManager.MaterialsTableAdapter = this.materialsTableAdapter;
            this.tableAdapterManager.OrderItemsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.PartnersTableAdapter = null;
            this.tableAdapterManager.ProductionTableAdapter = null;
            this.tableAdapterManager.ProductMaterialsTableAdapter = this.productMaterialsTableAdapter;
            this.tableAdapterManager.ProductsTableAdapter = this.productsTableAdapter;
            this.tableAdapterManager.RolesTableAdapter = null;
            this.tableAdapterManager.StatusPredoplatsTableAdapter = null;
            this.tableAdapterManager.StatutsOrderTableAdapter = null;
            this.tableAdapterManager.StatutsProductionTableAdapter = null;
            this.tableAdapterManager.StockFinishedProductTableAdapter = null;
            this.tableAdapterManager.SuppliersTableAdapter = this.suppliersTableAdapter;
            this.tableAdapterManager.TypesDeliveryTableAdapter = null;
            this.tableAdapterManager.TypesMaterialTableAdapter = this.typesMaterialTableAdapter;
            this.tableAdapterManager.TypesOrgTableAdapter = null;
            this.tableAdapterManager.TypesProductTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = demoExam25.DEMOExam25DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // productMaterialsTableAdapter
            // 
            this.productMaterialsTableAdapter.ClearBeforeFill = true;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // suppliersTableAdapter
            // 
            this.suppliersTableAdapter.ClearBeforeFill = true;
            // 
            // typesMaterialTableAdapter
            // 
            this.typesMaterialTableAdapter.ClearBeforeFill = true;
            // 
            // materialsBindingNavigator
            // 
            this.materialsBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.materialsBindingNavigator.BindingSource = this.materialsBindingSource;
            this.materialsBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.materialsBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.materialsBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.materialsBindingNavigatorSaveItem});
            this.materialsBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.materialsBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.materialsBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.materialsBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.materialsBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.materialsBindingNavigator.Name = "materialsBindingNavigator";
            this.materialsBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.materialsBindingNavigator.Size = new System.Drawing.Size(874, 25);
            this.materialsBindingNavigator.TabIndex = 0;
            this.materialsBindingNavigator.Text = "bindingNavigator1";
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
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(58, 23);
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
            // materialsBindingNavigatorSaveItem
            // 
            this.materialsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.materialsBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("materialsBindingNavigatorSaveItem.Image")));
            this.materialsBindingNavigatorSaveItem.Name = "materialsBindingNavigatorSaveItem";
            this.materialsBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.materialsBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.materialsBindingNavigatorSaveItem.Click += new System.EventHandler(this.materialsBindingNavigatorSaveItem_Click);
            // 
            // materialsDataGridView
            // 
            this.materialsDataGridView.AutoGenerateColumns = false;
            this.materialsDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.materialsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.materialsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8});
            this.materialsDataGridView.DataSource = this.materialsBindingSource;
            this.materialsDataGridView.Location = new System.Drawing.Point(12, 74);
            this.materialsDataGridView.Name = "materialsDataGridView";
            this.materialsDataGridView.Size = new System.Drawing.Size(843, 220);
            this.materialsDataGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "IDMaterial";
            this.dataGridViewTextBoxColumn1.HeaderText = "Номер материала";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "NameMaterial";
            this.dataGridViewTextBoxColumn2.HeaderText = "Наименование";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "IDSupplier";
            this.dataGridViewTextBoxColumn3.DataSource = this.suppliersBindingSource;
            this.dataGridViewTextBoxColumn3.DisplayMember = "NameSupplier";
            this.dataGridViewTextBoxColumn3.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn3.HeaderText = "Поставщик";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn3.ValueMember = "IDSupplier";
            // 
            // suppliersBindingSource
            // 
            this.suppliersBindingSource.DataMember = "Suppliers";
            this.suppliersBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "QuantityInPack";
            this.dataGridViewTextBoxColumn4.HeaderText = "Кол-во в упаковке";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Description";
            this.dataGridViewTextBoxColumn5.HeaderText = "Описание";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Cost";
            this.dataGridViewTextBoxColumn6.HeaderText = "Цена";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "IDTypeMaterial";
            this.dataGridViewTextBoxColumn7.DataSource = this.typesMaterialBindingSource;
            this.dataGridViewTextBoxColumn7.DisplayMember = "NameTypeMaterial";
            this.dataGridViewTextBoxColumn7.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn7.HeaderText = "Тип материала";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn7.ValueMember = "IDTypeMaterial";
            // 
            // typesMaterialBindingSource
            // 
            this.typesMaterialBindingSource.DataMember = "TypesMaterial";
            this.typesMaterialBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "SkladQuantity";
            this.dataGridViewTextBoxColumn8.HeaderText = "Остаток на складе";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // nameMaterialTextBox
            // 
            this.nameMaterialTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.materialsBindingSource, "NameMaterial", true));
            this.nameMaterialTextBox.Location = new System.Drawing.Point(118, 316);
            this.nameMaterialTextBox.Name = "nameMaterialTextBox";
            this.nameMaterialTextBox.Size = new System.Drawing.Size(121, 25);
            this.nameMaterialTextBox.TabIndex = 3;
            // 
            // iDSupplierComboBox
            // 
            this.iDSupplierComboBox.CausesValidation = false;
            this.iDSupplierComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.materialsBindingSource, "IDSupplier", true));
            this.iDSupplierComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.materialsBindingSource, "IDSupplier", true));
            this.iDSupplierComboBox.DataSource = this.suppliersBindingSource;
            this.iDSupplierComboBox.DisplayMember = "NameSupplier";
            this.iDSupplierComboBox.FormattingEnabled = true;
            this.iDSupplierComboBox.Location = new System.Drawing.Point(118, 402);
            this.iDSupplierComboBox.Name = "iDSupplierComboBox";
            this.iDSupplierComboBox.Size = new System.Drawing.Size(121, 25);
            this.iDSupplierComboBox.TabIndex = 5;
            this.iDSupplierComboBox.ValueMember = "IDSupplier";
            // 
            // quantityInPackTextBox
            // 
            this.quantityInPackTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.materialsBindingSource, "QuantityInPack", true));
            this.quantityInPackTextBox.Location = new System.Drawing.Point(411, 316);
            this.quantityInPackTextBox.Name = "quantityInPackTextBox";
            this.quantityInPackTextBox.Size = new System.Drawing.Size(121, 25);
            this.quantityInPackTextBox.TabIndex = 7;
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.materialsBindingSource, "Description", true));
            this.descriptionTextBox.Location = new System.Drawing.Point(118, 447);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(121, 25);
            this.descriptionTextBox.TabIndex = 9;
            // 
            // costTextBox
            // 
            this.costTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.materialsBindingSource, "Cost", true));
            this.costTextBox.Location = new System.Drawing.Point(411, 359);
            this.costTextBox.Name = "costTextBox";
            this.costTextBox.Size = new System.Drawing.Size(121, 25);
            this.costTextBox.TabIndex = 11;
            // 
            // iDTypeMaterialComboBox
            // 
            this.iDTypeMaterialComboBox.CausesValidation = false;
            this.iDTypeMaterialComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.materialsBindingSource, "IDTypeMaterial", true));
            this.iDTypeMaterialComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.materialsBindingSource, "IDTypeMaterial", true));
            this.iDTypeMaterialComboBox.DataSource = this.typesMaterialBindingSource;
            this.iDTypeMaterialComboBox.DisplayMember = "NameTypeMaterial";
            this.iDTypeMaterialComboBox.FormattingEnabled = true;
            this.iDTypeMaterialComboBox.Location = new System.Drawing.Point(118, 359);
            this.iDTypeMaterialComboBox.Name = "iDTypeMaterialComboBox";
            this.iDTypeMaterialComboBox.Size = new System.Drawing.Size(121, 25);
            this.iDTypeMaterialComboBox.TabIndex = 13;
            this.iDTypeMaterialComboBox.ValueMember = "IDTypeMaterial";
            // 
            // skladQuantityTextBox
            // 
            this.skladQuantityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.materialsBindingSource, "SkladQuantity", true));
            this.skladQuantityTextBox.Location = new System.Drawing.Point(411, 402);
            this.skladQuantityTextBox.Name = "skladQuantityTextBox";
            this.skladQuantityTextBox.Size = new System.Drawing.Size(121, 25);
            this.skladQuantityTextBox.TabIndex = 15;
            // 
            // productMaterialsBindingSource
            // 
            this.productMaterialsBindingSource.DataMember = "ProductMaterials";
            this.productMaterialsBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // productMaterialsDataGridView
            // 
            this.productMaterialsDataGridView.AutoGenerateColumns = false;
            this.productMaterialsDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.productMaterialsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productMaterialsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12});
            this.productMaterialsDataGridView.DataSource = this.productMaterialsBindingSource;
            this.productMaterialsDataGridView.Location = new System.Drawing.Point(15, 535);
            this.productMaterialsDataGridView.Name = "productMaterialsDataGridView";
            this.productMaterialsDataGridView.Size = new System.Drawing.Size(443, 220);
            this.productMaterialsDataGridView.TabIndex = 16;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "IDPM";
            this.dataGridViewTextBoxColumn9.HeaderText = "Код";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "IDProduct";
            this.dataGridViewTextBoxColumn10.DataSource = this.productsBindingSource;
            this.dataGridViewTextBoxColumn10.DisplayMember = "Article";
            this.dataGridViewTextBoxColumn10.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn10.HeaderText = "Артикул продукта";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn10.ValueMember = "IDProduct";
            // 
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "Products";
            this.productsBindingSource.DataSource = this.dEMOExam25DataSet;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "IDMaterial";
            this.dataGridViewTextBoxColumn11.DataSource = this.materialsBindingSource;
            this.dataGridViewTextBoxColumn11.DisplayMember = "NameMaterial";
            this.dataGridViewTextBoxColumn11.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn11.HeaderText = "Материал";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn11.ValueMember = "IDMaterial";
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.DataPropertyName = "QuantityRequired";
            this.dataGridViewTextBoxColumn12.HeaderText = "Остаток на складе";
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            // 
            // iDProductComboBox
            // 
            this.iDProductComboBox.CausesValidation = false;
            this.iDProductComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productMaterialsBindingSource, "IDProduct", true));
            this.iDProductComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productMaterialsBindingSource, "IDProduct", true));
            this.iDProductComboBox.DataSource = this.productsBindingSource;
            this.iDProductComboBox.DisplayMember = "Article";
            this.iDProductComboBox.FormattingEnabled = true;
            this.iDProductComboBox.Location = new System.Drawing.Point(570, 545);
            this.iDProductComboBox.Name = "iDProductComboBox";
            this.iDProductComboBox.Size = new System.Drawing.Size(121, 25);
            this.iDProductComboBox.TabIndex = 18;
            this.iDProductComboBox.ValueMember = "IDProduct";
            // 
            // iDMaterialComboBox
            // 
            this.iDMaterialComboBox.CausesValidation = false;
            this.iDMaterialComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productMaterialsBindingSource, "IDMaterial", true));
            this.iDMaterialComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productMaterialsBindingSource, "IDMaterial", true));
            this.iDMaterialComboBox.DataSource = this.materialsBindingSource;
            this.iDMaterialComboBox.DisplayMember = "NameMaterial";
            this.iDMaterialComboBox.FormattingEnabled = true;
            this.iDMaterialComboBox.Location = new System.Drawing.Point(570, 586);
            this.iDMaterialComboBox.Name = "iDMaterialComboBox";
            this.iDMaterialComboBox.Size = new System.Drawing.Size(121, 25);
            this.iDMaterialComboBox.TabIndex = 20;
            this.iDMaterialComboBox.ValueMember = "IDMaterial";
            // 
            // quantityRequiredTextBox
            // 
            this.quantityRequiredTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productMaterialsBindingSource, "QuantityRequired", true));
            this.quantityRequiredTextBox.Location = new System.Drawing.Point(570, 632);
            this.quantityRequiredTextBox.Name = "quantityRequiredTextBox";
            this.quantityRequiredTextBox.Size = new System.Drawing.Size(121, 25);
            this.quantityRequiredTextBox.TabIndex = 22;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button3.Location = new System.Drawing.Point(583, 401);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(146, 36);
            this.button3.TabIndex = 55;
            this.button3.Text = "Сохранить";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button2.Location = new System.Drawing.Point(583, 359);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(146, 36);
            this.button2.TabIndex = 54;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button1.Location = new System.Drawing.Point(583, 317);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(146, 36);
            this.button1.TabIndex = 53;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(12, 512);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 20);
            this.label1.TabIndex = 56;
            this.label1.Text = "Материалы для продукции";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button4.Location = new System.Drawing.Point(545, 719);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(146, 36);
            this.button4.TabIndex = 59;
            this.button4.Text = "Сохранить";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button5.Location = new System.Drawing.Point(627, 677);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(146, 36);
            this.button5.TabIndex = 58;
            this.button5.Text = "Удалить";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button6.Location = new System.Drawing.Point(475, 677);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(146, 36);
            this.button6.TabIndex = 57;
            this.button6.Text = "Добавить";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.button7.Location = new System.Drawing.Point(12, 32);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(146, 36);
            this.button7.TabIndex = 60;
            this.button7.Text = "Назад";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(749, 319);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(106, 17);
            this.linkLabel1.TabIndex = 61;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Типы материала";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // MaterialForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(874, 771);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(quantityRequiredLabel);
            this.Controls.Add(this.quantityRequiredTextBox);
            this.Controls.Add(iDMaterialLabel);
            this.Controls.Add(this.iDMaterialComboBox);
            this.Controls.Add(iDProductLabel);
            this.Controls.Add(this.iDProductComboBox);
            this.Controls.Add(this.productMaterialsDataGridView);
            this.Controls.Add(skladQuantityLabel);
            this.Controls.Add(this.skladQuantityTextBox);
            this.Controls.Add(iDTypeMaterialLabel);
            this.Controls.Add(this.iDTypeMaterialComboBox);
            this.Controls.Add(costLabel);
            this.Controls.Add(this.costTextBox);
            this.Controls.Add(descriptionLabel);
            this.Controls.Add(this.descriptionTextBox);
            this.Controls.Add(quantityInPackLabel);
            this.Controls.Add(this.quantityInPackTextBox);
            this.Controls.Add(iDSupplierLabel);
            this.Controls.Add(this.iDSupplierComboBox);
            this.Controls.Add(nameMaterialLabel);
            this.Controls.Add(this.nameMaterialTextBox);
            this.Controls.Add(this.materialsDataGridView);
            this.Controls.Add(this.materialsBindingNavigator);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MaterialForm";
            this.Text = "Материалы";
            this.Load += new System.EventHandler(this.MaterialForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dEMOExam25DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.materialsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.materialsBindingNavigator)).EndInit();
            this.materialsBindingNavigator.ResumeLayout(false);
            this.materialsBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.materialsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.suppliersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.typesMaterialBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productMaterialsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productMaterialsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DEMOExam25DataSet dEMOExam25DataSet;
        private System.Windows.Forms.BindingSource materialsBindingSource;
        private DEMOExam25DataSetTableAdapters.MaterialsTableAdapter materialsTableAdapter;
        private DEMOExam25DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator materialsBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton materialsBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView materialsDataGridView;
        private System.Windows.Forms.TextBox nameMaterialTextBox;
        private System.Windows.Forms.ComboBox iDSupplierComboBox;
        private System.Windows.Forms.TextBox quantityInPackTextBox;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.TextBox costTextBox;
        private System.Windows.Forms.ComboBox iDTypeMaterialComboBox;
        private System.Windows.Forms.TextBox skladQuantityTextBox;
        private DEMOExam25DataSetTableAdapters.ProductMaterialsTableAdapter productMaterialsTableAdapter;
        private System.Windows.Forms.BindingSource productMaterialsBindingSource;
        private System.Windows.Forms.DataGridView productMaterialsDataGridView;
        private System.Windows.Forms.ComboBox iDProductComboBox;
        private System.Windows.Forms.ComboBox iDMaterialComboBox;
        private System.Windows.Forms.TextBox quantityRequiredTextBox;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private DEMOExam25DataSetTableAdapters.TypesMaterialTableAdapter typesMaterialTableAdapter;
        private System.Windows.Forms.BindingSource typesMaterialBindingSource;
        private DEMOExam25DataSetTableAdapters.SuppliersTableAdapter suppliersTableAdapter;
        private System.Windows.Forms.BindingSource suppliersBindingSource;
        private DEMOExam25DataSetTableAdapters.ProductsTableAdapter productsTableAdapter;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
    }
}