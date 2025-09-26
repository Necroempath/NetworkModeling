using NetworkModel.Utils;

namespace NetworkModel.Models;

public class Switch
{
    private readonly Dictionary<int, bool> _isPortsUp;
    private readonly MAC?[] _switchTable;

    #region SwitchTableAccessing
        public void Attach(int portNumber, MAC mac)
        {
            _isPortsUp[portNumber] = true;
            _switchTable[portNumber] = mac;
        }

        public void Detach(int portNumber)
        {
            _isPortsUp[portNumber] = false;
            _switchTable[portNumber] = null;
        }

        public bool TryGetMAC(int portNumber, out MAC? mac)
        {
            bool isAttached = _isPortsUp[portNumber];
            mac = null;
            
            if (isAttached)
            {
                mac = _switchTable[portNumber];
            }

            return isAttached;
        }
    #endregion
    

    public Switch(int portsCount)
    {
        _isPortsUp = new(portsCount);
        _switchTable = new MAC[portsCount];
    }

    public void ProcessFrame(int portNumber, Frame frame)
    {
        Learn(portNumber, frame.Header.Source);

        if (frame.Header.Destination == MAC.Broadcast)
        {
            Flood(portNumber, frame);
        }
        else
        {
            Forward(portNumber, frame);
        }
    }
    
    public void Learn(int portNumber, MAC mac)
    {
        Attach(portNumber, mac);
    }

    public void Flood(int portNumber, Frame frame)
    {
        for (int i = 0; i < _switchTable.Length; i++)
        {
            if (!_isPortsUp[portNumber])
            {
                //Send(_switchTable[i], frame)
            }
        }
    }

    public void Forward(int portNumber, Frame frame)
    {
        //Send(_switchTable[portNumber], frame)
    }
}