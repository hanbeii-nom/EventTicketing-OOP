using EventTicketing.Domain.Enums;

namespace EventTicketing.Domain.Entities.Ve
{
    public class VePhoThong : VeCoSo
    {
        public VePhoThong(string maVe, string maKhuVuc, string maChuVe, decimal giaGoc)
            : base(maVe, maKhuVuc, maChuVe, giaGoc)
        {
        }

        public override decimal TinhGiaBan() => dGiaGoc;

        public override decimal TinhTienHoan()
            => eTrangThai == TrangThaiVe.DaThanhToan ? TinhGiaBan() * 0.7m : 0m;

        public override bool DuocChuyenNhuong() => eTrangThai == TrangThaiVe.DaThanhToan;
    }
}