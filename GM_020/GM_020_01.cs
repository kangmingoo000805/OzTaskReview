using System;

namespace OzReview.GM_020
{
    // 건물 부모 클래스
    abstract class Building
    {
        public string Name { get; }
        protected int BaseProsperity { get; }

        protected Building(string name, int baseProsperity)
        {
            Name = name;
            BaseProsperity = baseProsperity;
        }

        public abstract int GetDailyProsperity(Building[,] village, int row, int col);


        // 마을 범위 밖이면 빈 칸ㅂ처리
        protected Building GetBuilding(Building[,] village, int row, int col)
        {
            if (row < 0 || row >= village.GetLength(0) || col < 0 || col >= village.GetLength(1)) return null;

            return village[row, col];
        }




        // 상하좌우 네 칸 가져오기
        protected Building[] GetFourNeighbors(Building[,] village, int row, int col)
        {
            return new Building[]
            {
                GetBuilding(village, row - 1, col),
                GetBuilding(village, row + 1, col),
                GetBuilding(village, row, col - 1),
                GetBuilding(village, row, col + 1)
            };
        }





        // 주변 여덟 칸 공원 보너스

        protected int GetParkBonus(Building[,] village, int row, int col)
        {
            int bonus = 0;

            for (int r = row - 1; r <= row + 1; r++)
            {


                for (int c = col - 1; c <= col + 1; c++)
                {


                    if (r == row && c == col) continue;

                    if (GetBuilding(village, r, c) is Park) bonus += 5;


                }

            }

            return bonus;
        }
    }

    
    class House : Building      // 집
    {
        public House() : base("집", 10) { }


        public override int GetDailyProsperity(Building[,] village, int row, int col)
        {


            int prosperity = BaseProsperity;
            bool hasMarket = false;




            foreach (Building neighbor in GetFourNeighbors(village, row, col))
            {
                if (neighbor is House) prosperity += 5;
                if (neighbor is Market) hasMarket = true;


            }

            if (hasMarket) prosperity += 10;




            prosperity += GetParkBonus(village, row, col);

            return prosperity;

        }

    }

    
    class Market : Building     // 시장
    {
        public Market() : base("시장", 20) { }


        public override int GetDailyProsperity(Building[,] village, int row, int col)
        {

            int prosperity = BaseProsperity;



            if (HasConnectedMarket(village, row, col))
            {

                prosperity = 35;

            }

            foreach (Building neighbor in GetFourNeighbors(village, row, col))
            {
                if (neighbor is House) prosperity += 10;



            }


            prosperity += GetParkBonus(village, row, col);
            return prosperity;



        }








        // 같은 행,열 자신을 제외한 시장 존재 확인하기
        bool HasConnectedMarket(Building[,] village, int row, int col)
        {
            for (int c = 0; c < village.GetLength(1); c++) if (c != col && village[row, c] is Market) return true;
            for (int r = 0; r < village.GetLength(0); r++) if (r != row && village[r, col] is Market) return true;





            return false;
        }


    }

  
    class Park : Building  // 공원
    {
        public Park() : base("공원", 0) { }


        public override int GetDailyProsperity(Building[,] village, int row, int col)
        {
            return 0;

        }



    }





    //전체 번영도 계산
    internal class GM_020_01
    {
        static void Main(string[] args)
        {
            Building[,] village = new Building[5, 5];

            village[0, 0] = new House();
            village[0, 1] = new Market();
            village[1, 1] = new Park();

            village[1, 0] = new House();
            village[0, 4] = new Market();
            village[4, 1] = new Market();
            village[1, 2] = new Park();




            int total = 0;

            for (int row = 0; row < village.GetLength(0); row++)
            {
                for (int col = 0; col < village.GetLength(1); col++)
                {
                    Building building = village[row, col];



                    if (building == null) continue;


                    int daily = building.GetDailyProsperity(village, row, col);
                    total += daily;


                    Console.WriteLine("(" + row + ", " + col + ") " + building.Name + " : " + daily);
                }



            }




            Console.WriteLine("마을 총 번영도 : " + total);



        }
    }
}