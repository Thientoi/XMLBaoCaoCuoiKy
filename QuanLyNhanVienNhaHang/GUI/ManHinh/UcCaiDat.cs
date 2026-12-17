using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Cài đặt hệ thống (chỉ Quản trị) gồm bốn thẻ — thông tin nhà hàng và quy định chấm công/lương,
    /// danh sách ngày lễ, tài khoản người dùng kèm ma trận phân quyền, sao lưu/phục hồi và kiểm tra toàn vẹn dữ liệu.
    /// </summary>
    public partial class UcCaiDat : UcBase
    {
        private const int TheNhaHang = 0;
        private const int TheNgayLe = 1;
        private const int TheTaiKhoan = 2;
        private const int TheSaoLuu = 3;
        private const string LoaiDuLieuXml = "Dữ liệu XML";
        private const string KyHieuDayDu = "✓";
        private const string KyHieuXem = "Xem";
        private const string KyHieuKhong = "—";

        /// <summary>Thứ tự chức năng trên các cột của ma trận phân quyền (khớp cột colPq...).</summary>
        private static readonly string[] ChucNangMaTran =
        {
            ChucNang.TongQuan, ChucNang.NhanVien, ChucNang.BoPhan, ChucNang.CaLam, ChucNang.PhanCa,
            ChucNang.ChamCong, ChucNang.Luong, ChucNang.ThongKe, ChucNang.CongCuXml, ChucNang.CaiDat
        };

        private CauHinh _cauHinh;
        private bool _cauHinhDaSua;
        private List<NgayNghiLe> _ngayLe = new List<NgayNghiLe>();
        private bool _ngayLeDaSua;
        private List<TaiKhoan> _dsTaiKhoan = new List<TaiKhoan>();
        private List<NhanVien> _dsNhanVien = new List<NhanVien>();
        private bool _dangThemTaiKhoan;
        private bool _coLoiTaiKhoan;
        private List<ThongTinSaoLuu> _dsSaoLuu = new List<ThongTinSaoLuu>();
        private bool _dangNap;
        private bool _daNapMaTran;

        /// <summary>Khởi tạo màn hình (dữ liệu được nạp trong TaiDuLieu).</summary>
        public UcCaiDat()
        {
            InitializeComponent();
            _cauHinhDaSua = false;
            if (LaCheDoThietKe) return;
            ApDungGiaoDien();
            HienThiThe(TheNhaHang);
        }

        /// <summary>Tiêu đề màn hình.</summary>
        public override string TieuDe
        {
            get { return "Cài đặt hệ thống"; }
        }

        /// <summary>Mô tả ngắn của màn hình.</summary>
        public override string MoTa
        {
            get { return "Quy định, tài khoản, sao lưu và phục hồi dữ liệu"; }
        }

        /// <summary>Nạp lại dữ liệu của cả bốn thẻ; giữ thay đổi chưa lưu và dòng đang chọn.</summary>
        public override void TaiDuLieu()
        {
            NapCauHinh(false);
            NapNgayLe(false);
            NapMaTranQuyen();
            if (!_dangThemTaiKhoan) NapTaiKhoan(TenTaiKhoanDangChon());
            if (tabChinh.ChiSoChon == TheSaoLuu) NapTheSaoLuu();
        }

        #region Giao diện chung

        private void ApDungGiaoDien()
        {
            DataGridView[] cacLuoi = { dgvNgayLe, dgvTaiKhoan, dgvPhanQuyen, dgvSaoLuu, dgvToanVen };
            foreach (DataGridView d in cacLuoi)
            {
                GridHelper.ApDung(d);
                d.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            GridHelper.DinhDangNgay(colLeNgay);
            GridHelper.ChipCot(dgvNgayLe, colLeTinhTrang.Name, UcCaiDat_TienIch.MauChipNgayLe);
            GridHelper.ChipCot(dgvTaiKhoan, colTkVaiTro.Name, UcCaiDat_TienIch.MauChipVaiTro);
            GridHelper.ChipCot(dgvTaiKhoan, colTkTrangThai.Name, UcCaiDat_TienIch.MauChipTrangThaiTaiKhoan);
            GridHelper.ChipCot(dgvPhanQuyen, colPqVaiTro.Name, UcCaiDat_TienIch.MauChipVaiTro);
            GridHelper.ChipCot(dgvToanVen, colKtTrangThai.Name, UcCaiDat_TienIch.MauChipToanVen);
            GridHelper.CanGiua(colSlSoFile);
            CanPhai(colSlKichThuoc);
            CanPhai(colKtSoBanGhi);
            for (int i = 1; i < dgvPhanQuyen.Columns.Count; i++) GridHelper.CanGiua(dgvPhanQuyen.Columns[i]);
            GridHelper.TrangThaiRong(dgvNgayLe, "Chưa khai báo ngày lễ nào — thêm ở khung bên phải");
            GridHelper.TrangThaiRong(dgvTaiKhoan, "Chưa có tài khoản nào");
            GridHelper.TrangThaiRong(dgvSaoLuu, "Chưa có bản sao lưu — bấm \"Sao lưu ngay\" để tạo bản đầu tiên");
            GridHelper.TrangThaiRong(dgvToanVen, "Không tìm thấy file dữ liệu");

            // Ma trận phân quyền và bảng kiểm tra chỉ để xem: tiêu đề cột xuống dòng, không tô dòng chọn.
            dgvPhanQuyen.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvPhanQuyen.ColumnHeadersDefaultCellStyle.Padding = new Padding(2, 0, 2, 0);
            foreach (DataGridView d in new[] { dgvPhanQuyen, dgvToanVen })
            {
                d.DefaultCellStyle.SelectionBackColor = Theme.Surface;
                d.DefaultCellStyle.SelectionForeColor = Theme.TextPrimary;
                d.TabStop = false;
                DataGridView luoi = d;
                luoi.SelectionChanged += (s, e) => luoi.ClearSelection();
            }
            dgvToanVen.RowTemplate.Height = 32;

            cardThongTin.BieuTuongTieuDe = Theme.Icon.Home;
            cardQuyDinh.BieuTuongTieuDe = Theme.Icon.ChamCong;
            cardNgayLe.BieuTuongTieuDe = Theme.Icon.LichGio;
            cardSuaNgayLe.BieuTuongTieuDe = Theme.Icon.Sua;
            cardTaiKhoan.BieuTuongTieuDe = Theme.Icon.NguoiDung;
            cardPhanQuyen.BieuTuongTieuDe = Theme.Icon.Khoa;
            cardSuaTaiKhoan.BieuTuongTieuDe = Theme.Icon.NguoiDung;
            cardSaoLuu.BieuTuongTieuDe = Theme.Icon.LichSu;
            cardDuLieu.BieuTuongTieuDe = Theme.Icon.Xml;

            btnLuuCauHinh.BieuTuong = Theme.Icon.Luu;
            btnKhoiPhuc.BieuTuong = Theme.Icon.LamMoi;
            btnLuuNgayLe.BieuTuong = Theme.Icon.Luu;
            btnHoanTacNgayLe.BieuTuong = Theme.Icon.LamMoi;
            btnThemTaiKhoan.BieuTuong = Theme.Icon.Them;
            btnSaoLuuNgay.BieuTuong = Theme.Icon.TaiXuong;
            btnTaoDuLieuMau.BieuTuong = Theme.Icon.CanhBao;
            btnThemNgayLe.BieuTuong = Theme.Icon.Them;
            btnCapNhatNgayLe.BieuTuong = Theme.Icon.Sua;
            btnXoaNgayLe.BieuTuong = Theme.Icon.Xoa;
            btnDatLaiMatKhau.BieuTuong = Theme.Icon.ChiaKhoa;
            btnXoaTaiKhoan.BieuTuong = Theme.Icon.Xoa;
            btnLuuTaiKhoan.BieuTuong = Theme.Icon.Luu;
            btnPhucHoi.BieuTuong = Theme.Icon.LichSu;
            btnXoaSaoLuu.BieuTuong = Theme.Icon.Xoa;
            btnMoThuMucSaoLuu.BieuTuong = Theme.Icon.ThuMuc;
            btnMoThuMucDuLieu.BieuTuong = Theme.Icon.ThuMuc;

            foreach (Label l in new[] { lblNhomChamCong, lblNhomTangCa, lblNhomThuongPhat, lblNhomBaoHiem }) l.ForeColor = Theme.Primary;
            lblGhiChuLuat.BackColor = Theme.InfoSoft;
            lblGhiChuLuat.ForeColor = Theme.TronMau(Theme.Info, Theme.TextPrimary, 0.45f);
            lblLoiCauHinh.BackColor = Theme.DangerSoft;
            lblLoiCauHinh.ForeColor = Theme.Danger;
            lblLoiNgayLe.ForeColor = Theme.Danger;
            lblGoiYNgayLe.ForeColor = Theme.TextMuted;
            lblThuNgayLe.ForeColor = Theme.TextMuted;
            dtpNgayLe.Value = DateTime.Today;
            CapNhatTrangThaiCauHinh();
            CapNhatNutNgayLe();
        }

        private static void CanPhai(DataGridViewColumn cot)
        {
            cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void HienThiThe(int the)
        {
            SuspendLayout();
            pnlTheNhaHang.Visible = the == TheNhaHang;
            tlpNgayLe.Visible = the == TheNgayLe;
            tlpTaiKhoan.Visible = the == TheTaiKhoan;
            tlpSaoLuu.Visible = the == TheSaoLuu;
            btnKhoiPhuc.Visible = the == TheNhaHang;
            btnLuuCauHinh.Visible = the == TheNhaHang;
            btnHoanTacNgayLe.Visible = the == TheNgayLe;
            btnLuuNgayLe.Visible = the == TheNgayLe;
            btnThemTaiKhoan.Visible = the == TheTaiKhoan;
            btnTaoDuLieuMau.Visible = the == TheSaoLuu;
            btnSaoLuuNgay.Visible = the == TheSaoLuu;
            ResumeLayout(true);
        }

        private void tabChinh_ChiSoChonThayDoi(object sender, EventArgs e)
        {
            int the = tabChinh.ChiSoChon;
            HienThiThe(the);
            if (_cauHinh == null) return; // chưa nạp dữ liệu lần nào
            // Lưới vừa hiện ra mới có handle: gắn lại dữ liệu để giữ đúng dòng đang chọn.
            if (the == TheNgayLe) HienThiNgayLe(NgayLeDangChon());
            else if (the == TheTaiKhoan && !_dangThemTaiKhoan) NapTaiKhoan(TenTaiKhoanDangChon());
            else if (the == TheSaoLuu) NapTheSaoLuu();
        }

        private void UcCaiDat_SizeChanged(object sender, EventArgs e)
        {
            bool rong = Width >= 1500;
            if (tlpNgayLe.ColumnStyles.Count > 1) tlpNgayLe.ColumnStyles[1].Width = rong ? 416F : 376F;
            if (tlpTaiKhoan.ColumnStyles.Count > 1) tlpTaiKhoan.ColumnStyles[1].Width = rong ? 416F : 376F;
            if (tlpSaoLuu.ColumnStyles.Count > 1) tlpSaoLuu.ColumnStyles[1].Width = rong ? 436F : 396F;
        }

        private static List<string> TachDong(string noiDung)
        {
            return (noiDung ?? "").Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
        }

        private static bool ChuaTu(IEnumerable<string> ds, string tu)
        {
            return ds != null && ds.Any(x => x != null && x.IndexOf(tu, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private static void ChanPhimEnter(KeyEventArgs e)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        /// <summary>Tải lại toàn bộ sau khi dữ liệu bị thay thế (phục hồi, tạo dữ liệu mẫu).</summary>
        private void TaiLaiToanBo(string chonSaoLuu)
        {
            _cauHinhDaSua = false;
            _ngayLeDaSua = false;
            _dangThemTaiKhoan = false;
            NapCauHinh(true);
            NapNgayLe(true);
            NapTaiKhoan(TenTaiKhoanDangChon());
            NapSaoLuu(chonSaoLuu);
            NapToanVen();
        }

        #endregion

        #region Thẻ 1: Nhà hàng & quy định

        private void NapCauHinh(bool batBuoc)
        {
            try
            {
                _cauHinh = new CauHinhBUS().Lay();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            if (_cauHinh == null) return;
            if (batBuoc || !_cauHinhDaSua) HienThiCauHinh(_cauHinh);
            CapNhatGoiYNgayLe();
        }

        private void HienThiCauHinh(CauHinh ch)
        {
            _dangNap = true;
            try
            {
                txtTenNhaHang.Text = ch.TenNhaHang ?? "";
                txtDiaChi.Text = ch.DiaChi ?? "";
                txtSoDienThoai.Text = ch.SoDienThoai ?? "";
                txtEmail.Text = ch.Email ?? "";
                soPhutMuon.GiaTri = ch.SoPhutChoPhepMuon;
                soPhutVeSom.GiaTri = ch.SoPhutChoPhepVeSom;
                soNgayCong.GiaTri = ch.NgayCongChuan;
                soPhutTangCa.GiaTri = ch.SoPhutToiThieuTangCa;
                soHeSoThuong.GiaTri = ch.HeSoTangCaNgayThuong;
                soHeSoNghi.GiaTri = ch.HeSoTangCaNgayNghi;
                soHeSoLe.GiaTri = ch.HeSoTangCaNgayLe;
                soPhatMuon.GiaTri = ch.PhatDiMuonMoiLan;
                soPhatNghi.GiaTri = ch.PhatNghiKhongPhep;
                soThuongCC.GiaTri = ch.ThuongChuyenCan;
                soLanMuonToiDa.GiaTri = ch.SoLanMuonToiDaDuocThuong;
                soTyLeBHXH.GiaTri = ch.TyLeBHXH;
                soTyLeBHYT.GiaTri = ch.TyLeBHYT;
                soTyLeBHTN.GiaTri = ch.TyLeBHTN;
                soNgayDongBH.GiaTri = ch.SoNgayCongToiThieuDongBH;
                soLuongToiThieu.GiaTri = ch.LuongToiThieuVung;
            }
            finally
            {
                _dangNap = false;
            }
            _cauHinhDaSua = false;
            HienLoiCauHinh(null);
            CapNhatTrangThaiCauHinh();
        }

        /// <summary>Bản sao của cấu hình gốc với các giá trị đang nhập trên thẻ (giữ nguyên danh sách ngày lễ đã lưu).</summary>
        private CauHinh DocCauHinh(CauHinh goc)
        {
            CauHinh ch = goc.SaoChep();
            ch.TenNhaHang = txtTenNhaHang.Text.Trim();
            ch.DiaChi = txtDiaChi.Text.Trim();
            ch.SoDienThoai = txtSoDienThoai.Text.Trim();
            ch.Email = txtEmail.Text.Trim();
            ch.SoPhutChoPhepMuon = (int)soPhutMuon.GiaTri;
            ch.SoPhutChoPhepVeSom = (int)soPhutVeSom.GiaTri;
            ch.NgayCongChuan = soNgayCong.GiaTri;
            ch.SoPhutToiThieuTangCa = (int)soPhutTangCa.GiaTri;
            ch.HeSoTangCaNgayThuong = soHeSoThuong.GiaTri;
            ch.HeSoTangCaNgayNghi = soHeSoNghi.GiaTri;
            ch.HeSoTangCaNgayLe = soHeSoLe.GiaTri;
            ch.PhatDiMuonMoiLan = soPhatMuon.GiaTri;
            ch.PhatNghiKhongPhep = soPhatNghi.GiaTri;
            ch.ThuongChuyenCan = soThuongCC.GiaTri;
            ch.SoLanMuonToiDaDuocThuong = (int)soLanMuonToiDa.GiaTri;
            ch.TyLeBHXH = soTyLeBHXH.GiaTri;
            ch.TyLeBHYT = soTyLeBHYT.GiaTri;
            ch.TyLeBHTN = soTyLeBHTN.GiaTri;
            ch.SoNgayCongToiThieuDongBH = (int)soNgayDongBH.GiaTri;
            ch.LuongToiThieuVung = soLuongToiThieu.GiaTri;
            return ch;
        }

        /// <summary>Kiểm tra rồi lưu cấu hình; lỗi hiển thị ngay trên thẻ. Trả về true nếu đã lưu.</summary>
        private bool LuuCauHinh()
        {
            CauHinhBUS bus = new CauHinhBUS();
            CauHinh ch;
            List<string> loi;
            try
            {
                ch = DocCauHinh(bus.Lay());
                loi = bus.KiemTra(ch) ?? new List<string>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return false;
            }
            if (loi.Count > 0)
            {
                HienLoiCauHinh(loi);
                return false;
            }
            try
            {
                bus.Luu(ch);
            }
            catch (BusinessException ex)
            {
                HienLoiCauHinh(TachDong(ex.Message));
                return false;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return false;
            }
            _cauHinhDaSua = false;
            NapCauHinh(true);
            ThongBao.ThanhCong("Đã lưu cấu hình nhà hàng và quy định chấm công, lương.");
            return true;
        }

        private void KhoiPhucCauHinh()
        {
            if (_cauHinhDaSua && !ThongBao.XacNhan("Bỏ các thay đổi chưa lưu và hiển thị lại cấu hình đã lưu?",
                    "Khôi phục cấu hình", "Khôi phục", false)) return;
            _cauHinhDaSua = false;
            NapCauHinh(true);
        }

        private void HienLoiCauHinh(IList<string> loi)
        {
            bool co = loi != null && loi.Count > 0;
            tlpNhaHang.SuspendLayout();
            if (co)
            {
                lblLoiCauHinh.Text = "Chưa lưu được cấu hình — vui lòng kiểm tra:\n• " + string.Join("\n• ", loi);
                int rong = Math.Max(200, tlpNhaHang.ClientSize.Width - lblLoiCauHinh.Padding.Horizontal);
                Size kt = TextRenderer.MeasureText(lblLoiCauHinh.Text, lblLoiCauHinh.Font, new Size(rong, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                lblLoiCauHinh.Height = kt.Height + lblLoiCauHinh.Padding.Vertical + 4;
            }
            lblLoiCauHinh.Visible = co;
            tlpNhaHang.ResumeLayout(true);

            khungTenNhaHang.CoLoi = co && ChuaTu(loi, "tên nhà hàng");
            khungDiaChi.CoLoi = co && ChuaTu(loi, "địa chỉ");
            khungSoDienThoai.CoLoi = co && ChuaTu(loi, "điện thoại");
            khungEmail.CoLoi = co && ChuaTu(loi, "email");
            soNgayCong.CoLoi = co && ChuaTu(loi, "ngày công chuẩn");
            bool heSo = co && ChuaTu(loi, "hệ số tăng ca");
            soHeSoThuong.CoLoi = heSo;
            soHeSoNghi.CoLoi = heSo;
            soHeSoLe.CoLoi = heSo;
            bool tyLe = co && ChuaTu(loi, "tỷ lệ");
            soTyLeBHXH.CoLoi = tyLe;
            soTyLeBHYT.CoLoi = tyLe;
            soTyLeBHTN.CoLoi = tyLe;
            if (co) pnlTheNhaHang.AutoScrollPosition = new Point(0, 0);
        }

        private void CapNhatTrangThaiCauHinh()
        {
            btnKhoiPhuc.Enabled = _cauHinhDaSua;
            cardQuyDinh.MoTaTieuDe = _cauHinhDaSua ? "● Có thay đổi chưa lưu" : "Áp dụng cho chấm công và tính lương";
        }

        private void CauHinh_ThayDoi(object sender, EventArgs e)
        {
            if (_dangNap || _cauHinh == null) return;
            Control c = sender as Control;
            KhungNhap khung = c == null ? null : c.Parent as KhungNhap;
            if (khung != null && khung.CoLoi) khung.CoLoi = false;
            if (_cauHinhDaSua) return;
            _cauHinhDaSua = true;
            CapNhatTrangThaiCauHinh();
        }

        private void txtCauHinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            ChanPhimEnter(e);
            LuuCauHinh();
        }

        private void btnLuuCauHinh_Click(object sender, EventArgs e)
        {
            LuuCauHinh();
        }

        private void btnKhoiPhuc_Click(object sender, EventArgs e)
        {
            KhoiPhucCauHinh();
        }

        #endregion

        #region Thẻ 2: Ngày lễ

        private void NapNgayLe(bool batBuoc)
        {
            if (_ngayLeDaSua && !batBuoc)
            {
                HienThiNgayLe(NgayLeDangChon());
                return;
            }
            DateTime? chon = NgayLeDangChon();
            List<NgayNghiLe> goc = _cauHinh != null && _cauHinh.DanhSachNgayLe != null ? _cauHinh.DanhSachNgayLe : new List<NgayNghiLe>();
            _ngayLe = goc.Select(x => new NgayNghiLe { Ngay = x.Ngay.Date, Ten = x.Ten }).ToList();
            _ngayLeDaSua = false;
            HienLoiNgayLe(null);
            HienThiNgayLe(chon);
        }

        private DateTime? NgayLeDangChon()
        {
            UcCaiDat_DongNgayLe d = UcNhanVien_TienIch.DongDangChon(dgvNgayLe) as UcCaiDat_DongNgayLe;
            return d == null ? (DateTime?)null : d.Ngay;
        }

        private void HienThiNgayLe(DateTime? chon)
        {
            _ngayLe.Sort((a, b) => a.Ngay.CompareTo(b.Ngay));
            DateTime homNay = DateTime.Today;
            List<UcCaiDat_DongNgayLe> ds = _ngayLe.Select(x => new UcCaiDat_DongNgayLe(x, homNay)).ToList();
            _dangNap = true;
            try
            {
                dgvNgayLe.DataSource = ds;
                bool daChon = chon.HasValue && UcNhanVien_TienIch.ChonDong(dgvNgayLe,
                    o => o is UcCaiDat_DongNgayLe && ((UcCaiDat_DongNgayLe)o).Ngay == chon.Value.Date);
                if (!daChon)
                {
                    // Mặc định chọn ngày lễ sắp tới gần nhất.
                    UcCaiDat_DongNgayLe ke = ds.FirstOrDefault(x => x.Ngay >= homNay) ?? ds.LastOrDefault();
                    if (ke == null || !UcNhanVien_TienIch.ChonDong(dgvNgayLe, o => ReferenceEquals(o, ke))) dgvNgayLe.ClearSelection();
                }
            }
            finally
            {
                _dangNap = false;
            }
            int sapToi = ds.Count(x => x.Ngay >= homNay);
            cardNgayLe.MoTaTieuDe = _ngayLeDaSua ? "● Có thay đổi chưa lưu"
                : (ds.Count == 0 ? "" : ds.Count + " ngày · " + sapToi + " sắp tới");
            HienThiNgayLeChon();
            CapNhatNutNgayLe();
        }

        private void HienThiNgayLeChon()
        {
            UcCaiDat_DongNgayLe d = UcNhanVien_TienIch.DongDangChon(dgvNgayLe) as UcCaiDat_DongNgayLe;
            if (d != null)
            {
                dtpNgayLe.Value = d.Ngay;
                txtTenLe.Text = d.Ten;
            }
            khungTenLe.CoLoi = false;
        }

        private void CapNhatNutNgayLe()
        {
            bool coChon = NgayLeDangChon().HasValue;
            btnCapNhatNgayLe.Enabled = coChon;
            btnXoaNgayLe.Enabled = coChon;
            btnLuuNgayLe.Enabled = _ngayLeDaSua;
            btnHoanTacNgayLe.Enabled = _ngayLeDaSua;
        }

        private void CapNhatGoiYNgayLe()
        {
            decimal heSo = _cauHinh != null ? _cauHinh.HeSoTangCaNgayLe : 3m;
            lblGoiYNgayLe.Text = "Làm việc vào ngày lễ được tính tăng ca hệ số ×" + heSo.ToString("0.##")
                + " (thẻ \"Nhà hàng & quy định\"). Nghỉ ngày lễ vẫn hưởng nguyên lương theo Điều 112 Bộ luật Lao động 2019."
                + "\nThay đổi chỉ có hiệu lực sau khi bấm \"Lưu danh sách\".";
        }

        private void HienLoiNgayLe(string thongDiep)
        {
            lblLoiNgayLe.Text = thongDiep ?? "";
        }

        private bool KiemTraONhapNgayLe(out DateTime ngay, out string ten)
        {
            ngay = dtpNgayLe.Value.Date;
            ten = txtTenLe.Text.Trim();
            if (ten.Length > 0) return true;
            khungTenLe.CoLoi = true;
            HienLoiNgayLe("Vui lòng nhập tên ngày lễ.");
            txtTenLe.Focus();
            return false;
        }

        /// <summary>Thêm ngày lễ đang nhập vào danh sách (chưa lưu file). Trả về true nếu đã thêm.</summary>
        private bool ThemNgayLe()
        {
            DateTime ngay;
            string ten;
            if (!KiemTraONhapNgayLe(out ngay, out ten)) return false;
            if (_ngayLe.Any(x => x.Ngay.Date == ngay))
            {
                HienLoiNgayLe("Ngày " + DinhDang.Ngay(ngay) + " đã có trong danh sách — chọn dòng đó rồi bấm \"Cập nhật\" để sửa.");
                return false;
            }
            _ngayLe.Add(new NgayNghiLe { Ngay = ngay, Ten = ten });
            _ngayLeDaSua = true;
            HienLoiNgayLe(null);
            HienThiNgayLe(ngay);
            return true;
        }

        /// <summary>Sửa ngày/tên của ngày lễ đang chọn theo ô nhập. Trả về true nếu đã sửa.</summary>
        private bool CapNhatNgayLe()
        {
            DateTime? cu = NgayLeDangChon();
            DateTime ngay;
            string ten;
            if (!cu.HasValue || !KiemTraONhapNgayLe(out ngay, out ten)) return false;
            if (ngay != cu.Value && _ngayLe.Any(x => x.Ngay.Date == ngay))
            {
                HienLoiNgayLe("Ngày " + DinhDang.Ngay(ngay) + " đã có trong danh sách.");
                return false;
            }
            NgayNghiLe le = _ngayLe.FirstOrDefault(x => x.Ngay.Date == cu.Value);
            if (le == null) return false;
            le.Ngay = ngay;
            le.Ten = ten;
            _ngayLeDaSua = true;
            HienLoiNgayLe(null);
            HienThiNgayLe(ngay);
            return true;
        }

        /// <summary>Bỏ ngày lễ đang chọn khỏi danh sách (chưa lưu file). Trả về true nếu đã bỏ.</summary>
        private bool XoaNgayLe()
        {
            DateTime? cu = NgayLeDangChon();
            if (!cu.HasValue) return false;
            int viTri = _ngayLe.FindIndex(x => x.Ngay.Date == cu.Value);
            if (viTri < 0) return false;
            _ngayLe.RemoveAt(viTri);
            _ngayLeDaSua = true;
            DateTime? ke = _ngayLe.Count == 0 ? (DateTime?)null : _ngayLe[Math.Min(viTri, _ngayLe.Count - 1)].Ngay;
            HienLoiNgayLe(null);
            HienThiNgayLe(ke);
            return true;
        }

        /// <summary>Ghi danh sách ngày lễ đang sửa vào cấu hình. Trả về true nếu đã lưu.</summary>
        private bool LuuNgayLe()
        {
            CauHinhBUS bus = new CauHinhBUS();
            CauHinh ch;
            List<string> loi;
            try
            {
                ch = bus.Lay().SaoChep();
                ch.DanhSachNgayLe.Clear();
                ch.DanhSachNgayLe.AddRange(_ngayLe.Select(x => new NgayNghiLe { Ngay = x.Ngay.Date, Ten = x.Ten }));
                loi = bus.KiemTra(ch) ?? new List<string>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return false;
            }
            if (loi.Count > 0)
            {
                HienLoiNgayLe(string.Join("\n", loi));
                return false;
            }
            try
            {
                bus.Luu(ch);
            }
            catch (BusinessException ex)
            {
                HienLoiNgayLe(ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return false;
            }
            _ngayLeDaSua = false;
            NapCauHinh(false);
            NapNgayLe(true);
            ThongBao.ThanhCong("Đã lưu danh sách " + _ngayLe.Count + " ngày lễ.");
            return true;
        }

        private void HoanTacNgayLe()
        {
            if (!_ngayLeDaSua) return;
            if (!ThongBao.XacNhan("Bỏ các thay đổi chưa lưu của danh sách ngày lễ?", "Hoàn tác", "Hoàn tác", false)) return;
            _ngayLeDaSua = false;
            NapCauHinh(false);
            NapNgayLe(true);
        }

        private void dgvNgayLe_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienThiNgayLeChon();
            CapNhatNutNgayLe();
        }

        private void dgvNgayLe_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtTenLe.Focus();
            txtTenLe.SelectAll();
        }

        private void dgvNgayLe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete) return;
            e.Handled = true;
            XoaNgayLe();
        }

        private void dtpNgayLe_ValueChanged(object sender, EventArgs e)
        {
            lblThuNgayLe.Text = HienThi.TenThu(dtpNgayLe.Value.DayOfWeek);
        }

        private void txtTenLe_TextChanged(object sender, EventArgs e)
        {
            if (khungTenLe.CoLoi) khungTenLe.CoLoi = false;
        }

        private void txtTenLe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            ChanPhimEnter(e);
            DateTime? chon = NgayLeDangChon();
            if (chon.HasValue && chon.Value == dtpNgayLe.Value.Date) CapNhatNgayLe();
            else ThemNgayLe();
        }

        private void btnThemNgayLe_Click(object sender, EventArgs e)
        {
            ThemNgayLe();
        }

        private void btnCapNhatNgayLe_Click(object sender, EventArgs e)
        {
            CapNhatNgayLe();
        }

        private void btnXoaNgayLe_Click(object sender, EventArgs e)
        {
            XoaNgayLe();
        }

        private void btnLuuNgayLe_Click(object sender, EventArgs e)
        {
            LuuNgayLe();
        }

        private void btnHoanTacNgayLe_Click(object sender, EventArgs e)
        {
            HoanTacNgayLe();
        }

        #endregion

        #region Thẻ 3: Tài khoản

        private static bool LaToi(string tenDangNhap)
        {
            return string.Equals(tenDangNhap, PhienDangNhap.TenDangNhap, StringComparison.OrdinalIgnoreCase);
        }

        private TaiKhoan TaiKhoanDangChon()
        {
            return UcNhanVien_TienIch.DongDangChon(dgvTaiKhoan) as TaiKhoan;
        }

        private string TenTaiKhoanDangChon()
        {
            TaiKhoan tk = TaiKhoanDangChon();
            return tk == null ? null : tk.TenDangNhap;
        }

        private bool ChonTaiKhoan(string ten)
        {
            if (string.IsNullOrEmpty(ten)) return false;
            return UcNhanVien_TienIch.ChonDong(dgvTaiKhoan,
                o => o is TaiKhoan && string.Equals(((TaiKhoan)o).TenDangNhap, ten, StringComparison.OrdinalIgnoreCase));
        }

        private void NapMaTranQuyen()
        {
            if (_daNapMaTran) return;
            dgvPhanQuyen.Rows.Clear();
            foreach (VaiTro vt in new[] { VaiTro.QuanTri, VaiTro.QuanLy, VaiTro.KeToan })
            {
                object[] o = new object[ChucNangMaTran.Length + 1];
                o[0] = vt.Ten();
                for (int i = 0; i < ChucNangMaTran.Length; i++)
                {
                    string cn = ChucNangMaTran[i];
                    bool chiXemTuNhien = cn == ChucNang.TongQuan || cn == ChucNang.ThongKe;
                    bool xem = PhienDangNhap.CoQuyen(vt, cn);
                    bool sua = PhienDangNhap.CoQuyenSua(vt, cn);
                    o[i + 1] = xem && (sua || chiXemTuNhien) ? KyHieuDayDu : (xem ? KyHieuXem : KyHieuKhong);
                }
                dgvPhanQuyen.Rows.Add(o);
            }
            dgvPhanQuyen.ClearSelection();
            _daNapMaTran = true;
        }

        private void NapTaiKhoan(string chon)
        {
            try
            {
                _dsTaiKhoan = new TaiKhoanBUS().LayTatCa() ?? new List<TaiKhoan>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                _dsTaiKhoan = new List<TaiKhoan>();
            }
            try
            {
                _dsNhanVien = new NhanVienBUS().LayDangLam() ?? new List<NhanVien>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                _dsNhanVien = new List<NhanVien>();
            }
            _dsTaiKhoan = _dsTaiKhoan.OrderBy(x => (int)x.VaiTro)
                .ThenBy(x => x.TenDangNhap, StringComparer.OrdinalIgnoreCase).ToList();
            _dangNap = true;
            try
            {
                dgvTaiKhoan.DataSource = _dsTaiKhoan;
                if (!ChonTaiKhoan(chon))
                {
                    if (_dsTaiKhoan.Count > 0) ChonTaiKhoan(_dsTaiKhoan[0].TenDangNhap);
                    else dgvTaiKhoan.ClearSelection();
                }
            }
            finally
            {
                _dangNap = false;
            }
            _dangThemTaiKhoan = false;
            cardTaiKhoan.MoTaTieuDe = _dsTaiKhoan.Count + " tài khoản · " + _dsTaiKhoan.Count(x => x.HoatDong) + " đang hoạt động";
            HienThiTaiKhoanChon();
        }

        private void NapComboVaiTro()
        {
            if (cboVaiTro.Items.Count > 0) return;
            foreach (MucChon m in HienThi.DanhSachVaiTro()) cboVaiTro.Items.Add(new UcNhanVien_MucChon(m.GiaTri, m.Ten));
        }

        private void NapComboNhanVien(string maNV)
        {
            cboNVLK.BeginUpdate();
            try
            {
                cboNVLK.Items.Clear();
                cboNVLK.Items.Add(new UcNhanVien_MucChon(null, "(không liên kết)"));
                bool daCo = string.IsNullOrEmpty(maNV);
                foreach (NhanVien nv in _dsNhanVien)
                {
                    cboNVLK.Items.Add(new UcNhanVien_MucChon(nv.MaNV, nv.MaNV + " · " + nv.HoTen));
                    if (nv.MaNV == maNV) daCo = true;
                }
                if (!daCo) cboNVLK.Items.Add(new UcNhanVien_MucChon(maNV, maNV + " (không còn đang làm)"));
            }
            finally
            {
                cboNVLK.EndUpdate();
            }
            UcNhanVien_TienIch.ChonGiaTri(cboNVLK, string.IsNullOrEmpty(maNV) ? null : maNV);
        }

        private void HienThiTaiKhoanChon()
        {
            TaiKhoan tk = TaiKhoanDangChon();
            _coLoiTaiKhoan = false;
            _dangNap = true;
            try
            {
                txtTenDN.Text = tk == null ? "" : tk.TenDangNhap;
                txtHoTenTK.Text = tk == null ? "" : tk.HoTen;
                NapComboVaiTro();
                UcNhanVien_TienIch.ChonGiaTri(cboVaiTro, tk == null ? VaiTro.QuanLy : tk.VaiTro);
                chkHoatDong.Checked = tk == null || tk.HoatDong;
                NapComboNhanVien(tk == null ? null : tk.MaNV);
                txtMatKhau.Text = "";
                txtNhapLaiMK.Text = "";
            }
            finally
            {
                _dangNap = false;
            }
            XoaKhungLoiTaiKhoan();
            cardSuaTaiKhoan.MoTaTieuDe = tk == null ? "Chưa chọn tài khoản" : (LaToi(tk.TenDangNhap) ? "Tài khoản của bạn" : tk.TenDangNhap);
            CapNhatCheDoTaiKhoan();
        }

        private void CapNhatCheDoTaiKhoan()
        {
            bool them = _dangThemTaiKhoan;
            TaiKhoan tk = them ? null : TaiKhoanDangChon();
            bool coDoiTuong = them || tk != null;
            bool laToi = tk != null && LaToi(tk.TenDangNhap);

            txtTenDN.ReadOnly = !them;
            txtTenDN.TabStop = them;
            txtTenDN.ForeColor = them ? Theme.TextPrimary : Theme.TextSecondary;
            txtHoTenTK.ReadOnly = !coDoiTuong;
            cboVaiTro.Enabled = coDoiTuong && !laToi;
            chkHoatDong.Enabled = coDoiTuong && !laToi;
            cboNVLK.Enabled = coDoiTuong;
            lblMatKhau.Visible = them;
            khungMatKhau.Visible = them;
            lblNhapLaiMK.Visible = them;
            khungNhapLaiMK.Visible = them;
            btnDatLaiMatKhau.Visible = !them;
            btnDatLaiMatKhau.Enabled = tk != null;
            btnXoaTaiKhoan.Enabled = tk != null && !laToi;
            btnLuuTaiKhoan.Enabled = coDoiTuong;
            btnLuuTaiKhoan.Text = them ? "Thêm" : "Lưu";
            if (!_coLoiTaiKhoan)
            {
                lblLoiTaiKhoan.ForeColor = Theme.TextMuted;
                lblLoiTaiKhoan.Text = laToi
                    ? "Đây là tài khoản đang đăng nhập: không thể tự xóa, tự khóa hoặc đổi vai trò."
                    : (them ? "Mật khẩu từ 6 đến 50 ký tự. Tên đăng nhập không đổi được sau khi tạo." : "");
            }
        }

        private void HienLoiTaiKhoan(IList<string> loi)
        {
            _coLoiTaiKhoan = loi != null && loi.Count > 0;
            lblLoiTaiKhoan.ForeColor = Theme.Danger;
            lblLoiTaiKhoan.Text = _coLoiTaiKhoan ? string.Join("\n", loi) : "";
            khungTenDN.CoLoi = _coLoiTaiKhoan && ChuaTu(loi, "tên đăng nhập");
            khungHoTenTK.CoLoi = _coLoiTaiKhoan && ChuaTu(loi, "họ tên");
            bool matKhau = _coLoiTaiKhoan && ChuaTu(loi, "mật khẩu");
            khungMatKhau.CoLoi = matKhau && !ChuaTu(loi, "nhập lại");
            khungNhapLaiMK.CoLoi = matKhau && ChuaTu(loi, "nhập lại");
            if (!_coLoiTaiKhoan) CapNhatCheDoTaiKhoan();
        }

        private void XoaKhungLoiTaiKhoan()
        {
            khungTenDN.CoLoi = false;
            khungHoTenTK.CoLoi = false;
            khungMatKhau.CoLoi = false;
            khungNhapLaiMK.CoLoi = false;
        }

        private void BatDauThemTaiKhoan()
        {
            if (tabChinh.ChiSoChon != TheTaiKhoan) tabChinh.ChiSoChon = TheTaiKhoan;
            _dangThemTaiKhoan = true;
            _coLoiTaiKhoan = false;
            _dangNap = true;
            try
            {
                dgvTaiKhoan.ClearSelection();
                txtTenDN.Text = "";
                txtHoTenTK.Text = "";
                NapComboVaiTro();
                UcNhanVien_TienIch.ChonGiaTri(cboVaiTro, VaiTro.QuanLy);
                chkHoatDong.Checked = true;
                NapComboNhanVien(null);
                txtMatKhau.Text = "";
                txtNhapLaiMK.Text = "";
            }
            finally
            {
                _dangNap = false;
            }
            XoaKhungLoiTaiKhoan();
            cardSuaTaiKhoan.MoTaTieuDe = "Thêm mới";
            CapNhatCheDoTaiKhoan();
            txtTenDN.Focus();
        }

        /// <summary>Thêm mới hoặc lưu tài khoản đang sửa. Trả về true nếu thành công.</summary>
        private bool LuuTaiKhoan()
        {
            bool them = _dangThemTaiKhoan;
            TaiKhoan goc = them ? null : TaiKhoanDangChon();
            if (!them && goc == null) return false;

            TaiKhoan tk = new TaiKhoan();
            tk.TenDangNhap = them ? txtTenDN.Text.Trim().ToLowerInvariant() : goc.TenDangNhap;
            tk.HoTen = txtHoTenTK.Text.Trim();
            object vaiTro = UcNhanVien_TienIch.GiaTriChon(cboVaiTro);
            tk.VaiTro = vaiTro is VaiTro ? (VaiTro)vaiTro : VaiTro.QuanLy;
            tk.HoatDong = chkHoatDong.Checked;
            tk.MaNV = UcNhanVien_TienIch.GiaTriChon(cboNVLK) as string;
            string matKhau = them ? txtMatKhau.Text : null;

            if (them && matKhau != txtNhapLaiMK.Text)
            {
                HienLoiTaiKhoan(new[] { "Mật khẩu nhập lại không khớp." });
                txtNhapLaiMK.Focus();
                return false;
            }
            if (!them && LaToi(tk.TenDangNhap) && (!tk.HoatDong || tk.VaiTro != goc.VaiTro))
            {
                HienLoiTaiKhoan(new[] { "Không thể tự khóa hoặc đổi vai trò của tài khoản đang đăng nhập." });
                return false;
            }

            TaiKhoanBUS bus = new TaiKhoanBUS();
            try
            {
                List<string> loi = bus.KiemTra(tk, them, matKhau) ?? new List<string>();
                if (loi.Count > 0)
                {
                    HienLoiTaiKhoan(loi);
                    return false;
                }
                if (them) bus.Them(tk, matKhau);
                else bus.CapNhat(tk);
            }
            catch (BusinessException ex)
            {
                HienLoiTaiKhoan(TachDong(ex.Message));
                return false;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return false;
            }
            _dangThemTaiKhoan = false;
            NapTaiKhoan(tk.TenDangNhap);
            ThongBao.ThanhCong(them ? "Đã thêm tài khoản " + tk.TenDangNhap + "." : "Đã lưu tài khoản " + tk.TenDangNhap + ".");
            return true;
        }

        private void XoaTaiKhoan()
        {
            TaiKhoan tk = TaiKhoanDangChon();
            if (tk == null || _dangThemTaiKhoan) return;
            if (LaToi(tk.TenDangNhap))
            {
                ThongBao.CanhBao("Không thể xóa tài khoản đang đăng nhập.");
                return;
            }
            if (!ThongBao.XacNhan("Xóa tài khoản \"" + tk.TenDangNhap + "\" (" + tk.HoTen + ")?\nNgười dùng này sẽ không đăng nhập được nữa. Thao tác không thể hoàn tác.",
                    "Xóa tài khoản", "Xóa", true)) return;
            ThucHienXoaTaiKhoan(tk.TenDangNhap);
        }

        /// <summary>Xóa tài khoản (đã xác nhận) rồi chọn dòng kế tiếp. Trả về true nếu đã xóa.</summary>
        private bool ThucHienXoaTaiKhoan(string ten)
        {
            int viTri = _dsTaiKhoan.FindIndex(x => string.Equals(x.TenDangNhap, ten, StringComparison.OrdinalIgnoreCase));
            if (!ThucHien(() => new TaiKhoanBUS().Xoa(ten, PhienDangNhap.TenDangNhap), "Đã xóa tài khoản " + ten + ".")) return false;
            List<TaiKhoan> conLai = _dsTaiKhoan.Where(x => !string.Equals(x.TenDangNhap, ten, StringComparison.OrdinalIgnoreCase)).ToList();
            NapTaiKhoan(conLai.Count == 0 ? null : conLai[Math.Max(0, Math.Min(viTri, conLai.Count - 1))].TenDangNhap);
            return true;
        }

        private void DatLaiMatKhau()
        {
            TaiKhoan tk = TaiKhoanDangChon();
            if (tk == null || _dangThemTaiKhoan) return;
            using (UcCaiDat_DatLaiMatKhau f = new UcCaiDat_DatLaiMatKhau(tk.TenDangNhap, tk.HoTen))
            {
                f.ShowDialog(FindForm());
            }
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap || TaiKhoanDangChon() == null) return;
            _dangThemTaiKhoan = false;
            HienThiTaiKhoanChon();
        }

        private void dgvTaiKhoan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtHoTenTK.Focus();
            txtHoTenTK.SelectAll();
        }

        private void dgvTaiKhoan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete) return;
            e.Handled = true;
            XoaTaiKhoan();
        }

        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colTkDangNhap.Index)
            {
                if (e.Value is DateTime) e.Value = ((DateTime)e.Value).ToString("dd/MM/yyyy HH:mm");
                else
                {
                    e.Value = "Chưa đăng nhập";
                    e.CellStyle.ForeColor = Theme.TextMuted;
                }
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colTkMaNV.Index && string.IsNullOrWhiteSpace(Convert.ToString(e.Value)))
            {
                e.Value = KyHieuKhong;
                e.CellStyle.ForeColor = Theme.TextMuted;
                e.FormattingApplied = true;
            }
        }

        private void dgvPhanQuyen_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0) return;
            string s = Convert.ToString(e.Value);
            Color mau = s == KyHieuDayDu ? Theme.Success : (s == KyHieuXem ? Theme.Info : Theme.TextMuted);
            e.CellStyle.ForeColor = mau;
            e.CellStyle.SelectionForeColor = mau;
            if (s == KyHieuDayDu) e.CellStyle.Font = Theme.FontBodyBold;
        }

        private void txtTaiKhoan_TextChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            Control c = sender as Control;
            KhungNhap khung = c == null ? null : c.Parent as KhungNhap;
            if (khung != null && khung.CoLoi) khung.CoLoi = false;
        }

        private void txtTaiKhoan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            ChanPhimEnter(e);
            LuuTaiKhoan();
        }

        private void btnThemTaiKhoan_Click(object sender, EventArgs e)
        {
            BatDauThemTaiKhoan();
        }

        private void btnLuuTaiKhoan_Click(object sender, EventArgs e)
        {
            LuuTaiKhoan();
        }

        private void btnXoaTaiKhoan_Click(object sender, EventArgs e)
        {
            XoaTaiKhoan();
        }

        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            DatLaiMatKhau();
        }

        #endregion

        #region Thẻ 4: Sao lưu & dữ liệu

        private ThongTinSaoLuu SaoLuuDangChon()
        {
            return UcNhanVien_TienIch.DongDangChon(dgvSaoLuu) as ThongTinSaoLuu;
        }

        private string DuongDanSaoLuuDangChon()
        {
            ThongTinSaoLuu b = SaoLuuDangChon();
            return b == null ? null : b.DuongDan;
        }

        private bool ChonSaoLuu(string duongDan)
        {
            if (string.IsNullOrEmpty(duongDan)) return false;
            return UcNhanVien_TienIch.ChonDong(dgvSaoLuu,
                o => o is ThongTinSaoLuu && string.Equals(((ThongTinSaoLuu)o).DuongDan, duongDan, StringComparison.OrdinalIgnoreCase));
        }

        private void NapTheSaoLuu()
        {
            NapSaoLuu(DuongDanSaoLuuDangChon());
            NapToanVen();
            try
            {
                txtThuMucDuLieu.Text = XmlDataContext.Current.ThuMucDuLieu;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void NapSaoLuu(string chon)
        {
            try
            {
                _dsSaoLuu = new SaoLuuBUS().LayDanhSach() ?? new List<ThongTinSaoLuu>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                _dsSaoLuu = new List<ThongTinSaoLuu>();
            }
            _dsSaoLuu = _dsSaoLuu.OrderByDescending(x => x.ThoiGian).ToList();
            _dangNap = true;
            try
            {
                dgvSaoLuu.DataSource = _dsSaoLuu;
                if (!ChonSaoLuu(chon))
                {
                    if (_dsSaoLuu.Count > 0) ChonSaoLuu(_dsSaoLuu[0].DuongDan);
                    else dgvSaoLuu.ClearSelection();
                }
            }
            finally
            {
                _dangNap = false;
            }
            cardSaoLuu.MoTaTieuDe = _dsSaoLuu.Count == 0 ? "Chưa có bản sao lưu"
                : _dsSaoLuu.Count + " bản · " + UcCaiDat_TienIch.KichThuoc(_dsSaoLuu.Sum(x => x.KichThuoc));
            CapNhatNutSaoLuu();
        }

        private void NapToanVen()
        {
            List<UcCaiDat_DongToanVen> ds;
            try
            {
                ds = (new CongCuXmlBUS().LayDanhSachFile() ?? new List<ThongTinFileXml>())
                    .Where(x => x.Loai == LoaiDuLieuXml).Select(x => new UcCaiDat_DongToanVen(x)).ToList();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                ds = new List<UcCaiDat_DongToanVen>();
            }
            dgvToanVen.DataSource = ds;
            dgvToanVen.ClearSelection();
            int hopLe = ds.Count(x => x.HopLe == true);
            cardDuLieu.MoTaTieuDe = ds.Count == 0 ? "" : hopLe + "/" + ds.Count + " file hợp lệ";
            cardDuLieu.MauBieuTuong = hopLe == ds.Count ? Theme.Success : Theme.Danger;
        }

        private void CapNhatNutSaoLuu()
        {
            bool co = SaoLuuDangChon() != null;
            btnPhucHoi.Enabled = co;
            btnXoaSaoLuu.Enabled = co;
        }

        /// <summary>Tạo bản sao lưu mới; trả về đường dẫn file zip (null nếu lỗi).</summary>
        private string SaoLuuNgay()
        {
            string duongDan = null;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            bool ok;
            try
            {
                ok = ThucHien(() => { duongDan = new SaoLuuBUS().SaoLuu(); });
            }
            finally
            {
                Cursor.Current = cu;
            }
            if (!ok) return null;
            NapSaoLuu(duongDan);
            NapToanVen();
            ThongBao.ThanhCong("Đã sao lưu dữ liệu vào " + Path.GetFileName(duongDan) + ".");
            return duongDan;
        }

        private void PhucHoi()
        {
            ThongTinSaoLuu b = SaoLuuDangChon();
            if (b == null) return;
            if (!ThongBao.XacNhan("Phục hồi dữ liệu từ bản sao lưu \"" + b.TenFile + "\" (" + b.ThoiGian.ToString("dd/MM/yyyy HH:mm") + ")?\n"
                    + "Toàn bộ dữ liệu hiện tại (nhân viên, phân ca, chấm công, lương, tài khoản, cấu hình) sẽ bị thay thế. "
                    + "Nên bấm \"Sao lưu ngay\" trước nếu muốn giữ dữ liệu hiện tại.",
                    "Phục hồi dữ liệu", "Phục hồi", true)) return;
            ThucHienPhucHoi(b.DuongDan);
        }

        /// <summary>Phục hồi từ file zip (đã xác nhận) rồi nạp lại mọi thẻ. Trả về true nếu thành công.</summary>
        private bool ThucHienPhucHoi(string duongDanZip)
        {
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            bool ok;
            try
            {
                ok = ThucHien(() => new SaoLuuBUS().PhucHoi(duongDanZip), "Đã phục hồi dữ liệu từ " + Path.GetFileName(duongDanZip) + ".");
                if (ok) TaiLaiToanBo(duongDanZip);
            }
            finally
            {
                Cursor.Current = cu;
            }
            return ok;
        }

        private void XoaSaoLuu()
        {
            ThongTinSaoLuu b = SaoLuuDangChon();
            if (b == null) return;
            if (!ThongBao.XacNhan("Xóa bản sao lưu \"" + b.TenFile + "\"?\nFile sẽ bị xóa vĩnh viễn khỏi thư mục sao lưu, không thể khôi phục.",
                    "Xóa bản sao lưu", "Xóa", true)) return;
            ThucHienXoaSaoLuu(b.DuongDan);
        }

        /// <summary>Xóa file sao lưu (đã xác nhận) rồi chọn bản kế tiếp. Trả về true nếu đã xóa.</summary>
        private bool ThucHienXoaSaoLuu(string duongDanZip)
        {
            int viTri = _dsSaoLuu.FindIndex(x => string.Equals(x.DuongDan, duongDanZip, StringComparison.OrdinalIgnoreCase));
            if (!ThucHien(() => new SaoLuuBUS().Xoa(duongDanZip), "Đã xóa bản sao lưu " + Path.GetFileName(duongDanZip) + ".")) return false;
            List<ThongTinSaoLuu> conLai = _dsSaoLuu.Where(x => !string.Equals(x.DuongDan, duongDanZip, StringComparison.OrdinalIgnoreCase)).ToList();
            NapSaoLuu(conLai.Count == 0 ? null : conLai[Math.Max(0, Math.Min(viTri, conLai.Count - 1))].DuongDan);
            return true;
        }

        private void TaoLaiDuLieuMau()
        {
            if (!ThongBao.XacNhan("Tạo lại toàn bộ dữ liệu mẫu?\nNhân viên, bộ phận, ca làm, phân ca, chấm công, bảng lương, tài khoản và cấu hình hiện tại sẽ bị thay bằng dữ liệu mẫu.",
                    "Tạo lại dữ liệu mẫu", "Tiếp tục", true)) return;
            if (!ThongBao.XacNhan("Xác nhận lần cuối: dữ liệu hiện tại sẽ được sao lưu tự động rồi bị ghi đè.\nBạn chắc chắn muốn tạo lại dữ liệu mẫu?",
                    "Xác nhận lần 2", "Tạo lại dữ liệu mẫu", true)) return;
            ThucHienTaoDuLieuMau();
        }

        /// <summary>Sao lưu dữ liệu hiện tại rồi sinh lại dữ liệu mẫu (đã xác nhận hai lần). Trả về true nếu thành công.</summary>
        private bool ThucHienTaoDuLieuMau()
        {
            string banSaoLuu = null;
            Cursor cu = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            bool ok;
            try
            {
                ok = ThucHien(() =>
                {
                    banSaoLuu = new SaoLuuBUS().SaoLuu();
                    new DuLieuMauBUS().TaoDuLieuMau(DateTime.Today);
                });
                if (ok) TaiLaiToanBo(banSaoLuu);
            }
            finally
            {
                Cursor.Current = cu;
            }
            if (ok) ThongBao.ThanhCong("Đã tạo lại dữ liệu mẫu. Dữ liệu cũ được sao lưu vào " + Path.GetFileName(banSaoLuu) + ".");
            return ok;
        }

        private void MoThuMuc(string thuMuc, string chonFile)
        {
            try
            {
                UcCaiDat_TienIch.MoThuMuc(thuMuc, chonFile);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void dgvSaoLuu_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            CapNhatNutSaoLuu();
        }

        private void dgvSaoLuu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MoThuMuc(XmlDataContext.Current.ThuMucSaoLuu, DuongDanSaoLuuDangChon());
        }

        private void dgvSaoLuu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete) return;
            e.Handled = true;
            XoaSaoLuu();
        }

        private void dgvSaoLuu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colSlThoiGian.Index && e.Value is DateTime)
            {
                e.Value = ((DateTime)e.Value).ToString("dd/MM/yyyy HH:mm");
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colSlKichThuoc.Index && e.Value is long)
            {
                e.Value = UcCaiDat_TienIch.KichThuoc((long)e.Value);
                e.FormattingApplied = true;
            }
        }

        private void btnSaoLuuNgay_Click(object sender, EventArgs e)
        {
            SaoLuuNgay();
        }

        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            PhucHoi();
        }

        private void btnXoaSaoLuu_Click(object sender, EventArgs e)
        {
            XoaSaoLuu();
        }

        private void btnTaoDuLieuMau_Click(object sender, EventArgs e)
        {
            TaoLaiDuLieuMau();
        }

        private void btnMoThuMucSaoLuu_Click(object sender, EventArgs e)
        {
            MoThuMuc(XmlDataContext.Current.ThuMucSaoLuu, DuongDanSaoLuuDangChon());
        }

        private void btnMoThuMucDuLieu_Click(object sender, EventArgs e)
        {
            MoThuMuc(XmlDataContext.Current.ThuMucDuLieu, null);
        }

        #endregion
    }
}
