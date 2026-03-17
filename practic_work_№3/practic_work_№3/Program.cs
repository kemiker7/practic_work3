using System.Security.Cryptography.X509Certificates;

namespace practic_work__3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- СИМУЛЯЦИЯ КИБЕРАТАКИ -----");
            ProtectionSystem sys = new ProtectionSystem("Роскомнадзор", 5);
            Skyda virus = new Skyda() { protectionSystem = sys };

            IReactProtectionFall basicobs = new BasicLayerNotifier(1);
            IReactProtectionFall endobs = new EndLayerNotifier(5);
            basicobs.Subscribe(virus);
            endobs.Subscribe(virus);

            Console.WriteLine("==================================================");
            Console.WriteLine("      [!] ВНИМАНИЕ: ОБНАРУЖЕН ВИРУС SKYDA [!]     ");
            Console.WriteLine("==================================================");
            Console.WriteLine($"ЦЕЛЬ: {sys.Title}");
            Console.WriteLine($"НАЧАЛО АТАКИ: {sys.Date}");
            Console.WriteLine($"СЛОЕВ ЗАЩИТЫ: {sys.ProtectionLayerNumber}");
            Console.WriteLine("--------------------------------------------------\n");

            int i = 1;
            
            while (sys.FailedProtectionLayerNumber < sys.ProtectionLayerNumber)
            {
                Console.WriteLine($"---- ПОПЫТКА НОМЕР {i} ----");
                Console.WriteLine($"Вирус Skyda сканирует порты...");
                virus.Attack();
                virus.NotifyProtectionFall();
                sys.ProtectionCheck();
                Console.WriteLine("----------------------------\n");
                i++;
            }
            Console.WriteLine("\n==================================================");
            Console.WriteLine("   [КРИТИЧЕСКАЯ ОШИБКА] СИСТЕМА ВЗЛОМАНА          ");
            Console.WriteLine("==================================================");

        }
        
    }
    delegate void ProtectionFallHandler(object sender, ProtectionFallEventArgs e);
}
