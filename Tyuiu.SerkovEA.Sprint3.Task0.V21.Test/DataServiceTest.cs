using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint3.Task0.V21.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task0.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double res = ds.GetSumSeries(1.5, 1, 13);
            Assert.IsTrue(res != 0);
        }
    }
}
