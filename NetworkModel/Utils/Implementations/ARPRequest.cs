using NetworkModel.Utils.Abstractions;

namespace NetworkModel.Utils;

public record ARPRequest : IEthernetPayload
{
    public required IP SenderIP { get; init; }
    public required MAC SenderMAC { get; init; }
    public required IP TargetIP { get; init; }
    public MAC TargetMAC { get; } = MAC.Broadcast;
}