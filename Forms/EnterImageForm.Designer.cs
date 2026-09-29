namespace MSDN.Html.Editor
{
    partial class EnterImageForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EnterImageForm));
			this.bInsert = new System.Windows.Forms.Button();
			this.bCancel = new System.Windows.Forms.Button();
			this.labelText = new System.Windows.Forms.Label();
			this.labelHref = new System.Windows.Forms.Label();
			this.hrefText = new System.Windows.Forms.TextBox();
			this.hrefLink = new System.Windows.Forms.TextBox();
			this.labelAlign = new System.Windows.Forms.Label();
			this.listAlign = new System.Windows.Forms.ComboBox();
			this.SuspendLayout();
			// 
			// bInsert
			// 
			resources.ApplyResources(this.bInsert, "bInsert");
			this.bInsert.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.bInsert.Name = "bInsert";
			// 
			// bCancel
			// 
			resources.ApplyResources(this.bCancel, "bCancel");
			this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.bCancel.Name = "bCancel";
			// 
			// labelText
			// 
			resources.ApplyResources(this.labelText, "labelText");
			this.labelText.Name = "labelText";
			// 
			// labelHref
			// 
			resources.ApplyResources(this.labelHref, "labelHref");
			this.labelHref.Name = "labelHref";
			// 
			// hrefText
			// 
			resources.ApplyResources(this.hrefText, "hrefText");
			this.hrefText.Name = "hrefText";
			// 
			// hrefLink
			// 
			resources.ApplyResources(this.hrefLink, "hrefLink");
			this.hrefLink.Name = "hrefLink";
			// 
			// labelAlign
			// 
			resources.ApplyResources(this.labelAlign, "labelAlign");
			this.labelAlign.Name = "labelAlign";
			// 
			// listAlign
			// 
			resources.ApplyResources(this.listAlign, "listAlign");
			this.listAlign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.listAlign.FormattingEnabled = true;
			this.listAlign.Name = "listAlign";
			// 
			// EnterImageForm
			// 
			this.AcceptButton = this.bInsert;
			resources.ApplyResources(this, "$this");
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.bCancel;
			this.Controls.Add(this.listAlign);
			this.Controls.Add(this.labelAlign);
			this.Controls.Add(this.hrefLink);
			this.Controls.Add(this.hrefText);
			this.Controls.Add(this.labelHref);
			this.Controls.Add(this.labelText);
			this.Controls.Add(this.bCancel);
			this.Controls.Add(this.bInsert);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "EnterImageForm";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			this.ResumeLayout(false);
			this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Button bInsert;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.Label labelText;
        private System.Windows.Forms.Label labelHref;
        private System.Windows.Forms.TextBox hrefText;
        private System.Windows.Forms.TextBox hrefLink;
        private System.Windows.Forms.Label labelAlign;
        private System.Windows.Forms.ComboBox listAlign;
    
    }
}

