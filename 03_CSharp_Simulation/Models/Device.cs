namespace KobiLanSimulation.Models
{
    public class Device
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // PC, Switch, Router, Server
        public string IpAddress { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public int? Vlan { get; set; }

        public Device(string name, string type, string ip, string mac, int? vlan = null)
        {
            Name = name;
            Type = type;
            IpAddress = ip;
            MacAddress = mac;
            Vlan = vlan;
        }
    }
}
