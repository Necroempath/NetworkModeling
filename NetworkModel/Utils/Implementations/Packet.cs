using NetworkModel.Models.Enums;
using NetworkModel.Utils.Abstractions;

namespace NetworkModel.Utils;

public record Packet : IEthernetPayload
{
    private readonly object _data;
    public EtherType Type => EtherType.IPv4;

    public NetworkLayerHeader Header { get; }

    public Packet(object data, NetworkLayerHeader header)
    {
        _data = data;
        Header = header;
    }
}