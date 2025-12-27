namespace Tuples003
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            string[] plr = new string[2];
            Tuple<string, int, int> t1 = new Tuple<string, int, int>("T", 1, 2);
            Console.WriteLine("Geben einen Namen ein: \n");
            string sname = Console.ReadLine();
            Console.WriteLine("Wählen Sie eine Klasse aus: \n [1] Warrior \n [2] Shield \n [3] Tank \n");
            // public string[,,] player = { { { "P1", "P2" }, { "PP1", "PP2" } } };
            int uinput = int.Parse(Console.ReadLine());
            switch (uinput)
            {
                case 1:
                    Console.WriteLine("Warrior ausgewählt");

                    Warrior warrior = new Warrior(sname, rnd.Next(10, 20), rnd.Next(5, 10));
                    Tuple<string, int, int> w1 = new Tuple<string, int, int>(warrior.Name, warrior.Attack, warrior.Defense);
                    Console.WriteLine(" Name: {0} \n Attack: {1}\n Defense: {2} \n", w1.Item1, w1.Item2, w1.Item3);
                    plr[0] = w1.Item1; plr[1] = Convert.ToString(w1.Item2); plr[1] = Convert.ToString(w1.Item3);

                    break;

                case 2:
                    Console.WriteLine("Shield ausgewählt");

                    Shield shield = new Shield(sname, rnd.Next(5, 10), rnd.Next(10, 30));
                    Tuple<string, int, int> w2 = new Tuple<string, int, int>(shield.Name, shield.Attack, shield.Defense);
                    Console.WriteLine(" Shield\n Name: {0}\n Attack: {1} \n Defense: {2} \n ", w2.Item1, w2.Item2, w2.Item3);
                    break;
                case 3:
                    Console.WriteLine("Tank ausgewählt");
                    {
                        Tank tnk = new Tank(sname, rnd.Next(5, 50), rnd.Next(5, 50));
                        Tuple<string, int, int> w3 = new Tuple<string, int, int>(tnk.Name, tnk.Attack, tnk.Defense);
                        Console.WriteLine(" Name: {0}\n Attack: {1} \n Defense: {2}\n", w3.Item1, w3.Item2, w3.Item3);
                    }
                    break;
            }

        }
        internal class Warrior
        {
            public string Name { get; set; }
            public int Attack { get; set; }
            public int Defense { get; set; }

            public Warrior(string name, int attack, int defense)
            {
                Name = name;
                Attack = attack;
                Defense = defense;
            }
        }
        internal class Shield
        {
            public string Name { get; set; }
            public int Attack { get; set; }
            public int Defense { get; set; }

            public Shield(string name, int attack, int defense)
            {
                Name = name;
                Attack = attack;
                Defense = defense;
            }
        }
        internal class Tank
        {
            public string Name { get; set; }
            public int Attack { get; set; }
            public int Defense { get; set; }

            public Tank(string name, int attack, int defense)
            {
                Name = name;
                Attack = attack;
                Defense = defense;
            }
        }
    }

}

