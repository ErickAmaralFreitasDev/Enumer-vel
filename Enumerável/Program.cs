using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enumerável
{
    internal class Program
    {
        enum Sport
        {
            Football,
            Baseball,
            Basketball,
            Hockey,
            Boxing,
            Rugby,
            Tennis
        }

        //class ManualSportSequence : IEnumerable<Sport>
        //{
        //    public IEnumerator<Sport> GetEnumerator()
        //    {
        //        return new ManualSportEnumerator();
        //    }
        //    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        //    {
        //        return GetEnumerator();
        //    } 
        //}

        //class ManualSportEnumerator : IEnumerator<Sport>
        //{
        //    int current = -1;
        //    public Sport Current => (Sport)current;
        //    public void Dispose() { return; }
        //    object System.Collections.IEnumerator.Current => Current;
        //    public bool MoveNext()
        //    {
        //        var maxEnumValue = Enum.GetValues(typeof(Sport)).Length;
        //        if ((int)Current >= maxEnumValue - 1)
        //        {
        //            return false;
        //        }
        //        current++;
        //        return true;
        //    }
        //    public void Reset()
        //    {
        //        current = 0;
        //    }
        //}

        class BetterSportSequence : IEnumerable<Sport>
        {
            public IEnumerator<Sport> GetEnumerator()
            {
                int MaxEnumValue = Enum.GetValues(typeof(Sport)).Length -1;
                for (int i = 0; i <= MaxEnumValue; i++)
                {
                    yield return (Sport)i;
                }
            }
            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }
        static void Main(string[] args)
        {
            var sports = new BetterSportSequence();
            foreach (var sport in sports)
            {
                Console.WriteLine(sport);
            }
        }
    }
}
