using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>Một kỳ lương trong danh sách chọn: tháng/năm và bảng lương của kỳ (null khi chưa tính).</summary>
    public class UcLuong_KyLuong
    {
        /// <summary>Tạo một kỳ lương.</summary>
        public UcLuong_KyLuong(int thang, int nam, BangLuong bang)
        {
            Thang = thang;
            Nam = nam;
            Bang = bang;
        }

        /// <summary>Tháng của kỳ lương.</summary>
        public int Thang { get; private set; }

        /// <summary>Năm của kỳ lương.</summary>
        public int Nam { get; private set; }

        /// <summary>Bảng lương của kỳ; null khi chưa tính.</summary>
        public BangLuong Bang { get; private set; }

        /// <summary>Tên kỳ dạng "Tháng 10/2026".</summary>
        public string TenKy
        {
            get { return "Tháng " + Thang.ToString("00") + "/" + Nam; }
        }

        /// <summary>Tên trạng thái: "Chưa tính" hoặc trạng thái của bảng lương.</summary>
        public string TenTrangThai
        {
            get { return Bang == null ? "Chưa tính" : Bang.TenTrangThai; }
        }

        /// <summary>Màu chip theo trạng thái bảng lương.</summary>
        public Theme.ChipColors Mau
        {
            get { return Bang == null ? Theme.ChipXam : Theme.MauTrangThai(Bang.TrangThai); }
        }

        /// <summary>Chuỗi hiển thị: "Tháng 10/2026 · Tạm tính".</summary>
        public override string ToString()
        {
            return TenKy + " · " + TenTrangThai;
        }
    }

    /// <summary>Một dòng của lưới bảng lương (gộp phụ cấp và thưởng để hiển thị).</summary>
    public class UcLuong_DongLuong
    {
        /// <summary>Bọc một dòng chi tiết lương.</summary>
        public UcLuong_DongLuong(ChiTietLuong chiTiet)
        {
            ChiTiet = chiTiet;
        }

        /// <summary>Dòng chi tiết lương gốc.</summary>
        public ChiTietLuong ChiTiet { get; private set; }

        /// <summary>Mã nhân viên.</summary>
        public string MaNV { get { return ChiTiet.MaNV; } }

        /// <summary>Họ tên nhân viên.</summary>
        public string HoTen { get { return ChiTiet.HoTen; } }

        /// <summary>Tên bộ phận.</summary>
        public string TenBoPhan { get { return ChiTiet.TenBoPhan; } }

        /// <summary>Tên loại hình làm việc.</summary>
        public string TenLoaiHinh { get { return ChiTiet.TenLoaiHinh; } }

        /// <summary>Số ngày công.</summary>
        public decimal NgayCong { get { return ChiTiet.NgayCong; } }

        /// <summary>Số giờ tăng ca.</summary>
        public decimal SoGioTangCa { get { return ChiTiet.SoGioTangCa; } }

        /// <summary>Lương theo ngày công (hoặc theo giờ với bán thời gian).</summary>
        public decimal LuongNgayCong { get { return ChiTiet.LuongNgayCong; } }

        /// <summary>Tiền tăng ca.</summary>
        public decimal TienTangCa { get { return ChiTiet.TienTangCa; } }

        /// <summary>Phụ cấp + phụ cấp ca đêm.</summary>
        public decimal PhuCapTong { get { return ChiTiet.PhuCap + ChiTiet.PhuCapCaDem; } }

        /// <summary>Thưởng chuyên cần + thưởng khác.</summary>
        public decimal ThuongTong { get { return ChiTiet.ThuongChuyenCan + ChiTiet.ThuongKhac; } }

        /// <summary>Tổng thu nhập (dùng cho cột "Thu nhập" khi lưới hẹp phải ẩn các cột thành phần).</summary>
        public decimal TongThuNhap { get { return ChiTiet.TongThuNhap; } }

        /// <summary>Tổng khấu trừ.</summary>
        public decimal TongKhauTru { get { return ChiTiet.TongKhauTru; } }

        /// <summary>Thực lĩnh.</summary>
        public decimal ThucLinh { get { return ChiTiet.ThucLinh; } }

        /// <summary>Ghi chú điều chỉnh.</summary>
        public string GhiChu { get { return ChiTiet.GhiChu; } }
    }

    /// <summary>ComboBox chọn kỳ lương: cao 36px (đủ chỗ cho dấu tiếng Việt), mỗi kỳ có chấm màu trạng thái.</summary>
    [DesignerCategory("Code")]
    public class UcLuong_ComboKy : ComboBox
    {
        /// <summary>Khởi tạo ComboBox tự vẽ.</summary>
        public UcLuong_ComboKy()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            IntegralHeight = false;
            ItemHeight = 30;
            MaxDropDownItems = 14;
        }

        /// <summary>
        /// Ô đang đóng có ghi kèm trạng thái ("· Tạm tính") hay không; tắt khi bên cạnh đã có nhãn trạng thái riêng.
        /// Danh sách thả xuống luôn ghi trạng thái.
        /// </summary>
        [Category("Giao diện"), DefaultValue(true)]
        public bool HienTrangThaiKhiDong { get; set; } = true;

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                base.OnDrawItem(e);
                return;
            }
            bool oSua = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool dangChon = !oSua && (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color nen = dangChon ? Theme.PrimaryTint : (Enabled ? Theme.Surface : Theme.SurfaceAlt);
            using (SolidBrush b = new SolidBrush(nen)) e.Graphics.FillRectangle(b, e.Bounds);

            object muc = Items[e.Index];
            UcLuong_KyLuong ky = muc as UcLuong_KyLuong;
            int x = e.Bounds.X + Theme.Scale(this, 8);
            TextFormatFlags co = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                                 | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            if (ky == null)
            {
                TextRenderer.DrawText(e.Graphics, GetItemText(muc), Font, new Rectangle(x, e.Bounds.Y, Math.Max(0, e.Bounds.Right - x), e.Bounds.Height), Theme.TextPrimary, co);
                return;
            }

            int d = Theme.Scale(this, 8);
            Rectangle cham = new Rectangle(x, e.Bounds.Y + (e.Bounds.Height - d) / 2, d, d);
            SmoothingMode cu = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(ky.Mau.Chu)) e.Graphics.FillEllipse(b, cham);
            e.Graphics.SmoothingMode = cu;
            x = cham.Right + Theme.Scale(this, 8);

            // Đo không kèm EndEllipsis (cờ này làm phép đo trả về độ rộng đã bị cắt).
            TextFormatFlags coDo = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            string ten = ky.TenKy;
            int rongTen = TextRenderer.MeasureText(e.Graphics, ten, Font, new Size(int.MaxValue, int.MaxValue), coDo).Width;
            Rectangle kTen = new Rectangle(x, e.Bounds.Y, Math.Max(0, Math.Min(rongTen + 4, e.Bounds.Right - x)), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, ten, Font, kTen, Enabled ? Theme.TextPrimary : Theme.TextMuted, co);
            if (oSua && HienTrangThaiKhiDong == false) return;
            string trangThai = "· " + ky.TenTrangThai;
            int x2 = kTen.Right + Theme.Scale(this, 4);
            int rongTrangThai = TextRenderer.MeasureText(e.Graphics, trangThai, Font, new Size(int.MaxValue, int.MaxValue), coDo).Width + 4;
            if (x2 + rongTrangThai <= e.Bounds.Right)
            {
                Rectangle kTrangThai = new Rectangle(x2, e.Bounds.Y, rongTrangThai, e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, trangThai, Font, kTrangThai, Theme.TextSecondary, co);
            }
        }
    }

    /// <summary>
    /// Bảng kê phiếu lương của một nhân viên: các khoản thu nhập, khấu trừ, thực lĩnh và số tiền bằng chữ.
    /// Tự vẽ và tự đặt chiều cao theo nội dung (dùng với Dock = Top trong vùng cuộn).
    /// </summary>
    [DesignerCategory("Code")]
    public class UcLuong_PhieuLuong : Control
    {
        private ChiTietLuong _ct;
        private string _bangChu = "";
        private readonly Font _fontNghieng = new Font("Segoe UI", 9.5F, FontStyle.Italic);

        /// <summary>Khởi tạo bảng kê trống.</summary>
        public UcLuong_PhieuLuong()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
        }

        protected override Size DefaultSize
        {
            get { return new Size(300, 470); }
        }

        /// <summary>Dòng lương đang hiển thị (null = trống).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ChiTietLuong ChiTiet
        {
            get { return _ct; }
        }

        /// <summary>Hiển thị phiếu lương của <paramref name="ct"/> kèm số tiền thực lĩnh bằng chữ.</summary>
        public void NapPhieu(ChiTietLuong ct, string bangChu)
        {
            _ct = ct;
            _bangChu = bangChu ?? "";
            CapNhatChieuCao();
            Invalidate();
        }

        private int S(int px)
        {
            return Theme.Scale(this, px);
        }

        private string ChuBangChu
        {
            get { return "Bằng chữ: " + (_bangChu.Length > 0 ? _bangChu : "—"); }
        }

        private List<KeyValuePair<string[], decimal>> DanhSachThuNhap()
        {
            string phuCong = _ct.LoaiHinh == LoaiHinhLamViec.BanThoiGian
                ? _ct.SoGioLam.ToString("0.#") + " giờ"
                : _ct.NgayCong.ToString("0.#") + "/" + _ct.NgayCongChuan.ToString("0.#") + " công";
            List<KeyValuePair<string[], decimal>> ds = new List<KeyValuePair<string[], decimal>>();
            ds.Add(Muc("Lương ngày công", phuCong, _ct.LuongNgayCong));
            ds.Add(Muc("Tăng ca", _ct.SoGioTangCa.ToString("0.#") + " giờ", _ct.TienTangCa));
            ds.Add(Muc("Phụ cấp", "", _ct.PhuCap));
            ds.Add(Muc("Phụ cấp ca đêm", "", _ct.PhuCapCaDem));
            ds.Add(Muc("Thưởng chuyên cần", "", _ct.ThuongChuyenCan));
            ds.Add(Muc("Thưởng khác", "", _ct.ThuongKhac));
            return ds;
        }

        private List<KeyValuePair<string[], decimal>> DanhSachKhauTru()
        {
            List<KeyValuePair<string[], decimal>> ds = new List<KeyValuePair<string[], decimal>>();
            ds.Add(Muc("Phạt đi muộn", _ct.SoLanDiMuon + " lần · " + _ct.SoPhutDiMuon + " phút", _ct.PhatDiMuon));
            ds.Add(Muc("Phạt nghỉ không phép", _ct.SoNgayNghiKhongPhep + " ngày", _ct.PhatNghiKhongPhep));
            ds.Add(Muc("Bảo hiểm", "", _ct.BaoHiem));
            ds.Add(Muc("Khấu trừ khác", "", _ct.KhauTruKhac));
            return ds;
        }

        private static KeyValuePair<string[], decimal> Muc(string nhan, string phu, decimal tien)
        {
            return new KeyValuePair<string[], decimal>(new[] { nhan, phu }, tien);
        }

        private int ChieuCaoBangChu(int rong)
        {
            if (rong <= 0) return S(20);
            return TextRenderer.MeasureText(ChuBangChu, _fontNghieng, new Size(rong, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding).Height;
        }

        private int TinhChieuCao()
        {
            if (_ct == null) return S(8);
            return S(28) + 6 * S(26) + S(36) + S(10)
                 + S(28) + 4 * S(26) + S(36) + S(14)
                 + S(74) + S(8) + ChieuCaoBangChu(Width) + S(6);
        }

        private void CapNhatChieuCao()
        {
            int h = TinhChieuCao();
            if (Height != h) Height = h;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            CapNhatChieuCao();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_ct == null) return;
            Graphics g = e.Graphics;
            int w = Width;
            int y = VeTieuDe(g, "THU NHẬP", 0, w);
            foreach (KeyValuePair<string[], decimal> m in DanhSachThuNhap()) y = VeDong(g, m, y, w);
            y = VeTong(g, "Tổng thu nhập", _ct.TongThuNhap, Theme.Success, y, w) + S(10);
            y = VeTieuDe(g, "KHẤU TRỪ", y, w);
            foreach (KeyValuePair<string[], decimal> m in DanhSachKhauTru()) y = VeDong(g, m, y, w);
            y = VeTong(g, "Tổng khấu trừ", _ct.TongKhauTru, Theme.Danger, y, w) + S(14);

            Rectangle hop = new Rectangle(0, y, w - 1, S(74));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(hop, S(10)))
            {
                using (SolidBrush b = new SolidBrush(Theme.PrimaryTint)) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.TronMau(Theme.PrimaryTint, Theme.Primary, 0.25F))) g.DrawPath(pen, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            TextFormatFlags trai = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                                   | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(g, "THỰC LĨNH", Theme.FontSmallBold, new Rectangle(hop.X + S(14), hop.Y + S(8), hop.Width - S(28), S(20)), Theme.PrimaryHover, trai);
            TextRenderer.DrawText(g, DinhDang.Tien(_ct.ThucLinh), Theme.FontKpi, new Rectangle(hop.X + S(12), hop.Y + S(28), hop.Width - S(24), S(40)), Theme.Primary, trai);
            y = hop.Bottom + S(8);

            Rectangle kChu = new Rectangle(0, y, w, ChieuCaoBangChu(w));
            TextRenderer.DrawText(g, ChuBangChu, _fontNghieng, kChu, Theme.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        private int VeTieuDe(Graphics g, string chu, int y, int w)
        {
            int h = S(28);
            TextRenderer.DrawText(g, chu, Theme.FontSmallBold, new Rectangle(0, y, w, h), Theme.TextMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            return y + h;
        }

        private int VeDong(Graphics g, KeyValuePair<string[], decimal> m, int y, int w)
        {
            int h = S(26);
            TextFormatFlags co = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            string tien = DinhDang.Tien(m.Value);
            int rongTien = TextRenderer.MeasureText(g, tien, Font, Size.Empty, co).Width + 2;
            Rectangle kTien = new Rectangle(w - rongTien - 1, y, rongTien, h);
            TextRenderer.DrawText(g, tien, Font, kTien, m.Value == 0 ? Theme.TextMuted : Theme.TextPrimary, co | TextFormatFlags.Right);

            int gioiHan = kTien.X - S(8);
            string nhan = m.Key[0];
            string phu = m.Key[1];
            int rongNhan = Math.Min(TextRenderer.MeasureText(g, nhan, Font, Size.Empty, co).Width + 2, Math.Max(0, gioiHan));
            TextRenderer.DrawText(g, nhan, Font, new Rectangle(0, y, rongNhan, h), Theme.TextSecondary, co | TextFormatFlags.EndEllipsis);
            int xPhu = rongNhan + S(6);
            if (!string.IsNullOrEmpty(phu))
            {
                // Chú thích phụ (số công, số giờ...) chỉ vẽ khi đủ chỗ cho cả chuỗi — không cắt bằng dấu "…".
                int rongPhu = TextRenderer.MeasureText(g, phu, Theme.FontSmall, Size.Empty, co).Width + 2;
                if (xPhu + rongPhu <= gioiHan)
                    TextRenderer.DrawText(g, phu, Theme.FontSmall, new Rectangle(xPhu, y, rongPhu, h), Theme.TextMuted, co);
            }
            return y + h;
        }

        private int VeTong(Graphics g, string nhan, decimal tien, Color mau, int y, int w)
        {
            int h = S(36);
            using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, 0, y + S(4), w - 1, y + S(4));
            TextFormatFlags co = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            Rectangle k = new Rectangle(0, y + S(5), w - 1, h - S(5));
            TextRenderer.DrawText(g, nhan, Theme.FontBodyBold, k, Theme.TextPrimary, co | TextFormatFlags.Left);
            TextRenderer.DrawText(g, DinhDang.Tien(tien), Theme.FontBodyBold, k, mau, co | TextFormatFlags.Right);
            return y + h;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _fontNghieng.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Trạng thái trống: thẻ trắng giữa vùng chứa với biểu tượng, tiêu đề, mô tả và một nút hành động (tùy chọn).
    /// Dùng chung cho màn hình Bảng lương và tab Lương của màn hình Thống kê.
    /// </summary>
    [DesignerCategory("Code"), DefaultEvent("HanhDong")]
    public class UcLuong_KhungTrong : Control
    {
        private readonly RoundedButton _nut;
        private string _bieuTuong = "";
        private string _tieuDe = "Chưa có dữ liệu";
        private string _moTa = "";
        private bool _hienNut = true;
        private Rectangle _the;
        private Rectangle _vungBieuTuong;
        private Rectangle _vungTieuDe;
        private Rectangle _vungMoTa;

        /// <summary>Phát sinh khi người dùng bấm nút hành động.</summary>
        public event EventHandler HanhDong;

        /// <summary>Khởi tạo khung trống.</summary>
        public UcLuong_KhungTrong()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            // Nền trắng để góc bo của nút (vẽ theo màu nền cha) khớp với thẻ trắng; vùng ngoài thẻ tự tô màu nền xám.
            BackColor = Color.White;
            _nut = new RoundedButton();
            _nut.Kieu = KieuNut.ChinhPrimary;
            _nut.Size = new Size(200, 40);
            _nut.Text = "Thực hiện";
            _nut.Click += Nut_Click;
            Controls.Add(_nut);
        }

        protected override Size DefaultSize
        {
            get { return new Size(600, 360); }
        }

        /// <summary>Biểu tượng (glyph trong Theme.Icon) hiển thị trong vòng tròn.</summary>
        [Category("Giao diện"), DefaultValue("")]
        public string BieuTuong
        {
            get { return _bieuTuong; }
            set { _bieuTuong = value ?? ""; Invalidate(); }
        }

        /// <summary>Dòng tiêu đề của trạng thái trống.</summary>
        [Category("Giao diện"), DefaultValue("Chưa có dữ liệu")]
        public string TieuDeTrong
        {
            get { return _tieuDe; }
            set { _tieuDe = value ?? ""; DoBoCuc(); }
        }

        /// <summary>Mô tả/hướng dẫn bên dưới tiêu đề (tự xuống dòng).</summary>
        [Category("Giao diện"), DefaultValue("")]
        public string MoTaTrong
        {
            get { return _moTa; }
            set { _moTa = value ?? ""; DoBoCuc(); }
        }

        /// <summary>Chữ trên nút hành động.</summary>
        [Category("Giao diện"), DefaultValue("Thực hiện")]
        public string ChuNut
        {
            get { return _nut.Text; }
            set { _nut.Text = value ?? ""; DoBoCuc(); }
        }

        /// <summary>Biểu tượng trên nút hành động.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string BieuTuongNut
        {
            get { return _nut.BieuTuong; }
            set { _nut.BieuTuong = value; DoBoCuc(); }
        }

        /// <summary>Có hiển thị nút hành động hay không.</summary>
        [Category("Giao diện"), DefaultValue(true)]
        public bool HienNut
        {
            get { return _hienNut; }
            set { _hienNut = value; DoBoCuc(); }
        }

        private int S(int px)
        {
            return Theme.Scale(this, px);
        }

        private void Nut_Click(object sender, EventArgs e)
        {
            EventHandler h = HanhDong;
            if (h != null) h(this, EventArgs.Empty);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            DoBoCuc();
        }

        private void DoBoCuc()
        {
            int rong = Math.Max(S(240), Math.Min(Width - S(32), S(540)));
            int le = S(36);
            int rongChu = Math.Max(S(100), rong - 2 * le);
            int hMoTa = _moTa.Length == 0 ? 0 : TextRenderer.MeasureText(_moTa, Theme.FontBody, new Size(rongChu, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter).Height;
            _nut.Width = Math.Max(S(180), TextRenderer.MeasureText(_nut.Text, _nut.Font).Width + S(string.IsNullOrEmpty(_nut.BieuTuong) ? 48 : 76));
            _nut.Height = S(40);
            int h = S(32) + S(60) + S(16) + S(28) + (hMoTa > 0 ? S(8) + hMoTa : 0) + (_hienNut ? S(24) + _nut.Height : 0) + S(32);
            _the = new Rectangle((Width - rong) / 2, Math.Max(0, (Height - h) / 2), rong, h);
            int y = _the.Y + S(32);
            _vungBieuTuong = new Rectangle(_the.X + (rong - S(60)) / 2, y, S(60), S(60));
            y += S(60) + S(16);
            _vungTieuDe = new Rectangle(_the.X + le, y, rongChu, S(28));
            y += S(28);
            _vungMoTa = Rectangle.Empty;
            if (hMoTa > 0)
            {
                y += S(8);
                _vungMoTa = new Rectangle(_the.X + le, y, rongChu, hMoTa);
                y += hMoTa;
            }
            if (_hienNut) _nut.Location = new Point(_the.X + (rong - _nut.Width) / 2, y + S(24));
            if (_nut.Visible != _hienNut) _nut.Visible = _hienNut;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (SolidBrush nen = new SolidBrush(Theme.Background)) g.FillRectangle(nen, ClientRectangle);
            if (_the.Width <= 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(_the, S(16)))
            {
                using (SolidBrush b = new SolidBrush(Theme.Surface)) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.Border)) g.DrawPath(pen, p);
            }
            using (SolidBrush b = new SolidBrush(Theme.PrimaryTint)) g.FillEllipse(b, _vungBieuTuong);
            g.SmoothingMode = SmoothingMode.None;
            if (_bieuTuong.Length > 0) Theme.VeBieuTuong(g, _bieuTuong, 20F, _vungBieuTuong, Theme.Primary);
            TextRenderer.DrawText(g, _tieuDe, Theme.FontHeader, _vungTieuDe, Theme.TextPrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if (!_vungMoTa.IsEmpty)
            {
                TextRenderer.DrawText(g, _moTa, Theme.FontBody, _vungMoTa, Theme.TextSecondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
        }
    }

    /// <summary>Dải thông báo bo góc (biểu tượng + chữ tự xuống dòng), ví dụ báo bảng lương đã khóa hoặc chỉ được xem.</summary>
    [DesignerCategory("Code")]
    public class UcLuong_ThongDiep : Control
    {
        private string _bieuTuong = "";
        private Color _mauNen = Color.FromArgb(254, 243, 199);
        private Color _mauChu = Color.FromArgb(146, 64, 14);

        /// <summary>Khởi tạo dải thông báo.</summary>
        public UcLuong_ThongDiep()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
        }

        protected override Size DefaultSize
        {
            get { return new Size(300, 40); }
        }

        /// <summary>Biểu tượng (glyph trong Theme.Icon) bên trái dòng chữ.</summary>
        [Category("Giao diện"), DefaultValue("")]
        public string BieuTuong
        {
            get { return _bieuTuong; }
            set { _bieuTuong = value ?? ""; Invalidate(); }
        }

        /// <summary>Màu nền dải thông báo.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "254, 243, 199")]
        public Color MauNen
        {
            get { return _mauNen; }
            set { _mauNen = value; Invalidate(); }
        }

        /// <summary>Màu chữ và biểu tượng.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "146, 64, 14")]
        public Color MauChu
        {
            get { return _mauChu; }
            set { _mauChu = value; Invalidate(); }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(new Rectangle(0, 0, Width - 1, Height - 1), Theme.Scale(this, 8)))
            using (SolidBrush b = new SolidBrush(_mauNen))
            {
                g.FillPath(b, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            int le = Theme.Scale(this, 10);
            int x = le;
            if (_bieuTuong.Length > 0)
            {
                int o = Theme.Scale(this, 18);
                Theme.VeBieuTuong(g, _bieuTuong, 10F, new Rectangle(x, (Height - o) / 2, o, o), _mauChu);
                x += o + Theme.Scale(this, 8);
            }
            int rong = Math.Max(0, Width - x - le);
            TextFormatFlags co = TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            int cao = TextRenderer.MeasureText(g, Text ?? "", Font, new Size(Math.Max(1, rong), int.MaxValue), co).Height;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, Math.Max(0, (Height - cao) / 2), rong, Math.Min(Height, cao + 2)), _mauChu, co);
        }
    }

    /// <summary>Bảng màu phẳng cho menu "Báo cáo" (nền trắng, mục đang chọn tô màu nhấn nhạt).</summary>
    public class UcLuong_BangMauMenu : ProfessionalColorTable
    {
        public override Color MenuItemSelected { get { return Theme.PrimaryTint; } }
        public override Color MenuItemBorder { get { return Theme.PrimaryTint; } }
        public override Color MenuBorder { get { return Theme.Border; } }
        public override Color ToolStripDropDownBackground { get { return Theme.Surface; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Surface; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Surface; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Surface; } }
        public override Color SeparatorDark { get { return Theme.Border; } }
        public override Color SeparatorLight { get { return Theme.Surface; } }
    }
}
