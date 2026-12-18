using System;
using System.Collections.Generic;
using QuanLyDatVeSuKien;

Console.OutputEncoding = System.Text.Encoding.UTF8;


List<VeCoSo> danhSachVe = new List<VeCoSo>
{
    new VeMoBanSom("VE01", "KV_B", "KH01", 500000, 0.2),
    new VePhoThong("VE02", "KV_B", "KH02", 500000),
    new VeVIP("VE03", "KV_A", "KH03", 500000, "VIP-LOUNGE-01", 1.5)
};


foreach (VeCoSo ve in danhSachVe)
{
    ve.eTrangThai = TrangThaiVe.DaThanhToan;
}

Console.WriteLine("========== DEMO ĐA HÌNH GIÁ & CHÍNH SÁCH ==========");
double tongDoanhThu = 0;
double tongHoanToiDa = 0;

foreach (VeCoSo ve in danhSachVe)
{
    ve.Xuat();
    Console.WriteLine();
    tongDoanhThu += ve.TinhGiaBan();     
    tongHoanToiDa += ve.TinhTienHoan();  
}

Console.WriteLine($"=> TỔNG DOANH THU: {tongDoanhThu:N0} đ");
Console.WriteLine($"=> TỔNG TIỀN HOÀN TỐI ĐA: {tongHoanToiDa:N0} đ\n");


Console.WriteLine("========== DEMO CHUYỂN NHƯỢNG & ĐỔI KHÓA ==========");
VeCoSo veVip = danhSachVe[2];
string khoaCu = veVip.LayKhoaBiMat();
if (veVip.ChuyenNhuongCho("KH99"))
{
    Console.WriteLine($"Chuyển nhượng {veVip.sMaVe} thành công cho {veVip.sMaChuVe}");
    Console.WriteLine($"Khóa bí mật cũ (vô hiệu): {khoaCu}");
    Console.WriteLine($"Khóa bí mật mới:          {veVip.LayKhoaBiMat()}");
}


veVip.eTrangThai = TrangThaiVe.DaSoatVe;
Console.WriteLine($"\nSau khi soát vé {veVip.sMaVe}:");
Console.WriteLine($"- Được chuyển nhượng tiếp không? {(veVip.DuocChuyenNhuong() ? "Có" : "Không")}");
Console.WriteLine($"- Tiền hoàn nếu hủy? {veVip.TinhTienHoan():N0} đ");