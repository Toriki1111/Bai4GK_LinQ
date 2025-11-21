using PNH.DAO_LinQ;
using PNH.DTO;
using System;
using System.Collections.Generic;
using System.Linq; // BẮT BUỘC cho các truy vấn LINQ
using System.Text;
using System.Threading.Tasks;

namespace PNH.DAO
{
    public class NhaCungCapDAO
    {

        public List<NhaCungCapDTO> GetAllNhaCungCap()
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                try
                {
                    var list = db.NhaCungCaps // Truy cập Entity Model (NhaCungCap)
                        .Select(nccEntity => new NhaCungCapDTO(
                            nccEntity.MaNCC,
                            nccEntity.TenNCC
                        ))
                        .ToList();
                    return list;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi LINQ to SQL khi lấy danh sách NCC: " + ex.Message);
                }
            }
        }
    }
}