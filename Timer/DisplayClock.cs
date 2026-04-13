using System.Data;
using System.Diagnostics;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;

public class DisplayClock
{
    private int limit;
    public int Value {get; private set;}

    public NumberDisplay(int limit)
    {
        this._limit = limit;
        this.Value = 0;
    }
        public bool Increment()
        {
            this.Value++;

            if (this.Value == this._limit)
        {
            this.Value = 0;
            Console.WriteLine("RAN OUT OF TIME WOMP WOMP");
            return true;
        }
        return false;
        
    
        }
    
}