using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PNH.DTO;
using PNH.DAO;

namespace PNH.BUS
{
    public class SanPhamBUS
    {
        private SanPhamDAO dao = new SanPhamDAO();
        public List<SanPhamDTO> GetAllSanPham()
        {
            return dao.GetAllSanPham();
        }
        public decimal GetDonGiaByMaSP(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP))
            {
                return 0;
            }
            return dao.GetDonGiaByMaSP(maSP);
        }
    }
}
