

namespace PNH.DTO
{
    public class SanPhamDTO
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal DonGia { get; set; }
        public SanPhamDTO(string maSP, string tenSP, decimal donGia)
        {
            MaSP = maSP;
            TenSP = tenSP;
            DonGia = donGia;
        }
    }
}
