namespace NetworkModel.Utils;

public struct DataLinkLayerHeader
{
    public required MAC Source { get; init; }
    public required MAC Destination { get; init; }
}