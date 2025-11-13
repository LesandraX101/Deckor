using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public static class MaterialCalculator
    {
        // Расчёт закупаемого материала

        public static int Calculate(
            double ratio,       // коэффициент типа продукции
            double scrap,       // процент брака (0.2 = 20%)
            int count,          // количество продукции
            double p1,          // параметр №1
            double p2,          // параметр №2
            double stock        // остаток на складе
        )
        {
            // Валидация входных данных
            if (ratio <= 0 || scrap < 0 || count < 0 || p1 <= 0 || p2 <= 0 || stock < 0)
                return -1;

            // расход на 1 единицу
            double baseAmount = p1 * p2 * ratio;

            // всего требуется
            double totalAmount = baseAmount * count;

            // учитываем брак
            totalAmount = totalAmount * (1 + scrap);

            // вычитаем склад
            double need = totalAmount - stock;

            if (need <= 0)
                return 0;

            return (int)Math.Ceiling(need);
        }
    }
}

