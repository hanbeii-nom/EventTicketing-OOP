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
        ~SuKien()
        {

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
        public int TinhTongVeConLai()
        {
            int iTong = 0;
            foreach (KhuVucVe kv in lDanhSachKhuVuc)
            {
                iTong += kv.iSoVeConLai;
            }
            return iTong;
        }
        public void Nhap()
        {
            Console.Write("Nhap ma su kien: ");
            sMaSuKien = Console.ReadLine() ?? "";
            Console.Write("Nhap ten su kien: ");
            sTenSuKien = Console.ReadLine() ?? "";
            Console.Write("Nhap thoi gian: ");
            sThoiGian = Console.ReadLine() ?? "";
            Console.Write("Nhap dia diem: ");
            sDiaDiem = Console.ReadLine() ?? "";
            Console.Write("Nhap so luong khu vuc ve: ");
            int iSoKhuVuc = int.Parse(Console.ReadLine() ?? "0");
            lDanhSachKhuVuc.Clear();
            for (int i = 0; i < iSoKhuVuc; i++)
            {
                Console.WriteLine($"--- Nhap khu vuc thu {i + 1} ---");
                KhuVucVe kv = new KhuVucVe();
                kv.Nhap();
                lDanhSachKhuVuc.Add(kv);
            }
        }
        public void Xuat()
        {
            Console.WriteLine($"Su kien: {sTenSuKien} ({sMaSuKien})");
            Console.WriteLine($"Thoi gian: {sThoiGian} | Dia diem: {sDiaDiem}");
            Console.WriteLine($"Tong ve con lai: {TinhTongVeConLai()}");
            foreach (KhuVucVe kv in lDanhSachKhuVuc)
            {
                kv.Xuat();
            }
        }
    }
}