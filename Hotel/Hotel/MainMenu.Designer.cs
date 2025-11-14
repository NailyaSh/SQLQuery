namespace Hotel
{
    partial class MainMenu
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenu));
            this.TableOfRoomButton = new System.Windows.Forms.Button();
            this.TableOfRoomerButton = new System.Windows.Forms.Button();
            this.TableOfRegJournalButton = new System.Windows.Forms.Button();
            this.TableOfAdminButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // TableOfRoomButton
            // 
            this.TableOfRoomButton.BackColor = System.Drawing.Color.White;
            this.TableOfRoomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TableOfRoomButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TableOfRoomButton.Location = new System.Drawing.Point(2, 13);
            this.TableOfRoomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TableOfRoomButton.Name = "TableOfRoomButton";
            this.TableOfRoomButton.Size = new System.Drawing.Size(306, 49);
            this.TableOfRoomButton.TabIndex = 0;
            this.TableOfRoomButton.Text = "Номера";
            this.TableOfRoomButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TableOfRoomButton.UseVisualStyleBackColor = false;
            this.TableOfRoomButton.Click += new System.EventHandler(this.TableOfRoomButton_Click);
            // 
            // TableOfRoomerButton
            // 
            this.TableOfRoomerButton.BackColor = System.Drawing.Color.White;
            this.TableOfRoomerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TableOfRoomerButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TableOfRoomerButton.Location = new System.Drawing.Point(2, 69);
            this.TableOfRoomerButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TableOfRoomerButton.Name = "TableOfRoomerButton";
            this.TableOfRoomerButton.Size = new System.Drawing.Size(306, 49);
            this.TableOfRoomerButton.TabIndex = 1;
            this.TableOfRoomerButton.Text = "Постояльцы";
            this.TableOfRoomerButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TableOfRoomerButton.UseVisualStyleBackColor = false;
            this.TableOfRoomerButton.Click += new System.EventHandler(this.TableOfRoomerButton_Click);
            // 
            // TableOfRegJournalButton
            // 
            this.TableOfRegJournalButton.BackColor = System.Drawing.Color.White;
            this.TableOfRegJournalButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TableOfRegJournalButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TableOfRegJournalButton.Location = new System.Drawing.Point(2, 182);
            this.TableOfRegJournalButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TableOfRegJournalButton.Name = "TableOfRegJournalButton";
            this.TableOfRegJournalButton.Size = new System.Drawing.Size(306, 49);
            this.TableOfRegJournalButton.TabIndex = 3;
            this.TableOfRegJournalButton.Text = "Регистрационный журнал";
            this.TableOfRegJournalButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TableOfRegJournalButton.UseVisualStyleBackColor = false;
            this.TableOfRegJournalButton.Click += new System.EventHandler(this.TableOfRegJournalButton_Click);
            // 
            // TableOfAdminButton
            // 
            this.TableOfAdminButton.BackColor = System.Drawing.Color.White;
            this.TableOfAdminButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TableOfAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TableOfAdminButton.Location = new System.Drawing.Point(2, 126);
            this.TableOfAdminButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TableOfAdminButton.Name = "TableOfAdminButton";
            this.TableOfAdminButton.Size = new System.Drawing.Size(306, 49);
            this.TableOfAdminButton.TabIndex = 2;
            this.TableOfAdminButton.Text = "Администраторы";
            this.TableOfAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TableOfAdminButton.UseVisualStyleBackColor = false;
            this.TableOfAdminButton.Click += new System.EventHandler(this.TableOfAdminButton_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-9, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(317, 655);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1173, 654);
            this.Controls.Add(this.TableOfRegJournalButton);
            this.Controls.Add(this.TableOfAdminButton);
            this.Controls.Add(this.TableOfRoomerButton);
            this.Controls.Add(this.TableOfRoomButton);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "MainMenu";
            this.Text = "Отель";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button TableOfRoomButton;
        private System.Windows.Forms.Button TableOfRoomerButton;
        private System.Windows.Forms.Button TableOfRegJournalButton;
        private System.Windows.Forms.Button TableOfAdminButton;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

