
namespace Hotel
{
    partial class InfoOfRoomer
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.RoomerDataGridView = new System.Windows.Forms.DataGridView();
            this.AddRoomerbutton = new System.Windows.Forms.Button();
            this.DeleteRoomerbutton = new System.Windows.Forms.Button();
            this.UpdateRoomerbutton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxSearchRoomer = new System.Windows.Forms.TextBox();
            this.SearchRoomer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.RoomerDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(375, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Постояльцы";
            // 
            // RoomerDataGridView
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.AppWorkspace;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.RoomerDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.RoomerDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.RoomerDataGridView.Location = new System.Drawing.Point(23, 85);
            this.RoomerDataGridView.Name = "RoomerDataGridView";
            this.RoomerDataGridView.RowHeadersWidth = 62;
            this.RoomerDataGridView.RowTemplate.Height = 28;
            this.RoomerDataGridView.Size = new System.Drawing.Size(802, 383);
            this.RoomerDataGridView.TabIndex = 2;
            // 
            // AddRoomerbutton
            // 
            this.AddRoomerbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddRoomerbutton.Location = new System.Drawing.Point(23, 494);
            this.AddRoomerbutton.Name = "AddRoomerbutton";
            this.AddRoomerbutton.Size = new System.Drawing.Size(134, 35);
            this.AddRoomerbutton.TabIndex = 3;
            this.AddRoomerbutton.Text = "Добавить";
            this.AddRoomerbutton.UseVisualStyleBackColor = true;
            this.AddRoomerbutton.Click += new System.EventHandler(this.AddRoomerbutton_Click);
            // 
            // DeleteRoomerbutton
            // 
            this.DeleteRoomerbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteRoomerbutton.Location = new System.Drawing.Point(23, 550);
            this.DeleteRoomerbutton.Name = "DeleteRoomerbutton";
            this.DeleteRoomerbutton.Size = new System.Drawing.Size(134, 35);
            this.DeleteRoomerbutton.TabIndex = 4;
            this.DeleteRoomerbutton.Text = "Выселить";
            this.DeleteRoomerbutton.UseVisualStyleBackColor = true;
            this.DeleteRoomerbutton.Click += new System.EventHandler(this.DeleteRoomerbutton_Click);
            // 
            // UpdateRoomerbutton
            // 
            this.UpdateRoomerbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UpdateRoomerbutton.Location = new System.Drawing.Point(23, 606);
            this.UpdateRoomerbutton.Name = "UpdateRoomerbutton";
            this.UpdateRoomerbutton.Size = new System.Drawing.Size(134, 35);
            this.UpdateRoomerbutton.TabIndex = 7;
            this.UpdateRoomerbutton.Text = "Обновить";
            this.UpdateRoomerbutton.UseVisualStyleBackColor = true;
            this.UpdateRoomerbutton.Click += new System.EventHandler(this.UpdateRoomerbutton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "Поиск";
            // 
            // textBoxSearchRoomer
            // 
            this.textBoxSearchRoomer.Location = new System.Drawing.Point(107, 45);
            this.textBoxSearchRoomer.Name = "textBoxSearchRoomer";
            this.textBoxSearchRoomer.Size = new System.Drawing.Size(564, 26);
            this.textBoxSearchRoomer.TabIndex = 9;
            // 
            // SearchRoomer
            // 
            this.SearchRoomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchRoomer.Location = new System.Drawing.Point(691, 44);
            this.SearchRoomer.Name = "SearchRoomer";
            this.SearchRoomer.Size = new System.Drawing.Size(134, 35);
            this.SearchRoomer.TabIndex = 10;
            this.SearchRoomer.Text = "Найти";
            this.SearchRoomer.UseVisualStyleBackColor = true;
            this.SearchRoomer.Click += new System.EventHandler(this.SearchRoomer_Click);
            // 
            // InfoOfRoomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 644);
            this.Controls.Add(this.SearchRoomer);
            this.Controls.Add(this.textBoxSearchRoomer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.UpdateRoomerbutton);
            this.Controls.Add(this.DeleteRoomerbutton);
            this.Controls.Add(this.AddRoomerbutton);
            this.Controls.Add(this.RoomerDataGridView);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InfoOfRoomer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoOfRoomer";
            this.Load += new System.EventHandler(this.InfoOfRoomer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.RoomerDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView RoomerDataGridView;
        private System.Windows.Forms.Button AddRoomerbutton;
        private System.Windows.Forms.Button DeleteRoomerbutton;
        private System.Windows.Forms.Button UpdateRoomerbutton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxSearchRoomer;
        private System.Windows.Forms.Button SearchRoomer;
    }
}