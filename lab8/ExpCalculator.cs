using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8
{
    public class ExpCalculator
    {
        private const double Tolerance = 1e-12;

        public double CalculateByLoop(double x)
        {
            double sum = 1.0;
            double term = 1.0;
            int n = 1;
            while (Math.Abs(term) > Tolerance)
            {
                term *= x / n;
                sum += term;
                n++;
                if (n > 1000) break;
            }
            return sum;
        }

        public double CalculateByRecursion(double x) => Rec(1.0, 1.0, 1, x);

        private double Rec(double sum, double term, int n, double x)
        {
            if (Math.Abs(term) < Tolerance) return sum;
            term *= x / n;
            return Rec(sum + term, term, n + 1, x);
        }
    }
}
