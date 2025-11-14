namespace Hotel
{
    partial class CheckRoomer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckRoomer));
            this.buttonAddRoomer = new System.Windows.Forms.Button();
            this.comboBoxNumRoom = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonAddRoomer
            // 
            this.buttonAddRoomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddRoomer.Location = new System.Drawing.Point(133, 191);
            this.buttonAddRoomer.Name = "buttonAddRoomer";
            this.buttonAddRoomer.Size = new System.Drawing.Size(134, 35);
            this.buttonAddRoomer.TabIndex = 8;
            this.buttonAddRoomer.Text = "Добавить";
            this.buttonAddRoomer.UseVisualStyleBackColor = true;
            this.buttonAddRoomer.Click += new System.EventHandler(this.buttonAddRoomer_Click);
            // 
            // comboBoxNumRoom
            // 
            this.comboBoxNumRoom.FormattingEnabled = true;
            this.comboBoxNumRoom.Location = new System.Drawing.Point(133, 147);
            this.comboBoxNumRoom.Name = "comboBoxNumRoom";
            this.comboBoxNumRoom.Size = new System.Drawing.Size(134, 28);
            this.comboBoxNumRoom.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(307, 80);
            this.label1.TabIndex = 10;
            this.label1.Text = "Указанный постоялец числится в базе,\r\nчтобы провести процедуру заселения,\r\nпровер" +
    "ьте выселен ли он, далее\r\nвведите № комнаты";
            // 
            // CheckRoomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 279);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxNumRoom);
            this.Controls.Add(this.buttonAddRoomer);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CheckRoomer";
            this.Text = "Проверка постояльца";
            this.Load += new System.EventHandler(this.CheckRoomer_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonAddRoomer;
        private System.Windows.Forms.ComboBox comboBoxNumRoom;
        private System.Windows.Forms.Label label1;
    }
}