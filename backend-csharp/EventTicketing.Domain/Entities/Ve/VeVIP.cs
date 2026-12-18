using QuanLyDatVeSuKien;

namespace QuanLyDatVeSuKien
{
   public class VeVIP : VeCoSo
    {
        public string sMaPhongChoVip { get; private set; } = "";
        public double dHeSoPhuThu { get; private set; }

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
            // Chính sách VIP: Hỗ trợ hoàn 90% giá bán nếu đã thanh toán
            return eTrangThai == TrangThaiVe.DaThanhToan ? TinhGiaBan() * 0.9 : 0;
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
            sMaPhongChoVip = Console.ReadLine() ?? "";
            Console.Write("Nhập hệ số phụ thu (vd 1.5): ");
            double dNhap = double.Parse(Console.ReadLine() ?? "1.5");
            dHeSoPhuThu = dNhap >= 1 ? dNhap : 1.5;
        }
    }
}