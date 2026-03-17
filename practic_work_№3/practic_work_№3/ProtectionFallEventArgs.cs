using System;
using System.Collections.Generic;
using System.Text;

namespace practic_work__3
{
    // Хранит в себе количество прорванных
    // слоёв защиты FalledProtectionLayersNumber и систему защиты,
    // в котором эти слои пали.
    internal class ProtectionFallEventArgs : EventArgs
    {
        public int FalledProtectionLayersNumber { get; set; }
        public ProtectionSystem SystemPr { get; set; }
    }
}
