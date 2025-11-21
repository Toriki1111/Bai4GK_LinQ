using System;
using System.Collections.Generic;
using PNH.DTO;
using PNH.DAO;

namespace PNH.BUS
{
    public class PhieuNhapBUS
    {
        private PhieuNhapDAO dao = new PhieuNhapDAO();

        public List<PhieuNhapDTO> GetAllMaPhieuNhap()
        {
            return dao.GetAllMaPhieuNhap();
        }

        public PhieuNhapDTO GetPhieuNhapById(string maPN)
        {
            if (string.IsNullOrWhiteSpace(maPN))
            {
                return null;
            }
            return dao.GetPhieuNhapById(maPN);
        }

        public bool InsertPhieuNhap(PhieuNhapDTO pn)
        {
            if (string.IsNullOrWhiteSpace(pn.MaPhieuNhap))
            {
                throw new Exception("Mã phiếu nhập không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(pn.MaNhaCungCap))
            {
                throw new Exception("Vui lòng chọn nhà cung cấp.");
            }
            return dao.Insert(pn);
        }
        public bool UpdatePhieuNhap(PhieuNhapDTO pn)
        {
            if (string.IsNullOrWhiteSpace(pn.MaPhieuNhap))
            {
                throw new Exception("Mã phiếu nhập không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(pn.MaNhaCungCap))
            {
                throw new Exception("Vui lòng chọn nhà cung cấp.");
            }
            return dao.Update(pn);
        }
    }
}
