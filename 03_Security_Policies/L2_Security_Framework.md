# Katman 2 Güvenlik Çerçevesi (L2 Security Framework)

## Proje: KOBİ Heterojen LAN Tasarımı

---

## 1. Giriş

OSI Referans Modeli'nin **Katman 2 (Veri Bağlantı Katmanı)**'nda uygulanan güvenlik önlemleri, ağın temel taşlarını oluşturur. L3 güvenliği (ACL'ler, routing) kadar görünür olmasa da, L2 saldırıları ağı tamamen devre dışı bırakabilir. Bu dokümanda, switch portlarında ve VLAN altyapısında uygulanan L2 güvenlik mekanizmaları detaylandırılmaktadır.

---

## 2. VLAN Segmantasyonu (Broadcast Domain Kontrolü)

### 2.1 Teorik Temel
VLAN (Virtual Local Area Network), fiziksel olarak aynı switch üzerindeki portları mantıksal olarak farklı ağlara ayırır. Her VLAN ayrı bir **broadcast domain**'dir. Bu, şunları sağlar:

- **Broadcast trafiğinin sınırlanması**: ARP, DHCP Discover gibi broadcast paketleri sadece kendi VLAN'ı içinde yayılır.
- **Güvenlik izolasyonu**: Bir VLAN'daki kullanıcı, doğrudan başka VLAN'daki cihazı göremez (L3 yönlendirme olmadan).
- **Performans**: Gereksiz broadcast trafiği diğer segmentleri etkilemez.

### 2.2 Uygulama
Tüm switch'lerde (`Switch0`, `Switch1`, `Switch2`) aynı VLAN ID'leri (`10`, `20`, `30`, `40`, `99`) tutarlı şekilde tanımlanmıştır. Trunk portlar üzerinden sadece gerekli VLAN'lar taşınır (`switchport trunk allowed vlan ...`).

---

## 3. Port Security (Port Bazlı Güvenlik)

### 3.1 Amaç
Port Security, switch portuna bağlanan cihaz sayısını ve MAC adreslerini kontrol eder. Bu, şu saldırıları önler:

- **MAC Flooding**: Saldırganın binlerce sahte MAC adresi göndererek CAM tablosunu doldurması.
- **Rogue Device**: Yetkisiz bir cihazın ağa bağlanması.
- **MAC Spoofing**: Başka bir cihazın MAC adresini taklit etme.

### 3.2 Yapılandırma Detayları

**Her Access Port'ta Uygulanan Ayarlar:**

```
switchport port-security                    ; Port Security aktif
switchport port-security maximum 1          ; Sadece 1 MAC adresine izin ver
switchport port-security mac-address sticky ; Öğrenilen MAC adresini kalıcı yap
switchport port-security violation shutdown ; İhlal durumunda portu kapat
```

### 3.3 Violation Modları Karşılaştırması

| Mod | Açıklama | Kullanım Senaryosu |
|-----|----------|-------------------|
| **shutdown** | Port kapanır, LED turuncu yanıp söner. Elle açılması gerekir. | En güvenli, yetkisiz erişimi hemen engeller. Bu projede tercih edilen mod. |
| **restrict** | Port açık kalır ama ihlal eden trafik engellenir. Sayıcı artar. | Izleme ve raporlama gerektiğinde. |
| **protect** | Port açık kalır, ihlal eden trafik sessizce engellenir. | Kesinti toleransı gerektiğinde (düşük güvenlik). |

**Proje Seçimi:** `shutdown` modu tercih edilmiştir çünkü KOBİ'de yetkisiz cihaz bağlantısı anında engellenmelidir.

---

## 4. DHCP Snooping (Sahte DHCP Sunucusu Koruması)

### 4.1 Tehdit: Rogue DHCP Sunucusu
Bir saldırgan, ağa sahte bir DHCP sunucusu kurarak IP adresi, gateway ve DNS adreslerini manipüle edebilir. Bu, **Man-in-the-Middle (MitM)** saldırısının ilk adımıdır.

### 4.2 Çalışma Prensibi
DHCP Snooping, switch portlarını iki kategoriye ayırır:

- **Trusted Port**: DHCP sunucusunun bağlı olduğu port. DHCP ACK/offer mesajları buradan gelir.
- **Untrusted Port**: Kullanıcı cihazlarının bağlı olduğu portlar. DHCP sunucu mesajları (ACK, offer, NAK) bu portlardan gelirse **engellenir**.

### 4.3 Yapılandırma

**Switch1 (Access):**
```
ip dhcp snooping
ip dhcp snooping vlan 20,30           ; VLAN 20 ve 30'da aktif

! Trunk portu trusted yap
interface FastEthernet0/24
 ip dhcp snooping trust
```

**Switch2 (Access):**
```
ip dhcp snooping
ip dhcp snooping vlan 10,40           ; VLAN 10 ve 40'da aktif

! Trunk ve Sunucu portlari trusted
interface FastEthernet0/24
 ip dhcp snooping trust

interface range FastEthernet0/1 - 4     ; Sunucu portlari (DHCP sunucusu burada)
 ip dhcp snooping trust
```

### 4.4 DHCP Binding Table
DHCP Snooping, hangi MAC adresine hangi IP adresinin verildiğini kaydeder (`show ip dhcp snooping binding`). Bu kayıt, DAI (Dynamic ARP Inspection) için de kullanılır.

---

## 5. Dynamic ARP Inspection (DAI - ARP Zehirlenmesi Koruması)

### 5.1 Tehdit: ARP Spoofing/Poisoning
ARP protokolü doğrulama içermez. Saldırgan, kendini gateway olarak tanıtabilir ve tüm trafiği üzerinden geçirebilir (MitM).

### 5.2 Çalışma Prensibi
DAI, ARP paketlerini inceler. Bir porttan gelen ARP cevabı, DHCP Snooping binding tablosu veya statik ARP access list ile eşleşmiyorsa, paket **düşürülür**.

### 5.3 Yapılandırma

**Switch1:**
```
ip arp inspection vlan 20,30

! Trunk portu DAI trusted yap
interface FastEthernet0/24
 ip arp inspection trust
```

**Switch2:**
```
ip arp inspection vlan 10,40

! Trunk ve Sunucu portlari DAI trusted
interface FastEthernet0/24
 ip arp inspection trust

interface range FastEthernet0/1 - 4
 ip arp inspection trust
```

### 5.4 Akademik Not
DAI, **"trust but verify"** prensibini uygular. Port bazlı trust/untrusted ayrımı, performans kaybını minimize ederken güvenliği sağlar.

---

## 6. Spanning Tree Protokolü (STP) Güvenliği

### 6.1 Tehditler
- **STP Manipulation**: Saldırgan kendini root bridge ilan ederek trafiği yönlendirebilir.
- **BPDU Flood**: Çok sayıda sahte BPDU göndererek CPU'yu meşgul edebilir.

### 6.2 Güvenlik Mekanizmaları

#### 6.2.1 BPDU Guard (BPDU Koruyucu)
Access portlarından gelen BPDU'ları algıladığında portu **err-disabled** (hata durumuna düşürülmüş) yapar.

```
interface range FastEthernet0/1 - 22
 spanning-tree portfast
 spanning-tree bpduguard enable
```

**Portfast + BPDU Guard birlikteliği:**  
Portfast, port hızla forwarding durumuna geçer (DHCP hızlı alım için). BPDU Guard ise bu hızlı portlardan gelen sahte BPDU'ları engeller.

#### 6.2.2 Root Guard
Root bridge'in beklenmedik bir şekilde değişmesini engeller. Eğer bir port üzerinden daha üstün (superior) BPDU alınırsa, port **root-inconsistent** durumuna geçer.

```
interface FastEthernet0/24   ; Trunk port (Core'a giden)
 spanning-tree guard root
```

---

## 7. Native VLAN Güvenliği (VLAN Hopping Koruması)

### 7.1 Tehdit: VLAN Hopping
Varsayılan olarak, trunk portlarda native VLAN (VLAN 1) etiketlenmemiş (untagged) trafik taşır. Saldırgan, **double tagging** tekniği ile bu özelliği kullanarak VLAN 1 üzerinden başka VLAN'lara atlayabilir (VLAN Hopping). Bu, L2 izolasyonunu tamamen devre dışı bırakabilir.

### 7.2 Çözüm: Native VLAN Değiştirme
Tüm trunk portlarda native VLAN, varsayılan VLAN 1'den **VLAN 99 (Yönetim)** olarak değiştirilmiştir:

```
interface FastEthernet0/24
 switchport trunk native vlan 99
```

### 7.3 Ek Önlem: Native VLAN Etiketleme (Opsiyonel)
Switch0 (L3) üzerinde native VLAN trafiğinin de etiketlenmesi sağlanabilir:

```
vlan dot1q tag native
```

Bu komut, native VLAN trafiğini de 802.1Q etiketi ile gönderir ve double tagging saldırısını tamamen etkisiz kılar.

**Akademik Gerekçe:** VLAN Hopping, L2 güvenliğinde en ciddi tehditlerden biridir. Native VLAN'ın varsayılandan değiştirilmesi, **NIST SP 800-53** ve **CIS Benchmark** önerilerine uygundur.

---

## 8. Kullanılmayan Portların Kapatılması

**Prensip:** Kullanılmayan portlar, potansiyel bir saldırı yüzeyidir. Hepsinin kapatılması (shutdown) ve açıklama eklenmesi en iyi pratiktir.

```
interface range FastEthernet0/19 - 22
 description === Kullanilmayan-Port
 shutdown
```

---

## 9. L2 Güvenlik Katmanlarının Birlikte Çalışması

```
+---------------------------------------------------+
|                    L2 GUVENLIK KATMANLARI          |
+---------------------------------------------------+
|  1. VLAN Segmantasyonu   -> Mantiksal izolasyon   |
|  2. Port Security        -> MAC kontrolu            |
|  3. DHCP Snooping        -> Rogue DHCP onleme     |
|  4. DAI                  -> ARP spoofing onleme    |
|  5. BPDU Guard           -> STP saldiri onleme    |
|  6. Root Guard           -> Root bridge koruma    |
|  7. Native VLAN Degisimi -> VLAN hopping onleme   |
+---------------------------------------------------+
```

Bu katmanlar birbiriyle sinerjik çalışır. Örneğin, DHCP Snooping olmadan DAI etkili olamaz. Port Security olmadan, sahte MAC ile DHCP Snooping atlatılabilir.

---

## 10. OSI Modeli İlişkisi

| OSI Katmanı | L2 Güvenlik Önlemi | İşlev |
|-------------|-------------------|-------|
| **L1 (Physical)** | Port kapatma (`shutdown`) | Fiziksel erişimi engelleme |
| **L2 (Data Link)** | VLAN, Port Security, DHCP Snooping, DAI, STP Guard | Frame bazlı güvenlik |
| **L3 (Network)** | Inter-VLAN routing, ACL | Paket bazlı güvenlik |

L2 önlemleri, L3 güvenliğinin etkili olabilmesi için zorunlu bir temeldir.
