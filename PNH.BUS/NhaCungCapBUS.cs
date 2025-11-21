using System;
using System.Collections.Generic;
using PNH.DTO;
using PNH.DAO;

namespace PNH.BUS
{
    public class NhaCungCapBUS
    {
        private NhaCungCapDAO dao = new NhaCungCapDAO();
        public List<NhaCungCapDTO> GetAllNhaCungCap()
        {
            return dao.GetAllNhaCungCap();
        }
    }
}
