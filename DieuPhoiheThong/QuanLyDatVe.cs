using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyDatVeSuKien
{
    public class QuanLyDatVe
    {
        public Queue<string> qHangDoi { get; private set; } = new Queue<string>();
        public List<Ve> lDanhSachVe { get; private set; } = new List<Ve>();
        private string sKhoaBiMat = "EVENT2026";
        public QuanLyDatVe()
        {

        }
        public QuanLyDatVe(string sKhoaBiMat)
        {
            this.sKhoaBiMat = sKhoaBiMat;
        }
        ~QuanLyDatVe()
        {

        }
        public void VaoHangDoi(string sMaNguoiDung)
        {
            if (string.IsNullOrWhiteSpace(sMaNguoiDung))
            {
                return;
            }
            if (!qHangDoi.Contains(sMaNguoiDung))
            {
                qHangDoi.Enqueue(sMaNguoiDung);
            }
        }
        public Ve? DatVe(string sMaNguoiDung, SuKien sk, string sMaKhuVuc, int iSoLuong, int iThoiGianGiuGiay = 300)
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
            string sMaVe = "VE" + DateTime.Now.Ticks.ToString().Substring(12);
            Ve veMoi = new Ve(sMaVe, sMaNguoiDung, sk, kv, iSoLuong, DateTime.Now.AddSeconds(iThoiGianGiuGiay));
            lDanhSachVe.Add(veMoi);
            return veMoi;
        }
        public int GiaiPhongVeHetHan()
        {
            int iSoVeDaGiaiPhong = 0;
            DateTime dtHienTai = DateTime.Now;
            foreach (Ve ve in lDanhSachVe)
            {
                if (ve.sTrangThai == "ChoThanhToan" && dtHienTai > ve.dtHanGiuVe)
                {
                    ve.kvKhuVuc.NhaVe(ve.iSoLuong);
                    ve.sTrangThai = "DaHuy";
                    iSoVeDaGiaiPhong++;
                }
            }
            return iSoVeDaGiaiPhong;
        }
        public bool ChuyenNhuongVe(string sMaVe, string sMaChuMoi)
        {
            if (string.IsNullOrWhiteSpace(sMaChuMoi))
            {
                return false;
            }
            foreach (Ve ve in lDanhSachVe)
            {
                if (ve.sMaVe == sMaVe && ve.sTrangThai == "DaThanhToan")
                {
                    ve.sMaNguoiSoHuu = sMaChuMoi;
                    ve.iLanChuyenNhuong++;
                    return true;
                }
            }
            return false;
        }
        public string TaoMaQrDong(string sMaVe)
        {
            Ve? ve = TimVe(sMaVe);
            if (ve == null || ve.sTrangThai != "DaThanhToan")
            {
                return "";
            }
            long lKhungThoiGian = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
            string sDuLieu = $"{ve.sMaVe}|{ve.sMaNguoiSoHuu}|{ve.iLanChuyenNhuong}|{lKhungThoiGian}";
            string sChuKy = TinhHmacSha256(sDuLieu, sKhoaBiMat);
            return $"{sDuLieu}|{sChuKy}";
        }
        public bool XacThucQr(string sMaQr)
        {
            if (string.IsNullOrWhiteSpace(sMaQr))
            {
                return false;
            }
            string[] arrPhan = sMaQr.Split('|');
            if (arrPhan.Length != 5)
            {
                return false;
            }
            string sMaVe = arrPhan[0];
            string sMaNguoiSoHuu = arrPhan[1];
            string sLanChuyenNhuong = arrPhan[2];
            if (!long.TryParse(arrPhan[3], out long lKhungThoiGian))
            {
                return false;
            }
            string sChuKyNhan = arrPhan[4];
            long lKhungHienTai = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
            if (Math.Abs(lKhungHienTai - lKhungThoiGian) > 1)
            {
                return false;
            }
            Ve? ve = TimVe(sMaVe);
            if (ve == null || ve.sTrangThai != "DaThanhToan")
            {
                return false;
            }
            if (ve.sMaNguoiSoHuu != sMaNguoiSoHuu || ve.iLanChuyenNhuong.ToString() != sLanChuyenNhuong)
            {
                return false;
            }
            string sDuLieu = $"{sMaVe}|{sMaNguoiSoHuu}|{sLanChuyenNhuong}|{lKhungThoiGian}";
            string sChuKyDung = TinhHmacSha256(sDuLieu, sKhoaBiMat);
            return sChuKyNhan == sChuKyDung;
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
        private string TinhHmacSha256(string sDuLieu, string sKhoa)
        {
            byte[] arrKhoa = Encoding.UTF8.GetBytes(sKhoa);
            byte[] arrDuLieu = Encoding.UTF8.GetBytes(sDuLieu);
            using (HMACSHA256 hmac = new HMACSHA256(arrKhoa))
            {
                byte[] arrBam = hmac.ComputeHash(arrDuLieu);
                return Convert.ToBase64String(arrBam);
            }
        }
    }
}