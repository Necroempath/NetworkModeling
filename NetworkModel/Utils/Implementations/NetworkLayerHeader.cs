namespace NetworkModel.Utils;

public struct NetworkLayerHeader
{
    public required IP Source { get; init; }
    public required IP Destination { get; init; }
}