using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Bảng lương — chọn kỳ lương; tính/tính lại, chốt, mở khóa, đánh dấu đã thanh toán, xóa bảng lương tạm tính;
    /// lưới lương từng nhân viên kèm phiếu lương, cách tính và điều chỉnh thưởng/khấu trừ khác; in phiếu, bảng lương, xuất Excel.
    /// </summary>
    public partial class UcLuong : UcBase
    {
        /// <summary>Số tháng gần nhất (tính cả tháng hiện tại) luôn có trong danh sách kỳ lương.</summary>
        private const int SoThangGanDay = 12;

        /// <summary>Độ rộng màn hình (px) từ mức này trở lên dùng bố cục rộng.</summary>
        private const int NguongRong = 1500;

        private BangLuong _bang;
        private CauHinh _cauHinh;
        private bool _dangNap;
        private bool _dangNapDieuChinh;
        private bool _dangCanCachTinh;
        private bool _duocSua;
        private string _maDangHienThi;
        private int _rongCachTinh = -1;

        /// <summary>Khởi tạo màn hình (dữ liệu được nạp trong TaiDuLieu).</summary>
        public UcLuong()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            GridHelper.ApDung(dgvLuong);
            dgvLuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            GridHelper.DinhDangSo(colNgayCong, "#,##0.##");
            GridHelper.DinhDangSo(colGioTangCa, "#,##0.##");
            foreach (DataGridViewColumn c in new DataGridViewColumn[] { colLuongNgayCong, colTienTangCa, colPhuCap, colThuong, colThuNhap, colKhauTru, colThucLinh })
            {
                GridHelper.DinhDangTien(c);
            }
            colThucLinh.DefaultCellStyle.Font = Theme.FontBodyBold;
            GridHelper.ChipCot(dgvLuong, colLoaiHinh.Name, MauChipLoaiHinh);
            GridHelper.TrangThaiRong(dgvLuong, "Không có nhân viên phù hợp với từ khóa tìm kiếm");
            GridHelper.BatVeDemDoi(pnlCuonChiTiet);

            khungTimKiem.BieuTuong = Theme.Icon.TimKiem;
            btnTinhLuong.BieuTuong = Theme.Icon.Luong;
            btnChot.BieuTuong = Theme.Icon.Khoa;
            btnMoKhoa.BieuTuong = Theme.Icon.ChiaKhoa;
            btnThanhToan.BieuTuong = Theme.Icon.Dung;
            btnXoa.BieuTuong = Theme.Icon.Xoa;
            btnBaoCao.BieuTuong = Theme.Icon.BaoCao;
            btnLamMoi.BieuTuong = Theme.Icon.LamMoi;
            btnHoanTac.BieuTuong = Theme.Icon.LichSu;
            btnCapNhat.BieuTuong = Theme.Icon.Luu;
            cardBangLuong.BieuTuongTieuDe = Theme.Icon.DanhSach;
            cardChiTiet.BieuTuongTieuDe = Theme.Icon.Luong;

            statSoNhanVien.BieuTuong = Theme.Icon.NhanVien;
            statSoNhanVien.MauNhan = Theme.Info;
            statTongThuNhap.BieuTuong = Theme.Icon.TaiLen;
            statTongThuNhap.MauNhan = Theme.Success;
            statTongKhauTru.BieuTuong = Theme.Icon.TaiXuong;
            statTongKhauTru.MauNhan = Theme.Danger;
            statThucLinh.BieuTuong = Theme.Icon.Luong;
            statThucLinh.MauNhan = Theme.Primary;
            statTrungBinh.BieuTuong = Theme.Icon.BieuDo;
            statTrungBinh.MauNhan = Theme.Violet;

            thongDiepKhoa.BieuTuong = Theme.Icon.Khoa;
            thongDiepKhoa.MauNen = Theme.WarningSoft;
            thongDiepKhoa.MauChu = Theme.TronMau(Theme.Warning, Color.Black, 0.45F);
            khungTrong.BieuTuong = Theme.Icon.Luong;
            khungTrong.BieuTuongNut = Theme.Icon.Luong;

            ToolStripProfessionalRenderer veMenu = new ToolStripProfessionalRenderer(new UcLuong_BangMauMenu());
            veMenu.RoundedEdges = false;
            mnuBaoCao.Renderer = veMenu;
            mnuBaoCao.Font = Theme.FontBody;

            CanBoCuc();
            HienThiChiTiet(null);
        }

        /// <summary>Tiêu đề màn hình.</summary>
        public override string TieuDe
        {
            get { return "Bảng lương"; }
        }

        /// <summary>Mô tả ngắn của màn hình.</summary>
        public override string MoTa
        {
            get { return "Tính lương theo ngày công, tăng ca, thưởng và khấu trừ"; }
        }

        /// <summary>Nạp lại danh sách kỳ lương và bảng lương đang xem; giữ nguyên kỳ và nhân viên đang chọn.</summary>
        public override void TaiDuLieu()
        {
            UcLuong_KyLuong ky = KyDangChon();
            NapLai(ky == null ? 0 : ky.Thang, ky == null ? 0 : ky.Nam, MaDangChon());
        }

        /// <summary>Phím tắt: Ctrl+F tìm kiếm, F5 làm mới.</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F) && pnlVungChinh.Visible)
            {
                txtTimKiem.Focus();
                txtTimKiem.SelectAll();
                return true;
            }
            if (keyData == Keys.F5)
            {
                TaiDuLieu();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        #region Nạp dữ liệu

        /// <param name="thang">Tháng cần chọn; 0 = lần nạp đầu (chọn kỳ có bảng lương gần nhất).</param>
        private void NapLai(int thang, int nam, string maChon)
        {
            _duocSua = DuocSua(ChucNang.Luong);
            try
            {
                _cauHinh = new CauHinhBUS().Lay();
            }
            catch (Exception)
            {
                // Cấu hình chỉ dùng cho phần diễn giải "Cách tính": lỗi ở đây không chặn màn hình.
                _cauHinh = null;
            }

            List<BangLuong> ds = null;
            try
            {
                ds = new LuongBUS().LayDanhSachKyLuong();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            if (ds == null) ds = new List<BangLuong>();

            if (thang < 1 || thang > 12)
            {
                BangLuong ganNhat = ds.FirstOrDefault(b => b != null);
                thang = ganNhat != null ? ganNhat.Thang : DateTime.Today.Month;
                nam = ganNhat != null ? ganNhat.Nam : DateTime.Today.Year;
            }

            List<UcLuong_KyLuong> cacKy = TaoDanhSachKy(ds, thang, nam);
            _dangNap = true;
            try
            {
                cboKy.BeginUpdate();
                try
                {
                    cboKy.Items.Clear();
                    foreach (UcLuong_KyLuong k in cacKy) cboKy.Items.Add(k);
                }
                finally
                {
                    cboKy.EndUpdate();
                }
                int viTri = cacKy.FindIndex(k => k.Thang == thang && k.Nam == nam);
                cboKy.SelectedIndex = viTri >= 0 ? viTri : (cacKy.Count > 0 ? 0 : -1);
            }
            finally
            {
                _dangNap = false;
            }
            NapKy(maChon);
        }

        /// <summary>12 tháng gần nhất + mọi kỳ đã có bảng lương + kỳ đang chọn, mới nhất trước.</summary>
        private static List<UcLuong_KyLuong> TaoDanhSachKy(List<BangLuong> ds, int thangChon, int namChon)
        {
            Dictionary<int, BangLuong> theoKy = new Dictionary<int, BangLuong>();
            foreach (BangLuong b in ds)
            {
                if (b != null) theoKy[b.Nam * 100 + b.Thang] = b;
            }
            SortedSet<int> cacKhoa = new SortedSet<int>(theoKy.Keys);
            DateTime dauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            for (int i = 0; i < SoThangGanDay; i++)
            {
                DateTime d = dauThang.AddMonths(-i);
                cacKhoa.Add(d.Year * 100 + d.Month);
            }
            if (thangChon >= 1 && thangChon <= 12 && namChon > 0) cacKhoa.Add(namChon * 100 + thangChon);

            List<UcLuong_KyLuong> kq = new List<UcLuong_KyLuong>();
            foreach (int khoa in cacKhoa.Reverse())
            {
                BangLuong b;
                theoKy.TryGetValue(khoa, out b);
                kq.Add(new UcLuong_KyLuong(khoa % 100, khoa / 100, b));
            }
            return kq;
        }

        private void NapKy(string maChon)
        {
            UcLuong_KyLuong ky = KyDangChon();
            _bang = null;
            if (ky != null)
            {
                try
                {
                    _bang = new LuongBUS().LayBangLuong(ky.Thang, ky.Nam);
                }
                catch (Exception ex)
                {
                    ThongBao.Loi(ex);
                }
            }

            bool coBang = _bang != null;
            CapNhatTrangThai();
            if (!coBang)
            {
                HienThiTrong(ky);
                khungTrong.Visible = true;
                tlpChiSo.Visible = false;
                pnlVungChinh.Visible = false;
                _dangNap = true;
                try
                {
                    dgvLuong.DataSource = null;
                }
                finally
                {
                    _dangNap = false;
                }
                HienThiChiTiet(null);
                return;
            }

            tlpChiSo.Visible = true;
            pnlVungChinh.Visible = true;
            khungTrong.Visible = false;
            HienThiChiSo();
            Loc(maChon);
        }

        private void Loc(string maChon)
        {
            tmrTimKiem.Stop();
            List<UcLuong_DongLuong> ds = new List<UcLuong_DongLuong>();
            int tong = 0;
            if (_bang != null && _bang.ChiTiet != null)
            {
                string tuKhoa = QuyTac.BoDau(txtTimKiem.Text ?? "");
                foreach (ChiTietLuong ct in _bang.ChiTiet)
                {
                    if (ct == null) continue;
                    tong++;
                    if (tuKhoa.Length == 0 || Khop(ct, tuKhoa)) ds.Add(new UcLuong_DongLuong(ct));
                }
                ds.Sort((a, b) => string.Compare(a.MaNV, b.MaNV, StringComparison.OrdinalIgnoreCase));
            }

            _dangNap = true;
            try
            {
                dgvLuong.DataSource = ds;
                CanChinhCot();
                if (!ChonDong(maChon))
                {
                    if (ds.Count > 0) ChonDong(ds[0].MaNV);
                    else dgvLuong.ClearSelection();
                }
            }
            finally
            {
                _dangNap = false;
            }

            string tieuDe = _bang == null ? "Bảng lương" : "Bảng lương " + TenKy(_bang.Thang, _bang.Nam);
            cardBangLuong.TieuDe = tieuDe + " · " + (ds.Count == tong ? tong + " nhân viên" : ds.Count + "/" + tong + " nhân viên");
            HienThiChiTiet(DongDangChon());
        }

        private static bool Khop(ChiTietLuong ct, string tuKhoa)
        {
            return QuyTac.BoDau(ct.MaNV ?? "").Contains(tuKhoa)
                || QuyTac.BoDau(ct.HoTen ?? "").Contains(tuKhoa)
                || QuyTac.BoDau(ct.TenBoPhan ?? "").Contains(tuKhoa);
        }

        private UcLuong_KyLuong KyDangChon()
        {
            return cboKy.SelectedItem as UcLuong_KyLuong;
        }

        private UcLuong_DongLuong DongDangChon()
        {
            if (dgvLuong.SelectedRows.Count == 0) return null;
            return dgvLuong.SelectedRows[0].DataBoundItem as UcLuong_DongLuong;
        }

        private string MaDangChon()
        {
            UcLuong_DongLuong d = DongDangChon();
            return d == null ? null : d.MaNV;
        }

        private bool ChonDong(string ma)
        {
            if (string.IsNullOrEmpty(ma)) return false;
            foreach (DataGridViewRow r in dgvLuong.Rows)
            {
                UcLuong_DongLuong d = r.DataBoundItem as UcLuong_DongLuong;
                if (d == null || !string.Equals(d.MaNV, ma, StringComparison.OrdinalIgnoreCase)) continue;
                try
                {
                    dgvLuong.CurrentCell = r.Cells[colMaNV.Index];
                }
                catch (InvalidOperationException)
                {
                    // Lưới chưa sẵn sàng đổi ô hiện hành: vẫn đánh dấu dòng được chọn.
                }
                r.Selected = true;
                return true;
            }
            return false;
        }

        #endregion

        #region Hiển thị

        private void CapNhatTrangThai()
        {
            BangLuong b = _bang;
            string ten = b == null ? "Chưa tính" : b.TenTrangThai;
            Theme.ChipColors mau = b == null ? Theme.ChipXam : Theme.MauTrangThai(b.TrangThai);
            badgeTrangThai.Text = ten;
            badgeTrangThai.MauNen = mau.Nen;
            badgeTrangThai.MauChu = mau.Chu;
            badgeTrangThai.Width = TextRenderer.MeasureText(ten, badgeTrangThai.Font).Width + Theme.Scale(this, 24);
            string goiY = "Kỳ này chưa có bảng lương";
            if (b != null)
            {
                goiY = "Tính lúc " + b.NgayTinh.ToString("dd/MM/yyyy HH:mm");
                if (b.NgayChot.HasValue)
                    goiY += "\nChốt " + DinhDang.Ngay(b.NgayChot.Value) + (string.IsNullOrEmpty(b.NguoiChot) ? "" : " bởi " + b.NguoiChot);
            }
            toolTip.SetToolTip(badgeTrangThai, goiY);

            bool tamTinh = b != null && b.TrangThai == TrangThaiBangLuong.TamTinh;
            bool daChot = b != null && b.TrangThai == TrangThaiBangLuong.DaChot;
            flpNut.SuspendLayout();
            btnTinhLuong.Visible = _duocSua && (b == null || tamTinh);
            btnTinhLuong.Text = tamTinh ? "Tính lại" : "Tính lương";
            toolTip.SetToolTip(btnTinhLuong, tamTinh
                ? "Tính lại theo dữ liệu chấm công mới nhất (giữ thưởng khác, khấu trừ khác, ghi chú)"
                : "Tính bảng lương của kỳ đang chọn từ dữ liệu phân ca và chấm công");
            btnChot.Visible = _duocSua && tamTinh;
            btnXoa.Visible = _duocSua && tamTinh;
            btnMoKhoa.Visible = _duocSua && daChot && PhienDangNhap.LaQuanTri;
            btnThanhToan.Visible = _duocSua && daChot;
            btnBaoCao.Visible = b != null;
            flpNut.ResumeLayout(true);
        }

        private void HienThiChiSo()
        {
            BangLuong b = _bang;
            List<ChiTietLuong> ds = b.ChiTiet == null ? new List<ChiTietLuong>() : b.ChiTiet.Where(c => c != null).ToList();
            int soNV = ds.Count;
            int banTG = ds.Count(c => c.LoaiHinh == LoaiHinhLamViec.BanThoiGian);

            statSoNhanVien.GiaTri = soNV.ToString();
            statSoNhanVien.MoTa = (soNV - banTG) + " toàn TG · " + banTG + " bán TG";
            statTongThuNhap.GiaTri = DinhDang.Tien(b.TongThuNhap);
            statTongThuNhap.MoTa = "Tăng ca " + RutGon(ds.Sum(c => c.TienTangCa));
            statTongKhauTru.GiaTri = DinhDang.Tien(b.TongKhauTru);
            statTongKhauTru.MoTa = "Bảo hiểm " + RutGon(ds.Sum(c => c.BaoHiem));
            statThucLinh.GiaTri = DinhDang.Tien(b.TongThucLinh);
            statThucLinh.MoTa = b.NgayChot.HasValue && b.DaKhoa
                ? "Chốt " + DinhDang.Ngay(b.NgayChot.Value) + (string.IsNullOrEmpty(b.NguoiChot) ? "" : " · " + b.NguoiChot)
                : "Tính lúc " + b.NgayTinh.ToString("dd/MM HH:mm");
            statTrungBinh.GiaTri = soNV > 0 ? DinhDang.Tien(Math.Round(b.TongThucLinh / soNV, 0)) : "—";
            statTrungBinh.MoTa = soNV > 0 ? "Cao nhất " + RutGon(ds.Max(c => c.ThucLinh)) : "";
        }

        private void HienThiTrong(UcLuong_KyLuong ky)
        {
            string tenKy = ky == null ? "Kỳ này" : "Tháng " + ky.Thang.ToString("00") + "/" + ky.Nam;
            khungTrong.TieuDeTrong = tenKy + " chưa có bảng lương";
            khungTrong.ChuNut = "Tính lương ngay";
            if (!_duocSua || ky == null)
            {
                khungTrong.HienNut = false;
                khungTrong.MoTaTrong = "Bảng lương kỳ này chưa được lập. Liên hệ Kế toán hoặc Quản trị để tính lương.";
                return;
            }

            CanhBaoTinhLuong kt = null;
            try
            {
                kt = new LuongBUS().KiemTraTruocKhiTinh(ky.Thang, ky.Nam);
            }
            catch (Exception)
            {
                // Chỉ là thông tin gợi ý trên trạng thái trống.
            }
            if (kt != null && kt.SoNhanVienDuKien == 0)
            {
                khungTrong.HienNut = false;
                khungTrong.MoTaTrong = "Chưa có dữ liệu phân ca hay chấm công của " + TenKy(ky.Thang, ky.Nam)
                                       + " nên chưa thể tính lương. Hãy phân ca và chấm công trước.";
                return;
            }

            StringBuilder sb = new StringBuilder("Tổng hợp ngày công, giờ tăng ca, phụ cấp, thưởng và khấu trừ từ dữ liệu phân ca, chấm công của tháng.");
            if (kt != null)
            {
                sb.Append("\nDự kiến ").Append(kt.SoNhanVienDuKien).Append(" nhân viên");
                if (kt.SoCaChuaChamCong > 0) sb.Append(" · ").Append(kt.SoCaChuaChamCong).Append(" ca chưa chấm công");
                if (kt.SoCaChuaChamGioRa > 0) sb.Append(" · ").Append(kt.SoCaChuaChamGioRa).Append(" ca thiếu giờ ra");
                sb.Append('.');
            }
            khungTrong.HienNut = true;
            khungTrong.MoTaTrong = sb.ToString();
        }

        private void HienThiChiTiet(UcLuong_DongLuong d)
        {
            ChiTietLuong ct = d == null ? null : d.ChiTiet;
            bool co = ct != null;
            lblChonNhanVien.Visible = !co;
            pnlCuonChiTiet.Visible = co;
            if (!co)
            {
                _maDangHienThi = null;
                return;
            }

            bool nhanVienKhac = !string.Equals(_maDangHienThi, ct.MaNV, StringComparison.OrdinalIgnoreCase);
            _maDangHienThi = ct.MaNV;
            pnlCuonChiTiet.SuspendLayout();
            try
            {
                avatar.HoTen = ct.HoTen;
                avatar.MauNen = Theme.MauAvatar(ct.HoTen);
                lblHoTen.Text = ct.HoTen;
                lblMoTaNV.Text = NoiChuoi(" · ", ct.MaNV, ct.TenBoPhan, ct.TenLoaiHinh);
                toolTip.SetToolTip(lblHoTen, ct.HoTen);

                string bangChu = "";
                try
                {
                    bangChu = BaoCaoBUS.DocSoThanhChu(ct.ThucLinh);
                }
                catch (Exception)
                {
                    // Không đọc được số thành chữ: phiếu lương hiển thị "—".
                }
                phieuLuong.NapPhieu(ct, bangChu);

                string cachTinh;
                try
                {
                    cachTinh = LuongBUS.GiaiThichCongThuc(ct, _cauHinh ?? new CauHinhBUS().Lay());
                }
                catch (Exception ex)
                {
                    cachTinh = "Không lập được diễn giải cách tính: " + ex.Message;
                }
                txtCachTinh.Text = (cachTinh ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n").TrimEnd();
                _rongCachTinh = -1;
                CanChieuCaoCachTinh();
                HienThiDieuChinh(ct);
            }
            finally
            {
                pnlCuonChiTiet.ResumeLayout(true);
            }
            if (nhanVienKhac) pnlCuonChiTiet.AutoScrollPosition = Point.Empty;
        }

        private void HienThiDieuChinh(ChiTietLuong ct)
        {
            bool sua = CoTheDieuChinh();
            _dangNapDieuChinh = true;
            try
            {
                nudThuongKhac.Value = GioiHan(nudThuongKhac, ct.ThuongKhac);
                nudKhauTruKhac.Value = GioiHan(nudKhauTruKhac, ct.KhauTruKhac);
                txtGhiChu.Text = ct.GhiChu ?? "";
            }
            finally
            {
                _dangNapDieuChinh = false;
            }

            string lyDo = null;
            if (!_duocSua) lyDo = "Bạn chỉ có quyền xem bảng lương — không thể điều chỉnh.";
            else if (_bang != null && _bang.TrangThai == TrangThaiBangLuong.DaThanhToan) lyDo = "Bảng lương đã thanh toán — không thể điều chỉnh.";
            else if (_bang != null && _bang.DaKhoa) lyDo = "Bảng lương đã chốt — muốn điều chỉnh, Quản trị cần mở khóa trước.";

            tlpDieuChinh.SuspendLayout();
            thongDiepKhoa.Text = lyDo ?? "";
            thongDiepKhoa.Visible = lyDo != null;
            tlpDieuChinh.RowStyles[1].Height = lyDo != null ? Theme.Scale(this, 56) : 0F;
            khungThuongKhac.Enabled = sua;
            khungKhauTruKhac.Enabled = sua;
            khungGhiChu.Enabled = sua;
            btnHoanTac.Visible = sua;
            btnCapNhat.Visible = sua;
            tlpDieuChinh.RowStyles[6].Height = sua ? Theme.Scale(this, 46) : 0F;
            float cao = tlpDieuChinh.Padding.Vertical;
            foreach (RowStyle rs in tlpDieuChinh.RowStyles) cao += rs.Height;
            tlpDieuChinh.Height = (int)Math.Ceiling(cao);
            tlpDieuChinh.ResumeLayout(true);
            CapNhatNutCapNhat();
        }

        private bool CoTheDieuChinh()
        {
            return _duocSua && _bang != null && !_bang.DaKhoa;
        }

        private void CapNhatNutCapNhat()
        {
            UcLuong_DongLuong d = DongDangChon();
            bool thayDoi = d != null
                && (GiaTriDangNhap(nudThuongKhac) != d.ChiTiet.ThuongKhac
                    || GiaTriDangNhap(nudKhauTruKhac) != d.ChiTiet.KhauTruKhac
                    || !string.Equals(txtGhiChu.Text.Trim(), (d.ChiTiet.GhiChu ?? "").Trim(), StringComparison.Ordinal));
            bool sua = CoTheDieuChinh();
            btnCapNhat.Enabled = sua && thayDoi;
            btnHoanTac.Enabled = sua && thayDoi;
        }

        /// <summary>Đặt chiều cao khung "Cách tính" vừa đủ nội dung để chỉ vùng chi tiết cuộn (không cuộn lồng nhau).</summary>
        private void CanChieuCaoCachTinh()
        {
            if (_dangCanCachTinh) return;
            int rong = pnlKhungCachTinh.ClientSize.Width - pnlKhungCachTinh.Padding.Horizontal;
            if (rong <= 0 || rong == _rongCachTinh) return;
            _dangCanCachTinh = true;
            try
            {
                _rongCachTinh = rong;
                string chu = txtCachTinh.TextLength == 0 ? " " : txtCachTinh.Text;
                Size kt = TextRenderer.MeasureText(chu, txtCachTinh.Font, new Size(Math.Max(20, rong - Theme.Scale(this, 6)), int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix);
                int cao = lblCachTinh.Height + pnlCachTinh.Padding.Vertical + pnlKhungCachTinh.Padding.Vertical
                          + kt.Height + txtCachTinh.Font.Height / 2 + Theme.Scale(this, 4);
                if (pnlCachTinh.Height != cao) pnlCachTinh.Height = cao;
            }
            finally
            {
                _dangCanCachTinh = false;
            }
        }

        #endregion

        #region Thao tác bảng lương

        private void TinhLuong()
        {
            UcLuong_KyLuong ky = KyDangChon();
            if (ky == null || !_duocSua) return;
            int t = ky.Thang;
            int n = ky.Nam;
            string tenKy = TenKy(t, n);
            LuongBUS bus = new LuongBUS();
            CanhBaoTinhLuong kt;
            try
            {
                kt = bus.KiemTraTruocKhiTinh(t, n);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }

            if (kt != null && kt.DaTonTai && kt.TrangThaiHienTai.HasValue && kt.TrangThaiHienTai.Value != TrangThaiBangLuong.TamTinh)
            {
                bool daChot = kt.TrangThaiHienTai.Value == TrangThaiBangLuong.DaChot;
                ThongBao.CanhBao("Bảng lương " + tenKy + (daChot ? " đã chốt" : " đã thanh toán") + " — không thể tính lại."
                                 + (daChot && PhienDangNhap.LaQuanTri ? "\nHãy mở khóa bảng lương trước nếu cần tính lại." : ""));
                return;
            }

            if (kt != null && kt.CoCanhBao)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Dữ liệu " + tenKy + " còn những điểm cần lưu ý:");
                if (kt.ChiTiet != null)
                {
                    foreach (string dong in kt.ChiTiet) sb.AppendLine("• " + dong);
                }
                sb.AppendLine();
                sb.Append(kt.DaTonTai
                    ? "Vẫn tính lại bảng lương? Thưởng khác, khấu trừ khác và ghi chú đã nhập được giữ nguyên."
                    : "Vẫn tính lương cho " + kt.SoNhanVienDuKien + " nhân viên?");
                if (!ThongBao.XacNhan(sb.ToString(), "Kiểm tra trước khi tính lương", kt.DaTonTai ? "Vẫn tính lại" : "Vẫn tính lương", false)) return;
            }
            else if (kt != null && kt.DaTonTai)
            {
                if (!ThongBao.XacNhan("Tính lại bảng lương " + tenKy + " theo dữ liệu chấm công mới nhất?\n"
                                      + "Thưởng khác, khấu trừ khác và ghi chú đã nhập được giữ nguyên.",
                        "Tính lại bảng lương", "Tính lại", false)) return;
            }

            string maChon = MaDangChon();
            BangLuong kq = null;
            if (!ThucHien(() => kq = bus.TinhLuong(t, n))) return;
            NapLai(t, n, maChon);
            int soNV = kq != null && kq.ChiTiet != null ? kq.ChiTiet.Count : 0;
            ThongBao.ThanhCong("Đã tính lương " + tenKy + " cho " + soNV + " nhân viên.");
        }

        private void ChotBangLuong()
        {
            BangLuong b = _bang;
            if (b == null || !_duocSua || b.TrangThai != TrangThaiBangLuong.TamTinh) return;
            int t = b.Thang;
            int n = b.Nam;
            string tenKy = TenKy(t, n);
            string noiDung = "Chốt bảng lương " + tenKy + " (" + b.ChiTiet.Count + " nhân viên, tổng thực lĩnh " + DinhDang.Tien(b.TongThucLinh) + ")?\n\n"
                             + "Sau khi chốt, bảng lương bị khóa: không thể tính lại, điều chỉnh hay xóa. Chỉ Quản trị mới mở khóa được.";
            if (!ThongBao.XacNhan(noiDung, "Chốt bảng lương", "Chốt bảng lương", false)) return;
            string nguoiChot = PhienDangNhap.TenDangNhap;
            string maChon = MaDangChon();
            if (ThucHien(() => new LuongBUS().ChotBangLuong(t, n, nguoiChot), "Đã chốt bảng lương " + tenKy + "."))
                NapLai(t, n, maChon);
        }

        private void MoKhoaBangLuong()
        {
            BangLuong b = _bang;
            if (b == null || !_duocSua || !PhienDangNhap.LaQuanTri || b.TrangThai != TrangThaiBangLuong.DaChot) return;
            int t = b.Thang;
            int n = b.Nam;
            string tenKy = TenKy(t, n);
            string noiDung = "Mở khóa bảng lương " + tenKy + "?\n\nBảng lương trở về trạng thái Tạm tính để tính lại hoặc điều chỉnh; "
                             + "cần chốt lại trước khi đánh dấu đã thanh toán.";
            if (!ThongBao.XacNhan(noiDung, "Mở khóa bảng lương", "Mở khóa", true)) return;
            string maChon = MaDangChon();
            if (ThucHien(() => new LuongBUS().MoKhoaBangLuong(t, n), "Đã mở khóa bảng lương " + tenKy + " — trạng thái Tạm tính."))
                NapLai(t, n, maChon);
        }

        private void DanhDauDaThanhToan()
        {
            BangLuong b = _bang;
            if (b == null || !_duocSua || b.TrangThai != TrangThaiBangLuong.DaChot) return;
            int t = b.Thang;
            int n = b.Nam;
            string tenKy = TenKy(t, n);
            string noiDung = "Xác nhận đã chi trả lương " + tenKy + " cho " + b.ChiTiet.Count + " nhân viên (tổng thực lĩnh "
                             + DinhDang.Tien(b.TongThucLinh) + ")?\n\nSau khi đánh dấu đã thanh toán, bảng lương không thể mở khóa nữa.";
            if (!ThongBao.XacNhan(noiDung, "Đánh dấu đã thanh toán", "Đã thanh toán", false)) return;
            string maChon = MaDangChon();
            if (ThucHien(() => new LuongBUS().DanhDauDaThanhToan(t, n), "Đã đánh dấu bảng lương " + tenKy + " là đã thanh toán."))
                NapLai(t, n, maChon);
        }

        private void XoaBangLuong()
        {
            BangLuong b = _bang;
            if (b == null || !_duocSua || b.TrangThai != TrangThaiBangLuong.TamTinh) return;
            int t = b.Thang;
            int n = b.Nam;
            string tenKy = TenKy(t, n);
            string noiDung = "Xóa bảng lương tạm tính " + tenKy + " (" + b.ChiTiet.Count + " nhân viên)?\n\n"
                             + "Thưởng khác, khấu trừ khác và ghi chú đã nhập cũng bị xóa. Thao tác này không thể hoàn tác.";
            if (!ThongBao.XacNhan(noiDung, "Xóa bảng lương", "Xóa bảng lương", true)) return;
            if (ThucHien(() => new LuongBUS().XoaBangLuong(t, n), "Đã xóa bảng lương " + tenKy + "."))
                NapLai(t, n, null);
        }

        private void CapNhatDieuChinh()
        {
            UcLuong_DongLuong d = DongDangChon();
            BangLuong b = _bang;
            if (d == null || b == null || !CoTheDieuChinh()) return;
            ChiTietLuong ct = d.ChiTiet;
            int t = b.Thang;
            int n = b.Nam;
            decimal thuong = GiaTriDangNhap(nudThuongKhac);
            decimal khauTru = GiaTriDangNhap(nudKhauTruKhac);
            string ghiChu = txtGhiChu.Text.Trim();
            string maNV = ct.MaNV;
            if (ThucHien(() => new LuongBUS().CapNhatDieuChinh(t, n, maNV, thuong, khauTru, ghiChu),
                    "Đã cập nhật điều chỉnh lương của " + ct.HoTen + "."))
                NapLai(t, n, maNV);
        }

        private void BatDauDieuChinh()
        {
            if (!CoTheDieuChinh() || DongDangChon() == null) return;
            pnlCuonChiTiet.ScrollControlIntoView(tlpDieuChinh);
            nudThuongKhac.Focus();
            nudThuongKhac.Select(0, nudThuongKhac.Text.Length);
        }

        #endregion

        #region Báo cáo

        private void XemPhieuLuong()
        {
            UcLuong_DongLuong d = DongDangChon();
            BangLuong b = _bang;
            if (b == null) return;
            if (d == null)
            {
                ThongBao.ThongTin("Chọn một nhân viên trong bảng lương để xem phiếu lương.");
                return;
            }
            int t = b.Thang;
            int n = b.Nam;
            string maNV = d.MaNV;
            MoBaoCao("Phiếu lương " + d.HoTen + " – " + TenKy(t, n), () => new BaoCaoBUS().XuatPhieuLuong(t, n, maNV));
        }

        private void InTatCaPhieu()
        {
            BangLuong b = _bang;
            if (b == null) return;
            int t = b.Thang;
            int n = b.Nam;
            MoBaoCao("Phiếu lương " + TenKy(t, n) + " (" + b.ChiTiet.Count + " nhân viên)", () => new BaoCaoBUS().XuatPhieuLuongTatCa(t, n));
        }

        private void XemBangLuong()
        {
            BangLuong b = _bang;
            if (b == null) return;
            int t = b.Thang;
            int n = b.Nam;
            MoBaoCao("Bảng lương " + TenKy(t, n), () => new BaoCaoBUS().XuatBangLuong(t, n));
        }

        private void MoBaoCao(string tieuDe, Func<string> taoBaoCao)
        {
            string duongDan;
            try
            {
                duongDan = taoBaoCao();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            if (string.IsNullOrEmpty(duongDan)) return;
            using (FrmXemBaoCao f = new FrmXemBaoCao(tieuDe, duongDan))
            {
                f.ShowDialog(FindForm());
            }
        }

        private void XuatExcel()
        {
            BangLuong b = _bang;
            if (b == null) return;
            int t = b.Thang;
            int n = b.Nam;
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Xuất bảng lương " + TenKy(t, n) + " ra Excel";
                dlg.Filter = "Excel 2003 XML (*.xml)|*.xml";
                dlg.FileName = "BangLuong_" + t.ToString("00") + "-" + n + ".xml";
                dlg.OverwritePrompt = true;
                if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;
                string duongDan = dlg.FileName;
                ThucHien(() => new BaoCaoBUS().XuatExcelBangLuong(t, n, duongDan),
                    "Đã xuất bảng lương " + TenKy(t, n) + " ra " + Path.GetFileName(duongDan) + ".");
            }
        }

        #endregion

        #region Bố cục co giãn

        private void CanBoCuc()
        {
            bool rong = Width >= Theme.Scale(this, NguongRong);
            if (tlpNoiDung.ColumnStyles.Count > 1)
            {
                float w = Theme.Scale(this, rong ? 396 : 340);
                if (Math.Abs(tlpNoiDung.ColumnStyles[1].Width - w) > 0.5F) tlpNoiDung.ColumnStyles[1].Width = w;
            }
            DatViTriTimKiem();
        }

        /// <summary>Ô tìm kiếm nằm bên phải thanh tiêu đề của thẻ bảng lương.</summary>
        private void DatViTriTimKiem()
        {
            int w = Theme.Scale(this, Width >= Theme.Scale(this, NguongRong) ? 300 : 250);
            int caoTieuDe = Theme.Scale(this, cardBangLuong.ChieuCaoTieuDe);
            int lePhai = Math.Max(cardBangLuong.Padding.Right, Theme.Scale(this, 16));
            int h = khungTimKiem.Height;
            khungTimKiem.SetBounds(Math.Max(0, cardBangLuong.Width - lePhai - w), Math.Max(0, (caoTieuDe - h) / 2), w, h);
            txtTimKiem.GoiY = w >= Theme.Scale(this, 290) ? "Tìm theo mã, họ tên, bộ phận" : "Tìm mã, họ tên, bộ phận";
        }

        /// <summary>
        /// Ẩn bớt cột theo độ ưu tiên để lưới không có thanh cuộn ngang: cột thành phần thu nhập hiện đủ cả nhóm,
        /// nếu không đủ chỗ thì thay bằng một cột "Thu nhập".
        /// </summary>
        private void CanChinhCot()
        {
            int w = dgvLuong.ClientSize.Width - 2;
            int caoNoiDung = dgvLuong.ColumnHeadersHeight + dgvLuong.Rows.Count * dgvLuong.RowTemplate.Height;
            if (caoNoiDung > dgvLuong.ClientSize.Height) w -= SystemInformation.VerticalScrollBarWidth;
            if (w <= 0) return;

            colMaNV.Visible = true;
            colHoTen.Visible = true;
            int tong = colMaNV.MinimumWidth + colHoTen.MinimumWidth;
            tong = HienNeuVua(colThucLinh, tong, w);
            tong = HienNeuVua(colNgayCong, tong, w);
            tong = HienNeuVua(colKhauTru, tong, w);

            DataGridViewColumn[] nhomThuNhap = { colLuongNgayCong, colTienTangCa, colPhuCap, colThuong };
            int rongNhom = nhomThuNhap.Sum(c => c.MinimumWidth);
            bool hienNhom = tong + rongNhom <= w;
            foreach (DataGridViewColumn c in nhomThuNhap)
            {
                if (c.Visible != hienNhom) c.Visible = hienNhom;
            }
            if (hienNhom)
            {
                tong += rongNhom;
                if (colThuNhap.Visible) colThuNhap.Visible = false;
            }
            else
            {
                tong = HienNeuVua(colThuNhap, tong, w);
            }
            tong = HienNeuVua(colBoPhan, tong, w);
            tong = HienNeuVua(colGioTangCa, tong, w);
            tong = HienNeuVua(colLoaiHinh, tong, w);
            HienNeuVua(colGhiChu, tong, w);
        }

        private static int HienNeuVua(DataGridViewColumn cot, int tong, int rong)
        {
            bool vua = tong + cot.MinimumWidth <= rong;
            if (cot.Visible != vua) cot.Visible = vua;
            return vua ? tong + cot.MinimumWidth : tong;
        }

        #endregion

        #region Tiện ích

        private static string TenKy(int thang, int nam)
        {
            return "tháng " + thang.ToString("00") + "/" + nam;
        }

        private static string RutGon(decimal tien)
        {
            return ChartHelper.RutGonTien((double)tien);
        }

        private static string NoiChuoi(string ngan, params string[] cacPhan)
        {
            return string.Join(ngan, cacPhan.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()));
        }

        private static decimal GioiHan(NumericUpDown o, decimal giaTri)
        {
            return Math.Max(o.Minimum, Math.Min(o.Maximum, giaTri));
        }

        /// <summary>Giá trị đang gõ trong ô số (NumericUpDown chỉ cập nhật Value khi rời ô).</summary>
        private static decimal GiaTriDangNhap(NumericUpDown o)
        {
            decimal v;
            string chu = o.Text;
            if (!string.IsNullOrWhiteSpace(chu)
                && decimal.TryParse(chu, NumberStyles.Number, CultureInfo.CurrentCulture, out v))
                return GioiHan(o, Math.Round(v, 0));
            return o.Value;
        }

        private static Theme.ChipColors MauChipLoaiHinh(object giaTri)
        {
            string s = Convert.ToString(giaTri) ?? "";
            return s.IndexOf("Bán", StringComparison.OrdinalIgnoreCase) >= 0 ? Theme.ChipTim : Theme.ChipThongTin;
        }

        #endregion

        #region Sự kiện

        private void UcLuong_SizeChanged(object sender, EventArgs e)
        {
            CanBoCuc();
        }

        private void cardBangLuong_SizeChanged(object sender, EventArgs e)
        {
            DatViTriTimKiem();
        }

        private void dgvLuong_SizeChanged(object sender, EventArgs e)
        {
            CanChinhCot();
        }

        private void pnlKhungCachTinh_SizeChanged(object sender, EventArgs e)
        {
            CanChieuCaoCachTinh();
        }

        private void cboKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            NapKy(MaDangChon());
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            tmrTimKiem.Stop();
            tmrTimKiem.Start();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                Loc(MaDangChon());
            }
            else if (e.KeyCode == Keys.Escape && txtTimKiem.TextLength > 0)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                txtTimKiem.Clear();
            }
            else if (e.KeyCode == Keys.Down && dgvLuong.Rows.Count > 0)
            {
                e.Handled = true;
                dgvLuong.Focus();
            }
        }

        private void tmrTimKiem_Tick(object sender, EventArgs e)
        {
            tmrTimKiem.Stop();
            Loc(MaDangChon());
        }

        private void dgvLuong_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienThiChiTiet(DongDangChon());
        }

        private void dgvLuong_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (CoTheDieuChinh()) BatDauDieuChinh();
            else XemPhieuLuong();
        }

        private void dgvLuong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                if (CoTheDieuChinh()) BatDauDieuChinh();
                else XemPhieuLuong();
            }
            else if (e.KeyCode == Keys.Delete && _duocSua && _bang != null && _bang.TrangThai == TrangThaiBangLuong.TamTinh)
            {
                e.Handled = true;
                XoaBangLuong();
            }
        }

        private void dgvLuong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || !(e.Value is decimal)) return;
            DataGridViewColumn cot = dgvLuong.Columns[e.ColumnIndex];
            decimal v = (decimal)e.Value;
            if (v == 0 && cot != colThucLinh) e.CellStyle.ForeColor = Theme.TextMuted;
            else if (cot == colKhauTru) e.CellStyle.ForeColor = Theme.Danger;
        }

        private void DieuChinh_ThayDoi(object sender, EventArgs e)
        {
            if (_dangNapDieuChinh) return;
            CapNhatNutCapNhat();
        }

        private void ONhapDieuChinh_KeyUp(object sender, KeyEventArgs e)
        {
            if (_dangNapDieuChinh) return;
            CapNhatNutCapNhat();
        }

        private void ONhapDieuChinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnCapNhat.Visible && btnCapNhat.Enabled)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                CapNhatDieuChinh();
            }
            else if (e.KeyCode == Keys.Escape && btnHoanTac.Visible && btnHoanTac.Enabled)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnHoanTac_Click(sender, EventArgs.Empty);
            }
        }

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            TinhLuong();
        }

        private void khungTrong_HanhDong(object sender, EventArgs e)
        {
            TinhLuong();
        }

        private void btnChot_Click(object sender, EventArgs e)
        {
            ChotBangLuong();
        }

        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            MoKhoaBangLuong();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            DanhDauDaThanhToan();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            XoaBangLuong();
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            UcLuong_DongLuong d = DongDangChon();
            mnuPhieuLuong.Enabled = d != null;
            mnuPhieuLuong.Text = d == null ? "Phiếu lương nhân viên đang chọn" : "Phiếu lương " + d.HoTen + " (" + d.MaNV + ")";
            mnuBaoCao.Show(btnBaoCao, new Point(btnBaoCao.Width, btnBaoCao.Height + Theme.Scale(this, 4)), ToolStripDropDownDirection.BelowLeft);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
            ThongBao.ThongTin("Đã làm mới bảng lương.");
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            CapNhatDieuChinh();
        }

        private void btnHoanTac_Click(object sender, EventArgs e)
        {
            UcLuong_DongLuong d = DongDangChon();
            if (d != null) HienThiDieuChinh(d.ChiTiet);
        }

        private void mnuPhieuLuong_Click(object sender, EventArgs e)
        {
            XemPhieuLuong();
        }

        private void mnuInTatCa_Click(object sender, EventArgs e)
        {
            InTatCaPhieu();
        }

        private void mnuBangLuong_Click(object sender, EventArgs e)
        {
            XemBangLuong();
        }

        private void mnuXuatExcel_Click(object sender, EventArgs e)
        {
            XuatExcel();
        }

        #endregion
    }
}
