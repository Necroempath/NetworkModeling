using NetworkModel.Utils;

namespace NetworkModel.Models.Abstractions;

public abstract class Host : IPDevice
{
    protected Packet EncapsulateL3(object data, IP destination)
    {
        NetworkLayerHeader header = new() { Source = IP, Destination = destination };
        
        return new Packet(data, header);
    }
}