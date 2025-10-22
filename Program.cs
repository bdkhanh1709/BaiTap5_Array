using System;

public static class Input
{
    public static int Input_n(string message)
    {
        int number;
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out number) && number > 0)
            {
                return number; 
            }
            else
            {
                Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập một số nguyên dương.\n");
            }
        }
    }
    public static int Input_A(int i)
    {
        int value;
        while (true)
        {
            Console.Write($"Nhập giá trị thứ {i + 1}: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out value))
            {
                return value;
            }
            else
            {
                Console.WriteLine($"Giá trị nhập không hợp lệ! Vui lòng nhập lại phần tử thứ {i + 1}.\n");
            }
        }
    }
}

class Program
{
    static void Main()
    {
        //  1. Đọc và in các phần tử trong mảng vừa nhập.
        int number = Input.Input_n("Nhập số phần tử của mảng: ");
        int[] A = new int[number];

        for (int i = 0; i < number; i++)
        {
            A[i] = Input.Input_A(i);
        }

        Console.WriteLine("\nCác phần tử trong mảng:");
        for (int i = 0; i < number; i++)
        {
            Console.Write($"{A[i]} ");
        }

        //  2. In mảng dữ liệu trên theo chiều đảo ngược.
        //int number = Input.Input_n("Nhập số phần tử của mảng: ");
        //int[] A = new int[number];

        //for (int i = 0; i < number; i++)
        //{
        //    A[i] = Input.Input_A(i);
        //}
        //Console.WriteLine("Mảng đảo ngược:");
        //for (int i = number - 1; i >= 0; i--)
        //{
        //    Console.Write($"{A[i]} ");
        //}

        //  3. Tìm số phần tử giống nhau trong mảng và hiển thị số lượng giống nhau ra màn hình.
        //int input = Input.Input_n("Nhập số phần tử của mảng: ");
        //int[] A = new int[input];
        //bool[] counted = new bool[input]; 

        //for (int i = 0; i < input; i++)
        //{
        //    A[i] = Input.Input_A(i);
        //}
        //Console.WriteLine("\nKết quả đếm số lần xuất hiện của từng phần tử:");
        //for (int i = 0; i < input; i++)
        //{
        //    if (counted[i]) continue;
        //    int count = 1;
        //    for (int j = i + 1; j < input; j++)
        //    {
        //        if (A[i] == A[j])
        //        {
        //            count++;
        //            counted[j] = true; 
        //        }
        //    }
        //    Console.WriteLine($"Phần tử {A[i]} xuất hiện {count} lần.");
        //}

        //  4. In các phần tử duy nhất trong mảng.
        //int input = Input.Input_n("Nhập số phần tử của mảng: ");
        //int[] A = new int[input];
        //bool[] counted = new bool[input];

        //for (int i = 0; i < input; i++)
        //{
        //    A[i] = Input.Input_A(i);
        //}
        //Console.Write("\nCác phần tử duy nhất: ");
        //for (int i = 0; i < input; i++)
        //{
        //    if (counted[i]) continue;
        //    int count = 1;
        //    for (int j = i + 1; j < input; j++)
        //    {
        //        if (A[i] == A[j])
        //        {
        //            count++;
        //            counted[j] = true;
        //        }
        //    }
        //    if (count == 1)
        //    {
        //        Console.Write($"{A[i]} ");
        //    }
        //}

        //  5. Chia mảng dữ liệu ban đầu thành mảng chẵn và mảng lẽ.
        //int input = Input.Input_n("Nhập số phần tử của mảng: ");
        //int[] A = new int[input];

        //for(int i = 0; i < input; i++)
        //{
        //    A[i] = Input.Input_A(i);
        //}

        //int[] EvenA = new int[input];
        //int[] OddA = new int[input];
        //int countEven = 0, countOdd = 0;
        //for(int i = 0; i < input; i++)
        //{
        //    if (A[i] % 2 == 0)
        //    {
        //        EvenA[countEven] = A[i];
        //        countEven++;
        //    }
        //    else
        //    {
        //        OddA[countOdd] = A[i];
        //        countOdd++;
        //    }
        //}
        //Console.WriteLine();
        //Console.Write("Mảng chẵn: ");
        //for(int i = 0; i < countEven; i++)
        //{
        //    Console.Write($"{EvenA[i]} ");
        //}
        //Console.WriteLine();
        //Console.Write("Mảng lẻ: ");
        //for (int i = 0; i < countOdd; i++)
        //{
        //    Console.Write($"{OddA[i]} ");
        //}

        //  6. Sắp xếp mảng theo thứ tự giảm dần.
        //int input = Input.Input_n("Nhập số phần tử của mảng: ");
        //int[] A = new int[input];

        //for(int i = 0; i < input; i++)
        //{
        //    A[i] = Input.Input_A(i);
        //}
        //Console.WriteLine();
        //Console.Write("Mảng vừa tạo: ");
        //for(int i = 0; i < input; i++)
        //{
        //    Console.Write($"{A[i]} ");
        //}
        //for(int i = 0; i < input - 1; i++)
        //{
        //    int posmax = i;
        //    for(int j = i + 1; j < input; j++)
        //    {
        //        if (A[j] > A[posmax])
        //        {
        //            posmax = j;
        //        }
        //    }
        //    int temp = A[i];
        //    A[i] = A[posmax];
        //    A[posmax] = temp;
        //}
        //Console.WriteLine();
        //Console.Write("Mảng sau khi sắp xếp giảm dần: ");
        //for (int i = 0; i < input; i++)
        //{
        //    Console.Write($"{A[i]} ");
        //}

        // 7. Tìm phần tử lớn thứ hai trong mảng dữ liệu ban đầu
        //int input = Input.Input_n("Nhập số phần tử của mảng: ");
        //int[] A = new int[input];// Nhập mảng
        //for (int i = 0; i < input; i++)
        //{
        //    A[i] = Input.Input_A(i);
        //}
        //Console.Write("Mảng vừa nhập: ");
        //for (int i = 0; i < input; i++)
        //{
        //    Console.Write($"{A[i]} ");
        //}
        //Console.WriteLine();
        //if (input < 2)
        //{
        //    Console.WriteLine("Mảng không có phần tử lớn thứ hai!");
        //    return;
        //}
        //int max = A[0];
        //for (int i = 1; i < input; i++)
        //{
        //    if (A[i] > max)
        //    {
        //        max = A[i];
        //    }
        //}
        //int ndmax = int.MinValue;
        //bool found = false;
        //for (int i = 0; i < input; i++)
        //{
        //    if (A[i] < max && A[i] > ndmax)
        //    {
        //        ndmax = A[i];
        //        found = true;
        //    }
        //}
        //if (found)
        //{
        //    Console.WriteLine($"Phần tử lớn thứ hai: {ndmax}");
        //}
        //else
        //{
        //    Console.WriteLine("Không có phần tử lớn thứ hai (mọi phần tử đều bằng nhau).");
        //}
    }
}

