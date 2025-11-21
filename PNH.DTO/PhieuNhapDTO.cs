using System;

public class PhieuNhapDTO
{
    public string MaPhieuNhap { get; set; }
    public DateTime NgayNhap { get; set; }
    public string MaNhaCungCap { get; set; }
    public decimal ThanhTien { get; set; }
    public PhieuNhapDTO() { }
    public PhieuNhapDTO(string maPhieuNhap, DateTime ngayNhap, string maNhaCungCap, decimal thanhTien)
    {
        MaPhieuNhap = maPhieuNhap;
        NgayNhap = ngayNhap;
        MaNhaCungCap = maNhaCungCap;
        ThanhTien = thanhTien;
    }
}
