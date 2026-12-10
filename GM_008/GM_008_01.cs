using System;

namespace OzReview.GM_008
{
    internal class GM_008_01
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Random random = new Random();

            long money = 10000;
            const int minBet = 1000;

            string[] shapes = { "♠", "♦", "♣", "♥" };
            string[] numbers = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

            int[] deck = new int[52];
            string[] cardNames = new string[52];
            int[] cardNumbers = new int[52];
            int cardCount = 0;

           
            for (int i = 0; i < shapes.Length; i++)
            {
                for (int j = 0; j < numbers.Length; j++)
                {
                    deck[cardCount] = cardCount;
                    cardNames[cardCount] = shapes[i] + " " + numbers[j];
                    cardNumbers[cardCount] = j + 1;
                    cardCount++;
                }
            }

            
            for (int i = deck.Length - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);

                int temp = deck[i];
                deck[i] = deck[j];
                deck[j] = temp;
            }

            Console.WriteLine("치트 1. 다음 판 첫 카드 미리보기  2. 남은 카드 전체 미리보기");

            for (int index = 0; money > 0 && index + 2 < deck.Length; index += 3)
            {
                int left = deck[index];
                int middle = deck[index + 1];
                int right = deck[index + 2];

                int leftNumber = cardNumbers[left];
                int rightNumber = cardNumbers[right];


                Console.WriteLine("\n" + (index / 3 + 1) + "판 / 소지금 " + money + "원");
                Console.WriteLine(cardNames[left] + " / ? / " + cardNames[right]);
                Console.WriteLine("[치트] 컴퓨터 카드 " + cardNames[middle]);



                if (leftNumber == rightNumber)
                {
                    money -= minBet;
                    if (money < 0) money = 0;




                    Console.WriteLine("양쪽 카드 숫자가 같아 패배했습니다. 잔액 " + money + "원");
                    continue;
                }




                while (true)
                {


                    if (money < minBet) Console.Write("최소 배팅금 미달. fold 또는 치트 번호 입력 : ");
                    else Console.Write("배팅 금액 (최소 1000원), fold 또는 치트 번호 입력 : ");


                    string input = Console.ReadLine();

                    if (input == null) return;
                    input = input.Trim();




                    if (input == "1")
                    {
                        if (index + 5 < deck.Length) Console.WriteLine("[치트] 다음 판 첫 카드 " + cardNames[deck[index + 3]]);
                        else Console.WriteLine("다음 판에 쓸 카드가 부족합니다.");
                        continue;
                    }





                    if (input == "2")
                    {
                        Console.WriteLine("[치트] 남은 카드 " + (deck.Length - index - 3) + "장");

                        for (int i = index + 3; i < deck.Length; i++) Console.Write(cardNames[deck[i]] + "  ");


                        Console.WriteLine();
                        continue;
                    }

                    if (input == "fold")
                    {
                        Console.WriteLine("폴드했습니다.");
                        break;
                    }





                    if (!long.TryParse(input, out long bet) || bet < minBet || bet > money)
                    {
                        Console.WriteLine("최소 배팅금 이상, 소지금 이하의 금액을 입력하세요.");
                        continue;
                    }

                    Console.WriteLine(cardNames[left] + " / " + cardNames[middle] + " / " + cardNames[right]);


                    int low = Math.Min(leftNumber, rightNumber);
                    int high = Math.Max(leftNumber, rightNumber);
                    int middleNumber = cardNumbers[middle];





                    if (middleNumber > low && middleNumber < high)
                    {

                        long prize = bet * 2;

                        money += prize;
                        Console.WriteLine("승리. " + prize + "원 획득");
                    }


                    else
                    {

                        money -= bet;
                        Console.WriteLine("패배. " + bet + "원 차감");
                    }



                    break;

                }
            }




            if (money == 0) Console.WriteLine("\n소지금이 0원이 되어 게임을 종료합니다.");
            else Console.WriteLine("\n카드 3장이 부족해 게임을 종료합니다. 남은 카드 1장");
            Console.WriteLine("최종 소지금 " + money + "원");
        }
    }
}