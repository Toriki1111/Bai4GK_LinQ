using PNH.DAO_LinQ;
using PNH.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels; // BẮT BUỘC để sử dụng các truy vấn LINQ

namespace PNH.DAO
{
    // Lớp Context QLPNHDataDataContext đã được truy cập trực tiếp trong Namespace này
    public class SanPhamDAO
    {
        // Loại bỏ chuỗi kết nối code cứng vì DataContext tự quản lý nó

        /// <summary>
        /// Lấy tất cả Sản phẩm (thay thế GetAllSanPham).
        /// </summary>
        public List<SanPhamDTO> GetAllSanPham()
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                // Sử dụng LINQ to SQL để truy vấn và ánh xạ sang DTO
                var list = db.SanPhams
                    .Select(spEntity => new SanPhamDTO(
                        spEntity.MaSP,
                        spEntity.TenSP,
                        spEntity.DonGia
                    ))
                    .ToList();
                return list;
            }
        }

        /// <summary>
        /// Lấy Đơn giá theo Mã SP (thay thế GetDonGiaByMaSP).
        /// </summary>
        public decimal GetDonGiaByMaSP(string MaSP)
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                // Tìm kiếm bằng LINQ và trả về DonGia (Giả định DonGia trong Entity là DonGiaNhap)
                decimal donGia = db.SanPhams
                    .Where(sp => sp.MaSP == MaSP)
                    .Select(sp => sp.DonGia)
                    .FirstOrDefault();
                return donGia;
            }
        }
       
    }
}