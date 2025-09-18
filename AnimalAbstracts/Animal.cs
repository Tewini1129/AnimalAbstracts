using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalAbstracts
{
    public abstract class Animal
    {

        //Has to be overriden
        public abstract void MakeSound();


        //is overridable
        public virtual void Sleep()
        {
            Console.WriteLine("The animal is sleeping");
        }

        //cant be overriden
        public void Eat()
        {
            Console.WriteLine("Eats");
        }
    }
}
