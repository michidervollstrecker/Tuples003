namespace Tuples003
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Random rnd = new Random();
            string[] plr = new string[4];
            string[] plr2 = new string[4];
            Console.WriteLine("Geben einen Namen ein: \n");
            string? sname = Console.ReadLine();
            Console.WriteLine("Wählen Sie eine Klasse aus: \n [1] Warrior \n [2] Shield \n [3] Tank \n");

            string uinputs = Console.ReadLine();
            if (int.TryParse(uinputs, out int uinput)) { } else { Console.WriteLine("Invalid format"); }

            switch (uinput)
            {
                case 1:
                    Console.WriteLine("Warrior ausgewählt");

                    Warrior warrior = new Warrior(sname, rnd.Next(20, 60), rnd.Next(20, 25), rnd.Next(80, 200));
                    Tuple<string, int, int, int> w1 = new Tuple<string, int, int, int>(sname, rnd.Next(20, 60), rnd.Next(20, 25), rnd.Next(80, 200));
                    Console.WriteLine(" Name: {0} \n Attack: {1}\n Defense: {2} \n Health: {3} \n", w1.Item1, w1.Item2, w1.Item3, w1.Item4);
                    plr[0] = w1.Item1; plr[1] = Convert.ToString(w1.Item2); plr[2] = Convert.ToString(w1.Item3); plr[3] = Convert.ToString(w1.Item4);
                    // string[] player1 = { w1.Item1 + w1.Item2 + w1.Item3 + w1.Item4 };
                    break;

                case 2:
                    Console.WriteLine("Shield ausgewählt");

                    Shield shield = new Shield(sname, rnd.Next(40, 60), rnd.Next(80, 100), rnd.Next(150, 250));
                    Tuple<string, int, int, int> w2 = new Tuple<string, int, int, int>(sname, rnd.Next(40, 60), rnd.Next(80, 100), rnd.Next(150, 250));
                    Console.WriteLine(" Shield\n Name: {0}\n Attack: {1} \n Defense: {2} \n Health: {3} \n", w2.Item1, w2.Item2, w2.Item3, w2.Item4);
                    plr[0] = w2.Item1; plr[1] = Convert.ToString(w2.Item2); plr[2] = Convert.ToString(w2.Item3); plr[3] = Convert.ToString(w2.Item3);

                    break;
                case 3:
                    Console.WriteLine("Tank ausgewählt");
                    {
                        Tank tnk = new Tank(sname, rnd.Next(400, 500), rnd.Next(100, 200), rnd.Next(400, 500));
                        Tuple<string, int, int, int> w3 = new Tuple<string, int, int, int>(sname, rnd.Next(400, 500), rnd.Next(100, 200), rnd.Next(400, 500));
                        Console.WriteLine(" Name: {0}\n Attack: {1} \n Defense: {2}\n Health: {3} \n", w3.Item1, w3.Item2, w3.Item3, w3.Item4);
                        plr[0] = w3.Item1; plr[1] = Convert.ToString(w3.Item1); plr[2] = Convert.ToString(w3.Item2); plr[3] = Convert.ToString(w3.Item3);
                    }
                    break;
            }


            Console.WriteLine("Spieler 2: ");
            Console.WriteLine("Spieler 2 Name: ");
            string? sname2 = Console.ReadLine();
            Console.WriteLine("Spieler 2 Klasse;");
            Console.WriteLine("Wählen Sie eine Klasse aus: \n [1] Warrior \n [2] Shield \n [3] Tank \n");
            int uinput2 = int.Parse(Console.ReadLine());
            switch (uinput2)
            {
                case 1:

                    Console.WriteLine("Warrior ausgewählt \n");
                    Warrior warrior1 = new Warrior(sname2, rnd.Next(10, 20), rnd.Next(5, 10), rnd.Next(30, 50));
                    Tuple<string, int, int, int> w2 = new Tuple<string, int, int, int>(sname2, rnd.Next(20, 80), rnd.Next(20, 50), rnd.Next(50, 100));
                    Console.WriteLine(" Name: {0} \n Attack: {1}\n Defense: {2} \n Health: {3} \n", w2.Item1, w2.Item2, w2.Item3, w2.Item4);
                    plr2[0] = w2.Item1; plr2[1] = Convert.ToString(w2.Item2); plr2[2] = Convert.ToString(w2.Item3);

                    break;
                case 2:
                    Console.WriteLine("Shield ausgewählt \n");

                    Shield shield2 = new Shield(sname2, rnd.Next(50, 100), rnd.Next(50, 100), rnd.Next(50, 100));
                    Tuple<string, int, int, int> w3 = new Tuple<string, int, int, int>(sname2, rnd.Next(50, 100), rnd.Next(50, 100), rnd.Next(50, 100));
                    Console.WriteLine(" Shield \t Name: {0}\t ttack: {1} \t Defense: {2} \t Health: {3} \t", w3.Item1, w3.Item2, w3.Item3, w3.Item4);
                    plr2[0] = sname; plr2[1] = Convert.ToString(w3.Item2); plr2[2] = Convert.ToString(w3.Item3); plr2[3] = Convert.ToString(w3.Item4);

                    break;
                case 3:
                    Console.WriteLine("Tank ausgewählt \n");
                    {
                        Tank tnk2 = new Tank(sname2, rnd.Next(20, 50), rnd.Next(50, 100), rnd.Next(100, 200));
                        Tuple<string, int, int, int> w4 = new Tuple<string, int, int, int>(sname2, rnd.Next(50, 100), rnd.Next(50, 100), rnd.Next(50, 100));
                        Console.WriteLine(" Name: {0}\n Attack: {1} \n Defense: {2}\n Health: {3} \n", w4.Item1, w4.Item2, w4.Item3, w4.Item4);
                        plr2[0] = sname2; plr2[0] = Convert.ToString(w4.Item1); plr2[1] = Convert.ToString(w4.Item2); plr2[2] = Convert.ToString(w4.Item3);

                    }
                    break;
            }
            Console.WriteLine("P1:\v\\ Name = {0} Attack: {1}  \\  Defense: {2} \\ Health: {3} ", sname, plr[1], plr[1], plr[2], plr[3]);
            Console.WriteLine("P2: \v\\ Name = {0} Attack: {1} \\ Defense: {2} \\Health: {3} ", sname2, plr2[1], plr2[1], plr2[2], plr2[3]);

        }
        internal class Warrior
        {
            public string Name { get; set; }
            public int Attack { get; set; }
            public int Defense { get; set; }
            public int Health { get; set; }

            public Warrior(string name, int attack, int defense, int health)
            {
                Name = name;
                Attack = attack;
                Defense = defense;
                Health = Health;
            }
        }
        internal class Shield
        {
            public string Name { get; set; }
            public int Attack { get; set; }
            public int Defense { get; set; }
            public int Health { get; set; }

            public Shield(string name, int attack, int defense, int health)
            {
                Name = name;
                Attack = attack;
                Defense = defense;
                Health = Health;
            }
        }
        internal class Tank
        {
            public string Name { get; set; }
            public int Attack { get; set; }
            public int Defense { get; set; }
            public int Health { get; set; }

            public Tank(string name, int attack, int defense, int health)
            {
                Name = name;
                Attack = attack;
                Defense = defense;
                Health = Health;
            }
        }
    }
}







