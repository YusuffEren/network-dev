# PACKET TRACER YAPIM KILAVUZU

## Proje: KOBİ Heterojen LAN Tasarımı

---

## 1. Gerekli Cihazlar ve Yerleşim Planı

### 1.1 Cihaz Listesi

| Cihaz | Packet Tracer Adı | Model | Miktar | Konum (Öneri) |
|-------|-------------------|-------|--------|---------------|
| Router | Router-PT | 2911 | 2 | Üst orta (Internet'e yakın) |
| Layer 3 Switch | 3650-24PS | 3650-24PS | 1 | Merkez |
| Access Switch | 2960-24TT | 2960-24TT | 2 | Sol ve Sağ |
| Sunucu | Server-PT | Server-PT | 4 | Alt orta (Data Center) |
| PC | PC-PT | PC-PT | 20 | Dağılmış |

### 1.2 Ekran Yerleşimi Önerisi

```
 +------------------+
|   [Internet]     |
|  198.51.100.2    |
+--------+---------+
         |
+--------+---------+
|  [Router1-ISP]   |  <-- ISP Router (2. Router)
|  198.51.100.1    |
+--------+---------+
         | G0/0
         | 203.0.113.2
+--------+---------+
|   [Router0]      |  <-- Edge Router
|   203.0.113.1    |
+--------+---------+
         |
+--------+---------+
|  [Switch0 L3]    |  <-- Merkez
|   10.10.100.2    |
+--------+---------+
    |          |
+---+----+  +----+---+
|Switch1 |  |Switch2 |  <-- Sol ve Sağ
|Access  |  |Access  |
+--------+  +--------+
|        |  |        |
| PC'ler |  | Sunucu |  <-- Alt
|        |  | + Mis  |
+--------+  +--------+
```

---

## 2. Adım Adım Topoloji Oluşturma

### Adım 1: Cihazları Ekleme

1. **Router0:** Network Devices -> Routers -> 2911 -> Sürükle-bırak
2. **Router1 (ISP):** Network Devices -> Routers -> 2911 -> Sürükle-bırak
2. **Switch0:** Network Devices -> Switches -> 3650-24PS -> Sürükle-bırak
3. **Switch1:** Network Devices -> Switches -> 2960-24TT -> Sürükle-bırak
4. **Switch2:** Network Devices -> Switches -> 2960-24TT -> Sürükle-bırak
5. **Server'lar:** End Devices -> Servers -> Server-PT -> 4 adet ekle
6. **PC'ler:** End Devices -> PCs -> PC-PT -> 20 adet ekle

**İsimlendirme (ÖNEMLİ!):**
Her cihaza çift tıklayın ve "Config" sekmesinden "Display Name" alanını düzenleyin:
- Router -> `Router0-Edge`
- Switch0 -> `Switch0-L3-Core`
- Switch1 -> `Switch1-Access`
- Switch2 -> `Switch2-Access`
- Server0 -> `Web-Server`
- Server1 -> `App-Server`
- Server2 -> `DNS-Server`
- Server3 -> `DHCP-Server`
- Router1 -> `Router1-ISP`

### Adım 2: Bağlantıları Kurma

#### 2.1 Router0 -> Switch0
- **Router0:** GigabitEthernet0/0
- **Switch0:** GigabitEthernet1/0/1
- **Kablo:** Copper Cross-Over veya Copper Straight-Through (Packet Tracer otomatik uyum sağlar)

#### 2.2 Router0 -> Router1 (ISP/Internet)
- **Router0:** GigabitEthernet0/1
- **Router1 (ISP):** GigabitEthernet0/0
- **Kablo:** Copper Cross-Over
- **Not:** Router1, Internet Service Provider (ISP) cihazı olarak yapılandırılır. Bu, 2 router isteğini karşılar.

#### 2.3 Switch0 -> Switch1 (Trunk)
- **Switch0:** GigabitEthernet1/0/2
- **Switch1:** FastEthernet0/24
- **Kablo:** Copper Cross-Over

#### 2.4 Switch0 -> Switch2 (Trunk)
- **Switch0:** GigabitEthernet1/0/3
- **Switch2:** FastEthernet0/24
- **Kablo:** Copper Cross-Over

#### 2.5 Switch1 -> PC'ler (Access)
- **Switch1 F0/1 - F0/4:** Muhasebe PC'leri (PC0, PC1, PC2, PC3)
- **Switch1 F0/5 - F0/18:** Normal Kullanıcı PC'leri (PC4 - PC17)
- **Switch1 F0/23:** Yönetim PC (opsiyonel)
- **Kablo:** Copper Straight-Through

#### 2.6 Switch2 -> Sunucular (Access)
- **Switch2 F0/1:** Web Server
- **Switch2 F0/2:** App Server
- **Switch2 F0/3:** DNS Server
- **Switch2 F0/4:** DHCP Server
- **Kablo:** Copper Straight-Through

#### 2.7 Switch2 -> Misafir PC'ler (Access)
- **Switch2 F0/5 - F0/6:** Misafir PC0, Misafir PC1
- **Kablo:** Copper Straight-Through

### Adım 3: IP Adreslerini Atama

#### 3.1 Router0
Cihaza çift tıklayın -> Desktop -> IP Configuration
- **GigabitEthernet0/0:** `10.10.100.1`, Subnet Mask: `255.255.255.252`
- **GigabitEthernet0/1:** `203.0.113.1`, Subnet Mask: `255.255.255.252`

#### 3.2 Switch0 L3
Cihaza çift tıklayın -> Config -> INTERFACE -> Vlan10 (SVI oluştur)
- **Vlan10:** `10.10.10.1`, Subnet Mask: `255.255.255.0`
- **Vlan20:** `10.10.20.1`, Subnet Mask: `255.255.255.0`
- **Vlan30:** `10.10.30.1`, Subnet Mask: `255.255.255.0`
- **Vlan40:** `10.10.40.1`, Subnet Mask: `255.255.255.0`
- **Vlan99:** `10.10.99.1`, Subnet Mask: `255.255.255.0`
- **GigabitEthernet1/0/1:** `10.10.100.2`, Subnet Mask: `255.255.255.252`

**Önemli:** SVI'ler altında `ip helper-address 10.10.10.40` ayarlamayı unutmayın (DHCP Relay için).

**Not:** Packet Tracer'da Layer 3 switch SVI'ler "Config" sekmesinden veya CLI'dan yapılandırılabilir.

#### 3.3 Router1 (ISP)
- **GigabitEthernet0/0:** `203.0.113.2`, Subnet Mask: `255.255.255.252` (Router0'a bakan)
- **GigabitEthernet0/1:** `198.51.100.1`, Subnet Mask: `255.255.255.252` (Internet/WAN tarafı)

#### 3.4 Sunucular
Her sunucuya çift tıklayın -> Desktop -> IP Configuration:

| Sunucu | IP | Subnet Mask | Gateway | DNS |
|--------|-----|-------------|---------|-----|
| Web Server | 10.10.10.10 | 255.255.255.0 | 10.10.10.1 | 10.10.10.30 |
| App Server | 10.10.10.20 | 255.255.255.0 | 10.10.10.1 | 10.10.10.30 |
| DNS Server | 10.10.10.30 | 255.255.255.0 | 10.10.10.1 | 10.10.10.30 |
| DHCP Server | 10.10.10.40 | 255.255.255.0 | 10.10.10.1 | 10.10.10.30 |

### Adım 4: Servisleri Yapılandırma

**UYARI:** Packet Tracer versiyonuna göre interface isimleri değişebilir. 3650 switch'te `GigabitEthernet1/0/1` yerine `GigabitEthernet0/1` yazabilir. Hata alırsanız `show ip interface brief` ile doğru isimleri kontrol edin.

#### 4.1 Web Server (Server0)
Cihaza çift tıklayın -> Services -> HTTP -> On
- **Index.html içeriğini düzenleyin:**
```html
<!DOCTYPE html>
<html lang="tr">
<head><meta charset="UTF-8"><title>KOBİ Intranet Portalı</title>
<style>
body { font-family: Arial; background: #f0f4f8; }
.header { background: #005b96; color: white; padding: 20px; text-align: center; }
.content { padding: 40px; max-width: 800px; margin: auto; }
.box { background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); margin-bottom: 20px; }
h2 { color: #005b96; }
.footer { text-align: center; padding: 20px; color: #666; font-size: 12px; }
</style>
</head>
<body>
    <div class="header">
        <h1>KOBİ Intranet Portalı</h1>
        <p>Kurumsal Yerel Alan Ağına Hoş Geldiniz</p>
    </div>
    <div class="content">
        <div class="box">
            <h2>Ağ Durumu: AKTİF</h2>
            <p>Bu sayfa, <strong>OSI Referans Modeli</strong>'ne dayalı olarak tasarlanmış heterojen KOBİ LAN hiyerarşisinin <strong>Katman 7 (Uygulama Katmanı)</strong> üzerinde çalıştığını doğrulamaktadır.</p>
            <ul>
                <li><strong>VLAN:</strong> 10 (Sunucular)</li>
                <li><strong>IP:</strong> 10.10.10.10</li>
                <li><strong>Servis:</strong> HTTP (Port 80)</li>
                <li><strong>Erişim:</strong> Muhasebe ve Normal Kullanıcılar için ACL ile filtrelenmiştir.</li>
            </ul>
        </div>
        <div class="box">
            <h2>Kurumsal Servisler</h2>
            <p>Web Sunucusu, Application Sunucusu, DNS ve DHCP servisleri merkezi olarak yönetilmektedir.</p>
        </div>
    </div>
    <div class="footer">
        © 2025 KOBİ Yönetimi | Ağ Güvenliği ve Servis Sürekliliği Projesi
    </div>
</body>
</html>
```

#### 4.2 DNS Server (Server2)
Cihaza çift tıklayın -> Services -> DNS -> On
- **Name:** `web.kobi.local` -> Type: `A Record` -> Address: `10.10.10.10` -> Add
- **Name:** `app.kobi.local` -> Type: `A Record` -> Address: `10.10.10.20` -> Add
- **Name:** `dns.kobi.local` -> Type: `A Record` -> Address: `10.10.10.30` -> Add

#### 4.3 DHCP Server (Server3)
Cihaza çift tıklayın -> Services -> DHCP -> On

**Pool 1: Muhasebe**
- Pool Name: `Muhasebe_Pool`
- Default Gateway: `10.10.20.1`
- DNS Server: `10.10.10.30`
- Start IP Address: `10.10.20.10`
- Subnet Mask: `255.255.255.0`
- Maximum Number of Users: `50`
- Click: **Add**

**Pool 2: Normal**
- Pool Name: `Normal_Pool`
- Default Gateway: `10.10.30.1`
- DNS Server: `10.10.10.30`
- Start IP Address: `10.10.30.10`
- Subnet Mask: `255.255.255.0`
- Maximum Number of Users: `100`
- Click: **Add**

**Pool 3: Misafir**
- Pool Name: `Misafir_Pool`
- Default Gateway: `10.10.40.1`
- DNS Server: `10.10.10.30`
- Start IP Address: `10.10.40.10`
- Subnet Mask: `255.255.255.0`
- Maximum Number of Users: `20`
- Click: **Add**

### Adım 5: Switch0 L3 Core CLI Konfigürasyonu

Packet Tracer'da Switch0'a tıklayın -> CLI sekmesi

**Temel Komutlar:**
```
enable
configure terminal
hostname Switch0-L3-Core

vlan 10
 name Sunucular
vlan 20
 name Muhasebe
vlan 30
 name Normal_Kullanicilar
vlan 40
 name Misafir
vlan 99
 name Yonetim

ip routing

interface Vlan10
 ip address 10.10.10.1 255.255.255.0
 no shutdown

interface Vlan20
 ip address 10.10.20.1 255.255.255.0
 ip helper-address 10.10.10.40
 no shutdown

interface Vlan30
 ip address 10.10.30.1 255.255.255.0
 ip helper-address 10.10.10.40
 no shutdown

interface Vlan40
 ip address 10.10.40.1 255.255.255.0
 ip helper-address 10.10.10.40
 no shutdown

interface GigabitEthernet1/0/1
 no switchport
 ip address 10.10.100.2 255.255.255.252
 no shutdown

interface GigabitEthernet1/0/2
 switchport trunk encapsulation dot1q
 switchport mode trunk
 switchport trunk allowed vlan 10,20,30,99
 switchport trunk native vlan 99
 no shutdown

interface GigabitEthernet1/0/3
 switchport trunk encapsulation dot1q
 switchport mode trunk
 switchport trunk allowed vlan 10,40,99
 switchport trunk native vlan 99
 no shutdown

! IP Helper (DHCP Relay)
interface Vlan20
 ip helper-address 10.10.10.40

interface Vlan30
 ip helper-address 10.10.10.40

interface Vlan40
 ip helper-address 10.10.10.40

! Static Route
ip route 0.0.0.0 0.0.0.0 10.10.100.1

end
write memory
```

### Adım 6: Router0 CLI Konfigürasyonu

```
enable
configure terminal
hostname Router0-Edge

interface GigabitEthernet0/0
 ip address 10.10.100.1 255.255.255.252
 no shutdown

interface GigabitEthernet0/1
 ip address 203.0.113.1 255.255.255.252
 no shutdown

ip route 10.10.10.0 255.255.255.0 10.10.100.2
ip route 10.10.20.0 255.255.255.0 10.10.100.2
ip route 10.10.30.0 255.255.255.0 10.10.100.2
ip route 10.10.40.0 255.255.255.0 10.10.100.2
ip route 0.0.0.0 0.0.0.0 203.0.113.2

! NAT
interface GigabitEthernet0/0
 ip nat inside

interface GigabitEthernet0/1
 ip nat outside

access-list 1 permit 10.10.10.0 0.0.0.255
access-list 1 permit 10.10.20.0 0.0.0.255
access-list 1 permit 10.10.30.0 0.0.0.255
access-list 1 permit 10.10.40.0 0.0.0.255

ip nat inside source list 1 interface GigabitEthernet0/1 overload

end
write memory
```

### Adım 7: Access Switch'leri Yapılandırma

**Switch1:**
```
enable
configure terminal
hostname Switch1-Access

vlan 10
 name Sunucular
vlan 20
 name Muhasebe
vlan 30
 name Normal_Kullanicilar
vlan 99
 name Yonetim

interface FastEthernet0/24
 switchport mode trunk
 switchport trunk allowed vlan 10,20,30,99
 switchport trunk native vlan 99
 no shutdown

interface range FastEthernet0/1 - 4
 switchport mode access
 switchport access vlan 20
 no shutdown

interface range FastEthernet0/5 - 18
 switchport mode access
 switchport access vlan 30
 no shutdown

end
write memory
```

**Switch2:**
```
enable
configure terminal
hostname Switch2-Access

vlan 10
 name Sunucular
vlan 40
 name Misafir
vlan 99
 name Yonetim

interface FastEthernet0/24
 switchport mode trunk
 switchport trunk allowed vlan 10,40,99
 switchport trunk native vlan 99
 no shutdown

interface range FastEthernet0/1 - 4
 switchport mode access
 switchport access vlan 10
 no shutdown

interface range FastEthernet0/5 - 6
 switchport mode access
 switchport access vlan 40
 no shutdown

end
write memory
```

### Adım 8: PC'leri Yapılandırma

Her PC'ye çift tıklayın -> Desktop -> IP Configuration
- **Muhasebe PC'leri (PC0-PC3):** DHCP seçin (otomatik IP alacak)
- **Normal PC'leri (PC4-PC17):** DHCP seçin
- **Misafir PC'leri:** DHCP seçin

**Not:** DHCP sunucusu düzgün yapılandırıldıysa, PC'ler otomatik olarak kendi VLAN'larına uygun IP alacaktır.

---

## 3. Test ve Doğrulama

Tüm yapılandırmalar tamamlandıktan sonra:

1. **PC'den Web Sunucusuna:** Web Browser -> `10.10.10.10` -> Portal açılmalı
2. **PC'den Ping Testleri:** Command Prompt -> `ping 10.10.10.10`, `ping 8.8.8.8`
3. **Switch0 CLI:** `show ip route` -> Tüm subnetler görünmeli
4. **Router0 CLI:** `show ip nat translations` -> NAT kayıtları görünmeli

---

## 4. Kaydetme

**File -> Save As:** `KobiLan_L3_Topology.pkt`

> **Önemli:** Topolojide 2 adet router (Router0-Edge ve Router1-ISP) bulunmalıdır. 2 router isteğini karşıladığınızdan emin olun.

Dosyayı `01_Topology/` klasörüne kaydedin.

---

**Hazır! Artık sunum için demo yapabilirsiniz.**
