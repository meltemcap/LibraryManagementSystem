using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Strategy
{
    // Strategy Pattern Context
    public class LateFeeContext
    {
        private ILateFeeStrategy strategy;

        public LateFeeContext(ILateFeeStrategy strategy)
        {
            this.strategy = strategy;
        }

        public double ExecuteStrategy(int daysLate)
        {
            return strategy.CalculateLateFee(daysLate);
        }
    }
}
