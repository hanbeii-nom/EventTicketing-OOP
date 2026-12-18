using System;
using System.Collections.Generic;

namespace QuanLyDatVeSuKien
{
    public class NguoiMua : NguoiDung
    {
        public string sSoDienThoai { get; set; } = "";
        public List<VeCoSo> lDanhSachVe { get; set; } = new List<VeCoSo>();
        public NguoiMua() : base()
        {
        }
        public NguoiMua(string sMaNguoiDung, string sHoTen, string sEmail, string sMatKhau, string sSoDienThoai)
            : base(sMaNguoiDung, sHoTen, sEmail, sMatKhau)
        {
            this.sSoDienThoai = sSoDienThoai;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập số điện thoại: ");
            this.sSoDienThoai = Console.ReadLine() ?? "";
        }
        public override void Xuat()
        {
            Console.Write("[Khán giả] ");
            base.Xuat();
            Console.WriteLine(" | SĐT: " + this.sSoDienThoai + " | Số vé đang có: " + this.lDanhSachVe.Count);
        }
    }
}