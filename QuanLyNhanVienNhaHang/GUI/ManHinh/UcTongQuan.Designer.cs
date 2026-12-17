namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    partial class UcTongQuan
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.cardChao = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.lblNgay = new System.Windows.Forms.Label();
            this.lblXinChao = new System.Windows.Forms.Label();
            this.flpQuyTrinh = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBuocNhanVien = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblMuiTen1 = new System.Windows.Forms.Label();
            this.btnBuocPhanCa = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblMuiTen2 = new System.Windows.Forms.Label();
            this.btnBuocChamCong = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblMuiTen3 = new System.Windows.Forms.Label();
            this.btnBuocTinhLuong = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblMuiTen4 = new System.Windows.Forms.Label();
            this.btnBuocThongKe = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.tlpChiSo = new System.Windows.Forms.TableLayoutPanel();
            this.statNhanVien = new QuanLyNhanVienNhaHang.GUI.Controls.StatCard();
            this.statCaLam = new QuanLyNhanVienNhaHang.GUI.Controls.StatCard();
            this.statChamCong = new QuanLyNhanVienNhaHang.GUI.Controls.StatCard();
            this.statDiMuon = new QuanLyNhanVienNhaHang.GUI.Controls.StatCard();
            this.statQuyLuong = new QuanLyNhanVienNhaHang.GUI.Controls.StatCard();
            this.tlpNoiDung = new System.Windows.Forms.TableLayoutPanel();
            this.cardLich = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.dgvLich = new System.Windows.Forms.DataGridView();
            this.colCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBoPhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioVao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardBoPhan = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.chartBoPhan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cardGioCong = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.chartGioCong = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cardSinhNhat = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.dgvSinhNhat = new System.Windows.Forms.DataGridView();
            this.colSnHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSnNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSnBoPhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.tlpChinh.SuspendLayout();
            this.cardChao.SuspendLayout();
            this.flpQuyTrinh.SuspendLayout();
            this.tlpChiSo.SuspendLayout();
            this.tlpNoiDung.SuspendLayout();
            this.cardLich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLich)).BeginInit();
            this.cardBoPhan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBoPhan)).BeginInit();
            this.cardGioCong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartGioCong)).BeginInit();
            this.cardSinhNhat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhNhat)).BeginInit();
            this.SuspendLayout();
            //
            // tlpChinh
            //
            this.tlpChinh.ColumnCount = 1;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Controls.Add(this.cardChao, 0, 0);
            this.tlpChinh.Controls.Add(this.tlpChiSo, 0, 1);
            this.tlpChinh.Controls.Add(this.tlpNoiDung, 0, 2);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Location = new System.Drawing.Point(0, 0);
            this.tlpChinh.Margin = new System.Windows.Forms.Padding(0);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 3;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1100, 700);
            this.tlpChinh.TabIndex = 0;
            //
            // cardChao
            //
            this.cardChao.Controls.Add(this.lblNgay);
            this.cardChao.Controls.Add(this.lblXinChao);
            this.cardChao.Controls.Add(this.flpQuyTrinh);
            this.cardChao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardChao.Location = new System.Drawing.Point(0, 0);
            this.cardChao.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.cardChao.Name = "cardChao";
            this.cardChao.Padding = new System.Windows.Forms.Padding(22, 12, 18, 12);
            this.cardChao.Size = new System.Drawing.Size(1100, 82);
            this.cardChao.TabIndex = 0;
            //
            // lblNgay
            //
            this.lblNgay.AutoEllipsis = true;
            this.lblNgay.BackColor = System.Drawing.Color.White;
            this.lblNgay.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNgay.Location = new System.Drawing.Point(22, 46);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Size = new System.Drawing.Size(398, 22);
            this.lblNgay.TabIndex = 1;
            this.lblNgay.Text = "Thứ 3, 03/11/2026";
            this.lblNgay.UseMnemonic = false;
            //
            // lblXinChao
            //
            this.lblXinChao.AutoEllipsis = true;
            this.lblXinChao.BackColor = System.Drawing.Color.White;
            this.lblXinChao.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblXinChao.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXinChao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblXinChao.Location = new System.Drawing.Point(22, 12);
            this.lblXinChao.Name = "lblXinChao";
            this.lblXinChao.Size = new System.Drawing.Size(398, 34);
            this.lblXinChao.TabIndex = 0;
            this.lblXinChao.Text = "Xin chào!";
            this.lblXinChao.UseMnemonic = false;
            //
            // flpQuyTrinh
            //
            this.flpQuyTrinh.AutoSize = true;
            this.flpQuyTrinh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpQuyTrinh.BackColor = System.Drawing.Color.White;
            this.flpQuyTrinh.Controls.Add(this.btnBuocNhanVien);
            this.flpQuyTrinh.Controls.Add(this.lblMuiTen1);
            this.flpQuyTrinh.Controls.Add(this.btnBuocPhanCa);
            this.flpQuyTrinh.Controls.Add(this.lblMuiTen2);
            this.flpQuyTrinh.Controls.Add(this.btnBuocChamCong);
            this.flpQuyTrinh.Controls.Add(this.lblMuiTen3);
            this.flpQuyTrinh.Controls.Add(this.btnBuocTinhLuong);
            this.flpQuyTrinh.Controls.Add(this.lblMuiTen4);
            this.flpQuyTrinh.Controls.Add(this.btnBuocThongKe);
            this.flpQuyTrinh.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpQuyTrinh.Location = new System.Drawing.Point(420, 12);
            this.flpQuyTrinh.Margin = new System.Windows.Forms.Padding(0);
            this.flpQuyTrinh.Name = "flpQuyTrinh";
            this.flpQuyTrinh.Size = new System.Drawing.Size(662, 58);
            this.flpQuyTrinh.TabIndex = 2;
            this.flpQuyTrinh.WrapContents = false;
            //
            // btnBuocNhanVien
            //
            this.btnBuocNhanVien.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnBuocNhanVien.Location = new System.Drawing.Point(0, 12);
            this.btnBuocNhanVien.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.btnBuocNhanVien.Name = "btnBuocNhanVien";
            this.btnBuocNhanVien.Size = new System.Drawing.Size(118, 34);
            this.btnBuocNhanVien.TabIndex = 0;
            this.btnBuocNhanVien.Text = "Nhân viên";
            this.toolTip.SetToolTip(this.btnBuocNhanVien, "Bước 1: quản lý hồ sơ nhân viên");
            this.btnBuocNhanVien.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // lblMuiTen1
            //
            this.lblMuiTen1.BackColor = System.Drawing.Color.White;
            this.lblMuiTen1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblMuiTen1.Location = new System.Drawing.Point(118, 12);
            this.lblMuiTen1.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.lblMuiTen1.Name = "lblMuiTen1";
            this.lblMuiTen1.Size = new System.Drawing.Size(24, 34);
            this.lblMuiTen1.TabIndex = 1;
            this.lblMuiTen1.Text = "→";
            this.lblMuiTen1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnBuocPhanCa
            //
            this.btnBuocPhanCa.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnBuocPhanCa.Location = new System.Drawing.Point(142, 12);
            this.btnBuocPhanCa.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.btnBuocPhanCa.Name = "btnBuocPhanCa";
            this.btnBuocPhanCa.Size = new System.Drawing.Size(104, 34);
            this.btnBuocPhanCa.TabIndex = 2;
            this.btnBuocPhanCa.Text = "Phân ca";
            this.toolTip.SetToolTip(this.btnBuocPhanCa, "Bước 2: xếp lịch ca làm việc");
            this.btnBuocPhanCa.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // lblMuiTen2
            //
            this.lblMuiTen2.BackColor = System.Drawing.Color.White;
            this.lblMuiTen2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblMuiTen2.Location = new System.Drawing.Point(246, 12);
            this.lblMuiTen2.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.lblMuiTen2.Name = "lblMuiTen2";
            this.lblMuiTen2.Size = new System.Drawing.Size(24, 34);
            this.lblMuiTen2.TabIndex = 3;
            this.lblMuiTen2.Text = "→";
            this.lblMuiTen2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnBuocChamCong
            //
            this.btnBuocChamCong.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnBuocChamCong.Location = new System.Drawing.Point(270, 12);
            this.btnBuocChamCong.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.btnBuocChamCong.Name = "btnBuocChamCong";
            this.btnBuocChamCong.Size = new System.Drawing.Size(124, 34);
            this.btnBuocChamCong.TabIndex = 4;
            this.btnBuocChamCong.Text = "Chấm công";
            this.toolTip.SetToolTip(this.btnBuocChamCong, "Bước 3: ghi nhận giờ vào/ra");
            this.btnBuocChamCong.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // lblMuiTen3
            //
            this.lblMuiTen3.BackColor = System.Drawing.Color.White;
            this.lblMuiTen3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblMuiTen3.Location = new System.Drawing.Point(394, 12);
            this.lblMuiTen3.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.lblMuiTen3.Name = "lblMuiTen3";
            this.lblMuiTen3.Size = new System.Drawing.Size(24, 34);
            this.lblMuiTen3.TabIndex = 5;
            this.lblMuiTen3.Text = "→";
            this.lblMuiTen3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnBuocTinhLuong
            //
            this.btnBuocTinhLuong.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnBuocTinhLuong.Location = new System.Drawing.Point(418, 12);
            this.btnBuocTinhLuong.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.btnBuocTinhLuong.Name = "btnBuocTinhLuong";
            this.btnBuocTinhLuong.Size = new System.Drawing.Size(124, 34);
            this.btnBuocTinhLuong.TabIndex = 6;
            this.btnBuocTinhLuong.Text = "Tính lương";
            this.toolTip.SetToolTip(this.btnBuocTinhLuong, "Bước 4: tính và chốt bảng lương");
            this.btnBuocTinhLuong.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // lblMuiTen4
            //
            this.lblMuiTen4.BackColor = System.Drawing.Color.White;
            this.lblMuiTen4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblMuiTen4.Location = new System.Drawing.Point(542, 12);
            this.lblMuiTen4.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.lblMuiTen4.Name = "lblMuiTen4";
            this.lblMuiTen4.Size = new System.Drawing.Size(24, 34);
            this.lblMuiTen4.TabIndex = 7;
            this.lblMuiTen4.Text = "→";
            this.lblMuiTen4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnBuocThongKe
            //
            this.btnBuocThongKe.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnBuocThongKe.Location = new System.Drawing.Point(566, 12);
            this.btnBuocThongKe.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.btnBuocThongKe.Name = "btnBuocThongKe";
            this.btnBuocThongKe.Size = new System.Drawing.Size(116, 34);
            this.btnBuocThongKe.TabIndex = 8;
            this.btnBuocThongKe.Text = "Thống kê";
            this.toolTip.SetToolTip(this.btnBuocThongKe, "Bước 5: xem thống kê và báo cáo");
            this.btnBuocThongKe.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // tlpChiSo
            //
            this.tlpChiSo.ColumnCount = 5;
            this.tlpChiSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpChiSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpChiSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpChiSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpChiSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpChiSo.Controls.Add(this.statNhanVien, 0, 0);
            this.tlpChiSo.Controls.Add(this.statCaLam, 1, 0);
            this.tlpChiSo.Controls.Add(this.statChamCong, 2, 0);
            this.tlpChiSo.Controls.Add(this.statDiMuon, 3, 0);
            this.tlpChiSo.Controls.Add(this.statQuyLuong, 4, 0);
            this.tlpChiSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChiSo.Location = new System.Drawing.Point(0, 94);
            this.tlpChiSo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpChiSo.Name = "tlpChiSo";
            this.tlpChiSo.RowCount = 1;
            this.tlpChiSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChiSo.Size = new System.Drawing.Size(1100, 104);
            this.tlpChiSo.TabIndex = 1;
            this.tlpChiSo.SizeChanged += new System.EventHandler(this.tlpChiSo_SizeChanged);
            //
            // statNhanVien
            //
            this.statNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statNhanVien.GiaTri = "—";
            this.statNhanVien.Location = new System.Drawing.Point(0, 0);
            this.statNhanVien.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.statNhanVien.Name = "statNhanVien";
            this.statNhanVien.Size = new System.Drawing.Size(208, 104);
            this.statNhanVien.TabIndex = 0;
            this.statNhanVien.TieuDe = "Nhân viên đang làm";
            this.toolTip.SetToolTip(this.statNhanVien, "Mở màn hình Nhân viên");
            this.statNhanVien.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // statCaLam
            //
            this.statCaLam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statCaLam.GiaTri = "—";
            this.statCaLam.Location = new System.Drawing.Point(220, 0);
            this.statCaLam.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.statCaLam.Name = "statCaLam";
            this.statCaLam.Size = new System.Drawing.Size(208, 104);
            this.statCaLam.TabIndex = 1;
            this.statCaLam.TieuDe = "Ca làm hôm nay";
            this.toolTip.SetToolTip(this.statCaLam, "Mở màn hình Phân ca");
            this.statCaLam.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // statChamCong
            //
            this.statChamCong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statChamCong.GiaTri = "—";
            this.statChamCong.Location = new System.Drawing.Point(440, 0);
            this.statChamCong.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.statChamCong.Name = "statChamCong";
            this.statChamCong.Size = new System.Drawing.Size(208, 104);
            this.statChamCong.TabIndex = 2;
            this.statChamCong.TieuDe = "Đã chấm công";
            this.toolTip.SetToolTip(this.statChamCong, "Mở màn hình Chấm công");
            this.statChamCong.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // statDiMuon
            //
            this.statDiMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statDiMuon.GiaTri = "—";
            this.statDiMuon.Location = new System.Drawing.Point(660, 0);
            this.statDiMuon.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.statDiMuon.Name = "statDiMuon";
            this.statDiMuon.Size = new System.Drawing.Size(208, 104);
            this.statDiMuon.TabIndex = 3;
            this.statDiMuon.TieuDe = "Đi muộn hôm nay";
            this.toolTip.SetToolTip(this.statDiMuon, "Mở màn hình Chấm công");
            this.statDiMuon.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // statQuyLuong
            //
            this.statQuyLuong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statQuyLuong.GiaTri = "—";
            this.statQuyLuong.Location = new System.Drawing.Point(880, 0);
            this.statQuyLuong.Margin = new System.Windows.Forms.Padding(0);
            this.statQuyLuong.Name = "statQuyLuong";
            this.statQuyLuong.Size = new System.Drawing.Size(220, 104);
            this.statQuyLuong.TabIndex = 4;
            this.statQuyLuong.TieuDe = "Quỹ lương tháng trước";
            this.toolTip.SetToolTip(this.statQuyLuong, "Mở màn hình Bảng lương");
            this.statQuyLuong.Click += new System.EventHandler(this.NutChuyenManHinh_Click);
            //
            // tlpNoiDung
            //
            this.tlpNoiDung.ColumnCount = 4;
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0F));
            this.tlpNoiDung.Controls.Add(this.cardLich, 0, 0);
            this.tlpNoiDung.Controls.Add(this.cardBoPhan, 1, 0);
            this.tlpNoiDung.Controls.Add(this.cardGioCong, 2, 0);
            this.tlpNoiDung.Controls.Add(this.cardSinhNhat, 3, 0);
            this.tlpNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNoiDung.Location = new System.Drawing.Point(0, 210);
            this.tlpNoiDung.Margin = new System.Windows.Forms.Padding(0);
            this.tlpNoiDung.Name = "tlpNoiDung";
            this.tlpNoiDung.RowCount = 1;
            this.tlpNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNoiDung.Size = new System.Drawing.Size(1100, 490);
            this.tlpNoiDung.TabIndex = 2;
            this.tlpNoiDung.SizeChanged += new System.EventHandler(this.tlpNoiDung_SizeChanged);
            //
            // cardLich
            //
            this.cardLich.ChieuCaoTieuDe = 46;
            this.cardLich.Controls.Add(this.dgvLich);
            this.cardLich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLich.Location = new System.Drawing.Point(0, 0);
            this.cardLich.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardLich.Name = "cardLich";
            this.cardLich.Padding = new System.Windows.Forms.Padding(12, 4, 12, 10);
            this.cardLich.Size = new System.Drawing.Size(560, 490);
            this.cardLich.TabIndex = 0;
            this.cardLich.TieuDe = "Lịch làm việc hôm nay";
            //
            // dgvLich
            //
            this.dgvLich.AllowUserToAddRows = false;
            this.dgvLich.AllowUserToDeleteRows = false;
            this.dgvLich.AllowUserToResizeRows = false;
            this.dgvLich.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLich.BackgroundColor = System.Drawing.Color.White;
            this.dgvLich.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLich.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCa,
            this.colNhanVien,
            this.colBoPhan,
            this.colGioVao,
            this.colTrangThai});
            this.dgvLich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLich.Location = new System.Drawing.Point(12, 50);
            this.dgvLich.MultiSelect = false;
            this.dgvLich.Name = "dgvLich";
            this.dgvLich.ReadOnly = true;
            this.dgvLich.RowHeadersVisible = false;
            this.dgvLich.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLich.Size = new System.Drawing.Size(536, 430);
            this.dgvLich.TabIndex = 0;
            this.dgvLich.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLich_CellDoubleClick);
            this.dgvLich.SizeChanged += new System.EventHandler(this.dgvLich_SizeChanged);
            //
            // colCa
            //
            this.colCa.DataPropertyName = "Ca";
            this.colCa.FillWeight = 64F;
            this.colCa.HeaderText = "Ca";
            this.colCa.MinimumWidth = 70;
            this.colCa.Name = "colCa";
            this.colCa.ReadOnly = true;
            //
            // colNhanVien
            //
            this.colNhanVien.DataPropertyName = "HoTen";
            this.colNhanVien.FillWeight = 170F;
            this.colNhanVien.HeaderText = "Nhân viên";
            this.colNhanVien.MinimumWidth = 150;
            this.colNhanVien.Name = "colNhanVien";
            this.colNhanVien.ReadOnly = true;
            //
            // colBoPhan
            //
            this.colBoPhan.DataPropertyName = "BoPhan";
            this.colBoPhan.FillWeight = 84F;
            this.colBoPhan.HeaderText = "Bộ phận";
            this.colBoPhan.MinimumWidth = 84;
            this.colBoPhan.Name = "colBoPhan";
            this.colBoPhan.ReadOnly = true;
            //
            // colGioVao
            //
            this.colGioVao.DataPropertyName = "GioVao";
            this.colGioVao.FillWeight = 70F;
            this.colGioVao.HeaderText = "Giờ vào";
            this.colGioVao.MinimumWidth = 76;
            this.colGioVao.Name = "colGioVao";
            this.colGioVao.ReadOnly = true;
            //
            // colTrangThai
            //
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.FillWeight = 100F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 106;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            //
            // cardBoPhan
            //
            this.cardBoPhan.ChieuCaoTieuDe = 46;
            this.cardBoPhan.Controls.Add(this.chartBoPhan);
            this.cardBoPhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBoPhan.Location = new System.Drawing.Point(572, 0);
            this.cardBoPhan.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardBoPhan.Name = "cardBoPhan";
            this.cardBoPhan.Padding = new System.Windows.Forms.Padding(10, 4, 10, 10);
            this.cardBoPhan.Size = new System.Drawing.Size(252, 490);
            this.cardBoPhan.TabIndex = 1;
            this.cardBoPhan.TieuDe = "Nhân sự theo bộ phận";
            //
            // chartBoPhan
            //
            this.chartBoPhan.BackColor = System.Drawing.Color.White;
            this.chartBoPhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartBoPhan.Location = new System.Drawing.Point(10, 50);
            this.chartBoPhan.Name = "chartBoPhan";
            this.chartBoPhan.Size = new System.Drawing.Size(232, 430);
            this.chartBoPhan.TabIndex = 0;
            //
            // cardGioCong
            //
            this.cardGioCong.ChieuCaoTieuDe = 46;
            this.cardGioCong.Controls.Add(this.chartGioCong);
            this.cardGioCong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGioCong.Location = new System.Drawing.Point(836, 0);
            this.cardGioCong.Margin = new System.Windows.Forms.Padding(0);
            this.cardGioCong.Name = "cardGioCong";
            this.cardGioCong.Padding = new System.Windows.Forms.Padding(10, 4, 10, 10);
            this.cardGioCong.Size = new System.Drawing.Size(264, 490);
            this.cardGioCong.TabIndex = 2;
            this.cardGioCong.TieuDe = "Giờ công 7 ngày";
            //
            // chartGioCong
            //
            this.chartGioCong.BackColor = System.Drawing.Color.White;
            this.chartGioCong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartGioCong.Location = new System.Drawing.Point(10, 50);
            this.chartGioCong.Name = "chartGioCong";
            this.chartGioCong.Size = new System.Drawing.Size(244, 430);
            this.chartGioCong.TabIndex = 0;
            //
            // cardSinhNhat
            //
            this.cardSinhNhat.ChieuCaoTieuDe = 46;
            this.cardSinhNhat.Controls.Add(this.dgvSinhNhat);
            this.cardSinhNhat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSinhNhat.Location = new System.Drawing.Point(1100, 0);
            this.cardSinhNhat.Margin = new System.Windows.Forms.Padding(0);
            this.cardSinhNhat.Name = "cardSinhNhat";
            this.cardSinhNhat.Padding = new System.Windows.Forms.Padding(14, 4, 14, 12);
            this.cardSinhNhat.Size = new System.Drawing.Size(1, 490);
            this.cardSinhNhat.TabIndex = 3;
            this.cardSinhNhat.TieuDe = "Sinh nhật tháng này";
            this.cardSinhNhat.Visible = false;
            //
            // dgvSinhNhat
            //
            this.dgvSinhNhat.AllowUserToAddRows = false;
            this.dgvSinhNhat.AllowUserToDeleteRows = false;
            this.dgvSinhNhat.AllowUserToResizeRows = false;
            this.dgvSinhNhat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhNhat.BackgroundColor = System.Drawing.Color.White;
            this.dgvSinhNhat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSinhNhat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSnHoTen,
            this.colSnNgay,
            this.colSnBoPhan});
            this.dgvSinhNhat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSinhNhat.Location = new System.Drawing.Point(14, 50);
            this.dgvSinhNhat.MultiSelect = false;
            this.dgvSinhNhat.Name = "dgvSinhNhat";
            this.dgvSinhNhat.ReadOnly = true;
            this.dgvSinhNhat.RowHeadersVisible = false;
            this.dgvSinhNhat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhNhat.Size = new System.Drawing.Size(1, 428);
            this.dgvSinhNhat.TabIndex = 0;
            //
            // colSnHoTen
            //
            this.colSnHoTen.DataPropertyName = "HoTen";
            this.colSnHoTen.FillWeight = 150F;
            this.colSnHoTen.HeaderText = "Nhân viên";
            this.colSnHoTen.MinimumWidth = 110;
            this.colSnHoTen.Name = "colSnHoTen";
            this.colSnHoTen.ReadOnly = true;
            //
            // colSnNgay
            //
            this.colSnNgay.DataPropertyName = "Ngay";
            this.colSnNgay.FillWeight = 104F;
            this.colSnNgay.HeaderText = "Ngày";
            this.colSnNgay.MinimumWidth = 100;
            this.colSnNgay.Name = "colSnNgay";
            this.colSnNgay.ReadOnly = true;
            //
            // colSnBoPhan
            //
            this.colSnBoPhan.DataPropertyName = "TenBoPhan";
            this.colSnBoPhan.FillWeight = 90F;
            this.colSnBoPhan.HeaderText = "Bộ phận";
            this.colSnBoPhan.MinimumWidth = 76;
            this.colSnBoPhan.Name = "colSnBoPhan";
            this.colSnBoPhan.ReadOnly = true;
            //
            // UcTongQuan
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tlpChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UcTongQuan";
            this.Size = new System.Drawing.Size(1100, 700);
            this.tlpChinh.ResumeLayout(false);
            this.cardChao.ResumeLayout(false);
            this.cardChao.PerformLayout();
            this.flpQuyTrinh.ResumeLayout(false);
            this.tlpChiSo.ResumeLayout(false);
            this.tlpNoiDung.ResumeLayout(false);
            this.cardLich.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLich)).EndInit();
            this.cardBoPhan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartBoPhan)).EndInit();
            this.cardGioCong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartGioCong)).EndInit();
            this.cardSinhNhat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhNhat)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardChao;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.Label lblXinChao;
        private System.Windows.Forms.FlowLayoutPanel flpQuyTrinh;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnBuocNhanVien;
        private System.Windows.Forms.Label lblMuiTen1;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnBuocPhanCa;
        private System.Windows.Forms.Label lblMuiTen2;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnBuocChamCong;
        private System.Windows.Forms.Label lblMuiTen3;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnBuocTinhLuong;
        private System.Windows.Forms.Label lblMuiTen4;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnBuocThongKe;
        private System.Windows.Forms.TableLayoutPanel tlpChiSo;
        private QuanLyNhanVienNhaHang.GUI.Controls.StatCard statNhanVien;
        private QuanLyNhanVienNhaHang.GUI.Controls.StatCard statCaLam;
        private QuanLyNhanVienNhaHang.GUI.Controls.StatCard statChamCong;
        private QuanLyNhanVienNhaHang.GUI.Controls.StatCard statDiMuon;
        private QuanLyNhanVienNhaHang.GUI.Controls.StatCard statQuyLuong;
        private System.Windows.Forms.TableLayoutPanel tlpNoiDung;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardLich;
        private System.Windows.Forms.DataGridView dgvLich;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBoPhan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioVao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardBoPhan;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBoPhan;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardGioCong;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGioCong;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardSinhNhat;
        private System.Windows.Forms.DataGridView dgvSinhNhat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSnHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSnNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSnBoPhan;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
