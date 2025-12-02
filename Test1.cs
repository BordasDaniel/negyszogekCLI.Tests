using negyszogCLI;

namespace negyszogekCLI.Tests
{
    [TestClass]
    public sealed class Test1
    {
        Negyszog n;
        [TestInitialize]
        public void TestInitialize()
        {
            n = new();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            n = null;
        }

        [TestMethod]
        [DataRow(1, 1, 1, 4)]
        public void SzerkeszthetosegTest(int a, int b, int c, int d)
        {
            n = new Negyszog(a, b, c, d);
            Assert.IsFalse(n.SzerkeszthetoE());
        }

        [TestMethod]
        [DataRow(6, 8, 6, 8)]
        public void ParalelogrammaTest(int a, int b, int c, int d)
        {
            n = new Negyszog(a, b, c, d);
            Assert.IsTrue(Program.ParalelogrammaE(n));
        }

        [TestMethod]
        [DataRow(5, 5, 5, 5)]
        public void RombuszTest(int a, int b, int c, int d)
        {
            n = new Negyszog(a, b, c, d);
            Assert.IsTrue(Program.RombuszE(n));
        }
    }
}
