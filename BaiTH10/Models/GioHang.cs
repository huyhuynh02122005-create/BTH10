using System.Collections.Generic;
using System.Linq;

namespace BaiTH10.Models // Đảm bảo cùng namespace
{
    public class GioHang
    {
        public List<CartItem> lst;

        public GioHang()
        {
            lst = new List<CartItem>();
        }

        public GioHang(List<CartItem> lstGH)
        {
            lst = lstGH;
        }

        public int SoMatHang()
        {
            return lst.Count;
        }

        public int TongSoLuong()
        {
            return lst.Sum(n => n.iSoLuong);
        }

        public double TongThanhTien()
        {
            return lst.Sum(n => n.dThanhTien);
        }

        public int Them(string sMaSach)
        {
            CartItem sanpham = lst.Find(n => n.sMaSach == sMaSach);

            if (sanpham == null)
            {
                CartItem newItem = new CartItem(sMaSach);

                if (string.IsNullOrEmpty(newItem.sTenSach))
                {
                    return -1; 
                }
                lst.Add(newItem);
            }
            else
            {
                sanpham.iSoLuong++;
            }

            return 1; 
        }
        public void Xoa(string sMaSach)
        {
            CartItem sanpham = lst.Find(n => n.sMaSach == sMaSach);
            if (sanpham != null)
            {
                lst.Remove(sanpham);
            }
        }

     
        public void CapNhat(string sMaSach, int soLuongMoi)
        {
            CartItem sanpham = lst.Find(n => n.sMaSach == sMaSach);
            if (sanpham != null)
            {
                if (soLuongMoi > 0)
                {
                    sanpham.iSoLuong = soLuongMoi;
                }
                else 
                {
                    lst.Remove(sanpham);
                }
            }
        }
    }
}