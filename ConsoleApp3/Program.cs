using System;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Выберите задачу от 4 до 13: ");
        int task = Convert.ToInt32(Console.ReadLine());

        switch (task)
        {

            // task 4
            case 4:
                Console.WriteLine("Выбрать вариант от 1 до 3");
                int userInput = Convert.ToInt32(Console.ReadLine());

                double a = 0, b = 0, c = 0;

                switch (userInput)
                {
                    case 1:
                        Console.WriteLine("Вариант 1: a = 3, b = 3.5, c = -2.1");
                        a = 3; b = 3.5; c = -2.1;
                        break;

                    case 2:
                        Console.WriteLine("Вариант 2: a = 21, b = -6.55, c = 0.1");
                        a = 21; b = -6.55; c = 0.1;
                        break;

                    case 3:
                        Console.WriteLine("Вариант 3: a = -9, b = -3.7, c = -0.1");
                        a = -9; b = -3.7; c = -0.1;
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода данных");
                        break;
                }

                if (userInput >= 1 && userInput <= 3)
                {
                    double result = Math.Pow(a, 2) + Math.Pow(b, 2);
                    if (result == Math.Pow(c, 2))
                        Console.WriteLine("Треугольник является прямоугольным");
                    else
                        Console.WriteLine("Треугольник не является прямоугольным");
                }
                break;

            // task 5
            case 5:
                Console.WriteLine("Введите номер месяца: ");
                int month = Convert.ToInt32(Console.ReadLine());
                {
                    if (month == 12 || month == 1 || month == 2)
                    {
                        Console.WriteLine("Зима");
                    }
                    if (month >= 3 && month <= 5)
                    {
                        Console.WriteLine("Весна");
                    }
                    if (month >= 6 && month <= 8)
                    {
                        Console.WriteLine("Лето");
                    }
                    if (month >= 9 && month <= 11)
                    {
                        Console.WriteLine("Осень");
                    }
                    break;
                }
            default:
                Console.WriteLine("Ошибка ввода данных");
                break;

            //task 6
            case 6:
                Console.WriteLine("Выбрать вариант от 1 до 3: ");
                int abc = Convert.ToInt32(Console.ReadLine());

                double d, e, f;

                switch (abc)
                {
                    case 1:
                        d = 3;
                        e = 3.5;
                        f = 0.1;

                        if (d + e + f > 0)
                        {
                            d = d * 2;
                            e = e * 2;
                            f = f * 2;
                        }
                        else
                        {
                            d = 0;
                            e = 0;
                            f = 0;
                        }
                        Console.WriteLine($"A = {d}, B = {e}, C = {f}");
                        break;

                    case 2:
                        d = 58;
                        e = 27;
                        f = -87;

                        if (d + e + f > 0)
                        {
                            d = d * 2;
                            e = e * 2;
                            f = f * 2;
                        }
                        else
                        {
                            d = 0;
                            e = 0;
                            f = 0;
                        }
                        Console.WriteLine($"A = {d}, B = {e}, C = {f}");
                        break;

                    case 3:
                        d = -8;
                        e = -35;
                        f = 42;

                        if (d + e + f > 0)
                        {
                            d = d * 2;
                            e = e * 2;
                            f = f * 2;
                        }
                        else
                        {
                            d = 0;
                            e = 0;
                            f = 0;
                        }
                        Console.WriteLine($"A = {d}, B = {e}, C = {f}");
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода данных");
                        break;
                }
                break;

            //task 7
            case 7:
                Console.WriteLine("Введите вариант от 1 до 3: ");
                int coordinate = Convert.ToInt32(Console.ReadLine());

                double x0 = 0, x1 = 0, y0 = 0, y1 = 0;

                switch (coordinate)
                {
                    case 1:
                        x0 = 2; y0 = 2; x1 = -4; y1 = 0;
                        break;

                    case 2:
                        x0 = 8; y0 = 9; x1 = 12; y1 = 1;
                        break;

                    case 3:
                        x0 = -3.5; y0 = 0.9; x1 = 2; y1 = 3;
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода данных");
                        break;
                }
                double d1 = Math.Pow(x0, 2) + Math.Pow(y0, 2);
                double d2 = Math.Pow(x1, 2) + Math.Pow(y1, 2);

                if (d1 < d2)
                {
                    Console.WriteLine($"Первая точка ({x0}, {y0}) ближе к началу координат.");
                }
                else if (d1 > d2)
                {
                    Console.WriteLine($"Вторая точка ({x1}, {y1}) ближе к началу координат.");
                }
                else
                {
                    Console.WriteLine("Точки находятся на равном расстоянии.");
                }
                break;

            //task 8
            case 8:
                Console.WriteLine("Выберите вариант от 1 до 3:");
                int triangle = Convert.ToInt32(Console.ReadLine());

                double sA = 0, sB = 0, sC = 0;

                switch (triangle)
                {
                    case 1:
                        sA = 3; sB = 3.5; sC = 1.1;
                        break;

                    case 2:
                        sA = 3; sB = 6.55; sC = 6.55;
                        break;

                    case 3:
                        sA = 0.9; sB = 0.9; sC = 0.9;
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода данных");
                        break;
                }

                if (sA == sB || sA == sC || sB == sC)
                {
                    Console.WriteLine($"Треугольник равнобедренный");
                }
                else
                {
                    Console.WriteLine($"Треугольник не равнобедренный");
                }
                break;

            //task 9
            case 9:
                Console.WriteLine("Выберите оператора (вариант 1-3):");
                int rascenki = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введите минуты в будние дни: ");
                double minBudny = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите минуты в выходные дни: ");
                double minVikhodnoy = Convert.ToDouble(Console.ReadLine());

                double price = 0, discount = 0;
                bool p = true;

                switch (rascenki)
                {
                    case 1:
                        price = 0.50;  // 50 коп.
                        discount = 10; // 10%
                        break;

                    case 2:
                        price = 0.45;  // 45 коп.
                        discount = 8;  // 8%
                        break;

                    case 3:
                        price = 0.55;  // 55 коп.
                        discount = 12; // 12%
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода данных");
                        p = false;
                        break;
                }

                if (p)
                {
                    double total = (minBudny * price) + (minVikhodnoy * price * (1 - discount / 100));
                    Console.WriteLine($"Стоимость разговоров у оператора {rascenki}: {total:F2} руб.");
                }
                break;

            //task 10
            case 10:
                Console.WriteLine("Введите тему (1-3): ");
                int t = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Введите вариант (a,b,c): ");
                string v = Console.ReadLine();

                string theme = "";

                switch (t)
                {
                    case 1:
                        theme = "Новогодние";
                        break;

                    case 2:
                        theme = "С Днем Рождения";
                        break;

                    case 3:
                        theme = "С Днем Защитника Отечества";
                        break;

                    default:
                        Console.WriteLine("Ошибка темы");
                        break;
                }

                if (v != "a" && v != "b" && v != "c")
                {
                    Console.WriteLine("Ошибка варианта");
                    break;
                }
                Console.WriteLine($"{theme}, вариант {v}");
                break;

            //task 11
            case 11:
                Console.WriteLine("Выбрать вариант от 1 до 3: ");
                int v11 = Convert.ToInt32(Console.ReadLine());

                double a1 = 0, b1 = 0;

                switch (v11)
                {
                    case 1:
                        a1 = -3; b1 = 3.5;
                        break;

                    case 2:
                        a1 = 5.8; b1 = 2.7;
                        break;

                    case 3:
                        a1 = -8; b1 = -3.5;
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода данных");
                        break;
                }

                if (a1 * b1 < 0)
                {
                    a1 = -a1;
                    b1 = -b1;
                }
                else
                {
                    a1 = b1 = 0;
                }

                Console.WriteLine($"a={a1}, b={b1}");
                break;

            //task 12
            case 12:
                Console.WriteLine("Выберите вариант от 1 до 3: ");
                int g = Convert.ToInt32(Console.ReadLine());

                double h = 0, j = 0, k = 0;

                switch (g)
                {
                    case 1:
                        Console.WriteLine("Вариант 1: a = 45, b = 13, c = -23");
                        h = 45; j = 13; k = -23;
                        break;

                    case 2:
                        Console.WriteLine("Вариант 2: a = -31, b = 65, c = 12");
                        h = -31; j = 65; k = 12;
                        break;

                    case 3:
                        Console.WriteLine("Вариант 3: a = 52, b = -1, c = -33");
                        h = 52; j = -1; k = -33;
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода данных");
                        break;
                }
                double min = Math.Min(h, Math.Min(j, k));
                Console.WriteLine($"Минимум = {min}");
                break;

            //task 13
            case 13:
                Console.WriteLine("Выберите вариант от 1 до 3: ");
                int l = Convert.ToInt32(Console.ReadLine());

                double x = 0, y = 0, z = 0;

                switch (l)
                {
                    case 1:
                        x = 3.2; y = 7; z = 0.5;
                        break;

                    case 2:
                        x = 2.3; y = 3; z = 2.5;
                        break;

                    case 3:
                        x = 23; y = 34; z = 89.5;
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода данных");
                        break;
                }

                double avg = (x + y + z) / 3;

                if (Math.Abs(x) > avg) Console.WriteLine($"x={x}");
                if (Math.Abs(y) > avg) Console.WriteLine($"y={y}");
                if (Math.Abs(z) > avg) Console.WriteLine($"z={z}");

                break;
        }
    }
}
