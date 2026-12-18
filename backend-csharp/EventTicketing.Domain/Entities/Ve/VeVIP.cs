using EventTicketing.Domain.Enums;

namespace EventTicketing.Domain.Entities.Ve
{
    public class VeVIP : VeCoSo
    {
        public string sMaPhongChoVip { get; private set; }
        public decimal dHeSoPhuThu { get; private set; }

        public VeVIP(string maVe, string maKhuVuc, string maChuVe, decimal giaGoc, string maPhongChoVip, decimal heSoPhuThu = 1.5m)
            : base(maVe, maKhuVuc, maChuVe, giaGoc)
        {
            sMaPhongChoVip = maPhongChoVip;
            dHeSoPhuThu = heSoPhuThu;
        }

        public override decimal TinhGiaBan() => dGiaGoc * dHeSoPhuThu;

        public override decimal TinhTienHoan()
            => eTrangThai == TrangThaiVe.DaThanhToan ? TinhGiaBan() * 0.9m : 0m;

        public override bool DuocChuyenNhuong() => eTrangThai == TrangThaiVe.DaThanhToan;
    }
}