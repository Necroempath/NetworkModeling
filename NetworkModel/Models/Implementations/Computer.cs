using NetworkModel.Models.Abstractions;
using NetworkModel.Utils;

namespace NetworkModel.Models;

public class Computer : Host, INode
{
    private Dictionary<IP, MAC> _arpCache = new();


    public Computer(IP ip, MAC mac)
    {
        IP = ip;
        MAC = mac;
    }
    
    public Frame Send()
    {
        object data = "Goodbye, World";
        IP destinationIP = new([10, 12, 11, 0]);
        
        var packet = EncapsulateL3(data, destinationIP);
        Frame frame = null;
        
        if (_arpCache.TryGetValue(destinationIP, out MAC mac))
        {
            frame = EncapsulateL2(packet, mac);
        }
        else
        {
            frame = EncapsulateL2(CreateARP(destinationIP), MAC.Broadcast);
        }
        
        return frame;
    }

    public void Receive(Frame frame)
    {
        Console.WriteLine("Data received");
    }
}