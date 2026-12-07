using System;

namespace OzReview.GM_005
{
    internal class GM_005_02
    {
        static void Main()
        {
            const int minimumBet = 1000;
            const int maxRounds = 5;

            int balance = 10000;
            Random random = new Random();

            string[] choiceNames = { "", "가위", "바위", "보" };


            if (!TryReadNumber("치트키 : 1. 켜기, 2. 끄기 \n", 1, 2, out int cheatChoice)) return;



            for (int round = 1; round <= maxRounds && balance >= minimumBet; round++)
            {
                Console.WriteLine("\n" + round + "번째 판 | 소지금 : " + balance.ToString("N0") + "원");

                if (!TryReadNumber("배팅 금액 입력 : ", minimumBet, balance, out int bet)) return;





                int computerChoice = random.Next(1, 4);


                if (cheatChoice == 1) Console.WriteLine("[치트] 컴퓨터가 낼것은 [" + choiceNames[computerChoice] + "]입니다.");

                if (!TryReadNumber("1. 가위  2. 바위  3. 보 선택 후 엔터\n", 1, 3, out int playerChoice)) return;




                int goldChange;
                string result;


                switch (playerChoice)
                {
                    case int choice when choice == computerChoice:
                        result = "무승부";
                        goldChange = bet * 5;
                        break;

                    case 1 when computerChoice == 3:
                    case 2 when computerChoice == 1:
                    case 3 when computerChoice == 2:
                        result = "승리";
                        goldChange = bet * 3;
                        break;


                    default:
                        result = "패배";
                        goldChange = -Math.Min(bet * 7, balance);
                        break;
                }



                balance += goldChange;
                Console.WriteLine("나 " + choiceNames[playerChoice] + " / 컴퓨터 " + choiceNames[computerChoice]);
                Console.WriteLine(result + " | " + goldChange.ToString("+#,0;-#,0;0") + "원 | 잔액 " + balance.ToString("N0") + "원");
            }

            Console.WriteLine("\n게임이 종료되었습니다. 최종 소지금은 " + balance.ToString("N0") + "원 입니다.");
        }



        private static bool TryReadNumber(string prompt, int min, int max, out int number)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                {
                    number = 0;
                    return false;
                }

                if (int.TryParse(input, out number) && number >= min && number <= max) return true;


                Console.WriteLine(min.ToString("N0") + "~" + max.ToString("N0") + " 사이의 금액만 배팅 가능합니다.");
            }
        }
    }
}