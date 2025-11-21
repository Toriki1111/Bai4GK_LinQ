using PNH.DAO_LinQ;
using PNH.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace PNH.DAO
{
    public class ChiTietPhieuNhapDAO
    {
        public List<ChiTietPhieuNhapDTO> getAllChiTietPhieuNhap()
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                var list = db.ChiTietPhieuNhaps
                    .Select(ctpnEntity => new ChiTietPhieuNhapDTO(
                        ctpnEntity.MaPN,
                        ctpnEntity.MaSP,
                        ctpnEntity.SoLuong,
                        ctpnEntity.DonGia
                    ))
                    .ToList();
                return list;
            }
        }

        public List<ChiTietPhieuNhapDTO> GetByMaPN(string maPN)
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                var list = db.ChiTietPhieuNhaps
                    .Where(ctpn => ctpn.MaPN == maPN)
                    .Select(ctpnEntity => new ChiTietPhieuNhapDTO(
                        ctpnEntity.MaPN,
                        ctpnEntity.MaSP,
                        ctpnEntity.SoLuong,
                        ctpnEntity.DonGia
                    ))
                    .ToList();
                return list;
            }
        }

        public bool Upsert(ChiTietPhieuNhapDTO ctpn)
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                var existingCtpn = db.ChiTietPhieuNhaps
                    .SingleOrDefault(ct => ct.MaPN == ctpn.MaPhieuNhap && ct.MaSP == ctpn.MaSanPham);

                if (existingCtpn == null)
                {
                    ChiTietPhieuNhap newCtpn = new ChiTietPhieuNhap
                    {
                        MaPN = ctpn.MaPhieuNhap,
                        MaSP = ctpn.MaSanPham,
                        SoLuong = ctpn.SoLuong,
                        DonGia = ctpn.DonGia
                    };
                    db.ChiTietPhieuNhaps.InsertOnSubmit(newCtpn);
                }
                else
                {
                    existingCtpn.SoLuong = ctpn.SoLuong;
                    existingCtpn.DonGia = ctpn.DonGia;
                }

                try
                {
                    db.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    // Ném lỗi lên để tầng BUS xử lý
                    throw new Exception("Lỗi LINQ to SQL khi Upsert Chi tiết PN: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Xóa Chi tiết Phiếu Nhập (thay thế Delete).
        /// </summary>
        public bool Delete(string maPhieuNhap, string maSanPham)
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                var ctpn = db.ChiTietPhieuNhaps
                    .SingleOrDefault(ct => ct.MaPN == maPhieuNhap && ct.MaSP == maSanPham);

                if (ctpn != null)
                {
                    db.ChiTietPhieuNhaps.DeleteOnSubmit(ctpn);
                    try
                    {
                        db.SubmitChanges();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Lỗi LINQ to SQL khi xóa Chi tiết PN: " + ex.Message);
                    }
                }
                return false;
            }
        }
    }
}