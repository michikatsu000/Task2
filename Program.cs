using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Remoting.Messaging;
using System.Net.Http.Headers;

namespace Task2
{
    internal class Program
    {
        public class ComplexNumber
        {
            public double real;
            public double im;
            public ComplexNumber(double real, double im)
            {
                this.real = real;
                this.im = im;
            }
            public static ComplexNumber operator +(ComplexNumber num1, ComplexNumber num2)
            {
                double sumReal = num1.real + num2.real;
                double sumImaginary = num1.im + num2.im;

                return new ComplexNumber(sumReal, sumImaginary);
            }
            public static ComplexNumber operator -(ComplexNumber num1, ComplexNumber num2)
            {
                double diffReal = num1.real - num2.real;
                double diffImaginary = num1.im - num2.im;
                return new ComplexNumber(diffReal, diffImaginary);
            }
            public static ComplexNumber operator *(ComplexNumber num1, ComplexNumber num2)
            {
                double Real = num1.real * num2.real - num1.im * num2.im;
                double Imaginary = num1.real * num2.im + num1.im * num2.real;
                return new ComplexNumber(Real, Imaginary);
            }
            public static ComplexNumber operator /(ComplexNumber num1, ComplexNumber num2)
            {
                double Real = (num1.real * num2.real + num1.im * num2.im) / (Math.Pow(num2.real, 2) + Math.Pow(num2.im, 2));
                double Imaginary = (num2.real * num1.im - num1.real * num2.im) / (Math.Pow(num2.real, 2) + Math.Pow(num2.im, 2));
                return new ComplexNumber(Real, Imaginary);
            }
        }
        public static double Modul(ComplexNumber num)
        {
            return Math.Sqrt(Math.Pow(num.real, 2) + Math.Pow(num.im, 2));

        }

        public static double ArgumentComplex(ComplexNumber num)
        {
            if (num.real == 0 && num.im == 0)
            { return 0; }
            if (num.real > 0 && num.im >= 0)
            {
                return Math.Atan(num.im / num.real);
            }
            if (num.real < 0 && num.im >= 0)
            {
                return Math.PI - Math.Atan(Math.Abs(num.im / num.real));
            }
            if (num.real < 0 && num.im < 0)
            {

                return Math.PI + Math.Atan(Math.Abs(num.im / num.real));
            }
            if (num.real > 0 && num.im < 0)
            {
                return 2 * Math.PI - Math.Atan(Math.Abs(num.im / num.real));

            }
            if (num.real == 0 && num.im > 0)
            {
                return Math.PI / 2;
            }
            if (num.real == 0 && num.im < 0)
            {

                return 3 * Math.PI / 2;
            }
            return 0;
        }

        static void ShowInfo(ComplexNumber num)
        {
            Console.WriteLine($"Комплексное число={num.real}+{num.im}*i");
        }
        static ComplexNumber Sum(ComplexNumber num1, ComplexNumber num2)
        {
            ComplexNumber num3 = num1 + num2;
            return num3;
        }
        static ComplexNumber Diff(ComplexNumber num1, ComplexNumber num2)
        {
            ComplexNumber result = num1 - num2;
            return result;
        }
        static ComplexNumber Multiply(ComplexNumber num1, ComplexNumber num2)
        {
            ComplexNumber result = num1 * num2;
            return result;
        }
        static ComplexNumber Del(ComplexNumber num1, ComplexNumber num2)
        {
            ComplexNumber result = num1 / num2;
            return result;

        }







        static void Main(string[] args)
        {
            Console.WriteLine("Введите первое комплексное число:(вещественная часть + мнимая) ");
            double real = double.Parse(Console.ReadLine());
            double im = double.Parse(Console.ReadLine());
            ComplexNumber num = new ComplexNumber(real, im);
            Console.WriteLine("Введите второе комплексное число:(вещественная часть + мнимая) ");
            double real2 = double.Parse(Console.ReadLine());
            double im2 = double.Parse(Console.ReadLine());
            ComplexNumber num1 = new ComplexNumber(real2, im2);
            Console.WriteLine();
            while (true)
            {

                Console.WriteLine("1.Вывести комплексное число на экран");
                Console.WriteLine("2.Сложить два комплексных числа");
                Console.WriteLine("3.Вычислить разность комплексных чисел");
                Console.WriteLine("4.Вычислить произведение комплексных чисел");
                Console.WriteLine("5.Вычислить частное комплексных чисел");
                Console.WriteLine("6.Вычислить модуль комплексного числа");
                Console.WriteLine("7.Вычислить аргумент комплексного числа");
                Console.WriteLine("8.Выход из программы");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ShowInfo(num); Console.WriteLine(); ShowInfo(num1);
                        break;
                    case "2":
                        ComplexNumber result = Sum(num, num1); Console.WriteLine("Результат суммы: "); ShowInfo(result);
                        break;
                    case "3":
                        ComplexNumber result1 = Diff(num, num1); Console.WriteLine("Результат разности: "); ShowInfo(result1);
                        break;
                    case "4":
                        ComplexNumber result2 = Multiply(num, num1); Console.WriteLine("Результат произведения: "); ShowInfo(result2);
                        break;
                    case "5":
                        ComplexNumber result3 = Del(num, num1); Console.WriteLine("Результат частного: "); ShowInfo(result3);
                        break;
                    case "6":
                        double abs = Modul(num); double abs2 = Modul(num1); Console.WriteLine($"Модули комплексных чисел {abs}  {abs2}");
                        break;
                    case "7":
                        double arg = ArgumentComplex(num); double arg1 = ArgumentComplex(num1); Console.WriteLine($"Аргументы комплексных чисел {arg},{arg1}");
                        break;
                    case "8": return;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }






            }
        }
    }
}
