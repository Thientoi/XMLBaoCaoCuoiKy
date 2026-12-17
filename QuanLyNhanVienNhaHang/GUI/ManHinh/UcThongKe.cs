using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Thống kê &amp; báo cáo — ba nhóm Nhân sự / Chấm công &amp; giờ công / Lương (theo tháng chọn),
    /// kèm xem – in các báo cáo HTML: danh sách nhân viên, bảng chấm công và bảng lương của tháng.
    /// </summary>
    public partial class UcThongKe : UcBase
    {
        private const int TabNhanSu = 0;
        private const int TabChamCong = 1;
        private const int TabLuong = 2;

        /// <summary>Các tab đã có dữ liệu mới nhất (xoá khi đổi tháng hoặc khi màn hình được mở lại).</summary>
        private readonly HashSet<int> _tabDaNap = new HashSet<int>();

        /// <summary>true khi tháng đang chọn chưa có bảng lương — tab Lương hiện khung trống thay cho biểu đồ.</summary>
        private bool _luongTrong;

        /// <summary>Bỏ qua sự kiện đổi tháng khi chính màn hình đặt giá trị cho ô chọn tháng.</summary>
        private bool _dangDatThang;

        /// <summary>Khởi tạo màn hình (chưa nạp dữ liệu — dữ liệu được nạp trong <see cref="TaiDuLieu"/>).</summary>
        public UcThongKe()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            // Mặc định thống kê tháng trước (tháng gần nhất đã đủ dữ liệu chấm công / lương); cho chọn tới tháng hiện tại.
            DateTime dauThangNay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            _dangDatThang = true;
            dtpThang.MaxDate = dauThangNay.AddMonths(1).AddDays(-1);
            dtpThang.Value = dauThangNay.AddMonths(-1);
            _dangDatThang = false;

            btnDanhSachNV.BieuTuong = Theme.Icon.NhanVien;
            btnBangChamCong.BieuTuong = Theme.Icon.ChamCong;
            btnBangLuong.BieuTuong = Theme.Icon.Luong;
            khungLuongTrong.BieuTuong = Theme.Icon.Luong;
            khungLuongTrong.BieuTuongNut = Theme.Icon.MuiTenPhai;

            CauHinhTheChiSo();
            CauHinhTheBieuDo();
            HienTab(TabNhanSu);
        }

        public override string TieuDe
        {
            get { return "Thống kê & báo cáo"; }
        }

        public override string MoTa
        {
            get { return "Số lượng nhân viên, tình trạng làm việc, giờ công, tổng lương"; }
        }

        /// <summary>Nạp lại tab đang xem (gọi mỗi lần màn hình được hiển thị); các tab khác nạp khi được chọn.</summary>
        public override void TaiDuLieu()
        {
            CapNhatQuyen();
            _tabDaNap.Clear();
            HienTab(tabNhom.ChiSoChon);
            NapTabHienTai();
        }

        #region Cấu hình giao diện

        private void CauHinhTheChiSo()
        {
            UcThongKe_HoTro.KhaiBaoThe(statNsTong, Theme.Icon.NhanVien, Theme.Primary, "Tổng nhân viên", "Tổng NV");
            UcThongKe_HoTro.KhaiBaoThe(statNsDangLam, Theme.Icon.Dung, Theme.Success, "Đang làm việc", "Đang làm");
            UcThongKe_HoTro.KhaiBaoThe(statNsTamNghi, Theme.Icon.LichGio, Theme.Warning, "Tạm nghỉ");
            UcThongKe_HoTro.KhaiBaoThe(statNsDaNghi, Theme.Icon.DangXuat, Theme.Danger, "Đã nghỉ việc", "Đã nghỉ");

            UcThongKe_HoTro.KhaiBaoThe(statCcTongCa, Theme.Icon.PhanCa, Theme.Primary, "Tổng ca phân", "Tổng ca");
            UcThongKe_HoTro.KhaiBaoThe(statCcDungGio, Theme.Icon.Dung, Theme.Success, "Tỷ lệ đúng giờ", "Đúng giờ");
            UcThongKe_HoTro.KhaiBaoThe(statCcGioLam, Theme.Icon.LichGio, Theme.Info, "Tổng giờ làm", "Giờ làm");
            UcThongKe_HoTro.KhaiBaoThe(statCcTangCa, Theme.Icon.CaLam, Theme.Violet, "Giờ tăng ca", "Tăng ca");
            UcThongKe_HoTro.KhaiBaoThe(statCcDiMuon, Theme.Icon.CanhBao, Theme.Warning, "Đi muộn");
            UcThongKe_HoTro.KhaiBaoThe(statCcNghiKP, Theme.Icon.Huy, Theme.Danger, "Nghỉ không phép", "Nghỉ KP");

            UcThongKe_HoTro.KhaiBaoThe(statLgTongQuy, Theme.Icon.Luong, Theme.Primary, "Tổng quỹ lương", "Quỹ lương");
            UcThongKe_HoTro.KhaiBaoThe(statLgTrungBinh, Theme.Icon.NguoiDung, Theme.Info, "Lương trung bình", "Trung bình");
            UcThongKe_HoTro.KhaiBaoThe(statLgCaoNhat, Theme.Icon.BieuDo, Theme.Success, "Cao nhất");
            UcThongKe_HoTro.KhaiBaoThe(statLgBaoHiem, Theme.Icon.Khoa, Theme.Violet, "Tổng bảo hiểm", "Bảo hiểm");
        }

        private void CauHinhTheBieuDo()
        {
            cardNsBoPhan.BieuTuongTieuDe = Theme.Icon.BoPhan;
            cardNsTrangThai.BieuTuongTieuDe = Theme.Icon.NhanVien;
            cardNsGioiTinh.BieuTuongTieuDe = Theme.Icon.NguoiDung;
            cardNsLoaiHinh.BieuTuongTieuDe = Theme.Icon.CaLam;
            cardNsDoTuoi.BieuTuongTieuDe = Theme.Icon.BieuDo;
            cardNsThamNien.BieuTuongTieuDe = Theme.Icon.LichSu;
            cardCcTrangThai.BieuTuongTieuDe = Theme.Icon.ChamCong;
            cardCcBoPhan.BieuTuongTieuDe = Theme.Icon.BoPhan;
            cardCcTopMuon.BieuTuongTieuDe = Theme.Icon.CanhBao;
            cardCcTheoNgay.BieuTuongTieuDe = Theme.Icon.BieuDo;
            cardLgBoPhan.BieuTuongTieuDe = Theme.Icon.BoPhan;
            cardLgCoCau.BieuTuongTieuDe = Theme.Icon.Luong;
            cardLgXuHuong.BieuTuongTieuDe = Theme.Icon.BieuDo;
            foreach (Chart c in CacBieuDo()) ChartHelper.ApDung(c);
        }

        private IEnumerable<Chart> CacBieuDo()
        {
            return new[]
            {
                chartNsBoPhan, chartNsTrangThai, chartNsGioiTinh, chartNsLoaiHinh, chartNsDoTuoi, chartNsThamNien,
                chartCcTrangThai, chartCcBoPhan, chartCcTopMuon, chartCcTheoNgay,
                chartLgBoPhan, chartLgCoCau, chartLgXuHuong
            };
        }

        private IEnumerable<CardPanel> CacTheBieuDo()
        {
            return new[]
            {
                cardNsBoPhan, cardNsTrangThai, cardNsGioiTinh, cardNsLoaiHinh, cardNsDoTuoi, cardNsThamNien,
                cardCcTrangThai, cardCcBoPhan, cardCcTopMuon, cardCcTheoNgay,
                cardLgBoPhan, cardLgCoCau, cardLgXuHuong
            };
        }

        /// <summary>Ẩn báo cáo mà vai trò hiện tại không được dùng; nút "Mở Bảng lương" chỉ hiện khi có quyền.</summary>
        private void CapNhatQuyen()
        {
            btnDanhSachNV.Visible = PhienDangNhap.CoQuyen(ChucNang.NhanVien);
            btnBangChamCong.Visible = PhienDangNhap.CoQuyen(ChucNang.ChamCong);
            btnBangLuong.Visible = PhienDangNhap.CoQuyen(ChucNang.Luong);
            khungLuongTrong.HienNut = PhienDangNhap.CoQuyen(ChucNang.Luong);
        }

        /// <summary>Hiện nhóm thống kê theo tab (tab Lương: biểu đồ hoặc khung trống khi tháng chưa có bảng lương).</summary>
        private void HienTab(int tab)
        {
            pnlNoiDung.SuspendLayout();
            tlpNhanSu.Visible = tab == TabNhanSu;
            tlpChamCong.Visible = tab == TabChamCong;
            tlpLuong.Visible = tab == TabLuong && !_luongTrong;
            khungLuongTrong.Visible = tab == TabLuong && _luongTrong;
            pnlNoiDung.ResumeLayout(true);
        }

        /// <summary>Căn tiêu đề / biểu tượng các hàng thẻ chỉ số theo độ rộng hiện tại.</summary>
        private void CanChinhChiSo()
        {
            UcThongKe_HoTro.CanChinhHang(18F, statNsTong, statNsDangLam, statNsTamNghi, statNsDaNghi);
            UcThongKe_HoTro.CanChinhHang(18F, statCcTongCa, statCcDungGio, statCcGioLam, statCcTangCa, statCcDiMuon, statCcNghiKP);
            UcThongKe_HoTro.CanChinhHang(18F, statLgTongQuy, statLgTrungBinh, statLgCaoNhat, statLgBaoHiem);
        }

        /// <summary>Sau khi đổi kích thước: đặt lại chú giải biểu đồ tròn và mô tả tiêu đề thẻ.</summary>
        private void CanChinhBieuDo()
        {
            foreach (Chart c in CacBieuDo())
            {
                UcThongKe_HoTro.DatChuGiaiTron(c);
                CanTrucGiaTri(c);
            }
            UcThongKe_HoTro.CapNhatMoTaTieuDe(CacTheBieuDo().ToArray());
        }

        #endregion

        #region Nạp dữ liệu

        private void NapTabHienTai()
        {
            int tab = tabNhom.ChiSoChon;
            if (_tabDaNap.Contains(tab)) return;
            int thang = dtpThang.Value.Month;
            int nam = dtpThang.Value.Year;
            bool thanhCong;
            System.Windows.Forms.Cursor cu = System.Windows.Forms.Cursor.Current;
            System.Windows.Forms.Cursor.Current = Cursors.WaitCursor;
            try
            {
                if (tab == TabChamCong) thanhCong = NapChamCong(thang, nam);
                else if (tab == TabLuong) thanhCong = NapLuong(thang, nam);
                else thanhCong = NapNhanSu();
            }
            finally
            {
                System.Windows.Forms.Cursor.Current = cu;
            }
            if (thanhCong) _tabDaNap.Add(tab);
        }

        private bool NapNhanSu()
        {
            ThongKeNhanSu ns = null;
            if (!ThucHien(() => ns = new ThongKeBUS().LayThongKeNhanSu()) || ns == null) return false;

            // Các biểu đồ giới tính / loại hình / độ tuổi / thâm niên tính trên nhân viên còn làm việc (đang làm + tạm nghỉ).
            statNsTong.GiaTri = So(ns.TongSo);
            statNsTong.MoTa = "Còn làm việc " + So(ns.TongSo - ns.DaNghiViec) + " · tuổi TB " + ns.TuoiTrungBinh.ToString("0.#", DinhDang.VanHoa);
            statNsDangLam.GiaTri = So(ns.DangLam);
            statNsDangLam.MoTa = PhanTram(ns.DangLam, ns.TongSo) + " tổng số nhân viên";
            statNsDangLam.MauMoTa = Theme.Success;
            statNsTamNghi.GiaTri = So(ns.TamNghi);
            statNsTamNghi.MoTa = PhanTram(ns.TamNghi, ns.TongSo) + " tổng số nhân viên";
            statNsDaNghi.GiaTri = So(ns.DaNghiViec);
            statNsDaNghi.MoTa = PhanTram(ns.DaNghiViec, ns.TongSo) + " tổng số nhân viên";
            CanChinhChiSo();

            // Bộ phận: thanh ngang số người đang làm; rê chuột xem cả tổng số (kể cả tạm nghỉ / đã nghỉ).
            List<MucThongKe> boPhan = UcThongKe_HoTro.LocMuc(ns.TheoBoPhan);
            if (boPhan.Count == 0 || boPhan.Sum(m => m.GiaTri2) <= 0) ChartHelper.HienTrong(chartNsBoPhan, "Chưa có nhân viên");
            else
            {
                ChartHelper.VeCot(chartNsBoPhan, boPhan, "Đang làm", true);
                UcThongKe_HoTro.GanChuThich(chartNsBoPhan.Series[0], boPhan, true,
                    m => m.Nhan + "\nĐang làm: " + DinhDang.So(m.GiaTri) + "/" + DinhDang.So(m.GiaTri2) + " người");
                CanTrucGiaTri(chartNsBoPhan);
            }
            UcThongKe_HoTro.DatMoTaTieuDe(cardNsBoPhan, "người đang làm");

            VeTron(chartNsTrangThai, ns.TheoTrangThai, "Chưa có nhân viên");
            VeTron(chartNsGioiTinh, ns.TheoGioiTinh, "Chưa có nhân viên còn làm việc");
            VeTron(chartNsLoaiHinh, ns.TheoLoaiHinh, "Chưa có nhân viên còn làm việc");
            VeCotDon(chartNsDoTuoi, ns.TheoDoTuoi, "Nhân viên", "người", "Chưa có nhân viên còn làm việc");
            VeCotDon(chartNsThamNien, ns.TheoThamNien, "Nhân viên", "người", "Chưa có nhân viên còn làm việc");
            UcThongKe_HoTro.DatMoTaTieuDe(cardNsTrangThai, "tất cả nhân viên");
            UcThongKe_HoTro.DatMoTaTieuDe(cardNsGioiTinh, "còn làm việc");
            UcThongKe_HoTro.DatMoTaTieuDe(cardNsLoaiHinh, "còn làm việc");
            UcThongKe_HoTro.DatMoTaTieuDe(cardNsDoTuoi, "còn làm việc");
            UcThongKe_HoTro.DatMoTaTieuDe(cardNsThamNien, "còn làm việc");
            return true;
        }

        private bool NapChamCong(int thang, int nam)
        {
            ThongKeChamCong cc = null;
            if (!ThucHien(() => cc = new ThongKeBUS().LayThongKeChamCong(thang, nam)) || cc == null) return false;
            string ky = Ky(thang, nam);

            statCcTongCa.GiaTri = So(cc.TongCaPhan);
            statCcTongCa.MoTa = cc.SoCaChuaCham > 0 ? "Chưa chấm: " + So(cc.SoCaChuaCham) + " ca" : "Đã chấm đủ " + So(cc.SoCaDaCham) + " ca";
            statCcDungGio.GiaTri = cc.TyLeDungGio.ToString("0.#", DinhDang.VanHoa) + "%";
            statCcDungGio.MoTa = "Chuyên cần " + cc.TyLeChuyenCan.ToString("0.#", DinhDang.VanHoa) + "%";
            statCcDungGio.MauMoTa = Theme.Success;
            statCcGioLam.GiaTri = So(Math.Round(cc.TongGioLam)) + " giờ";
            int caDiLam = cc.SoCaDaCham - cc.NghiCoPhep - cc.NghiKhongPhep;
            statCcGioLam.MoTa = caDiLam > 0 ? "TB " + (cc.TongGioLam / caDiLam).ToString("0.#", DinhDang.VanHoa) + " giờ/ca" : "Tháng " + ky;
            statCcTangCa.GiaTri = So(Math.Round(cc.TongGioTangCa)) + " giờ";
            statCcTangCa.MoTa = cc.TongGioLam > 0
                ? (cc.TongGioTangCa * 100m / cc.TongGioLam).ToString("0.#", DinhDang.VanHoa) + "% giờ làm"
                : "Tháng " + ky;
            statCcDiMuon.GiaTri = So(cc.DiMuon);
            statCcDiMuon.MoTa = "Về sớm: " + So(cc.VeSom) + " lượt";
            statCcNghiKP.GiaTri = So(cc.NghiKhongPhep);
            statCcNghiKP.MoTa = "Có phép: " + So(cc.NghiCoPhep) + " ca";
            CanChinhChiSo();

            VeTron(chartCcTrangThai, cc.TheoTrangThai, "Tháng " + ky + " chưa có chấm công");

            List<MucThongKe> gioBoPhan = UcThongKe_HoTro.LocMuc(cc.GioLamTheoBoPhan);
            if (gioBoPhan.Sum(m => m.GiaTri + m.GiaTri2) <= 0) ChartHelper.HienTrong(chartCcBoPhan, "Chưa có giờ công trong tháng " + ky);
            else
            {
                ChartHelper.VeCot(chartCcBoPhan, gioBoPhan, "Giờ làm", false, "Tăng ca");
                // Chỉ ghi nhãn (làm tròn) cho giờ làm để nhãn hai cột cạnh nhau không chồng lên nhau.
                UcThongKe_HoTro.NhanSoTron(chartCcBoPhan.Series[0]);
                if (chartCcBoPhan.Series.Count > 1) UcThongKe_HoTro.TatNhan(chartCcBoPhan.Series[1]);
                UcThongKe_HoTro.TrucXGon(chartCcBoPhan, 1);
                CanTrucGiaTri(chartCcBoPhan);
                foreach (Series s in chartCcBoPhan.Series)
                {
                    UcThongKe_HoTro.GanChuThich(s, gioBoPhan, false,
                        m => m.Nhan + "\nGiờ làm: " + DinhDang.SoGio(m.GiaTri) + "\nTăng ca: " + DinhDang.SoGio(m.GiaTri2));
                }
            }
            UcThongKe_HoTro.DatMoTaTieuDe(cardCcBoPhan, "giờ · tháng " + ky);

            List<MucThongKe> top = UcThongKe_HoTro.LocMuc(cc.TopDiMuon).Where(m => m.GiaTri > 0).ToList();
            if (top.Count == 0) ChartHelper.HienTrong(chartCcTopMuon, "Không có ai đi muộn trong tháng " + ky);
            else
            {
                // Số dòng vừa chiều cao biểu đồ (~22px/dòng) để tên nhân viên không bị bỏ bớt.
                int soDong = Math.Max(3, Math.Min(top.Count, chartCcTopMuon.Height / Math.Max(1, Theme.Scale(this, 22))));
                List<MucThongKe> hien = top.Take(soDong).ToList();
                ChartHelper.VeCot(chartCcTopMuon, hien, "Số lần đi muộn", true);
                UcThongKe_HoTro.GanChuThich(chartCcTopMuon.Series[0], hien, true,
                    m => m.Nhan + "\nĐi muộn " + DinhDang.So(m.GiaTri) + " lần · tổng " + DinhDang.So(m.GiaTri2) + " phút");
                CanTrucGiaTri(chartCcTopMuon);
            }
            UcThongKe_HoTro.DatMoTaTieuDe(cardCcTopMuon, "số lần trong tháng");

            List<MucThongKe> theoNgay = UcThongKe_HoTro.LocMuc(cc.GioLamTheoNgay);
            if (theoNgay.Sum(m => m.GiaTri + m.GiaTri2) <= 0) ChartHelper.HienTrong(chartCcTheoNgay, "Chưa có giờ công trong tháng " + ky);
            else
            {
                // Trục chỉ ghi ngày ("01".."31"); ngày đầy đủ nằm trong chú thích khi rê chuột.
                List<MucThongKe> ve = theoNgay.Select(m => new MucThongKe(m.Ma, NgayTrongNhan(m.Nhan), m.GiaTri, m.GiaTri2)).ToList();
                ChartHelper.VeDuong(chartCcTheoNgay, ve, "Giờ làm", "Tăng ca");
                UcThongKe_HoTro.TrucXGon(chartCcTheoNgay, chartCcTheoNgay.Width >= Theme.Scale(this, 760) ? 1 : 2);
                CanTrucGiaTri(chartCcTheoNgay);
                foreach (Series s in chartCcTheoNgay.Series)
                {
                    if (!s.IsVisibleInLegend) continue;
                    UcThongKe_HoTro.GanChuThich(s, theoNgay, false,
                        m => m.Nhan + "/" + nam + "\nGiờ làm: " + DinhDang.SoGio(m.GiaTri) + "\nTăng ca: " + DinhDang.SoGio(m.GiaTri2));
                }
            }
            UcThongKe_HoTro.DatMoTaTieuDe(cardCcTheoNgay, "tháng " + ky);
            return true;
        }

        private bool NapLuong(int thang, int nam)
        {
            ThongKeLuong lg = null;
            List<MucThongKe> xuHuong = null;
            bool thanhCong = ThucHien(() =>
            {
                ThongKeBUS bus = new ThongKeBUS();
                lg = bus.LayThongKeLuong(thang, nam);
                xuHuong = bus.XuHuongQuyLuong(6, thang, nam);
            });
            if (!thanhCong || lg == null) return false;
            string ky = Ky(thang, nam);

            _luongTrong = !lg.CoDuLieu;
            if (_luongTrong)
            {
                khungLuongTrong.TieuDeTrong = "Tháng " + ky + " chưa có bảng lương";
                khungLuongTrong.MoTaTrong = PhienDangNhap.CoQuyen(ChucNang.Luong)
                    ? "Hãy tính lương tháng " + ky + " ở màn hình Bảng lương; quỹ lương, cơ cấu thu nhập và xu hướng sẽ hiển thị tại đây."
                    : "Bảng lương tháng " + ky + " chưa được tính. Vui lòng liên hệ kế toán hoặc quản lý.";
                HienTab(tabNhom.ChiSoChon);
                return true;
            }
            HienTab(tabNhom.ChiSoChon);

            statLgTongQuy.GiaTri = ChartHelper.RutGonTien((double)lg.TongThucLinh);
            statLgTongQuy.MoTa = So(lg.SoNhanVien) + " nhân viên" + (lg.TrangThai.HasValue ? " · " + lg.TrangThai.Value.Ten() : "");
            statLgTongQuy.MauMoTa = lg.TrangThai.HasValue ? Theme.MauTrangThai(lg.TrangThai.Value).Chu : Theme.TextMuted;
            statLgTrungBinh.GiaTri = ChartHelper.RutGonTien((double)lg.TrungBinh);
            statLgTrungBinh.MoTa = "Tổng thu nhập " + ChartHelper.RutGonTien((double)lg.TongThuNhap);
            statLgCaoNhat.GiaTri = ChartHelper.RutGonTien((double)lg.CaoNhat);
            statLgCaoNhat.MoTa = "Thấp nhất " + ChartHelper.RutGonTien((double)lg.ThapNhat);
            statLgBaoHiem.GiaTri = ChartHelper.RutGonTien((double)lg.TongBaoHiem);
            statLgBaoHiem.MoTa = "Tổng khấu trừ " + ChartHelper.RutGonTien((double)lg.TongKhauTru);
            CanChinhChiSo();

            List<MucThongKe> boPhan = UcThongKe_HoTro.LocMuc(lg.TheoBoPhan);
            if (boPhan.Sum(m => m.GiaTri) <= 0) ChartHelper.HienTrong(chartLgBoPhan, "Chưa có dữ liệu lương");
            else
            {
                ChartHelper.VeCot(chartLgBoPhan, boPhan, "Thực lĩnh", true);
                UcThongKe_HoTro.GanChuThich(chartLgBoPhan.Series[0], boPhan, true,
                    m => m.Nhan + "\nThực lĩnh: " + DinhDang.Tien(m.GiaTri) + "\n" + DinhDang.So(m.GiaTri2) + " nhân viên");
                CanTrucGiaTri(chartLgBoPhan);
            }
            UcThongKe_HoTro.DatMoTaTieuDe(cardLgBoPhan, "thực lĩnh · tháng " + ky);

            VeTron(chartLgCoCau, lg.CoCauThuNhap, "Chưa có dữ liệu thu nhập");
            UcThongKe_HoTro.DatMoTaTieuDe(cardLgCoCau, "tháng " + ky);

            List<MucThongKe> xu = UcThongKe_HoTro.LocMuc(xuHuong);
            if (xu.Sum(m => m.GiaTri) <= 0) ChartHelper.HienTrong(chartLgXuHuong, "Chưa có dữ liệu lương");
            else
            {
                // Nhãn trục hai dòng "T10\n2026" để chữ không bị thu nhỏ.
                List<MucThongKe> ve = xu.Select(m => new MucThongKe(m.Ma, NhanThang(m.Nhan), m.GiaTri, m.GiaTri2)).ToList();
                ChartHelper.VeCot(chartLgXuHuong, ve, "Quỹ lương", false);
                UcThongKe_HoTro.TrucXGon(chartLgXuHuong, 1);
                CanTrucGiaTri(chartLgXuHuong);
                // Tô đậm cột của tháng đang xem, các tháng khác nhạt hơn. Nhãn giá trị bỏ đơn vị (trục đã ghi "tr")
                // để các cột sát nhau không chồng nhãn; khung quá hẹp thì chỉ ghi nhãn tháng đang xem.
                string thangChon = Ky(thang, nam);
                int rongNhan = TextRenderer.MeasureText("888,8", Theme.FontSmall).Width + Theme.Scale(this, 10);
                bool ghiTatCa = chartLgXuHuong.Width * 0.8 / Math.Max(1, xu.Count) >= rongNhan;
                Series s = chartLgXuHuong.Series[0];
                for (int i = 0; i < s.Points.Count && i < xu.Count; i++)
                {
                    MucThongKe m = xu[i];
                    bool dangXem = m.Nhan == thangChon;
                    s.Points[i].Color = dangXem ? Theme.Primary : Theme.TronMau(Theme.Primary, Color.White, 0.55F);
                    s.Points[i].Label = m.GiaTri > 0 && (ghiTatCa || dangXem)
                        ? ChartHelper.RutGonTien((double)m.GiaTri).Replace(" tr", "")
                        : "";
                    s.Points[i].ToolTip = "Tháng " + m.Nhan + "\nQuỹ lương: " + (m.GiaTri > 0 ? DinhDang.Tien(m.GiaTri) : "chưa tính")
                                          + (m.GiaTri2 > 0 ? "\n" + DinhDang.So(m.GiaTri2) + " nhân viên" : "");
                }
            }
            UcThongKe_HoTro.DatMoTaTieuDe(cardLgXuHuong, "thực lĩnh");
            return true;
        }

        /// <summary>Vẽ biểu đồ vành khuyên và đặt chú giải theo khung; hiện thông điệp khi không có dữ liệu.</summary>
        private static void VeTron(Chart bieuDo, IList<MucThongKe> duLieu, string thongDiepTrong)
        {
            List<MucThongKe> ds = UcThongKe_HoTro.LocMuc(duLieu);
            if (ds.Sum(m => Math.Max(0, m.GiaTri)) <= 0)
            {
                ChartHelper.HienTrong(bieuDo, thongDiepTrong);
                return;
            }
            ChartHelper.VeTron(bieuDo, ds, true);
            UcThongKe_HoTro.DatChuGiaiTron(bieuDo);
        }

        /// <summary>Vẽ biểu đồ cột một chuỗi (nhãn số trên cột, trục X không xuống dòng).</summary>
        private static void VeCotDon(Chart bieuDo, IList<MucThongKe> duLieu, string tenSeries, string donVi, string thongDiepTrong)
        {
            List<MucThongKe> ds = UcThongKe_HoTro.LocMuc(duLieu);
            if (ds.Count == 0 || ds.Sum(m => m.GiaTri) <= 0)
            {
                ChartHelper.HienTrong(bieuDo, thongDiepTrong);
                return;
            }
            ChartHelper.VeCot(bieuDo, ds, tenSeries, false);
            UcThongKe_HoTro.TrucXGon(bieuDo, 1);
            CanTrucGiaTri(bieuDo);
            UcThongKe_HoTro.GanChuThich(bieuDo.Series[0], ds, false, m => m.Nhan + ": " + DinhDang.So(m.GiaTri) + " " + donVi);
        }

        private static string So(decimal so)
        {
            return so.ToString("#,##0", DinhDang.VanHoa);
        }

        private static string PhanTram(int phan, int tong)
        {
            return (tong > 0 ? Math.Round(phan * 100.0 / tong) : 0).ToString("0", DinhDang.VanHoa) + "%";
        }

        private static string Ky(int thang, int nam)
        {
            return thang.ToString("00") + "/" + nam;
        }

        /// <summary>Trục giá trị gọn theo loại biểu đồ (chừa chỗ cho nhãn số trên cột / cuối thanh).</summary>
        private static void CanTrucGiaTri(Chart bieuDo)
        {
            if (bieuDo == null || bieuDo.Series.Count == 0) return;
            SeriesChartType kieu = bieuDo.Series[bieuDo.Series.Count - 1].ChartType;
            if (kieu == SeriesChartType.Doughnut || kieu == SeriesChartType.Pie) return;
            double heSo = kieu == SeriesChartType.Bar ? 1.3 : (kieu == SeriesChartType.Column ? 1.18 : 1.1);
            UcThongKe_HoTro.TrucGiaTriGon(bieuDo, heSo);
        }

        /// <summary>"10/2026" → "T10\n2026" (nhãn trục hai dòng).</summary>
        private static string NhanThang(string thangNam)
        {
            if (string.IsNullOrEmpty(thangNam)) return "";
            string[] phan = thangNam.Split('/');
            int thang;
            return phan.Length == 2 && int.TryParse(phan[0], out thang) ? "T" + thang + "\n" + phan[1] : thangNam;
        }

        /// <summary>"05/10" → "05".</summary>
        private static string NgayTrongNhan(string nhan)
        {
            if (string.IsNullOrEmpty(nhan)) return "";
            int i = nhan.IndexOf('/');
            return i > 0 ? nhan.Substring(0, i) : nhan;
        }

        #endregion

        #region Báo cáo

        /// <summary>Xuất báo cáo HTML (con trỏ chờ trong lúc xuất) rồi mở cửa sổ xem / in.</summary>
        private void XemBaoCao(string tieuDe, Func<string> xuat)
        {
            string duongDan = null;
            System.Windows.Forms.Cursor cu = System.Windows.Forms.Cursor.Current;
            System.Windows.Forms.Cursor.Current = Cursors.WaitCursor;
            bool thanhCong;
            try
            {
                thanhCong = ThucHien(() => duongDan = xuat());
            }
            finally
            {
                System.Windows.Forms.Cursor.Current = cu;
            }
            if (!thanhCong || string.IsNullOrEmpty(duongDan)) return;
            using (FrmXemBaoCao f = new FrmXemBaoCao(tieuDe, duongDan))
            {
                f.ShowDialog(FindForm());
            }
        }

        private void btnDanhSachNV_Click(object sender, EventArgs e)
        {
            if (!PhienDangNhap.CoQuyen(ChucNang.NhanVien)) return;
            XemBaoCao("Danh sách nhân viên", () => new BaoCaoBUS().XuatDanhSachNhanVien());
        }

        private void btnBangChamCong_Click(object sender, EventArgs e)
        {
            if (!PhienDangNhap.CoQuyen(ChucNang.ChamCong)) return;
            int thang = dtpThang.Value.Month;
            int nam = dtpThang.Value.Year;
            XemBaoCao("Bảng chấm công tháng " + Ky(thang, nam), () => new BaoCaoBUS().XuatBangChamCongThang(thang, nam));
        }

        private void btnBangLuong_Click(object sender, EventArgs e)
        {
            if (!PhienDangNhap.CoQuyen(ChucNang.Luong)) return;
            int thang = dtpThang.Value.Month;
            int nam = dtpThang.Value.Year;
            XemBaoCao("Bảng lương tháng " + Ky(thang, nam), () => new BaoCaoBUS().XuatBangLuong(thang, nam));
        }

        #endregion

        #region Sự kiện

        private void tabNhom_ChiSoChonThayDoi(object sender, EventArgs e)
        {
            HienTab(tabNhom.ChiSoChon);
            NapTabHienTai();
        }

        private void dtpThang_ValueChanged(object sender, EventArgs e)
        {
            if (_dangDatThang) return;
            // Chờ người dùng bấm xong (ShowUpDown) rồi mới nạp lại.
            tmrThang.Stop();
            tmrThang.Start();
        }

        private void tmrThang_Tick(object sender, EventArgs e)
        {
            tmrThang.Stop();
            _tabDaNap.Remove(TabChamCong);
            _tabDaNap.Remove(TabLuong);
            NapTabHienTai();
        }

        private void khungLuongTrong_HanhDong(object sender, EventArgs e)
        {
            if (PhienDangNhap.CoQuyen(ChucNang.Luong)) ChuyenManHinh(ChucNang.Luong);
        }

        private void tlpChiSo_SizeChanged(object sender, EventArgs e)
        {
            if (!LaCheDoThietKe) CanChinhChiSo();
        }

        private void tlpBieuDo_SizeChanged(object sender, EventArgs e)
        {
            if (!LaCheDoThietKe) CanChinhBieuDo();
        }

        #endregion
    }
}
