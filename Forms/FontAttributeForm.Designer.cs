namespace MSDN.Html.Editor
{
    partial class FontAttributeForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FontAttributeForm));
			this.bCancel = new System.Windows.Forms.Button();
			this.bApply = new System.Windows.Forms.Button();
			this.checkBold = new System.Windows.Forms.CheckBox();
			this.checkUnderline = new System.Windows.Forms.CheckBox();
			this.checkItalic = new System.Windows.Forms.CheckBox();
			this.labelSize = new System.Windows.Forms.Label();
			this.checkStrikeout = new System.Windows.Forms.CheckBox();
			this.checkSubscript = new System.Windows.Forms.CheckBox();
			this.checkSuperscript = new System.Windows.Forms.CheckBox();
			this.listFontName = new System.Windows.Forms.ComboBox();
			this.listFontSize = new System.Windows.Forms.ComboBox();
			this.labelName = new System.Windows.Forms.Label();
			this.labelSample = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// bCancel
			// 
			resources.ApplyResources(this.bCancel, "bCancel");
			this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.bCancel.Name = "bCancel";
			// 
			// bApply
			// 
			resources.ApplyResources(this.bApply, "bApply");
			this.bApply.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.bApply.Name = "bApply";
			// 
			// checkBold
			// 
			resources.ApplyResources(this.checkBold, "checkBold");
			this.checkBold.Name = "checkBold";
			this.checkBold.CheckStateChanged += new System.EventHandler(this.FontSelectionChanged);
			// 
			// checkUnderline
			// 
			resources.ApplyResources(this.checkUnderline, "checkUnderline");
			this.checkUnderline.Name = "checkUnderline";
			this.checkUnderline.CheckStateChanged += new System.EventHandler(this.FontSelectionChanged);
			// 
			// checkItalic
			// 
			resources.ApplyResources(this.checkItalic, "checkItalic");
			this.checkItalic.Name = "checkItalic";
			this.checkItalic.CheckStateChanged += new System.EventHandler(this.FontSelectionChanged);
			// 
			// labelSize
			// 
			resources.ApplyResources(this.labelSize, "labelSize");
			this.labelSize.Name = "labelSize";
			// 
			// checkStrikeout
			// 
			resources.ApplyResources(this.checkStrikeout, "checkStrikeout");
			this.checkStrikeout.Name = "checkStrikeout";
			this.checkStrikeout.CheckStateChanged += new System.EventHandler(this.FontSelectionChanged);
			// 
			// checkSubscript
			// 
			resources.ApplyResources(this.checkSubscript, "checkSubscript");
			this.checkSubscript.Name = "checkSubscript";
			// 
			// checkSuperscript
			// 
			resources.ApplyResources(this.checkSuperscript, "checkSuperscript");
			this.checkSuperscript.Name = "checkSuperscript";
			// 
			// listFontName
			// 
			resources.ApplyResources(this.listFontName, "listFontName");
			this.listFontName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
			this.listFontName.FormattingEnabled = true;
			this.listFontName.Name = "listFontName";
			this.listFontName.SelectedIndexChanged += new System.EventHandler(this.FontSelectionChanged);
			// 
			// listFontSize
			// 
			resources.ApplyResources(this.listFontSize, "listFontSize");
			this.listFontSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.listFontSize.FormattingEnabled = true;
			this.listFontSize.Items.AddRange(new object[] {
            resources.GetString("listFontSize.Items"),
            resources.GetString("listFontSize.Items1"),
            resources.GetString("listFontSize.Items2"),
            resources.GetString("listFontSize.Items3"),
            resources.GetString("listFontSize.Items4"),
            resources.GetString("listFontSize.Items5"),
            resources.GetString("listFontSize.Items6"),
            resources.GetString("listFontSize.Items7")});
			this.listFontSize.Name = "listFontSize";
			// 
			// labelName
			// 
			resources.ApplyResources(this.labelName, "labelName");
			this.labelName.Name = "labelName";
			// 
			// labelSample
			// 
			resources.ApplyResources(this.labelSample, "labelSample");
			this.labelSample.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.labelSample.Name = "labelSample";
			// 
			// FontAttributeForm
			// 
			this.AcceptButton = this.bApply;
			resources.ApplyResources(this, "$this");
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.bCancel;
			this.Controls.Add(this.labelSample);
			this.Controls.Add(this.labelName);
			this.Controls.Add(this.listFontSize);
			this.Controls.Add(this.listFontName);
			this.Controls.Add(this.checkSuperscript);
			this.Controls.Add(this.checkSubscript);
			this.Controls.Add(this.checkStrikeout);
			this.Controls.Add(this.labelSize);
			this.Controls.Add(this.checkItalic);
			this.Controls.Add(this.checkUnderline);
			this.Controls.Add(this.checkBold);
			this.Controls.Add(this.bApply);
			this.Controls.Add(this.bCancel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FontAttributeForm";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.Button bApply;
        private System.Windows.Forms.CheckBox checkBold;
        private System.Windows.Forms.CheckBox checkUnderline;
        private System.Windows.Forms.CheckBox checkItalic;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.CheckBox checkStrikeout;
        private System.Windows.Forms.CheckBox checkSubscript;
        private System.Windows.Forms.CheckBox checkSuperscript;
        private System.Windows.Forms.ComboBox listFontName;
        private System.Windows.Forms.ComboBox listFontSize;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelSample;
    
    }
}

