using PNH.DAO_LinQ;
using PNH.DTO;
using System;
using System.Collections.Generic;
using System.Linq; // BẮT BUỘC cho các truy vấn LINQ
using System.Transactions;

namespace PNH.DAO
{
    // Lớp Context QLPNHDataDataContext đã được truy cập trực tiếp trong Namespace này
    public class PhieuNhapDAO
    {
        // Loại bỏ chuỗi kết nối code cứng vì DataContext tự quản lý Connection String

        public List<PhieuNhapDTO> GetAllMaPhieuNhap()
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                var list = db.PhieuNhaps
                    .Select(pnEntity => new PhieuNhapDTO(
                        pnEntity.MaPN,
                        pnEntity.NgayNhap,
                        pnEntity.MaNCC,
                        pnEntity.ThanhTien
                    ))
                    .ToList();
                return list;
            }
        }

        public PhieuNhapDTO GetPhieuNhapById(string maPN)
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                var pnEntity = db.PhieuNhaps
                    .SingleOrDefault(pn => pn.MaPN == maPN);

                if (pnEntity != null)
                {
                    return new PhieuNhapDTO(
                        pnEntity.MaPN,
                        pnEntity.NgayNhap,
                        pnEntity.MaNCC,
                        pnEntity.ThanhTien
                    );
                }
                return null;
            }
        }

        public bool Insert(PhieuNhapDTO pn)
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                PhieuNhap newPn = new PhieuNhap
                {
                    MaPN = pn.MaPhieuNhap,
                    NgayNhap = pn.NgayNhap,
                    MaNCC = pn.MaNhaCungCap,
                    ThanhTien = pn.ThanhTien
                };

                db.PhieuNhaps.InsertOnSubmit(newPn);

                try
                {
                    if (db.PhieuNhaps.Any(p => p.MaPN == pn.MaPhieuNhap))
                    {
                    }

                    db.SubmitChanges();
                    return true;
                }
                catch (System.Data.Linq.DuplicateKeyException ex)
                {
                    throw new Exception("Lỗi: Mã Phiếu Nhập đã tồn tại. " + ex.Message);
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi LINQ to SQL khi chèn Phiếu Nhập: " + ex.Message);
                }
            }
        }

        public bool Update(PhieuNhapDTO pn)
        {
            using (QLPNHDataDataContext db = new QLPNHDataDataContext())
            {
                var existingPn = db.PhieuNhaps
                    .SingleOrDefault(p => p.MaPN == pn.MaPhieuNhap);

                if (existingPn != null)
                {
                    existingPn.NgayNhap = pn.NgayNhap;
                    existingPn.MaNCC = pn.MaNhaCungCap;
                    existingPn.ThanhTien = pn.ThanhTien;

                    try
                    {
                        db.SubmitChanges();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // KHÔNG dùng MessageBox trong DAO, ném lỗi để BUS xử lý
                        throw new Exception("Lỗi LINQ to SQL khi cập nhật Phiếu Nhập: " + ex.Message);
                    }
                }
                return false;
            }
        }

        public bool XoaPhieuNhap(string maPN)
        {
            // Sử dụng TransactionScope để đảm bảo tính nguyên tử (atomic) của thao tác xóa Master-Detail
            try
            {
                using (var scope = new TransactionScope())
                using (QLPNHDataDataContext db = new QLPNHDataDataContext())
                {
                    // 1. Xóa Chi Tiết Phiếu Nhập (Bắt buộc phải xóa trước)
                    var chiTietList = db.ChiTietPhieuNhaps.Where(ct => ct.MaPN == maPN);
                    db.ChiTietPhieuNhaps.DeleteAllOnSubmit(chiTietList);

                    // 2. Xóa Phiếu Nhập Master
                    var phieuNhap = db.PhieuNhaps.SingleOrDefault(pn => pn.MaPN == maPN);
                    if (phieuNhap != null)
                    {
                        db.PhieuNhaps.DeleteOnSubmit(phieuNhap);
                    }

                    db.SubmitChanges(); // Thực hiện các lệnh xóa
                    scope.Complete();   // Hoàn tất Transaction
                    return true;
                }
            }
            catch (Exception ex)
            {
                // KHÔNG hiển thị MessageBox trong DAO
                // Ném lỗi để tầng BUS/GUI xử lý hiển thị và biết rằng Transaction đã bị Rollback
                throw new Exception("Lỗi xóa Phiếu Nhập (Transaction đã Rollback): " + ex.Message);
            }
        }
    }
}