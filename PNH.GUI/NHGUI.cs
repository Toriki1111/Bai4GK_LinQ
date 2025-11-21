using PNH.BUS;
using PNH.DTO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace PNH.GUI
{
    public partial class NHGUI : Form
    {
        SanPhamBUS sanPhamBUS = new SanPhamBUS();
        PhieuNhapBUS phieuNhapBUS = new PhieuNhapBUS();
        NhaCungCapBUS nhaCungCapBUS = new NhaCungCapBUS();
        ChiTietPhieuNhapBUS chiTietPhieuNhapBUS = new ChiTietPhieuNhapBUS();
        private ContextMenuStrip contextMenu;
        private ToolStripMenuItem menuItemSua;
        private ToolStripMenuItem menuItemXoa;
        bool isCreatingPN = false;

        public NHGUI()
        {
            InitializeComponent();
            InitializeCustomComponents();
            AddEventHandlers();
        }

        private void InitializeCustomComponents()
        {
            contextMenu = new ContextMenuStrip();
            menuItemSua = new ToolStripMenuItem("Sửa");
            menuItemXoa = new ToolStripMenuItem("Xóa");
            contextMenu.Items.AddRange(new ToolStripItem[] { menuItemSua, menuItemXoa });
            dataGridView_CTPN.ContextMenuStrip = contextMenu;
            menuItemSua.Click += new EventHandler(suaToolStripMenuItem_Click);
            menuItemXoa.Click += new EventHandler(xoaToolStripMenuItem_Click);
            dataGridView_CTPN.CellMouseDown += new DataGridViewCellMouseEventHandler(dataGridView_CTPN_CellMouseDown);
        }

        private void LoadData()
        {
            dataGridView_CTPN.DataSource = chiTietPhieuNhapBUS.getAllChiTietPhieuNhap();
            dataGridView_CTPN.Columns["MaPhieuNhap"].HeaderText = "Mã phiếu nhập";
            dataGridView_CTPN.Columns["MaSanPham"].HeaderText = "Mã sản phẩm";
            dataGridView_CTPN.Columns["SoLuong"].HeaderText = "Số lượng";
            dataGridView_CTPN.Columns["DonGia"].HeaderText = "Đơn giá";
            dataGridView_CTPN.Columns["ThanhTien"].HeaderText = "Thành tiền";

            comboBox_NCC.DataSource = nhaCungCapBUS.GetAllNhaCungCap();
            comboBox_NCC.DisplayMember = "TenNCC";
            comboBox_NCC.ValueMember = "MaNCC";

            comboBox_MaSP.DataSource = sanPhamBUS.GetAllSanPham();
            comboBox_MaSP.DisplayMember = "TenSP";
            comboBox_MaSP.ValueMember = "MaSP";

            LoadPhieuNhapComboBox();

            if (comboBox_MaSP.Items.Count > 0)
                comboBox_MaSP.SelectedIndex = 0;
            if (comboBox_MaPN.Items.Count > 0)
                comboBox_MaPN.SelectedIndex = 0;

            textBox_DonGia.Enabled = false;
            textBox_SoLuong.Text = "0";
        }

        private void AddEventHandlers()
        {
            button_AddPN.Click += button_AddPN_Click;
            comboBox_MaPN.SelectedIndexChanged += comboBox_MaPN_SelectedIndexChanged;
            comboBox_MaSP.SelectedIndexChanged += comboBox_MaSP_SelectedIndexChanged;
            dataGridView_CTPN.CellClick += dataGridView_CTPN_CellClick;
        }

        private void RefreshDataGrid(string selectedMaPN = "Tất cả")
        {
            // Load ComboBox phiếu nhập
            var pnList = phieuNhapBUS.GetAllMaPhieuNhap();
            var allItem = new List<PhieuNhapDTO> { new PhieuNhapDTO { MaPhieuNhap = "Tất cả" } };
            allItem.AddRange(pnList);

            comboBox_MaPN.SelectedIndexChanged -= comboBox_MaPN_SelectedIndexChanged;
            comboBox_MaPN.DataSource = allItem;
            comboBox_MaPN.DisplayMember = "MaPhieuNhap";
            comboBox_MaPN.ValueMember = "MaPhieuNhap";
            comboBox_MaPN.SelectedIndexChanged += comboBox_MaPN_SelectedIndexChanged;

            if (!string.IsNullOrEmpty(selectedMaPN))
                comboBox_MaPN.SelectedValue = selectedMaPN;

            if (selectedMaPN == "Tất cả")
            {
                dataGridView_CTPN.DataSource = chiTietPhieuNhapBUS.getAllChiTietPhieuNhap();
                RefreshControlsForNewEntry();
            }
            else
            {
                dataGridView_CTPN.DataSource = chiTietPhieuNhapBUS.GetByMaPN(selectedMaPN);
                var pn = phieuNhapBUS.GetPhieuNhapById(selectedMaPN);
                if (pn != null)
                {
                    textBox_MaPN.Text = pn.MaPhieuNhap;
                    dateTimePicker_NgayNhap.Value = pn.NgayNhap;
                    comboBox_NCC.SelectedValue = pn.MaNhaCungCap;
                    textBox_ThanhTien.Text = pn.ThanhTien.ToString("N0");
                }
            }
        }

        private void NHGUI_Load(object sender, EventArgs e)
        {
            LoadData();
            RefreshDataGrid();
            SetFormState(false);
        }

        private void LoadPhieuNhapComboBox()
        {
            var pnList = phieuNhapBUS.GetAllMaPhieuNhap();
            comboBox_MaPN.DataSource = pnList;
            comboBox_MaPN.DisplayMember = "MaPhieuNhap";
            comboBox_MaPN.ValueMember = "MaPhieuNhap";
        }

        private void SetFormState(bool isCreatingNew)
        {
            textBox_MaPN.Enabled = isCreatingNew;
            dateTimePicker_NgayNhap.Enabled = isCreatingNew;
            comboBox_NCC.Enabled = isCreatingNew;
            button_Save.Enabled = isCreatingNew;

            if (Controls.Find("groupBox_ChiTietPhieuNhap", true).FirstOrDefault() is GroupBox gbChiTiet)
                gbChiTiet.Enabled = !isCreatingNew;

            if (isCreatingNew)
            {
                RefreshControlsForNewEntry();
                dataGridView_CTPN.DataSource = null;
                comboBox_MaPN.SelectedIndexChanged -= comboBox_MaPN_SelectedIndexChanged;
                comboBox_MaPN.DataSource = null;
                comboBox_MaPN.Items.Clear();
                comboBox_MaPN.Text = "";
                comboBox_MaPN.SelectedIndexChanged += comboBox_MaPN_SelectedIndexChanged;

                textBox_MaPN.Focus();
            }
            else
                textBox_ThanhTien.Enabled = false;
        }

        private void RefreshControlsForNewEntry()
        {
            comboBox_MaSP.SelectedIndex = -1;
            textBox_SoLuong.Text = "0";
            textBox_DonGia.Text = "";
            textBox_MaPN.Text = "";
            dateTimePicker_NgayNhap.Value = DateTime.Now;
            comboBox_NCC.SelectedIndex = -1;
            textBox_ThanhTien.Text = "";
        }

        private void RefreshDetailsAndHeader(string maPN)
        {
            dataGridView_CTPN.DataSource = chiTietPhieuNhapBUS.getAllChiTietPhieuNhap();
            PhieuNhapDTO pn = phieuNhapBUS.GetPhieuNhapById(maPN);
            if (pn != null)
                textBox_ThanhTien.Text = pn.ThanhTien.ToString("N0");
        }

        // ----------------------- Events ----------------------- //

        private void button_AddPN_Click(object sender, EventArgs e)
        {
            isCreatingPN = true;
            SetFormState(true);
            isCreatingPN = false;
        }

        private void button_Save_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox_MaPN.Text))
                {
                    MessageBox.Show("Mã phiếu nhập không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox_MaPN.Focus();
                    return;
                }

                string maPN_KiemTra = textBox_MaPN.Text;
                if (phieuNhapBUS.GetPhieuNhapById(maPN_KiemTra) != null)
                {
                    MessageBox.Show($"Mã phiếu nhập '{maPN_KiemTra}' đã tồn tại. Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox_MaPN.Focus();
                    return;
                }

                if (comboBox_NCC.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    comboBox_NCC.Focus();
                    return;
                }

                PhieuNhapDTO pn = new PhieuNhapDTO(
                    textBox_MaPN.Text,
                    dateTimePicker_NgayNhap.Value,
                    comboBox_NCC.SelectedValue.ToString(),
                    0
                );

                phieuNhapBUS.InsertPhieuNhap(pn);

                MessageBox.Show("Tạo phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPhieuNhapComboBox();
                SetFormState(false);
                comboBox_MaPN.SelectedValue = pn.MaPhieuNhap;
                dataGridView_CTPN.DataSource = chiTietPhieuNhapBUS.GetByMaPN(pn.MaPhieuNhap);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_AddSP_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_MaPN.SelectedValue == null || comboBox_MaSP.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn phiếu nhập và sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maPN = comboBox_MaPN.SelectedValue.ToString();
                string maSP = comboBox_MaSP.SelectedValue.ToString();

                if (!int.TryParse(textBox_SoLuong.Text, out int soLuong) || soLuong <= 0)
                {
                    MessageBox.Show("Số lượng phải là số nguyên dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox_SoLuong.Focus();
                    return;
                }

                if (!decimal.TryParse(textBox_DonGia.Text, NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out decimal donGia) || donGia <= 0)
                {
                    MessageBox.Show("Đơn giá phải là số dương hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox_DonGia.Focus();
                    return;
                }

                ChiTietPhieuNhapDTO ctpn = new ChiTietPhieuNhapDTO(maPN, maSP, soLuong, donGia);
                chiTietPhieuNhapBUS.themChiTietPhieuNhap(ctpn);

                MessageBox.Show("Thêm/Cập nhật sản phẩm thành công!", "Thông báo");
                RefreshDetailsAndHeader(maPN);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message);
            }
        }

        private void comboBox_MaPN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isCreatingPN || comboBox_MaPN.SelectedIndex == -1) return;

            var selectedItem = comboBox_MaPN.SelectedItem as PhieuNhapDTO;
            if (selectedItem == null) return;

            string maPN = selectedItem.MaPhieuNhap;

            if (maPN == "Tất cả")
            {
                dataGridView_CTPN.DataSource = chiTietPhieuNhapBUS.getAllChiTietPhieuNhap();
                RefreshControlsForNewEntry();
            }
            else
            {
                PhieuNhapDTO pn = phieuNhapBUS.GetPhieuNhapById(maPN);
                if (pn != null)
                {
                    textBox_MaPN.Text = pn.MaPhieuNhap;
                    dateTimePicker_NgayNhap.Value = pn.NgayNhap;
                    comboBox_NCC.SelectedValue = pn.MaNhaCungCap;
                    textBox_ThanhTien.Text = pn.ThanhTien.ToString("N0");
                    dataGridView_CTPN.DataSource = chiTietPhieuNhapBUS.GetByMaPN(maPN);
                }
            }

            SetFormState(false);
        }

        private void comboBox_MaSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_MaSP.SelectedValue == null) return;

            try
            {
                string maSP = comboBox_MaSP.SelectedValue.ToString();
                decimal donGia = sanPhamBUS.GetDonGiaByMaSP(maSP);
                textBox_DonGia.Text = donGia.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy đơn giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView_CTPN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataGridViewRow row = dataGridView_CTPN.Rows[e.RowIndex];
                comboBox_MaSP.SelectedValue = row.Cells["MaSanPham"].Value.ToString();
                textBox_SoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);
                textBox_DonGia.Text = donGia.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn chi tiết phiếu nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView_CTPN_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridView_CTPN.ClearSelection();
                dataGridView_CTPN.Rows[e.RowIndex].Selected = true;
                dataGridView_CTPN.CurrentCell = dataGridView_CTPN.Rows[e.RowIndex].Cells[0];
            }
        }

        private void suaToolStripMenuItem_Click(object sender, EventArgs e) => button_AddSP_Click(sender, e);

        private void xoaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView_CTPN.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maPN = dataGridView_CTPN.CurrentRow.Cells["MaPhieuNhap"].Value.ToString();
                string maSP = dataGridView_CTPN.CurrentRow.Cells["MaSanPham"].Value.ToString();

                var result = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm {maSP} khỏi phiếu {maPN} không?",
                                              "Xác nhận xóa",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    chiTietPhieuNhapBUS.xoaChiTietPhieuNhap(maPN, maSP);
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshDetailsAndHeader(maPN);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoi_button_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshControlsForNewEntry();
                dataGridView_CTPN.DataSource = chiTietPhieuNhapBUS.getAllChiTietPhieuNhap();
                MessageBox.Show("Dữ liệu đã được làm mới", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi làm mới dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_Print_Click(object sender, EventArgs e)
        {
            MessageBox.Show("In Phiếu thành công!");
        }
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void dataGridView_CTPN_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView_CTPN_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }

    }
}
