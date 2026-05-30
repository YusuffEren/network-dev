using KobiLanSimulation.Engine;
using KobiLanSimulation.Models;

namespace KobiLanSimulation
{
    class Program
    {
        static SimulationEngine engine = NetworkBuilder.Build();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            DrawBanner();
            
            bool running = true;
            while (running)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\n╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║            KOBİ LAN SİMÜLASYON MENÜSÜ                ║");
                Console.WriteLine("╠══════════════════════════════════════════════════════╣");
                Console.WriteLine("║ [1] Ağ Topolojisini Görüntüle                        ║");
                Console.WriteLine("║ [2] Cihaz Listesi ve IP Tablosu                      ║");
                Console.WriteLine("║ [3] Ping Simülasyonu                                 ║");
                Console.WriteLine("║ [4] Paket Yönlendirme Analizi                        ║");
                Console.WriteLine("║ [5] ACL Test Senaryoları (Otomatik)                  ║");
                Console.WriteLine("║ [6] VLAN Bilgileri                                   ║");
                Console.WriteLine("║ [7] NAT Tablosu Görüntüle                            ║");
                Console.WriteLine("║ [8] DHCP Simülasyonu                                 ║");
                Console.WriteLine("║ [9] DNS Çözümleme Simülasyonu                        ║");
                Console.WriteLine("║ [10] Güvenlik Politikaları Özeti                     ║");
                Console.WriteLine("║ [0] Çıkış                                            ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.Write("Seçiminiz: ");
                
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1": ShowTopology(); break;
                    case "2": ShowDeviceList(); break;
                    case "3": SimulatePing(); break;
                    case "4": SimulatePacketRouting(); break;
                    case "5": RunAclTests(); break;
                    case "6": ShowVlanInfo(); break;
                    case "7": ShowNatTable(); break;
                    case "8": SimulateDhcp(); break;
                    case "9": SimulateDns(); break;
                    case "10": ShowSecurityPolicies(); break;
                    case "0": running = false; break;
                    default: 
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Geçersiz seçim!"); 
                        break;
                }
            }
        }

        static void DrawBanner()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
    __  __  ____  ____  __     __       ___    _   __ 
   / / / / / __ \/ __ )/ /    / /      /   |  / | / / 
  / /_/ / / / / / __  / /    / /      / /| | /  |/ /  
 / __  / / /_/ / /_/ / /    / /___   / ___ |/ /|  /   
/_/ /_/  \____/_____/_/    /_____/  /_/  |_/_/ |_/    
            Ağ Simülasyonu - .NET 8 Edition
");
            Console.ResetColor();
        }

        static void ShowTopology()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[ AĞ TOPOLOJİSİ ]");
            Console.WriteLine(@"
                  ( İnternet / WAN )
                          |
                   [ Router1-ISP ] 8.8.8.8
                          | 10.10.100.1
                          | 10.10.100.2 (NAT)
                   [ Router0-Edge ]
                          |
                   [ Switch0-L3 ] 10.10.99.10
                  /       |      \
                 /        |       \
     VLAN 10    /         |        \
    [Sunucular]           |         |
    - Web                 |         |
    - App                 |         |
    - DNS                 |         |
    - DHCP          [ Switch1 ]  [ Switch2 ]
                    VLAN 20/30   VLAN 10/40
                   /         \            \
                  /           \            \
            VLAN 20         VLAN 30       VLAN 40
          (Muhasebe)        (Normal)      (Misafir)
           4 Adet           14 Adet       2 Adet
            ");
            Console.ResetColor();
        }

        static void ShowDeviceList()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n┌────────────────────────┬────────────────┬───────────────────┬──────┐");
            Console.WriteLine("│ Cihaz Adı              │ IP Adresi      │ MAC Adresi        │ VLAN │");
            Console.WriteLine("├────────────────────────┼────────────────┼───────────────────┼──────┤");
            
            foreach (var d in engine.Devices)
            {
                Console.WriteLine($"│ {d.Name,-22} │ {d.IpAddress,-14} │ {d.MacAddress,-17} │ {d.Vlan?.ToString() ?? "-",-4} │");
            }
            
            Console.WriteLine("└────────────────────────┴────────────────┴───────────────────┴──────┘");
            Console.ResetColor();
        }

        static void SimulatePing()
        {
            Console.Write("Kaynak IP: ");
            string srcIp = Console.ReadLine() ?? "";
            Console.Write("Hedef IP: ");
            string dstIp = Console.ReadLine() ?? "";

            var packet = new Packet 
            { 
                SourceIp = srcIp, 
                DestinationIp = dstIp, 
                Protocol = Protocol.ICMP,
                SourceMac = "00:AA:BB:CC:DD:EE",
                DestinationMac = "FF:FF:FF:FF:FF:FF"
            };

            Console.WriteLine("\n>>> Ping başlatılıyor...");
            engine.SendPacket(packet);
        }

        static void SimulatePacketRouting()
        {
            Console.Write("Kaynak IP: ");
            string srcIp = Console.ReadLine() ?? "";
            Console.Write("Hedef IP: ");
            string dstIp = Console.ReadLine() ?? "";
            Console.Write("Hedef Port (örn 80): ");
            if (!int.TryParse(Console.ReadLine(), out int dstPort)) dstPort = 80;
            
            Console.Write("Protokol (TCP/UDP/ICMP/IP): ");
            if (!Enum.TryParse<Protocol>(Console.ReadLine(), true, out Protocol proto)) proto = Protocol.TCP;

            var srcDevice = engine.Devices.FirstOrDefault(d => d.IpAddress == srcIp);

            var packet = new Packet 
            { 
                SourceIp = srcIp, 
                DestinationIp = dstIp, 
                SourcePort = 12345,
                DestinationPort = dstPort,
                Protocol = proto,
                VlanTag = srcDevice?.Vlan,
                SourceMac = srcDevice?.MacAddress ?? "00:AA:BB:CC:DD:EE"
            };

            Console.WriteLine("\n>>> Detaylı Yönlendirme Analizi Başlatılıyor...");
            engine.SendPacket(packet);
        }

        static void RunAclTests()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n[ ACL Test Senaryoları Başlatılıyor ]\n");

            var tests = new List<(string Name, Packet Packet, bool ExpectedResult)>
            {
                // Misafir VLAN 40 Tests (ACL 120)
                ("Misafir -> DNS", new Packet { SourceIp="10.10.40.11", DestinationIp="10.10.10.30", DestinationPort=53, Protocol=Protocol.UDP }, true),
                ("Misafir -> Sunucu (Yasak)", new Packet { SourceIp="10.10.40.11", DestinationIp="10.10.10.10", DestinationPort=80, Protocol=Protocol.TCP }, false),
                ("Misafir -> Muhasebe (Yasak)", new Packet { SourceIp="10.10.40.11", DestinationIp="10.10.20.11", Protocol=Protocol.ICMP }, false),
                ("Misafir -> İnternet", new Packet { SourceIp="10.10.40.11", DestinationIp="8.8.8.8", DestinationPort=443, Protocol=Protocol.TCP }, true),
                
                // Normal VLAN 30 Tests (ACL 130)
                ("Normal -> Web (HTTP)", new Packet { SourceIp="10.10.30.11", DestinationIp="10.10.10.10", DestinationPort=80, Protocol=Protocol.TCP }, true),
                ("Normal -> Muhasebe (Yasak)", new Packet { SourceIp="10.10.30.11", DestinationIp="10.10.20.11", Protocol=Protocol.ICMP }, false),
                ("Normal -> Yönetim (Yasak)", new Packet { SourceIp="10.10.30.11", DestinationIp="10.10.99.10", Protocol=Protocol.ICMP }, false),
                
                // Muhasebe VLAN 20 Tests (ACL 140)
                ("Muhasebe -> App Sunucusu", new Packet { SourceIp="10.10.20.11", DestinationIp="10.10.10.20", DestinationPort=8080, Protocol=Protocol.TCP }, true),
                ("Muhasebe -> Normal (Yasak)", new Packet { SourceIp="10.10.20.11", DestinationIp="10.10.30.11", Protocol=Protocol.ICMP }, false)
            };

            Console.WriteLine("┌──────────────────────────────┬──────────┬──────────┬────────┐");
            Console.WriteLine("│ Test Senaryosu               │ Beklenen │ Sonuç    │ Durum  │");
            Console.WriteLine("├──────────────────────────────┼──────────┼──────────┼────────┤");

            foreach (var test in tests)
            {
                var srcDevice = engine.Devices.FirstOrDefault(d => d.IpAddress == test.Packet.SourceIp);
                test.Packet.VlanTag = srcDevice?.Vlan;
                
                bool result = engine.SendPacket(test.Packet, silent: true);
                string expectedStr = test.ExpectedResult ? "Permit" : "Deny";
                string resultStr = result ? "Permit" : "Deny";
                bool isSuccess = result == test.ExpectedResult;

                Console.Write($"│ {test.Name,-28} │ {expectedStr,-8} │ ");
                
                Console.ForegroundColor = result ? ConsoleColor.Green : ConsoleColor.Red;
                Console.Write($"{resultStr,-8}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(" │ ");

                Console.ForegroundColor = isSuccess ? ConsoleColor.Green : ConsoleColor.Red;
                Console.Write($"{(isSuccess ? "GEÇTİ " : "KALDI "),-6}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" │");
            }
            Console.WriteLine("└──────────────────────────────┴──────────┴──────────┴────────┘");
            Console.ResetColor();
        }

        static void ShowVlanInfo()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[ VLAN Bilgileri ]");
            Console.WriteLine("VLAN 10: Sunucular (10.10.10.0/24) - Web, App, DNS, DHCP");
            Console.WriteLine("VLAN 20: Muhasebe (10.10.20.0/24) - Kritik veri erişimi");
            Console.WriteLine("VLAN 30: Normal (10.10.30.0/24) - Standart ofis çalışanları");
            Console.WriteLine("VLAN 40: Misafir (10.10.40.0/24) - Sadece DNS ve İnternet erişimi");
            Console.WriteLine("VLAN 99: Yönetim (10.10.99.0/24) - Ağ cihazları yönetimi");
            Console.ResetColor();
        }

        static void ShowNatTable()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[ NAT Tablosu (Router0-Edge) ]");
            if (engine.NatTable.Count == 0)
            {
                Console.WriteLine("Şu anda aktif NAT çevirisi bulunmamaktadır.");
            }
            else
            {
                Console.WriteLine("┌───────────────────────┬───────────────────────┐");
                Console.WriteLine("│ İç Ağ IP:Port         │ Dış Ağ (WAN) IP:Port  │");
                Console.WriteLine("├───────────────────────┼───────────────────────┤");
                foreach (var entry in engine.NatTable)
                {
                    Console.WriteLine($"│ {entry.Key,-21} │ {entry.Value,-21} │");
                }
                Console.WriteLine("└───────────────────────┴───────────────────────┘");
            }
            Console.ResetColor();
        }

        static void SimulateDhcp()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n[ DHCP DORA Süreci Simülasyonu ]");
            Console.WriteLine("1. [DISCOVER] Yeni cihaz (MAC: AA:BB:CC:DD:EE:FF) Broadcast yapıyor...");
            Console.WriteLine("2. [L3-Core]  IP Helper-Address ile istek 10.10.10.40'a yönlendiriliyor.");
            Console.WriteLine("3. [OFFER]    DHCP Sunucusu (10.10.10.40) boş IP teklif ediyor (10.10.30.55).");
            Console.WriteLine("4. [REQUEST]  Cihaz IP teklifini kabul ettiğini bildiriyor.");
            Console.WriteLine("5. [ACK]      DHCP Sunucusu onayı gönderiyor.");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✅ Cihaz IP Adresi aldı: 10.10.30.55/24 (VLAN 30)");
            Console.ResetColor();
        }

        static void SimulateDns()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n[ DNS Çözümleme Simülasyonu ]");
            Console.WriteLine("Sorgu: web.kobi.local");
            Console.WriteLine("İstemci: Normal PC1 (10.10.30.11)");
            
            var packet = new Packet 
            { 
                SourceIp = "10.10.30.11", 
                DestinationIp = "10.10.10.30", 
                DestinationPort = 53,
                Protocol = Protocol.UDP,
                VlanTag = 30
            };
            
            bool result = engine.SendPacket(packet, silent: true);
            
            if (result)
            {
                Console.WriteLine("-> DNS Sunucusuna (10.10.10.30) başarıyla ulaşıldı.");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✅ Yanıt: web.kobi.local A Kaydı -> 10.10.10.10");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ DNS Sunucusuna ulaşılamadı. (ACL tarafından engellenmiş olabilir)");
            }
            Console.ResetColor();
        }

        static void ShowSecurityPolicies()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[ Güvenlik Politikaları (ACL) Özeti ]");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("1. Misafir Ağı (VLAN 40) İzolasyonu:");
            Console.WriteLine("   - Sadece DNS (UDP 53) ve internet erişimine izin verilir.");
            Console.WriteLine("   - Şirket içi sunuculara (VLAN 10) erişim YASAKTIR.");
            Console.WriteLine("   - Diğer VLAN'lara (Muhasebe, Normal, Yönetim) erişim YASAKTIR.\n");

            Console.WriteLine("2. Normal Ağ (VLAN 30) Politikası:");
            Console.WriteLine("   - Web sunucusuna (HTTP/HTTPS) ve App sunucusuna (TCP 8080) erişim AÇIK.");
            Console.WriteLine("   - DNS ve DHCP servislerine erişim AÇIK.");
            Console.WriteLine("   - Muhasebe (VLAN 20) ve Yönetim (VLAN 99) ağlarına erişim YASAKTIR.\n");

            Console.WriteLine("3. Muhasebe Ağı (VLAN 20) Politikası:");
            Console.WriteLine("   - Sunucu servislerine tam erişim.");
            Console.WriteLine("   - Normal ve Misafir ağlarından tamamen izoledir (İki yönlü yasak).");
            Console.ResetColor();
        }
    }
}
