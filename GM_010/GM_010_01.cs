using System;

namespace OzReview.GM_010
{
    internal class GM_010_01
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. 문자열 거꾸로 출력");
            Console.WriteLine("2. 짝수 번째 문자만 거꾸로 출력");
            Console.WriteLine("3. 숫자만 출력");
            Console.WriteLine("4. 특정 문자 개수 세기");
            Console.WriteLine("5. 주민번호에서 하이픈과 공백 제거");





            int menu;



            while (true)
            {
                Console.Write("메뉴 선택 : ");
                string choice = Console.ReadLine();

                if (choice == null) return;

                if (int.TryParse(choice, out menu) && menu >= 1 && menu <= 5)
                    break;

                Console.WriteLine("1부터 5까지의 숫자를 입력하세요.");
            }

            if (menu == 5)
                Console.Write("연습용 가상 주민번호 입력 : ");
            else
                Console.Write("문자열 입력 : ");

            string input = Console.ReadLine();

            if (input == null) return;

            string result = "";

            switch (menu)
            {
                //1
                case 1:

                    for (int i = input.Length - 1; i >= 0; i--)
                    {
                        result += input[i];
                    }

                    break;

                // 2
                case 2:

                    string even = ""; 

                    for (int i = 1; i < input.Length; i += 2) even = input[i] + even;
                    int index = 0;

                    
                    for (int i = 0; i < input.Length; i++)
                    {


                        if ((i + 1) % 2 == 0)
                        {

                            result += even[index];
                            index++;
                        }

                        else result += input[i];

                    }

                    break;

                //3
                case 3:

                    for (int i = 0; i < input.Length; i++) if (input[i] >= '0' && input[i] <= '9') result += input[i];
                    break;

                // 4
                case 4:

                    int[] counts = new int[26];
                    input = input.ToUpper();

                    
                    for (int i = 0; i < input.Length; i++) if (input[i] >= 'A' && input[i] <= 'Z') counts[input[i] - 'A']++;


                    Console.Write("찾을 문자 입력 : ");
                    string letter = Console.ReadLine();




                    if (letter == null) return;
                    letter = letter.ToUpper();



                    if (letter.Length != 1 || letter[0] < 'A' || letter[0] > 'Z')
                    {

                        Console.WriteLine("영어문자 하나만 입력해주세요.");
                        return;


                    }

                    result = counts[letter[0] - 'A'].ToString();


                    break;

                // 5
                case 5:

                    for (int i = 0; i < input.Length; i++)
                    {
                        if (input[i] != '-' && input[i] != ' ') result += input[i];


                    }


                    break;
            }


            Console.WriteLine("결과 : " + result);
        }
    }
}