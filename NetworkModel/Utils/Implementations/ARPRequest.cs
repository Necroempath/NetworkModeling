using NetworkModel.Models.Enums;
using NetworkModel.Utils.Abstractions;

namespace NetworkModel.Utils;

public record ARPRequest : IEthernetPayload
{
    public EtherType Type => EtherType.ARP;
    
    public required IP SenderIP { get; init; }
    public required MAC SenderMAC { get; init; }
    public required IP TargetIP { get; init; }
    public MAC TargetMAC => MAC.Broadcast;
}