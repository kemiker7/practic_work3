using System;
using System.Collections.Generic;
using System.Text;

namespace practic_work__3
{
    
    internal class Skyda
    {
        public int KnownFalledProtectionLayerNumber { get; set; } = 0;
        public int FalledProtectionLayerNumber { get; set; }
        public ProtectionSystem protectionSystem { get; set; }
        public event ProtectionFallHandler ProtectionFall;



        public virtual void NotifyProtectionFall()
        {
            if (protectionSystem.FailedProtectionLayerNumber > KnownFalledProtectionLayerNumber)
            {
                KnownFalledProtectionLayerNumber = protectionSystem.FailedProtectionLayerNumber;
                ProtectionFallEventArgs args = new ProtectionFallEventArgs 
                { 
                    FalledProtectionLayersNumber = KnownFalledProtectionLayerNumber, 
                    SystemPr = protectionSystem
                };
                ProtectionFall?.Invoke(this, args);
            }
        }

        public virtual void Attack()
        {
            protectionSystem.GetAttack();
        }
    }
}
