using NetworkModel.Utils;

namespace NetworkModel.Models.Abstractions;

public interface INode
{
    public Frame Send();
    public void Receive(Frame frame);
}