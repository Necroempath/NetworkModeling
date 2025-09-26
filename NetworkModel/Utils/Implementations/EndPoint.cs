using NetworkModel.Models.Abstractions;

namespace NetworkModel.Utils;

public class EndPoint
{
    private EndPoint _peer;
    private INode? _node = null;

    public EndPoint(EndPoint _endPoint)
    {
        _peer = _endPoint;
        _endPoint._peer = this;
    }

    public void Attach(INode node)
    {
        _node = node;
    }

    public void Detach()
    {
        _node = null;
    }

    public void Send()
    {
        var frame = _node.Send();
        _peer._node?.Receive(frame);
    }
}