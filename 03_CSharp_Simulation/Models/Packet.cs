namespace KobiLanSimulation.Models
{
    public class Packet
    {
        public string SourceMac { get; set; } = string.Empty;
        public string DestinationMac { get; set; } = string.Empty;
        public string SourceIp { get; set; } = string.Empty;
        public string DestinationIp { get; set; } = string.Empty;
        public int SourcePort { get; set; }
        public int DestinationPort { get; set; }
        public Protocol Protocol { get; set; }
        public int? VlanTag { get; set; }
        public string Data { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"[{Protocol}] {SourceIp}:{SourcePort} -> {DestinationIp}:{DestinationPort} (VLAN: {VlanTag?.ToString() ?? "None"})";
        }
    }
}
