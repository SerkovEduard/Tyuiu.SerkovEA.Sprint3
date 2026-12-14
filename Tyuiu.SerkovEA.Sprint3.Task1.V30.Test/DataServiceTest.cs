using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint3.Task1.V30.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task1.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double res = ds.GetSumSeries(0.5, 1, 12);
            Assert.IsTrue(res != 0);
        }
    }
}
