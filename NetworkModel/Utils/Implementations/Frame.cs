using NetworkModel.Utils.Abstractions;

namespace NetworkModel.Utils;

public record Frame
{
    public IEthernetPayload Payload { get; }

    public DataLinkLayerHeader Header { get; }

    public Frame(IEthernetPayload payload, DataLinkLayerHeader header)
    {
        Payload = payload;
        Header = header;
    }
}