using System;

class Program
{
    static void Bai1_Calculator()
    {
        Console.Clear();
        Console.WriteLine("=== BÀI 1: MÁY TÍNH CƠ BẢN ===");
        double a, b;
        char op;
        Console.Write("Nhập số a: ");
        while (!double.TryParse(Console.ReadLine(), out a)) Console.Write("Nhập lại a: ");
        Console.Write("Nhập số b: ");
        while (!double.TryParse(Console.ReadLine(), out b)) Console.Write("Nhập lại b: ");
        Console.Write("Nhập phép toán (+, -, *, /, %): ");
        string opInput = Console.ReadLine();
        while (opInput.Length != 1 || !"+-*/%".Contains(opInput))
        {
            Console.Write("Phép toán không hợp lệ, nhập lại: ");
            opInput = Console.ReadLine();
        }
        op = opInput[0];

        try
        {
            if ((op == '/' || op == '%') && b == 0)
                throw new DivideByZeroException();

            double result = op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => a / b,
                '%' => a % b,
                _ => throw new InvalidOperationException("Phép toán không được hỗ trợ")
            };
            Console.WriteLine($"Kết quả: {result:F2}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Lỗi: Không thể chia cho 0!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi: {ex.Message}");
        }
        Console.WriteLine("Nhấn phím bất kỳ để quay lại menu...");
        Console.ReadKey();
    }

    static void Bai2_PhuongTrinhBac2()
    {
        Console.Clear();
        Console.WriteLine("=== BÀI 2: GIẢI PHƯƠNG TRÌNH BẬC 2 ===");
        double a, b, c;
        Console.Write("Nhập a: ");
        while (!double.TryParse(Console.ReadLine(), out a)) Console.Write("Nhập lại a: ");
        Console.Write("Nhập b: ");
        while (!double.TryParse(Console.ReadLine(), out b)) Console.Write("Nhập lại b: ");
        Console.Write("Nhập c: ");
        while (!double.TryParse(Console.ReadLine(), out c)) Console.Write("Nhập lại c: ");

        if (a == 0)
        {
            if (b == 0)
            {
                if (c == 0) Console.WriteLine("Phương trình vô số nghiệm.");
                else Console.WriteLine("Phương trình vô nghiệm.");
            }
            else
            {
                double x = -c / b;
                Console.WriteLine($"Phương trình có nghiệm duy nhất: x = {x:F2}");
            }
        }
        else
        {
            double delta = b * b - 4 * a * c;
            if (delta < 0)
                Console.WriteLine("Phương trình vô nghiệm.");
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Phương trình có nghiệm kép: x = {x:F2}");
            }
            else
            {
                double sqrtDelta = Math.Sqrt(delta);
                double x1 = (-b + sqrtDelta) / (2 * a);
                double x2 = (-b - sqrtDelta) / (2 * a);
                Console.WriteLine($"Phương trình có 2 nghiệm: x1 = {x1:F2}, x2 = {x2:F2}");
            }
        }
        Console.WriteLine("Nhấn phím bất kỳ để quay lại menu...");
        Console.ReadKey();
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;
        for (int i = 3; i <= Math.Sqrt(n); i += 2)
            if (n % i == 0) return false;
        return true;
    }

    static bool IsPerfectNumber(int n)
    {
        if (n < 1) return false;
        int sum = 0;
        for (int i = 1; i <= n / 2; i++)
            if (n % i == 0) sum += i;
        return sum == n;
    }

    static void InFibonacci(int n)
    {
        if (n <= 0) return;
        long f0 = 0, f1 = 1;
        for (int i = 0; i < n; i++)
        {
            if (i == 0) Console.Write(f0);
            else if (i == 1) Console.Write(f1);
            else
            {
                long f2 = f0 + f1;
                Console.Write(f2);
                f0 = f1;
                f1 = f2;
            }
            if (i < n - 1) Console.Write(", ");
        }
        Console.WriteLine();
    }

    static void Bai3_SoNguyenToVaFibonacci()
    {
        Console.Clear();
        Console.WriteLine("=== BÀI 3: SỐ NGUYÊN TỐ, HOÀN HẢO, FIBONACCI ===");
        Console.Write("Nhập số nguyên dương N: ");
        int N;
        while (!int.TryParse(Console.ReadLine(), out N) || N <= 0)
        {
            Console.Write("Nhập lại N (nguyên dương): ");
        }

        bool perfect = IsPerfectNumber(N);
        bool prime = IsPrime(N);

        Console.WriteLine($"{N} là Số hoàn hảo! {N} {(prime ? "" : "KHÔNG ")}là Số nguyên tố.");

        Console.Write($"Dãy Fibonacci {N} số: ");
        InFibonacci(N);

        Console.WriteLine("Nhấn phím bất kỳ để quay lại menu...");
        Console.ReadKey();
    }

    static void Main(string[] args)
    {
        // ========== THÊM DÒNG NÀY ĐỂ HIỂN THỊ TIẾNG VIỆT ==========
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int choice;
        do
        {
            Console.Clear();
            Console.WriteLine("======= MENU CHÍNH =======");
            Console.WriteLine("1. Chạy Bài tập 1 (Máy tính)");
            Console.WriteLine("2. Chạy Bài tập 2 (Phương trình bậc 2)");
            Console.WriteLine("3. Chạy Bài tập 3 (Số nguyên tố & Fibonacci)");
            Console.WriteLine("0. Thoát chương trình");
            Console.Write("Xin mời chọn: ");
            string input = Console.ReadLine();
            while (!int.TryParse(input, out choice) || choice < 0 || choice > 3)
            {
                Console.Write("Lựa chọn không hợp lệ, vui lòng nhập 0, 1, 2 hoặc 3: ");
                input = Console.ReadLine();
            }

            switch (choice)
            {
                case 1:
                    Bai1_Calculator();
                    break;
                case 2:
                    Bai2_PhuongTrinhBac2();
                    break;
                case 3:
                    Bai3_SoNguyenToVaFibonacci();
                    break;
                case 0:
                    Console.Clear();
                    Console.WriteLine("Cảm ơn bạn đã sử dụng chương trình. Tạm biệt!");
                    Console.ReadKey();
                    break;
                default:
                    break;
            }
        } while (choice != 0);
    }
}