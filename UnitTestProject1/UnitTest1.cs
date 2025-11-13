using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using WindowsFormsApp1;

namespace MaterialTests
{
[TestClass]
public class MaterialCalculatorTests
{
    // TC_CALC_01 — корректный расчёт
    [TestMethod]
    public void Calculate_ValidData_ReturnsCorrectResult()
    {
        // Arrange
        double ratio = 3.25;
        double scrap = 0.007;    // 0.7% → 0.007
        int count = 10;
        double p1 = 1.5;
        double p2 = 2.0;
        double stock = 5;

        // Act
        int result = MaterialCalculator.Calculate(ratio, scrap, count, p1, p2, stock);

        // Assert
        Assert.IsTrue(result > 0);
    }

    // TC_CALC_02 — отрицательный параметр
    [TestMethod]
    public void Calculate_NegativeParam_ReturnsMinusOne()
    {
        double ratio = 3.25;
        double scrap = 0.007;
        int count = -1;     // ❗ ошибка
        double p1 = 1.5;
        double p2 = 2.0;
        double stock = 5;

        int result = MaterialCalculator.Calculate(ratio, scrap, count, p1, p2, stock);

        Assert.AreEqual(-1, result);
    }

    // TC_CALC_03 — нулевые параметры (ошибка)
    [TestMethod]
    public void Calculate_ZeroParams_ReturnsMinusOne()
    {
        int result = MaterialCalculator.Calculate(3.25, 0.007, 10, 0, 2, 5);
        Assert.AreEqual(-1, result);
    }

    // TC_CALC_04 — склад перекрывает потребность
    [TestMethod]
    public void Calculate_EnoughStock_ReturnsZero()
    {
        int result = MaterialCalculator.Calculate(
            ratio: 1,
            scrap: 0,
            count: 1,
            p1: 1,
            p2: 1,
            stock: 1000
        );

        Assert.AreEqual(0, result);
    }

    // TC_CALC_05 — проверка округления вверх
    [TestMethod]
    public void Calculate_RoundUp_WorksCorrectly()
    {
        // требуемое количество будет небольшим,
        // но не целым → ожидаем округление вверх до 1
        int result = MaterialCalculator.Calculate(
            ratio: 1,
            scrap: 0,
            count: 1,
            p1: 0.3,
            p2: 0.3,
            stock: 0
        );

        Assert.AreEqual(1, result);
    }
}
}