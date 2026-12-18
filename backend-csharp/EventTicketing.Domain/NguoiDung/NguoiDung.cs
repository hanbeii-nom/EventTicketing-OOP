using System;

namespace QuanLyDatVeSuKien
{
    public abstract class NguoiDung
    {
        public string sMaNguoiDung { get; set; } = "";
        public string sHoTen { get; set; } = "";
        public string sEmail { get; set; } = "";
        private string sMatKhau { get; set; } = "";
        public NguoiDung()
        {
        }
        public NguoiDung(string sMaNguoiDung, string sHoTen, string sEmail, string sMatKhau)
        {
            this.sMaNguoiDung = sMaNguoiDung;
            this.sHoTen = sHoTen;
            this.sEmail = sEmail;
            this.sMatKhau = sMatKhau;
        }
        public virtual void Nhap()
        {
            Console.Write("Nhập mã người dùng: ");
            this.sMaNguoiDung = Console.ReadLine() ?? "";
            Console.Write("Nhập họ tên: ");
            this.sHoTen = Console.ReadLine() ?? "";
            Console.Write("Nhập email: ");
            this.sEmail = Console.ReadLine() ?? "";
            Console.Write("Nhập mật khẩu: ");
            this.sMatKhau = Console.ReadLine() ?? "";
        }
        public virtual void Xuat()
        {
            Console.Write("ID: " + this.sMaNguoiDung + "| Họ tên: " + this.sHoTen + " | Email: " + this.sEmail);
        }
        public bool DangNhap(string sEmail, string sMatKhau)
        {
            if (this.sEmail == sEmail && this.sMatKhau == sMatKhau)
            {
                return true;
            }
            return false;
        }
    }
}