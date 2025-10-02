using System;
using System.Collections.Generic;

namespace BaiTap43
{
    // Lớp Công Nhân
    class CongNhan
    {
        //Thanh phan du lieu
        private string hoTen;
        private int soSanPham;
        private double gia;
        private double tienCong;

        // Constructor mặc đcnh
        public CongNhan()
        {
            hoTen = "";
            soSanPham = 0;
            gia = 0.0;
            tienCong = 0.0;
        }

        // Constructor có tham số
        public CongNhan(string hoTen, int soSanPham, double gia)
        {
            this.hoTen = hoTen;
            this.soSanPham = soSanPham;
            this.gia = gia;
            TinhLuong();
        }

        // Nhập thông tin công nhân
        public void Nhap()
        {
            Console.Write("Họ tên: ");
            hoTen = Console.ReadLine();

            Console.Write("Số sản phẩm: ");
            while (!int.TryParse(Console.ReadLine(), out soSanPham))
            {
                Console.Write("Vui lòng nhập số nguyên cho số sản phẩm: ");
            }

            Console.Write("Giá 1 sản phẩm: ");
            while (!double.TryParse(Console.ReadLine(), out gia))
            {
                Console.Write("Vui lòng nhập số cho giá: ");
            }

            TinhLuong();
        }

        // Tính lương = số sản phẩm * giá
        public void TinhLuong()
        {
            tienCong = soSanPham * gia;
        }

        // Hiển thị thông tin
        public void HienThi()
        {
            Console.WriteLine($"Họ tên: {hoTen} | Số SP: {soSanPham} | Giá: {gia} | Tiền công: {tienCong}");
        }

        //  lấy tiền công
        public double GetTienCong()
        {
            return tienCong;
        }
    }

    // Lớp quản lý danh sách công nhân
    class DSCongNhan
    {
        private List<CongNhan> danhSach;
        private double tongLuong;

        public DSCongNhan()
        {
            danhSach = new List<CongNhan>();
            tongLuong = 0.0;
        }

        // Danh sách công nhân
        public void Nap()
        {
            Console.Write("Nhập số công nhân: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.Write("Vui lòng nhập số nguyên cho n: ");
            }

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhập thông tin công nhân thứ {i + 1}:");
                CongNhan cn = new CongNhan();
                cn.Nhap();
                danhSach.Add(cn);
            }
        }

        // Hiển thị danh sách công nhân
        public void HienThi()
        {
            Console.WriteLine("\n===== DANH SÁCH CÔNG NHÂN =====");
            foreach (CongNhan cn in danhSach)
            {
                cn.HienThi();
            }
        }

        // Tính tổng lương
        public void TongLuong()
        {
            tongLuong = 0.0;
            foreach (CongNhan cn in danhSach)
            {
                tongLuong += cn.GetTienCong();
            }
            Console.WriteLine($"\nTổng lương phải trả cho tất cả công nhân: {tongLuong}");
        }
    }

    // Chương trình chính
    class Program
    {
        static void Main(string[] args)
        {
            DSCongNhan ds = new DSCongNhan();

            ds.Nap();       // nhập danh sách
            ds.HienThi();   // hiển thị danh sách
            ds.TongLuong(); // tính và in tổng lương

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}