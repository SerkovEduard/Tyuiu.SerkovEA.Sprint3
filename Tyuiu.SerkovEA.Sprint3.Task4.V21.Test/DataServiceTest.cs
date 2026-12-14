using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint3.Task4.V21.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task4.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(-5, 5);
            Assert.IsTrue(res != 0);
        }
    }
}
