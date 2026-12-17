using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI;

namespace QuanLyNhanVienNhaHang
{
    internal static class Program
    {
        /// <summary>
        /// Điểm vào ứng dụng. Luồng: khởi tạo ngữ cảnh XML → đảm bảo dữ liệu ban đầu →
        /// kiểm tra toàn vẹn XSD → Đăng nhập → Cửa sổ chính (đăng xuất thì quay lại đăng nhập).
        /// </summary>
        [STAThread]
        private static void Main()
        {
            var vi = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = vi;
            Thread.CurrentThread.CurrentUICulture = vi;
            CultureInfo.DefaultThreadCurrentCulture = vi;
            CultureInfo.DefaultThreadCurrentUICulture = vi;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => XuLyLoiChung(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => XuLyLoiChung(e.ExceptionObject as Exception);

            try
            {
                XmlDataContext.KhoiTao(AppDomain.CurrentDomain.BaseDirectory);
                DuLieuMauBUS.DamBaoDuLieuBanDau();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi tạo dữ liệu XML:\n\n" + ex.Message, "Lỗi khởi động",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CanhBaoToanVenDuLieu();

            while (true)
            {
                using (var dangNhap = new FrmDangNhap())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK) return;
                }
                DeNghiLamMoiDuLieuMau();

                bool dangXuat;
                using (var chinh = new FrmMain())
                {
                    Application.Run(chinh);
                    dangXuat = chinh.DangXuat;
                }

                PhienDangNhap.KetThuc();
                if (!dangXuat) return;
            }
        }

        /// <summary>Kiểm tra mọi file dữ liệu theo XSD khi khởi động; có lỗi thì cảnh báo (vẫn cho chạy tiếp).</summary>
        private static void CanhBaoToanVenDuLieu()
        {
            Dictionary<string, List<LoiXml>> loi;
            try
            {
                loi = XmlDataContext.Current.KiemTraToanBo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (loi.Count == 0) return;

            var sb = new StringBuilder("Một số file dữ liệu không hợp lệ theo lược đồ XSD:\n");
            foreach (KeyValuePair<string, List<LoiXml>> muc in loi)
            {
                sb.AppendLine();
                sb.AppendLine("• " + muc.Key + " (" + muc.Value.Count + " lỗi)");
                foreach (LoiXml l in muc.Value.Take(3)) sb.AppendLine("    - " + l);
            }
            sb.AppendLine();
            sb.Append("Bạn có thể kiểm tra chi tiết và sửa trong màn hình \"Công cụ XML\" hoặc phục hồi từ bản sao lưu.");
            MessageBox.Show(sb.ToString(), "Cảnh báo toàn vẹn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Dữ liệu mẫu được sinh theo ngày tạo. Nếu mở chương trình khi lịch phân ca đã kết thúc trước hôm nay
        /// (các màn hình theo ngày sẽ trống), đề nghị Quản trị tạo lại dữ liệu mẫu theo ngày hiện tại, có sao lưu trước.
        /// Mỗi mốc lịch chỉ hỏi một lần (ghi nhớ trong thư mục sao lưu).
        /// </summary>
        private static void DeNghiLamMoiDuLieuMau()
        {
            if (!PhienDangNhap.LaQuanTri) return;
            try
            {
                List<PhanCa> lich = new PhanCaDAL().LayTatCa();
                if (lich.Count == 0) return;
                DateTime cuoi = lich.Max(p => p.Ngay).Date;
                if (cuoi >= DateTime.Today) return;

                string tepNho = Path.Combine(XmlDataContext.Current.ThuMucSaoLuu, "da-hoi-tao-lai-du-lieu-mau.txt");
                string moc = cuoi.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                if (File.Exists(tepNho) && File.ReadAllText(tepNho).Trim() == moc) return;
                Directory.CreateDirectory(XmlDataContext.Current.ThuMucSaoLuu);
                File.WriteAllText(tepNho, moc);

                bool dongY = ThongBao.XacNhan(
                    "Lịch làm việc trong dữ liệu hiện có chỉ kéo dài đến ngày " + DinhDang.Ngay(cuoi)
                    + ", nên các màn hình theo ngày hôm nay (Tổng quan, Chấm công...) sẽ trống.\n\n"
                    + "Nếu đây là dữ liệu mẫu, bạn có muốn tạo lại dữ liệu mẫu theo ngày hôm nay không?\n"
                    + "Dữ liệu hiện tại được sao lưu trước và có thể phục hồi trong Cài đặt → Sao lưu & dữ liệu.",
                    "Dữ liệu mẫu đã cũ", "Tạo lại dữ liệu mẫu", false);
                if (!dongY) return;

                new SaoLuuBUS().SaoLuu();
                new DuLieuMauBUS().TaoDuLieuMau(DateTime.Today);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private static void XuLyLoiChung(Exception ex)
        {
            if (ex == null) return;
            string thongDiep = ex is BusinessException || ex is XmlDataException
                ? ex.Message
                : "Đã xảy ra lỗi không mong muốn:\n\n" + ex.Message + "\n\n" + ex.GetType().FullName;
            MessageBox.Show(thongDiep, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
