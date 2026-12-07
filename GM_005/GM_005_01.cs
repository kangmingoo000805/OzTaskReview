using System;

namespace Assembly_CSharp
{
    internal class GM_005_01
    {
        static void Main(string[] args)
        {
            Console.WriteLine("월을 입력하세요. (1~12)");

            for (int i = 0; i < 3;)
            {
                string input = Console.ReadLine();

                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out int a))
                {
                    Console.WriteLine("정수를 입력하세요.");
                    continue;
                }

                switch (a)
                {
                    case 1:
                    case 3:
                    case 5:
                    case 7:
                    case 8:
                    case 10:
                    case 12:
                        Console.WriteLine(a + "월은 31일까지 있습니다.");
                        break;

                    case 4:
                    case 6:
                    case 9:
                    case 11:
                        Console.WriteLine(a + "월은 30일까지 있습니다.");
                        break;

                    case 2:
                        Console.WriteLine(a + "월은 28일까지 있습니다.");
                        break;

                    default:
                        Console.WriteLine("1~12 사이의 월을 입력하세요.");
                        continue;
                }

                i++;
            }
        }
    }
}