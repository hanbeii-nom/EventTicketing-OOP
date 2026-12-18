using System;
using QuanLyDatVeSuKien;

namespace QuanLyDatVeSuKien
{
    public class VeMoBanSom : VeCoSo
    {
        public double dTyLeGiam { get; private set; }

        public VeMoBanSom() : base()
        {
            dTyLeGiam = 0.2;
        }

        public VeMoBanSom(string sMaVe, string sMaKhuVuc, string sMaChuVe, double dGiaGoc, double dTyLeGiam = 0.2)
            : base(sMaVe, sMaKhuVuc, sMaChuVe, dGiaGoc)
        {
            if (dTyLeGiam < 0 || dTyLeGiam >= 1)
                throw new ArgumentException("Tỷ lệ giảm phải nằm trong khoảng [0, 1).");

            this.dTyLeGiam = dTyLeGiam;
        }

        public override double TinhGiaBan()
        {
            return dGiaGoc * (1 - dTyLeGiam);
        }

        public override double TinhTienHoan()
        {
            
            return 0;
        }

        public override bool DuocChuyenNhuong()
        {
            
            return eTrangThai == TrangThaiVe.DaThanhToan;
        }

        public override string LayTenLoaiVe()
        {
            return $"Vé Mở Bán Sớm (Giảm {dTyLeGiam * 100:0}%)";
        }

        public override string LayMoTaQuyenLoi()
        {
            return $"Ưu đãi giảm {dTyLeGiam * 100:0}% giá gốc, không áp dụng hoàn tiền.";
        }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập tỷ lệ giảm (vd 0.2 = 20%): ");
            double dNhap = double.Parse(Console.ReadLine() ?? "0.2");
            dTyLeGiam = (dNhap >= 0 && dNhap < 1) ? dNhap : 0.2;
        }
    }
}