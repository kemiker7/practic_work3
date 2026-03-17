using System;
using System.Collections.Generic;
using System.Text;

namespace practic_work__3
{
    internal interface IReactProtectionFall
    {
        public int LayerReactorNumber { get; set; }
        public string Message { get; set; }



        public void Subscribe(Skyda skyda)
        {
            skyda.ProtectionFall += OnProtectionFall;
        }

        public void OnProtectionFall(object sender, ProtectionFallEventArgs e)
        {

        }
    }


    internal class EndLayerNotifier : IReactProtectionFall
    {
        public int LayerReactorNumber { get; set; }
        public string Message { get; set; }

        public EndLayerNotifier(int layerReactorNumber)
        {
            LayerReactorNumber = layerReactorNumber;
        }

        public void OnProtectionFall(object sender, ProtectionFallEventArgs e)
        {
            if (e.FalledProtectionLayersNumber == this.LayerReactorNumber)
            {
                Message = "------ ОТЧЕТ ------\n";
                Message += $"Текущая дата: {e.SystemPr.Date:g}\nНазвание системы безопасности: {e.SystemPr.Title}\nНомер слоя: {LayerReactorNumber}\n" +
                    $"Прошло дней с начала кибератаки: {(e.SystemPr.Date - e.SystemPr.StartAttack).Days}";
                Console.WriteLine(Message);
            }
        }
    }


    internal class BasicLayerNotifier : IReactProtectionFall
    {
        public int LayerReactorNumber { get; set; }
        public string Message { get; set; }

        public BasicLayerNotifier(int layerReactorNumber)
        {
            LayerReactorNumber = layerReactorNumber;
        }

        public void OnProtectionFall(object sender, ProtectionFallEventArgs e)
        {
            if (e.FalledProtectionLayersNumber == this.LayerReactorNumber)
            {
                Message = "------ ОТЧЕТ ------\n";
                Message += $"Текущая дата: {e.SystemPr.Date:g}\nНазвание системы безопасности: {e.SystemPr.Title}\nНомер слоя: {e.FalledProtectionLayersNumber}\n";
                Console.WriteLine(Message);
            }
        }
    }

}
