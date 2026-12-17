using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Hộp thoại Quản trị đặt lại mật khẩu cho một tài khoản: mật khẩu mới + nhập lại.
    /// Gọi TaiKhoanBUS.DatLaiMatKhau; thành công → toast và đóng (DialogResult.OK); lỗi hiển thị ngay trong hộp thoại.
    /// </summary>
    public partial class UcCaiDat_DatLaiMatKhau : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private readonly string _tenDangNhap;

        /// <summary>Khởi tạo hộp thoại (dùng cho trình thiết kế).</summary>
        public UcCaiDat_DatLaiMatKhau()
        {
            InitializeComponent();
            logo.BieuTuong = Theme.Icon.ChiaKhoa;
            btnDong.BieuTuong = Theme.Icon.DongCuaSo;
            khungMoi.BieuTuong = Theme.Icon.Khoa;
            khungNhapLai.BieuTuong = Theme.Icon.Khoa;
            btnLuu.BieuTuong = Theme.Icon.ChiaKhoa;
        }

        /// <summary>Khởi tạo hộp thoại cho tài khoản cần đặt lại mật khẩu.</summary>
        public UcCaiDat_DatLaiMatKhau(string tenDangNhap, string hoTen) : this()
        {
            _tenDangNhap = tenDangNhap;
            lblTaiKhoan.Text = "Tài khoản: " + tenDangNhap + (string.IsNullOrWhiteSpace(hoTen) ? "" : "  ·  " + hoTen.Trim());
        }

        /// <summary>Tên đăng nhập của tài khoản được đặt lại mật khẩu.</summary>
        public string TenDangNhap
        {
            get { return _tenDangNhap; }
        }

        /// <summary>Đổ bóng cho cửa sổ không viền.</summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000;
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtMatKhauMoi.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Theme.BorderStrong))
            {
                e.Graphics.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
        }

        /// <summary>Kiểm tra dữ liệu nhập rồi đặt lại mật khẩu; trả về true nếu thành công.</summary>
        public bool DatLai()
        {
            string moi = txtMatKhauMoi.Text;
            if (string.IsNullOrEmpty(_tenDangNhap)) { HienLoi("Chưa chọn tài khoản.", null, null); return false; }
            if (moi.Length == 0) { HienLoi("Vui lòng nhập mật khẩu mới.", khungMoi, txtMatKhauMoi); return false; }
            if (txtNhapLai.Text != moi) { HienLoi("Mật khẩu nhập lại không khớp với mật khẩu mới.", khungNhapLai, txtNhapLai); return false; }

            Cursor cu = Cursor.Current;
            btnLuu.Enabled = false;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                new TaiKhoanBUS().DatLaiMatKhau(_tenDangNhap, moi);
                Cursor.Current = cu;
                ThongBao.ThanhCong("Đã đặt lại mật khẩu cho tài khoản " + _tenDangNhap + ".");
                return true;
            }
            catch (BusinessException ex)
            {
                Cursor.Current = cu;
                HienLoi(ex.Message, khungMoi, txtMatKhauMoi);
            }
            catch (Exception ex)
            {
                Cursor.Current = cu;
                ThongBao.Loi(ex);
            }
            finally
            {
                if (!IsDisposed) btnLuu.Enabled = true;
            }
            return false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!DatLai()) return;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void HienLoi(string thongDiep, KhungNhap khung, TextBox o)
        {
            lblLoi.Text = thongDiep;
            if (khung != null) khung.CoLoi = true;
            if (o != null)
            {
                o.Focus();
                o.SelectAll();
            }
        }

        private void XoaLoi(object sender, EventArgs e)
        {
            if (lblLoi.Text.Length > 0) lblLoi.Text = "";
            khungMoi.CoLoi = false;
            khungNhapLai.CoLoi = false;
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            bool an = !chkHienMatKhau.Checked;
            txtMatKhauMoi.UseSystemPasswordChar = an;
            txtNhapLai.UseSystemPasswordChar = an;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void pnlChan_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border))
            {
                e.Graphics.DrawLine(p, 0, 0, pnlChan.Width, 0);
            }
        }

        private void KeoCuaSo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
        }
    }
}
