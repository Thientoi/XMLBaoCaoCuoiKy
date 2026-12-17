// Phần đầu báo cáo: lời cảm ơn, trang nhận xét, danh mục từ viết tắt.
'use strict';
const hoaDau = (s) => s.charAt(0).toUpperCase() + s.slice(1);
// Khi đã biết tên giảng viên hướng dẫn thì nêu tên, còn chưa biết (ô chấm) thì viết chung "Thầy/Cô hướng dẫn".
const nguoiHuongDan = (B) => (B.giangVien && /[A-Za-zÀ-ỹ]/.test(B.giangVien) ? 'thầy ' + B.giangVien + ', giảng viên hướng dẫn,' : 'Thầy/Cô hướng dẫn');

// B: thông tin bìa (B.xung = "chúng em" khi làm nhóm, "em" khi làm một mình).
module.exports = (T, B) => ({
  loiCamOn: [
    T.p(`Lời đầu tiên, ${B.xung} xin gửi lời cảm ơn chân thành đến quý Thầy, Cô Khoa Công nghệ số, Trường Đại học Sư phạm Kỹ thuật – Đại học Đà Nẵng đã tận tình truyền đạt kiến thức nền tảng trong suốt quá trình học tập, đặc biệt là những kiến thức về ngôn ngữ XML và các công nghệ liên quan như XML Schema, XPath và XSLT — nền tảng trực tiếp để ${B.xung} thực hiện đồ án này.`),
    T.p(`${hoaDau(B.xung)} xin bày tỏ lòng biết ơn sâu sắc đến ${nguoiHuongDan(B)} đã định hướng đề tài, góp ý về cách phân tích nghiệp vụ và thiết kế dữ liệu, giúp ${B.xung} hoàn thiện sản phẩm theo hướng thực tế và bài bản hơn.`),
    T.p(`Trong quá trình khảo sát nghiệp vụ, ${B.xung} cũng nhận được nhiều chia sẻ hữu ích về cách sắp xếp ca làm, chấm công và tính lương tại các nhà hàng quy mô vừa và nhỏ; những thông tin đó giúp hệ thống bám sát nhu cầu sử dụng thực tế.`),
    T.p(`Mặc dù đã cố gắng hoàn thành đồ án với tất cả sự nỗ lực, báo cáo khó tránh khỏi những thiếu sót. ${hoaDau(B.xung)} rất mong nhận được sự góp ý của quý Thầy, Cô để đề tài được hoàn thiện hơn.`),
    T.p(`${hoaDau(B.xung)} xin chân thành cảm ơn!`),
    T.p('*' + B.noiLam + ', ' + B.thoiGian + '*', { canh: 'giua', thutTrai: 4536 }),
    T.p(B.nhom ? '**Nhóm sinh viên thực hiện**' : '**Sinh viên thực hiện**', { canh: 'giua', thutTrai: 4536 }),
    ...B.sinhVien.map((s) => T.p(s.ten, { canh: 'giua', thutTrai: 4536 })),
  ],
  nhanXet: false, // không in trang "Nhận xét của giảng viên hướng dẫn" (theo yêu cầu của nhóm)
  vietTat: [
    ['XML', 'eXtensible Markup Language — ngôn ngữ đánh dấu mở rộng'],
    ['XSD', 'XML Schema Definition — ngôn ngữ định nghĩa lược đồ XML'],
    ['DTD', 'Document Type Definition — định nghĩa kiểu tài liệu'],
    ['XPath', 'XML Path Language — ngôn ngữ định vị nút trong tài liệu XML'],
    ['XSLT', 'eXtensible Stylesheet Language Transformations — ngôn ngữ biến đổi XML'],
    ['HTML', 'HyperText Markup Language — ngôn ngữ đánh dấu siêu văn bản'],
    ['W3C', 'World Wide Web Consortium — tổ chức xây dựng các chuẩn cho Web'],
    ['DOM', 'Document Object Model — mô hình đối tượng tài liệu'],
    ['LINQ', 'Language-Integrated Query — truy vấn tích hợp ngôn ngữ của .NET'],
    ['GUI', 'Graphical User Interface — tầng giao diện'],
    ['BUS', 'Business Logic Layer — tầng xử lý nghiệp vụ'],
    ['DAL', 'Data Access Layer — tầng truy cập dữ liệu'],
    ['DTO', 'Data Transfer Object — đối tượng truyền dữ liệu giữa các tầng'],
    ['CRUD', 'Create, Read, Update, Delete — thêm, đọc, sửa, xóa'],
    ['CSDL', 'Cơ sở dữ liệu'],
    ['PK / FK', 'Primary Key / Foreign Key — khóa chính / khóa ngoại (tham chiếu)'],
    ['BHXH, BHYT, BHTN', 'Bảo hiểm xã hội, bảo hiểm y tế, bảo hiểm thất nghiệp'],
    ['CCCD', 'Căn cước công dân'],
    ['POS', 'Point of Sale — hệ thống bán hàng tại quầy'],
    ['TTG, BTG', 'Toàn thời gian, bán thời gian (loại hình làm việc của nhân viên)'],
    ['NV, BP, PC, CC', 'Tiền tố mã: nhân viên, bộ phận, phân ca, chấm công'],
    ['PBKDF2', 'Password-Based Key Derivation Function 2 — hàm băm mật khẩu có muối'],
  ],
});
