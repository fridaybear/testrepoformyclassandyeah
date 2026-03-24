using System.Security.Cryptography.X509Certificates;

public class DisplayClock
{
    private int limit;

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
            return true;
        }
        return false;
        }
    
}