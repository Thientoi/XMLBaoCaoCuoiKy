using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Tô màu cú pháp XML (dùng chung cho dữ liệu XML, XSD, XSLT và DTD) bằng cách sinh trực tiếp mã RTF
    /// một lần rồi gán vào <see cref="RichTextBox.Rtf"/> — nhanh hơn nhiều so với chọn từng đoạn và đặt SelectionColor.
    /// Với tệp lớn chỉ tô màu phần đầu, phần còn lại vẫn hiển thị đầy đủ với màu chữ thường.
    /// </summary>
    public static class UcCongCuXml_ToMauXml
    {
        /// <summary>Số ký tự đầu tiên được tô màu (khoảng 200 KB).</summary>
        public const int GioiHanToMau = 200 * 1024;

        private const int MauChu = 1;
        private const int MauDau = 2;
        private const int MauPhanTu = 3;
        private const int MauThuocTinh = 4;
        private const int MauGiaTri = 5;
        private const int MauChuThich = 6;
        private const int MauKhaiBao = 7;
        private const int MauCData = 8;
        private const int MauThucThe = 9;

        // Thứ tự khớp với các hằng Mau* ở trên (chỉ số 1..9 trong bảng màu RTF).
        private static readonly Color[] BangMau =
        {
            Color.FromArgb(15, 23, 42),    // chữ thường
            Color.FromArgb(100, 116, 139), // dấu < > / = ?
            Color.FromArgb(29, 78, 216),   // tên phần tử
            Color.FromArgb(147, 51, 234),  // tên thuộc tính
            Color.FromArgb(4, 120, 87),    // giá trị thuộc tính
            Color.FromArgb(120, 134, 156), // chú thích
            Color.FromArgb(190, 24, 93),   // khai báo <?xml ?>, <!DOCTYPE>, <!ELEMENT>
            Color.FromArgb(180, 83, 9),    // CDATA
            Color.FromArgb(220, 38, 38)    // thực thể &amp; &#...;
        };

        private static readonly string[] TuKhoaDtd =
        {
            "CDATA", "ID", "IDREF", "IDREFS", "NMTOKEN", "NMTOKENS", "ENTITY", "ENTITIES",
            "NOTATION", "EMPTY", "ANY", "SYSTEM", "PUBLIC", "NDATA"
        };

        /// <summary>
        /// Hiển thị nội dung XML đã tô màu trong RichTextBox (đặt con trỏ về đầu, xóa lịch sử hoàn tác).
        /// </summary>
        /// <param name="rtb">Hộp hiển thị.</param>
        /// <param name="noiDung">Văn bản XML.</param>
        /// <param name="gioiHan">Số ký tự đầu được tô màu; 0 = tô màu toàn bộ.</param>
        /// <param name="coChu">Cỡ chữ (pt) của phông Consolas.</param>
        /// <returns>true nếu nội dung dài hơn giới hạn (chỉ phần đầu được tô màu).</returns>
        public static bool HienThi(RichTextBox rtb, string noiDung, int gioiHan, float coChu)
        {
            bool biCat;
            string rtf = TaoRtf(noiDung, gioiHan, coChu, out biCat);
            rtb.Rtf = rtf;
            rtb.Select(0, 0);
            rtb.ClearUndo();
            return biCat;
        }

        /// <summary>Sinh mã RTF tô màu cho văn bản XML.</summary>
        /// <param name="noiDung">Văn bản XML.</param>
        /// <param name="gioiHan">Số ký tự đầu được tô màu; 0 = tô màu toàn bộ.</param>
        /// <param name="coChu">Cỡ chữ (pt).</param>
        /// <param name="biCat">true nếu chỉ phần đầu được tô màu.</param>
        public static string TaoRtf(string noiDung, int gioiHan, float coChu, out bool biCat)
        {
            string s = noiDung ?? "";
            int n = s.Length;
            int ket = n;
            biCat = false;
            if (gioiHan > 0 && n > gioiHan)
            {
                biCat = true;
                // Cắt ở cuối dòng để không tô dở một thẻ.
                int xuongDong = s.IndexOf('\n', gioiHan);
                ket = xuongDong >= 0 && xuongDong - gioiHan < 16384 ? xuongDong : gioiHan;
            }

            BoGhi w = new BoGhi(ket * 3 + (n - ket) + 512);
            w.Sb.Append(@"{\rtf1\ansi\ansicpg1252\deff0{\fonttbl{\f0\fmodern\fcharset0 Consolas;}}{\colortbl ;");
            foreach (Color c in BangMau)
                w.Sb.Append(@"\red").Append(c.R).Append(@"\green").Append(c.G).Append(@"\blue").Append(c.B).Append(';');
            w.Sb.Append(@"}\viewkind4\uc1\pard\f0\fs").Append((int)Math.Round(coChu * 2)).Append(' ');

            QuetXml(s, ket, w);
            if (ket < n)
            {
                w.Mau(MauChu, false);
                w.Viet(s, ket, n);
            }
            w.Sb.Append('}');
            return w.Sb.ToString();
        }

        private static void QuetXml(string s, int ket, BoGhi w)
        {
            int i = 0;
            while (i < ket)
            {
                char c = s[i];
                if (c == '<')
                {
                    if (BatDauBang(s, i, "<!--"))
                    {
                        int j = TimSau(s, i + 4, "-->", ket);
                        w.Mau(MauChuThich, true);
                        w.Viet(s, i, j);
                        w.Mau(MauChu, false);
                        i = j;
                    }
                    else if (BatDauBang(s, i, "<![CDATA["))
                    {
                        int j = TimSau(s, i + 9, "]]>", ket);
                        w.Mau(MauCData, false);
                        w.Viet(s, i, j);
                        i = j;
                    }
                    else if (i + 1 < ket && s[i + 1] == '?')
                        i = VietChiThi(s, i, ket, w);
                    else if (i + 1 < ket && s[i + 1] == '!')
                        i = VietKhaiBaoDtd(s, i, ket, w);
                    else
                        i = VietThe(s, i, ket, w);
                    continue;
                }
                if (c == '&')
                {
                    int j = TimThucThe(s, i, ket);
                    if (j > i)
                    {
                        w.Mau(MauThucThe, false);
                        w.Viet(s, i, j);
                        i = j;
                        continue;
                    }
                }
                int k = i + 1;
                while (k < ket && s[k] != '<' && s[k] != '&') k++;
                if (!ChiKhoangTrang(s, i, k)) w.Mau(MauChu, false);
                w.Viet(s, i, k);
                i = k;
            }
        }

        /// <summary>Thẻ mở/đóng: dấu, tên phần tử rồi các thuộc tính.</summary>
        private static int VietThe(string s, int i, int ket, BoGhi w)
        {
            int j = i + 1;
            if (j < ket && s[j] == '/') j++;
            w.Mau(MauDau, false);
            w.Viet(s, i, j);
            int k = j;
            while (k < ket && LaKyTuTen(s[k])) k++;
            if (k > j)
            {
                w.Mau(MauPhanTu, false);
                w.Viet(s, j, k);
            }
            return VietThuocTinh(s, k, ket, w);
        }

        /// <summary>Chỉ thị xử lý, ví dụ &lt;?xml version="1.0"?&gt;.</summary>
        private static int VietChiThi(string s, int i, int ket, BoGhi w)
        {
            int j = i + 2;
            while (j < ket && LaKyTuTen(s[j])) j++;
            w.Mau(MauKhaiBao, false);
            w.Viet(s, i, j);
            return VietThuocTinh(s, j, ket, w);
        }

        private static int VietThuocTinh(string s, int i, int ket, BoGhi w)
        {
            while (i < ket)
            {
                char c = s[i];
                if (c == '>')
                {
                    w.Mau(MauDau, false);
                    w.VietKyTu(c);
                    return i + 1;
                }
                if ((c == '/' || c == '?') && i + 1 < ket && s[i + 1] == '>')
                {
                    w.Mau(MauDau, false);
                    w.Viet(s, i, i + 2);
                    return i + 2;
                }
                if (c == '<') return i; // thẻ hỏng: để vòng ngoài xử lý tiếp
                if (c == '"' || c == '\'')
                {
                    int j = s.IndexOf(c, i + 1);
                    j = j < 0 || j >= ket ? ket : j + 1;
                    w.Mau(MauGiaTri, false);
                    w.Viet(s, i, j);
                    i = j;
                    continue;
                }
                if (char.IsWhiteSpace(c))
                {
                    int j = i + 1;
                    while (j < ket && char.IsWhiteSpace(s[j])) j++;
                    w.Viet(s, i, j);
                    i = j;
                    continue;
                }
                int k = i;
                while (k < ket && LaKyTuTen(s[k])) k++;
                if (k == i)
                {
                    w.Mau(MauDau, false);
                    w.VietKyTu(c);
                    i++;
                    continue;
                }
                w.Mau(MauThuocTinh, false);
                w.Viet(s, i, k);
                i = k;
            }
            return i;
        }

        /// <summary>Khai báo DTD: &lt;!DOCTYPE&gt;, &lt;!ELEMENT&gt;, &lt;!ATTLIST&gt;, &lt;!ENTITY&gt;.</summary>
        private static int VietKhaiBaoDtd(string s, int i, int ket, BoGhi w)
        {
            int j = i + 2;
            while (j < ket && LaKyTuTen(s[j])) j++;
            w.Mau(MauKhaiBao, false);
            w.Viet(s, i, j);
            while (j < ket)
            {
                char c = s[j];
                if (c == '>')
                {
                    w.Mau(MauKhaiBao, false);
                    w.VietKyTu(c);
                    return j + 1;
                }
                if (c == '[')
                {
                    // Tập con nội bộ của DOCTYPE: các khai báo bên trong do vòng ngoài xử lý.
                    w.Mau(MauDau, false);
                    w.VietKyTu(c);
                    return j + 1;
                }
                if (c == '<') return j;
                if (c == '"' || c == '\'')
                {
                    int k = s.IndexOf(c, j + 1);
                    k = k < 0 || k >= ket ? ket : k + 1;
                    w.Mau(MauGiaTri, false);
                    w.Viet(s, j, k);
                    j = k;
                    continue;
                }
                if (char.IsWhiteSpace(c))
                {
                    int k = j + 1;
                    while (k < ket && char.IsWhiteSpace(s[k])) k++;
                    w.Viet(s, j, k);
                    j = k;
                    continue;
                }
                if (c == '#' || LaKyTuTen(c))
                {
                    int k = j + 1;
                    while (k < ket && LaKyTuTen(s[k])) k++;
                    bool tuKhoa = c == '#' || Array.IndexOf(TuKhoaDtd, s.Substring(j, k - j)) >= 0;
                    w.Mau(tuKhoa ? MauKhaiBao : MauPhanTu, false);
                    w.Viet(s, j, k);
                    j = k;
                    continue;
                }
                w.Mau(MauDau, false);
                w.VietKyTu(c);
                j++;
            }
            return j;
        }

        private static int TimThucThe(string s, int i, int ket)
        {
            int j = i + 1;
            while (j < ket && j - i <= 10 && (char.IsLetterOrDigit(s[j]) || s[j] == '#')) j++;
            return j < ket && j > i + 1 && s[j] == ';' ? j + 1 : i;
        }

        private static bool LaKyTuTen(char c)
        {
            return char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == ':';
        }

        private static bool BatDauBang(string s, int i, string mau)
        {
            return i + mau.Length <= s.Length && string.CompareOrdinal(s, i, mau, 0, mau.Length) == 0;
        }

        private static int TimSau(string s, int tu, string dau, int ket)
        {
            int j = s.IndexOf(dau, tu, StringComparison.Ordinal);
            if (j < 0) return ket;
            j += dau.Length;
            return j > ket ? ket : j;
        }

        private static bool ChiKhoangTrang(string s, int tu, int den)
        {
            for (int i = tu; i < den; i++)
            {
                if (!char.IsWhiteSpace(s[i])) return false;
            }
            return true;
        }

        /// <summary>Bộ ghi RTF: chỉ phát lệnh đổi màu khi màu thật sự thay đổi, thoát ký tự đặc biệt và Unicode.</summary>
        private sealed class BoGhi
        {
            public readonly StringBuilder Sb;
            private int _mau = -1;
            private bool _nghieng;

            public BoGhi(int dungLuong)
            {
                Sb = new StringBuilder(Math.Max(1024, dungLuong));
            }

            public void Mau(int mau, bool nghieng)
            {
                if (mau != _mau)
                {
                    Sb.Append(@"\cf").Append(mau).Append(' ');
                    _mau = mau;
                }
                if (nghieng != _nghieng)
                {
                    Sb.Append(nghieng ? @"\i " : @"\i0 ");
                    _nghieng = nghieng;
                }
            }

            public void Viet(string s, int tu, int den)
            {
                for (int i = tu; i < den; i++) VietKyTu(s[i]);
            }

            public void VietKyTu(char c)
            {
                switch (c)
                {
                    case '\\': Sb.Append(@"\\"); break;
                    case '{': Sb.Append(@"\{"); break;
                    case '}': Sb.Append(@"\}"); break;
                    case '\r': break;
                    case '\n': Sb.Append("\\par\r\n"); break;
                    case '\t': Sb.Append(@"\tab "); break;
                    default:
                        if (c >= 0x20 && c < 0x80) Sb.Append(c);
                        else Sb.Append(@"\u").Append(c > 0x7FFF ? c - 0x10000 : (int)c).Append('?');
                        break;
                }
            }
        }
    }
}
