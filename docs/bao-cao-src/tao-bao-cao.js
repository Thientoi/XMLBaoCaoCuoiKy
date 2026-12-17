// Sinh file báo cáo Word (docs\BaoCao_QuanLyNhanVienNhaHang.docx) từ các file nội dung trong noi-dung\.
// Chạy:  node tao-bao-cao.js   rồi   powershell -File cap-nhat-word.ps1   (cập nhật mục lục + xuất PDF bằng Word)
'use strict';
const fs = require('fs');
const path = require('path');
const {
  Document, Packer, Paragraph, TextRun, HeadingLevel, AlignmentType, TableOfContents, StyleLevel, Footer, Header,
  PageNumber, Table, TableRow, TableCell, WidthType, BorderStyle, ShadingType, ImageRun, LevelFormat, NumberFormat,
  VerticalAlign, TableLayoutType, PageBorderDisplay, PageBorderOffsetFrom, TabStopType, ExternalHyperlink,
} = require('docx');
const T = require('./tienich');

const DAU_RA = path.join(T.ROOT, 'docs', 'BaoCao_QuanLyNhanVienNhaHang.docx');
const FILE_NOI_DUNG = ['loi-mo-dau', 'chuong1', 'chuong2', 'chuong3', 'chuong4', 'chuong5', 'tai-lieu', 'phu-luc'];

const FONT = 'Times New Roman';
const RONG_TRANG = 9071; // A4 21 cm − lề trái 3 cm − lề phải 2 cm, đơn vị twip
const XANH = '1F3864';

// Thông tin trang bìa theo mẫu bìa của Trường ĐH Sư phạm Kỹ thuật – ĐH Đà Nẵng; sửa tại đây rồi chạy lại.
const BIA = {
  daiHoc: 'ĐẠI HỌC ĐÀ NẴNG',
  truong: 'TRƯỜNG ĐẠI HỌC SƯ PHẠM KỸ THUẬT',
  khoa: 'KHOA CÔNG NGHỆ SỐ',
  logo: path.join(T.ROOT, 'docs', 'hinh', 'logo-ute.png'),
  hocPhan: 'CÔNG NGHỆ XML',
  giangVien: 'Ngô Lê Quân',
  lopHocPhan: '126CNX01_CS2_304',
  sinhVien: [
    { ten: 'Nguyễn Thiện Tới', mssv: '23115141122125' },
    { ten: 'Trần Thanh Tài', mssv: '23115053122139' },
    { ten: 'Trần Công Sơn', mssv: '2415053122133' },
  ],
  noiLam: 'Đà Nẵng',
  thoiGian: 'tháng 12 năm 2026',
  // Liên kết ở trang "Thông tin nộp bài" (nộp một file Word kèm link mã nguồn và video).
  lienKet: {
    github: 'https://github.com/Thientoi/XMLBaoCaoCuoiKy',
    video: 'https://github.com/Thientoi/XMLBaoCaoCuoiKy/raw/main/docs/VideoDemo_QuanLyNhanVienNhaHang.mp4',
  },
};
BIA.nhom = BIA.sinhVien.length > 1;
BIA.xung = BIA.nhom ? 'chúng em' : 'em'; // cách xưng trong lời cảm ơn và lời mở đầu

// ============================================================ nạp nội dung
let nut = [];
for (const ten of FILE_NOI_DUNG) {
  const f = path.join(__dirname, 'noi-dung', ten + '.js');
  if (!fs.existsSync(f)) { console.log('  (bỏ qua, chưa có) ' + ten); continue; }
  const mod = require(f);
  const ds = typeof mod === 'function' ? mod(T, BIA) : mod;
  nut = nut.concat(ds);
}

// ============================================================ lượt 1: đánh số
const nhan = {}; // khoa -> "Hình 3.1"
{
  let c = 0, nhanChuong = '0', s = 0, ss = 0, nh = 0, nb = 0, nm = 0;
  for (const n of nut) {
    if (n.t === 'h1') {
      if (n.khongSo) { nhanChuong = /PHỤ LỤC/i.test(n.text) ? 'PL' : nhanChuong; }
      else { c++; nhanChuong = String(c); n.so = c; }
      s = 0; ss = 0; nh = 0; nb = 0; nm = 0;
    } else if (n.t === 'h2' && !n.khongSo) { s++; ss = 0; n.so = c + '.' + s; }
    else if (n.t === 'h3' && !n.khongSo) { ss++; n.so = c + '.' + s + '.' + ss; }
    else if (n.t === 'hinh') { nh++; n.nhan = 'Hình ' + nhanChuong + '.' + nh; }
    else if (n.t === 'bang') { nb++; n.nhan = 'Bảng ' + nhanChuong + '.' + nb; }
    else if (n.t === 'ma') { nm++; n.nhan = 'Đoạn mã ' + nhanChuong + '.' + nm; }
    if (n.khoa) {
      if (nhan[n.khoa]) throw new Error('Trùng khóa tham chiếu: ' + n.khoa);
      nhan[n.khoa] = n.nhan;
    }
  }
}

// ============================================================ chữ có định dạng
function thayThamChieu(text) {
  return String(text).replace(/\{\{(hinh|bang|ma):([^}]+)\}\}/g, (m, loai, khoa) => {
    if (!nhan[khoa]) throw new Error('Tham chiếu không tồn tại: ' + m);
    return nhan[khoa];
  });
}

/** **đậm**, *nghiêng*, `mã` → TextRun[] */
function chu(text, kieu) {
  kieu = kieu || {};
  const runs = [];
  const s = thayThamChieu(text);
  const re = /(\*\*[^*]+\*\*|\*[^*\s][^*]*\*|`[^`]+`)/g;
  let viTri = 0, m;
  const them = (t, extra) => {
    if (!t) return;
    runs.push(new TextRun(Object.assign({ text: t, font: FONT, size: kieu.size, bold: kieu.bold, italics: kieu.italics, color: kieu.color }, extra)));
  };
  while ((m = re.exec(s)) !== null) {
    them(s.slice(viTri, m.index));
    const k = m[0];
    if (k.startsWith('**')) them(k.slice(2, -2), { bold: true });
    else if (k.startsWith('`')) them(k.slice(1, -1), { font: 'Consolas', size: (kieu.size || 26) - 4, color: '9A3412' });
    else them(k.slice(1, -1), { italics: true });
    viTri = m.index + k.length;
  }
  them(s.slice(viTri));
  return runs;
}

// ============================================================ dựng phần tử
let soDanhSach = 0;

function canhLe(c) {
  return c === 'giua' ? AlignmentType.CENTER : c === 'phai' ? AlignmentType.RIGHT : c === 'trai' ? AlignmentType.LEFT : AlignmentType.JUSTIFIED;
}

function doanVan(n) {
  const o = n.opts || {};
  return new Paragraph({
    children: chu(n.text, { size: o.coChu ? o.coChu * 2 : undefined, bold: o.dam, italics: o.nghieng }),
    alignment: canhLe(o.canh),
    indent: o.thutTrai ? { left: o.thutTrai } : o.khongThut || o.canh === 'giua' ? undefined : { firstLine: 567 },
    spacing: { after: 120, line: 312 },
    keepNext: !!o.giuVoiSau,
  });
}

function danhSach(items, loai, capDo, ketQua, instance) {
  for (const it of items) {
    const [text, con] = Array.isArray(it) ? it : [it, null];
    ketQua.push(new Paragraph({
      children: chu(text),
      numbering: loai === 'so' ? { reference: 'so', level: capDo, instance } : { reference: 'gach', level: capDo },
      alignment: AlignmentType.JUSTIFIED,
      spacing: { after: 60, line: 300 },
    }));
    if (con) danhSach(con, loai, capDo + 1, ketQua, instance);
  }
}

function kichThuocPng(file) {
  const b = fs.readFileSync(file);
  return { w: b.readUInt32BE(16), h: b.readUInt32BE(20), data: b };
}

function hinhAnh(n) {
  const file = path.join(T.ROOT, n.file);
  const ra = [];
  if (fs.existsSync(file)) {
    const { w, h, data } = kichThuocPng(file);
    const rongPx = Math.round(Math.min(n.rong || 16, 16) / 2.54 * 96);
    let caoPx = Math.round(rongPx * h / w);
    let rp = rongPx;
    const caoToiDa = Math.round(21 / 2.54 * 96); // tối đa ~21 cm chiều cao
    if (caoPx > caoToiDa) { rp = Math.round(rp * caoToiDa / caoPx); caoPx = caoToiDa; }
    ra.push(new Paragraph({
      children: [new ImageRun({ type: 'png', data, transformation: { width: rp, height: caoPx } })],
      alignment: AlignmentType.CENTER, spacing: { before: 120, after: 60 }, keepNext: true,
    }));
  } else {
    ra.push(new Paragraph({
      children: [new TextRun({ text: '[Chưa có ảnh: ' + n.file + ']', font: FONT, italics: true, color: 'C00000' })],
      alignment: AlignmentType.CENTER, keepNext: true,
    }));
  }
  ra.push(new Paragraph({
    style: 'TenHinh',
    children: [new TextRun({ text: n.nhan + '. ', bold: true, italics: true, font: FONT }), ...chu(n.chuThich, { italics: true })],
  }));
  return ra;
}

function o(text, rong, dau, canh) {
  return new TableCell({
    width: { size: rong, type: WidthType.DXA },
    margins: { top: 40, bottom: 40, left: 90, right: 90 },
    verticalAlign: VerticalAlign.CENTER,
    shading: dau ? { type: ShadingType.CLEAR, color: 'auto', fill: 'D9E2F3' } : undefined,
    children: String(text).split('\n').map((dong) => new Paragraph({
      children: chu(dong, { size: 24, bold: dau }),
      alignment: dau ? AlignmentType.CENTER : canhLe(canh || 'trai'),
      spacing: { after: 0, line: 264 },
    })),
  });
}

function bangDocx(n) {
  const tong = n.rong.reduce((a, b) => a + b, 0);
  const rong = n.rong.map((r) => Math.floor(RONG_TRANG * r / tong));
  rong[rong.length - 1] += RONG_TRANG - rong.reduce((a, b) => a + b, 0);
  const canh = (n.opts && n.opts.canh) || [];
  const vien = { style: BorderStyle.SINGLE, size: 4, color: '7F7F7F' };
  const ra = [new Paragraph({
    style: 'TenBang',
    children: [new TextRun({ text: n.nhan + '. ', bold: true, font: FONT }), ...chu(n.chuThich, { bold: false })],
  })];
  ra.push(new Table({
    width: { size: RONG_TRANG, type: WidthType.DXA },
    columnWidths: rong,
    layout: TableLayoutType.FIXED,
    borders: { top: vien, bottom: vien, left: vien, right: vien, insideHorizontal: vien, insideVertical: vien },
    rows: [new TableRow({ tableHeader: true, children: n.cot.map((c, i) => o(c, rong[i], true)) })]
      .concat(n.dong.map((d) => new TableRow({ cantSplit: true, children: d.map((c, i) => o(c, rong[i], false, canh[i])) }))),
  }));
  ra.push(new Paragraph({ children: [], spacing: { after: 120 } }));
  return ra;
}

function doanMa(n) {
  const dong = String(n.code).replace(/\t/g, '    ').split('\n');
  const runs = dong.map((d, i) => new TextRun({ text: d.length ? d : ' ', font: 'Consolas', size: 18, break: i ? 1 : undefined }));
  const vien = { style: BorderStyle.SINGLE, size: 4, color: 'C9D1D9', space: 4 };
  return [
    new Paragraph({
      children: runs,
      shading: { type: ShadingType.CLEAR, color: 'auto', fill: 'F6F8FA' },
      border: { top: vien, bottom: vien, left: vien, right: vien },
      indent: { left: 113, right: 113 },
      spacing: { before: 120, after: 60, line: 240 },
    }),
    new Paragraph({
      style: 'TenMa',
      children: [new TextRun({ text: n.nhan + '. ', bold: true, italics: true, font: FONT }), ...chu(n.chuThich, { italics: true })],
    }),
  ];
}

function ghiChuDocx(n) {
  return [new Paragraph({
    children: (n.tieuDe ? [new TextRun({ text: n.tieuDe + ' ', bold: true, font: FONT, color: '9A3412' })] : []).concat(chu(n.text)),
    shading: { type: ShadingType.CLEAR, color: 'auto', fill: 'FFF4EC' },
    border: { left: { style: BorderStyle.SINGLE, size: 24, color: 'EA580C', space: 8 } },
    indent: { left: 170, right: 113 },
    spacing: { before: 120, after: 160, line: 300 },
    alignment: AlignmentType.JUSTIFIED,
  })];
}

function dung(n) {
  switch (n.t) {
    case 'h1':
      return [new Paragraph({
        heading: HeadingLevel.HEADING_1,
        children: [new TextRun({ text: (n.so ? 'CHƯƠNG ' + n.so + '. ' : '') + n.text.toUpperCase(), font: FONT })],
      })];
    case 'h2':
      return [new Paragraph({ heading: HeadingLevel.HEADING_2, children: [new TextRun({ text: (n.so ? n.so + '. ' : '') + n.text, font: FONT })] })];
    case 'h3':
      return [new Paragraph({ heading: HeadingLevel.HEADING_3, children: [new TextRun({ text: (n.so ? n.so + '. ' : '') + n.text, font: FONT })] })];
    case 'p': return [doanVan(n)];
    case 'ul': { const r = []; danhSach(n.items, 'gach', 0, r); return r; }
    case 'ol': { const r = []; soDanhSach++; danhSach(n.items, 'so', 0, r, soDanhSach); return r; }
    case 'hinh': return hinhAnh(n);
    case 'bang': return bangDocx(n);
    case 'ma': return doanMa(n);
    case 'ghichu': return ghiChuDocx(n);
    case 'ngat': return [new Paragraph({ children: [], pageBreakBefore: true })];
    default: throw new Error('Loại nút không hỗ trợ: ' + n.t);
  }
}

// ============================================================ trang bìa & phần đầu
function dongTrong(n) {
  const r = [];
  for (let i = 0; i < n; i++) r.push(new Paragraph({ children: [], spacing: { after: 0 } }));
  return r;
}

function giua(text, size, extra) {
  return new Paragraph({
    alignment: AlignmentType.CENTER, spacing: { after: 60, line: 276 },
    children: [new TextRun(Object.assign({ text, font: FONT, size: size * 2 }, extra || {}))],
  });
}

function dongThongTin(nhanDong, giaTri) {
  return new Paragraph({
    tabStops: [{ type: TabStopType.LEFT, position: 4100 }, { type: TabStopType.LEFT, position: 6600 }],
    indent: { left: 1200 },
    spacing: { after: 100 },
    children: [new TextRun({ text: nhanDong, font: FONT, size: 28, bold: true }), new TextRun({ text: '\t' + giaTri, font: FONT, size: 28 })],
  });
}

/** Logo trường, cỡ 3,53 cm như trong mẫu bìa của trường. */
function logoTruong() {
  const { w, h, data } = kichThuocPng(BIA.logo);
  const rong = Math.round(3.53 / 2.54 * 96);
  return new Paragraph({
    alignment: AlignmentType.CENTER, spacing: { before: 240, after: 240 },
    children: [new ImageRun({
      type: 'png', data, transformation: { width: rong, height: Math.round(rong * h / w) },
      altText: { name: 'Logo', title: 'Logo trường', description: 'Logo Trường Đại học Sư phạm Kỹ thuật – Đại học Đà Nẵng' },
    })],
  });
}

const trangBia = [
  giua(BIA.daiHoc, 14, { bold: true }),
  giua(BIA.truong, 14, { bold: true }),
  giua(BIA.khoa, 14, { bold: true }),
  logoTruong(),
  giua('BÁO CÁO HỌC PHẦN', 18, { bold: true, color: XANH }),
  giua(BIA.hocPhan, 16, { bold: true }),
  ...dongTrong(1),
  giua('ĐỀ TÀI', 14, { bold: true, color: '7F7F7F' }),
  giua('XÂY DỰNG HỆ THỐNG', 22, { bold: true, color: 'C2410C' }),
  giua('QUẢN LÝ NHÂN VIÊN NHÀ HÀNG', 22, { bold: true, color: 'C2410C' }),
  giua('QUY MÔ VỪA VÀ NHỎ', 22, { bold: true, color: 'C2410C' }),
  giua('Lưu trữ dữ liệu bằng XML · XSD · DTD · XPath · XSLT — C# Windows Forms', 13, { italics: true, color: '404040' }),
  ...dongTrong(4),
  dongThongTin('Giảng viên hướng dẫn:', BIA.giangVien),
  dongThongTin('Lớp học phần:', BIA.lopHocPhan),
  // Nhóm: mỗi người một dòng "Họ tên – MSSV" như mẫu bìa của trường; một người: tên in hoa và dòng mã sinh viên.
  ...(BIA.nhom
    ? BIA.sinhVien.map((s, i) => dongThongTin(i === 0 ? 'Sinh viên thực hiện:' : '', s.ten + '\t– ' + s.mssv))
    : [dongThongTin('Sinh viên thực hiện:', BIA.sinhVien[0].ten.toUpperCase()), dongThongTin('Mã sinh viên:', BIA.sinhVien[0].mssv)]),
  ...dongTrong(4),
  giua(BIA.noiLam + ', ' + BIA.thoiGian, 13, { italics: true }),
];

/** Tiêu đề phần đầu. trangMoi: sang trang mới; khongMucLuc: không đưa vào Mục lục (dùng cho chính tiêu đề MỤC LỤC). */
function tieuDeTruoc(text, opts) {
  opts = opts || {};
  return new Paragraph({
    style: opts.khongMucLuc ? 'TieuDeMucLuc' : 'TieuDeTruoc',
    pageBreakBefore: !!opts.trangMoi,
    children: [new TextRun({ text, font: FONT })],
  });
}

/** Ô bảng ở trang "Thông tin nộp bài". */
function oNopBai(doanVan, rong, dau) {
  return new TableCell({
    width: { size: rong, type: WidthType.DXA },
    margins: { top: 90, bottom: 90, left: 120, right: 120 },
    verticalAlign: VerticalAlign.CENTER,
    shading: dau ? { type: ShadingType.CLEAR, color: 'auto', fill: 'D9E2F3' } : undefined,
    children: doanVan,
  });
}

function dongNopBai(text, extra) {
  return new Paragraph({ spacing: { after: 30, line: 276 }, children: [new TextRun(Object.assign({ text, font: FONT, size: 26 }, extra || {}))] });
}

function lienKetNopBai(url) {
  return new Paragraph({
    spacing: { after: 30, line: 276 },
    children: [new ExternalHyperlink({ link: url, children: [new TextRun({ text: url, font: FONT, size: 24, color: '0563C1', underline: {} })] })],
  });
}

/** Trang "Thông tin nộp bài": thông tin nhóm và các liên kết bấm được tới mã nguồn, video demo. */
function trangNopBai() {
  const L = BIA.lienKet;
  const rong1 = 2600, rong2 = RONG_TRANG - rong1;
  const hang = [
    ['Đề tài', [dongNopBai('Xây dựng hệ thống quản lý nhân viên nhà hàng quy mô vừa và nhỏ')]],
    ['Học phần', [dongNopBai('Công nghệ XML · Lớp học phần ' + BIA.lopHocPhan)]],
    ['Giảng viên hướng dẫn', [dongNopBai(BIA.giangVien)]],
    ['Nhóm thực hiện', BIA.sinhVien.map((s, i) => dongNopBai(s.ten + ' – ' + s.mssv + (i === 0 && BIA.nhom ? ' (nhóm trưởng)' : '')))],
    ['Mã nguồn (GitHub)', [lienKetNopBai(L.github)]],
    ['Video demo', [lienKetNopBai(L.video),
      dongNopBai('Bấm liên kết để tải video (2 phút 36 giây, 6 MB, có phụ đề) rồi mở bằng trình phát video.', { italics: true, size: 24, color: '595959' })]],
    ['Cách chạy', [dongNopBai('Trên trang GitHub chọn Code → Download ZIP (hoặc git clone), giải nén, mở QuanLyNhanVienNhaHang.sln bằng Visual Studio 2022 và nhấn F5.')]],
    ['Tài khoản dùng thử', [dongNopBai('admin / admin123 (Quản trị) · quanly / quanly123 (Quản lý) · ketoan / ketoan123 (Kế toán)')]],
  ];
  return [
    new Paragraph({
      alignment: AlignmentType.JUSTIFIED, spacing: { after: 240, line: 312 },
      children: [new TextRun({ text: 'Nhóm nộp một file Word là báo cáo này. Mã nguồn và video demo được lưu trên GitHub theo các liên kết dưới đây; bấm vào liên kết để mở.', font: FONT })],
    }),
    new Table({
      width: { size: RONG_TRANG, type: WidthType.DXA },
      columnWidths: [rong1, rong2],
      layout: TableLayoutType.FIXED, // giữ bề rộng cột, liên kết dài tự xuống dòng thay vì làm bảng tràn lề
      rows: hang.map(([nhan, noiDung]) => new TableRow({
        cantSplit: true,
        children: [oNopBai([dongNopBai(nhan, { bold: true })], rong1, true), oNopBai(noiDung, rong2, false)],
      })),
    }),
  ];
}

const phanDau = [];
const loiCamOn = path.join(__dirname, 'noi-dung', 'phan-dau.js');
const pd = fs.existsSync(loiCamOn) ? require(loiCamOn)(T, BIA) : { loiCamOn: [], nhanXet: true, vietTat: [] };
// Thầy yêu cầu nộp một file Word kèm link mã nguồn và video: trang này đứng ngay sau bìa.
if (BIA.lienKet) {
  phanDau.push(tieuDeTruoc('THÔNG TIN NỘP BÀI'));
  phanDau.push(...trangNopBai());
}
phanDau.push(tieuDeTruoc('LỜI CẢM ƠN', { trangMoi: !!BIA.lienKet }));
for (const n of pd.loiCamOn) phanDau.push(...dung(n));
if (pd.nhanXet) {
  phanDau.push(tieuDeTruoc('NHẬN XÉT CỦA GIẢNG VIÊN HƯỚNG DẪN', { trangMoi: true }));
  for (let i = 0; i < 22; i++) {
    phanDau.push(new Paragraph({
      tabStops: [{ type: TabStopType.RIGHT, position: RONG_TRANG, leader: 'dot' }],
      children: [new TextRun({ text: '\t', font: FONT })], spacing: { after: 0, line: 420 },
    }));
  }
  phanDau.push(new Paragraph({ alignment: AlignmentType.RIGHT, spacing: { before: 240 }, children: [new TextRun({ text: BIA.noiLam + ', ngày …… tháng …… năm 2026', font: FONT, italics: true })] }));
  phanDau.push(new Paragraph({ alignment: AlignmentType.RIGHT, indent: { right: 900 }, children: [new TextRun({ text: 'Giảng viên hướng dẫn', font: FONT, bold: true })] }));
}
phanDau.push(tieuDeTruoc('MỤC LỤC', { trangMoi: true, khongMucLuc: true }));
// Mục lục gồm cả các trang phần đầu (kiểu TieuDeTruoc, số trang La Mã) như mẫu báo cáo của trường.
phanDau.push(new TableOfContents('MỤC LỤC', { hyperlink: true, headingStyleRange: '1-3', stylesWithLevels: [new StyleLevel('TieuDeTruoc', 1)] }));
phanDau.push(tieuDeTruoc('DANH MỤC HÌNH', { trangMoi: true }));
phanDau.push(new TableOfContents('DANH MỤC HÌNH', { hyperlink: true, stylesWithLevels: [new StyleLevel('TenHinh', 1)] }));
phanDau.push(tieuDeTruoc('DANH MỤC BẢNG', { trangMoi: true }));
phanDau.push(new TableOfContents('DANH MỤC BẢNG', { hyperlink: true, stylesWithLevels: [new StyleLevel('TenBang', 1)] }));
if (pd.vietTat && pd.vietTat.length) {
  phanDau.push(tieuDeTruoc('DANH MỤC TỪ VIẾT TẮT', { trangMoi: true }));
  const b = bangDocx({ t: 'bang', cot: ['Từ viết tắt', 'Ý nghĩa'], dong: pd.vietTat, rong: [1, 3], chuThich: 'Các từ viết tắt sử dụng trong báo cáo', nhan: 'Bảng 0.1' });
  phanDau.push(...b.slice(1)); // không đưa vào danh mục bảng
}

// ============================================================ nội dung chính
const thanBai = [];
for (const n of nut) thanBai.push(...dung(n));

// ============================================================ tài liệu
const kieuChuan = { run: { font: FONT, size: 26 }, paragraph: { spacing: { line: 312 } } };
const doc = new Document({
  creator: BIA.sinhVien.map((s) => s.ten).join(', '),
  title: 'Báo cáo đồ án: Xây dựng hệ thống quản lý nhân viên nhà hàng quy mô vừa và nhỏ',
  description: 'Đồ án môn Công nghệ XML — C# WinForms, XML, XSD, XPath, XSLT',
  styles: {
    default: { document: kieuChuan },
    paragraphStyles: [
      { id: 'Heading1', name: 'Heading 1', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { font: FONT, size: 32, bold: true, color: XANH },
        paragraph: { alignment: AlignmentType.CENTER, spacing: { before: 0, after: 360 }, pageBreakBefore: true, keepNext: true, outlineLevel: 0 } },
      { id: 'Heading2', name: 'Heading 2', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { font: FONT, size: 28, bold: true, color: '000000' },
        paragraph: { spacing: { before: 240, after: 120 }, keepNext: true, outlineLevel: 1 } },
      { id: 'Heading3', name: 'Heading 3', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { font: FONT, size: 26, bold: true, italics: true, color: '000000' },
        paragraph: { spacing: { before: 180, after: 100 }, keepNext: true, outlineLevel: 2 } },
      // Tên kiểu trùng id vì trường \t của Mục lục so khớp theo tên kiểu.
      { id: 'TieuDeTruoc', name: 'TieuDeTruoc', basedOn: 'Normal', next: 'Normal',
        run: { font: FONT, size: 32, bold: true, color: XANH },
        paragraph: { alignment: AlignmentType.CENTER, spacing: { before: 0, after: 360 } } },
      { id: 'TieuDeMucLuc', name: 'TieuDeMucLuc', basedOn: 'TieuDeTruoc', next: 'Normal' },
      { id: 'TenHinh', name: 'TenHinh', basedOn: 'Normal', next: 'Normal',
        run: { font: FONT, size: 24, italics: true },
        paragraph: { alignment: AlignmentType.CENTER, spacing: { before: 0, after: 240, line: 276 } } },
      { id: 'TenBang', name: 'TenBang', basedOn: 'Normal', next: 'Normal',
        run: { font: FONT, size: 24 },
        paragraph: { alignment: AlignmentType.CENTER, spacing: { before: 200, after: 80, line: 276 }, keepNext: true } },
      { id: 'TenMa', name: 'Ten doan ma', basedOn: 'Normal', next: 'Normal',
        run: { font: FONT, size: 24, italics: true },
        paragraph: { alignment: AlignmentType.CENTER, spacing: { before: 0, after: 240, line: 276 } } },
    ],
  },
  numbering: {
    config: [
      { reference: 'gach', levels: [
        { level: 0, format: LevelFormat.BULLET, text: '–', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 851, hanging: 284 } } } },
        { level: 1, format: LevelFormat.BULLET, text: '+', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 1418, hanging: 284 } } } },
        { level: 2, format: LevelFormat.BULLET, text: '•', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 1985, hanging: 284 } } } },
      ] },
      { reference: 'so', levels: [
        { level: 0, format: LevelFormat.DECIMAL, text: '%1.', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 851, hanging: 340 } } } },
        { level: 1, format: LevelFormat.LOWER_LETTER, text: '%2)', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 1418, hanging: 340 } } } },
      ] },
    ],
  },
  sections: [
    {
      properties: {
        page: {
          size: { width: 11906, height: 16838 },
          margin: { top: 1134, bottom: 1134, left: 1701, right: 1134 },
          borders: {
            pageBorders: { display: PageBorderDisplay.ALL_PAGES, offsetFrom: PageBorderOffsetFrom.TEXT },
            pageBorderTop: { style: BorderStyle.THICK_THIN_MEDIUM_GAP, size: 24, color: XANH, space: 24 },
            pageBorderBottom: { style: BorderStyle.THIN_THICK_MEDIUM_GAP, size: 24, color: XANH, space: 24 },
            pageBorderLeft: { style: BorderStyle.THICK_THIN_MEDIUM_GAP, size: 24, color: XANH, space: 24 },
            pageBorderRight: { style: BorderStyle.THIN_THICK_MEDIUM_GAP, size: 24, color: XANH, space: 24 },
          },
        },
      },
      children: trangBia,
    },
    {
      properties: {
        page: {
          size: { width: 11906, height: 16838 },
          margin: { top: 1134, bottom: 1134, left: 1701, right: 1134 },
          pageNumbers: { start: 1, formatType: NumberFormat.LOWER_ROMAN },
        },
      },
      footers: { default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER, children: [new TextRun({ children: [PageNumber.CURRENT], font: FONT, size: 24 })] })] }) },
      children: phanDau,
    },
    {
      properties: {
        page: {
          size: { width: 11906, height: 16838 },
          margin: { top: 1134, bottom: 1134, left: 1701, right: 1134, header: 567, footer: 567 },
          pageNumbers: { start: 1, formatType: NumberFormat.DECIMAL },
        },
      },
      headers: { default: new Header({ children: [new Paragraph({
        alignment: AlignmentType.RIGHT,
        border: { bottom: { style: BorderStyle.SINGLE, size: 4, color: 'A6A6A6', space: 2 } },
        children: [new TextRun({ text: 'Đồ án Công nghệ XML — Hệ thống quản lý nhân viên nhà hàng', font: FONT, size: 20, italics: true, color: '595959' })],
      })] }) },
      footers: { default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER, children: [new TextRun({ children: [PageNumber.CURRENT], font: FONT, size: 24 })] })] }) },
      children: thanBai,
    },
  ],
});

Packer.toBuffer(doc).then((buf) => {
  fs.mkdirSync(path.dirname(DAU_RA), { recursive: true });
  fs.writeFileSync(DAU_RA, buf);
  const soHinh = nut.filter((n) => n.t === 'hinh').length;
  const soBang = nut.filter((n) => n.t === 'bang').length;
  console.log('Đã tạo ' + DAU_RA + ' — ' + nut.length + ' nút, ' + soHinh + ' hình, ' + soBang + ' bảng.');
});
