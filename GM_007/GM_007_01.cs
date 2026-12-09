using System;

namespace OzReview.GM_007
{
    internal class GM_007_01
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            int playerHp = 100;
            int monsterHp = 200;

            bool charged = false;
            bool invincible = false;

            while (playerHp > 0 && monsterHp > 0)
            {
                Console.WriteLine("\n플레이어 체력 " + playerHp + " / 몬스터 체력 " + monsterHp);
                Console.WriteLine("1. 일반 공격 [피해량 10]");
                Console.WriteLine("2. 가로 베기 [피해량 50]");
                Console.WriteLine("3. 찌르기 [피해량 25]");
                Console.WriteLine("4. 내려치기 [피해량 35]");
                Console.WriteLine("치트를 쓰려면 '0'을 입력하세요.");
                Console.Write("입력 : ");

                string input = Console.ReadLine();

                if (input == null)
                {
                    return;
                }

                input = input.Trim();

                if (input == "0")
                {
                    Console.WriteLine("1. 무적  2. 즉사");
                    string cheat = Console.ReadLine();

                    if (cheat == null) return;


                    if (cheat == "1")
                    {
                        invincible = true;
                        Console.WriteLine("무적 치트를 켰습니다.");
                    }
                    else if (cheat == "2")
                    {
                        monsterHp = 0;
                        Console.WriteLine("즉사 치트를 사용했습니다.");
                    }
                    else Console.WriteLine("1 또는 2를 입력하세요.");


                    continue;
                }


                string skillName;
                int damage;

                switch (input)
                {
                    case "1":
                        skillName = "일반 공격";
                        damage = 10;
                        break;

                    case "2":
                        skillName = "가로 베기";
                        damage = 50;
                        break;

                    case "3":
                        skillName = "찌르기";
                        damage = 25;
                        break;

                    case "4":
                        skillName = "내려치기";
                        damage = 35;
                        break;

                    default:
                        Console.WriteLine("1~4 사이의 스킬 번호를 입력하세요.");
                        continue;
                }

                monsterHp -= damage;
                Console.WriteLine("플레이어 " + skillName + " / 피해량 " + damage);

                if (monsterHp <= 0) break;


                int monsterSkill = 0;

                if (!charged) monsterSkill = random.Next(0, 2);
                if (monsterSkill == 1)
                {

                    charged = true;
                    Console.WriteLine("몬스터가 기를 모읍니다.");

                    continue;
                }

                int monsterDamage = 10;

                if (charged)
                {


                    monsterDamage += monsterDamage / 2;
                    charged = false;
                    Console.WriteLine("몬스터가 모아 둔 기를 사용했습니다.");
                }

                if (random.Next(0, 100) < 20)
                {

                    monsterDamage *= 2;
                    Console.WriteLine("몬스터의 공격에서 치명타가 발생했습니다.");
                }




                if (invincible) monsterDamage = 0;
                playerHp -= monsterDamage;
                if (playerHp < 0) playerHp = 0;


                Console.WriteLine("몬스터 일반 공격 / 피해량 " + monsterDamage);
            }

            if (playerHp == 0)
            {
                Console.WriteLine("플레이어가 사망했습니다. 게임을 종료합니다.");
            }
            else
            {
                Console.WriteLine("몬스터를 쓰러뜨렸습니다. 게임을 종료합니다.");
            }
        }
    }
}