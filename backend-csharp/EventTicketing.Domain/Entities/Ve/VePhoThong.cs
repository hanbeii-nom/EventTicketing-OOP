using System;
using QuanLyDatVeSuKien;

namespace QuanLyDatVeSuKien
{
    public class VePhoThong : VeCoSo
    {
        public VePhoThong() : base() { }

        public VePhoThong(string sMaVe, string sMaKhuVuc, string sMaChuVe, double dGiaGoc)
            : base(sMaVe, sMaKhuVuc, sMaChuVe, dGiaGoc) { }

        public override double TinhGiaBan()
        {
            return dGiaGoc;
        }

        public override double TinhTienHoan()
        {
            if (eTrangThai == TrangThaiVe.DaThanhToan)
                return TinhGiaBan() * 0.7;

            return 0;
        }

        public override bool DuocChuyenNhuong()
        {
            return eTrangThai == TrangThaiVe.DaThanhToan;
        }

        public override string LayTenLoaiVe()
        {
            return "Vé Phổ Thông";
        }

        public override string LayMoTaQuyenLoi()
        {
            return "Vé tiêu chuẩn, hoàn 70% giá bán nếu hủy trước khi soát vé.";
        }
    }
}