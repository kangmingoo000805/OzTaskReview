using System;

namespace OzReview.GM_011
{
    internal class GM_011_01
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            string input;

            int year;
            int month;
            int day;
            int gender;


            
            while (true)
            {

                Console.Write("생년 입력 (2자리 또는 4자리) : ");
                input = Console.ReadLine();


                if (input == null) return;
                input = input.Trim();




                if (input.Length != 2 && input.Length != 4)
                {
                    Console.WriteLine("2자리 또는 4자리로 입력하세요.");
                    continue;

                }



                if (input[0] == '+' || input[0] == '-') continue;


                if (!int.TryParse(input, out year))
                {

                    Console.WriteLine("숫자만 입력하세요.");
                    continue;


                }


                if (input.Length == 2) break;

                if (year >= 1900 && year <= 2099) break;

                Console.WriteLine("1900~2099년 사이로 입력하세요.");







            }


            
            if (input.Length == 2)
            {

                Console.WriteLine("1. " + (1900 + year) + "년");
                Console.WriteLine("2. " + (2000 + year) + "년");
                Console.WriteLine("엔터를 누르면 자동으로 선택됩니다.");


                while (true)
                {
                    Console.Write("선택 : ");
                    input = Console.ReadLine();

                    if (input == null) return;


                    if (input == "1")
                    {
                        year += 1900;
                        break;
                    }



                    if (input == "2")
                    {
                        year += 2000;
                        break;
                    }



                    if (input == "")
                    {
                        if (year <= 24) year += 2000;
                        else year += 1900;

                        break;
                    }

                    Console.WriteLine("1, 2 또는 엔터를 입력하세요.");

                }
            }

            Console.WriteLine("선택한 생년 : " + year + "년");


           
            while (true)
            {


                Console.Write("월 입력 : ");
                input = Console.ReadLine();

                if (input == null) return;
                input = input.Trim();


                if (input.Length <= 2 && int.TryParse(input, out month))
                {

                    if (input[0] == '+') continue;

                    if (month >= 1 && month <= 12) break;


                }


                Console.WriteLine("1~12월 사이로 입력하세요.");




            }





            int maxDay = 31;

            switch (month)
            {

                case 4:
                case 6:
                case 9:
                case 11:

                    maxDay = 30;
                    break;

                case 2:

                    maxDay = 28;

                    
                    if (year % 400 == 0) maxDay = 29;
                    else if (year % 100 == 0) maxDay = 28;
                    else if (year % 4 == 0) maxDay = 29;

                    break;




            }


            
            while (true)
            {
                Console.Write("일 입력 : ");
                input = Console.ReadLine();


                if (input == null) return;
                input = input.Trim();



                if (input.Length <= 2 && int.TryParse(input, out day))
                {

                    if (input[0] == '+') continue;

                    if (day >= 1 && day <= maxDay) break;



                }

                Console.WriteLine("1~" + maxDay + "일 사이로 입력하세요.");
            }




            while (true)
            {

                Console.Write("남자 1, 3 / 여자 2, 4 / 그 외 숫자는 랜덤으로 정해집니다.\n 입력 : ");
                input = Console.ReadLine();


                if (input == null) return;
                if (int.TryParse(input, out gender)) break;

                Console.WriteLine("숫자를 입력하세요.");



            }


            
            if (gender == 1 || gender == 3) gender = 1;
            else if (gender == 2 || gender == 4) gender = 2;
            else gender = random.Next(1, 3);


            
            if (year >= 2000) gender += 2;


            


            string front = "";

            int shortYear = year % 100;

            if (shortYear < 10) front += "0";
            front += shortYear;

            if (month < 10) front += "0";
            front += month;

            if (day < 10) front += "0";
            front += day;


            
            for (int count = 0; count <= 3; count++)
            {


                string back = "";


                int previous = gender;


                
                for (int i = 0; i < 6; i++)
                {

                    int number = random.Next(1, 10);


                    
                    while (number == previous) number = random.Next(1, 10);
                    back += number;



                    previous = number;




                }

                Console.WriteLine("생성 결과 : " + front + "-" + gender + back);



                if (count == 3) break;


                
                while (true)
                {
                    Console.Write("다시 생성하시겠습니까? (Y / N) : ");
                    input = Console.ReadLine();

                    if (input == null) return;

                    if (input == "Y" || input == "y") break;
                    if (input == "N" || input == "n") return;

                    Console.WriteLine("Y 또는 N을 입력하세요.");




                }
            }




            Console.WriteLine("프로그램을 종료합니다.");
        }
    }
}