using KobiLanSimulation.Models;

namespace KobiLanSimulation.Engine
{
    public class SimulationEngine
    {
        public List<Device> Devices { get; set; } = new();
        public AclEngine AclEngine { get; set; } = new();
        public Dictionary<string, string> NatTable { get; set; } = new();

        public bool SendPacket(Packet packet, bool silent = false)
        {
            if (!silent)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n[OSI Layer 1-2] Paket oluşturuldu. Kaynak MAC: {packet.SourceMac}, Hedef MAC arayışı (ARP)...");
            }

            var srcDevice = Devices.FirstOrDefault(d => d.IpAddress == packet.SourceIp);
            var dstDevice = Devices.FirstOrDefault(d => d.IpAddress == packet.DestinationIp);

            // Internet routing
            bool isInternet = !packet.DestinationIp.StartsWith("10.10.");

            if (srcDevice != null && !silent)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[OSI Layer 3] {srcDevice.Name} paket gönderiyor. Kaynak: {packet.SourceIp}, Hedef: {packet.DestinationIp}");
                Console.WriteLine($"[OSI Layer 4] Port bilgisi: Kaynak {packet.SourcePort}, Hedef {packet.DestinationPort}, Protokol: {packet.Protocol}");
            }

            int aclToApply = 0;
            if (srcDevice?.Vlan == 20) aclToApply = 140;
            else if (srcDevice?.Vlan == 30) aclToApply = 130;
            else if (srcDevice?.Vlan == 40) aclToApply = 120;

            if (!silent)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[Switch0-L3-Core] VLAN {srcDevice?.Vlan ?? 0} etiketi ile paket alındı.");
            }

            if (aclToApply > 0)
            {
                if (!silent)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"[ACL Değerlendirmesi] Switch0-L3-Core üzerinde ACL {aclToApply} kuralları kontrol ediliyor...");
                }

                var (isPermitted, matchedRule) = AclEngine.Evaluate(packet, aclToApply);

                if (!silent)
                {
                    if (matchedRule != null)
                    {
                        Console.WriteLine($"-> Kural Eşleşti: {(matchedRule.Action == AclAction.Permit ? "PERMIT" : "DENY")} {matchedRule.Protocol} {matchedRule.SourceNetwork} -> {matchedRule.DestinationNetwork} {(matchedRule.DestinationPort.HasValue ? "eq " + matchedRule.DestinationPort : "")}");
                    }
                    else
                    {
                        Console.WriteLine("-> Hiçbir kural eşleşmedi. (Implicit Deny)");
                    }
                }

                if (!isPermitted)
                {
                    if (!silent)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("❌ Paket ACL tarafından engellendi. Hedefe ulaşılamadı.");
                        Console.ResetColor();
                    }
                    return false;
                }
                else if (!silent)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✅ Paket ACL kontrolünü geçti.");
                }
            }

            if (isInternet)
            {
                if (!silent)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("[Router0-Edge] NAT işlemi uygulanıyor...");
                }
                string translatedIp = "10.10.100.2"; // WAN IP
                NatTable[$"{packet.SourceIp}:{packet.SourcePort}"] = $"{translatedIp}:{packet.SourcePort}";
                if (!silent)
                {
                    Console.WriteLine($"-> İç IP {packet.SourceIp}:{packet.SourcePort} -> Dış IP {translatedIp}:{packet.SourcePort} olarak çevrildi.");
                    Console.WriteLine("[Router1-ISP] Paket internete başarıyla yönlendirildi.");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✅ İletişim BAŞARILI (İnternet/WAN).");
                    Console.ResetColor();
                }
                return true;
            }

            if (dstDevice != null)
            {
                if (!silent)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"[OSI Layer 2] Hedef MAC adresi bulundu: {dstDevice.MacAddress}");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✅ Paket hedefe ulaştı: {dstDevice.Name} ({dstDevice.IpAddress})");
                    Console.ResetColor();
                }
                return true;
            }
            else
            {
                if (!silent)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Hedef cihaz bulunamadı. (Destination Unreachable)");
                    Console.ResetColor();
                }
                return false;
            }
        }
    }
}
