namespace MSDN.Html.Editor
{
    partial class EnterHrefForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EnterHrefForm));
			this.bInsert = new System.Windows.Forms.Button();
			this.bRemove = new System.Windows.Forms.Button();
			this.bCancel = new System.Windows.Forms.Button();
			this.labelText = new System.Windows.Forms.Label();
			this.labelHref = new System.Windows.Forms.Label();
			this.hrefText = new System.Windows.Forms.TextBox();
			this.hrefLink = new System.Windows.Forms.TextBox();
			this.labelTarget = new System.Windows.Forms.Label();
			this.listTargets = new System.Windows.Forms.ComboBox();
			this.SuspendLayout();
			// 
			// bInsert
			// 
			resources.ApplyResources(this.bInsert, "bInsert");
			this.bInsert.DialogResult = System.Windows.Forms.DialogResult.Yes;
			this.bInsert.Name = "bInsert";
			// 
			// bRemove
			// 
			resources.ApplyResources(this.bRemove, "bRemove");
			this.bRemove.DialogResult = System.Windows.Forms.DialogResult.No;
			this.bRemove.Name = "bRemove";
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
			this.hrefText.ReadOnly = true;
			// 
			// hrefLink
			// 
			resources.ApplyResources(this.hrefLink, "hrefLink");
			this.hrefLink.Name = "hrefLink";
			// 
			// labelTarget
			// 
			resources.ApplyResources(this.labelTarget, "labelTarget");
			this.labelTarget.Name = "labelTarget";
			// 
			// listTargets
			// 
			resources.ApplyResources(this.listTargets, "listTargets");
			this.listTargets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.listTargets.Name = "listTargets";
			// 
			// EnterHrefForm
			// 
			resources.ApplyResources(this, "$this");
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.bCancel;
			this.Controls.Add(this.listTargets);
			this.Controls.Add(this.labelTarget);
			this.Controls.Add(this.hrefLink);
			this.Controls.Add(this.hrefText);
			this.Controls.Add(this.labelHref);
			this.Controls.Add(this.labelText);
			this.Controls.Add(this.bCancel);
			this.Controls.Add(this.bRemove);
			this.Controls.Add(this.bInsert);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "EnterHrefForm";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			this.ResumeLayout(false);
			this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Button bInsert;
        private System.Windows.Forms.Button bRemove;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.Label labelText;
        private System.Windows.Forms.Label labelHref;
        private System.Windows.Forms.TextBox hrefText;
        private System.Windows.Forms.TextBox hrefLink;
        private System.Windows.Forms.Label labelTarget;
        private System.Windows.Forms.ComboBox listTargets;

    }
}

