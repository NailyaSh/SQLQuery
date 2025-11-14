
namespace Hotel
{
    partial class InfoOfAdmin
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.AdminDataGridView = new System.Windows.Forms.DataGridView();
            this.DeleteAdminbutton = new System.Windows.Forms.Button();
            this.AddAdminbutton = new System.Windows.Forms.Button();
            this.UpdateAdminbutton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.AdminDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(355, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Администраторы";
            // 
            // AdminDataGridView
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.AppWorkspace;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.AdminDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.AdminDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.AdminDataGridView.Location = new System.Drawing.Point(23, 59);
            this.AdminDataGridView.Name = "AdminDataGridView";
            this.AdminDataGridView.RowHeadersWidth = 62;
            this.AdminDataGridView.RowTemplate.Height = 28;
            this.AdminDataGridView.Size = new System.Drawing.Size(802, 383);
            this.AdminDataGridView.TabIndex = 3;
            // 
            // DeleteAdminbutton
            // 
            this.DeleteAdminbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteAdminbutton.Location = new System.Drawing.Point(23, 524);
            this.DeleteAdminbutton.Name = "DeleteAdminbutton";
            this.DeleteAdminbutton.Size = new System.Drawing.Size(134, 35);
            this.DeleteAdminbutton.TabIndex = 6;
            this.DeleteAdminbutton.Text = "Удалить";
            this.DeleteAdminbutton.UseVisualStyleBackColor = true;
            this.DeleteAdminbutton.Click += new System.EventHandler(this.DeleteAdminbutton_Click);
            // 
            // AddAdminbutton
            // 
            this.AddAdminbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddAdminbutton.Location = new System.Drawing.Point(23, 468);
            this.AddAdminbutton.Name = "AddAdminbutton";
            this.AddAdminbutton.Size = new System.Drawing.Size(134, 35);
            this.AddAdminbutton.TabIndex = 5;
            this.AddAdminbutton.Text = "Добавить";
            this.AddAdminbutton.UseVisualStyleBackColor = true;
            this.AddAdminbutton.Click += new System.EventHandler(this.AddAdminbutton_Click);
            // 
            // UpdateAdminbutton
            // 
            this.UpdateAdminbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UpdateAdminbutton.Location = new System.Drawing.Point(23, 580);
            this.UpdateAdminbutton.Name = "UpdateAdminbutton";
            this.UpdateAdminbutton.Size = new System.Drawing.Size(134, 35);
            this.UpdateAdminbutton.TabIndex = 7;
            this.UpdateAdminbutton.Text = "Обновить";
            this.UpdateAdminbutton.UseVisualStyleBackColor = true;
            this.UpdateAdminbutton.Click += new System.EventHandler(this.UpdateAdminbutton_Click);
            // 
            // InfoOfAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 635);
            this.Controls.Add(this.UpdateAdminbutton);
            this.Controls.Add(this.DeleteAdminbutton);
            this.Controls.Add(this.AddAdminbutton);
            this.Controls.Add(this.AdminDataGridView);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InfoOfAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoOfAdmin";
            this.Load += new System.EventHandler(this.InfoOfAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.AdminDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView AdminDataGridView;
        private System.Windows.Forms.Button DeleteAdminbutton;
        private System.Windows.Forms.Button AddAdminbutton;
        private System.Windows.Forms.Button UpdateAdminbutton;
    }
}