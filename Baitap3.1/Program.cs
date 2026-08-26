/* Mục tiêu: Áp dụng switch expression trong C#, pattern matching và bắt ngoại lệ chia cho 0.
Yêu cầu:
Nhập vào số thứ nhất a (double), số thứ hai b (double) và phép toán op (char: +, -, *, /, %).
Sử dụng  để tính kết quả.
Bắt trường hợp phép chia / hoặc % cho 0 để hiển thị thông báo lỗi hợp lệ.
TestCases Kiểm thử:
 a = 10, b = 4, op = '+' →  14.00
 a = 10, b = 0, op = '/' →  "Lỗi: Không thể chia cho 0!"*/

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Nhap so thu nhat a: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Nhap so thu hai b: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Nhap phep toan op (+, -, *, /, %): ");
        char op = Convert.ToChar(Console.ReadLine());
        string result = op switch
        {
            '+' => (a + b).ToString("F2"),
            '-' => (a - b).ToString("F2"),
            '*' => (a * b).ToString("F2"),
            '/' => b == 0 ? "Loi: Khong the chia cho 0!" : (a / b).ToString("F2"),
            '%' => b == 0 ? "Loi: Khong the chia cho 0!" : (a % b).ToString("F2"),
            _ => "Lỗi: Phép toán không hợp lệ!"
        };
        Console.WriteLine("Ket qua: " + result);
    }
}