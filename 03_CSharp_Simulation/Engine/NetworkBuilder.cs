using KobiLanSimulation.Models;

namespace KobiLanSimulation.Engine
{
    public static class NetworkBuilder
    {
        public static SimulationEngine Build()
        {
            var engine = new SimulationEngine();

            // Servers (VLAN 10)
            engine.Devices.Add(new Device("Web Server", "Server", "10.10.10.10", "00:1A:2B:3C:4D:10", 10));
            engine.Devices.Add(new Device("App Server", "Server", "10.10.10.20", "00:1A:2B:3C:4D:20", 10));
            engine.Devices.Add(new Device("DNS Server", "Server", "10.10.10.30", "00:1A:2B:3C:4D:30", 10));
            engine.Devices.Add(new Device("DHCP Server", "Server", "10.10.10.40", "00:1A:2B:3C:4D:40", 10));

            // Muhasebe (VLAN 20)
            for (int i = 1; i <= 4; i++)
                engine.Devices.Add(new Device($"Muhasebe PC{i}", "PC", $"10.10.20.{10+i}", $"00:1A:2B:20:00:{i:00}", 20));

            // Normal (VLAN 30)
            for (int i = 1; i <= 14; i++)
                engine.Devices.Add(new Device($"Normal PC{i}", "PC", $"10.10.30.{10+i}", $"00:1A:2B:30:00:{i:00}", 30));

            // Misafir (VLAN 40)
            for (int i = 1; i <= 2; i++)
                engine.Devices.Add(new Device($"Misafir PC{i}", "PC", $"10.10.40.{10+i}", $"00:1A:2B:40:00:{i:00}", 40));

            // Networking Devices
            engine.Devices.Add(new Device("Router0-Edge", "Router", "10.10.100.2", "00:00:00:00:00:01"));
            engine.Devices.Add(new Device("Router1-ISP", "Router", "8.8.8.8", "00:00:00:00:00:FF"));
            engine.Devices.Add(new Device("Switch0-L3-Core", "Switch", "10.10.99.10", "00:00:00:00:00:02", 99));
            engine.Devices.Add(new Device("Switch1-Access", "Switch", "10.10.99.11", "00:00:00:00:00:03", 99));
            engine.Devices.Add(new Device("Switch2-Access", "Switch", "10.10.99.12", "00:00:00:00:00:04", 99));

            // ACL 120 (Misafir/VLAN40 inbound)
            engine.AclEngine.AddRule(120, AclAction.Permit, Protocol.UDP, "10.10.40.0/24", "10.10.10.30", 53);
            engine.AclEngine.AddRule(120, AclAction.Deny, Protocol.IP, "10.10.40.0/24", "10.10.10.0/24");
            engine.AclEngine.AddRule(120, AclAction.Deny, Protocol.IP, "10.10.40.0/24", "10.10.20.0/24");
            engine.AclEngine.AddRule(120, AclAction.Deny, Protocol.IP, "10.10.40.0/24", "10.10.30.0/24");
            engine.AclEngine.AddRule(120, AclAction.Deny, Protocol.IP, "10.10.40.0/24", "10.10.99.0/24");
            engine.AclEngine.AddRule(120, AclAction.Permit, Protocol.IP, "10.10.40.0/24", "any");

            // ACL 130 (Normal/VLAN30 inbound)
            engine.AclEngine.AddRule(130, AclAction.Permit, Protocol.TCP, "10.10.30.0/24", "10.10.10.10", 80);
            engine.AclEngine.AddRule(130, AclAction.Permit, Protocol.TCP, "10.10.30.0/24", "10.10.10.10", 443);
            engine.AclEngine.AddRule(130, AclAction.Permit, Protocol.UDP, "10.10.30.0/24", "10.10.10.30", 53);
            engine.AclEngine.AddRule(130, AclAction.Permit, Protocol.TCP, "10.10.30.0/24", "10.10.10.30", 53);
            engine.AclEngine.AddRule(130, AclAction.Permit, Protocol.UDP, "10.10.30.0/24", "10.10.10.40", 67);
            engine.AclEngine.AddRule(130, AclAction.Permit, Protocol.TCP, "10.10.30.0/24", "10.10.10.20", 8080);
            engine.AclEngine.AddRule(130, AclAction.Deny, Protocol.IP, "10.10.30.0/24", "10.10.20.0/24");
            engine.AclEngine.AddRule(130, AclAction.Deny, Protocol.IP, "10.10.30.0/24", "10.10.99.0/24");
            engine.AclEngine.AddRule(130, AclAction.Permit, Protocol.IP, "10.10.30.0/24", "any");

            // ACL 140 (Muhasebe/VLAN20 inbound)
            engine.AclEngine.AddRule(140, AclAction.Permit, Protocol.TCP, "10.10.20.0/24", "10.10.10.10", 80);
            engine.AclEngine.AddRule(140, AclAction.Permit, Protocol.TCP, "10.10.20.0/24", "10.10.10.10", 443);
            engine.AclEngine.AddRule(140, AclAction.Permit, Protocol.UDP, "10.10.20.0/24", "10.10.10.30", 53);
            engine.AclEngine.AddRule(140, AclAction.Permit, Protocol.UDP, "10.10.20.0/24", "10.10.10.40", 67);
            engine.AclEngine.AddRule(140, AclAction.Permit, Protocol.TCP, "10.10.20.0/24", "10.10.10.20", 8080);
            engine.AclEngine.AddRule(140, AclAction.Deny, Protocol.IP, "10.10.20.0/24", "10.10.30.0/24");
            engine.AclEngine.AddRule(140, AclAction.Deny, Protocol.IP, "10.10.20.0/24", "10.10.40.0/24");
            engine.AclEngine.AddRule(140, AclAction.Permit, Protocol.IP, "10.10.20.0/24", "any");

            return engine;
        }
    }
}
