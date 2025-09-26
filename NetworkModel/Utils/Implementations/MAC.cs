namespace NetworkModel.Utils;

public record MAC(string Value)
{
    public readonly static MAC Broadcast = new MAC("FF:FF:FF:FF:FF:FF");
}