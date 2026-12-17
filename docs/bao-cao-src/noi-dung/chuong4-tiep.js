'use strict';
// Phần 4.6 – 4.8 của Chương 4: báo cáo XSLT, giao diện chương trình, kiểm thử.
const fs = require('fs');
const path = require('path');

module.exports = (T) => {
  const P = 'QuanLyNhanVienNhaHang/';
  const MH = 'docs/hinh/man-hinh/';
  const BC = 'docs/hinh/bao-cao/';

  // Bảng kiểm thử lấy trực tiếp từ kết quả chạy tools\KiemThu.ps1 (docs\kiem-thu.json)
  const fileKt = path.join(T.ROOT, 'docs', 'kiem-thu.json');
  let kiemThu = [];
  if (fs.existsSync(fileKt)) kiemThu = JSON.parse(fs.readFileSync(fileKt, 'utf8').replace(/^﻿/, ''));
  const soDat = kiemThu.filter((k) => k.KetQua === 'Đạt').length;

  // Khoảng dữ liệu mẫu giống DuLieuMauBUS.TaoDuLieuMau: từ đầu tháng (hiện tại - 3) đến hôm nay + 13 ngày.
  const homNay = new Date();
  const dauDuLieu = new Date(homNay.getFullYear(), homNay.getMonth() - 3, 1);
  const cuoiDuLieu = new Date(homNay.getFullYear(), homNay.getMonth(), homNay.getDate() + 13);
  const hai = (n) => String(n).padStart(2, '0');
  const ngayVN = (d) => hai(d.getDate()) + '/' + hai(d.getMonth() + 1) + '/' + d.getFullYear();

  const xsltMuenchian = (() => {
    try { return T.trichDong(P + 'Reports/BangLuong.xslt', 1, 40); } catch (e) { return ''; }
  })();

  return [
    // =====================================================================
    T.h2('Báo cáo bằng XSLT'),
    T.p('Lớp `BaoCaoBUS` biên dịch các file `.xslt` trong thư mục `Reports` bằng `XslCompiledTransform` (lưu bộ đệm theo đường dẫn, cho phép hàm `document()`, tắt script), truyền tham số qua `XsltArgumentList` (tháng, năm, mã nhân viên, tên và địa chỉ nhà hàng, ngày in, đường dẫn thư mục dữ liệu) rồi ghi kết quả ra file HTML trong thư mục tạm để hiển thị trong cửa sổ xem báo cáo (in, xem trước khi in, lưu, mở bằng trình duyệt). Riêng số tiền bằng chữ được tính bằng C# (`DocSoThanhChu`) và gắn vào bản sao “làm giàu” của bảng lương trước khi biến đổi.'),
    T.bang(['Mẫu XSLT', 'Nguồn dữ liệu', 'Kỹ thuật nổi bật', 'Kết quả'], [
      ['PhieuLuong.xslt', 'BangLuong của tháng (Luong.xml)', 'Tham số maNV; một phiếu mỗi trang in; bảng thu nhập – khấu trừ', 'HTML'],
      ['BangLuong.xslt', 'BangLuong của tháng', 'Nhóm Muenchian theo bộ phận, dòng cộng nhóm, tổng cộng', 'HTML (khổ ngang)'],
      ['DanhSachNhanVien.xslt', 'NhanVien.xml', 'document() đọc BoPhan.xml, nhóm theo bộ phận', 'HTML'],
      ['BangChamCong.xslt', 'XML trung gian từ ChamCongBUS', 'Ma trận nhân viên × ngày, tô màu ký hiệu, chú giải', 'HTML'],
      ['LichPhanCa.xslt', 'PhanCa.xml', 'Lọc khoảng ngày bằng number(translate()), document() đọc NhanVien.xml, CaLam.xml', 'HTML'],
      ['BangLuongExcel.xslt', 'Luong.xml', 'method="xml", SpreadsheetML 2003, công thức SUM, cố định dòng tiêu đề', 'Excel (.xml)'],
      ['DanhSachNhanVienExcel.xslt', 'NhanVien.xml', 'SpreadsheetML 2003, document() đọc BoPhan.xml', 'Excel (.xml)'],
    ], [4.3, 2.7, 4.0, 1.6], 'Các mẫu báo cáo XSLT', 'xslt'),
    T.ma(xsltMuenchian || '(xem Reports/BangLuong.xslt)', 'Phần đầu Reports/BangLuong.xslt: khai báo tham số, định dạng số kiểu Việt Nam và khóa nhóm', 'xsltbangluong'),
    T.hinh(BC + '1_PhieuLuong.png', 13, 'Phiếu lương sinh bằng XSLT từ Luong.xml', 'hinhphieuluong'),
    T.hinh(BC + '2_BangLuong.png', 16, 'Bảng lương tháng nhóm theo bộ phận (phương pháp Muenchian)', 'hinhbangluong'),
    T.hinh(BC + '4_BangChamCong.png', 16, 'Bảng chấm công tháng dạng ký hiệu', 'hinhbangchamcong'),

    // =====================================================================
    T.h2('Giao diện chương trình'),
    T.p('Phần này trình bày các màn hình chính theo đúng luồng sử dụng. Ảnh chụp được tạo tự động bằng công cụ `tools\\ChupManHinh.ps1` ngày ' + ngayVN(homNay)
      + ' trên bộ dữ liệu mẫu do chương trình sinh ra (32 nhân viên, 7 bộ phận, 3 ca; lịch làm việc từ ' + ngayVN(dauDuLieu) + ' đến ' + ngayVN(cuoiDuLieu)
      + '; bảng lương ba tháng gần nhất ở ba trạng thái Đã thanh toán, Đã chốt, Tạm tính).'),
    T.h3('Đăng nhập và màn hình tổng quan'),
    T.p('Màn hình đăng nhập kiểm tra tài khoản trong `TaiKhoan.xml` (mật khẩu băm PBKDF2). Sau khi đăng nhập, thanh điều hướng chỉ hiển thị các chức năng phù hợp với vai trò; thanh trạng thái phía dưới cho biết thư mục dữ liệu và số file XML hợp lệ theo XSD. Màn hình Tổng quan gồm lời chào kèm các nút đi nhanh theo luồng nghiệp vụ Nhân viên → Phân ca → Chấm công → Tính lương → Thống kê (nút của chức năng mà vai trò không được dùng sẽ mờ đi), năm thẻ số liệu trong ngày (nhân viên đang làm, số ca, tỷ lệ đã chấm công, số lượt đi muộn, quỹ lương tháng trước), lịch làm việc hôm nay với trạng thái chấm công từng người, biểu đồ nhân sự theo bộ phận và biểu đồ giờ công bảy ngày gần nhất; ở màn hình rộng có thêm danh sách sinh nhật trong tháng.'),
    T.hinh(MH + 'dang-nhap.png', 13, 'Màn hình đăng nhập', 'mhdangnhap'),
    T.hinh(MH + 'tong-quan.png', 16, 'Màn hình Tổng quan', 'mhtongquan'),
    T.h3('Quản lý nhân viên và bộ phận'),
    T.p('Màn hình Nhân viên hỗ trợ tìm kiếm không dấu ngay khi gõ, lọc theo bộ phận, trạng thái, loại hình; bảng danh sách có nhãn trạng thái màu; khung bên phải hiển thị hồ sơ, tình hình chấm công tháng và lương gần đây. Hộp thoại hồ sơ kiểm tra dữ liệu và hiển thị lỗi ngay trên form. Màn hình Bộ phận có thẻ số liệu cho từng bộ phận, danh sách nhân viên thuộc bộ phận và chọn trưởng bộ phận.'),
    T.hinh(MH + 'nhan-vien.png', 16, 'Màn hình Quản lý nhân viên', 'mhnhanvien'),
    T.hinh(MH + 'nhan-vien-chi-tiet.png', 13, 'Hộp thoại cập nhật hồ sơ nhân viên', 'mhnvct'),
    T.hinh(MH + 'bo-phan.png', 16, 'Màn hình Quản lý bộ phận', 'mhbophan'),
    T.h3('Ca làm việc và phân ca'),
    T.p('Biểu đồ 24 giờ thể hiện trực quan khung giờ của từng ca, kể cả ca tối qua đêm. Màn hình Phân ca hiển thị lịch tuần dạng lưới nhân viên × ngày: mỗi ca là một ô màu, ca đã chấm công có dấu ✓; bấm vào ô để phân hoặc hủy ca; bảng định biên bên dưới cảnh báo ca sắp đủ hoặc đã đủ người. Hộp thoại Phân ca hàng loạt cho phép chọn nhiều nhân viên, nhiều ca, khoảng ngày và các thứ trong tuần.'),
    T.hinh(MH + 'ca-lam.png', 16, 'Màn hình Ca làm việc với biểu đồ 24 giờ', 'mhcalam'),
    T.hinh(MH + 'phan-ca.png', 16, 'Màn hình Phân ca — lịch tuần và định biên', 'mhphanca'),
    T.hinh(MH + 'phan-ca-hang-loat.png', 13, 'Hộp thoại Phân ca hàng loạt', 'mhphancahl'),
    T.h3('Chấm công'),
    T.p('Tab “Theo ngày” liệt kê các ca đã phân trong ngày kèm trạng thái chấm công; khung bên phải cho phép chấm giờ vào/ra theo giờ hiện tại hoặc nhập tay, chọn nghỉ có phép/không phép và xem trước kết quả tính công trước khi lưu. Tab “Tổng hợp tháng” và “Bảng chấm công tháng” tổng hợp số liệu từng nhân viên và in bảng chấm công dạng ký hiệu.'),
    T.hinh(MH + 'cham-cong.png', 16, 'Màn hình Chấm công theo ngày', 'mhchamcong'),
    T.hinh(MH + 'cham-cong-thang.png', 16, 'Bảng chấm công tháng trên giao diện', 'mhchamcongthang'),
    T.h3('Bảng lương'),
    T.p('Thanh công cụ của màn hình Bảng lương gồm ô chọn kỳ lương (mỗi kỳ có chấm màu theo trạng thái), nhãn trạng thái và các thao tác theo vòng đời bảng lương: Tính lương/Tính lại (hệ thống kiểm tra trước và cảnh báo nếu còn ca chưa chấm công), Chốt bảng lương, Mở khóa (chỉ Quản trị), Đánh dấu đã thanh toán, Xóa bảng tạm tính; menu Báo cáo xuất phiếu lương của nhân viên đang chọn, in tất cả phiếu, bảng lương HTML và Excel. Năm thẻ số liệu tóm tắt số nhân viên, tổng thu nhập, tổng khấu trừ, tổng thực lĩnh và mức trung bình. Khung bên phải trình bày phiếu lương của nhân viên đang chọn: từng khoản thu nhập và khấu trừ, thực lĩnh bằng số và bằng chữ, phần giải thích công thức tính và ô điều chỉnh thưởng khác, khấu trừ khác (khóa lại khi bảng lương đã chốt). Kỳ chưa có bảng lương hiển thị màn hình trống kèm nút “Tính lương ngay”.'),
    T.hinh(MH + 'luong.png', 16, 'Màn hình Bảng lương', 'mhluong'),
    T.h3('Thống kê'),
    T.p('Màn hình Thống kê có ba thẻ: Nhân sự (số lượng theo bộ phận, tình trạng, giới tính, loại hình, độ tuổi, thâm niên), Chấm công và giờ công (tỷ lệ đúng giờ, trạng thái chấm công, giờ làm theo bộ phận và theo ngày, xếp hạng đi muộn) và Lương (quỹ lương theo bộ phận, cơ cấu thu nhập, xu hướng sáu tháng). Số liệu được tính bằng LINQ to XML trực tiếp trên các file XML; các nút báo cáo (danh sách nhân viên, bảng chấm công, bảng lương) chỉ hiện với vai trò có quyền tương ứng.'),
    T.hinh(MH + 'thong-ke.png', 16, 'Màn hình Thống kê — nhân sự', 'mhthongke'),
    T.hinh(MH + 'thong-ke-cham-cong.png', 16, 'Màn hình Thống kê — chấm công và giờ công', 'mhthongkecc'),
    T.hinh(MH + 'thong-ke-luong.png', 16, 'Màn hình Thống kê — lương', 'mhthongkeluong'),
    T.h3('Công cụ XML'),
    T.p('Màn hình Công cụ XML là nơi trình diễn các kỹ thuật XML của đề tài. Cây bên trái liệt kê 33 file của hệ thống theo nhóm (dữ liệu XML, lược đồ XSD, DTD, XSLT) kèm dấu hợp lệ, số bản ghi và dung lượng. Thẻ Nội dung hiển thị file có tô màu cú pháp (thẻ, thuộc tính, giá trị, chú thích); khi bật “Cho phép sửa”, nội dung chỉ được lưu sau khi kiểm tra theo XSD — lỗi được liệt kê theo dòng, cột và nhấp đúp để nhảy tới vị trí lỗi. Thẻ Truy vấn XPath chạy biểu thức bất kỳ hoặc một trong 20 câu mẫu, hiển thị giá trị đơn hoặc danh sách nút kèm đoạn XML của nút đang chọn và thời gian thực thi. Thẻ Kiểm tra hợp lệ kiểm tra từng file hoặc toàn bộ theo XSD và DTD. Thẻ Biến đổi XSLT áp dụng một biểu định kiểu lên file XML và xem trước kết quả ngay trong màn hình.'),
    T.hinh(MH + 'cong-cu-xml-noi-dung.png', 16, 'Công cụ XML — nội dung file có tô màu cú pháp', 'mhcongcund'),
    T.hinh(MH + 'cong-cu-xml.png', 16, 'Công cụ XML — truy vấn XPath', 'mhcongcu'),
    T.hinh(MH + 'cong-cu-xml-loi-xsd.png', 16, 'Công cụ XML — sửa trực tiếp bị XSD từ chối, lỗi chỉ rõ dòng và cột', 'mhcongculoi'),
    T.hinh(MH + 'cong-cu-xml-xslt.png', 16, 'Công cụ XML — biến đổi Luong.xml bằng BangLuong.xslt', 'mhcongcuxslt'),
    T.h3('Cài đặt'),
    T.p('Màn hình Cài đặt (chỉ Quản trị) có bốn thẻ. Thẻ Nhà hàng và quy định chỉnh thông tin in trên báo cáo và mọi tham số chấm công – lương (số phút cho phép đi muộn/về sớm, ngày công chuẩn, hệ số tăng ca, mức thưởng – phạt, tỷ lệ bảo hiểm, lương tối thiểu vùng), kèm ghi chú căn cứ Bộ luật Lao động 2019. Thẻ Ngày lễ quản lý danh sách ngày nghỉ lễ dùng để tính tăng ca hệ số 3. Thẻ Tài khoản thêm, sửa, khóa tài khoản, liên kết với nhân viên, đặt lại mật khẩu và hiển thị ma trận phân quyền; tài khoản đang đăng nhập không thể tự xóa hay tự khóa. Thẻ Sao lưu và dữ liệu tạo bản sao lưu .zip, phục hồi, kiểm tra toàn vẹn tám file dữ liệu theo XSD và tạo lại dữ liệu mẫu.'),
    T.hinh(MH + 'cai-dat.png', 16, 'Màn hình Cài đặt — thông tin nhà hàng và quy định', 'mhcaidat'),
    T.hinh(MH + 'cai-dat-tai-khoan.png', 16, 'Màn hình Cài đặt — tài khoản và phân quyền', 'mhcaidattk'),
    T.hinh(MH + 'cai-dat-sao-luu.png', 16, 'Màn hình Cài đặt — sao lưu, phục hồi và kiểm tra toàn vẹn', 'mhcaidatsl'),

    // =====================================================================
    T.h2('Kiểm thử'),
    T.p('Ngoài kiểm thử thủ công trên giao diện, đề tài xây dựng bộ kiểm thử tự động `tools\\KiemThu.ps1`: bộ kiểm thử nạp trực tiếp file thực thi, tạo bản sao dữ liệu mẫu trong thư mục tạm và gọi các lớp nghiệp vụ để kiểm tra từng tình huống, gồm cả các trường hợp dữ liệu sai phải bị từ chối. Kết quả lần chạy gần nhất: **' + soDat + '/' + kiemThu.length + ' tình huống đạt** ({{bang:kiemthu}}).'),
    T.bang(['Mã', 'Tình huống kiểm thử', 'Kết quả mong đợi', 'Kết quả'],
      kiemThu.map((k) => [k.Ma, k.MoTa, k.MongDoi, k.KetQua]),
      [1.1, 4.6, 4.2, 1.6], 'Kết quả kiểm thử tự động', 'kiemthu', { canh: ['giua', 'trai', 'trai', 'giua'] }),
    T.p('Một số thông điệp thực tế hệ thống trả về trong các tình huống bị từ chối: ' + kiemThu.filter((k) => ['TC03', 'TC05', 'TC12', 'TC13', 'TC21'].indexOf(k.Ma) >= 0 && k.GhiChu)
      .map((k) => k.Ma + ': *“' + String(k.GhiChu).replace(/\*/g, '') + '”*').join('; ') + '.'),
  ];
};
