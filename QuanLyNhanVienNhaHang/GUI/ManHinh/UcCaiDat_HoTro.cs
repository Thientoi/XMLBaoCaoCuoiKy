using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>Một dòng của lưới ngày lễ trên màn hình Cài đặt.</summary>
    public class UcCaiDat_DongNgayLe
    {
        /// <summary>Ngày lễ đã qua.</summary>
        public const string DaQua = "Đã qua";

        /// <summary>Ngày lễ là hôm nay.</summary>
        public const string HomNay = "Hôm nay";

        /// <summary>Ngày lễ sắp tới.</summary>
        public const string SapToi = "Sắp tới";

        /// <summary>Tạo dòng hiển thị từ một ngày lễ, so với ngày hôm nay.</summary>
        public UcCaiDat_DongNgayLe(NgayNghiLe le, DateTime homNay)
        {
            Ngay = le.Ngay.Date;
            Ten = le.Ten;
            Thu = HienThi.TenThu(Ngay.DayOfWeek);
            TinhTrang = Ngay < homNay.Date ? DaQua : (Ngay == homNay.Date ? HomNay : SapToi);
        }

        /// <summary>Ngày nghỉ lễ.</summary>
        public DateTime Ngay { get; private set; }

        /// <summary>Thứ trong tuần ("Thứ 2".."Chủ nhật").</summary>
        public string Thu { get; private set; }

        /// <summary>Tên ngày lễ.</summary>
        public string Ten { get; private set; }

        /// <summary>Đã qua / Hôm nay / Sắp tới.</summary>
        public string TinhTrang { get; private set; }
    }

    /// <summary>Một dòng của bảng kiểm tra toàn vẹn dữ liệu (mỗi file XML dữ liệu một dòng).</summary>
    public class UcCaiDat_DongToanVen
    {
        /// <summary>Tạo dòng từ thông tin file do CongCuXmlBUS trả về.</summary>
        public UcCaiDat_DongToanVen(ThongTinFileXml f)
        {
            Ten = f.Ten;
            MoTa = f.MoTa;
            HopLe = f.HopLe;
            TrangThai = !f.HopLe.HasValue ? "Chưa kiểm tra" : (f.HopLe.Value ? "✓ Hợp lệ" : "✗ Lỗi");
            SoBanGhi = f.SoBanGhi >= 0 ? f.SoBanGhi.ToString("#,##0", CultureInfo.CurrentCulture) : "—";
        }

        /// <summary>Tên file (ví dụ NhanVien.xml).</summary>
        public string Ten { get; private set; }

        /// <summary>Mô tả nội dung file.</summary>
        public string MoTa { get; private set; }

        /// <summary>Kết quả kiểm tra XSD (null = chưa kiểm tra).</summary>
        public bool? HopLe { get; private set; }

        /// <summary>"✓ Hợp lệ", "✗ Lỗi" hoặc "Chưa kiểm tra".</summary>
        public string TrangThai { get; private set; }

        /// <summary>Số bản ghi đã định dạng ("—" nếu không đếm được).</summary>
        public string SoBanGhi { get; private set; }
    }

    /// <summary>Tiện ích dùng chung của màn hình Cài đặt: màu chip, định dạng kích thước, mở thư mục.</summary>
    public static class UcCaiDat_TienIch
    {
        private static readonly string TenHoatDong = new TaiKhoan { HoatDong = true }.TenTrangThai;

        /// <summary>Màu chip theo vai trò (nhận enum VaiTro hoặc tên tiếng Việt).</summary>
        public static Theme.ChipColors MauChipVaiTro(object giaTri)
        {
            if (giaTri is VaiTro) return Theme.MauTrangThai((VaiTro)giaTri);
            string s = Convert.ToString(giaTri);
            foreach (VaiTro vt in Enum.GetValues(typeof(VaiTro)))
            {
                if (string.Equals(vt.Ten(), s, StringComparison.OrdinalIgnoreCase)) return Theme.MauTrangThai(vt);
            }
            return Theme.ChipXam;
        }

        /// <summary>Màu chip trạng thái tài khoản: hoạt động xanh, đã khóa xám.</summary>
        public static Theme.ChipColors MauChipTrangThaiTaiKhoan(object giaTri)
        {
            return string.Equals(Convert.ToString(giaTri), TenHoatDong, StringComparison.OrdinalIgnoreCase)
                ? Theme.ChipThanhCong : Theme.ChipXam;
        }

        /// <summary>Màu chip tình trạng ngày lễ: hôm nay xanh lá, sắp tới xanh dương, đã qua xám.</summary>
        public static Theme.ChipColors MauChipNgayLe(object giaTri)
        {
            string s = Convert.ToString(giaTri);
            if (s == UcCaiDat_DongNgayLe.HomNay) return Theme.ChipThanhCong;
            if (s == UcCaiDat_DongNgayLe.SapToi) return Theme.ChipThongTin;
            return Theme.ChipXam;
        }

        /// <summary>Màu chip kết quả kiểm tra file: hợp lệ xanh, lỗi đỏ, chưa kiểm tra vàng.</summary>
        public static Theme.ChipColors MauChipToanVen(object giaTri)
        {
            string s = Convert.ToString(giaTri);
            if (s.StartsWith("✓", StringComparison.Ordinal)) return Theme.ChipThanhCong;
            if (s.StartsWith("✗", StringComparison.Ordinal)) return Theme.ChipNguy;
            return Theme.ChipCanhBao;
        }

        /// <summary>Kích thước file dễ đọc: "850 B", "12,4 KB", "1,25 MB".</summary>
        public static string KichThuoc(long soByte)
        {
            if (soByte < 1024) return soByte.ToString("#,##0", CultureInfo.CurrentCulture) + " B";
            if (soByte < 1024L * 1024L) return (soByte / 1024d).ToString("#,##0.#", CultureInfo.CurrentCulture) + " KB";
            return (soByte / (1024d * 1024d)).ToString("#,##0.##", CultureInfo.CurrentCulture) + " MB";
        }

        /// <summary>Mở thư mục bằng File Explorer (tạo thư mục nếu chưa có); chonFile != null thì chọn sẵn file đó.</summary>
        public static void MoThuMuc(string thuMuc, string chonFile)
        {
            if (string.IsNullOrWhiteSpace(thuMuc)) throw new BusinessException("Chưa xác định được thư mục.");
            if (!Directory.Exists(thuMuc)) Directory.CreateDirectory(thuMuc);
            string thamSo = !string.IsNullOrEmpty(chonFile) && File.Exists(chonFile)
                ? "/select,\"" + chonFile + "\""
                : "\"" + thuMuc + "\"";
            Process.Start("explorer.exe", thamSo);
        }
    }
}
