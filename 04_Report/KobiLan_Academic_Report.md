# KOBİ Yerel Alan Ağı (LAN) Tasarımı ve Güvenlik Projesi
## Akademik Teknik Rapor

**Proje Konusu:** Heterojen Kullanıcı Yapısına Sahip KOBİ LAN'ında OSI Referans Modeli'ne Dayalı Ağ Hiyerarşisi ve Güvenlik Mimarisi

**Teslim Tarihi:** 2025

---

## ÖZET

Bu proje, heterojen bir kullanıcı yapısına sahip küçük ve orta ölçekli bir işletme (KOBİ) için servis sürekliliği ve veri güvenliği prensiplerine dayalı bir Yerel Alan Ağı (LAN) tasarımını kapsamaktadır. Tasarım, OSI Referans Modeli'nin tüm katmanlarında stratejiler geliştirilerek gerçekleştirilmiştir. Katman 2'de VLAN segmentasyonu, Port Security, DHCP Snooping ve Dynamic ARP Inspection; Katman 3'te Layer 3 Switch ile Inter-VLAN routing, Access Control Lists (ACL) ve NAT/PAT; Katman 4-7'de ise servis bazlı filtreleme ve uygulama katmanı doğrulaması uygulanmıştır. Cisco Packet Tracer simülasyon ortamında 2 router, 1 Layer 3 core switch, 2 access switch, 4 sunucu ve 20 kullanıcı istemcisinden oluşan topoloji, `10.10.x.x/24` IP şeması ile yapılandırılmıştır. Tasarımın ölçeklenebilirliği, akademik bütünlüğü ve gerçek dünya senaryolarına uyumu rapor içerisinde detaylandırılmaktadır.

**Anahtar Kelimeler:** OSI Modeli, VLAN, Inter-VLAN Routing, ACL, NAT, DHCP Snooping, Port Security, KOBİ Ağı, Cisco Packet Tracer

---

## 1. GİRİŞ

### 1.1 Projenin Amacı ve Kapsamı

Günümüzde işletmelerin dijital dönüşümü, ağ altyapılarının sadece bağlantı sağlayan bir yapı olmaktan çıkıp, stratejik bir iş güvencesi unsuru haline gelmesini zorunlu kılmıştır. Özellikle küçük ve orta ölçekli işletmeler (KOBİ'ler), sınırlı bütçelerine rağmen büyük ölçekli kurumsal firmalara benzer güvenlik ve süreklilik beklentileriyle karşı karşıyadır. Bu projenin temel amacı, heterojen bir kullanıcı yapısına sahip KOBİ yerleşkesi için, **servis sürekliliği** ve **veri güvenliği** prensiplerine dayalı, ölçeklenebilir ve yönetilebilir bir ağ hiyerarşisi kurgulamaktır.

Tasarım sürecinde ana çerçeve **OSI (Open Systems Interconnection) Referans Modeli** olup, modelin katmanları arasındaki etkileşimlerin ve veri akışının akademik olarak analiz edilmesi hedeflenmektedir. OSI modeli, ağ iletişimini yedi katman halinde soyutlayarak, her katmanda uygulanabilecek güvenlik ve yönetim stratejilerinin sistematik bir şekilde planlanmasını olanak kılar.

### 1.2 Tasarım Senaryosu

Tasarlanan ağ yapısı, tek bir KOBİ yerleşkesini temsil eder ve aşağıdaki fonksiyonel birimleri barındırır:

- **Sunucular (Data Center/Server Farm):** Web, Application, DNS ve DHCP gibi kritik servisleri barındıran bölüm.
- **Operasyonel Departmanlar:** Finansal verilerin yönetildiği "Muhasebe Departmanı" ve standart operasyonların yürütüldüğü "Normal Kullanıcılar" grubu.
- **Misafir Erişimi (Guest Network):** Kurumsal kaynaklara doğrudan erişimi olmayan, izole edilmiş kullanıcı grubu.

Tasarım odak noktası, sunucu katmanına olan erişimin kurumsal hiyerarşi ve güvenlik politikaları doğrultusunda nasıl yönetileceğidir. OSI Referans Modeli'nin bir veya birden fazla katmanında stratejiler geliştirilerek ağ güvenliği sağlanmıştır.

### 1.3 Kullanılan Araçlar

Topoloji çizimi, konfigürasyon ve çalışan bir prototip sunumu için **Cisco Packet Tracer** kullanılmıştır. Cisco Packet Tracer, Cisco cihazlarını simüle eden, eğitim ve prototipleme için ideal bir ağ simülasyon aracıdır.

---

## 2. TEMEL KAVRAMLAR VE KURAMSAL ÇERÇEVE

### 2.1 OSI Referans Modeli

OSI Referans Modeli, Uluslararası Standartlar Örgütü (ISO) tarafından 1984 yılında geliştirilmiş, farklı sistemler arasındaki iletişimi standardize eden kavramsal bir modeldir. Model, iletişimi yedi katmana ayırır ve her katman belirli bir işlevden sorumludur.

| Katman | Adı | Temel İşlev | Projede Kullanılan Teknolojiler |
|--------|-----|-------------|-------------------------------|
| 7 | Uygulama (Application) | Kullanıcı arayüzü, uygulama servisleri | HTTP Web Sunucusu, DNS, DHCP |
| 6 | Sunum (Presentation) | Veri formatlama, şifreleme, sıkıştırma | HTML içerik, ASCII encoding |
| 5 | Oturum (Session) | Oturum yönetimi, diyalog kontrolü | TCP oturumları |
| 4 | Taşıma (Transport) | Uçtan uca iletişim, port yönetimi | TCP/UDP port filtreleme (ACL) |
| 3 | Ağ (Network) | Mantıksal adresleme, yönlendirme | IP, Inter-VLAN Routing, ACL, NAT |
| 2 | Veri Bağlantı (Data Link) | Fiziksel adresleme, frame iletimi | VLAN, MAC, Port Security, DAI, DHCP Snooping |
| 1 | Fiziksel (Physical) | Bit iletimi, elektrik/sinyal | Ethernet kablolama, portlar |

Bu proje, özellikle **Katman 1, 2, 3 ve 7**'de yoğunlaşmıştır. Her katmanda uygulanan önlemler, "defense in depth" (derinliğine savunma) stratejisinin bir parçasıdır.

### 2.2 VLAN (Virtual Local Area Network)

VLAN, fiziksel olarak aynı ağ altyapısında bulunan cihazları mantıksal olarak farklı gruplara ayıran bir teknolojidir (IEEE 802.1Q). Her VLAN, kendi broadcast domain'ine sahiptir. Bu, aşağıdaki avantajları sağlar:

1. **Güvenlik:** Farklı departmanlar veya güvenlik seviyeleri arasında izolasyon sağlar.
2. **Performans:** Broadcast trafiği sadece ilgili VLAN içinde kalır.
3. **Esneklik:** Kullanıcılar fiziksel konumlarından bağımsız olarak aynı VLAN'a atanabilir.
4. **Maliyet Azaltımı:** Fiziksel olarak ayrı switch'ler yerine, tek bir switch üzerinde mantıksal ayrım yapılabilir.

### 2.3 Inter-VLAN Routing

Farklı VLAN'lar arasındaki iletişim, varsayılan olarak engellenmiştir (L2 izolasyonu). VLAN'lar arası trafik için bir **Layer 3 cihaz** (router veya L3 switch) gereklidir.

**Router-on-a-stick:** Tek bir fiziksel router interface'i, alt arayüzler (subinterface) kullanılarak birden fazla VLAN'a hizmet eder. Trunk port üzerinden gelen trafik, 802.1Q etiketine göre ayrılır.

**Layer 3 Switch:** Switch'in kendi içinde routing yeteneği vardır. SVI (Switch Virtual Interface) adı verilen sanal arayüzler, her VLAN'ın gateway'i olarak çalışır. Donanımsal switching/routing, router-on-a-stick'e göre çok daha yüksek performans sağlar.

Bu projede **Layer 3 Switch (Switch0)** tercih edilmiştir çünkü:
- Donanımsal (hardware-based) routing daha hızlıdır.
- Daha az kablo ve fiziksel port kullanımı gerektirir.
- Modern kurumsal ağ mimarilerine uygundur.

### 2.4 Access Control Lists (ACL)

ACL'ler, router veya L3 switch'lerde trafik filtrelemek için kullanılan kurallar bütünüdür. Standart ACL'ler (1-99, 1300-1999) sadece kaynak IP'ye göre filtreleme yaparken, Genişletilmiş ACL'ler (100-199, 2000-2699) kaynak/hedef IP, protokol ve port numarasına göre filtreleme yapabilir.

ACL'ler **"varsayılan red"** prensibiyle çalışır. Eğer bir paket hiçbir kurala uymuyorsa, engellenir.

### 2.5 NAT (Network Address Translation)

NAT, özel (private) IP adreslerini public IP adreslerine çeviren bir teknolojidir. **PAT (Port Address Translation)** veya **NAT Overload**, birden fazla iç IP'yi tek bir public IP'nin farklı portları üzerinden internete çıkarır. Bu, IP adresi tasarrufu sağlar ve iç ağı dış tehditlere karşı gizler.

### 2.6 DHCP Snooping ve DAI

**DHCP Snooping**, switch portlarını "trusted" ve "untrusted" olarak ayırarak, sahte (rogue) DHCP sunucularının ağa IP dağıtmasını engeller.

**Dynamic ARP Inspection (DAI)**, DHCP Snooping binding tablosunu kullanarak, ARP paketlerinin geçerliliğini kontrol eder ve ARP spoofing/poisoning saldırılarını önler.

---

## 3. AĞ TASARIMI VE MİMARİSİ

### 3.1 Fiziksel ve Mantıksal Topoloji

Tasarım, **"Core - Distribution - Access"** hiyerarşisinin basitleştirilmiş bir versiyonunu takip eder:

- **Core Katmanı:** Layer 3 Switch (Switch0) - Merkezi yönlendirme ve VLAN yönetimi.
- **Edge/Distribution:** Router0 - Internet çıkışı, NAT, WAN bağlantısı.
- **Access Katmanı:** Switch1 ve Switch2 - Son kullanıcı ve sunucu bağlantı noktaları.

### 3.2 Cihaz Seçimlerinin Mantıksal Temelleri

| Cihaz | Model (Simülasyon) | Rol | Seçim Gerekçesi |
|-------|-------------------|-----|----------------|
| Router0 | Cisco 2911 | Edge Router | NAT, WAN, iç ağ dışına çıkış |
| Router1 (ISP) | Cisco 2911 | ISP/WAN Router | Internet Service Provider simülasyonu, 2. router olarak istenen cihaz |
| Switch0 | Cisco 3650-24PS | L3 Core Switch | Inter-VLAN routing, yüksek performans, SVI desteği |
| Switch1 | Cisco 2960-24TT | Access Switch | Maliyet-etkin L2 erişim, Port Security desteği |
| Switch2 | Cisco 2960-24TT | Access Switch | Sunucu ve misafir erişimi için ayrılmış access katmanı |

### 3.3 Bağlantı Şeması

```
                    [ ISP / Internet ]
                           | 198.51.100.2
                    +------+------+
                    |  Router1    |  (ISP Simülasyonu)
                    | 198.51.100.1|
                    +------+------+
                           | 203.0.113.2
                    +------+------+
                    |  Router0    |  (NAT/PAT, Edge)
                    |  203.0.113.1|
                    +------+------+
                           | 10.10.100.1/30
                    +------+------+
                    | Switch0 L3  |  (Inter-VLAN Routing)
                    |  10.10.100.2 |
                    +------+------+
                           |
            +--------------+--------------+
            |                             |
    +-------+--------+            +-------+--------+
    | Switch1-Access |            | Switch2-Access |
    | VLAN 20, 30    |            | VLAN 10, 40    |
    +----------------+            +----------------+
```

---

## 4. IP ADRESLEME VE SUBNETTING

### 4.1 Adresleme Şeması

Projede **RFC 1918** A sınıfı private IP bloğu olan `10.10.0.0/16` kullanılmıştır. Her VLAN için `/24` subnet maskesi ayrılmıştır.

| VLAN | Ağ | Gateway | Kullanım |
|------|-----|---------|----------|
| 10 | 10.10.10.0/24 | 10.10.10.1 | Sunucular (Web, App, DNS, DHCP) |
| 20 | 10.10.20.0/24 | 10.10.20.1 | Muhasebe Departmanı |
| 30 | 10.10.30.0/24 | 10.10.30.1 | Normal Kullanıcılar |
| 40 | 10.10.40.0/24 | 10.10.40.1 | Misafir (Guest) |
| 99 | 10.10.99.0/24 | 10.10.99.1 | Ağ Yönetimi |
| WAN | 10.10.100.0/30 | - | Router0 - Switch0 arası |

### 4.2 Subnetting Hesaplamaları

**VLAN 10 Örneği:**
- Ağ Adresi: `10.10.10.0`
- Subnet Mask: `255.255.255.0` (/24)
- Broadcast: `10.10.10.255`
- Host Bits: 8
- Kullanılabilir Host: 2^8 - 2 = 254

**WAN Bağlantısı (/30):**
- Ağ Adresi: `10.10.100.0`
- Subnet Mask: `255.255.255.252` (/30)
- Host Bits: 2
- Kullanılabilir Host: 2^2 - 2 = 2 (tam olarak ihtiyaç duyulan miktar)

`/30` kullanımı, sadece 2 cihazın bulunduğu noktada IP adresi tasarrufu sağlar. Bu, **VLSM (Variable Length Subnet Masking)** prensibine uygundur.

---

## 5. OSI KATMANLARINDA UYGULANAN STRATEJİLER

### 5.1 Katman 1: Fiziksel Katman

**Uygulanan Önlemler:**
- **Kablolama:** Copper Straight-Through kablolar (PC-Switch), Crossover (Switch-Switch - Packet Tracer'da otomatik olabilir).
- **Port Yönetimi:** Kullanılmayan tüm portlar `shutdown` komutu ile kapatılmıştır.
- **Açıklama (Description):** Tüm aktif portlar üzerinde anlamlı açıklamalar bulunur.

**Akademik Gerekçe:** Fiziksel katman, ağın temelidir. Güvenliği göz ardı edilen bir fiziksel altyapı, üst katmanlardaki tüm önlemleri etkisiz kılabilir. Port kapatma, **"attack surface reduction"** prensibine uygundur.

### 5.2 Katman 2: Veri Bağlantı Katmanı

**Uygulanan Önlemler:**

#### 5.2.1 VLAN Segmantasyonu
Her departman ve fonksiyonel grup ayrı VLAN'a atanmıştır. Bu, L2 izolasyonunu sağlar.

#### 5.2.2 Port Security
Tüm access portlarında:
- Maksimum 1 MAC adresine izin verilir.
- MAC adresi "sticky" modda kalıcı olarak öğrenilir.
- İhlal durumunda port `shutdown` olur.

#### 5.2.3 DHCP Snooping
Access portları "untrusted", trunk ve sunucu portları "trusted" olarak işaretlenmiştir. Bu, rogue DHCP sunucularını engeller.

#### 5.2.4 Dynamic ARP Inspection (DAI)
DHCP Snooping binding tablosuna dayalı olarak, sahte ARP paketleri düşürülür.

#### 5.2.5 Spanning Tree Güvenliği
- **BPDU Guard:** Access portlarından gelen BPDU'lar portun kapanmasına neden olur.
- **Root Guard:** Beklenmedik root bridge değişikliklerini engeller.

**Akademik Gerekçe:** L2 saldırıları (CAM table overflow, DHCP starvation, ARP poisoning) ağı tamamen devre dışı bırakabilir. Bu önlemler, **"trust but verify"** prensibinin L2 uygulamasıdır.

### 5.3 Katman 3: Ağ Katmanı

**Uygulanan Önlemler:**

#### 5.3.1 Inter-VLAN Routing (Layer 3 Switch)
Switch0 üzerinde `ip routing` aktif edilmiş ve her VLAN için SVI oluşturulmuştur. Bu, VLAN'lar arası trafiğin switch donanımı üzerinden yönlendirilmesini sağlar.

#### 5.3.2 Access Control Lists (ACL)
Her VLAN için özel ACL'ler tanımlanmıştır:
- **Misafir (VLAN 40):** Sadece internete çıkabilir, iç kaynaklara erişemez.
- **Normal Kullanıcılar (VLAN 30):** Web, DNS, App sunucularına ve internete erişebilir. Muhasebeye erişemez.
- **Muhasebe (VLAN 20):** Sunuculara sınırlı erişim, internete çıkış. Diğer departmanlara erişim yasak.
- **Sunucular (VLAN 10):** Sadece gerekli servis portlarına izin.

#### 5.3.3 NAT / PAT
Router0 üzerinde NAT Overload (PAT) ile tüm iç ağ, tek bir public IP (`203.0.113.1`) üzerinden internete çıkar.

#### 5.3.4 Static Routing
Router0, iç subnetlere yönlendirme için statik route'lara sahiptir. Switch0, internete çıkış için default route (Router0'a) kullanır.

**Akademik Gerekçe:** L3 güvenliği, mantıksal ağ sınırlarını korur. ACL'ler **"least privilege"** prensibini uygular. NAT, iç ağın dışarıya açılmasını engeller.

### 5.4 Katman 4: Taşıma Katmanı

**Uygulanan Önlemler:**
ACL'ler, TCP ve UDP port numaralarını filtreler:
- **HTTP:** TCP 80
- **HTTPS:** TCP 443
- **DNS:** UDP/TCP 53
- **DHCP:** UDP 67/68
- **Application:** TCP 8080

Bu, servis bazlı erişim kontrolü sağlar.

**Akademik Gerekçe:** Port filtreleme, **"micro-segmentation"** prensibinin bir parçasıdır. Sadece gerekli portlara izin vermek, zararlı trafiğin yayılmasını sınırlar.

### 5.5 Katman 7: Uygulama Katmanı

**Uygulanan Önlemler:**
- **Web Sunucusu (Server0):** Basit HTML sayfası ("KOBİ Intranet Portalı") ile HTTP servisi çalışmaktadır.
- **DNS Sunucusu (Server2):** İç alan adı çözümlemesi (`web.kobi.local`, `app.kobi.local`).
- **DHCP Sunucusu (Server3):** Otomatik IP dağıtımı.

**Akademik Gerekçe:** Layer 7 doğrulaması, ağın sadece paketleri değil, gerçek uygulama servislerini de başarıyla ilettiğini gösterir.

---

## 6. TRAFİK AKIŞI VE YÖNLENDİRME ANALİZİ

### 6.1 Senaryo 1: Normal Kullanıcı Web Sunucusuna Erişiyor

| Adım | Katman | İşlem | Cihaz |
|------|--------|-------|-------|
| 1 | L7 | Kullanıcı tarayıcıya `http://10.10.10.10` yazar | PC (VLAN 30) |
| 2 | L4 | TCP 80 portuna SYN paketi gönderilir | PC |
| 3 | L3 | Paket hedef IP: 10.10.10.10, kaynak IP: 10.10.30.10 | PC |
| 4 | L2 | Frame, VLAN 30 tag'i ile Switch1'e iletilir | PC -> Switch1 |
| 5 | L2 | Trunk portu üzerinden frame VLAN 30 tag'i ile Switch0'a iletilir | Switch1 -> Switch0 |
| 6 | L3 | Switch0, SVI Vlan30 üzerinden paketi alır. ACL 130 kontrol edilir. | Switch0 |
| 7 | L3 | ACL 130: `permit tcp 10.10.30.0 host 10.10.10.10 eq 80` -> İzin verilir | Switch0 |
| 8 | L3 | Switch0, routing tablosuna bakar: 10.10.10.0/24 doğrudan bağlı (Vlan10) | Switch0 |
| 9 | L3 | Paket, Vlan10 SVI'sinden çıkar. Hedef MAC: Server0 MAC adresi | Switch0 |
| 10 | L2 | Frame, VLAN 10 tag'i ile Switch2'ye iletilir | Switch0 -> Switch2 |
| 11 | L2 | Switch2, port F0/1'e (Server0) frame'i iletir | Switch2 |
| 12 | L1 | Elektrik sinyali Server0'a ulaşır | Server0 |
| 13 | L7 | Web sunucusu HTTP yanıtı döner (ters yol) | Server0 |

**Toplam Hop Sayısı:** 3 (PC -> Switch0 -> Switch2 -> Server0)

### 6.2 Senaryo 2: Misafir Kullanıcı Muhasebe PC'sine Erişmeye Çalışıyor

| Adım | Katman | İşlem | Sonuç |
|------|--------|-------|-------|
| 1 | L3 | Misafir PC (10.10.40.10) Muhasebe PC (10.10.20.10) için paket gönderir | - |
| 2 | L3 | Paket Switch0 Vlan40 SVI'sine ulaşır | - |
| 3 | L3 | ACL 120 kontrol edilir | - |
| 4 | L3 | ACL 120: `deny ip 10.10.40.0 10.10.20.0` -> EŞLEŞİR | **ENGELLENDİ** |
| 5 | L3 | Paket düşürülür, ICMP Destination Unreachable dönebilir | **ERİŞİM REDDEDİLDİ** |

**Analiz:** Trafik, Layer 3'te henüz yönlendirilmeden önce engellenmiştir. Bu, **"early drop"** prensibine uygundur ve gereksiz trafik yükünü azaltır.

### 6.3 Senaryo 3: Internet Çıkışı (NAT/PAT)

| Adım | İşlem | Cihaz |
|------|-------|-------|
| 1 | Kullanıcı (10.10.30.10) `8.8.8.8` adresine ping atar | PC |
| 2 | Paket Switch0'a ulaşır, ACL 130: `permit ip any` -> İzin verilir | Switch0 |
| 3 | Switch0, default route (0.0.0.0/0) -> Router0'a yönlendirir | Switch0 |
| 4 | Router0, paketi alır. NAT inside interface'i üzerinden geldiğini görür | Router0 |
| 5 | Router0, NAT tablosunu kontrol eder. Kayıt yoksa yeni çeviri oluşturur | Router0 |
| 6 | Kaynak IP: 10.10.30.10 -> 203.0.113.1 (source port: dinamik) | Router0 |
| 7 | Paket ISP/WAN interface'inden (G0/1) çıkar | Router0 |
| 8 | Yanıt geldiğinde, NAT tablosu kullanılarak orijinal IP'ye çevrilir | Router0 |

---

## 7. GÜVENLİK POLİTİKALARININ ANALİZİ

### 7.1 "Varsayılan Reddet" Prensipli ACL Tasarımı

Tüm ACL'ler, açıkça izin verilmeyen trafiği reddeder. Bu, **"whitelisting"** yaklaşımıdır ve **"blacklisting"**'e göre çok daha güvenlidir. Çünkü bilinmeyen veya yeni tehditler, otomatik olarak engellenir.

### 7.2 Misafir Ağı Tasarımı (VLAN 40)

Misafir ağı, **"Guest WiFi"** konseptinin kablolu versiyonudur. Tamamen izole edilmiş olup, kurumsal kaynaklara erişim yoktur. Bu, **BYOD (Bring Your Own Device)** politikalarının güvenli bir şekilde uygulanmasını sağlar.

### 7.3 Muhasebe Verilerinin Korunması

Muhasebe departmanı (VLAN 20), diğer departmanlardan hem L2 (VLAN) hem de L3 (ACL) katmanlarında izole edilmiştir. Bu, **"data classification"** prensibinin (gizli, iç, kamu) ağ katmanında uygulanmasıdır.

---

## 8. KARŞILAŞILAN ZORLUKLAR VE ÇÖZÜM YAKLAŞIMLARI

### 8.1 Zorluk: Layer 3 Switch ile DHCP Relay

**Sorun:** DHCP sunucusu (VLAN 10) farklı bir VLAN'da bulunmaktadır. DHCP discover mesajları broadcast olduğu için, farklı VLAN'lara geçemez.

**Çözüm:** Switch0 SVI'lerinde `ip helper-address 10.10.10.40` komutu kullanılarak, DHCP broadcast'leri unicast olarak DHCP sunucusuna iletilir.

### 8.2 Zorluk: ACL Kural Sıralaması (Top-Down İşleme)

**Sorun:** İlk tasarım aşamasında, ACL kurallarında `permit ip ... any` (internet çıkışı için geniş kapsamlı izin) satırı, `deny` kurallarından **önce** yazılmıştı. Cisco IOS, ACL kurallarını **yukarıdan aşağıya (top-down)** sırayla işler ve ilk eşleşmede durur. Bu nedenle, `permit ip 10.10.40.0 0.0.0.255 any` kuralı, iç subnetlere giden trafiği de eşliyordu (çünkü `any`, iç IP'leri de kapsar) ve sonraki `deny` kuralları **asla çalışmıyordu**.

**Etki:** Bu hata, güvenlik politikasının tamamen etkisiz olmasına yol açıyordu. Örneğin, misafir kullanıcılar teorik olarak tüm iç kaynaklara (sunucular, muhasebe PC'leri) erişebilir durumdaydı.

**Çözüm:** ACL kuralları yeniden sıralandı. Doğru sıralama şu şekildedir:
1. **Spesifik izinler** (belirli sunuculara, belirli portlara)
2. **Deny kuralları** (iç subnetlere erişim yasakları)
3. **Geniş kapsamlı izin** (`permit ip ... any` — internet çıkışı, en sonda)

Bu deneyim, ACL tasarımında **kural sıralamasının (rule ordering)** ne kadar kritik olduğunu kanıtlamıştır. Aynı kurallar, farklı sıralamada tamamen farklı sonuçlar üretebilir.

### 8.3 Zorluk: ACL Karmaşıklığı

**Sorun:** Birden fazla VLAN için ayrı ACL yönetimi karmaşık olabilir.

**Çözüm:** ACL'ler numaralandırılmış (110, 120, 130, 140) ve VLAN ID'leri ile ilişkilendirilmiştir. İsimlendirilmiş ACL'ler (Named ACL) gelecekte kullanılabilir.

### 8.4 Zorluk: Port Security ve Yönetim

**Sorun:** Port Security `violation shutdown` modunda, yetkisiz cihaz bağlantısı portu kapatabilir.

**Çözüm:** Bu, istenen davranıştır. Portun yeniden açılması için ağ yöneticisinin müdahalesi gerekir. Alternatif olarak `restrict` modu kullanılabilir, ancak bu güvenliği azaltır.

---

## 9. ÖLÇEKLENEBİLİRLİK VE GELECEK GENİŞLEMELERİ

### 9.1 Yeni Departman Ekleme
Yeni bir departman için yeni bir VLAN oluşturulabilir (örn: VLAN 50 - AR-GE, `10.10.50.0/24`). SVI ve ACL tanımlamaları Switch0'a eklenir.

### 9.2 Yeni Şube
Yeni bir şube için WAN bağlantısı (VPN, MPLS, SD-WAN) eklenebilir. `10.20.x.x/16` bloğu yeni şube için tahsis edilebilir.

### 9.3 VoIP Entegrasyonu
VoIP için ayrı VLAN (örn: VLAN 200, `10.10.200.0/24`) oluşturulabilir. WAN bağlantısı için zaten `10.10.100.0/30` kullanıldığından, VoIP için farklı bir blok seçilmelidir. QoS (Quality of Service) politikaları uygulanabilir.

### 9.4 Wireless Entegrasyonu
Access Point'ler, trunk portlar üzerinden bağlanabilir. Her SSID farklı VLAN'a map edilebilir.

---

## 10. SONUÇ

Bu proje, heterojen bir KOBİ yapısı için bütüncül bir ağ tasarımı sunmaktadır. OSI Referans Modeli'nin her katmanında uygulanan güvenlik önlemleri, **"defense in depth"** stratejisini somutlaştırmaktadır. Layer 3 Switch kullanımı, modern ağ mimarilerine uygun, yüksek performanslı bir çözüm sunarken; VLAN segmentasyonu, ACL'ler ve L2 güvenlik mekanizmaları veri bütünlüğünü ve gizliliğini korur.

Tasarımın akademik bütünlüğü, her teknolojinin neden seçildiğinin gerekçelendirilmesi ve OSI katmanlarına olan uyumu ile sağlanmıştır. Cisco Packet Tracer simülasyonu, teorik bilgilerin pratikte doğrulanmasına olanak tanımıştır.

**Projenin başarı kriterleri:**
1. ✅ Farklı VLAN'lar arası izolasyon sağlanmıştır.
2. ✅ Sunucu erişimi servis bazlı filtrelenmiştir.
3. ✅ Misafir ağı tamamen izole edilmiştir.
4. ✅ Internet çıkışı NAT/PAT ile güvenli hale getirilmiştir.
5. ✅ L2 saldırılarına karşı koruma mekanizmaları uygulanmıştır.
6. ✅ Layer 7 (HTTP) servisi çalışmaktadır.

---

## KAYNAKÇA

1. Tanenbaum, A. S., & Wetherall, D. J. (2010). *Computer Networks* (5th ed.). Pearson.
2. Cisco Systems. (2023). *Cisco IOS Configuration Guides*. https://www.cisco.com
3. Stevens, W. R. (1994). *TCP/IP Illustrated, Vol. 1: The Protocols*. Addison-Wesley.
4. ISO/IEC. (1994). *ISO/IEC 7498-1: Information Technology — Open Systems Interconnection — Basic Reference Model*.
5. NIST. (2018). *Framework for Improving Critical Infrastructure Cybersecurity, Version 1.1*.
6. Cisco Networking Academy. (2023). *CCNA Routing and Switching Curriculum*.
7. Comer, D. E. (2013). *Internetworking with TCP/IP, Vol. 1* (6th ed.). Pearson.

---

## EKLER

### Ek A: Tam Cihaz Konfigürasyonları
`02_Configurations/` klasöründe bulunmaktadır.

### Ek B: Güvenlik Politikası Dökümanları
`03_Security_Policies/` klasöründe bulunmaktadır.

### Ek C: Packet Tracer Topolojisi
`01_Topology/KobiLan_L3_Topology.pkt` dosyası ve yapım kılavuzu.

---

**Hazırlayan:** [Öğrenci Adı]  
**Öğrenci No:** [Öğrenci Numarası]  
**Bölüm:** [Bölüm Adı]  
**Tarih:** 2025

> **Not:** Yukarıdaki öğrenci bilgileri alanları teslimden önce doldurulmalıdır.
