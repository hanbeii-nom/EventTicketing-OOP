using System;
using System.Collections.Generic;

namespace QuanLyDatVeSuKien
{
    public class SuKien
    {
        public string sMaSuKien { get; set; } = "";
        public string sTenSuKien { get; set; } = "";
        public string sThoiGian { get; set; } = "";
        public string sDiaDiem { get; set; } = "";
        public List<KhuVucVe> lDanhSachKhuVuc { get; private set; } = new List<KhuVucVe>();
        public SuKien()
        {

        }
        public SuKien(string sMaSuKien, string sTenSuKien, string sThoiGian, string sDiaDiem)
        {
            this.sMaSuKien = sMaSuKien;
            this.sTenSuKien = sTenSuKien;
            this.sThoiGian = sThoiGian;
            this.sDiaDiem = sDiaDiem;
        }
        public void ThemKhuVuc(string sMaKhuVuc, string sTenKhuVuc, double dGiaGoc, int iSucChua)
        {
            KhuVucVe kv = new KhuVucVe(sMaKhuVuc, sTenKhuVuc, dGiaGoc, iSucChua);
            lDanhSachKhuVuc.Add(kv);
        }
        public KhuVucVe? TimKhuVuc(string sMa)
        {
            foreach (KhuVucVe kv in lDanhSachKhuVuc)
            {
                if (kv.sMaKhuVuc == sMa)
                {
                    return kv;
                }
            }
            return null;
        }
        public void Xuat()
        {
            Console.WriteLine($"Su kien: {sTenSuKien} ({sMaSuKien}) | {sThoiGian} | {sDiaDiem}");
            foreach (KhuVucVe kv in lDanhSachKhuVuc)
            {
                kv.Xuat();
            }
        }
    }
}
