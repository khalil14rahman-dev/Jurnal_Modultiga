namespace Jurnal_ModulTiga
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblPertanyaan = new System.Windows.Forms.Label();
            this.btnA = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnD = new System.Windows.Forms.Button();
            this.lblHasil = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.lblPertanyaan, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnA, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnB, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnC, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnD, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblHasil, 0, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lblPertanyaan
            // 
            this.lblPertanyaan.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.lblPertanyaan, 3);
            this.lblPertanyaan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPertanyaan.Location = new System.Drawing.Point(3, 0);
            this.lblPertanyaan.Name = "lblPertanyaan";
            this.lblPertanyaan.Size = new System.Drawing.Size(794, 112);
            this.lblPertanyaan.TabIndex = 0;
            this.lblPertanyaan.Text = "Apa fungsi utama dari GUI Builder?";
            this.lblPertanyaan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnA
            // 
            this.btnA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnA.Location = new System.Drawing.Point(3, 115);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(260, 106);
            this.btnA.TabIndex = 1;
            this.btnA.Text = "A";
            this.btnA.UseVisualStyleBackColor = true;
            this.btnA.Click += new System.EventHandler(this.btnA_Click);
            // 
            // btnB
            // 
            this.btnB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnB.Location = new System.Drawing.Point(535, 115);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(262, 106);
            this.btnB.TabIndex = 2;
            this.btnB.Text = "B";
            this.btnB.UseVisualStyleBackColor = true;
            this.btnB.Click += new System.EventHandler(this.btnB_Click);
            // 
            // btnC
            // 
            this.btnC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnC.Location = new System.Drawing.Point(3, 227);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(260, 106);
            this.btnC.TabIndex = 3;
            this.btnC.Text = "C";
            this.btnC.UseVisualStyleBackColor = true;
            this.btnC.Click += new System.EventHandler(this.btnC_Click);
            // 
            // btnD
            // 
            this.btnD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnD.Location = new System.Drawing.Point(535, 227);
            this.btnD.Name = "btnD";
            this.btnD.Size = new System.Drawing.Size(262, 106);
            this.btnD.TabIndex = 4;
            this.btnD.Text = "D";
            this.btnD.UseVisualStyleBackColor = true;
            this.btnD.Click += new System.EventHandler(this.btnD_Click);
            // 
            // lblHasil
            // 
            this.lblHasil.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.lblHasil, 3);
            this.lblHasil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHasil.Location = new System.Drawing.Point(3, 336);
            this.lblHasil.Name = "lblHasil";
            this.lblHasil.Size = new System.Drawing.Size(794, 114);
            this.lblHasil.TabIndex = 5;
            this.lblHasil.Text = "Hasil";
            this.lblHasil.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.btnD_Click);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblPertanyaan;
        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnD;
        private System.Windows.Forms.Label lblHasil;
    }
}

