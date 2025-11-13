using System.Security.AccessControl;
using System.Xml.Linq;
using FeettInches;

namespace FeettInches 
{
    internal class Program
    {
        struct Distance
        {
            public int feetMeasure; //футы
            public int inchesMeasure; //дюймы
        }
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //объявляем три переменых 
            //фут, дюйм, длина
            Distance fiestSegment;
            Distance secondSegment;
            Distance lengthSegment;
           
            Console.WriteLine("ВВеди значение первой длины");
            fiestSegment.feetMeasure = int.Parse(Console.ReadLine()); // ввели футы 
            fiestSegment.inchesMeasure = int.Parse(Console.ReadLine()); //ввели дюймы
            Console.WriteLine("Введи значение второй длины");
            secondSegment.feetMeasure = int.Parse(Console.ReadLine()); // ввели футы 
            secondSegment.inchesMeasure = int.Parse(Console.ReadLine()); //ввели дюймы
            //складываем все и получаем все дюймы
            double fullInchesMeasure = (fiestSegment.feetMeasure + secondSegment.feetMeasure) * 12 + secondSegment.inchesMeasure + fiestSegment.inchesMeasure; // получил все дюймы
            lengthSegment.feetMeasure = (int)fullInchesMeasure / 12; //преобразовал в футы
            lengthSegment.inchesMeasure = (int)fullInchesMeasure % 12; //остаток в дюймы
            //выводим полученный результат
            Console.WriteLine($"\nОбщее расстояние= {lengthSegment.feetMeasure} ' {lengthSegment.inchesMeasure} \"");
        }
    }
}
