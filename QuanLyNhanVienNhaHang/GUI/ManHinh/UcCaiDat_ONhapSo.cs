using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Ô nhập số của màn hình Cài đặt: nhãn phía trên, khung bo góc chứa NumericUpDown không viền
    /// và đơn vị (phút, %, đ/lần...) ở bên phải. Dùng cho các quy định chấm công và lương.
    /// </summary>
    [DefaultEvent("GiaTriThayDoi")]
    public class UcCaiDat_ONhapSo : Panel
    {
        private const int CaoNhan = 20;
        private const int KhoangNhan = 4;
        private const int CaoKhung = 34;
        private const int RongKhungToiDa = 210;
        private const int KhoangDonVi = 8;

        private static readonly Font FontNhan = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point);

        private readonly Label _lblNhan = new Label();
        private readonly KhungNhap _khung = new KhungNhap();
        private readonly NumericUpDown _nud = new NumericUpDown();
        private readonly Label _lblDonVi = new Label();
        private int _rongDonVi = 64;

        /// <summary>Phát sinh khi giá trị của ô thay đổi (người dùng sửa hoặc gán bằng mã).</summary>
        public event EventHandler GiaTriThayDoi;

        /// <summary>Khởi tạo ô nhập số với nhãn, khung và đơn vị.</summary>
        public UcCaiDat_ONhapSo()
        {
            SuspendLayout();
            _lblNhan.AutoSize = false;
            _lblNhan.Font = FontNhan;
            _lblNhan.ForeColor = Color.FromArgb(51, 65, 85);
            _lblNhan.TextAlign = ContentAlignment.TopLeft;
            _lblNhan.UseMnemonic = false;

            _nud.BorderStyle = BorderStyle.None;
            _nud.BackColor = Color.White;
            _nud.TextAlign = HorizontalAlignment.Right;
            _nud.Maximum = 1000000000m;
            _nud.ValueChanged += Nud_ValueChanged;
            _khung.Controls.Add(_nud);

            _lblDonVi.AutoSize = false;
            _lblDonVi.ForeColor = Theme.TextMuted;
            _lblDonVi.TextAlign = ContentAlignment.MiddleLeft;
            _lblDonVi.UseMnemonic = false;

            Controls.Add(_lblNhan);
            Controls.Add(_khung);
            Controls.Add(_lblDonVi);
            Size = new Size(240, 60);
            ResumeLayout(false);
        }

        /// <summary>Nhãn hiển thị phía trên ô nhập.</summary>
        [Category("Cài đặt"), DefaultValue(""), Description("Nhãn hiển thị phía trên ô nhập.")]
        public string NhanDe
        {
            get { return _lblNhan.Text; }
            set { _lblNhan.Text = value ?? ""; }
        }

        /// <summary>Đơn vị hiển thị bên phải khung (để trống thì khung chiếm hết chiều rộng).</summary>
        [Category("Cài đặt"), DefaultValue(""), Description("Đơn vị hiển thị bên phải khung.")]
        public string DonVi
        {
            get { return _lblDonVi.Text; }
            set
            {
                _lblDonVi.Text = value ?? "";
                SapXep();
            }
        }

        /// <summary>Chiều rộng dành cho đơn vị (pixel ở 96 DPI).</summary>
        [Category("Cài đặt"), DefaultValue(64)]
        public int RongDonVi
        {
            get { return _rongDonVi; }
            set
            {
                _rongDonVi = Math.Max(0, value);
                SapXep();
            }
        }

        /// <summary>Số chữ số thập phân.</summary>
        [Category("Cài đặt"), DefaultValue(0)]
        public int SoLe
        {
            get { return _nud.DecimalPlaces; }
            set { _nud.DecimalPlaces = Math.Max(0, Math.Min(4, value)); }
        }

        /// <summary>Hiển thị dấu phân cách hàng nghìn (dùng cho số tiền).</summary>
        [Category("Cài đặt"), DefaultValue(false)]
        public bool PhanCachNghin
        {
            get { return _nud.ThousandsSeparator; }
            set { _nud.ThousandsSeparator = value; }
        }

        /// <summary>Giá trị nhỏ nhất được phép nhập.</summary>
        [Category("Cài đặt"), DefaultValue(typeof(decimal), "0")]
        public decimal ToiThieu
        {
            get { return _nud.Minimum; }
            set { _nud.Minimum = value; }
        }

        /// <summary>Giá trị lớn nhất được phép nhập.</summary>
        [Category("Cài đặt"), DefaultValue(typeof(decimal), "1000000000")]
        public decimal ToiDa
        {
            get { return _nud.Maximum; }
            set { _nud.Maximum = value; }
        }

        /// <summary>Bước tăng/giảm khi bấm mũi tên.</summary>
        [Category("Cài đặt"), DefaultValue(typeof(decimal), "1")]
        public decimal BuocNhay
        {
            get { return _nud.Increment; }
            set { _nud.Increment = value; }
        }

        /// <summary>Giá trị hiện tại (tự kẹp vào khoảng [ToiThieu, ToiDa]).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal GiaTri
        {
            get { return _nud.Value; }
            set { _nud.Value = Math.Max(_nud.Minimum, Math.Min(_nud.Maximum, value)); }
        }

        /// <summary>Tô viền đỏ báo lỗi.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CoLoi
        {
            get { return _khung.CoLoi; }
            set { _khung.CoLoi = value; }
        }

        /// <summary>Đặt tiêu điểm vào ô nhập và bôi đen giá trị.</summary>
        public void ChonO()
        {
            _nud.Focus();
            _nud.Select(0, _nud.Text.Length);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            SapXep();
        }

        private void SapXep()
        {
            int caoNhan = Theme.Scale(this, CaoNhan);
            int caoKhung = Theme.Scale(this, CaoKhung);
            int yKhung = caoNhan + Theme.Scale(this, KhoangNhan);
            int w = ClientSize.Width;
            bool coDonVi = _lblDonVi.Text.Length > 0;
            int rongDonVi = coDonVi ? Theme.Scale(this, _rongDonVi) : 0;
            int khoang = coDonVi ? Theme.Scale(this, KhoangDonVi) : 0;
            int rongKhung = Math.Max(Theme.Scale(this, 60), Math.Min(Theme.Scale(this, RongKhungToiDa), w - rongDonVi - khoang));

            _lblNhan.SetBounds(0, 0, w, caoNhan);
            _khung.SetBounds(0, yKhung, rongKhung, caoKhung);
            _lblDonVi.SetBounds(rongKhung + khoang, yKhung, Math.Max(0, w - rongKhung - khoang), caoKhung);
            _lblDonVi.Visible = coDonVi;
        }

        private void Nud_ValueChanged(object sender, EventArgs e)
        {
            if (_khung.CoLoi) _khung.CoLoi = false;
            EventHandler h = GiaTriThayDoi;
            if (h != null) h(this, EventArgs.Empty);
        }
    }
}
