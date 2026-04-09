using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаб02
{
    internal class Program
    {
    
        class Автомобиль
        { 
        public string Марка { get; set; }
            public string ГосНомер { get; set; }
            public Автомобиль(string марка, string госНомер)
            {
                Марка = марка;
                ГосНомер = госНомер;
            }
            public virtual void show()
            {
                Console.WriteLine($"Автомобиль: марка - {Марка}, номер - {ГосНомер}");
            }
            class ЛегковойАвтомобиль : Автомобиль
            { 
            public int ЧислоМест {  get; set; }
                public ЛегковойАвтомобиль(string марка, string госНомер, int числоМест)
                 : base(марка, госНомер)
                {
                    ЧислоМест = числоМест;
                }
                public override void show()
                {
                    base.show();
                    Console.WriteLine($"Число мест - {ЧислоМест}");
                }
                class ГрузовойАвтомобиль : Автомобиль
                {
                      public double Грузоподъёмность { get; set; }
                    public ГрузовойАвтомобиль(string марка, string госНомер, double грузоподъёмность)
        : base(марка, госНомер)
                    {
                        Грузоподъёмность = грузоподъёмность;
                    }
                    public override void show()
                    {
                        base.show();
                        Console.WriteLine($"Грузоподъёмность - {Грузоподъёмность}");
                    }
                    static void Main(string[] args)
                    {
                        ЛегковойАвтомобиль легковой = new ЛегковойАвтомобиль("Toyota Camry", "А123ВС", 5);
                        ГрузовойАвтомобиль грузовой = new ГрузовойАвтомобиль("KamAZ", "В789СМ", 15.5);
                        легковой.show();
                        грузовой.show();
                        Console.ReadKey();
                    }
                }
            }
        }
    }
}
