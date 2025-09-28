using NetworkModel.Models;
using NetworkModel.Utils;

namespace NetworkModel;

class Program
{
    static void Main(string[] args)
    {
        Computer compA = new(new IP([10,11,1]), new MAC("GW"));
        Computer compB = new(new IP([10,11,2]), new MAC("GW1"));
        EndPoint point = new();
        point.Attach(compA);
    }
}