namespace ParkingLotProgram
{
    partial class Form1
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
            this.mainTitle = new System.Windows.Forms.Label();
            this.newDataBtn = new System.Windows.Forms.Button();
            this.existingDataBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // mainTitle
            // 
            this.mainTitle.AutoSize = true;
            this.mainTitle.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainTitle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mainTitle.Location = new System.Drawing.Point(40, 38);
            this.mainTitle.Name = "mainTitle";
            this.mainTitle.Size = new System.Drawing.Size(503, 45);
            this.mainTitle.TabIndex = 0;
            this.mainTitle.Text = "JROTC parking lot program";
            this.mainTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // newDataBtn
            // 
            this.newDataBtn.BackColor = System.Drawing.Color.Gold;
            this.newDataBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.newDataBtn.FlatAppearance.BorderSize = 0;
            this.newDataBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newDataBtn.Location = new System.Drawing.Point(112, 239);
            this.newDataBtn.Name = "newDataBtn";
            this.newDataBtn.Size = new System.Drawing.Size(172, 72);
            this.newDataBtn.TabIndex = 1;
            this.newDataBtn.Text = "Add new data";
            this.newDataBtn.UseVisualStyleBackColor = false;
            this.newDataBtn.Visible = false;
            this.newDataBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // existingDataBtn
            // 
            this.existingDataBtn.BackColor = System.Drawing.Color.Gold;
            this.existingDataBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.existingDataBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.existingDataBtn.Location = new System.Drawing.Point(466, 239);
            this.existingDataBtn.Name = "existingDataBtn";
            this.existingDataBtn.Size = new System.Drawing.Size(172, 72);
            this.existingDataBtn.TabIndex = 2;
            this.existingDataBtn.Text = "View existing data";
            this.existingDataBtn.UseVisualStyleBackColor = false;
            this.existingDataBtn.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.existingDataBtn);
            this.Controls.Add(this.newDataBtn);
            this.Controls.Add(this.mainTitle);
            this.Name = "Form1";
            this.Text = "Parking lot program";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label mainTitle;
        private System.Windows.Forms.Button newDataBtn;
        private System.Windows.Forms.Button existingDataBtn;
    }
}

