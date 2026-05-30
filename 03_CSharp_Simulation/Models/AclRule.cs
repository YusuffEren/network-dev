using System.Net;

namespace KobiLanSimulation.Models
{
    public class AclRule
    {
        public int ListNumber { get; set; }
        public AclAction Action { get; set; }
        public Protocol Protocol { get; set; }
        public string SourceNetwork { get; set; } = string.Empty; 
        public string DestinationNetwork { get; set; } = string.Empty;
        public int? DestinationPort { get; set; }

        public bool Matches(Packet packet)
        {
            if (Protocol != Protocol.IP && packet.Protocol != Protocol)
            {
                if (!(Protocol == Protocol.IP)) 
                    return false;
            }

            if (!IsIpInNetwork(packet.SourceIp, SourceNetwork))
                return false;

            if (!IsIpInNetwork(packet.DestinationIp, DestinationNetwork))
                return false;

            if (DestinationPort.HasValue && packet.DestinationPort != DestinationPort.Value)
                return false;

            return true;
        }

        private bool IsIpInNetwork(string ip, string network)
        {
            if (network.Equals("any", StringComparison.OrdinalIgnoreCase))
                return true;

            try
            {
                var parts = network.Split('/');
                if (parts.Length == 2)
                {
                    string networkIp = parts[0];
                    int prefixLength = int.Parse(parts[1]);

                    var ipBytes = IPAddress.Parse(ip).GetAddressBytes();
                    var networkBytes = IPAddress.Parse(networkIp).GetAddressBytes();

                    int fullBytes = prefixLength / 8;
                    int remainingBits = prefixLength % 8;

                    for (int i = 0; i < fullBytes; i++)
                    {
                        if (ipBytes[i] != networkBytes[i]) return false;
                    }

                    if (remainingBits > 0)
                    {
                        int mask = (0xFF << (8 - remainingBits)) & 0xFF;
                        if ((ipBytes[fullBytes] & mask) != (networkBytes[fullBytes] & mask)) return false;
                    }

                    return true;
                }
                else
                {
                    return ip == network;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
