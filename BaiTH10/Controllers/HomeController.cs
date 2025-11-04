using BaiTH10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace BaiTH10.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            Model1 data = new Model1();
            List<tbl_SanPham> dsSanPham = data.tbl_SanPham.ToList();
            return View(dsSanPham);
        }
        public ActionResult ChiTietSP(string msp)
        {
            if (string.IsNullOrEmpty(msp))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            using (Model1 data = new Model1())
            {
                tbl_SanPham sp = data.tbl_SanPham.FirstOrDefault(s => s.MaSanPham == msp);
               
                if (sp == null)
                {
                    return HttpNotFound(); 
                }
                return View(sp);
            }
        }
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(FormCollection col)
        {

            string tenKH = col["txtName"];
            string matKhau = col["txtPass"];

            using (Model1 db = new Model1())
            {

                tbl_KhachHang kh = db.tbl_KhachHang.FirstOrDefault(k => k.TenKH == tenKH && k.MatKhau == matKhau);

                if (kh != null)
                {

                    Session["kh"] = kh;

                    return RedirectToAction("Index", "Home");
                }
                else
                {

                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng.";

                    return View();
                }
            }
        }
        public ActionResult ThemMatHang(string msp)
        {
            GioHang gh = (GioHang)Session["gh"];

            if (gh == null) 
                gh = new GioHang();

            int kq = gh.Them(msp);

            Session["gh"] = gh;

            return RedirectToAction("Index");
        }
        public ActionResult XoaMatHang(string msp)
        {
            GioHang gh = (GioHang)Session["gh"];
            if (gh != null && !string.IsNullOrEmpty(msp))
            {
                gh.Xoa(msp);
                Session["gh"] = gh; 
            }
         
            return RedirectToAction("XemGioHang");
        }
        [HttpPost]
        public ActionResult CapNhatGioHang(string msp, int soLuong)
        {
            GioHang gh = (GioHang)Session["gh"];
            if (gh != null && !string.IsNullOrEmpty(msp))
            {
                gh.CapNhat(msp, soLuong);
                Session["gh"] = gh; 
            }
           
            return RedirectToAction("XemGioHang");
        }

        public ActionResult XemGioHang()
        {
            GioHang gh = (GioHang)Session["gh"];
            if (gh == null)
            {
                gh = new GioHang();
            }
            return View(gh);
        }
    }
}