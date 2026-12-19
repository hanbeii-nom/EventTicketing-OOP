using System;
using QuanLyDatVeSuKien;

namespace QuanLyDatVeSuKien
{
    public abstract class VeCoSo
    {
        private string _sMaVe = "";
        private string _sMaKhuVuc = "";
        private string _sMaChuVe = "";
        private double _dGiaGoc;
        private TrangThaiVe _eTrangThai;
        private string sKhoaBiMat;

        public string sMaVe
        {
            get
            {
                return _sMaVe;
            }
            protected set
            {
                _sMaVe = value;
            }
        }

        public string sMaKhuVuc
        {
            get
            {
                return _sMaKhuVuc;
            }
            protected set
            {
                _sMaKhuVuc = value;
            }
        }

        public string sMaChuVe
        {
            get
            {
                return _sMaChuVe;
            }
            set
            {
                _sMaChuVe = value;
            }
        }

        public double dGiaGoc
        {
            get
            {
                return _dGiaGoc;
            }
            protected set
            {
                _dGiaGoc = value;
            }
        }

        public TrangThaiVe eTrangThai
        {
            get
            {
                return _eTrangThai;
            }
            set
            {
                _eTrangThai = value;
            }
        }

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
            string sInputMaVe = Console.ReadLine();
            if (sInputMaVe == null)
                sInputMaVe = "";
            sMaVe = sInputMaVe;

            Console.Write("Nhập mã khu vực: ");
            string sInputMaKhuVuc = Console.ReadLine();
            if (sInputMaKhuVuc == null)
                sInputMaKhuVuc = "";
            sMaKhuVuc = sInputMaKhuVuc;

            Console.Write("Nhập mã chủ vé: ");
            string sInputMaChuVe = Console.ReadLine();
            if (sInputMaChuVe == null)
                sInputMaChuVe = "";
            sMaChuVe = sInputMaChuVe;

            Console.Write("Nhập giá gốc: ");
            string sInputGia = Console.ReadLine();
            if (sInputGia == null)
                sInputGia = "0";
            double dNhap = double.Parse(sInputGia);
            if (dNhap >= 0)
                dGiaGoc = dNhap;
            else
                dGiaGoc = 0;

            eTrangThai = TrangThaiVe.DangGiuCho;
        }

        public virtual void Xuat()
        {
            string sChuyenNhuongText;
            if (DuocChuyenNhuong())
                sChuyenNhuongText = "Có";
            else
                sChuyenNhuongText = "Không";

            Console.WriteLine($"[{LayTenLoaiVe()}] Mã vé: {sMaVe} | KV: {sMaKhuVuc} | Chủ vé: {sMaChuVe}");
            Console.WriteLine($"   - Giá gốc: {dGiaGoc:N0} đ | Giá bán thực tế: {TinhGiaBan():N0} đ");
            Console.WriteLine($"   - Trạng thái: {eTrangThai} | Tiền hoàn dự kiến: {TinhTienHoan():N0} đ");
            Console.WriteLine($"   - Được chuyển nhượng: {sChuyenNhuongText}");
            Console.WriteLine($"   - Quyền lợi: {LayMoTaQuyenLoi()}");
        }
    }
}