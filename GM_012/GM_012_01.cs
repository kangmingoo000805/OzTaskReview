using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OzReview.GM_012
{
    enum AgeRating
    {
        All,
        Teen,
        Adult
    }

    struct Game
    {
        public string Title;
        public AgeRating Age;
        public int Price;
        public double Score;
        public (bool Dlc, bool BadOptimization, bool ManyBugs) Notes;
    }

    internal struct GM_012_01
    {

        static void Main(string[] args)
        {
            Game[] games = new Game[5];
            games[0] = new Game
            {
                Title = "TEKKEN 8",
                Age = AgeRating.Teen,
                Price = 29880,
                Score = 8.5,
                Notes = (true, false, false)
            };
            games[1] = new Game
            {
                Title = "Subnautica 2",
                Age = AgeRating.Teen,
                Price = 33700,
                Score = 9.2,
                Notes = (false, true, true)
            };
            games[2] = new Game
            {
                Title = "Sons Of The Forest",
                Age = AgeRating.Adult,
                Price = 32000,
                Score = 8.7,
                Notes = (false, false, false)
            };
            games[3] = new Game
            {
                Title = "Call of Duty: Modern Warfare 4",
                Age = AgeRating.Adult,
                Price = 80000,
                Score = 8.3,
                Notes = (false, false, false)
            };
            games[4] = new Game
            {
                Title = "Planet Zoo 2",
                Age = AgeRating.All,
                Price = 41200,
                Score = 7.1,
                Notes = (false, false, true)
            };


            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. 모든 게임 정보 출력");
                Console.WriteLine("2. 특정 조건의 게임 출력");
                Console.WriteLine("3. 종료");
                Console.Write("선택 : ");
                string input = Console.ReadLine();


                if (input == null) return;


                int filter = 0;

                switch (input)
                {
                    case "1":
                        break;



                    case "2":
                        Console.WriteLine("1. 평점 9.0 이상");
                        Console.WriteLine("2. Adult 등급");
                        Console.WriteLine("3. 특이사항이 있는 게임");
                        Console.Write("조건 선택 : ");
                        input = Console.ReadLine();

                        if (input == null) return;


                        if (!int.TryParse(input, out filter) || filter < 1 || filter > 3)
                        {
                            Console.WriteLine("조건은 1~3 중에서만 선택하세요.");
                            continue;
                        }


                        break;




                    case "3":

                        return;


                    default:
                        Console.WriteLine("메뉴는 1~3 중에서만 선택하세요.");
                        continue;
                }







                for (int i = 0; i < games.Length; i++)
                {

                    Game game = games[i];


                    if (filter == 1 && game.Score < 9.0) continue;
                    if (filter == 2 && game.Age != AgeRating.Adult) continue;
                    string notes = "";

                    if (game.Notes.Dlc)
                    {
                        notes = "DLC 곧 나온다.";
                    }

                    if (game.Notes.BadOptimization)
                    {
                        if (notes != "") notes += " / ";
                        notes += "최적화 좋지 않다.";
                    }

                    if (game.Notes.ManyBugs)
                    {
                        if (notes != "") notes += " / ";
                        notes += "버그 매우 많음";
                    }

                    if (filter == 3 && notes == "") continue;




                    Console.WriteLine();
                    Console.WriteLine("타이틀 : " + game.Title);
                    Console.WriteLine("이용 등급 : " + game.Age);
                    Console.WriteLine("가격 : " + game.Price.ToString("N0") + "원");
                    Console.WriteLine("평점 : " + game.Score.ToString("0.0"));

                    if (notes == "")
                        Console.WriteLine("특이사항 : 없음");
                    else
                        Console.WriteLine("특이사항 : " + notes);
                }



            }




        }
    }


}