using NetworkModel.Models.Enums;

namespace NetworkModel.Utils.Abstractions;

public interface IEthernetPayload
{
    public EtherType Type { get; }
}