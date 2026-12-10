using System;

namespace OzReview.GM_009
{
    internal class GM_009_01
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int[] myNumbers = new int[6];
            string input;




            while (true)
            {
                Console.WriteLine("복권 번호 추첨기!");
                Console.WriteLine("1. 수동  2. 자동");
                input = Console.ReadLine();



                if (input == null) return;
                input = input.Trim();


                if (input == "1" || input == "2") break;

                Console.WriteLine("1 또는 2를 입력하세요.");
            }









            if (input == "1")
            {


                while (true)
                {

                    Console.WriteLine("1~45 사이의 숫자 6개를 입력하세요. (예: 1 7 15 23 31 45)");
                    string inputnum = Console.ReadLine();
                    if (inputnum == null) return;


                    string[] numbers = inputnum.Trim().Split(' ');


                    if (numbers.Length != myNumbers.Length)
                    {

                        Console.WriteLine("숫자 6개를 공백 한 칸씩 띄어 입력하세요.");
                        continue;
                    }



                    bool[] used = new bool[46];
                    bool inputOk = true;




                    for (int i = 0; i < myNumbers.Length; i++)
                    {


                        if (!int.TryParse(numbers[i], out int number) || number < 1 || number > 45 || used[number])
                        {

                            inputOk = false;
                            break;
                        }

                        myNumbers[i] = number;
                        used[number] = true;
                    }

                    if (inputOk) break;

                    Console.WriteLine("1~45 사이의 서로 다른 숫자 6개를 입력하세요.");
                }
            }


            else
            {
                bool[] used = new bool[46];


                for (int i = 0; i < myNumbers.Length; i++)
                {


                    int number = random.Next(1, 46);


                    while (used[number]) number = random.Next(1, 46);




                    myNumbers[i] = number;
                    used[number] = true;
                }

            }

            int[] answer = new int[6];
            bool[] picked = new bool[46];





            for (int i = 0; i < answer.Length; i++)
            {
                int number = random.Next(1, 46);

                while (picked[number]) number = random.Next(1, 46);

                answer[i] = number;
                picked[number] = true;

            }


            int bonus = random.Next(1, 46);

            while (picked[bonus]) bonus = random.Next(1, 46);


            Console.Write("내 번호 ");
            for (int i = 0; i < myNumbers.Length; i++) Console.Write(myNumbers[i] + " ");


            Console.WriteLine();


            Console.Write("당첨번호 ");
            for (int i = 0; i < answer.Length; i++) Console.Write(answer[i] + " ");


            Console.WriteLine();
            Console.WriteLine("보너스 번호 " + bonus);


            int matchCount = 0;
            bool bonusMatch = false;



            for (int i = 0; i < myNumbers.Length; i++)
            {

                int number = myNumbers[i];

                if (picked[number]) matchCount++;
                if (number == bonus) bonusMatch = true;


            }




            Console.WriteLine("당첨번호 일치 " + matchCount + "개");



            switch (matchCount)
            {
                case 6:
                    Console.WriteLine("1등");
                    break;

                case 5:
                    if (bonusMatch)
                    {
                        Console.WriteLine("2등");
                    }
                    else
                    {
                        Console.WriteLine("3등");
                    }
                    break;

                case 4:
                    Console.WriteLine("4등");
                    break;

                case 3:
                    Console.WriteLine("5등");
                    break;

                default:
                    Console.WriteLine("낙첨");
                    break;
            }
        }
    }
}