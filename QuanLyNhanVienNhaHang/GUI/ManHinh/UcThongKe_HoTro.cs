using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Tiện ích dùng chung của màn hình Thống kê và Tổng quan: chọn tiêu đề / biểu tượng thẻ chỉ số và mô tả tiêu đề thẻ
    /// sao cho không bị cắt chữ ở 1366×768, và tinh chỉnh biểu đồ sau khi vẽ bằng <see cref="ChartHelper"/>
    /// (chú giải biểu đồ tròn theo khung, bỏ nhãn chồng nhau, chú thích khi rê chuột, trục X không xuống dòng).
    /// </summary>
    internal static class UcThongKe_HoTro
    {
        private const TextFormatFlags CoDo = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

        /// <summary>Biểu tượng và các phương án tiêu đề (dài → ngắn) của một thẻ chỉ số.</summary>
        private sealed class CauHinhThe
        {
            public string BieuTuong = "";
            public string[] TieuDe = new string[0];
        }

        private static readonly ConditionalWeakTable<StatCard, CauHinhThe> _the = new ConditionalWeakTable<StatCard, CauHinhThe>();
        private static readonly ConditionalWeakTable<CardPanel, string[]> _moTaThe = new ConditionalWeakTable<CardPanel, string[]>();

        #region Thẻ chỉ số

        /// <summary>
        /// Khai báo thẻ chỉ số: biểu tượng, màu nhấn và các phương án tiêu đề xếp từ đầy đủ đến ngắn gọn;
        /// <see cref="CanChinhHang"/> sẽ chọn phương án dài nhất còn vừa khung.
        /// </summary>
        public static void KhaiBaoThe(StatCard the, string bieuTuong, Color mauNhan, params string[] tieuDe)
        {
            if (the == null) return;
            CauHinhThe ch = _the.GetOrCreateValue(the);
            ch.BieuTuong = bieuTuong ?? "";
            if (tieuDe != null && tieuDe.Length > 0) ch.TieuDe = tieuDe;
            the.MauNhan = mauNhan;
            the.BieuTuong = ch.BieuTuong;
            if (ch.TieuDe.Length > 0) the.TieuDe = ch.TieuDe[0];
        }

        /// <summary>Đổi các phương án tiêu đề của thẻ (ví dụ tiêu đề có chứa tháng). Gọi <see cref="CanChinhHang"/> sau đó.</summary>
        public static void DoiTieuDe(StatCard the, params string[] tieuDe)
        {
            if (the == null || tieuDe == null || tieuDe.Length == 0) return;
            _the.GetOrCreateValue(the).TieuDe = tieuDe;
        }

        /// <summary>
        /// Căn chỉnh một hàng thẻ chỉ số: giữ biểu tượng khi mọi thẻ đều có tiêu đề vừa khung (và giá trị còn hiển thị
        /// từ cỡ <paramref name="coChuGiaTriToiThieu"/> trở lên, 0 = không xét), ngược lại bỏ biểu tượng cả hàng cho đồng đều
        /// để tiêu đề và giá trị có thêm chỗ. Mỗi thẻ nhận phương án tiêu đề dài nhất còn vừa.
        /// </summary>
        public static void CanChinhHang(float coChuGiaTriToiThieu, params StatCard[] hang)
        {
            if (hang == null || hang.Length == 0) return;
            bool giuBieuTuong = true;
            foreach (StatCard t in hang)
            {
                if (t == null || t.Width <= 0) continue;
                if (ChonTieuDe(t, true) == null || !GiaTriVua(t, true, coChuGiaTriToiThieu))
                {
                    giuBieuTuong = false;
                    break;
                }
            }
            foreach (StatCard t in hang)
            {
                CauHinhThe ch;
                if (t == null || !_the.TryGetValue(t, out ch) || ch.TieuDe.Length == 0) continue;
                string tieuDe = ChonTieuDe(t, giuBieuTuong) ?? ch.TieuDe[ch.TieuDe.Length - 1];
                string bieuTuong = giuBieuTuong ? ch.BieuTuong : "";
                if (t.TieuDe != tieuDe) t.TieuDe = tieuDe;
                if (t.BieuTuong != bieuTuong) t.BieuTuong = bieuTuong;
            }
        }

        /// <summary>Độ rộng vùng chữ của thẻ (trừ lề 18px hai bên và ô biểu tượng 44px + 8px như StatCard vẽ).</summary>
        private static int RongChu(StatCard t, bool coBieuTuong)
        {
            CauHinhThe ch;
            int rong = t.Width - 2 * Theme.Scale(t, 18);
            if (coBieuTuong && _the.TryGetValue(t, out ch) && ch.BieuTuong.Length > 0)
                rong -= Theme.Scale(t, 44) + Theme.Scale(t, 8);
            return rong;
        }

        private static string ChonTieuDe(StatCard t, bool coBieuTuong)
        {
            CauHinhThe ch;
            if (!_the.TryGetValue(t, out ch) || ch.TieuDe.Length == 0) return t.TieuDe;
            int rong = RongChu(t, coBieuTuong);
            foreach (string s in ch.TieuDe)
            {
                if (TextRenderer.MeasureText(s ?? "", Theme.FontBody, Size.Empty, CoDo).Width <= rong) return s;
            }
            return null;
        }

        private static bool GiaTriVua(StatCard t, bool coBieuTuong, float coChu)
        {
            if (coChu <= 0 || string.IsNullOrEmpty(t.GiaTri)) return true;
            using (Font f = new Font("Segoe UI Semibold", coChu))
            {
                return TextRenderer.MeasureText(t.GiaTri, f, Size.Empty, CoDo).Width <= RongChu(t, coBieuTuong);
            }
        }

        #endregion

        #region Mô tả tiêu đề thẻ

        /// <summary>
        /// Đặt dòng mô tả bên phải tiêu đề thẻ (CardPanel.MoTaTieuDe) — chỉ hiện khi tiêu đề vẫn còn đủ chỗ, không cắt chữ.
        /// Gọi lại <see cref="CapNhatMoTaTieuDe"/> khi thẻ đổi kích thước.
        /// </summary>
        public static void DatMoTaTieuDe(CardPanel the, string moTa)
        {
            if (the == null) return;
            _moTaThe.Remove(the);
            _moTaThe.Add(the, new[] { moTa ?? "" });
            ApMoTa(the);
        }

        /// <summary>Tính lại mô tả tiêu đề của các thẻ sau khi đổi kích thước.</summary>
        public static void CapNhatMoTaTieuDe(params CardPanel[] cacThe)
        {
            if (cacThe == null) return;
            foreach (CardPanel c in cacThe) ApMoTa(c);
        }

        private static void ApMoTa(CardPanel the)
        {
            string[] o;
            if (the == null || !_moTaThe.TryGetValue(the, out o)) return;
            string moTa = o[0];
            string ketQua = "";
            if (moTa.Length > 0 && the.Width > 0)
            {
                int x = Math.Max(the.Padding.Left, Theme.Scale(the, 16));
                if (!string.IsNullOrEmpty(the.BieuTuongTieuDe)) x += Theme.Scale(the, 28) + Theme.Scale(the, 10);
                int lePhai = Math.Max(the.Padding.Right, Theme.Scale(the, 16));
                int rongMoTa = TextRenderer.MeasureText(moTa, Theme.FontSmall).Width + Theme.Scale(the, 4);
                int canTieuDe = TextRenderer.MeasureText(the.TieuDe ?? "", Theme.FontHeader).Width;
                if (x + canTieuDe + Theme.Scale(the, 8) + rongMoTa + lePhai <= the.Width) ketQua = moTa;
            }
            if (the.MoTaTieuDe != ketQua) the.MoTaTieuDe = ketQua;
        }

        #endregion

        #region Biểu đồ

        /// <summary>
        /// Đặt chú giải của biểu đồ tròn theo khung: bên phải khi khung ngang đủ rộng, ngược lại xuống dưới và xếp nhiều cột
        /// (tránh cắt chữ "Phục vụ (…" ở thẻ hẹp).
        /// </summary>
        public static void DatChuGiaiTron(Chart c)
        {
            if (c == null || c.Legends.Count == 0 || c.Series.Count == 0) return;
            Series s = c.Series[0];
            if (s.ChartType != SeriesChartType.Doughnut && s.ChartType != SeriesChartType.Pie) return;
            Legend l = c.Legends[0];
            if (!l.Enabled) return;

            // Tag giữ chú giải đầy đủ "Tên (số)" do ChartHelper.VeTron đặt, để có thể quay lại khi khung rộng ra.
            int rongChuGiai = 0;
            foreach (DataPoint p in s.Points)
            {
                if (p.Tag == null) p.Tag = p.LegendText ?? "";
                rongChuGiai = Math.Max(rongChuGiai, TextRenderer.MeasureText((string)p.Tag, Theme.FontSmall).Width);
            }
            rongChuGiai += Theme.Scale(c, 34);
            bool benPhai = c.Width >= c.Height * 1.4 && c.Width - rongChuGiai >= Theme.Scale(c, 120);

            // Chú giải dưới: một cột nếu đủ cao, hai cột nếu đủ rộng; không thì chỉ ghi tên (số liệu xem khi rê chuột).
            int caoDong = TextRenderer.MeasureText("Ag", Theme.FontSmall).Height + Theme.Scale(c, 4);
            bool motCotVua = s.Points.Count * caoDong + Theme.Scale(c, 16) <= c.Height * 0.42;
            bool haiCotVua = 2 * rongChuGiai + Theme.Scale(c, 16) <= c.Width;
            bool chiTen = !benPhai && !motCotVua && !haiCotVua;
            foreach (DataPoint p in s.Points)
            {
                string ten = chiTen ? (p.AxisLabel ?? "") : (string)p.Tag;
                if (p.LegendText != ten) p.LegendText = ten;
            }

            l.Docking = benPhai ? Docking.Right : Docking.Bottom;
            l.Alignment = StringAlignment.Center;
            l.LegendStyle = benPhai ? LegendStyle.Column : LegendStyle.Table;
            l.TableStyle = LegendTableStyle.Wide;
            // Chú giải dưới được phép cao tới 60% khung để không phải ẩn mục cuối thành "• • •".
            float canCao = 100F * (s.Points.Count * caoDong + Theme.Scale(c, 16)) / Math.Max(1, c.Height);
            l.MaximumAutoSize = benPhai ? 60F : Math.Min(60F, Math.Max(45F, canCao));
        }

        /// <summary>Tắt nhãn giá trị trên mọi điểm của chuỗi (chú thích khi rê chuột vẫn giữ).</summary>
        public static void TatNhan(Series s)
        {
            if (s == null) return;
            s.IsValueShownAsLabel = false;
            foreach (DataPoint p in s.Points)
            {
                p.IsValueShownAsLabel = false;
                p.Label = "";
            }
        }

        /// <summary>Nhãn số làm tròn (không phần lẻ) cho chuỗi; điểm bằng 0 không ghi nhãn.</summary>
        public static void NhanSoTron(Series s)
        {
            if (s == null) return;
            foreach (DataPoint p in s.Points)
            {
                double v = p.YValues.Length > 0 ? p.YValues[0] : 0;
                p.Label = Math.Abs(v) < 0.5 ? "" : Math.Round(v).ToString("#,##0", DinhDang.VanHoa);
            }
        }

        /// <summary>
        /// Trục X chỉ được thu nhỏ chữ (không tự xuống dòng / so le) với khoảng nhãn cố định
        /// — dùng cho nhãn ngắn hoặc nhãn có xuống dòng chủ ý ("T6\n27").
        /// </summary>
        public static void TrucXGon(Chart c, double khoang)
        {
            if (c == null || c.ChartAreas.Count == 0) return;
            Axis x = c.ChartAreas[0].AxisX;
            x.IsLabelAutoFit = true;
            x.LabelAutoFitStyle = LabelAutoFitStyles.DecreaseFont;
            x.LabelAutoFitMinFontSize = 7;
            x.Interval = khoang;
        }

        /// <summary>
        /// Trục giá trị gọn: số vạch chia vừa kích thước biểu đồ (~40px mỗi nhãn dọc, ~70px mỗi nhãn ngang), bước "đẹp"
        /// (1 – 2 – 2,5 – 5 × 10ⁿ) và chừa khoảng phía trên (<paramref name="heSoDuPhong"/>) để nhãn số trên cột không đè lên cột.
        /// </summary>
        public static void TrucGiaTriGon(Chart c, double heSoDuPhong)
        {
            if (c == null || c.ChartAreas.Count == 0 || c.Series.Count == 0) return;
            double lonNhat = 0;
            bool ngang = false;
            foreach (Series s in c.Series)
            {
                if (s.ChartType == SeriesChartType.Bar) ngang = true;
                foreach (DataPoint p in s.Points)
                {
                    if (p.YValues.Length > 0) lonNhat = Math.Max(lonNhat, p.YValues[0]);
                }
            }
            Axis y = c.ChartAreas[0].AxisY;
            if (lonNhat <= 0)
            {
                y.Maximum = double.NaN;
                y.Interval = 0;
                return;
            }
            int doDai = ngang ? c.Width : c.Height;
            int soNhan = Math.Max(2, Math.Min(6, doDai / Math.Max(1, Theme.Scale(c, ngang ? 70 : 40))));
            double tran = lonNhat * Math.Max(1.0, heSoDuPhong);
            double buoc = BuocDep(tran / soNhan);
            y.Minimum = 0;
            y.Interval = buoc;
            y.Maximum = Math.Ceiling(tran / buoc) * buoc;
            y.LabelAutoFitStyle = LabelAutoFitStyles.DecreaseFont;
        }

        /// <summary>Làm tròn lên bước chia "đẹp": 1, 2, 2,5, 5 × 10ⁿ (tối thiểu 1).</summary>
        private static double BuocDep(double tho)
        {
            if (tho <= 1) return 1;
            double mu = Math.Pow(10, Math.Floor(Math.Log10(tho)));
            foreach (double h in new[] { 1, 2, 2.5, 5 })
            {
                if (h * mu >= tho) return h * mu;
            }
            return 10 * mu;
        }

        /// <summary>
        /// Gán chú thích rê chuột cho từng điểm của chuỗi vẽ bằng ChartHelper.VeCot / VeDuong.
        /// VeCot dạng thanh ngang đảo thứ tự điểm — khi đó truyền <paramref name="daoNguoc"/> = true.
        /// </summary>
        public static void GanChuThich(Series s, IList<MucThongKe> duLieu, bool daoNguoc, Func<MucThongKe, string> taoChuThich)
        {
            if (s == null || duLieu == null || taoChuThich == null) return;
            int n = Math.Min(s.Points.Count, duLieu.Count);
            for (int i = 0; i < n; i++)
            {
                MucThongKe m = duLieu[daoNguoc ? duLieu.Count - 1 - i : i];
                if (m != null) s.Points[i].ToolTip = taoChuThich(m);
            }
        }

        /// <summary>Danh sách mục thống kê khác null (rỗng khi nguồn null).</summary>
        public static List<MucThongKe> LocMuc(IEnumerable<MucThongKe> nguon)
        {
            return nguon == null ? new List<MucThongKe>() : nguon.Where(m => m != null).ToList();
        }

        #endregion
    }
}
