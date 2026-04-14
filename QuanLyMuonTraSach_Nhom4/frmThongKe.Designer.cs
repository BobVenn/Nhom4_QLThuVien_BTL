namespace QuanLyMuonTraSach_Nhom4
{
    partial class frmThongKe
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
            this.rdbDangMuon = new System.Windows.Forms.RadioButton();
            this.rdbQuaHan = new System.Windows.Forms.RadioButton();
            this.dgvThongKe = new System.Windows.Forms.DataGridView();
            this.btnThongKe = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).BeginInit();
            this.SuspendLayout();
            // 
            // rdbDangMuon
            // 
            this.rdbDangMuon.AutoSize = true;
            this.rdbDangMuon.Location = new System.Drawing.Point(119, 71);
            this.rdbDangMuon.Name = "rdbDangMuon";
            this.rdbDangMuon.Size = new System.Drawing.Size(158, 24);
            this.rdbDangMuon.TabIndex = 0;
            this.rdbDangMuon.TabStop = true;
            this.rdbDangMuon.Text = "Sách Đang Mượn";
            this.rdbDangMuon.UseVisualStyleBackColor = true;
            // 
            // rdbQuaHan
            // 
            this.rdbQuaHan.AutoSize = true;
            this.rdbQuaHan.Location = new System.Drawing.Point(398, 71);
            this.rdbQuaHan.Name = "rdbQuaHan";
            this.rdbQuaHan.Size = new System.Drawing.Size(139, 24);
            this.rdbQuaHan.TabIndex = 1;
            this.rdbQuaHan.TabStop = true;
            this.rdbQuaHan.Text = "Sách Quá Hạn";
            this.rdbQuaHan.UseVisualStyleBackColor = true;
            // 
            // dgvThongKe
            // 
            this.dgvThongKe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThongKe.Location = new System.Drawing.Point(35, 110);
            this.dgvThongKe.Name = "dgvThongKe";
            this.dgvThongKe.RowHeadersWidth = 62;
            this.dgvThongKe.RowTemplate.Height = 28;
            this.dgvThongKe.Size = new System.Drawing.Size(607, 183);
            this.dgvThongKe.TabIndex = 2;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(281, 332);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(110, 39);
            this.btnThongKe.TabIndex = 3;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.dgvThongKe);
            this.Controls.Add(this.rdbQuaHan);
            this.Controls.Add(this.rdbDangMuon);
            this.Name = "frmThongKe";
            this.Text = "frmThongKe";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rdbDangMuon;
        private System.Windows.Forms.RadioButton rdbQuaHan;
        private System.Windows.Forms.DataGridView dgvThongKe;
        private System.Windows.Forms.Button btnThongKe;
    }
}