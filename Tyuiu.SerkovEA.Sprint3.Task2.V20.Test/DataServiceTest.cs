using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint3.Task2.V20.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task2.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double res = ds.GetMultiplySeries(1, 1, 6);
            Assert.IsTrue(res != 0);
        }
    }
}
