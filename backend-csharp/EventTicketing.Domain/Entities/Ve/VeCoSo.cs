using System;
using EventTicketing.Domain.Enums;

namespace EventTicketing.Domain.Entities.Ve
{
    public abstract class VeCoSo
    {
        public string sMaVe { get; protected set; }
        public string sMaKhuVuc { get; protected set; }
        public string sMaChuVe { get; set; }
        public decimal dGiaGoc { get; protected set; }
        public TrangThaiVe eTrangThai { get; set; }

        private string sKhoaBiMat;

        protected VeCoSo(string maVe, string maKhuVuc, string maChuVe, decimal giaGoc)
        {
            if (string.IsNullOrWhiteSpace(maVe))
                throw new ArgumentException("Mã vé không được để trống.");
            if (giaGoc < 0)
                throw new ArgumentException("Giá gốc không hợp lệ.");

            sMaVe = maVe;
            sMaKhuVuc = maKhuVuc;
            sMaChuVe = maChuVe;
            dGiaGoc = giaGoc;
            eTrangThai = TrangThaiVe.DangGiuCho;
            sKhoaBiMat = Guid.NewGuid().ToString("N");
        }

        public abstract decimal TinhGiaBan();
        public abstract decimal TinhTienHoan();
        public abstract bool DuocChuyenNhuong();

        public void DoiKhoaBiMat()
        {
            sKhoaBiMat = Guid.NewGuid().ToString("N");
        }

        public string LayKhoaBiMat()
        {
            return sKhoaBiMat;
        }
    }
}