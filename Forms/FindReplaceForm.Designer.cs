namespace MSDN.Html.Editor
{
    partial class FindReplaceForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindReplaceForm));
			this.tabControl = new System.Windows.Forms.TabControl();
			this.tabFind = new System.Windows.Forms.TabPage();
			this.tabReplace = new System.Windows.Forms.TabPage();
			this.labelFind = new System.Windows.Forms.Label();
			this.bCancel = new System.Windows.Forms.Button();
			this.textFind = new System.Windows.Forms.TextBox();
			this.bFindNext = new System.Windows.Forms.Button();
			this.labelReplace = new System.Windows.Forms.Label();
			this.textReplace = new System.Windows.Forms.TextBox();
			this.bReplaceAll = new System.Windows.Forms.Button();
			this.bReplace = new System.Windows.Forms.Button();
			this.bOptions = new System.Windows.Forms.Button();
			this.optionMatchCase = new System.Windows.Forms.CheckBox();
			this.optionMatchWhole = new System.Windows.Forms.CheckBox();
			this.panelOptions = new System.Windows.Forms.Panel();
			this.panelInput = new System.Windows.Forms.Panel();
			this.tabControl.SuspendLayout();
			this.panelOptions.SuspendLayout();
			this.panelInput.SuspendLayout();
			this.SuspendLayout();
			// 
			// tabControl
			// 
			resources.ApplyResources(this.tabControl, "tabControl");
			this.tabControl.Controls.Add(this.tabFind);
			this.tabControl.Controls.Add(this.tabReplace);
			this.tabControl.Name = "tabControl";
			this.tabControl.SelectedIndex = 0;
			this.tabControl.TabStop = false;
			this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
			// 
			// tabFind
			// 
			resources.ApplyResources(this.tabFind, "tabFind");
			this.tabFind.BackColor = System.Drawing.SystemColors.ControlLightLight;
			this.tabFind.Name = "tabFind";
			// 
			// tabReplace
			// 
			resources.ApplyResources(this.tabReplace, "tabReplace");
			this.tabReplace.BackColor = System.Drawing.SystemColors.ControlLightLight;
			this.tabReplace.Name = "tabReplace";
			// 
			// labelFind
			// 
			resources.ApplyResources(this.labelFind, "labelFind");
			this.labelFind.Name = "labelFind";
			// 
			// bCancel
			// 
			resources.ApplyResources(this.bCancel, "bCancel");
			this.bCancel.BackColor = System.Drawing.SystemColors.Control;
			this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.bCancel.Name = "bCancel";
			this.bCancel.UseVisualStyleBackColor = false;
			// 
			// textFind
			// 
			resources.ApplyResources(this.textFind, "textFind");
			this.textFind.Name = "textFind";
			this.textFind.TextChanged += new System.EventHandler(this.textFind_TextChanged);
			// 
			// bFindNext
			// 
			resources.ApplyResources(this.bFindNext, "bFindNext");
			this.bFindNext.BackColor = System.Drawing.SystemColors.Control;
			this.bFindNext.Name = "bFindNext";
			this.bFindNext.UseVisualStyleBackColor = false;
			this.bFindNext.Click += new System.EventHandler(this.bFindNext_Click);
			// 
			// labelReplace
			// 
			resources.ApplyResources(this.labelReplace, "labelReplace");
			this.labelReplace.Name = "labelReplace";
			// 
			// textReplace
			// 
			resources.ApplyResources(this.textReplace, "textReplace");
			this.textReplace.Name = "textReplace";
			this.textReplace.TextChanged += new System.EventHandler(this.textReplace_TextChanged);
			// 
			// bReplaceAll
			// 
			resources.ApplyResources(this.bReplaceAll, "bReplaceAll");
			this.bReplaceAll.BackColor = System.Drawing.SystemColors.Control;
			this.bReplaceAll.Name = "bReplaceAll";
			this.bReplaceAll.UseVisualStyleBackColor = false;
			this.bReplaceAll.Click += new System.EventHandler(this.bReplaceAll_Click);
			// 
			// bReplace
			// 
			resources.ApplyResources(this.bReplace, "bReplace");
			this.bReplace.BackColor = System.Drawing.SystemColors.Control;
			this.bReplace.Name = "bReplace";
			this.bReplace.UseVisualStyleBackColor = false;
			this.bReplace.Click += new System.EventHandler(this.bReplace_Click);
			// 
			// bOptions
			// 
			resources.ApplyResources(this.bOptions, "bOptions");
			this.bOptions.BackColor = System.Drawing.SystemColors.Control;
			this.bOptions.Name = "bOptions";
			this.bOptions.UseVisualStyleBackColor = false;
			this.bOptions.Click += new System.EventHandler(this.bOptions_Click);
			// 
			// optionMatchCase
			// 
			resources.ApplyResources(this.optionMatchCase, "optionMatchCase");
			this.optionMatchCase.Name = "optionMatchCase";
			// 
			// optionMatchWhole
			// 
			resources.ApplyResources(this.optionMatchWhole, "optionMatchWhole");
			this.optionMatchWhole.Name = "optionMatchWhole";
			// 
			// panelOptions
			// 
			resources.ApplyResources(this.panelOptions, "panelOptions");
			this.panelOptions.BackColor = System.Drawing.SystemColors.ControlLightLight;
			this.panelOptions.Controls.Add(this.optionMatchCase);
			this.panelOptions.Controls.Add(this.optionMatchWhole);
			this.panelOptions.Name = "panelOptions";
			// 
			// panelInput
			// 
			resources.ApplyResources(this.panelInput, "panelInput");
			this.panelInput.BackColor = System.Drawing.SystemColors.ControlLightLight;
			this.panelInput.Controls.Add(this.labelFind);
			this.panelInput.Controls.Add(this.textFind);
			this.panelInput.Controls.Add(this.labelReplace);
			this.panelInput.Controls.Add(this.textReplace);
			this.panelInput.Controls.Add(this.bOptions);
			this.panelInput.Controls.Add(this.bReplace);
			this.panelInput.Controls.Add(this.bReplaceAll);
			this.panelInput.Controls.Add(this.bFindNext);
			this.panelInput.Controls.Add(this.bCancel);
			this.panelInput.Name = "panelInput";
			// 
			// FindReplaceForm
			// 
			resources.ApplyResources(this, "$this");
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.bCancel;
			this.Controls.Add(this.panelOptions);
			this.Controls.Add(this.panelInput);
			this.Controls.Add(this.tabControl);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FindReplaceForm";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			this.tabControl.ResumeLayout(false);
			this.panelOptions.ResumeLayout(false);
			this.panelInput.ResumeLayout(false);
			this.panelInput.PerformLayout();
			this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.TabPage tabFind;
        private System.Windows.Forms.TabPage tabReplace;
        private System.Windows.Forms.Label labelFind;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.TextBox textFind;
        private System.Windows.Forms.Button bFindNext;
        private System.Windows.Forms.Label labelReplace;
        private System.Windows.Forms.Button bReplaceAll;
        private System.Windows.Forms.Button bReplace;
        private System.Windows.Forms.Button bOptions;
        private System.Windows.Forms.CheckBox optionMatchCase;
        private System.Windows.Forms.CheckBox optionMatchWhole;
        private System.Windows.Forms.TextBox textReplace;
        private System.Windows.Forms.Panel panelOptions;
        private System.Windows.Forms.Panel panelInput;
    }
}

