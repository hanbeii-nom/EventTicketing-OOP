using System;

namespace QuanLyDatVeSuKien
{
    public abstract class NguoiDung
    {
        protected string sMaNguoiDung = "";
        protected string sHoTen = "";
        protected string sEmail = "";
        private string sMatKhau = "";
        public string MaNguoiDung
        {
            get { return this.sMaNguoiDung; }
            set { this.sMaNguoiDung = value; }
        }
        public string HoTen
        {
            get { return this.sHoTen; }
            set { this.sHoTen = value; }
        }
        public string Email
        {
            get { return this.sEmail; }
            set { this.sEmail = value; }
        }
        public string MatKhau
        {
            private get { return this.sMatKhau; }
            set { this.sMatKhau = value; }
        }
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
            Console.Write("ID: " + this.sMaNguoiDung + " | Họ tên: " + this.sHoTen + " | Email: " + this.sEmail);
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