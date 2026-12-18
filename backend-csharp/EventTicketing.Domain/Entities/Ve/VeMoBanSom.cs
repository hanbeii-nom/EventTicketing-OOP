using System;
using EventTicketing.Domain.Enums;

namespace EventTicketing.Domain.Entities.Ve
{
    public class VeMoBanSom : VeCoSo
    {
        public decimal dTyLeGiam { get; private set; }

        public VeMoBanSom(string maVe, string maKhuVuc, string maChuVe, decimal giaGoc, decimal tyLeGiam = 0.2m)
            : base(maVe, maKhuVuc, maChuVe, giaGoc)
        {
            if (tyLeGiam < 0 || tyLeGiam >= 1)
                throw new ArgumentException("Tỷ lệ giảm giá phải nằm trong [0, 1).");

            dTyLeGiam = tyLeGiam;
        }

        public override decimal TinhGiaBan() => dGiaGoc * (1 - dTyLeGiam);

        public override decimal TinhTienHoan() => 0m;

        public override bool DuocChuyenNhuong() => eTrangThai == TrangThaiVe.DaThanhToan;
    }
}