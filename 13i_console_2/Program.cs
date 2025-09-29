namespace _13i_console_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //egy ciklus ami folyton meghívj a menu-t
            while (true) {
                //futtatja a menu-t
                ManageMenu();
            }
        }
        //egy függvény, ami kezeli a menu-t
        static void ManageMenu() {
            //ki kell írni a menu-t
            WriteMenu();
            //be kell kérni egy számot
            int num = GetNumber(1, 6);
            //Console.WriteLine("Sikeres szám megadás! " + num);
            //kiválasztja a megfelelő függvényt
            SwitchMenu(num);
            Console.ReadKey();
        }

        //egy függvény, ami kiírja a menu-t
        static void WriteMenu()
        {
            //subject
            //legkisebb : abc
            //legnagyobb: fordított abc
            Console.Clear();
            Console.WriteLine("1. adatok listázása");
            Console.WriteLine("2. adat létrehozása");
            Console.WriteLine("3. legnagyobb adat");
            Console.WriteLine("4. legkisebb adat");
            Console.WriteLine("5. adat törlése");
            Console.WriteLine("6. kilépés");
            Console.WriteLine();
        }
        //egy függvény, ami megnézi helyes-e a beírt szám
        static int GetNumber(int min = int.MinValue, int max = int.MaxValue) {
            Console.Write("Add meg a számot! ");
            string line = Console.ReadLine().Trim(' ',',','.');
            int result = 0;
            if (int.TryParse(line, out result))
                if(result <= max && result >= min)
                    return result;
                else
                    Console.WriteLine("A szám nem a megadott határértéken belül van");
            else
                Console.WriteLine("Nem szám lett megadva");
            result = GetNumber(min, max);
            return result;
        }
        //egy függvény, ami megnézi melyik számot írtuk be
        static void SwitchMenu(int num)
        {
            switch (num)
            {
                case 1:
                    funcOne();
                    break;
                case 2:
                    funcTwo();
                    break;
                case 3:
                    funcThree();
                    break;
                case 4:
                    funcFour();
                    break;
                case 5:
                    funcFive();
                    break;
                case 6:
                    funcSix();
                    break;
                default:
                    Console.WriteLine("Hibás menupont került megadásra");
                    break;
            }
        }
        //egy függvény az első funkcióra
        static void funcOne() { }
        //egy függvény az második funkcióra
        static void funcTwo() { }
        //egy függvény az harmadik funkcióra
        static void funcThree() { }
        //egy függvény az negyedik funkcióra
        static void funcFour() { }
        //egy függvény az ötödik funkcióra
        static void funcFive() { }
        //egy függvény az hatodik funkcióra
        static void funcSix() { }
    }
}
