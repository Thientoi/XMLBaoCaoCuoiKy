using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Sao lưu và phục hồi toàn bộ dữ liệu XML (nén .zip).</summary>
    public class SaoLuuBUS
    {
        private const string TienTo = "SaoLuu_";

        private static XmlDataContext Context
        {
            get { return XmlDataContext.Current; }
        }

        /// <summary>Nén mọi file Data\*.xml thành SaoLuu\SaoLuu_yyyyMMdd_HHmmss.zip; trả về đường dẫn.</summary>
        public string SaoLuu()
        {
            return TaoBanSaoLuu("");
        }

        /// <summary>Các bản sao lưu, mới nhất trước.</summary>
        public List<ThongTinSaoLuu> LayDanhSach()
        {
            var ds = new List<ThongTinSaoLuu>();
            if (!Directory.Exists(Context.ThuMucSaoLuu)) return ds;
            foreach (string file in Directory.GetFiles(Context.ThuMucSaoLuu, "*.zip"))
            {
                var fi = new FileInfo(file);
                var tt = new ThongTinSaoLuu { TenFile = fi.Name, DuongDan = fi.FullName, KichThuoc = fi.Length, ThoiGian = fi.LastWriteTime };
                DateTime t;
                if (fi.Name.StartsWith(TienTo, StringComparison.OrdinalIgnoreCase) && fi.Name.Length >= TienTo.Length + 15
                    && DateTime.TryParseExact(fi.Name.Substring(TienTo.Length, 15), "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out t))
                    tt.ThoiGian = t;
                try
                {
                    using (ZipArchive zip = ZipFile.OpenRead(file))
                    {
                        tt.SoFile = zip.Entries.Count(e => e.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
                    }
                }
                catch (InvalidDataException)
                {
                    tt.SoFile = 0;
                }
                ds.Add(tt);
            }
            return ds.OrderByDescending(x => x.ThoiGian).ToList();
        }

        /// <summary>
        /// Phục hồi từ file .zip: kiểm tra từng file theo XSD trước; tự sao lưu dữ liệu hiện tại;
        /// thay thế file; xóa bộ đệm và phát sự kiện thay đổi dữ liệu.
        /// </summary>
        public void PhucHoi(string duongDanZip)
        {
            if (string.IsNullOrWhiteSpace(duongDanZip) || !File.Exists(duongDanZip))
                throw new BusinessException("Không tìm thấy file sao lưu.");

            var noiDung = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (ZipArchive zip = ZipFile.OpenRead(duongDanZip))
                {
                    foreach (ZipArchiveEntry e in zip.Entries)
                    {
                        string ten = TepXml.TatCa.FirstOrDefault(t => string.Equals(t, e.Name, StringComparison.OrdinalIgnoreCase));
                        if (ten == null) continue;
                        using (var sr = new StreamReader(e.Open(), Encoding.UTF8, true))
                        {
                            noiDung[ten] = sr.ReadToEnd();
                        }
                    }
                }
            }
            catch (InvalidDataException)
            {
                throw new BusinessException("File sao lưu bị hỏng hoặc không phải định dạng .zip.");
            }

            if (!noiDung.ContainsKey(TepXml.NhanVien))
                throw new BusinessException("File sao lưu không chứa NhanVien.xml — không phải bản sao lưu của hệ thống.");

            // Kiểm tra toàn bộ trước khi ghi bất kỳ file nào.
            var loi = new List<string>();
            foreach (KeyValuePair<string, string> f in noiDung)
            {
                List<LoiXml> ds = Context.KiemTraNoiDung(f.Key, f.Value);
                if (ds.Count > 0) loi.Add(f.Key + ": " + string.Join("; ", ds.Take(2).Select(x => x.ToString())));
            }
            if (loi.Count > 0)
                throw new BusinessException("Bản sao lưu không hợp lệ theo lược đồ XSD nên không được phục hồi:\n" + string.Join("\n", loi));

            TaoBanSaoLuu("_TruocPhucHoi");
            foreach (KeyValuePair<string, string> f in noiDung) Context.GhiNoiDung(f.Key, f.Value);
            Context.XoaBoDem();
        }

        public void Xoa(string duongDanZip)
        {
            string thuMuc = Path.GetFullPath(Context.ThuMucSaoLuu).TrimEnd('\\') + "\\";
            string file = Path.GetFullPath(duongDanZip ?? "");
            if (!file.StartsWith(thuMuc, StringComparison.OrdinalIgnoreCase) || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Chỉ được xóa file sao lưu nằm trong thư mục SaoLuu.");
            if (!File.Exists(file)) throw new BusinessException("Không tìm thấy file sao lưu.");
            File.Delete(file);
        }

        private string TaoBanSaoLuu(string hauTo)
        {
            Directory.CreateDirectory(Context.ThuMucSaoLuu);
            string duongDan = Path.Combine(Context.ThuMucSaoLuu, TienTo + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + hauTo + ".zip");
            for (int i = 2; File.Exists(duongDan); i++)
                duongDan = Path.Combine(Context.ThuMucSaoLuu, TienTo + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + hauTo + "_" + i + ".zip");

            lock (Context.KhoaDongBo)
            {
                using (ZipArchive zip = ZipFile.Open(duongDan, ZipArchiveMode.Create))
                {
                    foreach (string ten in TepXml.TatCa)
                    {
                        string file = Context.DuongDan(ten);
                        if (File.Exists(file)) zip.CreateEntryFromFile(file, ten, CompressionLevel.Optimal);
                    }
                }
            }
            return duongDan;
        }
    }
}
