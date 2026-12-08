using System;

namespace OzReview.GM_006
{
    internal class GM_006_01
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            while (true)
            {

                int[] answer = new int[3];
                bool[] picked = new bool[10];
                int count = 0;


                //중복되지 않는 숫자 뽑기
                for (int i = 0; i < answer.Length; i++)
                {
                    int number = random.Next(0, 10);


                    while (picked[number]) number = random.Next(0, 10);



                    answer[i] = number;
                    picked[number] = true;
                }



                Console.WriteLine("숫자 야구 시작. '치트'를 입력하여 치트 활성화가 가능합니다.");

                while (true)
                {
                    Console.Write("숫자 3개를 띄어쓰기로 구분하여 입력해주세요. (예: 1 2 3)\n입력 : ");
                    string input = Console.ReadLine();

                    if (input == null) return;


                    input = input.Trim();



                    if (input == "치트")
                    {
                        Console.WriteLine("치트 → 컴퓨터가 갖고 있는 숫자 : " + answer[0] + " " + answer[1] + " " + answer[2]);

                        continue;
                    }





                    string[] numbers = input.Split(' ');
                    int[] guess = new int[3];
                    bool[] used = new bool[10];
                    bool inputOk = numbers.Length == guess.Length;

                    for (int i = 0; inputOk && i < guess.Length; i++)
                    {
                        if (numbers[i].Length != 1
                            || !int.TryParse(numbers[i], out int number)
                            || number < 0 || number > 9
                            || used[number])
                        {
                            inputOk = false;
                            break;
                        }

                        guess[i] = number;
                        used[number] = true;
                    }

                    if (!inputOk)
                    {
                        Console.WriteLine("서로 다른 한 자리 숫자 3개를 공백으로 구분해 입력하세요.");
                        continue;
                    }

                    count++;

                    int strike = 0;
                    int ball = 0;
                    int outCount = 0;

                    for (int i = 0; i < answer.Length; i++)
                    {
                        int number = guess[i];

                        if (number == answer[i]) strike++;
                        else if (picked[number]) ball++;
                        else outCount++;

                    }

                    Console.WriteLine(strike + "S " + ball + "B " + outCount + "O");

                    if (strike == answer.Length)
                    {

                        Console.WriteLine("정답입니다.! 축하합니다." + count + "번 만에 맞혔습니다.");
                        break;
                    }
                }

                while (true)
                {
                    Console.WriteLine("1. 다시 시작  2. 종료");
                    string regame = Console.ReadLine();


                    if (regame == null) return;
                    if (regame == "1") break;
                    if (regame == "2") return;




                    Console.WriteLine("1 또는 2를 입력하세요.");
                }
            }
        }
    }
}