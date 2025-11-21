using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PNH.DTO;
using PNH.DAO;

namespace PNH.BUS
{
    public class ChiTietPhieuNhapBUS
    {
        private ChiTietPhieuNhapDAO dao = new ChiTietPhieuNhapDAO();
        public List<ChiTietPhieuNhapDTO> getAllChiTietPhieuNhap()
        {
            return dao.getAllChiTietPhieuNhap();
        }

        public List<ChiTietPhieuNhapDTO> GetByMaPN(string maPN)
        {
            if (string.IsNullOrWhiteSpace(maPN))
            {
                return new List<ChiTietPhieuNhapDTO>(); 
            }
            return dao.GetByMaPN(maPN); 
        }
        public void themChiTietPhieuNhap(ChiTietPhieuNhapDTO ctpn)
        {
            if(ctpn.SoLuong <= 0 || ctpn.DonGia < 0)
            {
                throw new Exception("Số lượng và đơn giá phải lớn hơn 0");
            }
            if(string.IsNullOrEmpty(ctpn.MaPhieuNhap) || string.IsNullOrEmpty(ctpn.MaSanPham))
            {
                throw new Exception("Mã phiếu nhập và mã sản phẩm không được để trống");
            }
            bool result = dao.Upsert(ctpn);
            if (!result)
            {
                throw new Exception("Thêm/Cập nhật chi tiết phiếu nhập thất bại.");
            }
        }
        public void xoaChiTietPhieuNhap(string maPhieuNhap, string maSanPham)
        {
            if (string.IsNullOrEmpty(maPhieuNhap) || string.IsNullOrEmpty(maSanPham))
            {
                throw new Exception("Mã phiếu nhập và mã sản phẩm không được để trống");
            }

            bool result = dao.Delete(maPhieuNhap, maSanPham);
            if (!result)
            {
                throw new Exception("Xóa chi tiết thất bại.");
            }
        }
    }
}
