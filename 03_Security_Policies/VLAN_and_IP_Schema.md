# VLAN ve IP Adresleme Şeması

## Proje: KOBİ Heterojen LAN Tasarımı

---

## 1. Genel IP Planlama Prensipleri

Bu projede **RFC 1918** kapsamında yer alan **A Sınıfı Private IP Blokları**ndan `10.0.0.0/8` aralığı tercih edilmiştir. Sebepleri şunlardır:

- **Ölçeklenebilirlik**: `/24` subnet maskesi ile her VLAN'da 254 kullanılabilir host adresi bulunur.
- **Kurumsal Standart**: `10.x.x.x` blokları, büyük ölçekli kurumsal ağlarda daha yaygın kullanılır.
- **Esneklik**: Gelecekte yeni departmanlar, veri merkezleri veya şubeler eklendiğinde `10.10.x.x` veya `10.20.x.x` gibi bloklar kolayca tahsis edilebilir.

---

## 2. VLAN Tanımları ve Amaçları

| VLAN ID | VLAN Adı | Amaç |
|---------|----------|------|
| 10 | Sunucular | Data Center / Sunucu Farmı (Web, App, DNS, DHCP) |
| 20 | Muhasebe | Finansal verilerin yönetildiği kritik departman |
| 30 | Normal Kullanıcılar | Standart ofis operasyonları ve genel çalışanlar |
| 40 | Misafir | İzole edilmiş, kurumsal kaynaklara erişimi olmayan ziyaretçi ağı |
| 99 | Yönetim | Ağ cihazlarının yönetimi için ayrılmış yönetim VLAN'ı |

---

## 3. IP Adresleme Tablosu

### 3.1 Subnet Dağılımı

| VLAN | Ağ Adresi | Subnet Maskesi | CIDR | Broadcast | Kullanılabilir Host Sayısı |
|------|-----------|----------------|------|-----------|----------------------------|
| 10 | 10.10.10.0 | 255.255.255.0 | /24 | 10.10.10.255 | 254 |
| 20 | 10.10.20.0 | 255.255.255.0 | /24 | 10.10.20.255 | 254 |
| 30 | 10.10.30.0 | 255.255.255.0 | /24 | 10.10.30.255 | 254 |
| 40 | 10.10.40.0 | 255.255.255.0 | /24 | 10.10.40.255 | 254 |
| 99 | 10.10.99.0 | 255.255.255.0 | /24 | 10.10.99.255 | 254 |
| WAN | 10.10.100.0 | 255.255.255.252 | /30 | 10.10.100.3 | 2 |

### 3.2 Gateway (SVI - Switch Virtual Interface) Adresleri

| VLAN | Gateway IP | Cihaz | Açıklama |
|------|------------|-------|----------|
| 10 | 10.10.10.1 | Switch0 (L3) | Sunucuların Varsayılan Ağ Geçidi |
| 20 | 10.10.20.1 | Switch0 (L3) | Muhasebenin Varsayılan Ağ Geçidi |
| 30 | 10.10.30.1 | Switch0 (L3) | Normal Kullanıcıların Varsayılan Ağ Geçidi |
| 40 | 10.10.40.1 | Switch0 (L3) | Misafirlerin Varsayılan Ağ Geçidi |
| 99 | 10.10.99.1 | Switch0 (L3) | Yönetim Ağ Geçidi |
| WAN | 10.10.100.1 | Router0 | Router0 Edge WAN IP |
| WAN | 10.10.100.2 | Switch0 | Switch0 L3 Core WAN IP |

### 3.3 Sunucu IP Dağılımı (VLAN 10)

| Cihaz | IP Adresi | Rol | Servisler |
|-------|-----------|-----|-----------|
| Server0 | 10.10.10.10 | Web Sunucusu | HTTP (80), HTTPS (443) |
| Server1 | 10.10.10.20 | Application Sunucusu | TCP/8080 |
| Server2 | 10.10.10.30 | DNS Sunucusu | DNS (53) |
| Server3 | 10.10.10.40 | DHCP Sunucusu | DHCP (67/68) |

### 3.4 DHCP Havuzları (Otomatik IP Dağıtımı)

| Havuz Adı | VLAN | Başlangıç IP | Bitiş IP | Gateway | DNS |
|-----------|------|--------------|----------|---------|-----|
| Muhasebe_Pool | 20 | 10.10.20.10 | 10.10.20.59 | 10.10.20.1 | 10.10.10.30 |
| Normal_Pool | 30 | 10.10.30.10 | 10.10.30.109 | 10.10.30.1 | 10.10.10.30 |
| Misafir_Pool | 40 | 10.10.40.10 | 10.10.40.29 | 10.10.40.1 | 10.10.10.30 |

### 3.5 Kullanıcı PC IP Dağılımı

| Departman | VLAN | PC Sayısı | IP Aralığı (Öneri) |
|-----------|------|-----------|---------------------|
| Muhasebe | 20 | 4 | 10.10.20.10 - 10.10.20.13 (DHCP) veya Statik |
| Normal Kullanıcılar | 30 | 14 | 10.10.30.10 - 10.10.30.23 (DHCP) |
| Misafir | 40 | 2 | 10.10.40.10 - 10.10.40.11 (DHCP) |

---

## 4. Subnetting Hesaplamaları (Örnek: VLAN 10)

**Network Adresi**: `10.10.10.0`  
**Subnet Maskesi**: `255.255.255.0` (`/24`)  
**Broadcast Adresi**: `10.10.10.255`

**Host Bit Sayısı**: 8 (son oktet)  
**Toplam Host Sayısı**: 2^8 = 256  
**Kullanılabilir Host Sayısı**: 256 - 2 = 254

**Adres Dağılımı:**
- `10.10.10.0`: Network adresi (kullanılamaz)
- `10.10.10.1`: Gateway (SVI)
- `10.10.10.2 - 10.10.10.254`: Kullanılabilir host adresleri
- `10.10.10.255`: Broadcast adresi (kullanılamaz)

Tüm VLAN'lar `/24` olarak planlanmıştır çünkü her departmanda 254'ten fazla cihaz olması beklenmemektedir. Bu, adres israfını minimize ederken gelecekteki büyümeye de olanak tanır.

---

## 5. WAN Bağlantısı (/30 Subnet)

**Network Adresi**: `10.10.100.0`  
**Subnet Maskesi**: `255.255.255.252` (`/30`)  
**Broadcast Adresi**: `10.10.100.3`

| Cihaz | IP | Açıklama |
|-------|-----|----------|
| Router0 (G0/0) | 10.10.100.1 | Edge Router WAN tarafı |
| Switch0 (G1/0/1) | 10.10.100.2 | L3 Core WAN tarafı |

`/30` seçilmesinin nedeni: Router ve L3 Switch arasında sadece 2 cihaz bulunmaktadır. `/30` ile tam olarak 2 kullanılabilir adres elde edilir (`2^2 - 2 = 2`). Bu, IP adresi tasarrufu sağlar.

---

## 6. ISP / Internet Simülasyonu

| Cihaz | Interface | IP | Açıklama |
|-------|-----------|-----|----------|
| Router0 (Edge) | G0/1 | 203.0.113.1/30 | Edge Router Public-facing IP |
| Router1 (ISP) | G0/0 | 203.0.113.2/30 | ISP Router (2. Router) |
| Router1 (ISP) | G0/1 | 198.51.100.1/30 | ISP Internet/WAN tarafı |

**Not**: `203.0.113.0/24` bloğu RFC 5737 ile "TEST-NET-3" olarak ayrılmıştır. `198.51.100.0/24` bloğu ise RFC 5737 "TEST-NET-2" olarak ayrılmıştır. Bu bloklar gerçek internette kullanılmaz ve simülasyon ortamında güvenle kullanılabilir.

---

## 7. Özet Şema

```
                    +------------------+
                    |   ISP/Internet   |
                    |  203.0.113.2/30  |
                    +--------+---------+
                             |
                             | G0/1
                    +--------+---------+
                    |   Router0-Edge   |
                    |  203.0.113.1/30  |
                    |   (NAT/PAT)      |
                    +--------+---------+
                             | G0/0
                             | 10.10.100.1/30
                    +--------+---------+
                    |  Switch0-L3-Core |
                    |  10.10.100.2/30  |
                    +--------+---------+
                             |
        +--------------------+--------------------+
        | Trunk (VLAN 10,20,30,99)            | Trunk (VLAN 10,40)
        |                                    |
+-------+---------+                   +-------+---------+
| Switch1-Access  |                   | Switch2-Access  |
| (Muhasebe +     |                   | (Sunucu +       |
|  Normal Users)  |                   |  Misafir)       |
+-----------------+                   +-----------------+

VLAN 10: 10.10.10.0/24  (Sunucular)
VLAN 20: 10.10.20.0/24  (Muhasebe)
VLAN 30: 10.10.30.0/24  (Normal Kullanıcılar)
VLAN 40: 10.10.40.0/24  (Misafir)
VLAN 99: 10.10.99.0/24  (Yönetim)
WAN    : 10.10.100.0/30 (Router-Switch0)
```

---

## 8. Gelecek Genişleme Planı

Mevcut `10.10.x.x/16` bloğu, aşağıdaki genişlemelere olanak tanır:

- **Yeni Şube**: `10.20.x.x/16` bloğu tahsis edilebilir.
- **Yeni Departman**: `10.10.50.0/24`, `10.10.60.0/24` gibi yeni VLAN'lar eklenebilir.
- **VoIP**: `10.10.200.0/24` gibi ayrılmış bir VLAN ile ses trafiği izole edilebilir.
- **IoT / Akıllı Cihazlar**: `10.10.210.0/24` ile IoT cihazları izole edilebilir.

Bu yapı, **hiyerarşik IP planlama** prensibine uygundur ve OSI L3 katmanında yönlendirme performansını optimize eder.
