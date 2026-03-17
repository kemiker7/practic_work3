using System;
using System.Collections.Generic;
using System.Text;

namespace practic_work__3
{
    internal class ProtectionSystem
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public int ProtectionLayerNumber { get; set; }
        public int FailedProtectionLayerNumber { get; set; }
        public DateTime StartAttack = DateTime.Now;


        public ProtectionSystem(string title, int protectionLayerNumber)
        {
            Title = title; Date = DateTime.Now; ProtectionLayerNumber = protectionLayerNumber; FailedProtectionLayerNumber = 0;
        }


        public bool ProtectionCheck()
        {
            Date = Date.AddDays(1);
            if (ProtectionLayerNumber <= FailedProtectionLayerNumber)
            {
                return false; // защита -
            }
            else
            {
                return true; // защита +
            }
        }

        public void GetAttack()
        {
            Random rnd = new Random();
            int chance = rnd.Next(1, 4); // 30% шанс пробить слой
            if (chance == 1)
            {
                Console.WriteLine("[СЛОЙ ПРОБИТ]");
                FailedProtectionLayerNumber++;
            }
            else
            {
                Console.WriteLine($"{Title} пока живет...");
            }
        }
    }
}
