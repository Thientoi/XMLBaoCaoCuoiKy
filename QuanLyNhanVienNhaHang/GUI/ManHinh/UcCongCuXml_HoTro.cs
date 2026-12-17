using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Nhãn kết quả dạng viên (nền nhạt bo tròn, biểu tượng và chữ), tự co giãn theo nội dung.
    /// Dùng ở trang "Kiểm tra hợp lệ" của màn hình Công cụ XML.
    /// </summary>
    public class UcCongCuXml_NhanKetQua : Control
    {
        private string _bieuTuong = "";
        private Color _mauNen = Color.FromArgb(220, 252, 231);
        private Color _mauChu = Color.FromArgb(21, 128, 61);

        /// <summary>Khởi tạo nhãn với phông chữ đậm nhỏ và chiều cao 30px.</summary>
        public UcCongCuXml_NhanKetQua()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            Font = Theme.FontSmallBold;
            Margin = new Padding(0, 0, 8, 8);
            Size = new Size(160, 30);
        }

        /// <summary>Ký tự biểu tượng (Segoe MDL2 Assets) vẽ bên trái chữ.</summary>
        [Category("Appearance"), DefaultValue("")]
        public string BieuTuong
        {
            get { return _bieuTuong; }
            set
            {
                _bieuTuong = value ?? "";
                TinhKichThuoc();
                Invalidate();
            }
        }

        /// <summary>Màu nền viên.</summary>
        [Category("Appearance")]
        public Color MauNen
        {
            get { return _mauNen; }
            set { _mauNen = value; Invalidate(); }
        }

        /// <summary>Màu chữ và biểu tượng.</summary>
        [Category("Appearance")]
        public Color MauChu
        {
            get { return _mauChu; }
            set { _mauChu = value; Invalidate(); }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            TinhKichThuoc();
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            TinhKichThuoc();
        }

        private void TinhKichThuoc()
        {
            int chu = TextRenderer.MeasureText(Text ?? "", Font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width;
            int bieuTuong = _bieuTuong.Length > 0 ? Theme.Scale(this, 22) : 0;
            Size = new Size(chu + bieuTuong + Theme.Scale(this, 24), Theme.Scale(this, 30));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Surface);
            Theme.ThietLapDoHoa(g);
            Rectangle khung = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath duong = Theme.TaoDuongBoGoc(khung, khung.Height / 2))
            using (SolidBrush nen = new SolidBrush(_mauNen))
            {
                g.FillPath(nen, duong);
            }
            int x = Theme.Scale(this, 12);
            if (_bieuTuong.Length > 0)
            {
                Rectangle o = new Rectangle(x, 0, Theme.Scale(this, 16), Height);
                Theme.VeBieuTuong(g, _bieuTuong, 9f, o, _mauChu);
                x = o.Right + Theme.Scale(this, 6);
            }
            Rectangle vungChu = new Rectangle(x, 0, Math.Max(0, Width - x - Theme.Scale(this, 8)), Height);
            TextRenderer.DrawText(g, Text, Font, vungChu, _mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Một dòng trong lưới lỗi của trang "Kiểm tra hợp lệ" (gắn với tệp và loại kiểm tra).</summary>
    public sealed class UcCongCuXml_DongLoi
    {
        /// <summary>Tên tệp dữ liệu, ví dụ NhanVien.xml.</summary>
        public string Tep { get; set; }

        /// <summary>Loại kiểm tra: XSD hoặc DTD.</summary>
        public string Loai { get; set; }

        /// <summary>Số dòng (0 = không xác định).</summary>
        public int Dong { get; set; }

        /// <summary>Số cột (0 = không xác định).</summary>
        public int Cot { get; set; }

        /// <summary>Mức độ: Lỗi / Cảnh báo.</summary>
        public string MucDo { get; set; }

        /// <summary>Nội dung thông báo.</summary>
        public string NoiDung { get; set; }

        /// <summary>Dòng dạng chữ (rỗng khi không xác định).</summary>
        public string DongHienThi
        {
            get { return Dong > 0 ? Dong.ToString() : ""; }
        }

        /// <summary>Cột dạng chữ (rỗng khi không xác định).</summary>
        public string CotHienThi
        {
            get { return Cot > 0 ? Cot.ToString() : ""; }
        }
    }

    /// <summary>Mục của ComboBox câu XPath mẫu (Mau = null là dòng gợi ý đầu danh sách).</summary>
    public sealed class UcCongCuXml_MucMau
    {
        /// <summary>Tạo mục với câu mẫu và chữ hiển thị.</summary>
        public UcCongCuXml_MucMau(CauXPathMau mau, string ten)
        {
            Mau = mau;
            Ten = ten;
        }

        /// <summary>Câu XPath mẫu (null với dòng gợi ý).</summary>
        public CauXPathMau Mau { get; private set; }

        /// <summary>Chữ hiển thị trong danh sách.</summary>
        public string Ten { get; private set; }

        public override string ToString()
        {
            return Ten;
        }
    }
}
