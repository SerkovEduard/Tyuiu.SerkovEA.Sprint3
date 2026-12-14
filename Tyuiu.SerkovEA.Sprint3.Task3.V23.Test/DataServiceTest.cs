using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint3.Task3.V23.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task3.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string res = ds.ReplaceCharOnNum("fdsst siu vsrs", 's', '8');
            Assert.AreEqual("fd88t 8iu v8r8", res);
        }
    }
}
