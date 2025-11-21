
namespace PNH.DTO
{
    public class NhaCungCapDTO
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public NhaCungCapDTO(string maNCC, string tenNCC) 
        {
            MaNCC = maNCC;
            TenNCC = tenNCC;
        }
    }
}
