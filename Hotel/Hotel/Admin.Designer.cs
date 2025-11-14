namespace Hotel
{
    partial class Admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxFioAdmin = new System.Windows.Forms.TextBox();
            this.buttonAddAdmin = new System.Windows.Forms.Button();
            this.comboIdRegJournal = new System.Windows.Forms.ComboBox();
            this.errorProviderAdmin = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderAdmin)).BeginInit();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(69, 53);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 20);
            this.label8.TabIndex = 21;
            this.label8.Text = "ФИО";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(69, 95);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(237, 20);
            this.label7.TabIndex = 20;
            this.label7.Text = "ID регистрационного журнала";
            // 
            // textBoxFioAdmin
            // 
            this.textBoxFioAdmin.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxFioAdmin.Location = new System.Drawing.Point(350, 50);
            this.textBoxFioAdmin.Name = "textBoxFioAdmin";
            this.textBoxFioAdmin.Size = new System.Drawing.Size(304, 26);
            this.textBoxFioAdmin.TabIndex = 18;
            // 
            // buttonAddAdmin
            // 
            this.buttonAddAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddAdmin.Location = new System.Drawing.Point(432, 147);
            this.buttonAddAdmin.Name = "buttonAddAdmin";
            this.buttonAddAdmin.Size = new System.Drawing.Size(134, 35);
            this.buttonAddAdmin.TabIndex = 22;
            this.buttonAddAdmin.Text = "Добавить";
            this.buttonAddAdmin.UseVisualStyleBackColor = true;
            this.buttonAddAdmin.Click += new System.EventHandler(this.buttonAddAdmin_Click);
            // 
            // comboIdRegJournal
            // 
            this.comboIdRegJournal.FormattingEnabled = true;
            this.comboIdRegJournal.Location = new System.Drawing.Point(350, 92);
            this.comboIdRegJournal.Name = "comboIdRegJournal";
            this.comboIdRegJournal.Size = new System.Drawing.Size(304, 28);
            this.comboIdRegJournal.TabIndex = 23;
            // 
            // errorProviderAdmin
            // 
            this.errorProviderAdmin.BlinkRate = 500;
            this.errorProviderAdmin.ContainerControl = this;
            this.errorProviderAdmin.Icon = ((System.Drawing.Icon)(resources.GetObject("errorProviderAdmin.Icon")));
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.comboIdRegJournal);
            this.Controls.Add(this.buttonAddAdmin);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBoxFioAdmin);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Admin";
            this.Text = "Администратор";
            this.Load += new System.EventHandler(this.Admin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderAdmin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxFioAdmin;
        private System.Windows.Forms.Button buttonAddAdmin;
        private System.Windows.Forms.ComboBox comboIdRegJournal;
        private System.Windows.Forms.ErrorProvider errorProviderAdmin;
    }
}