using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public static class ProductionCalculator
    {
        /// <summary>
        /// Рассчитывает количество материала, которое нужно закупить.
        /// </summary>
        /// <param name="count">Количество продукции</param>
        /// <param name="ratio">Коэффициент типа продукции</param>
        /// <param name="defectRate">Процент брака материала</param>
        /// <param name="param1">Параметр продукции 1</param>
        /// <param name="param2">Параметр продукции 2</param>
        /// <param name="stock">Количество материала на складе</param>
        /// <returns>Целое число — количество закупаемого материала, либо -1 при ошибке</returns>
        public static int CalculateRequiredMaterial(int count, double ratio, double defectRate,
                                                    double param1, double param2, double stock)
        {
            try
            {
                // Проверка корректности данных
                if (count <= 0 || ratio <= 0 || defectRate < 0 || param1 <= 0 || param2 <= 0 || stock < 0)
                    return -1;

                // Расчёт требуемого количества материала
                double baseMaterial = count * (param1 * param2) * ratio;

                // Учитываем процент брака
                double withDefect = baseMaterial * (1 + defectRate / 100.0);

                // Вычитаем остаток на складе
                double needToBuy = withDefect - stock;

                if (needToBuy <= 0)
                    return 0;

                return (int)Math.Ceiling(needToBuy);
            }
            catch
            {
                return -1;
            }
        }
    }
}