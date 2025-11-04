namespace BaiTH10.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class tbl_HoaDon
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public tbl_HoaDon()
        {
            tbl_ChiTiet = new HashSet<tbl_ChiTiet>();
        }

        [Key]
        [StringLength(10)]
        public string MaHoaDon { get; set; }

        public DateTime? NgayHoaDon { get; set; }

        [StringLength(10)]
        public string MaKH { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<tbl_ChiTiet> tbl_ChiTiet { get; set; }

        public virtual tbl_KhachHang tbl_KhachHang { get; set; }
    }
}
