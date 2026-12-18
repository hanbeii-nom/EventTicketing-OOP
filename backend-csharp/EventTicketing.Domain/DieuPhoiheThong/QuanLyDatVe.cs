using System;
using System.Collections.Generic;

namespace QuanLyDatVeSuKien
{
    public class QuanLyDatVe
    {
        public Queue<string> qHangDoi { get; private set; } = new Queue<string>();
        public List<Ve> lDanhSachVe { get; private set; } = new List<Ve>();
        public QuanLyDatVe()
        {

        }
        ~QuanLyDatVe()
        {

        }
        public void VaoHangDoi(string sMaNguoiDung)
        {
            if (!qHangDoi.Contains(sMaNguoiDung))
            {
                qHangDoi.Enqueue(sMaNguoiDung);
            }
        }
        public Ve? DatVe(string sMaNguoiDung, SuKien sk, string sMaKhuVuc, int iSoLuong)
        {
            if (qHangDoi.Count == 0 || qHangDoi.Peek() != sMaNguoiDung)
            {
                return null;
            }
            KhuVucVe? kv = sk.TimKhuVuc(sMaKhuVuc);
            if (kv == null || !kv.GiuVe(iSoLuong))
            {
                return null;
            }
            qHangDoi.Dequeue();
            string sMaVe = "VE" + (lDanhSachVe.Count + 1);
            Ve veMoi = new Ve(sMaVe, sMaNguoiDung, sk, kv, iSoLuong, DateTime.Now.AddSeconds(300));
            lDanhSachVe.Add(veMoi);
            return veMoi;
        }
        public bool ChuyenNhuongVe(string sMaVe, string sMaChuMoi)
        {
            Ve? ve = TimVe(sMaVe);
            if (ve == null || ve.sTrangThai != "DaThanhToan")
            {
                return false;
            }
            ve.sMaNguoiSoHuu = sMaChuMoi;
            ve.iLanChuyenNhuong++;
            return true;
        }
        public Ve? TimVe(string sMaVe)
        {
            foreach (Ve ve in lDanhSachVe)
            {
                if (ve.sMaVe == sMaVe)
                {
                    return ve;
                }
            }
            return null;
        }
    }
}
