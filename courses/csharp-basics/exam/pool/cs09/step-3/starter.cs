using System;
class Program
{
    static void Main()
    {
        // Read units consumed.
        // Tiered pricing:
        //   First 100 units: 10 cents each
        //   Next 200 units (101-300): 15 cents each
        //   Above 300 units: 25 cents each
        // Print each applicable tier:
        //   Tier 1: <units> units x 10 = <cost>
        //   Tier 2: <units> units x 15 = <cost>  (only if > 100 units)
        //   Tier 3: <units> units x 25 = <cost>  (only if > 300 units)
        // Print: Total: <total> cents
    }
}
