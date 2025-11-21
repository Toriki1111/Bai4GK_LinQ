namespace PNH.DTO
{
    public class ChiTietPhieuNhapDTO
    {
        public string MaPhieuNhap { get; set; }
        public string MaSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien
        {
            get { return SoLuong * DonGia; }
        }
        public ChiTietPhieuNhapDTO(string maPhieuNhap, string maSanPham, int soLuong, decimal donGia)
        {
            MaPhieuNhap = maPhieuNhap;
            MaSanPham = maSanPham;
            SoLuong = soLuong;
            DonGia = donGia;
        }
    }
}