namespace PNH.GUI
{
    partial class NHGUI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NHGUI));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_NCC = new System.Windows.Forms.ComboBox();
            this.textBox_MaPN = new System.Windows.Forms.TextBox();
            this.textBox_ThanhTien = new System.Windows.Forms.TextBox();
            this.button_AddPN = new System.Windows.Forms.Button();
            this.button_Save = new System.Windows.Forms.Button();
            this.groupBox_PhieuNhap = new System.Windows.Forms.GroupBox();
            this.dateTimePicker_NgayNhap = new System.Windows.Forms.DateTimePicker();
            this.button_AddSP = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.comboBox_MaPN = new System.Windows.Forms.ComboBox();
            this.comboBox_MaSP = new System.Windows.Forms.ComboBox();
            this.textBox_SoLuong = new System.Windows.Forms.TextBox();
            this.textBox_DonGia = new System.Windows.Forms.TextBox();
            this.button_Print = new System.Windows.Forms.Button();
            this.dataGridView_CTPN = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.suaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xoaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox_CTPN = new System.Windows.Forms.GroupBox();
            this.LamMoi_button = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.groupBox_PhieuNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_CTPN)).BeginInit();
            this.contextMenuStrip.SuspendLayout();
            this.groupBox_CTPN.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã phiếu nhập: ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(455, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Thành tiền:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ngày nhập:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(455, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Nhà cung cấp:";
            // 
            // comboBox_NCC
            // 
            this.comboBox_NCC.FormattingEnabled = true;
            this.comboBox_NCC.Location = new System.Drawing.Point(581, 33);
            this.comboBox_NCC.Name = "comboBox_NCC";
            this.comboBox_NCC.Size = new System.Drawing.Size(231, 25);
            this.comboBox_NCC.TabIndex = 4;
            // 
            // textBox_MaPN
            // 
            this.textBox_MaPN.Location = new System.Drawing.Point(173, 32);
            this.textBox_MaPN.Name = "textBox_MaPN";
            this.textBox_MaPN.Size = new System.Drawing.Size(231, 25);
            this.textBox_MaPN.TabIndex = 5;
            // 
            // textBox_ThanhTien
            // 
            this.textBox_ThanhTien.Location = new System.Drawing.Point(581, 94);
            this.textBox_ThanhTien.Name = "textBox_ThanhTien";
            this.textBox_ThanhTien.Size = new System.Drawing.Size(231, 25);
            this.textBox_ThanhTien.TabIndex = 6;
            // 
            // button_AddPN
            // 
            this.button_AddPN.BackColor = System.Drawing.Color.White;
            this.button_AddPN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_AddPN.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_AddPN.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_AddPN.Image = ((System.Drawing.Image)(resources.GetObject("button_AddPN.Image")));
            this.button_AddPN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_AddPN.Location = new System.Drawing.Point(342, 139);
            this.button_AddPN.Name = "button_AddPN";
            this.button_AddPN.Size = new System.Drawing.Size(189, 72);
            this.button_AddPN.TabIndex = 8;
            this.button_AddPN.Text = "Tạo phiếu nhập";
            this.button_AddPN.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_AddPN.UseVisualStyleBackColor = false;
            this.button_AddPN.Click += new System.EventHandler(this.button_AddPN_Click);
            // 
            // button_Save
            // 
            this.button_Save.BackColor = System.Drawing.Color.White;
            this.button_Save.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_Save.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Save.Image = ((System.Drawing.Image)(resources.GetObject("button_Save.Image")));
            this.button_Save.Location = new System.Drawing.Point(619, 139);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(193, 72);
            this.button_Save.TabIndex = 9;
            this.button_Save.Text = "Lưu phiếu nhập";
            this.button_Save.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_Save.UseVisualStyleBackColor = false;
            this.button_Save.Click += new System.EventHandler(this.button_Save_Click);
            // 
            // groupBox_PhieuNhap
            // 
            this.groupBox_PhieuNhap.Controls.Add(this.dateTimePicker_NgayNhap);
            this.groupBox_PhieuNhap.Controls.Add(this.button_Save);
            this.groupBox_PhieuNhap.Controls.Add(this.button_AddPN);
            this.groupBox_PhieuNhap.Controls.Add(this.button_AddSP);
            this.groupBox_PhieuNhap.Controls.Add(this.textBox_ThanhTien);
            this.groupBox_PhieuNhap.Controls.Add(this.textBox_MaPN);
            this.groupBox_PhieuNhap.Controls.Add(this.comboBox_NCC);
            this.groupBox_PhieuNhap.Controls.Add(this.label4);
            this.groupBox_PhieuNhap.Controls.Add(this.label3);
            this.groupBox_PhieuNhap.Controls.Add(this.label2);
            this.groupBox_PhieuNhap.Controls.Add(this.label1);
            this.groupBox_PhieuNhap.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox_PhieuNhap.Location = new System.Drawing.Point(18, 26);
            this.groupBox_PhieuNhap.Name = "groupBox_PhieuNhap";
            this.groupBox_PhieuNhap.Size = new System.Drawing.Size(860, 230);
            this.groupBox_PhieuNhap.TabIndex = 10;
            this.groupBox_PhieuNhap.TabStop = false;
            this.groupBox_PhieuNhap.Text = "Phiếu nhập";
            this.groupBox_PhieuNhap.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // dateTimePicker_NgayNhap
            // 
            this.dateTimePicker_NgayNhap.CustomFormat = "";
            this.dateTimePicker_NgayNhap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker_NgayNhap.Location = new System.Drawing.Point(173, 94);
            this.dateTimePicker_NgayNhap.Name = "dateTimePicker_NgayNhap";
            this.dateTimePicker_NgayNhap.Size = new System.Drawing.Size(231, 25);
            this.dateTimePicker_NgayNhap.TabIndex = 10;
            // 
            // button_AddSP
            // 
            this.button_AddSP.BackColor = System.Drawing.Color.White;
            this.button_AddSP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_AddSP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_AddSP.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_AddSP.Image = ((System.Drawing.Image)(resources.GetObject("button_AddSP.Image")));
            this.button_AddSP.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_AddSP.Location = new System.Drawing.Point(34, 144);
            this.button_AddSP.Name = "button_AddSP";
            this.button_AddSP.Size = new System.Drawing.Size(191, 67);
            this.button_AddSP.TabIndex = 15;
            this.button_AddSP.Text = "Thêm sản phẩm";
            this.button_AddSP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_AddSP.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_AddSP.UseVisualStyleBackColor = false;
            this.button_AddSP.Click += new System.EventHandler(this.button_AddSP_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 99);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 20);
            this.label5.TabIndex = 11;
            this.label5.Text = "Đơn giá:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(137, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "Mã phiếu nhập: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 150);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 20);
            this.label7.TabIndex = 13;
            this.label7.Text = "Mã sản phẩm:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 210);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 20);
            this.label8.TabIndex = 14;
            this.label8.Text = "Số lượng:";
            // 
            // comboBox_MaPN
            // 
            this.comboBox_MaPN.FormattingEnabled = true;
            this.comboBox_MaPN.Location = new System.Drawing.Point(6, 71);
            this.comboBox_MaPN.Name = "comboBox_MaPN";
            this.comboBox_MaPN.Size = new System.Drawing.Size(231, 25);
            this.comboBox_MaPN.TabIndex = 10;
            this.comboBox_MaPN.SelectedIndexChanged += new System.EventHandler(this.comboBox_MaPN_SelectedIndexChanged);
            // 
            // comboBox_MaSP
            // 
            this.comboBox_MaSP.FormattingEnabled = true;
            this.comboBox_MaSP.Location = new System.Drawing.Point(6, 173);
            this.comboBox_MaSP.Name = "comboBox_MaSP";
            this.comboBox_MaSP.Size = new System.Drawing.Size(231, 25);
            this.comboBox_MaSP.TabIndex = 11;
            this.comboBox_MaSP.SelectedIndexChanged += new System.EventHandler(this.comboBox_MaSP_SelectedIndexChanged);
            // 
            // textBox_SoLuong
            // 
            this.textBox_SoLuong.Location = new System.Drawing.Point(6, 233);
            this.textBox_SoLuong.Name = "textBox_SoLuong";
            this.textBox_SoLuong.Size = new System.Drawing.Size(231, 25);
            this.textBox_SoLuong.TabIndex = 10;
            // 
            // textBox_DonGia
            // 
            this.textBox_DonGia.Location = new System.Drawing.Point(6, 122);
            this.textBox_DonGia.Name = "textBox_DonGia";
            this.textBox_DonGia.Size = new System.Drawing.Size(231, 25);
            this.textBox_DonGia.TabIndex = 11;
            // 
            // button_Print
            // 
            this.button_Print.BackColor = System.Drawing.Color.White;
            this.button_Print.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Print.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_Print.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Print.Image = ((System.Drawing.Image)(resources.GetObject("button_Print.Image")));
            this.button_Print.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_Print.Location = new System.Drawing.Point(10, 283);
            this.button_Print.Name = "button_Print";
            this.button_Print.Size = new System.Drawing.Size(191, 105);
            this.button_Print.TabIndex = 16;
            this.button_Print.Text = "In phiếu nhập";
            this.button_Print.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_Print.UseVisualStyleBackColor = false;
            this.button_Print.Click += new System.EventHandler(this.button_Print_Click);
            // 
            // dataGridView_CTPN
            // 
            this.dataGridView_CTPN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_CTPN.ContextMenuStrip = this.contextMenuStrip;
            this.dataGridView_CTPN.Location = new System.Drawing.Point(270, 42);
            this.dataGridView_CTPN.Name = "dataGridView_CTPN";
            this.dataGridView_CTPN.RowHeadersWidth = 51;
            this.dataGridView_CTPN.RowTemplate.Height = 24;
            this.dataGridView_CTPN.Size = new System.Drawing.Size(563, 295);
            this.dataGridView_CTPN.TabIndex = 17;
            this.dataGridView_CTPN.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CTPN_CellClick);
            this.dataGridView_CTPN.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CTPN_CellContentClick_1);
            this.dataGridView_CTPN.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CTPN_CellMouseDown);
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.suaToolStripMenuItem,
            this.xoaToolStripMenuItem});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.Size = new System.Drawing.Size(105, 52);
            this.contextMenuStrip.Text = "Sửa";
            // 
            // suaToolStripMenuItem
            // 
            this.suaToolStripMenuItem.Name = "suaToolStripMenuItem";
            this.suaToolStripMenuItem.Size = new System.Drawing.Size(104, 24);
            this.suaToolStripMenuItem.Text = "Sửa";
            this.suaToolStripMenuItem.Click += new System.EventHandler(this.suaToolStripMenuItem_Click);
            // 
            // xoaToolStripMenuItem
            // 
            this.xoaToolStripMenuItem.Name = "xoaToolStripMenuItem";
            this.xoaToolStripMenuItem.Size = new System.Drawing.Size(104, 24);
            this.xoaToolStripMenuItem.Text = "Xóa";
            this.xoaToolStripMenuItem.Click += new System.EventHandler(this.xoaToolStripMenuItem_Click);
            // 
            // groupBox_CTPN
            // 
            this.groupBox_CTPN.Controls.Add(this.LamMoi_button);
            this.groupBox_CTPN.Controls.Add(this.button5);
            this.groupBox_CTPN.Controls.Add(this.dataGridView_CTPN);
            this.groupBox_CTPN.Controls.Add(this.button_Print);
            this.groupBox_CTPN.Controls.Add(this.textBox_SoLuong);
            this.groupBox_CTPN.Controls.Add(this.textBox_DonGia);
            this.groupBox_CTPN.Controls.Add(this.comboBox_MaPN);
            this.groupBox_CTPN.Controls.Add(this.comboBox_MaSP);
            this.groupBox_CTPN.Controls.Add(this.label8);
            this.groupBox_CTPN.Controls.Add(this.label7);
            this.groupBox_CTPN.Controls.Add(this.label6);
            this.groupBox_CTPN.Controls.Add(this.label5);
            this.groupBox_CTPN.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox_CTPN.Location = new System.Drawing.Point(18, 262);
            this.groupBox_CTPN.Name = "groupBox_CTPN";
            this.groupBox_CTPN.Size = new System.Drawing.Size(860, 414);
            this.groupBox_CTPN.TabIndex = 18;
            this.groupBox_CTPN.TabStop = false;
            this.groupBox_CTPN.Text = "Chi tiết phiếu nhập";
            // 
            // LamMoi_button
            // 
            this.LamMoi_button.BackColor = System.Drawing.SystemColors.Window;
            this.LamMoi_button.Location = new System.Drawing.Point(628, 343);
            this.LamMoi_button.Name = "LamMoi_button";
            this.LamMoi_button.Size = new System.Drawing.Size(97, 56);
            this.LamMoi_button.TabIndex = 19;
            this.LamMoi_button.Text = "Làm Mới";
            this.LamMoi_button.UseVisualStyleBackColor = false;
            this.LamMoi_button.Click += new System.EventHandler(this.LamMoi_button_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.White;
            this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button5.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Image = ((System.Drawing.Image)(resources.GetObject("button5.Image")));
            this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button5.Location = new System.Drawing.Point(745, 343);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(88, 56);
            this.button5.TabIndex = 18;
            this.button5.Text = "Thoát";
            this.button5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // NHGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(890, 691);
            this.Controls.Add(this.groupBox_CTPN);
            this.Controls.Add(this.groupBox_PhieuNhap);
            this.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "NHGUI";
            this.ShowIcon = false;
            this.Text = "Phiếu nhập hàng";
            this.Load += new System.EventHandler(this.NHGUI_Load);
            this.groupBox_PhieuNhap.ResumeLayout(false);
            this.groupBox_PhieuNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_CTPN)).EndInit();
            this.contextMenuStrip.ResumeLayout(false);
            this.groupBox_CTPN.ResumeLayout(false);
            this.groupBox_CTPN.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox_NCC;
        private System.Windows.Forms.TextBox textBox_MaPN;
        private System.Windows.Forms.TextBox textBox_ThanhTien;
        private System.Windows.Forms.Button button_AddPN;
        private System.Windows.Forms.Button button_Save;
        private System.Windows.Forms.GroupBox groupBox_PhieuNhap;
        private System.Windows.Forms.DateTimePicker dateTimePicker_NgayNhap;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboBox_MaPN;
        private System.Windows.Forms.ComboBox comboBox_MaSP;
        private System.Windows.Forms.TextBox textBox_SoLuong;
        private System.Windows.Forms.TextBox textBox_DonGia;
        private System.Windows.Forms.Button button_AddSP;
        private System.Windows.Forms.Button button_Print;
        private System.Windows.Forms.DataGridView dataGridView_CTPN;
        private System.Windows.Forms.GroupBox groupBox_CTPN;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem suaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xoaToolStripMenuItem;
        private System.Windows.Forms.Button LamMoi_button;
    }
}

