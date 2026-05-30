# KOBİ Yerel Alan Ağı (LAN) Tasarımı ve Güvenlik Projesi
## Akademik ve Teknik Proje Raporu

**Proje Konusu:** Heterojen Kullanıcı Yapısına Sahip KOBİ LAN'ında OSI Referans Modeli'ne Dayalı Ağ Hiyerarşisi ve Güvenlik Mimarisi
**Hazırlayan:** [Adınız Soyadınız]
**Öğrenci No:** [Öğrenci Numaranız]
**Tarih:** 24 Mayıs 2026

---

## ÖZET
Bu proje, heterojen bir kullanıcı yapısına sahip küçük ve orta ölçekli bir işletme (KOBİ) için servis sürekliliği ve veri güvenliği prensiplerine dayalı bir Yerel Alan Ağı (LAN) tasarımını kapsamaktadır. Tasarım, OSI Referans Modeli'nin tüm katmanlarında stratejiler geliştirilerek gerçekleştirilmiştir. Katman 2'de VLAN segmentasyonu, Port Security, DHCP Snooping ve Dynamic ARP Inspection; Katman 3'te Layer 3 Switch ile Inter-VLAN routing, Access Control Lists (ACL) ve NAT/PAT; Katman 4-7'de ise servis bazlı filtreleme ve uygulama katmanı doğrulaması uygulanmıştır. Cisco Packet Tracer simülasyon ortamında oluşturulan topoloji, `10.10.x.x/24` IP şeması ile yapılandırılmıştır. Tasarımın ölçeklenebilirliği, akademik bütünlüğü ve gerçek dünya senaryolarına uyumu rapor içerisinde detaylandırılmaktadır.

**Anahtar Kelimeler:** OSI Modeli, VLAN, Inter-VLAN Routing, ACL, NAT, DHCP Snooping, Port Security, KOBİ Ağı.

---

## 1. GİRİŞ

### 1.1 Projenin Amacı ve Kapsamı
Günümüzde işletmelerin dijital dönüşümü, ağ altyapılarının stratejik bir iş güvencesi unsuru haline gelmesini zorunlu kılmıştır. Bu projenin temel amacı, heterojen bir kullanıcı yapısına sahip KOBİ yerleşkesi için, **servis sürekliliği** ve **veri güvenliği** prensiplerine dayalı, ölçeklenebilir ve yönetilebilir bir ağ hiyerarşisi kurgulamaktır.
Tasarım sürecinde ana çerçeve **OSI (Open Systems Interconnection) Referans Modeli** olup, modelin katmanları arasındaki etkileşimlerin ve veri akışının akademik olarak analiz edilmesi hedeflenmektedir.

### 1.2 Tasarım Senaryosu
Ağ yapısı aşağıdaki fonksiyonel birimleri barındırır:
- **Sunucular (Data Center):** Web, Application, DNS ve DHCP gibi kritik servisleri barındırır.
- **Operasyonel Departmanlar:** Finansal verilerin yönetildiği "Muhasebe Departmanı" ve standart "Normal Kullanıcılar" grubu.
- **Misafir Erişimi (Guest Network):** Kurumsal kaynaklara erişimi olmayan izole ağ.

---

## 2. AĞ TASARIMI VE OSI MODELİ İLİŞKİSİ

Proje tasarımı, "defense in depth" (derinliğine savunma) stratejisi ile OSI modelinin katmanlarına entegre edilmiştir.

### 2.1 Katman 1: Fiziksel Katman (Physical Layer)
Ağın fiziksel altyapısı bu katmanda tasarlanmıştır.
- **Gerekçe ve Uygulama:** Cihazlar arası bağlantılarda bakır UTP kablolar (Straight-Through ve Crossover) kullanılmıştır. Güvenlik amacıyla, switchler üzerindeki kullanılmayan tüm portlar `shutdown` komutu ile kapatılarak fiziksel saldırı yüzeyi daraltılmıştır.

### 2.2 Katman 2: Veri Bağlantı Katmanı (Data Link Layer)
Yerel ağ içi iletişim ve izolasyon bu katmanda sağlanmıştır.
- **VLAN Segmentasyonu:** Her departman mantıksal olarak ayrılmıştır (VLAN 10, 20, 30, 40). Broadcast trafiği sınırlandırılarak ağ performansı artırılmıştır.
- **Port Security:** Access portlarında MAC adresi sınırlaması (sticky MAC) yapılmıştır. Yetkisiz cihaz takıldığında port kendini kapatır (`violation shutdown`).
- **DHCP Snooping & DAI:** Sahte DHCP sunucularını (Rogue DHCP) ve ARP zehirlenmesi (ARP Spoofing) saldırılarını engellemek için portlar *trusted/untrusted* olarak yapılandırılmıştır.

### 2.3 Katman 3: Ağ Katmanı (Network Layer)
Mantıksal adresleme, yönlendirme ve erişim kontrolleri uygulanmıştır.
- **Inter-VLAN Routing:** Yönlendirme işlemleri Layer 3 Switch (Core Switch) üzerindeki SVI (Switch Virtual Interface) arayüzleriyle donanımsal hızda gerçekleştirilmiştir.
- **Access Control Lists (ACL):** "Varsayılan Reddet (Default Deny)" prensibiyle çalışır. Misafir ağının iç ağa erişimi engellenmiş, departmanlar arası trafik sınırlandırılmıştır.
- **NAT / PAT:** İç ağ adresleri (`10.10.x.x`), dış dünyaya tek bir public IP üzerinden (Port Address Translation) çıkarılarak iç topoloji gizlenmiştir.

### 2.4 Katman 4-7: Taşıma ve Uygulama Katmanları (Transport & Application)
- **Taşıma (L4):** ACL'ler kullanılarak spesifik portlar (TCP 80, 443, UDP 53, 67) filtrelenmiştir (Mikro-segmentasyon).
- **Uygulama (L7):** DNS isim çözümlemesi ve HTTP web sunucu erişimleri başarılı bir şekilde test edilmiştir.

---

## 3. TASARIM KARARLARI VE GEREKÇELENDİRME

### 3.1 Cihaz Seçimleri
| Cihaz | Rol | Seçim Gerekçesi |
|-------|-----|----------------|
| **Cisco 2911 Router** | Edge / WAN | NAT işlemi ve dış ağ (İnternet/ISP) ile bağlantı için uygun donanım. |
| **Cisco 3650 (L3 Switch)** | Core / Dağıtım | VLAN'lar arası yönlendirmeyi (Inter-VLAN routing) donanımsal olarak çok hızlı yapar. Router-on-a-stick modeline göre daha performanslıdır. |
| **Cisco 2960 (L2 Switch)**| Access | Son kullanıcıların bağlantısı, VLAN atamaları ve Port Security uygulamaları için maliyet-etkin bir L2 çözümüdür. |

### 3.2 IP Adresleme ve Alt Ağlara Bölme (Subnetting)
Projede RFC 1918'e uygun `10.10.0.0/16` özel IP bloğu kullanılmış ve departmanlar `/24` maskesiyle alt ağlara ayrılmıştır.

| VLAN | Departman | Ağ Adresi / Mask | Gateway |
|------|-----------|------------------|---------|
| 10 | Sunucular | 10.10.10.0 /24 | 10.10.10.1 |
| 20 | Muhasebe | 10.10.20.0 /24 | 10.10.20.1 |
| 30 | Kullanıcılar| 10.10.30.0 /24 | 10.10.30.1 |
| 40 | Misafirler | 10.10.40.0 /24 | 10.10.40.1 |
| N/A | WAN Bağ. | 10.10.100.0 /30 | - |

**Gerekçe:** Yönetim kolaylığı için her departmana 254 host destekleyen `/24` ayrılmıştır. Router ile L3 Switch arasına `/30` (sadece 2 kullanılabilir IP) verilerek IP israfı (VLSM prensibi) önlenmiştir.

---

## 4. TEMEL TRAFİK AKIŞI ANALİZİ

Ağdaki trafik akışını anlamak için farklı senaryolar test edilmiştir.

### 4.1 İzin Verilen Akış: Normal Kullanıcıdan Web Sunucusuna
1. **İstek Başlangıcı:** PC (10.10.30.10), tarayıcıdan sunucuya (10.10.10.10) HTTP isteği atar.
2. **Switch 1 (Access):** Çerçeveyi VLAN 30 etiketi ile trunk portundan L3 Switch'e iletir.
3. **L3 Switch (Core):** Paketi VLAN 30 SVI arayüzünden alır. İlgili ACL kuralına bakar (VLAN 10'a TCP 80 için izin verilmiştir). Routing tablosundan VLAN 10'un doğrudan bağlı olduğunu görür.
4. **Switch 2 (Access):** Paketi VLAN 10 etiketiyle alır, etiketi soyar ve ilgili sunucu portuna gönderir.

### 4.2 Engellenen Akış: Misafir Ağdan Muhasebeye Erişim
1. **İstek Başlangıcı:** Misafir cihazı (10.10.40.10), Muhasebe cihazına (10.10.20.10) ping atmaya çalışır.
2. **L3 Switch (Core):** Paket SVI VLAN 40 arayüzüne gelir.
3. **ACL Denetimi:** Gelen yönde uygulanan ACL'de `deny ip 10.10.40.0 0.0.0.255 10.10.0.0 0.0.255.255` kuralıyla eşleşir.
4. **Sonuç:** Paket düşürülür (drop) ve erişim engellenir. Trafik erken aşamada L3 katmanında durdurulur.

### 4.3 İnternet Çıkışı (NAT/PAT Akışı)
1. İç ağdaki bir kullanıcı `8.8.8.8` hedefine trafik gönderir.
2. L3 Switch, varsayılan rota (`0.0.0.0 0.0.0.0 10.10.100.1`) ile paketi Edge Router'a gönderir.
3. Edge Router, kaynak IP'yi `203.0.113.1` (public IP) olarak çevirir ve dış port üzerinden gönderir. Gelen yanıt NAT tablosundan ters çevrilerek kullanıcıya ulaştırılır.

---

## 5. TOPOLOJİ VE EKRAN GÖRÜNTÜLERİ

*(Bu bölüme projeye ait görseller eklenecektir. Ekran görüntülerini ilgili klasöre koyduğunuzda PDF'e çevirirken doğrudan belgede görünecektir.)*

**Şekil 1: Genel Ağ Topolojisi**
![Genel Ağ Topolojisi](images/topoloji.png)
*(Yukarıdaki görsel, Packet Tracer üzerinde tasarlanan Core, Distribution ve Access hiyerarşisini göstermektedir.)*

**Şekil 2: ACL ve Routing Konfigürasyon Testi**
![Ping Test Ekran Görüntüsü](images/ping_testi.png)
*(Misafir ağının iç ağa erişemediği, ancak internete çıkabildiği test ekranı.)*

**Şekil 3: VLAN ve IP Dağıtımı Ekran Görüntüsü**
![VLAN IP Dağılımı](images/vlan_ip.png)
*(DHCP üzerinden IP alan istemcilerin ekran görüntüsü.)*

---

## 6. SONUÇ VE ÖNERİLER

Tasarlanan bu KOBİ LAN mimarisi, OSI Referans Modeli prensiplerine uygun, yüksek performanslı ve güvenli bir altyapı sunmaktadır. Layer 3 Switch tabanlı yönlendirme ile ağ içi iletişim hızlandırılmış, departmanlar VLAN'lar ve ACL'ler ile izole edilmiştir. 
Gelecekteki genişleme ihtiyaçları için IP bloğu esnek tutulmuş olup, sisteme kolayca kablosuz ağlar (WLC ve Access Point'ler) veya VoIP altyapısı eklenebilecek durumdadır.

---

## 7. KAYNAKÇA

1. Tanenbaum, A. S., & Wetherall, D. J. (2010). *Computer Networks* (5th ed.). Pearson.
2. Cisco Systems. (2026). *Cisco IOS Configuration Guides*. Erişim adresi: https://www.cisco.com
3. ISO/IEC. (1994). *ISO/IEC 7498-1: Information Technology — Open Systems Interconnection — Basic Reference Model*.
4. Lammle, T. (2020). *CCNA Certification Study Guide: Volume 2*. Sybex.

---
