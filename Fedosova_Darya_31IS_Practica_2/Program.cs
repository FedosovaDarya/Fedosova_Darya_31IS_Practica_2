using Fedosova_Darya_31IS_Pr2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fedosova_Darya_31IS_Pr2
{
    // Базовый класс: Автомобиль 
    class Автомобиль
    {
        public string Марка { get; set; }
        public string Госномер { get; set; }

        public Автомобиль(string марка, string госномер)
        {
            Марка = марка;
            Госномер = госномер;
        }

        public void Показать()
        {
            Console.WriteLine($"Автомобиль: марка — {Марка}, номер — {Госномер}");
        }
    }

    // Производный класс: Легковой автомобиль
    class ЛегковойАвтомобиль
    {
        // Дублируем поля базового класса
        public string Марка { get; set; }
        public string Госномер { get; set; }
        public int ЧислоМест { get; set; }

        public ЛегковойАвтомобиль(string марка, string госномер, int числоМест)
        {
            Марка = марка;
            Госномер = госномер;
            ЧислоМест = числоМест;
        }

        public void Показать()
        {
            Console.WriteLine($"Легковой автомобиль: марка — {Марка}, номер — {Госномер}, " +
            $"Число пассажирских мест — {ЧислоМест}");
        }
    }

    // Производный класс: Грузовой автомобиль
    class ГрузовойАвтомобиль
    {
        // Дублируем поля базового класса
        public string Марка { get; set; }
        public string Госномер { get; set; }
        public int Грузоподъемность { get; set; }

        public ГрузовойАвтомобиль(string марка, string госномер, int грузоподъемность)
        {
            Марка = марка;
            Госномер = госномер;
            Грузоподъемность = грузоподъемность;
        }

        public void Показать()
        {
            Console.WriteLine($"Грузовой автомобиль: марка — {Марка}, номер — {Госномер}, " +
            $"Грузоподъемность — {Грузоподъемность}");
        }
    }

    // Класс для демонстрации работы
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем объекты
            Автомобиль автомобиль = new Автомобиль("Matiz", "E423EE");
            ЛегковойАвтомобиль легковой = new ЛегковойАвтомобиль("Toyota", "Т156СС", 5);
            ГрузовойАвтомобиль грузовой = new ГрузовойАвтомобиль("КамАЗ", "К456ТР", 12000);
            автомобиль.Показать();
            легковой.Показать();
            грузовой.Показать();
            Console.WriteLine();
            Console.ReadLine();
        }
    }
}
