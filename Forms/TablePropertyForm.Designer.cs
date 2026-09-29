namespace MSDN.Html.Editor
{
    partial class TablePropertyForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TablePropertyForm));
			this.bCancel = new System.Windows.Forms.Button();
			this.bInsert = new System.Windows.Forms.Button();
			this.groupCaption = new System.Windows.Forms.GroupBox();
			this.listCaptionLocation = new System.Windows.Forms.ComboBox();
			this.labelLocation = new System.Windows.Forms.Label();
			this.listCaptionAlignment = new System.Windows.Forms.ComboBox();
			this.labelCaptionAlign = new System.Windows.Forms.Label();
			this.labelCaption = new System.Windows.Forms.Label();
			this.textTableCaption = new System.Windows.Forms.TextBox();
			this.groupLayout = new System.Windows.Forms.GroupBox();
			this.numericCellSpacing = new System.Windows.Forms.NumericUpDown();
			this.labelSpacing = new System.Windows.Forms.Label();
			this.numericCellPadding = new System.Windows.Forms.NumericUpDown();
			this.labelPadding = new System.Windows.Forms.Label();
			this.numericColumns = new System.Windows.Forms.NumericUpDown();
			this.numericRows = new System.Windows.Forms.NumericUpDown();
			this.labelRowColumn = new System.Windows.Forms.Label();
			this.groupPercentPixel = new System.Windows.Forms.Panel();
			this.radioWidthPixel = new System.Windows.Forms.RadioButton();
			this.radioWidthPercent = new System.Windows.Forms.RadioButton();
			this.numericTableWidth = new System.Windows.Forms.NumericUpDown();
			this.labelWidth = new System.Windows.Forms.Label();
			this.groupTable = new System.Windows.Forms.GroupBox();
			this.listTextAlignment = new System.Windows.Forms.ComboBox();
			this.labelBorderAlign = new System.Windows.Forms.Label();
			this.labelBorderSize = new System.Windows.Forms.Label();
			this.numericBorderSize = new System.Windows.Forms.NumericUpDown();
			this.groupCaption.SuspendLayout();
			this.groupLayout.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numericCellSpacing)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numericCellPadding)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numericColumns)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numericRows)).BeginInit();
			this.groupPercentPixel.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numericTableWidth)).BeginInit();
			this.groupTable.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numericBorderSize)).BeginInit();
			this.SuspendLayout();
			// 
			// bCancel
			// 
			resources.ApplyResources(this.bCancel, "bCancel");
			this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.bCancel.Name = "bCancel";
			// 
			// bInsert
			// 
			resources.ApplyResources(this.bInsert, "bInsert");
			this.bInsert.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.bInsert.Name = "bInsert";
			// 
			// groupCaption
			// 
			this.groupCaption.Controls.Add(this.listCaptionLocation);
			this.groupCaption.Controls.Add(this.labelLocation);
			this.groupCaption.Controls.Add(this.listCaptionAlignment);
			this.groupCaption.Controls.Add(this.labelCaptionAlign);
			this.groupCaption.Controls.Add(this.labelCaption);
			this.groupCaption.Controls.Add(this.textTableCaption);
			resources.ApplyResources(this.groupCaption, "groupCaption");
			this.groupCaption.Name = "groupCaption";
			this.groupCaption.TabStop = false;
			// 
			// listCaptionLocation
			// 
			this.listCaptionLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.listCaptionLocation.FormattingEnabled = true;
			resources.ApplyResources(this.listCaptionLocation, "listCaptionLocation");
			this.listCaptionLocation.Name = "listCaptionLocation";
			// 
			// labelLocation
			// 
			resources.ApplyResources(this.labelLocation, "labelLocation");
			this.labelLocation.Name = "labelLocation";
			// 
			// listCaptionAlignment
			// 
			this.listCaptionAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.listCaptionAlignment.FormattingEnabled = true;
			resources.ApplyResources(this.listCaptionAlignment, "listCaptionAlignment");
			this.listCaptionAlignment.Name = "listCaptionAlignment";
			// 
			// labelCaptionAlign
			// 
			resources.ApplyResources(this.labelCaptionAlign, "labelCaptionAlign");
			this.labelCaptionAlign.Name = "labelCaptionAlign";
			// 
			// labelCaption
			// 
			resources.ApplyResources(this.labelCaption, "labelCaption");
			this.labelCaption.Name = "labelCaption";
			// 
			// textTableCaption
			// 
			resources.ApplyResources(this.textTableCaption, "textTableCaption");
			this.textTableCaption.Name = "textTableCaption";
			// 
			// groupLayout
			// 
			this.groupLayout.Controls.Add(this.numericCellSpacing);
			this.groupLayout.Controls.Add(this.labelSpacing);
			this.groupLayout.Controls.Add(this.numericCellPadding);
			this.groupLayout.Controls.Add(this.labelPadding);
			this.groupLayout.Controls.Add(this.numericColumns);
			this.groupLayout.Controls.Add(this.numericRows);
			this.groupLayout.Controls.Add(this.labelRowColumn);
			resources.ApplyResources(this.groupLayout, "groupLayout");
			this.groupLayout.Name = "groupLayout";
			this.groupLayout.TabStop = false;
			// 
			// numericCellSpacing
			// 
			resources.ApplyResources(this.numericCellSpacing, "numericCellSpacing");
			this.numericCellSpacing.Name = "numericCellSpacing";
			// 
			// labelSpacing
			// 
			resources.ApplyResources(this.labelSpacing, "labelSpacing");
			this.labelSpacing.Name = "labelSpacing";
			// 
			// numericCellPadding
			// 
			resources.ApplyResources(this.numericCellPadding, "numericCellPadding");
			this.numericCellPadding.Name = "numericCellPadding";
			// 
			// labelPadding
			// 
			resources.ApplyResources(this.labelPadding, "labelPadding");
			this.labelPadding.Name = "labelPadding";
			// 
			// numericColumns
			// 
			resources.ApplyResources(this.numericColumns, "numericColumns");
			this.numericColumns.Name = "numericColumns";
			// 
			// numericRows
			// 
			resources.ApplyResources(this.numericRows, "numericRows");
			this.numericRows.Name = "numericRows";
			// 
			// labelRowColumn
			// 
			resources.ApplyResources(this.labelRowColumn, "labelRowColumn");
			this.labelRowColumn.Name = "labelRowColumn";
			// 
			// groupPercentPixel
			// 
			this.groupPercentPixel.Controls.Add(this.radioWidthPixel);
			this.groupPercentPixel.Controls.Add(this.radioWidthPercent);
			resources.ApplyResources(this.groupPercentPixel, "groupPercentPixel");
			this.groupPercentPixel.Name = "groupPercentPixel";
			// 
			// radioWidthPixel
			// 
			resources.ApplyResources(this.radioWidthPixel, "radioWidthPixel");
			this.radioWidthPixel.Name = "radioWidthPixel";
			this.radioWidthPixel.CheckedChanged += new System.EventHandler(this.MeasurementOptionChanged);
			// 
			// radioWidthPercent
			// 
			resources.ApplyResources(this.radioWidthPercent, "radioWidthPercent");
			this.radioWidthPercent.Name = "radioWidthPercent";
			this.radioWidthPercent.CheckedChanged += new System.EventHandler(this.MeasurementOptionChanged);
			// 
			// numericTableWidth
			// 
			resources.ApplyResources(this.numericTableWidth, "numericTableWidth");
			this.numericTableWidth.Name = "numericTableWidth";
			// 
			// labelWidth
			// 
			resources.ApplyResources(this.labelWidth, "labelWidth");
			this.labelWidth.Name = "labelWidth";
			// 
			// groupTable
			// 
			this.groupTable.Controls.Add(this.listTextAlignment);
			this.groupTable.Controls.Add(this.labelBorderAlign);
			this.groupTable.Controls.Add(this.labelBorderSize);
			this.groupTable.Controls.Add(this.numericBorderSize);
			this.groupTable.Controls.Add(this.labelWidth);
			this.groupTable.Controls.Add(this.numericTableWidth);
			this.groupTable.Controls.Add(this.groupPercentPixel);
			resources.ApplyResources(this.groupTable, "groupTable");
			this.groupTable.Name = "groupTable";
			this.groupTable.TabStop = false;
			// 
			// listTextAlignment
			// 
			this.listTextAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.listTextAlignment.FormattingEnabled = true;
			resources.ApplyResources(this.listTextAlignment, "listTextAlignment");
			this.listTextAlignment.Name = "listTextAlignment";
			// 
			// labelBorderAlign
			// 
			resources.ApplyResources(this.labelBorderAlign, "labelBorderAlign");
			this.labelBorderAlign.Name = "labelBorderAlign";
			// 
			// labelBorderSize
			// 
			resources.ApplyResources(this.labelBorderSize, "labelBorderSize");
			this.labelBorderSize.Name = "labelBorderSize";
			// 
			// numericBorderSize
			// 
			resources.ApplyResources(this.numericBorderSize, "numericBorderSize");
			this.numericBorderSize.Name = "numericBorderSize";
			// 
			// TablePropertyForm
			// 
			this.AcceptButton = this.bInsert;
			resources.ApplyResources(this, "$this");
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.bCancel;
			this.Controls.Add(this.groupTable);
			this.Controls.Add(this.groupLayout);
			this.Controls.Add(this.groupCaption);
			this.Controls.Add(this.bInsert);
			this.Controls.Add(this.bCancel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "TablePropertyForm";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			this.groupCaption.ResumeLayout(false);
			this.groupCaption.PerformLayout();
			this.groupLayout.ResumeLayout(false);
			this.groupLayout.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.numericCellSpacing)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numericCellPadding)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numericColumns)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numericRows)).EndInit();
			this.groupPercentPixel.ResumeLayout(false);
			this.groupPercentPixel.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.numericTableWidth)).EndInit();
			this.groupTable.ResumeLayout(false);
			this.groupTable.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.numericBorderSize)).EndInit();
			this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.Button bInsert;
        private System.Windows.Forms.TextBox textTableCaption;
        private System.Windows.Forms.Label labelCaption;
        private System.Windows.Forms.Label labelCaptionAlign;
        private System.Windows.Forms.Label labelLocation;
        private System.Windows.Forms.GroupBox groupLayout;
        private System.Windows.Forms.GroupBox groupCaption;
        private System.Windows.Forms.Label labelRowColumn;
        private System.Windows.Forms.NumericUpDown numericRows;
        private System.Windows.Forms.NumericUpDown numericColumns;
        private System.Windows.Forms.Label labelPadding;
        private System.Windows.Forms.NumericUpDown numericCellPadding;
        private System.Windows.Forms.Label labelSpacing;
        private System.Windows.Forms.NumericUpDown numericCellSpacing;
        private System.Windows.Forms.Label labelWidth;
        private System.Windows.Forms.NumericUpDown numericTableWidth;
        private System.Windows.Forms.ComboBox listCaptionAlignment;
        private System.Windows.Forms.ComboBox listCaptionLocation;
        private System.Windows.Forms.GroupBox groupTable;
        private System.Windows.Forms.NumericUpDown numericBorderSize;
        private System.Windows.Forms.RadioButton radioWidthPercent;
        private System.Windows.Forms.Label labelBorderAlign;
        private System.Windows.Forms.Label labelBorderSize;
        private System.Windows.Forms.Panel groupPercentPixel;
        private System.Windows.Forms.ComboBox listTextAlignment;
        private System.Windows.Forms.RadioButton radioWidthPixel;

    }
}

