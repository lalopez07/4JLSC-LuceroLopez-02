using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_LuceroLopez_02
{
    internal class Coche
    {
        private int gasolina;
        public Coche(int gasolina)
        {
            this.gasolina = gasolina;
            console.WriteLine("Tenemos" + gasolina + "Litros");
        }
        public void Arrancar()
        {
            if (gasolina > 0)
            {
                Console.WriteLine("Arranca");
            }
            else
            {
                Console.WriteLine("No arranca");
            }
        }
        public void conducir()
        {
            if (gasolina > 0)
            {
                gasolina--;
                Console.WriteLine("quedan" + gasolina + "litros");
            }
            else
            {
                Console.WriteLine("no se mueve");
            }
        }
    }





