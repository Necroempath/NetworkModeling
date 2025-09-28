using NetworkModel.Utils;
using NetworkModel.Utils.Abstractions;

namespace NetworkModel.Models.Abstractions;

public abstract class IPDevice
{
    protected IP IP { get; set; }
    protected MAC MAC { get; init; }
    
    protected Frame EncapsulateL2(IEthernetPayload payload, MAC destination) 
    {
        DataLinkLayerHeader header = new() { Source = MAC, Destination = destination };
        
        return new Frame(payload, header);
    }

    protected ARPRequest CreateARP(IP destination)
    {
        return new ARPRequest { SenderIP = IP, SenderMAC = MAC, TargetIP = destination };
    }
}