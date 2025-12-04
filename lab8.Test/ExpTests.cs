using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8.Test
{
    public class ExpTests
    {
        private readonly ExpCalculator calc = new();

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(-1)]
        [InlineData(2)]
        [InlineData(5)]
        public void LoopAndRecursion_MatchExact(double x)
        {
            double loopRes = calc.CalculateLoop(x);
            double recRes = calc.CalculateRecursion(x);
            double exact = Math.Exp(x);

            Assert.Equal(exact, loopRes, 8);
            Assert.Equal(exact, recRes, 8);
        }
    }
}
