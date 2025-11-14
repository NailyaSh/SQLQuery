namespace Hotel
{
    partial class Roomer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Roomer));
            this.textBoxPatronymicRoomer = new System.Windows.Forms.TextBox();
            this.textBoxPassportRoomer = new System.Windows.Forms.TextBox();
            this.textBoxPhoneRoomer = new System.Windows.Forms.TextBox();
            this.textBoxNameRoomer = new System.Windows.Forms.TextBox();
            this.textBoxSurnameRoomer = new System.Windows.Forms.TextBox();
            this.comboBoxNumRoom = new System.Windows.Forms.ComboBox();
            this.buttonAddRoomer = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.errorProviderRoomer = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderRoomer)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxPatronymicRoomer
            // 
            this.textBoxPatronymicRoomer.Location = new System.Drawing.Point(284, 131);
            this.textBoxPatronymicRoomer.Name = "textBoxPatronymicRoomer";
            this.textBoxPatronymicRoomer.Size = new System.Drawing.Size(304, 26);
            this.textBoxPatronymicRoomer.TabIndex = 1;
            // 
            // textBoxPassportRoomer
            // 
            this.textBoxPassportRoomer.Location = new System.Drawing.Point(284, 172);
            this.textBoxPassportRoomer.Name = "textBoxPassportRoomer";
            this.textBoxPassportRoomer.Size = new System.Drawing.Size(304, 26);
            this.textBoxPassportRoomer.TabIndex = 2;
            // 
            // textBoxPhoneRoomer
            // 
            this.textBoxPhoneRoomer.Location = new System.Drawing.Point(284, 215);
            this.textBoxPhoneRoomer.Name = "textBoxPhoneRoomer";
            this.textBoxPhoneRoomer.Size = new System.Drawing.Size(304, 26);
            this.textBoxPhoneRoomer.TabIndex = 3;
            // 
            // textBoxNameRoomer
            // 
            this.textBoxNameRoomer.Location = new System.Drawing.Point(284, 89);
            this.textBoxNameRoomer.Name = "textBoxNameRoomer";
            this.textBoxNameRoomer.Size = new System.Drawing.Size(304, 26);
            this.textBoxNameRoomer.TabIndex = 4;
            // 
            // textBoxSurnameRoomer
            // 
            this.textBoxSurnameRoomer.Location = new System.Drawing.Point(284, 50);
            this.textBoxSurnameRoomer.Name = "textBoxSurnameRoomer";
            this.textBoxSurnameRoomer.Size = new System.Drawing.Size(304, 26);
            this.textBoxSurnameRoomer.TabIndex = 5;
            // 
            // comboBoxNumRoom
            // 
            this.comboBoxNumRoom.FormattingEnabled = true;
            this.comboBoxNumRoom.Location = new System.Drawing.Point(284, 261);
            this.comboBoxNumRoom.Name = "comboBoxNumRoom";
            this.comboBoxNumRoom.Size = new System.Drawing.Size(304, 28);
            this.comboBoxNumRoom.TabIndex = 6;
            // 
            // buttonAddRoomer
            // 
            this.buttonAddRoomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddRoomer.Location = new System.Drawing.Point(373, 319);
            this.buttonAddRoomer.Name = "buttonAddRoomer";
            this.buttonAddRoomer.Size = new System.Drawing.Size(134, 35);
            this.buttonAddRoomer.TabIndex = 7;
            this.buttonAddRoomer.Text = "Добавить";
            this.buttonAddRoomer.UseVisualStyleBackColor = true;
            this.buttonAddRoomer.Click += new System.EventHandler(this.buttonAddRoomer_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(69, 264);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "№ комнаты";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(69, 218);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "Телефон";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(69, 175);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 20);
            this.label5.TabIndex = 12;
            this.label5.Text = "Пасспорт";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(69, 134);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 20);
            this.label6.TabIndex = 13;
            this.label6.Text = "Отчество";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(69, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 20);
            this.label7.TabIndex = 14;
            this.label7.Text = "Имя";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(69, 53);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(81, 20);
            this.label8.TabIndex = 15;
            this.label8.Text = "Фамилия";
            // 
            // errorProviderRoomer
            // 
            this.errorProviderRoomer.BlinkRate = 500;
            this.errorProviderRoomer.ContainerControl = this;
            this.errorProviderRoomer.Icon = ((System.Drawing.Icon)(resources.GetObject("errorProviderRoomer.Icon")));
            // 
            // Roomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonAddRoomer);
            this.Controls.Add(this.comboBoxNumRoom);
            this.Controls.Add(this.textBoxSurnameRoomer);
            this.Controls.Add(this.textBoxNameRoomer);
            this.Controls.Add(this.textBoxPhoneRoomer);
            this.Controls.Add(this.textBoxPassportRoomer);
            this.Controls.Add(this.textBoxPatronymicRoomer);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Roomer";
            this.Text = "Постоялец";
            this.Load += new System.EventHandler(this.Roomer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderRoomer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBoxPatronymicRoomer;
        private System.Windows.Forms.TextBox textBoxPassportRoomer;
        private System.Windows.Forms.TextBox textBoxPhoneRoomer;
        private System.Windows.Forms.TextBox textBoxNameRoomer;
        private System.Windows.Forms.TextBox textBoxSurnameRoomer;
        private System.Windows.Forms.ComboBox comboBoxNumRoom;
        private System.Windows.Forms.Button buttonAddRoomer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ErrorProvider errorProviderRoomer;
    }
}