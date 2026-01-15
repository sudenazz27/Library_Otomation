using System;
using System.Drawing;
using System.Windows.Forms;

namespace library_1
{
    public static class Tema
    {
        // Temel renkler (Varsayılan)
        public static Color ArkaPlan = SystemColors.Control;
        
        public static void Uygula_Login(Form form)
        {
            // Standart
            form.BackColor = ArkaPlan;
            form.BackgroundImage = null;
        }

        public static void Uygula_Genel(Form form)
        {
             // Standart
             form.BackColor = ArkaPlan;
        }

        // Uyumluluk için
        public static void Uygula(Form form)
        {
            Uygula_Genel(form);
        }
    }
}
