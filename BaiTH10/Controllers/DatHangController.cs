using BaiTH10.Models; // Đảm bảo namespace đúng
using System;
using System.Web.Mvc;

namespace BaiTH10.Controllers // Đảm bảo namespace đúng
{
    public class DatHangController : Controller
    {
        // 1. HIỂN THỊ TRANG XÁC NHẬN ĐẶT HÀNG
        [HttpGet]
        public ActionResult DatHang()
        {
            // Kiểm tra 1: Đã đăng nhập chưa
            if (Session["kh"] == null)
            {
                return RedirectToAction("DangNhap", "Home");
            }

            // Kiểm tra 2: Giỏ hàng có rỗng không
            if (Session["gh"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            GioHang gh = (GioHang)Session["gh"];
            if (gh.lst.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            // Đã ổn, trả về View
            return View();
        }

        // 2. XỬ LÝ LƯU ĐƠN HÀNG (ĐƯỢC GỌI TỪ NÚT SUBMIT)
        [HttpPost]
        public ActionResult TaoDonDatHang(FormCollection col)
        {
            // Lấy lại thông tin từ Session
            tbl_KhachHang kh = (tbl_KhachHang)Session["kh"];
            GioHang gh = (GioHang)Session["gh"];

            // Kiểm tra lại lần nữa
            if (kh == null || gh == null || gh.lst.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            using (Model1 db = new Model1())
            {
                // -- BƯỚC 1: TẠO HÓA ĐƠN (tbl_HoaDon) --
                tbl_HoaDon hoaDon = new tbl_HoaDon();

                // Tạo Mã Hóa Đơn (string(10)) - ví dụ: "2511041510" (NămThángNgàyGiờPhút)
                hoaDon.MaHoaDon = DateTime.Now.ToString("yyMMddHHmm");
                hoaDon.NgayHoaDon = DateTime.Now;
                hoaDon.MaKH = kh.MaKhachHang;
                // Bỏ qua NgayGiao vì Model của bạn không có

                db.tbl_HoaDon.Add(hoaDon);

                // -- BƯỚC 2: TẠO CHI TIẾT HÓA ĐƠN (tbl_ChiTiet) --
                foreach (var item in gh.lst)
                {
                    tbl_ChiTiet chiTiet = new tbl_ChiTiet
                    {
                        MaHD = hoaDon.MaHoaDon, // Lấy MaHD từ Hóa Đơn vừa tạo
                        MaSP = item.sMaSach,
                        SoLuong = item.iSoLuong
                        // Đơn giá có thể được lưu ở đây nếu CSDL của bạn có cột
                    };
                    db.tbl_ChiTiet.Add(chiTiet);
                }

                // -- BƯỚC 3: LƯU TẤT CẢ THAY ĐỔI --
                db.SaveChanges();

                // -- BƯỚC 4: XÓA GIỎ HÀNG KHỎI SESSION --
                Session["gh"] = null;

                // -- BƯỚC 5: CHUYỂN TỚI TRANG THÀNH CÔNG --
                return RedirectToAction("DatHangThanhCong");
            }
        }

        // 3. TRANG THÔNG BÁO THÀNH CÔNG
        public ActionResult DatHangThanhCong()
        {
            return View();
        }
    }
}