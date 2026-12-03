using System;
class Program
{
    static void Main()
    {
        // Read units consumed.
        // Tiered pricing:
        //   First 100 units: Tier 1
        //   Next 200 units (101-300): Tier 2
        //   Above 300 units: Tier 3
        // Print each applicable tier:
        //   Tier 1: <units in tier> units at 10 cents
        //   Tier 2: <units in tier> units at 15 cents  (only if applicable)
        //   Tier 3: <units in tier> units at 25 cents  (only if applicable)
    }
}
