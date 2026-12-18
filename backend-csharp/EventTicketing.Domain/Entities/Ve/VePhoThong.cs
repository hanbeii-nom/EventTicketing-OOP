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
            // Chỉ hoàn tiền khi vé đang ở trạng thái Đã thanh toán
            return eTrangThai == TrangThaiVe.DaThanhToan ? TinhGiaBan() * 0.7 : 0;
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