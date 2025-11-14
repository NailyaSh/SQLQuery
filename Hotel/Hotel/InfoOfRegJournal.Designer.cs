
namespace Hotel
{
    partial class InfoOfRegJournal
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
            this.RegJournalDataGridView = new System.Windows.Forms.DataGridView();
            this.AddRegJournalbutton = new System.Windows.Forms.Button();
            this.UpdateRegJournalbutton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.RegJournalDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(320, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Регистрационный журнал";
            // 
            // RegJournalDataGridView
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.AppWorkspace;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.RegJournalDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.RegJournalDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.RegJournalDataGridView.Location = new System.Drawing.Point(23, 59);
            this.RegJournalDataGridView.Name = "RegJournalDataGridView";
            this.RegJournalDataGridView.RowHeadersWidth = 62;
            this.RegJournalDataGridView.RowTemplate.Height = 28;
            this.RegJournalDataGridView.Size = new System.Drawing.Size(802, 383);
            this.RegJournalDataGridView.TabIndex = 2;
            // 
            // AddRegJournalbutton
            // 
            this.AddRegJournalbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddRegJournalbutton.Location = new System.Drawing.Point(23, 468);
            this.AddRegJournalbutton.Name = "AddRegJournalbutton";
            this.AddRegJournalbutton.Size = new System.Drawing.Size(134, 35);
            this.AddRegJournalbutton.TabIndex = 5;
            this.AddRegJournalbutton.Text = "Добавить";
            this.AddRegJournalbutton.UseVisualStyleBackColor = true;
            this.AddRegJournalbutton.Click += new System.EventHandler(this.AddRegJournalbutton_Click);
            // 
            // UpdateRegJournalbutton
            // 
            this.UpdateRegJournalbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UpdateRegJournalbutton.Location = new System.Drawing.Point(23, 524);
            this.UpdateRegJournalbutton.Name = "UpdateRegJournalbutton";
            this.UpdateRegJournalbutton.Size = new System.Drawing.Size(134, 35);
            this.UpdateRegJournalbutton.TabIndex = 6;
            this.UpdateRegJournalbutton.Text = "Обновить";
            this.UpdateRegJournalbutton.UseVisualStyleBackColor = true;
            this.UpdateRegJournalbutton.Click += new System.EventHandler(this.UpdateRegJournalbutton_Click);
            // 
            // InfoOfRegJournal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 600);
            this.Controls.Add(this.UpdateRegJournalbutton);
            this.Controls.Add(this.AddRegJournalbutton);
            this.Controls.Add(this.RegJournalDataGridView);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InfoOfRegJournal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoOfRegJournal";
            this.Load += new System.EventHandler(this.InfoOfRegJournal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.RegJournalDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView RegJournalDataGridView;
        private System.Windows.Forms.Button AddRegJournalbutton;
        private System.Windows.Forms.Button UpdateRegJournalbutton;
    }
}