using System.Linq;

namespace BaiTH10.Models // Đảm bảo namespace này khớp với Model1
{
    public class CartItem
    {
        // 1. Dùng string sMaSach
        public string sMaSach { get; set; }
        public string sTenSach { get; set; }
        public string sAnhBia { get; set; }
        public double dDonGia { get; set; }
        public int iSoLuong { get; set; }

        public double dThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        // 2. Hàm tạo dùng string và Model1
        public CartItem(string MaSach)
        {
            sMaSach = MaSach;

            // 3. Dùng "Model1" (Entity Framework)
            using (Model1 db = new Model1())
            {
                // 4. Tìm sản phẩm bằng string
                tbl_SanPham sach = db.tbl_SanPham.SingleOrDefault(n => n.MaSanPham == MaSach);

                if (sach != null)
                {
                    sTenSach = sach.TenSP;
                    sAnhBia = sach.HinhAnh;
                    // 5. Chuyển đổi DonGia (từ int? sang double)
                    dDonGia = (double)sach.DonGia.GetValueOrDefault(0);
                    iSoLuong = 1;
                }
            }
        }
    }
}