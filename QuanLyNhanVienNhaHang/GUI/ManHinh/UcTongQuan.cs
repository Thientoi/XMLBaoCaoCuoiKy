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
    /// Màn hình: Tổng quan — lời chào và quy trình nghiệp vụ, năm chỉ số trong ngày, lịch làm việc hôm nay,
    /// nhân sự theo bộ phận, giờ công 7 ngày và (khi màn hình đủ rộng) sinh nhật trong tháng.
    /// </summary>
    public partial class UcTongQuan : UcBase
    {
        /// <summary>Một dòng của lưới "Lịch làm việc hôm nay" (chữ rút gọn để vừa màn hình 1366×768).</summary>
        internal sealed class DongLich
        {
            /// <summary>Khoá giữ dòng đang chọn sau khi nạp lại: "MaNV|TenCa".</summary>
            public string Khoa { get; set; }

            /// <summary>Tên ca rút gọn: "Sáng", "Chiều", "Tối".</summary>
            public string Ca { get; set; }

            /// <summary>Họ tên nhân viên.</summary>
            public string HoTen { get; set; }

            /// <summary>Tên bộ phận.</summary>
            public string BoPhan { get; set; }

            /// <summary>Giờ vào "HH:mm" (trống khi chưa chấm công).</summary>
            public string GioVao { get; set; }

            /// <summary>Trạng thái chấm công rút gọn: "Đúng giờ", "Đi muộn", "Chưa chấm"...</summary>
            public string TrangThai { get; set; }
        }

        /// <summary>Màu hiển thị của từng ca (theo tên ca rút gọn) để tô chip cột "Ca".</summary>
        private readonly Dictionary<string, Color> _mauCa = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Màu chip theo chữ trạng thái rút gọn.</summary>
        private readonly Dictionary<string, Theme.ChipColors> _mauTrangThai = new Dictionary<string, Theme.ChipColors>();

        /// <summary>null = chưa bố cục; true = màn hình rộng (hiện thêm thẻ sinh nhật).</summary>
        private bool? _cheDoRong;

        /// <summary>Khởi tạo màn hình tổng quan (chưa nạp dữ liệu — xem <see cref="TaiDuLieu"/>).</summary>
        public UcTongQuan()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            GridHelper.ApDung(dgvLich);
            GridHelper.CanGiua(colGioVao);
            GridHelper.ChipCot(dgvLich, "colCa", MauChipCa);
            GridHelper.ChipCot(dgvLich, "colTrangThai", MauChipTrangThai);
            GridHelper.TrangThaiRong(dgvLich, "Hôm nay chưa có lịch làm việc");
            GridHelper.ApDung(dgvSinhNhat);
            GridHelper.ChipCot(dgvSinhNhat, "colSnNgay", MauChipSinhNhat);
            GridHelper.TrangThaiRong(dgvSinhNhat, "Không có sinh nhật trong tháng");
            ChartHelper.ApDung(chartBoPhan);
            ChartHelper.ApDung(chartGioCong);

            lblXinChao.Font = Theme.FontTitle;
            cardLich.BieuTuongTieuDe = Theme.Icon.LichGio;
            cardBoPhan.BieuTuongTieuDe = Theme.Icon.BoPhan;
            cardGioCong.BieuTuongTieuDe = Theme.Icon.BieuDo;
            cardSinhNhat.BieuTuongTieuDe = Theme.Icon.NguoiDung;

            GanChucNang(btnBuocNhanVien, Theme.Icon.NhanVien, ChucNang.NhanVien);
            GanChucNang(btnBuocPhanCa, Theme.Icon.PhanCa, ChucNang.PhanCa);
            GanChucNang(btnBuocChamCong, Theme.Icon.ChamCong, ChucNang.ChamCong);
            GanChucNang(btnBuocTinhLuong, Theme.Icon.Luong, ChucNang.Luong);
            GanChucNang(btnBuocThongKe, Theme.Icon.ThongKe, ChucNang.ThongKe);

            // Mỗi thẻ có tiêu đề đầy đủ và tiêu đề ngắn (dùng khi thẻ hẹp, ví dụ 1366×768).
            UcThongKe_HoTro.KhaiBaoThe(statNhanVien, Theme.Icon.NhanVien, Theme.Primary, "Nhân viên đang làm", "Đang làm việc");
            UcThongKe_HoTro.KhaiBaoThe(statCaLam, Theme.Icon.CaLam, Theme.Info, "Ca làm hôm nay", "Ca hôm nay");
            UcThongKe_HoTro.KhaiBaoThe(statChamCong, Theme.Icon.ChamCong, Theme.Success, "Đã chấm công", "Chấm công");
            UcThongKe_HoTro.KhaiBaoThe(statDiMuon, Theme.Icon.LichGio, Theme.Warning, "Đi muộn hôm nay", "Đi muộn");
            UcThongKe_HoTro.KhaiBaoThe(statQuyLuong, Theme.Icon.Luong, Theme.Violet, "Quỹ lương tháng trước", "Quỹ lương");
            statNhanVien.Tag = ChucNang.NhanVien;
            statCaLam.Tag = ChucNang.PhanCa;
            statChamCong.Tag = ChucNang.ChamCong;
            statDiMuon.Tag = ChucNang.ChamCong;
            statQuyLuong.Tag = ChucNang.Luong;
        }

        public override string TieuDe
        {
            get { return "Tổng quan"; }
        }

        public override string MoTa
        {
            get { return "Tình hình nhân sự, ca làm và chấm công hôm nay"; }
        }

        /// <summary>Nạp lại số liệu của ngày hôm nay (gọi mỗi lần màn hình được hiển thị).</summary>
        public override void TaiDuLieu()
        {
            DateTime homNay = DateTime.Today;
            TongQuanHomNay tq = null;
            string tenNhaHang = null;
            bool thanhCong = ThucHien(() =>
            {
                tq = new ThongKeBUS().LayTongQuan(homNay);
                CauHinh cfg = new CauHinhBUS().Lay();
                if (cfg != null) tenNhaHang = cfg.TenNhaHang;
            });
            CapNhatQuyen();
            HienThiLoiChao(homNay, tenNhaHang);
            if (!thanhCong || tq == null) return;

            CapNhatBoCuc();
            HienThiChiSo(tq);
            HienThiLich(tq.LichHomNay ?? new List<DongChamCong>());
            HienThiBieuDo(tq);
            HienThiSinhNhat(tq.SinhNhatThangNay ?? new List<NhanVien>(), homNay);
        }

        #region Hiển thị

        private static void GanChucNang(RoundedButton nut, string bieuTuong, string chucNang)
        {
            nut.BieuTuong = bieuTuong;
            nut.Tag = chucNang;
        }

        private static bool CoQuyen(string chucNang)
        {
            return !string.IsNullOrEmpty(chucNang) && PhienDangNhap.CoQuyen(chucNang);
        }

        /// <summary>Chỉ cho bấm các bước quy trình / thẻ chỉ số mà tài khoản có quyền mở.</summary>
        private void CapNhatQuyen()
        {
            foreach (RoundedButton nut in new[] { btnBuocNhanVien, btnBuocPhanCa, btnBuocChamCong, btnBuocTinhLuong, btnBuocThongKe })
            {
                nut.Enabled = CoQuyen(nut.Tag as string);
            }
            foreach (StatCard the in new[] { statNhanVien, statCaLam, statChamCong, statDiMuon, statQuyLuong })
            {
                the.Cursor = CoQuyen(the.Tag as string) ? Cursors.Hand : Cursors.Default;
            }
        }

        private void HienThiLoiChao(DateTime homNay, string tenNhaHang)
        {
            string hoTen = PhienDangNhap.TaiKhoan != null ? PhienDangNhap.TaiKhoan.HoTen : null;
            if (string.IsNullOrWhiteSpace(hoTen)) hoTen = PhienDangNhap.TenDangNhap;
            lblXinChao.Text = string.IsNullOrWhiteSpace(hoTen) ? "Xin chào!" : "Xin chào, " + hoTen.Trim() + "!";
            string ngay = HienThi.TenThu(homNay.DayOfWeek) + ", " + DinhDang.Ngay(homNay);
            lblNgay.Text = string.IsNullOrWhiteSpace(tenNhaHang) ? ngay : ngay + " · " + tenNhaHang.Trim();
        }

        private void HienThiChiSo(TongQuanHomNay tq)
        {
            statNhanVien.GiaTri = tq.DangLam + "/" + tq.TongNhanVien;
            int khongLam = Math.Max(0, tq.TongNhanVien - tq.DangLam);
            statNhanVien.MoTa = khongLam > 0 ? khongLam + " người tạm nghỉ/đã nghỉ" : "Toàn bộ đang làm việc";

            statCaLam.GiaTri = tq.SoCaHomNay.ToString();
            statCaLam.MoTa = MoTaTheoCa(tq.LichHomNay);

            int tyLe = tq.SoCaHomNay > 0 ? (int)Math.Round(tq.SoDaChamCong * 100.0 / tq.SoCaHomNay) : 0;
            int chuaCham = Math.Max(0, tq.SoCaHomNay - tq.SoDaChamCong);
            statChamCong.GiaTri = tq.SoDaChamCong + "/" + tq.SoCaHomNay + " · " + tyLe + "%";
            statChamCong.MoTa = tq.SoCaHomNay == 0 ? "Hôm nay chưa có ca nào"
                : (chuaCham > 0 ? "Còn " + chuaCham + " ca chưa chấm công" : "Đã chấm công đủ các ca");

            statDiMuon.GiaTri = tq.SoDiMuon.ToString();
            // Tiêu đề có thể rút gọn thành "Đi muộn" nên dòng mô tả luôn bắt đầu bằng "Hôm nay".
            statDiMuon.MoTa = tq.SoNghi > 0 ? "Hôm nay · nghỉ " + tq.SoNghi + " ca" : "Hôm nay · không ai nghỉ";
            statDiMuon.MauMoTa = tq.SoNghi > 0 ? Theme.Warning : Theme.TextMuted;

            statQuyLuong.GiaTri = tq.QuyLuongThangTruoc > 0 ? ChartHelper.RutGonTien((double)tq.QuyLuongThangTruoc) : "Chưa tính";
            statQuyLuong.MoTa = "Tháng " + tq.ThangTruoc.ToString("00") + "/" + tq.NamTruoc;
            UcThongKe_HoTro.DoiTieuDe(statQuyLuong, "Quỹ lương tháng trước", "Quỹ lương T" + tq.ThangTruoc, "Quỹ lương");
            CanChinhChiSo();
        }

        /// <summary>"Sáng 9 · Chiều 10 · Tối 6" – số người theo từng ca trong lịch hôm nay.</summary>
        private static string MoTaTheoCa(IEnumerable<DongChamCong> lich)
        {
            if (lich == null) return "Chưa phân ca hôm nay";
            List<string> phan = lich.Where(d => !string.IsNullOrEmpty(d.TenCa))
                .GroupBy(d => d.TenCa)
                .Select(g => TenCaNgan(g.Key) + " " + g.Count())
                .ToList();
            return phan.Count == 0 ? "Chưa phân ca hôm nay" : string.Join(" · ", phan);
        }

        /// <summary>"Ca sáng" → "Sáng".</summary>
        private static string TenCaNgan(string tenCa)
        {
            string ten = (tenCa ?? "").Trim();
            if (ten.StartsWith("Ca ", StringComparison.OrdinalIgnoreCase) && ten.Length > 3)
            {
                ten = ten.Substring(3);
                ten = char.ToUpper(ten[0]) + ten.Substring(1);
            }
            return ten;
        }

        /// <summary>Tên trạng thái ngắn cho chip (cột hẹp ở 1366×768).</summary>
        private static string TenTrangThaiNgan(DongChamCong d)
        {
            if (!d.TrangThai.HasValue) return d.DaChamCong ? "Đã vào ca" : "Chưa chấm";
            switch (d.TrangThai.Value)
            {
                case TrangThaiChamCong.DungGio: return "Đúng giờ";
                case TrangThaiChamCong.DiMuon: return "Đi muộn";
                case TrangThaiChamCong.VeSom: return "Về sớm";
                case TrangThaiChamCong.DiMuonVeSom: return "Muộn, về sớm";
                case TrangThaiChamCong.NghiCoPhep: return "Nghỉ phép";
                case TrangThaiChamCong.NghiKhongPhep: return "Nghỉ KP";
                default: return d.TenTrangThai ?? "";
            }
        }

        private void HienThiLich(List<DongChamCong> lich)
        {
            string khoaChon = null;
            if (dgvLich.CurrentRow != null && dgvLich.CurrentRow.Selected)
            {
                DongLich dangChon = dgvLich.CurrentRow.DataBoundItem as DongLich;
                if (dangChon != null) khoaChon = dangChon.Khoa;
            }

            _mauCa.Clear();
            _mauTrangThai.Clear();
            List<DongLich> dong = new List<DongLich>();
            foreach (DongChamCong d in lich)
            {
                string ca = TenCaNgan(d.TenCa);
                if (ca.Length > 0 && !_mauCa.ContainsKey(ca)) _mauCa[ca] = Theme.MauTuHex(d.MauCa, Theme.Primary);
                string trangThai = TenTrangThaiNgan(d);
                if (!_mauTrangThai.ContainsKey(trangThai)) _mauTrangThai[trangThai] = Theme.MauTrangThai(d.TrangThai);
                dong.Add(new DongLich
                {
                    Khoa = d.MaNV + "|" + d.TenCa,
                    Ca = ca,
                    HoTen = d.HoTen,
                    BoPhan = d.TenBoPhan,
                    GioVao = d.GioVaoText,
                    TrangThai = trangThai
                });
            }

            dgvLich.DataSource = null;
            dgvLich.DataSource = dong;
            dgvLich.ClearSelection();
            if (khoaChon != null)
            {
                foreach (DataGridViewRow r in dgvLich.Rows)
                {
                    DongLich d = r.DataBoundItem as DongLich;
                    if (d == null || d.Khoa != khoaChon) continue;
                    dgvLich.CurrentCell = r.Cells[colNhanVien.Index];
                    r.Selected = true;
                    break;
                }
            }
            int daCham = lich.Count(d => d.DaChamCong);
            UcThongKe_HoTro.DatMoTaTieuDe(cardLich, lich.Count == 0 ? "" : daCham + "/" + lich.Count + " ca đã chấm công");
            CanCotLich();
        }

        private void HienThiBieuDo(TongQuanHomNay tq)
        {
            List<MucThongKe> boPhan = UcThongKe_HoTro.LocMuc(tq.NhanVienTheoBoPhan).Where(m => m.GiaTri > 0).ToList();
            if (boPhan.Count == 0) ChartHelper.HienTrong(chartBoPhan, "Chưa có nhân viên đang làm");
            else
            {
                ChartHelper.VeTron(chartBoPhan, boPhan, true);
                // Thẻ hẹp và cao: chú giải xuống dưới vòng tròn, xếp nhiều cột để không bị cắt chữ.
                UcThongKe_HoTro.DatChuGiaiTron(chartBoPhan);
            }

            // Nhãn trục X hai dòng chủ ý "T6\n27" (thứ + ngày) cho vừa cột hẹp; ngày đầy đủ nằm trong chú thích.
            List<MucThongKe> nguon = UcThongKe_HoTro.LocMuc(tq.GioCong7Ngay);
            DateTime ngayCuoi = tq.Ngay.Date;
            List<MucThongKe> gio = new List<MucThongKe>();
            List<string> ngayDayDu = new List<string>();
            for (int i = 0; i < nguon.Count; i++)
            {
                DateTime ngay = ngayCuoi.AddDays(i - (nguon.Count - 1));
                gio.Add(new MucThongKe(nguon[i].Ma, HienThi.TenThuNgan(ngay.DayOfWeek) + "\n" + ngay.ToString("dd"),
                                       nguon[i].GiaTri, nguon[i].GiaTri2));
                ngayDayDu.Add(HienThi.TenThu(ngay.DayOfWeek) + ", " + DinhDang.Ngay(ngay));
            }

            decimal tongGio = gio.Sum(m => m.GiaTri);
            if (gio.Sum(m => m.GiaTri + m.GiaTri2) <= 0) ChartHelper.HienTrong(chartGioCong, "Chưa có giờ công trong 7 ngày qua");
            else
            {
                ChartHelper.VeCot(chartGioCong, gio, "Giờ làm", false, "Tăng ca");
                // Cột hẹp, hai chuỗi: không ghi số trên cột (tránh chồng nhãn) — số liệu xem khi rê chuột.
                foreach (Series s in chartGioCong.Series)
                {
                    UcThongKe_HoTro.TatNhan(s);
                    for (int i = 0; i < s.Points.Count && i < gio.Count; i++)
                    {
                        s.Points[i].ToolTip = ngayDayDu[i] + "\nGiờ làm: " + DinhDang.SoGio(Math.Round(gio[i].GiaTri, 1))
                                              + "\nTăng ca: " + DinhDang.SoGio(Math.Round(gio[i].GiaTri2, 1));
                    }
                }
                UcThongKe_HoTro.TrucXGon(chartGioCong, 1);
                UcThongKe_HoTro.TrucGiaTriGon(chartGioCong, 1.05);
            }
            UcThongKe_HoTro.DatMoTaTieuDe(cardGioCong,
                tongGio > 0 ? "Tổng " + Math.Round(tongGio).ToString("#,##0", DinhDang.VanHoa) + " giờ" : "");
        }

        private void HienThiSinhNhat(List<NhanVien> danhSach, DateTime homNay)
        {
            var dong = danhSach.OrderBy(n => n.NgaySinh.Day).ThenBy(n => n.HoTen)
                .Select(n => new
                {
                    n.HoTen,
                    n.TenBoPhan,
                    Ngay = n.NgaySinh.ToString("dd/MM") + (n.NgaySinh.Day == homNay.Day ? " · Hôm nay" : "")
                })
                .ToList();
            dgvSinhNhat.DataSource = dong;
            dgvSinhNhat.ClearSelection();
            UcThongKe_HoTro.DatMoTaTieuDe(cardSinhNhat, dong.Count > 0 ? dong.Count + " người" : "");
        }

        /// <summary>Chip cột "Ca": nền nhạt và chữ đậm theo màu hiển thị của ca.</summary>
        private Theme.ChipColors MauChipCa(object giaTri)
        {
            string ten = giaTri as string;
            Color mau;
            if (string.IsNullOrEmpty(ten) || !_mauCa.TryGetValue(ten, out mau)) return Theme.ChipXam;
            return new Theme.ChipColors(Theme.TronMau(Color.White, mau, 0.16F), Theme.TronMau(mau, Color.Black, 0.22F));
        }

        /// <summary>Chip cột "Trạng thái" theo màu trạng thái chấm công.</summary>
        private Theme.ChipColors MauChipTrangThai(object giaTri)
        {
            string ten = giaTri as string;
            Theme.ChipColors mau;
            if (string.IsNullOrEmpty(ten) || !_mauTrangThai.TryGetValue(ten, out mau)) return Theme.ChipXam;
            return mau;
        }

        /// <summary>Chip ngày sinh: hôm nay (cam), sắp tới (xanh), đã qua (xám).</summary>
        private static Theme.ChipColors MauChipSinhNhat(object giaTri)
        {
            string s = giaTri as string;
            int ngay;
            if (string.IsNullOrEmpty(s) || s.Length < 2 || !int.TryParse(s.Substring(0, 2), out ngay)) return Theme.ChipXam;
            if (s.IndexOf("Hôm nay", StringComparison.Ordinal) >= 0) return Theme.ChipCam;
            return ngay > DateTime.Today.Day ? Theme.ChipThongTin : Theme.ChipXam;
        }

        #endregion

        #region Bố cục

        /// <summary>
        /// Màn hình rộng (≥ 1360px vùng nội dung): 4 cột 40/20/20/20 và hiện thẻ "Sinh nhật tháng này".
        /// Màn hình hẹp (1366×768): hai thẻ biểu đồ có độ rộng tối thiểu để tiêu đề / chú giải không bị cắt, lưới lấy phần còn lại.
        /// </summary>
        private void CapNhatBoCuc()
        {
            if (LaCheDoThietKe || tlpNoiDung.ColumnStyles.Count < 4) return;
            int w = tlpNoiDung.ClientSize.Width;
            if (w <= 0) return;
            bool rong = w >= Theme.Scale(this, 1360);

            tlpNoiDung.SuspendLayout();
            if (rong)
            {
                DatCot(0, SizeType.Percent, 40F);
                DatCot(1, SizeType.Percent, 20F);
                DatCot(2, SizeType.Percent, 20F);
                DatCot(3, SizeType.Percent, 20F);
            }
            else
            {
                DatCot(0, SizeType.Percent, 100F);
                DatCot(1, SizeType.Absolute, Math.Max(Theme.Scale(this, 268), (int)(w * 0.25F)));
                DatCot(2, SizeType.Absolute, Math.Max(Theme.Scale(this, 248), (int)(w * 0.23F)));
                DatCot(3, SizeType.Absolute, 0F);
            }
            if (!_cheDoRong.HasValue || _cheDoRong.Value != rong)
            {
                _cheDoRong = rong;
                cardGioCong.Margin = rong ? new Padding(0, 0, Theme.Scale(this, 12), 0) : Padding.Empty;
                cardSinhNhat.Visible = rong;
            }
            tlpNoiDung.ResumeLayout(true);

            UcThongKe_HoTro.DatChuGiaiTron(chartBoPhan);
            if (chartGioCong.Series.Count > 0) UcThongKe_HoTro.TrucGiaTriGon(chartGioCong, 1.05);
            UcThongKe_HoTro.CapNhatMoTaTieuDe(cardLich, cardBoPhan, cardGioCong, cardSinhNhat);
        }

        private void DatCot(int cot, SizeType kieu, float rong)
        {
            ColumnStyle cs = tlpNoiDung.ColumnStyles[cot];
            if (cs.SizeType != kieu) cs.SizeType = kieu;
            if (Math.Abs(cs.Width - rong) > 0.01F) cs.Width = rong;
        }

        /// <summary>Thẻ chỉ số: tiêu đề đầy đủ khi đủ chỗ, tiêu đề ngắn khi hẹp (không bao giờ cắt "…").</summary>
        private void CanChinhChiSo()
        {
            UcThongKe_HoTro.CanChinhHang(0F, statNhanVien, statCaLam, statChamCong, statDiMuon, statQuyLuong);
        }

        /// <summary>Lưới hẹp hơn tổng độ rộng tối thiểu các cột: ẩn cột "Bộ phận" (cột phụ) thay vì hiện thanh cuộn ngang.</summary>
        private void CanCotLich()
        {
            if (LaCheDoThietKe) return;
            int can = colCa.MinimumWidth + colNhanVien.MinimumWidth + colBoPhan.MinimumWidth + colGioVao.MinimumWidth
                      + colTrangThai.MinimumWidth + SystemInformation.VerticalScrollBarWidth + 2;
            bool hienBoPhan = dgvLich.ClientSize.Width >= can;
            if (colBoPhan.Visible != hienBoPhan) colBoPhan.Visible = hienBoPhan;
        }

        #endregion

        #region Sự kiện

        private void tlpNoiDung_SizeChanged(object sender, EventArgs e)
        {
            CapNhatBoCuc();
        }

        private void tlpChiSo_SizeChanged(object sender, EventArgs e)
        {
            if (!LaCheDoThietKe) CanChinhChiSo();
        }

        private void dgvLich_SizeChanged(object sender, EventArgs e)
        {
            CanCotLich();
        }

        private void NutChuyenManHinh_Click(object sender, EventArgs e)
        {
            Control c = sender as Control;
            string chucNang = c == null ? null : c.Tag as string;
            if (CoQuyen(chucNang)) ChuyenManHinh(chucNang);
        }

        private void dgvLich_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && CoQuyen(ChucNang.ChamCong)) ChuyenManHinh(ChucNang.ChamCong);
        }

        #endregion
    }
}
