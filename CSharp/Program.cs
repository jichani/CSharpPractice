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

                    int hp;
                    int attack;
                    CreatePlayer(choice, out player);

                    Console.WriteLine($"HP{player.hp} Attack{player.attack}");

                    // 필드로 가서 몬스터랑 싸운다.
                }
            }
            
        }
    }
}
 