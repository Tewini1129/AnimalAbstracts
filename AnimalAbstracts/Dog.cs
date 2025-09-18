using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalAbstracts
{
    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine($"Voff voff");
        }



        public override void Sleep()
        {
            Console.WriteLine("Zzz Zz Zzz Zz");
        }

        
    }
}
