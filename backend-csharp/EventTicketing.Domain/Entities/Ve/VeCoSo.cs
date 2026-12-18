using System;
using QuanLyDatVeSuKien;

namespace QuanLyDatVeSuKien
{
    public abstract class VeCoSo
    {
        public string sMaVe { get; protected set; } = "";
        public string sMaKhuVuc { get; protected set; } = "";
        public string sMaChuVe { get; set; } = "";
        public double dGiaGoc { get; protected set; }
        public TrangThaiVe eTrangThai { get; set; }

     
        private string sKhoaBiMat;

        protected VeCoSo()

        {
            eTrangThai = TrangThaiVe.DangGiuCho;
            sKhoaBiMat = Guid.NewGuid().ToString("N");
        }

        protected VeCoSo(string sMaVe, string sMaKhuVuc, string sMaChuVe, double dGiaGoc)
        {
            if (string.IsNullOrWhiteSpace(sMaVe))
                throw new ArgumentException("Mã vé không được để trống.");
            if (string.IsNullOrWhiteSpace(sMaKhuVuc))
                throw new ArgumentException("Mã khu vực không được để trống.");
            if (dGiaGoc < 0)
                throw new ArgumentException("Giá gốc không được âm.");

            this.sMaVe = sMaVe;
            this.sMaKhuVuc = sMaKhuVuc;
            this.sMaChuVe = sMaChuVe;
            this.dGiaGoc = dGiaGoc;
            this.eTrangThai = TrangThaiVe.DangGiuCho;
            this.sKhoaBiMat = Guid.NewGuid().ToString("N");
        }

        ~VeCoSo() { }

    
        public abstract double TinhGiaBan();
        public abstract double TinhTienHoan();
        public abstract bool DuocChuyenNhuong();

       
        public virtual string LayTenLoaiVe()
        {
            return "Vé cơ sở";
        }

        public virtual string LayMoTaQuyenLoi()
        {
            return "Quyền lợi cơ bản theo khu vực đã chọn.";
        }



        public void DoiKhoaBiMat()
        {
            sKhoaBiMat = Guid.NewGuid().ToString("N");
        }

        public string LayKhoaBiMat()
        {
            return sKhoaBiMat;
        }

        
        public bool ChuyenNhuongCho(string sMaChuMoi)
        {
            if (!DuocChuyenNhuong())
                return false;

            if (string.IsNullOrWhiteSpace(sMaChuMoi) || sMaChuMoi == sMaChuVe)
                return false;

            sMaChuVe = sMaChuMoi;
            DoiKhoaBiMat(); 
            return true;
        }

        public virtual void Nhap()
        {
            Console.Write("Nhập mã vé: ");
            sMaVe = Console.ReadLine() ?? "";
            Console.Write("Nhập mã khu vực: ");
            sMaKhuVuc = Console.ReadLine() ?? "";
            Console.Write("Nhập mã chủ vé: ");
            sMaChuVe = Console.ReadLine() ?? "";
            Console.Write("Nhập giá gốc: ");
            double dNhap = double.Parse(Console.ReadLine() ?? "0");
            dGiaGoc = dNhap >= 0 ? dNhap : 0;
            eTrangThai = TrangThaiVe.DangGiuCho;
        }

        public virtual void Xuat()
        {
            Console.WriteLine($"[{LayTenLoaiVe()}] Mã vé: {sMaVe} | KV: {sMaKhuVuc} | Chủ vé: {sMaChuVe}");
            Console.WriteLine($"   - Giá gốc: {dGiaGoc:N0} đ | Giá bán thực tế: {TinhGiaBan():N0} đ");
            Console.WriteLine($"   - Trạng thái: {eTrangThai} | Tiền hoàn dự kiến: {TinhTienHoan():N0} đ");
            Console.WriteLine($"   - Được chuyển nhượng: {(DuocChuyenNhuong() ? "Có" : "Không")}");
            Console.WriteLine($"   - Quyền lợi: {LayMoTaQuyenLoi()}");
            }
    }
}