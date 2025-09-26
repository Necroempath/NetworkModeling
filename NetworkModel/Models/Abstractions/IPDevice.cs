using NetworkModel.Utils;

namespace NetworkModel.Models.Abstractions;

public abstract class IPDevice
{
    protected IP IP { get; set; }
    protected MAC MAC { get; }
    
    protected Frame EncapsulateL2(Packet packet, MAC destinations) 
    {
        DataLinkLayerHeader header = new() { Source = MAC, Destination = destinations };
        
        return new Frame(packet, header);
    }

    protected Frame EncapsulateL2(ARPRequest arp)
    {
        DataLinkLayerHeader header = new() { Source = MAC, Destination = arp.TargetMAC };

        return new(arp, header);
    }
}