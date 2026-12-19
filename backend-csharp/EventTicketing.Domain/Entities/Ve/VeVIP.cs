using System;
using QuanLyDatVeSuKien;

namespace QuanLyDatVeSuKien
{
    public class VeVIP : VeCoSo
    {
        private string _sMaPhongChoVip = "";
        private double _dHeSoPhuThu;

        public string sMaPhongChoVip
        {
            get
            {
                return _sMaPhongChoVip;
            }
            private set
            {
                _sMaPhongChoVip = value;
            }
        }

        public double dHeSoPhuThu
        {
            get
            {
                return _dHeSoPhuThu;
            }
            private set
            {
                _dHeSoPhuThu = value;
            }
        }

        public VeVIP() : base()
        {
            dHeSoPhuThu = 1.5;
        }

        public VeVIP(string sMaVe, string sMaKhuVuc, string sMaChuVe, double dGiaGoc, string sMaPhongChoVip, double dHeSoPhuThu = 1.5)
            : base(sMaVe, sMaKhuVuc, sMaChuVe, dGiaGoc)
        {
            if (string.IsNullOrWhiteSpace(sMaPhongChoVip))
                throw new ArgumentException("Mã phòng chờ VIP không được để trống.");
            if (dHeSoPhuThu < 1)
                throw new ArgumentException("Hệ số phụ thu VIP phải >= 1.");

            this.sMaPhongChoVip = sMaPhongChoVip;
            this.dHeSoPhuThu = dHeSoPhuThu;
        }

        public override double TinhGiaBan()
        {
            return dGiaGoc * dHeSoPhuThu;
        }

        public override double TinhTienHoan()
        {
            if (eTrangThai == TrangThaiVe.DaThanhToan)
                return TinhGiaBan() * 0.9;

            return 0;
        }

        public override bool DuocChuyenNhuong()
        {
            return eTrangThai == TrangThaiVe.DaThanhToan;
        }

        public override string LayTenLoaiVe()
        {
            return $"Vé VIP (Phụ thu x{dHeSoPhuThu})";
        }

        public override string LayMoTaQuyenLoi()
        {
            return $"Lối vào ưu tiên, phòng chờ VIP ({sMaPhongChoVip}), hoàn 90% giá bán.";
        }

        public override void Nhap()
        {
            base.Nhap();

            Console.Write("Nhập mã phòng chờ VIP: ");
            string sInputPhongCho = Console.ReadLine();
            if (sInputPhongCho == null)
                sInputPhongCho = "";
            sMaPhongChoVip = sInputPhongCho;

            Console.Write("Nhập hệ số phụ thu (vd 1.5): ");
            string sInputHeSo = Console.ReadLine();
            if (sInputHeSo == null)
                sInputHeSo = "1.5";

            double dNhap = double.Parse(sInputHeSo);
            if (dNhap >= 1)
                dHeSoPhuThu = dNhap;
            else
                dHeSoPhuThu = 1.5;
        }
    }
}