using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint3.Task6.V23.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task6.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int res = ds.GetSumTheDivisors(18, 28);
            Assert.IsTrue(res > 0);
        }
    }
}
