using System;

namespace QuanLyDatVeSuKien
{
    public class KhuVucVe
    {
        public string sMaKhuVuc { get; set; } = "";
        public string sTenKhuVuc { get; set; } = "";
        public double dGiaGoc { get; set; }
        public int iSucChua { get; private set; }
        public int iSoVeConLai { get; private set; }
        public KhuVucVe()
        {

        }
        public KhuVucVe(string sMaKhuVuc, string sTenKhuVuc, double dGiaGoc, int iSucChua)
        {
            this.sMaKhuVuc = sMaKhuVuc;
            this.sTenKhuVuc = sTenKhuVuc;
            this.dGiaGoc = dGiaGoc;
            this.iSucChua = iSucChua >= 0 ? iSucChua : 0;
            this.iSoVeConLai = this.iSucChua;
        }
        ~KhuVucVe()
        {

        }
        public bool GiuVe(int iSoLuong)
        {
            if (iSoLuong <= 0 || iSoLuong > iSoVeConLai)
            {
                return false;
            }
            iSoVeConLai -= iSoLuong;
            return true;
        }
        public bool NhaVe(int iSoLuong)
        {
            if (iSoLuong <= 0 || iSoVeConLai + iSoLuong > iSucChua)
            {
                return false;
            }
            iSoVeConLai += iSoLuong;
            return true;
        }
        public void Nhap()
        {
            Console.Write("Nhap ma khu vuc: ");
            sMaKhuVuc = Console.ReadLine() ?? "";
            Console.Write("Nhap ten khu vuc: ");
            sTenKhuVuc = Console.ReadLine() ?? "";
            Console.Write("Nhap gia goc: ");
            dGiaGoc = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Nhap suc chua: ");
            int iNhapSucChua = int.Parse(Console.ReadLine() ?? "0");
            iSucChua = iNhapSucChua >= 0 ? iNhapSucChua : 0;
            iSoVeConLai = iSucChua;
        }
        public void Xuat()
        {
            Console.WriteLine($"Ma KV: {sMaKhuVuc} | Ten KV: {sTenKhuVuc} | Gia goc: {dGiaGoc:N0} | Con lai: {iSoVeConLai}/{iSucChua}");
        }
    }
}