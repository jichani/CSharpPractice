namespace CSharp
{
    class Program
    {
        enum ClassType {
            None = 0,
            Knight = 1,
            Archer = 2,
            Mage = 3
        }

        struct Player
        {
            public int hp;
            public int attack;
        }

        enum MonsterType
        {
            None = 0,
            Slime = 1,
            Orc = 2,
            Skeleton = 3
        }

        struct Monster
        {
            public int hp;
            public int attack;
        }

        /// <summary>
        /// 직업 선택 메서드
        /// </summary>
        static ClassType chooseClass()
        {
            Console.WriteLine("직업을 선택하세요!");
            Console.WriteLine("[1] 기사");
            Console.WriteLine("[2] 궁수");
            Console.WriteLine("[3] 법사");

            ClassType choice = ClassType.None;

            string input = Console.ReadLine() ?? "";

            switch (input)
            {
                case "1":
                    choice = ClassType.Knight;
                    break;
                case "2":
                    choice = ClassType.Archer;
                    break;
                case "3":
                    choice = ClassType.Mage;
                    break;
            }

            return choice;
        }

        static void CreateRandomMonster(out Monster monster)
        {
            Random rand = new Random();
            int randMonster = rand.Next(1, 4); // 1~3
            switch (randMonster)
            {
                case (int)MonsterType.Slime:
                    monster.hp = 20;
                    monster.attack = 2;
                    Console.WriteLine("슬라임이 나타났다!");
                    break;
                case (int)MonsterType.Orc:
                    monster.hp = 40;
                    monster.attack = 4;
                    Console.WriteLine("오크가 나타났다!");
                    break;
                case (int)MonsterType.Skeleton:
                    monster.hp = 30;
                    monster.attack = 3;
                    Console.WriteLine("스켈레톤이 나타났다!");
                    break;
                default:
                    monster.hp = 0;
                    monster.attack = 0;
                    break;
            }
        }

        /// <summary>
        /// 캐릭터 생성 메서드
        /// </summary>
        static void CreatePlayer(ClassType choice, out Player player)
        {
            // 기사 (100/10), 궁수 (75/15), 법사 (50/20)
            switch (choice)
            {
                case ClassType.Knight:
                    player.hp = 100;
                    player.attack = 10;
                    break;
                case ClassType.Archer:
                    player.hp = 75;
                    player.attack = 15;
                    break;
                case ClassType.Mage:
                    player.hp = 50;
                    player.attack = 20;
                    break;
                default:
                    player.hp = 0;
                    player.attack = 0;
                    break;
            }
        }

        static void Fight(ref Player player, ref Monster monster)
        {
            while (true)
            {
                // 플레이어가 몬스터 공격
                monster.hp -= player.attack;
                if (monster.hp <= 0)
                {
                    Console.WriteLine("승리하였습니다!");
                    Console.WriteLine($"남은 체력 : {player.hp}");
                    break;
                }

                // 몬스터 반격
                player.hp -= monster.attack;
                if (player.hp <= 0)
                {
                    Console.WriteLine("패배했습니다!");
                    break;
                }
            }
        }

        static void EnterField(ref Player player)
        {
            while (true)
            {
                Console.WriteLine("필드에 접속했습니다!");

                // 랜덤으로 1~3 몬스터 중 하나를 리스폰
                Monster monster;
                CreateRandomMonster(out monster);

                // [1] 전투 모드로 돌입
                // [2] 일정 확률로 마을로 도망
                Console.WriteLine("[1] 전투 모드로 돌입");
                Console.WriteLine("[2] 일정 확률로 마을로 도망");

                string input = Console.ReadLine();
                if (input == "1")
                {
                    Fight(ref player, ref monster);
                }
                else if (input == "2")
                {
                    // 33% 확률로 도망
                    Random rand = new Random();
                    int randValue = rand.Next(1, 101);
                    if (randValue <= 33)
                    {
                        Console.WriteLine("도망에 성공했습니다!");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("도망에 실패했습니다!");
                        Fight(ref player, ref monster);
                    }
                }
            }
        }

        static void EnterGame(ref Player player)
        {
            Console.WriteLine("게임에 접속했습니다.");

            while (true)
            {
                Console.WriteLine("마을에 접속했습니다!");
                Console.WriteLine("[1] 필드로 간다");
                Console.WriteLine("[2] 로비로 돌아가기");

                string input = Console.ReadLine() ?? "";
               
                if (input == "1")
                {
                    EnterField(ref player);
                }
                else if (input == "2")
                {
                    break;
                }
            }
        }

        static void Main(string[] args)
        {
            ClassType choice = ClassType.None;

            while (true)
            {
                choice = chooseClass();
                if (choice != ClassType.None)
                {
                    // 캐릭터 생성
                    Player player;
                    CreatePlayer(choice, out player);

                    // 필드로 가서 몬스터랑 싸운다.
                    EnterGame(ref player);
                }
            }
        }
    }
}
 