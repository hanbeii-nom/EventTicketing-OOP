using System;
using System.Collections.Generic;

namespace QuanLyDatVeSuKien
{
    public class QuanLyDatVe
    {
        public Queue<string> qHangDoi { get; private set; } = new Queue<string>();
        public List<VeCoSo> lDanhSachVe { get; private set; } = new List<VeCoSo>();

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

        // Thêm tham số loaiVe ("MoBanSom", "PhoThong", "VIP") để khởi tạo đúng lớp con (Đa hình)
        public VeCoSo? DatVe(string sMaNguoiDung, SuKien sk, string sMaKhuVuc, int iSoLuong, string loaiVe = "PhoThong")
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

            VeCoSo veMoi = loaiVe switch
            {
                "MoBanSom" => new VeMoBanSom(sMaVe, kv.sMaKhuVuc, sMaNguoiDung, kv.dGiaGoc, 0.2),
                "VIP" => new VeVIP(sMaVe, kv.sMaKhuVuc, sMaNguoiDung, kv.dGiaGoc, "VIP-LOUNGE-01", 1.5),
                _ => new VePhoThong(sMaVe, kv.sMaKhuVuc, sMaNguoiDung, kv.dGiaGoc)
            };

            lDanhSachVe.Add(veMoi);
            return veMoi;
        }

        public bool ChuyenNhuongVe(string sMaVe, string sMaChuMoi)
        {
            VeCoSo? ve = TimVe(sMaVe);
            if (ve == null)
            {
                return false;
            }

     
            return ve.ChuyenNhuongCho(sMaChuMoi);
        }

        public VeCoSo? TimVe(string sMaVe)
        {
            foreach (VeCoSo ve in lDanhSachVe)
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