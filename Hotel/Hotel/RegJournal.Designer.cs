namespace Hotel
{
    partial class RegJournal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegJournal));
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonAddRegJournal = new System.Windows.Forms.Button();
            this.textBoxRegTime = new System.Windows.Forms.TextBox();
            this.textBoxDeparture = new System.Windows.Forms.TextBox();
            this.textBoxEntry = new System.Windows.Forms.TextBox();
            this.errorProviderRegJournal = new System.Windows.Forms.ErrorProvider(this.components);
            this.comboBoxNumRoom = new System.Windows.Forms.ComboBox();
            this.comboBoxIdRoomer = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderRegJournal)).BeginInit();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(69, 53);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(158, 20);
            this.label8.TabIndex = 30;
            this.label8.Text = "Время регистрации";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(69, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 20);
            this.label7.TabIndex = 29;
            this.label7.Text = "ID постояльца";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(69, 135);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 20);
            this.label6.TabIndex = 28;
            this.label6.Text = "№ комнаты";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(69, 176);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 20);
            this.label5.TabIndex = 27;
            this.label5.Text = "Дата въезда";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(69, 219);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 20);
            this.label4.TabIndex = 26;
            this.label4.Text = "Дата выезда";
            // 
            // buttonAddRegJournal
            // 
            this.buttonAddRegJournal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddRegJournal.Location = new System.Drawing.Point(429, 268);
            this.buttonAddRegJournal.Name = "buttonAddRegJournal";
            this.buttonAddRegJournal.Size = new System.Drawing.Size(134, 35);
            this.buttonAddRegJournal.TabIndex = 23;
            this.buttonAddRegJournal.Text = "Добавить";
            this.buttonAddRegJournal.UseVisualStyleBackColor = true;
            this.buttonAddRegJournal.Click += new System.EventHandler(this.buttonAddRegJournal_Click);
            // 
            // textBoxRegTime
            // 
            this.textBoxRegTime.Location = new System.Drawing.Point(341, 50);
            this.textBoxRegTime.Name = "textBoxRegTime";
            this.textBoxRegTime.Size = new System.Drawing.Size(304, 26);
            this.textBoxRegTime.TabIndex = 21;
            // 
            // textBoxDeparture
            // 
            this.textBoxDeparture.Location = new System.Drawing.Point(341, 216);
            this.textBoxDeparture.Name = "textBoxDeparture";
            this.textBoxDeparture.Size = new System.Drawing.Size(304, 26);
            this.textBoxDeparture.TabIndex = 19;
            // 
            // textBoxEntry
            // 
            this.textBoxEntry.Location = new System.Drawing.Point(341, 173);
            this.textBoxEntry.Name = "textBoxEntry";
            this.textBoxEntry.Size = new System.Drawing.Size(304, 26);
            this.textBoxEntry.TabIndex = 18;
            // 
            // errorProviderRegJournal
            // 
            this.errorProviderRegJournal.BlinkRate = 500;
            this.errorProviderRegJournal.ContainerControl = this;
            this.errorProviderRegJournal.Icon = ((System.Drawing.Icon)(resources.GetObject("errorProviderRegJournal.Icon")));
            // 
            // comboBoxNumRoom
            // 
            this.comboBoxNumRoom.FormattingEnabled = true;
            this.comboBoxNumRoom.Location = new System.Drawing.Point(341, 127);
            this.comboBoxNumRoom.Name = "comboBoxNumRoom";
            this.comboBoxNumRoom.Size = new System.Drawing.Size(304, 28);
            this.comboBoxNumRoom.TabIndex = 31;
            // 
            // comboBoxIdRoomer
            // 
            this.comboBoxIdRoomer.FormattingEnabled = true;
            this.comboBoxIdRoomer.Location = new System.Drawing.Point(341, 89);
            this.comboBoxIdRoomer.Name = "comboBoxIdRoomer";
            this.comboBoxIdRoomer.Size = new System.Drawing.Size(304, 28);
            this.comboBoxIdRoomer.TabIndex = 32;
            // 
            // RegJournal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.comboBoxIdRoomer);
            this.Controls.Add(this.comboBoxNumRoom);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.buttonAddRegJournal);
            this.Controls.Add(this.textBoxRegTime);
            this.Controls.Add(this.textBoxDeparture);
            this.Controls.Add(this.textBoxEntry);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "RegJournal";
            this.Text = "Регистрационный журнал";
            this.Load += new System.EventHandler(this.RegJournal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderRegJournal)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonAddRegJournal;
        private System.Windows.Forms.TextBox textBoxRegTime;
        private System.Windows.Forms.TextBox textBoxDeparture;
        private System.Windows.Forms.TextBox textBoxEntry;
        private System.Windows.Forms.ErrorProvider errorProviderRegJournal;
        private System.Windows.Forms.ComboBox comboBoxNumRoom;
        private System.Windows.Forms.ComboBox comboBoxIdRoomer;
    }
}