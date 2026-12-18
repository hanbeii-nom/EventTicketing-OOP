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

        public void Xuat()
        {
            Console.WriteLine($"Ma KV: {sMaKhuVuc} | Ten KV: {sTenKhuVuc} | Gia goc: {dGiaGoc:N0} | Con lai: {iSoVeConLai}/{iSucChua}");
        }
    }
}
            Console.WriteLine($"Ma KV: {sMaKhuVuc} | Ten KV: {sTenKhuVuc} | Gia goc: {dGiaGoc:N0} | Con lai: {iSoVeConLai}/{iSucChua}");
        }
    }
}
