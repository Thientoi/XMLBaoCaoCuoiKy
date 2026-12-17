using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Công cụ XML — trang trình diễn của môn XML. Bên trái là cây tệp của hệ thống (dữ liệu XML,
    /// lược đồ XSD, DTD, XSLT) kèm trạng thái hợp lệ, số bản ghi và dung lượng; bên phải là bốn trang:
    /// xem/sửa nội dung có tô màu cú pháp, truy vấn XPath, kiểm tra hợp lệ theo XSD/DTD và biến đổi XSLT.
    /// </summary>
    public partial class UcCongCuXml : UcBase
    {
        private const string LoaiDuLieu = "Dữ liệu XML";
        private const string LoaiXsd = "Lược đồ XSD";
        private const string LoaiDtd = "DTD";
        private const string LoaiXslt = "XSLT";
        private const string TepMacDinh = "NhanVien.xml";
        private const string XsltMacDinh = "DanhSachNhanVien.xslt";
        private const int GioiHanXmlNgoai = 60000;
        private const float CoChuNoiDung = 10f;
        private const string GlyphMoRong = "";
        private const string GlyphThuGon = "";
        private const string GlyphChay = "";

        private static readonly string[] ThuTuNhom = { LoaiDuLieu, LoaiXsd, LoaiDtd, LoaiXslt };
        private static readonly Regex MauViTri = new Regex(@"dòng\s+(\d+)\D{1,16}?cột\s+(\d+)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private readonly CongCuXmlBUS _bus = new CongCuXmlBUS();
        private readonly HashSet<string> _nhomDong = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<UcCongCuXml_NhanKetQua> _nhanKetQua = new List<UcCongCuXml_NhanKetQua>();
        private List<ThongTinFileXml> _dsTep = new List<ThongTinFileXml>();
        private ThongTinFileXml _tepDangXem;
        private string _noiDungGoc = "";
        private string _ketQuaXslt;
        private bool _dangSua;
        private bool _coThayDoi;
        private bool _boQuaSuKien;
        private bool _duocSua;
        private bool _daNapMau;
        private bool _daGhepXslt;
        private bool _daNhacChiDoc;
        private Form _formCha;
        private Font _fontHuyHieu;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        /// <summary>Khởi tạo màn hình (dữ liệu được nạp trong TaiDuLieu).</summary>
        public UcCongCuXml()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            GridHelper.ApDung(dgvLoiSua);
            GridHelper.ApDung(dgvXp);
            GridHelper.ApDung(dgvKtLoi);
            dgvLoiSua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKtLoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            GridHelper.CanGiua(colLsDong);
            GridHelper.CanGiua(colLsCot);
            GridHelper.CanGiua(colXpStt);
            GridHelper.CanGiua(colKtDong);
            GridHelper.CanGiua(colKtCot);
            GridHelper.ChipCot(dgvLoiSua, colLsMucDo.Name, MauMucDo);
            GridHelper.ChipCot(dgvKtLoi, colKtMucDo.Name, MauMucDo);
            GridHelper.ChipCot(dgvKtLoi, colKtLoai.Name, MauLoaiKiemTra);
            GridHelper.ChipCot(dgvXp, colXpLoai.Name, MauLoaiNut);
            GridHelper.TrangThaiRong(dgvLoiSua, "Không có lỗi");
            GridHelper.TrangThaiRong(dgvXp, "Chọn một câu mẫu hoặc nhập biểu thức XPath rồi nhấn Thực thi");
            GridHelper.TrangThaiRong(dgvKtLoi, "Chưa kiểm tra — chọn tệp rồi nhấn Kiểm tra XSD, Kiểm tra DTD hoặc Kiểm tra tất cả");
            GridHelper.BatVeDemDoi(flpKtKetQua);

            cardTep.BieuTuongTieuDe = Theme.Icon.Xml;
            btnLamMoiTep.BieuTuong = Theme.Icon.LamMoi;
            btnMoThuMucDuLieu.BieuTuong = Theme.Icon.ThuMuc;
            btnDinhDangLai.BieuTuong = Theme.Icon.DanhSach;
            btnHuySua.BieuTuong = Theme.Icon.Huy;
            btnKiemTraLuu.BieuTuong = Theme.Icon.Luu;
            btnXpThucThi.BieuTuong = GlyphChay;
            btnKtXsd.BieuTuong = Theme.Icon.Dung;
            btnKtDtd.BieuTuong = Theme.Icon.Dung;
            btnKtTatCa.BieuTuong = Theme.Icon.DanhSach;
            btnXsBienDoi.BieuTuong = Theme.Icon.BaoCao;
            btnXsMoCuaSo.BieuTuong = Theme.Icon.TrinhDuyet;
            btnXsMoExcel.BieuTuong = Theme.Icon.Xuat;
            btnXsMoThuMuc.BieuTuong = Theme.Icon.ThuMuc;
            lblXsTdBieuTuong.Font = Theme.FontIcon(26f);
            lblXsTdBieuTuong.Text = Theme.Icon.BaoCao;
            pnlThanhSua.BackColor = Theme.PrimarySoft;
            lblThanhSua.ForeColor = Theme.PrimaryPressed;
            lblTrangThaiRtb.BackColor = Theme.Background;
            pnlKhungRtb.BackColor = Theme.Border;
            pnlXpKhungXml.BackColor = Theme.Border;
            pnlXsKhungWeb.BackColor = Theme.Border;
            lblGhiChuTepLon.BackColor = Theme.WarningSoft;
            lblXpLoi.BackColor = Theme.DangerSoft;
            pnlXpGiaTriDon.BackColor = Theme.SurfaceAlt;

            tvTep.ItemHeight = Theme.Scale(tvTep, 44);
            _fontHuyHieu = Theme.LayFont("Segoe UI Semibold", 7f);
            toolTip.SetToolTip(btnXpThucThi, "Thực thi biểu thức (Ctrl + Enter)");
            toolTip.SetToolTip(btnMoThuMucDuLieu, "Mở thư mục Data bằng File Explorer");

            CapNhatCheDoSua();
            ChonTrang(0);
        }

        /// <summary>Tiêu đề màn hình.</summary>
        public override string TieuDe
        {
            get { return "Công cụ XML"; }
        }

        /// <summary>Mô tả ngắn của màn hình.</summary>
        public override string MoTa
        {
            get { return "Xem dữ liệu XML, kiểm tra XSD/DTD, truy vấn XPath, biến đổi XSLT"; }
        }

        /// <summary>
        /// Nạp lại cây tệp (giữ tệp đang chọn, lần đầu chọn NhanVien.xml), các danh sách chọn và quyền sửa.
        /// Nội dung đang sửa dở không bị ghi đè.
        /// </summary>
        public override void TaiDuLieu()
        {
            _duocSua = DuocSua(ChucNang.CongCuXml);
            if (!_duocSua && _dangSua && !_coThayDoi) ThoatSua(false);
            NapDanhSachTep(_tepDangXem != null ? _tepDangXem.DuongDan : null);
            NapDanhSachChon();
            CapNhatCheDoSua();
        }

        #region Phím tắt và cảnh báo khi rời màn hình

        /// <summary>Ctrl+S lưu (khi đang sửa), F5 làm mới, Ctrl+Enter thực thi XPath.</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!LaCheDoThietKe)
            {
                if (keyData == (Keys.Control | Keys.S) && _dangSua)
                {
                    KiemTraVaLuu();
                    return true;
                }
                if (keyData == (Keys.Control | Keys.Enter) && pnlXPath.Visible)
                {
                    ThucThiXPath();
                    return true;
                }
                if (keyData == Keys.F5)
                {
                    LamMoiTep();
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>Gắn cảnh báo "còn thay đổi chưa lưu" vào sự kiện đóng của cửa sổ chứa.</summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (LaCheDoThietKe) return;
            Form f = FindForm();
            if (f == null || f == _formCha) return;
            if (_formCha != null) _formCha.FormClosing -= FormCha_FormClosing;
            _formCha = f;
            _formCha.FormClosing += FormCha_FormClosing;
        }

        /// <summary>Gỡ sự kiện đóng cửa sổ khi điều khiển bị hủy.</summary>
        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (!RecreatingHandle && _formCha != null)
            {
                _formCha.FormClosing -= FormCha_FormClosing;
                _formCha = null;
            }
            base.OnHandleDestroyed(e);
        }

        /// <summary>Nhắc nhở khi rời màn hình mà tệp đang sửa còn thay đổi chưa lưu (nội dung vẫn được giữ).</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!LaCheDoThietKe && !Visible && !Disposing && _dangSua && _coThayDoi)
                ThongBao.ThongTin(TenTepDangXem() + " còn thay đổi chưa lưu — quay lại Công cụ XML để lưu.");
        }

        private void FormCha_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.Cancel || !_dangSua || !_coThayDoi) return;
            if (!ThongBao.XacNhan(TenTepDangXem() + " còn thay đổi chưa lưu.\nVẫn đóng và bỏ các thay đổi này?",
                    "Thay đổi chưa lưu", "Bỏ thay đổi", true))
                e.Cancel = true;
        }

        #endregion

        #region Cây tệp

        private void NapDanhSachTep(string duongDanChon)
        {
            List<ThongTinFileXml> ds;
            Cursor conTro = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                ds = _bus.LayDanhSachFile() ?? new List<ThongTinFileXml>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                ds = new List<ThongTinFileXml>();
            }
            finally
            {
                Cursor.Current = conTro;
            }
            _dsTep = ds;

            foreach (TreeNode cu in tvTep.Nodes)
            {
                if (cu.IsExpanded) _nhomDong.Remove(cu.Name);
                else _nhomDong.Add(cu.Name);
            }

            TreeNode chon = null, macDinh = null, dauTien = null;
            bool boQua = _boQuaSuKien;
            _boQuaSuKien = true;
            tvTep.BeginUpdate();
            try
            {
                tvTep.Nodes.Clear();
                foreach (string loai in ThuTuNhom)
                {
                    List<ThongTinFileXml> nhom = ds.Where(t => t.Loai == loai).ToList();
                    if (nhom.Count == 0) continue;
                    TreeNode nutNhom = new TreeNode(TenNhom(loai)) { Name = loai, Tag = loai };
                    foreach (ThongTinFileXml tt in nhom)
                    {
                        TreeNode nut = new TreeNode(tt.Ten) { Name = tt.DuongDan ?? tt.Ten, Tag = tt, ToolTipText = GoiYTep(tt) };
                        nutNhom.Nodes.Add(nut);
                        if (dauTien == null) dauTien = nut;
                        if (macDinh == null && loai == LoaiDuLieu && CungTen(tt.Ten, TepMacDinh)) macDinh = nut;
                        if (chon == null && duongDanChon != null && CungTen(tt.DuongDan, duongDanChon)) chon = nut;
                    }
                    tvTep.Nodes.Add(nutNhom);
                    if (_nhomDong.Contains(loai)) nutNhom.Collapse();
                    else nutNhom.Expand();
                }
                chon = chon ?? macDinh ?? dauTien;
                if (chon != null)
                {
                    if (!chon.Parent.IsExpanded) chon.Parent.Expand();
                    tvTep.SelectedNode = chon;
                }
            }
            finally
            {
                tvTep.EndUpdate();
                _boQuaSuKien = boQua;
            }
            CapNhatTomTatTep();

            ThongTinFileXml ttChon = chon != null ? chon.Tag as ThongTinFileXml : null;
            if (ttChon == null)
            {
                _tepDangXem = null;
                _noiDungGoc = "";
                NapNoiDung("", false);
                CapNhatTieuDeTep();
                return;
            }
            bool cungTep = _tepDangXem != null && CungTen(_tepDangXem.DuongDan, ttChon.DuongDan);
            if (cungTep && _dangSua)
            {
                // Đang sửa: chỉ cập nhật thông tin tệp, giữ nguyên nội dung người dùng đang gõ.
                _tepDangXem = ttChon;
                CapNhatTieuDeTep();
            }
            else HienThiTep(ttChon, cungTep);
        }

        private void CapNhatTomTatTep()
        {
            List<ThongTinFileXml> duLieu = _dsTep.Where(LaTepDuLieu).ToList();
            if (_dsTep.Count == 0)
            {
                lblTomTatTep.Text = "Không đọc được danh sách tệp XML.";
                lblTomTatTep.ForeColor = Theme.Danger;
                return;
            }
            int soLoi = duLieu.Count(t => t.HopLe != true);
            lblTomTatTep.Text = string.Format(DinhDang.VanHoa, "{0} tệp · {1} tệp dữ liệu {2}", _dsTep.Count, duLieu.Count,
                soLoi == 0 ? "đều hợp lệ theo XSD" : "(" + soLoi + " tệp có lỗi XSD)");
            lblTomTatTep.ForeColor = soLoi == 0 ? Theme.TextSecondary : Theme.Danger;
        }

        private void tvTep_HandleCreated(object sender, EventArgs e)
        {
            // TVS_EX_DOUBLEBUFFER: cây tự vẽ không nháy khi cuộn hoặc rê chuột.
            SendMessage(tvTep.Handle, 0x112C, (IntPtr)0x0004, (IntPtr)0x0004);
        }

        private void tvTep_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            if (_boQuaSuKien) return;
            ThongTinFileXml tt = e.Node != null ? e.Node.Tag as ThongTinFileXml : null;
            if (tt == null)
            {
                e.Cancel = true; // nút nhóm chỉ để mở/thu gọn
                return;
            }
            if (_tepDangXem != null && CungTen(tt.DuongDan, _tepDangXem.DuongDan)) return;
            if (_dangSua && _coThayDoi && !ThongBao.XacNhan(
                    TenTepDangXem() + " còn thay đổi chưa lưu.\nMở tệp khác sẽ bỏ các thay đổi này.",
                    "Thay đổi chưa lưu", "Bỏ thay đổi", true))
                e.Cancel = true;
        }

        private void tvTep_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (_boQuaSuKien) return;
            ThongTinFileXml tt = e.Node != null ? e.Node.Tag as ThongTinFileXml : null;
            if (tt == null || (_tepDangXem != null && CungTen(tt.DuongDan, _tepDangXem.DuongDan))) return;
            if (_dangSua)
            {
                _coThayDoi = false;
                ThoatSua(false);
            }
            HienThiTep(tt, false);
            DongBoTheoTep(tt);
        }

        private void tvTep_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Node != null && e.Node.Level == 0) e.Node.Toggle();
        }

        private void tvTep_KeyDown(object sender, KeyEventArgs e)
        {
            TreeNode nut = tvTep.SelectedNode;
            if ((e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) && nut != null && nut.Level == 0)
            {
                nut.Toggle();
                e.Handled = true;
            }
        }

        private void tvTep_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Node == null || e.Bounds.Width <= 0 || e.Bounds.Height <= 0) return;
            Graphics g = e.Graphics;
            Rectangle hang = new Rectangle(0, e.Bounds.Top, tvTep.ClientSize.Width, e.Bounds.Height);
            using (SolidBrush nen = new SolidBrush(tvTep.BackColor)) g.FillRectangle(nen, hang);
            Theme.ThietLapDoHoa(g);
            ThongTinFileXml tt = e.Node.Tag as ThongTinFileXml;
            if (tt == null) VeNhom(g, e.Node, hang);
            else VeTep(g, e.Node, tt, hang, (e.State & TreeNodeStates.Hot) != 0);
        }

        private void VeNhom(Graphics g, TreeNode nut, Rectangle hang)
        {
            if (nut.Index > 0)
            {
                using (Pen but = new Pen(Theme.Border))
                    g.DrawLine(but, hang.Left + S(6), hang.Top + S(5), hang.Right - S(6), hang.Top + S(5));
            }
            Rectangle vung = new Rectangle(hang.Left + S(6), hang.Top + S(14), hang.Width - S(12), hang.Height - S(16));
            Rectangle muiTen = new Rectangle(vung.Left, vung.Top, S(14), vung.Height);
            Theme.VeBieuTuong(g, nut.IsExpanded ? GlyphMoRong : GlyphThuGon, 7.5f, muiTen, Theme.TextMuted);
            Rectangle chu = new Rectangle(muiTen.Right + S(6), vung.Top, Math.Max(0, vung.Right - muiTen.Right - S(6)), vung.Height);
            const TextFormatFlags kieu = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(g, nut.Text.ToUpper(DinhDang.VanHoa), Theme.FontSmallBold, chu, Theme.TextSecondary, kieu | TextFormatFlags.Left);
            TextRenderer.DrawText(g, nut.Nodes.Count + " tệp", Theme.FontSmall, chu, Theme.TextMuted, kieu | TextFormatFlags.Right);
        }

        private void VeTep(Graphics g, TreeNode nut, ThongTinFileXml tt, Rectangle hang, bool hover)
        {
            bool chon = nut.IsSelected;
            Rectangle o = new Rectangle(hang.Left + S(2), hang.Top + S(2), hang.Width - S(4), hang.Height - S(4));
            if (chon || hover)
            {
                using (GraphicsPath duong = Theme.TaoDuongBoGoc(o, S(8)))
                using (SolidBrush nen = new SolidBrush(chon ? Theme.PrimarySoft : Theme.SurfaceAlt))
                    g.FillPath(nen, duong);
                if (chon)
                {
                    using (SolidBrush vach = new SolidBrush(Theme.Primary))
                        g.FillRectangle(vach, o.Left, o.Top + S(9), S(3), o.Height - S(18));
                }
            }
            Rectangle huyHieu = new Rectangle(o.Left + S(10), o.Top + (o.Height - S(26)) / 2, S(26), S(26));
            VeHuyHieu(g, tt, huyHieu);

            int x = huyHieu.Right + S(9);
            int rong = Math.Max(0, o.Right - S(6) - x);
            const TextFormatFlags kieu = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                                         | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(g, tt.Ten, Theme.FontBody, new Rectangle(x, o.Top + S(2), rong, S(20)),
                chon ? Theme.PrimaryPressed : Theme.TextPrimary, kieu);
            TextRenderer.DrawText(g, ChiTietTep(tt), Theme.FontSmall, new Rectangle(x, o.Top + S(21), rong, S(17)),
                tt.HopLe == false ? Theme.Danger : Theme.TextSecondary, kieu);
        }

        private void VeHuyHieu(Graphics g, ThongTinFileXml tt, Rectangle khung)
        {
            if (LaTepDuLieu(tt))
            {
                Color nen = Theme.SurfaceAlt, chu = Theme.TextMuted;
                string glyph = Theme.Icon.Xml;
                if (tt.HopLe == true)
                {
                    nen = Theme.SuccessSoft;
                    chu = Theme.Success;
                    glyph = Theme.Icon.Dung;
                }
                else if (tt.HopLe == false)
                {
                    nen = Theme.DangerSoft;
                    chu = Theme.Danger;
                    glyph = Theme.Icon.Huy;
                }
                using (SolidBrush b = new SolidBrush(nen)) g.FillEllipse(b, khung);
                Theme.VeBieuTuong(g, glyph, 9f, khung, chu);
                return;
            }
            Theme.ChipColors mau = tt.Loai == LoaiXsd ? Theme.ChipThongTin : tt.Loai == LoaiDtd ? Theme.ChipTim : Theme.ChipCanhBao;
            string nhan = tt.Loai == LoaiXsd ? "XSD" : tt.Loai == LoaiDtd ? "DTD" : "XSL";
            Rectangle vien = new Rectangle(khung.Left - S(3), khung.Top + S(4), khung.Width + S(6), khung.Height - S(8));
            using (GraphicsPath duong = Theme.TaoDuongBoGoc(vien, S(5)))
            using (SolidBrush b = new SolidBrush(mau.Nen))
                g.FillPath(b, duong);
            TextRenderer.DrawText(g, nhan, _fontHuyHieu ?? Theme.FontSmallBold, vien, mau.Chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        private void btnLamMoiTep_Click(object sender, EventArgs e)
        {
            LamMoiTep();
        }

        private void LamMoiTep()
        {
            NapDanhSachTep(_tepDangXem != null ? _tepDangXem.DuongDan : null);
            NapDanhSachChon();
            CapNhatCheDoSua();
            ThongBao.ThongTin(_dangSua && _coThayDoi
                ? "Đã làm mới danh sách tệp — nội dung đang sửa được giữ nguyên."
                : "Đã làm mới danh sách tệp và kiểm tra lại XSD.");
        }

        private void btnMoThuMucDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                string thuMuc = XmlDataContext.Current.ThuMucDuLieu;
                string doiSo = "\"" + thuMuc + "\"";
                if (_tepDangXem != null && LaTepDuLieu(_tepDangXem) && File.Exists(_tepDangXem.DuongDan))
                    doiSo = "/select,\"" + _tepDangXem.DuongDan + "\"";
                Process p = Process.Start("explorer.exe", doiSo);
                if (p != null) p.Dispose();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        #endregion

        #region Trang "Nội dung"

        private void HienThiTep(ThongTinFileXml tt, bool giuViTri)
        {
            string noiDung;
            try
            {
                noiDung = _bus.DocNoiDung(tt.DuongDan) ?? "";
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                noiDung = "";
            }
            _tepDangXem = tt;
            _noiDungGoc = noiDung;
            _coThayDoi = false;
            _daNhacChiDoc = false;
            pnlLoiSua.Visible = false;
            NapNoiDung(noiDung, giuViTri);
            CapNhatTieuDeTep();
            CapNhatCheDoSua();
        }

        /// <summary>Hiển thị nội dung đã tô màu (một lần bằng RTF; tệp lớn chỉ tô 200 KB đầu).</summary>
        private void NapNoiDung(string noiDung, bool giuViTri)
        {
            int viTri = giuViTri ? rtbNoiDung.SelectionStart : 0;
            bool biCat;
            Cursor conTro = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            bool boQua = _boQuaSuKien;
            _boQuaSuKien = true;
            try
            {
                biCat = UcCongCuXml_ToMauXml.HienThi(rtbNoiDung, noiDung, UcCongCuXml_ToMauXml.GioiHanToMau, CoChuNoiDung);
                if (viTri > 0 && viTri <= rtbNoiDung.TextLength)
                {
                    rtbNoiDung.Select(viTri, 0);
                    rtbNoiDung.ScrollToCaret();
                }
            }
            finally
            {
                _boQuaSuKien = boQua;
                Cursor.Current = conTro;
            }
            lblGhiChuTepLon.Visible = biCat;
            if (biCat)
            {
                lblGhiChuTepLon.Text = "Tệp lớn (" + KichThuocDep(Encoding.UTF8.GetByteCount(noiDung))
                                       + "): chỉ 200 KB đầu được tô màu cú pháp để mở nhanh, phần còn lại hiển thị chữ thường.";
            }
            CapNhatTrangThaiRtb();
        }

        private void CapNhatTieuDeTep()
        {
            if (_tepDangXem == null)
            {
                lblTenTep.Text = "Chưa chọn tệp";
                lblTenTep.ForeColor = Theme.TextPrimary;
                lblThongTinTep.Text = "Chọn một tệp ở danh sách bên trái để xem nội dung.";
                return;
            }
            lblTenTep.Text = _tepDangXem.Ten + (_coThayDoi ? "  •  chưa lưu" : "");
            lblTenTep.ForeColor = _coThayDoi ? Theme.PrimaryHover : Theme.TextPrimary;
            lblThongTinTep.Text = MoTaTep(_tepDangXem);
        }

        /// <summary>Đồng bộ hộp kiểm, thanh sửa và trạng thái chỉ đọc của ô nội dung với chế độ hiện tại.</summary>
        private void CapNhatCheDoSua()
        {
            bool laDuLieu = _tepDangXem != null && LaTepDuLieu(_tepDangXem);
            chkChoPhepSua.Visible = laDuLieu;
            chkChoPhepSua.Enabled = laDuLieu && _duocSua;
            toolTip.SetToolTip(chkChoPhepSua, _duocSua
                ? "Sửa trực tiếp tệp dữ liệu; chỉ ghi khi nội dung hợp lệ theo lược đồ XSD"
                : "Tài khoản của bạn chỉ có quyền xem công cụ XML");
            DatChonKhongSuKien(_dangSua);
            pnlThanhSua.Visible = _dangSua;
            rtbNoiDung.ReadOnly = !_dangSua;
            Color nen = _dangSua ? Theme.Surface : Theme.SurfaceAlt;
            if (rtbNoiDung.BackColor != nen) rtbNoiDung.BackColor = nen;
            CapNhatTrangThaiRtb();
        }

        private void DatChonKhongSuKien(bool chon)
        {
            if (chkChoPhepSua.Checked == chon) return;
            bool boQua = _boQuaSuKien;
            _boQuaSuKien = true;
            chkChoPhepSua.Checked = chon;
            _boQuaSuKien = boQua;
        }

        private void chkChoPhepSua_CheckedChanged(object sender, EventArgs e)
        {
            if (_boQuaSuKien) return;
            if (chkChoPhepSua.Checked) BatDauSua();
            else if (!ThoatSua(true)) DatChonKhongSuKien(true);
        }

        private void BatDauSua()
        {
            if (_tepDangXem == null || !LaTepDuLieu(_tepDangXem) || !_duocSua)
            {
                CapNhatCheDoSua();
                return;
            }
            _dangSua = true;
            _coThayDoi = false;
            pnlLoiSua.Visible = false;
            CapNhatCheDoSua();
            CapNhatTieuDeTep();
            rtbNoiDung.Focus();
        }

        /// <summary>Thoát chế độ sửa (hỏi trước nếu còn thay đổi); trả về false nếu người dùng muốn tiếp tục sửa.</summary>
        private bool ThoatSua(bool hoi)
        {
            if (!_dangSua) return true;
            if (hoi && _coThayDoi && !ThongBao.XacNhan("Bỏ các thay đổi chưa lưu trong " + TenTepDangXem() + "?",
                    "Hủy sửa", "Bỏ thay đổi", true))
                return false;
            bool napLai = _coThayDoi;
            _dangSua = false;
            _coThayDoi = false;
            pnlLoiSua.Visible = false;
            if (napLai) NapNoiDung(_noiDungGoc, true);
            CapNhatCheDoSua();
            CapNhatTieuDeTep();
            return true;
        }

        private void btnHuySua_Click(object sender, EventArgs e)
        {
            ThoatSua(true);
        }

        private void btnDinhDangLai_Click(object sender, EventArgs e)
        {
            if (!_dangSua) return;
            string ketQua;
            try
            {
                ketQua = _bus.DinhDangLai(rtbNoiDung.Text) ?? "";
            }
            catch (BusinessException ex)
            {
                int dong, cot;
                TachViTri(ex.Message, out dong, out cot);
                HienLoiSua(new List<UcCongCuXml_DongLoi>
                {
                    new UcCongCuXml_DongLoi { Tep = TenTepDangXem(), Loai = "XML", Dong = dong, Cot = cot, MucDo = "Lỗi", NoiDung = ex.Message }
                }, "Không định dạng lại được: nội dung sai cú pháp XML. Nhấp đúp dòng lỗi để tới vị trí.");
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            if (ChuanXuongDong(ketQua) == ChuanXuongDong(rtbNoiDung.Text))
            {
                ThongBao.ThongTin("Nội dung đã được định dạng chuẩn.");
                return;
            }
            NapNoiDung(ketQua, true);
            _coThayDoi = true;
            pnlLoiSua.Visible = false;
            CapNhatTieuDeTep();
            ThongBao.ThongTin("Đã định dạng lại — nhấn Kiểm tra & Lưu để ghi tệp.");
        }

        private void btnKiemTraLuu_Click(object sender, EventArgs e)
        {
            KiemTraVaLuu();
        }

        /// <summary>Kiểm tra nội dung đang sửa theo XSD; hợp lệ thì ghi tệp, ngược lại liệt kê lỗi kèm dòng/cột.</summary>
        private void KiemTraVaLuu()
        {
            if (!_dangSua || _tepDangXem == null) return;
            string ten = _tepDangXem.Ten;
            string noiDung = ChuanXuongDong(rtbNoiDung.Text);
            List<LoiXml> loi;
            Cursor conTro = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                loi = _bus.KiemTraXsdNoiDung(ten, noiDung) ?? new List<LoiXml>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            finally
            {
                Cursor.Current = conTro;
            }
            if (loi.Count > 0)
            {
                HienLoiSua(ChuyenDongLoi(ten, "XSD", loi), string.Format(DinhDang.VanHoa,
                    "Chưa lưu: nội dung có {0} lỗi theo lược đồ XSD. Nhấp đúp một dòng để tới vị trí lỗi.", loi.Count));
                return;
            }

            try
            {
                _bus.LuuNoiDung(ten, noiDung);
            }
            catch (XmlValidationException ex)
            {
                List<UcCongCuXml_DongLoi> ds = new List<UcCongCuXml_DongLoi>();
                foreach (string s in ex.DanhSachLoi ?? new List<string>())
                {
                    int dong, cot;
                    TachViTri(s, out dong, out cot);
                    ds.Add(new UcCongCuXml_DongLoi { Tep = ten, Loai = "XSD", Dong = dong, Cot = cot, MucDo = "Lỗi", NoiDung = s });
                }
                if (ds.Count == 0) ds.Add(new UcCongCuXml_DongLoi { Tep = ten, Loai = "XSD", MucDo = "Lỗi", NoiDung = ex.Message });
                HienLoiSua(ds, "Chưa lưu: dữ liệu không hợp lệ (" + ds.Count + " lỗi).");
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }

            _noiDungGoc = noiDung;
            _coThayDoi = false;
            ThoatSua(false);
            NapDanhSachTep(_tepDangXem.DuongDan);
            ThongBao.ThanhCong("Đã lưu " + ten + " — nội dung hợp lệ theo lược đồ XSD.");
        }

        private void HienLoiSua(List<UcCongCuXml_DongLoi> ds, string tieuDe)
        {
            lblLoiSua.Text = tieuDe;
            dgvLoiSua.DataSource = null;
            dgvLoiSua.DataSource = ds;
            pnlLoiSua.Visible = true;
            UcCongCuXml_DongLoi dau = ds.FirstOrDefault(d => d.Dong > 0);
            if (dau != null) DiToiViTri(dau.Dong, dau.Cot);
        }

        private void dgvLoiSua_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            UcCongCuXml_DongLoi d = dgvLoiSua.Rows[e.RowIndex].DataBoundItem as UcCongCuXml_DongLoi;
            if (d != null) DiToiViTri(d.Dong, d.Cot);
        }

        /// <summary>
        /// Cuộn tới dòng/cột (đếm từ 1). Khi đang sửa chỉ đặt con trỏ (gõ tiếp không ghi đè cả dòng);
        /// khi chỉ đọc thì bôi đen cả dòng cho dễ thấy.
        /// </summary>
        private void DiToiViTri(int dong, int cot)
        {
            if (dong <= 0) return;
            int dau = rtbNoiDung.GetFirstCharIndexFromLine(dong - 1);
            if (dau < 0) return;
            int sau = rtbNoiDung.GetFirstCharIndexFromLine(dong);
            int cuoi = sau > dau ? sau - 1 : rtbNoiDung.TextLength;
            int viTri = dau + Math.Max(0, Math.Min(Math.Max(cot, 1) - 1, cuoi - dau));

            // Cuộn xuống cuối rồi quay lại để dòng lỗi nằm gần đầu vùng nhìn (cách vài dòng).
            int neo = rtbNoiDung.GetFirstCharIndexFromLine(Math.Max(0, dong - 4));
            rtbNoiDung.Select(rtbNoiDung.TextLength, 0);
            rtbNoiDung.ScrollToCaret();
            rtbNoiDung.Select(Math.Max(0, neo), 0);
            rtbNoiDung.ScrollToCaret();
            if (_dangSua) rtbNoiDung.Select(viTri, 0);
            else rtbNoiDung.Select(dau, Math.Max(0, cuoi - dau));
            rtbNoiDung.Focus();
            CapNhatTrangThaiRtb();
        }

        private void rtbNoiDung_TextChanged(object sender, EventArgs e)
        {
            if (_boQuaSuKien || !_dangSua || _coThayDoi) return;
            _coThayDoi = true;
            CapNhatTieuDeTep();
        }

        private void rtbNoiDung_SelectionChanged(object sender, EventArgs e)
        {
            if (!_boQuaSuKien) CapNhatTrangThaiRtb();
        }

        private void rtbNoiDung_KeyDown(object sender, KeyEventArgs e)
        {
            if (!rtbNoiDung.ReadOnly || e.Control || e.Alt || _daNhacChiDoc || !LaPhimNhap(e.KeyCode)) return;
            _daNhacChiDoc = true;
            bool suaDuoc = _tepDangXem != null && LaTepDuLieu(_tepDangXem) && _duocSua;
            ThongBao.ThongTin(suaDuoc
                ? "Tệp đang ở chế độ chỉ đọc — bật \"Cho phép sửa\" để chỉnh sửa."
                : "Tệp này chỉ để xem — chỉ tệp dữ liệu mới sửa được trong công cụ XML.");
        }

        private void CapNhatTrangThaiRtb()
        {
            int viTri = rtbNoiDung.SelectionStart;
            int dong = rtbNoiDung.GetLineFromCharIndex(viTri);
            int cot = viTri - rtbNoiDung.GetFirstCharIndexFromLine(dong);
            int tongDong = rtbNoiDung.TextLength == 0 ? 0 : rtbNoiDung.GetLineFromCharIndex(rtbNoiDung.TextLength) + 1;
            lblTrangThaiRtb.Text = string.Format(DinhDang.VanHoa, "Dòng {0:#,##0}, cột {1:#,##0}   ·   {2:#,##0} dòng   ·   {3}",
                dong + 1, Math.Max(0, cot) + 1, tongDong, _dangSua ? "Đang sửa" : "Chỉ đọc");
        }

        #endregion

        #region Trang "Truy vấn XPath"

        private void NapDanhSachChon()
        {
            List<ThongTinFileXml> duLieu = _dsTep.Where(LaTepDuLieu).ToList();
            List<ThongTinFileXml> xslt = _dsTep.Where(t => t.Loai == LoaiXslt && !LaXsltDungChung(t)).ToList();
            bool boQua = _boQuaSuKien;
            _boQuaSuKien = true;
            try
            {
                NapCombo(cboXpTep, duLieu, TepMacDinh);
                NapCombo(cboKtTep, duLieu, TepMacDinh);
                NapCombo(cboXsXml, duLieu, TepMacDinh);
                NapCombo(cboXsXsl, xslt, XsltMacDinh);
                if (!_daGhepXslt && cboXsXsl.SelectedItem != null)
                {
                    _daGhepXslt = true;
                    ChonTheoTen(cboXsXml, GoiYTepNguon(((ThongTinFileXml)cboXsXsl.SelectedItem).Ten));
                }
            }
            finally
            {
                _boQuaSuKien = boQua;
            }
            if (!_daNapMau)
            {
                _daNapMau = true;
                NapCauMau();
            }
        }

        private void NapCauMau()
        {
            List<CauXPathMau> ds;
            try
            {
                ds = _bus.LayCauXPathMau() ?? new List<CauXPathMau>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                ds = new List<CauXPathMau>();
            }
            bool boQua = _boQuaSuKien;
            _boQuaSuKien = true;
            try
            {
                cboXpMau.BeginUpdate();
                cboXpMau.Items.Clear();
                cboXpMau.Items.Add(new UcCongCuXml_MucMau(null, ds.Count > 0
                    ? "Chọn một trong " + ds.Count + " câu truy vấn mẫu"
                    : "Chưa có câu truy vấn mẫu"));
                foreach (CauXPathMau m in ds) cboXpMau.Items.Add(new UcCongCuXml_MucMau(m, m.MoTa + "  (" + m.TenFile + ")"));
                cboXpMau.EndUpdate();
                cboXpMau.SelectedIndex = 0;
            }
            finally
            {
                _boQuaSuKien = boQua;
            }
        }

        private void cboXpMau_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_boQuaSuKien) return;
            UcCongCuXml_MucMau muc = cboXpMau.SelectedItem as UcCongCuXml_MucMau;
            if (muc == null || muc.Mau == null) return;
            ChonTheoTen(cboXpTep, muc.Mau.TenFile);
            txtXpBieuThuc.Text = muc.Mau.BieuThuc ?? "";
            txtXpBieuThuc.SelectionStart = txtXpBieuThuc.TextLength;
            khungXpBieuThuc.CoLoi = false;
            lblXpLoi.Visible = false;
        }

        private void txtXpBieuThuc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && e.Control)
            {
                e.SuppressKeyPress = true;
                ThucThiXPath();
            }
        }

        private void btnXpThucThi_Click(object sender, EventArgs e)
        {
            ThucThiXPath();
        }

        private void ThucThiXPath()
        {
            ThongTinFileXml tep = cboXpTep.SelectedItem as ThongTinFileXml;
            string bieuThuc = (txtXpBieuThuc.Text ?? "").Trim();
            if (tep == null)
            {
                HienLoiXPath("Vui lòng chọn tệp dữ liệu cần truy vấn.");
                return;
            }
            if (bieuThuc.Length == 0)
            {
                khungXpBieuThuc.CoLoi = true;
                HienLoiXPath("Vui lòng nhập biểu thức XPath, hoặc chọn một câu truy vấn mẫu.");
                txtXpBieuThuc.Focus();
                return;
            }
            KetQuaXPath kq;
            Cursor conTro = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                kq = _bus.ThucThiXPath(tep.Ten, bieuThuc);
            }
            catch (BusinessException ex)
            {
                khungXpBieuThuc.CoLoi = true;
                HienLoiXPath(LamDepLoiXPath(ex.Message));
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            finally
            {
                Cursor.Current = conTro;
            }
            if (kq == null) return;
            HienKetQuaXPath(kq);
        }

        private void HienLoiXPath(string thongDiep)
        {
            lblXpLoi.Text = thongDiep;
            lblXpLoi.Visible = true;
            badgeXpKieu.Visible = false;
            lblXpKetQua.Text = "Kết quả: biểu thức chưa thực thi được";
            pnlXpGiaTriDon.Visible = false;
            pnlXpXmlNgoai.Visible = false;
            dgvXp.Visible = true;
            dgvXp.DataSource = null;
            GridHelper.TrangThaiRong(dgvXp, "Chưa có kết quả — sửa biểu thức rồi thực thi lại");
        }

        private void HienKetQuaXPath(KetQuaXPath kq)
        {
            lblXpLoi.Visible = false;
            khungXpBieuThuc.CoLoi = false;
            string thoiGian = ThoiGianDep(kq.ThoiGianMs);
            Theme.ChipColors mau = MauKieuKetQua(kq.KieuKetQua);
            badgeXpKieu.Text = kq.KieuKetQua ?? "";
            badgeXpKieu.MauNen = mau.Nen;
            badgeXpKieu.MauChu = mau.Chu;
            badgeXpKieu.Visible = !string.IsNullOrEmpty(kq.KieuKetQua);
            if (kq.LaGiaTriDon)
            {
                dgvXp.DataSource = null;
                dgvXp.Visible = false;
                pnlXpXmlNgoai.Visible = false;
                string giaTri = DinhDangGiaTriDon(kq);
                lblXpGiaTriDon.Font = giaTri.Length <= 40 ? Theme.FontKpi : Theme.FontHeader;
                lblXpGiaTriDon.Text = giaTri;
                string goc = kq.GiaTriDon ?? "";
                lblXpKieuGiaTri.Text = "Giá trị đơn · kiểu " + (kq.KieuKetQua ?? "").ToLower(DinhDang.VanHoa)
                                       + (goc.Length > 0 && goc != giaTri && goc.Length <= 40 ? " · giá trị gốc " + goc : "");
                pnlXpGiaTriDon.Visible = true;
                lblXpKetQua.Text = "Kết quả: 1 giá trị · " + thoiGian;
                return;
            }
            List<DongKetQuaXPath> ds = kq.CacNut ?? new List<DongKetQuaXPath>();
            pnlXpGiaTriDon.Visible = false;
            GridHelper.TrangThaiRong(dgvXp, "Không có nút nào khớp với biểu thức");
            dgvXp.DataSource = null;
            dgvXp.DataSource = ds;
            dgvXp.Visible = true;
            pnlXpXmlNgoai.Visible = ds.Count > 0;
            lblXpKetQua.Text = string.Format(DinhDang.VanHoa, "Kết quả: {0:#,##0} nút · {1}", ds.Count, thoiGian);
            if (ds.Count > 0 && dgvXp.Rows.Count > 0)
            {
                dgvXp.CurrentCell = dgvXp.Rows[0].Cells[0];
                dgvXp.Rows[0].Selected = true;
            }
            HienXmlNgoai();
        }

        private void dgvXp_SelectionChanged(object sender, EventArgs e)
        {
            HienXmlNgoai();
        }

        private void HienXmlNgoai()
        {
            DongKetQuaXPath d = dgvXp.CurrentRow != null ? dgvXp.CurrentRow.DataBoundItem as DongKetQuaXPath : null;
            if (d == null)
            {
                rtbXpXmlNgoai.Clear();
                lblXpXmlNgoai.Text = "XML của nút đang chọn";
                return;
            }
            string xml = !string.IsNullOrEmpty(d.XmlNgoai) ? d.XmlNgoai : (d.GiaTri ?? "");
            if (xml.Length > GioiHanXmlNgoai)
            {
                xml = xml.Substring(0, GioiHanXmlNgoai) + "\n<!-- Đã rút gọn: chỉ hiện "
                      + GioiHanXmlNgoai.ToString("#,##0", DinhDang.VanHoa) + " ký tự đầu -->";
            }
            UcCongCuXml_ToMauXml.HienThi(rtbXpXmlNgoai, xml, 0, 9.5f);
            lblXpXmlNgoai.Text = "XML của nút #" + d.STT + " · " + (d.Ten ?? "") + " (" + (d.LoaiNut ?? "").ToLower(DinhDang.VanHoa) + ")";
        }

        private void dgvXp_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colXpGiaTri.Index) return;
            string s = e.Value as string;
            if (string.IsNullOrEmpty(s)) return;
            string gon = MotDong(s, 400);
            if (!ReferenceEquals(gon, s))
            {
                e.Value = gon;
                e.FormattingApplied = true;
            }
        }

        #endregion

        #region Trang "Kiểm tra hợp lệ"

        private void btnKtXsd_Click(object sender, EventArgs e)
        {
            KiemTraMotTep(true);
        }

        private void btnKtDtd_Click(object sender, EventArgs e)
        {
            KiemTraMotTep(false);
        }

        private void btnKtTatCa_Click(object sender, EventArgs e)
        {
            KiemTraTatCa();
        }

        private void KiemTraMotTep(bool xsd)
        {
            ThongTinFileXml tep = cboKtTep.SelectedItem as ThongTinFileXml;
            if (tep == null)
            {
                ThongBao.CanhBao("Vui lòng chọn tệp dữ liệu cần kiểm tra.");
                return;
            }
            string loai = xsd ? "XSD" : "DTD";
            Stopwatch dongHo = Stopwatch.StartNew();
            List<LoiXml> loi;
            Cursor conTro = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                loi = (xsd ? _bus.KiemTraXsd(tep.Ten) : _bus.KiemTraDtd(tep.Ten)) ?? new List<LoiXml>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            finally
            {
                Cursor.Current = conTro;
            }
            dongHo.Stop();
            List<UcCongCuXml_DongLoi> ds = ChuyenDongLoi(tep.Ten, loai, loi);
            XoaNhanKetQua();
            ThemNhanKetQua(ds.Count == 0 ? tep.Ten + " hợp lệ theo " + loai : tep.Ten + " · " + ds.Count + " lỗi " + loai, ds.Count == 0);
            lblKtTomTat.Text = string.Format(DinhDang.VanHoa, "Kiểm tra {0} theo {1} trong {2}: {3}", tep.Ten, loai,
                ThoiGianDep(dongHo.Elapsed.TotalMilliseconds), ds.Count == 0 ? "không có lỗi." : ds.Count + " lỗi.");
            lblKtTomTat.ForeColor = ds.Count == 0 ? Theme.ChipThanhCong.Chu : Theme.Danger;
            HienLuoiKiemTra(ds);
        }

        private void KiemTraTatCa()
        {
            List<ThongTinFileXml> duLieu = _dsTep.Where(LaTepDuLieu).ToList();
            if (duLieu.Count == 0) return;
            Stopwatch dongHo = Stopwatch.StartNew();
            List<UcCongCuXml_DongLoi> tatCa = new List<UcCongCuXml_DongLoi>();
            int soHopLe = 0;
            Cursor conTro = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            XoaNhanKetQua();
            flpKtKetQua.SuspendLayout();
            try
            {
                foreach (ThongTinFileXml tep in duLieu)
                {
                    int soLoi = 0;
                    foreach (bool xsd in new[] { true, false })
                    {
                        string loai = xsd ? "XSD" : "DTD";
                        try
                        {
                            List<UcCongCuXml_DongLoi> ds = ChuyenDongLoi(tep.Ten, loai,
                                (xsd ? _bus.KiemTraXsd(tep.Ten) : _bus.KiemTraDtd(tep.Ten)) ?? new List<LoiXml>());
                            soLoi += ds.Count;
                            tatCa.AddRange(ds);
                        }
                        catch (Exception ex)
                        {
                            soLoi++;
                            tatCa.Add(new UcCongCuXml_DongLoi { Tep = tep.Ten, Loai = loai, MucDo = "Lỗi", NoiDung = ex.Message });
                        }
                    }
                    if (soLoi == 0) soHopLe++;
                    ThemNhanKetQua(soLoi == 0 ? tep.Ten : tep.Ten + " · " + soLoi + " lỗi", soLoi == 0);
                }
            }
            finally
            {
                flpKtKetQua.ResumeLayout();
                Cursor.Current = conTro;
            }
            dongHo.Stop();
            lblKtTomTat.Text = string.Format(DinhDang.VanHoa,
                "Đã kiểm tra {0} tệp dữ liệu theo XSD và DTD trong {1}: {2} tệp hợp lệ, {3} tệp có lỗi.",
                duLieu.Count, ThoiGianDep(dongHo.Elapsed.TotalMilliseconds), soHopLe, duLieu.Count - soHopLe);
            lblKtTomTat.ForeColor = tatCa.Count == 0 ? Theme.ChipThanhCong.Chu : Theme.Danger;
            HienLuoiKiemTra(tatCa);
        }

        private void HienLuoiKiemTra(List<UcCongCuXml_DongLoi> ds)
        {
            GridHelper.TrangThaiRong(dgvKtLoi, "Không có lỗi nào — các tệp đã kiểm tra đều hợp lệ");
            dgvKtLoi.DataSource = null;
            dgvKtLoi.DataSource = ds;
        }

        private void ThemNhanKetQua(string chu, bool hopLe)
        {
            UcCongCuXml_NhanKetQua nhan = new UcCongCuXml_NhanKetQua();
            nhan.BieuTuong = hopLe ? Theme.Icon.Dung : Theme.Icon.Huy;
            nhan.MauNen = hopLe ? Theme.SuccessSoft : Theme.DangerSoft;
            nhan.MauChu = hopLe ? Theme.ChipThanhCong.Chu : Theme.ChipNguy.Chu;
            nhan.Text = chu;
            flpKtKetQua.Controls.Add(nhan);
            _nhanKetQua.Add(nhan);
        }

        private void XoaNhanKetQua()
        {
            foreach (UcCongCuXml_NhanKetQua nhan in _nhanKetQua)
            {
                flpKtKetQua.Controls.Remove(nhan);
                nhan.Dispose();
            }
            _nhanKetQua.Clear();
        }

        private void dgvKtLoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            UcCongCuXml_DongLoi d = dgvKtLoi.Rows[e.RowIndex].DataBoundItem as UcCongCuXml_DongLoi;
            if (d == null) return;
            TreeNode nut = TimNutDuLieu(d.Tep);
            if (nut == null) return;
            if (tvTep.SelectedNode != nut)
            {
                tvTep.SelectedNode = nut;
                if (tvTep.SelectedNode != nut) return; // người dùng giữ lại thay đổi chưa lưu
            }
            tabChinh.ChiSoChon = 0;
            ChonTrang(0);
            DiToiViTri(d.Dong, d.Cot);
        }

        #endregion

        #region Trang "Biến đổi XSLT"

        private void cboXsXsl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_boQuaSuKien) return;
            ThongTinFileXml xsl = cboXsXsl.SelectedItem as ThongTinFileXml;
            if (xsl == null) return;
            ChonTheoTen(cboXsXml, GoiYTepNguon(xsl.Ten));
        }

        private void btnXsBienDoi_Click(object sender, EventArgs e)
        {
            ThongTinFileXml xml = cboXsXml.SelectedItem as ThongTinFileXml;
            ThongTinFileXml xsl = cboXsXsl.SelectedItem as ThongTinFileXml;
            if (xml == null || xsl == null)
            {
                ThongBao.CanhBao("Vui lòng chọn tệp XML nguồn và biểu định kiểu XSLT.");
                return;
            }
            string duongDan;
            Stopwatch dongHo = Stopwatch.StartNew();
            Cursor conTro = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                duongDan = new BaoCaoBUS().BienDoiXslt(xml.DuongDan, xsl.DuongDan);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            finally
            {
                Cursor.Current = conTro;
            }
            dongHo.Stop();
            if (string.IsNullOrEmpty(duongDan) || !File.Exists(duongDan))
            {
                ThongBao.CanhBao("Biến đổi không tạo ra tệp kết quả.");
                return;
            }
            _ketQuaXslt = duongDan;
            string duoi = (Path.GetExtension(duongDan) ?? "").ToLowerInvariant();
            bool laHtml = duoi == ".html" || duoi == ".htm";
            lblXsTrangThai.Text = string.Format(DinhDang.VanHoa, "{0} + {1} → {2} · {3} · {4}", xml.Ten, xsl.Ten,
                Path.GetFileName(duongDan), KichThuocDep(new FileInfo(duongDan).Length), ThoiGianDep(dongHo.Elapsed.TotalMilliseconds));
            btnXsMoCuaSo.Enabled = laHtml;
            if (laHtml)
            {
                wbXsXem.Navigate(new Uri(duongDan));
                pnlXsThongDiep.Visible = false;
                return;
            }
            HienThongDiepXslt(Theme.Icon.Xuat, Theme.Success, "Kết quả là bảng tính Excel (SpreadsheetML 2003)",
                "Trình xem nhúng không hiển thị được định dạng này. Mở tệp bằng Microsoft Excel để xem các trang tính, công thức và định dạng.",
                "Tệp kết quả: " + duongDan, true);
        }

        private void HienThongDiepXslt(string glyph, Color mauGlyph, string tieuDe, string moTa, string duongDan, bool coNut)
        {
            lblXsTdBieuTuong.Text = glyph;
            lblXsTdBieuTuong.ForeColor = mauGlyph;
            lblXsTdTieuDe.Text = tieuDe;
            lblXsTdMoTa.Text = moTa;
            lblXsTdDuongDan.Text = duongDan ?? "";
            flpXsTdNut.Visible = coNut;
            pnlXsThongDiep.Visible = true;
            pnlXsThongDiep.BringToFront();
        }

        private void wbXsXem_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_ketQuaXslt) && btnXsMoCuaSo.Enabled) pnlXsThongDiep.Visible = false;
        }

        private void btnXsMoCuaSo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_ketQuaXslt) || !File.Exists(_ketQuaXslt)) return;
            ThongTinFileXml xsl = cboXsXsl.SelectedItem as ThongTinFileXml;
            try
            {
                using (FrmXemBaoCao f = new FrmXemBaoCao("Kết quả XSLT — " + (xsl != null ? xsl.Ten : Path.GetFileName(_ketQuaXslt)), _ketQuaXslt))
                {
                    f.ShowDialog(FindForm());
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXsMoExcel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_ketQuaXslt) || !File.Exists(_ketQuaXslt)) return;
            string doiSo = "\"" + _ketQuaXslt + "\"";
            try
            {
                Process p = Process.Start("excel.exe", doiSo);
                if (p != null) p.Dispose();
                return;
            }
            catch (Win32Exception)
            {
                // Không tìm thấy excel.exe: thử ứng dụng mặc định của tệp .xml (đọc chỉ thị mso-application).
            }
            try
            {
                Process p = Process.Start(_ketQuaXslt);
                if (p != null) p.Dispose();
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Không mở được tệp bằng Excel. Máy có thể chưa cài Microsoft Excel.\nTệp đã lưu tại: " + _ketQuaXslt
                             + "\n(" + ex.Message + ")");
            }
        }

        private void btnXsMoThuMuc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_ketQuaXslt)) return;
            try
            {
                Process p = Process.Start("explorer.exe", "/select,\"" + _ketQuaXslt + "\"");
                if (p != null) p.Dispose();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        #endregion

        #region Chuyển trang và tiện ích

        private void tabChinh_ChiSoChonThayDoi(object sender, EventArgs e)
        {
            ChonTrang(tabChinh.ChiSoChon);
        }

        private void ChonTrang(int chiSo)
        {
            Panel[] trang = { pnlNoiDung, pnlXPath, pnlKiemTra, pnlXslt };
            if (chiSo < 0 || chiSo >= trang.Length) chiSo = 0;
            cardChinh.SuspendLayout();
            trang[chiSo].Visible = true;
            for (int i = 0; i < trang.Length; i++)
            {
                if (i != chiSo) trang[i].Visible = false;
            }
            cardChinh.ResumeLayout(true);
        }

        /// <summary>Khi người dùng chọn tệp trên cây: đồng bộ các ô chọn tệp, hoặc mở trang Nội dung nếu trang hiện tại không dùng tệp đó.</summary>
        private void DongBoTheoTep(ThongTinFileXml tt)
        {
            bool laDuLieu = LaTepDuLieu(tt);
            bool boQua = _boQuaSuKien;
            _boQuaSuKien = true;
            try
            {
                if (laDuLieu)
                {
                    ChonTheoTen(cboXpTep, tt.Ten);
                    ChonTheoTen(cboKtTep, tt.Ten);
                }
            }
            finally
            {
                _boQuaSuKien = boQua;
            }
            int trangHienTai = tabChinh.ChiSoChon;
            if (trangHienTai == 3)
            {
                if (tt.Loai == LoaiXslt && ChonTheoTen(cboXsXsl, tt.Ten)) return;
                if (laDuLieu && ChonTheoTen(cboXsXml, tt.Ten)) return;
            }
            else if ((trangHienTai == 1 || trangHienTai == 2) && laDuLieu) return;
            if (trangHienTai != 0)
            {
                tabChinh.ChiSoChon = 0;
                ChonTrang(0);
            }
        }

        private TreeNode TimNutDuLieu(string ten)
        {
            foreach (TreeNode nhom in tvTep.Nodes)
            {
                if (nhom.Name != LoaiDuLieu) continue;
                foreach (TreeNode nut in nhom.Nodes)
                {
                    ThongTinFileXml tt = nut.Tag as ThongTinFileXml;
                    if (tt != null && CungTen(tt.Ten, ten)) return nut;
                }
            }
            return null;
        }

        private static void NapCombo(ComboBox cbo, List<ThongTinFileXml> ds, string tenMacDinh)
        {
            ThongTinFileXml cu = cbo.SelectedItem as ThongTinFileXml;
            string tenChon = cu != null ? cu.Ten : tenMacDinh;
            cbo.BeginUpdate();
            cbo.Items.Clear();
            foreach (ThongTinFileXml t in ds) cbo.Items.Add(t);
            cbo.EndUpdate();
            if (!ChonTheoTen(cbo, tenChon) && cbo.Items.Count > 0) cbo.SelectedIndex = 0;
        }

        private static bool ChonTheoTen(ComboBox cbo, string ten)
        {
            if (string.IsNullOrEmpty(ten)) return false;
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                ThongTinFileXml t = cbo.Items[i] as ThongTinFileXml;
                if (t == null || !CungTen(t.Ten, ten)) continue;
                if (cbo.SelectedIndex != i) cbo.SelectedIndex = i;
                return true;
            }
            return false;
        }

        private static List<UcCongCuXml_DongLoi> ChuyenDongLoi(string tep, string loai, IEnumerable<LoiXml> loi)
        {
            return loi.Select(l => new UcCongCuXml_DongLoi
            {
                Tep = tep,
                Loai = loai,
                Dong = l.Dong,
                Cot = l.Cot,
                MucDo = string.IsNullOrEmpty(l.MucDo) ? "Lỗi" : l.MucDo,
                NoiDung = l.NoiDung
            }).ToList();
        }

        /// <summary>Thêm gợi ý tiếng Việt cho các lỗi XPath thường gặp (thông điệp gốc của .NET thường là tiếng Anh).</summary>
        private static string LamDepLoiXPath(string thongDiep)
        {
            string s = thongDiep ?? "";
            string goiY = null;
            if (Chua(s, "invalid token") || Chua(s, "unclosed") || Chua(s, "expected"))
                goiY = "Gợi ý: kiểm tra các dấu đóng ] ) và dấu nháy ' — mỗi dấu mở phải có dấu đóng tương ứng.";
            else if (Chua(s, "node-set"))
                goiY = "Gợi ý: phần đứng trước dấu / hoặc [ phải là một tập nút, ví dụ //NhanVien[Luong > 0].";
            else if (Chua(s, "Namespace Manager") || Chua(s, "XsltContext") || Chua(s, "prefix"))
                goiY = "Gợi ý: dữ liệu không dùng tiền tố không gian tên — bỏ phần \"tiền_tố:\" khỏi tên phần tử.";
            else if (Chua(s, "function") || Chua(s, "hàm"))
                goiY = "Gợi ý: XPath 1.0 hỗ trợ count(), sum(), contains(), starts-with(), string-length(), normalize-space(), v.v.";
            return goiY == null ? s : s + "\n" + goiY;
        }

        private static string DinhDangGiaTriDon(KetQuaXPath kq)
        {
            string goc = kq.GiaTriDon ?? "";
            string kieu = kq.KieuKetQua ?? "";
            double so;
            if (kieu == "Số" && double.TryParse(goc, NumberStyles.Float, CultureInfo.InvariantCulture, out so))
            {
                if (double.IsNaN(so)) return "NaN (không phải số)";
                if (double.IsInfinity(so)) return so > 0 ? "+∞" : "−∞";
                return so.ToString(Math.Abs(so - Math.Round(so)) < 1e-9 ? "#,##0" : "#,##0.####", DinhDang.VanHoa);
            }
            if (kieu == "Logic")
            {
                if (string.Equals(goc, "true", StringComparison.OrdinalIgnoreCase)) return "Đúng (true)";
                if (string.Equals(goc, "false", StringComparison.OrdinalIgnoreCase)) return "Sai (false)";
            }
            return goc.Length == 0 ? "(chuỗi rỗng)" : goc;
        }

        private static string MoTaTep(ThongTinFileXml tt)
        {
            List<string> phan = new List<string>();
            if (!string.IsNullOrWhiteSpace(tt.MoTa)) phan.Add(tt.MoTa.Trim());
            else phan.Add(tt.Loai);
            if (tt.SoBanGhi >= 0) phan.Add(tt.SoBanGhi.ToString("#,##0", DinhDang.VanHoa) + " bản ghi");
            phan.Add(KichThuocDep(tt.KichThuoc));
            if (tt.NgaySua > DateTime.MinValue) phan.Add("sửa lúc " + tt.NgaySua.ToString("dd/MM/yyyy HH:mm", DinhDang.VanHoa));
            if (tt.HopLe.HasValue) phan.Add(tt.HopLe.Value ? "hợp lệ theo XSD" : "có lỗi theo XSD");
            return string.Join(" · ", phan);
        }

        private static string ChiTietTep(ThongTinFileXml tt)
        {
            if (LaTepDuLieu(tt))
            {
                string s = (tt.SoBanGhi >= 0 ? tt.SoBanGhi.ToString("#,##0", DinhDang.VanHoa) + " bản ghi · " : "") + KichThuocDep(tt.KichThuoc);
                return tt.HopLe == false ? s + " · lỗi XSD" : s;
            }
            return KichThuocDep(tt.KichThuoc) + " · " + tt.NgaySua.ToString("dd/MM/yyyy", DinhDang.VanHoa);
        }

        private static string GoiYTep(ThongTinFileXml tt)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(tt.Ten).Append(" — ").Append(tt.Loai);
            if (!string.IsNullOrWhiteSpace(tt.MoTa)) sb.Append('\n').Append(tt.MoTa.Trim());
            if (tt.HopLe.HasValue) sb.Append('\n').Append(tt.HopLe.Value ? "Hợp lệ theo lược đồ XSD" : "Có lỗi theo lược đồ XSD");
            sb.Append('\n').Append(tt.DuongDan);
            return sb.ToString();
        }

        private static string TenNhom(string loai)
        {
            switch (loai)
            {
                case LoaiDuLieu: return "Dữ liệu XML";
                case LoaiXsd: return "Lược đồ XSD";
                case LoaiDtd: return "Định nghĩa DTD";
                case LoaiXslt: return "Biểu định kiểu XSLT";
                default: return loai;
            }
        }

        /// <summary>Tệp XML nguồn phù hợp với biểu định kiểu (đoán theo tên tệp XSLT).</summary>
        private static string GoiYTepNguon(string tenXslt)
        {
            string s = tenXslt ?? "";
            if (Chua(s, "ChamCong")) return "ChamCong.xml";
            if (Chua(s, "Luong")) return "Luong.xml";
            if (Chua(s, "PhanCa")) return "PhanCa.xml";
            if (Chua(s, "NhanVien")) return "NhanVien.xml";
            if (Chua(s, "BoPhan")) return "BoPhan.xml";
            if (Chua(s, "CaLam")) return "CaLam.xml";
            return null;
        }

        private static bool LaXsltDungChung(ThongTinFileXml t)
        {
            return t.Ten != null && t.Ten.StartsWith("KieuChung", StringComparison.OrdinalIgnoreCase);
        }

        private static bool LaTepDuLieu(ThongTinFileXml t)
        {
            return t != null && t.Loai == LoaiDuLieu;
        }

        private static bool CungTen(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        private static bool Chua(string s, string tu)
        {
            return s != null && s.IndexOf(tu, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool LaPhimNhap(Keys k)
        {
            return (k >= Keys.A && k <= Keys.Z) || (k >= Keys.D0 && k <= Keys.D9) || (k >= Keys.NumPad0 && k <= Keys.NumPad9)
                   || k == Keys.Space || k == Keys.Back || k == Keys.Delete || k == Keys.Enter || k == Keys.OemPeriod;
        }

        private static void TachViTri(string thongDiep, out int dong, out int cot)
        {
            dong = 0;
            cot = 0;
            Match m = MauViTri.Match(thongDiep ?? "");
            if (!m.Success) return;
            int.TryParse(m.Groups[1].Value, out dong);
            int.TryParse(m.Groups[2].Value, out cot);
        }

        private static string ChuanXuongDong(string s)
        {
            return (s ?? "").Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n");
        }

        /// <summary>Gộp khoảng trắng/xuống dòng thành một dấu cách và cắt bớt chuỗi quá dài (hiển thị trong ô lưới).</summary>
        private static string MotDong(string s, int toiDa)
        {
            bool canDoi = s.Length > toiDa || s.IndexOf('\n') >= 0 || s.IndexOf('\r') >= 0 || s.IndexOf('\t') >= 0
                          || s.IndexOf("  ", StringComparison.Ordinal) >= 0;
            if (!canDoi) return s;
            string gon = Regex.Replace(s.Length > toiDa * 4 ? s.Substring(0, toiDa * 4) : s, @"\s+", " ").Trim();
            return gon.Length > toiDa ? gon.Substring(0, toiDa) : gon;
        }

        private static string KichThuocDep(long soByte)
        {
            if (soByte < 1024) return soByte.ToString("#,##0", DinhDang.VanHoa) + " B";
            double kb = soByte / 1024d;
            if (kb < 1024) return kb.ToString(kb < 100 ? "#,##0.0" : "#,##0", DinhDang.VanHoa) + " KB";
            return (kb / 1024d).ToString("#,##0.00", DinhDang.VanHoa) + " MB";
        }

        private static string ThoiGianDep(double ms)
        {
            if (ms < 1000) return ms.ToString(ms < 10 ? "#,##0.0#" : "#,##0", DinhDang.VanHoa) + " ms";
            return (ms / 1000d).ToString("#,##0.00", DinhDang.VanHoa) + " giây";
        }

        private static Theme.ChipColors MauMucDo(object giaTri)
        {
            string s = Convert.ToString(giaTri, CultureInfo.InvariantCulture) ?? "";
            return Chua(s, "cảnh") || Chua(s, "warn") ? Theme.ChipCanhBao : Theme.ChipNguy;
        }

        private static Theme.ChipColors MauLoaiKiemTra(object giaTri)
        {
            string s = Convert.ToString(giaTri, CultureInfo.InvariantCulture) ?? "";
            return s == "DTD" ? Theme.ChipTim : s == "XML" ? Theme.ChipCam : Theme.ChipThongTin;
        }

        private static Theme.ChipColors MauLoaiNut(object giaTri)
        {
            string s = Convert.ToString(giaTri, CultureInfo.InvariantCulture) ?? "";
            if (Chua(s, "thuộc tính") || Chua(s, "attribute")) return Theme.ChipTim;
            if (Chua(s, "phần tử") || Chua(s, "element")) return Theme.ChipThongTin;
            if (Chua(s, "văn bản") || Chua(s, "text")) return Theme.ChipXam;
            return Theme.ChipCam;
        }

        private static Theme.ChipColors MauKieuKetQua(string kieu)
        {
            switch (kieu)
            {
                case "Số": return Theme.ChipThongTin;
                case "Chuỗi": return Theme.ChipCam;
                case "Logic": return Theme.ChipTim;
                default: return Theme.ChipThanhCong;
            }
        }

        private string TenTepDangXem()
        {
            return _tepDangXem != null ? _tepDangXem.Ten : "Tệp";
        }

        private int S(int px)
        {
            return Theme.Scale(tvTep, px);
        }

        #endregion

        /// <summary>Khung "XML của nút chọn" chiếm khoảng một phần ba vùng kết quả XPath (giới hạn trên/dưới).</summary>
        private void pnlXpKetQua_SizeChanged(object sender, EventArgs e)
        {
            int h = pnlXpKetQua.ClientSize.Height;
            if (h <= 0) return;
            int cao = Math.Max(Theme.Scale(this, 96), Math.Min(Theme.Scale(this, 240), h * 36 / 100));
            if (pnlXpXmlNgoai.Height != cao) pnlXpXmlNgoai.Height = cao;
        }

        /// <summary>Giữ khối thông điệp của tab XSLT ở khoảng giữa theo chiều dọc khi khung xem trước đổi kích thước.</summary>
        private void pnlXsKhungWeb_SizeChanged(object sender, EventArgs e)
        {
            int noiDung = 0;
            foreach (Control c in pnlXsThongDiep.Controls)
                if (c.Visible && c.Dock == DockStyle.Top) noiDung += c.Height + c.Margin.Vertical;
            int tren = Math.Max(Theme.Scale(this, 28), (pnlXsThongDiep.ClientSize.Height - noiDung) / 2 - Theme.Scale(this, 24));
            Padding p = pnlXsThongDiep.Padding;
            if (p.Top != tren) pnlXsThongDiep.Padding = new Padding(p.Left, tren, p.Right, p.Bottom);
        }
    }
}
