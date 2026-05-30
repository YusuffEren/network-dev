# Erişim Kontrol Listesi (ACL) Matrisi ve Güvenlik Politikaları

## Proje: KOBİ Heterojen LAN Tasarımı

---

## 1. Güvenlik Politikası Felsefesi

Bu tasarımda benimsenen temel güvenlik prensibi **"En Düşük Ayrıcalık (Principle of Least Privilege)"** ve **"Varsayılan Reddet (Default Deny)"** prensipleridir. Her kullanıcı grubu, **sadece görevini yerine getirmesi için gereken en minimum erişim hakkına** sahiptir. Tüm trafik, açıkça izin verilmediği sürece engellenir.

Bu politikalar **OSI Referans Modeli Katman 3 (Ağ Katmanı)**'nda uygulanmaktadır ve **IP paketlerinin yönlendirilmesini** kontrol eder.

---

## 2. ACL Matrisi (Kullanıcı Grubu Bazlı Erişim Haritası)

### 2.1 Erişim İzinleri Özeti

| Kaynak VLAN \ Hedef | VLAN 10 Sunucular | VLAN 20 Muhasebe | VLAN 30 Normal | VLAN 40 Misafir | Internet (WAN) | Açıklama |
|---------------------|-------------------|------------------|----------------|-----------------|----------------|----------|
| **VLAN 20 Muhasebe** | ✅ Sınırlı (Web, DNS, App) | ✅ Kendi içi | ❌ Yasak | ❌ Yasak | ✅ İzinli | Finansal veri güvenliği önceliklidir |
| **VLAN 30 Normal** | ✅ Sadece Web, DNS | ❌ Yasak | ✅ Kendi içi | ❌ Yasak | ✅ İzinli | Muhasebe verilerine erişemez |
| **VLAN 40 Misafir** | ❌ Yasak | ❌ Yasak | ❌ Yasak | ✅ Kendi içi | ✅ Sadece HTTP/HTTPS/DNS | Tam izolasyon |
| **VLAN 99 Yönetim** | ✅ Tam Erişim | ✅ Tam Erişim | ✅ Tam Erişim | ✅ Tam Erişim | ✅ İzinli | Ağ yöneticileri için ayrıcalıklı erişim |
| **Internet (WAN)** | ✅ Sadece Web (80/443) | ❌ Yasak | ❌ Yasak | ❌ Yasak | - | Inbound trafik kısıtlı |

**Semboller:**
- ✅ : Erişim İzinli
- ❌ : Erişim Yasak (ACL tarafından engellenir)
- 🟡 : Sınırlı / Filtrelenmiş Erişim

---

## 3. Ayrıntılı ACL Kuralları

### 3.1 ACL 110: Sunucular (VLAN 10) - Inbound Protection

**Uygulandığı Yer:** `interface Vlan10` (Inbound)

**Amaç:** Sunuculara sadece gerekli servis portlarından erişimi sağlamak. Sunucu VLAN'ı en kritik varlıkları barındırdığı için en katı kurallar burada uygulanır.

```
access-list 110 permit tcp any host 10.10.10.10 eq 80    ; Web Sunucusu HTTP
access-list 110 permit tcp any host 10.10.10.10 eq 443   ; Web Sunucusu HTTPS
access-list 110 permit tcp any host 10.10.10.20 eq 8080  ; App Sunucusu
access-list 110 permit udp any host 10.10.10.30 eq 53   ; DNS Sunucusu
access-list 110 permit tcp any host 10.10.10.30 eq 53   ; DNS (TCP zone transfer)
access-list 110 permit udp any host 10.10.10.40 eq 67   ; DHCP Sunucusu
access-list 110 permit icmp any 10.10.10.0 0.0.0.255 echo  ; ICMP ping (opsiyonel)
access-list 110 deny ip any 10.10.10.0 0.0.0.255 log     ; Gerisi yasak
```

**Akademik Gerekçe:**  
Bu kural seti, **"Zero Trust"** yaklaşımının bir uygulamasıdır. Sunucu farmına gelen her trafik, servis bazında incelenir. `log` anahtarı, engellenen trafiklerin izlenmesini sağlar ve güvenlik olaylarının analizini mümkün kılar.

---

### 3.2 ACL 120: Misafir (VLAN 40) - Tam İzolasyon

**Uygulandığı Yer:** `interface Vlan40` (Inbound)

**Amaç:** Misafir kullanıcıların sadece internete çıkmasını sağlamak, tüm kurumsal kaynaklara erişimini engellemek.

```
access-list 120 permit udp 10.10.40.0 0.0.0.255 host 10.10.10.30 eq 53  ; İç DNS (opsiyonel)
access-list 120 deny ip 10.10.40.0 0.0.0.255 10.10.10.0 0.0.0.255         ; Sunucular yasak
access-list 120 deny ip 10.10.40.0 0.0.0.255 10.10.20.0 0.0.0.255         ; Muhasebe yasak
access-list 120 deny ip 10.10.40.0 0.0.0.255 10.10.30.0 0.0.0.255         ; Normal kullanıcılar yasak
access-list 120 deny ip 10.10.40.0 0.0.0.255 10.10.99.0 0.0.0.255         ; Yönetim yasak
access-list 120 permit ip 10.10.40.0 0.0.0.255 any                        ; Internet'e çıkış (en sonda)
```

**Akademik Gerekçe:**  
Misafir ağı, **DMZ (Demilitarized Zone)** mantığına benzer şekilde tasarlanmıştır. Fiziksel olarak aynı altyapı üzerinde olmasına rağmen, VLAN segmentasyonu ve L3 ACL'ler ile tamamen izole edilmiştir. Bu, **"Guest WiFi"** konseptinin kurumsal LAN'a uygulanmasıdır ve veri sızıntısı riskini elimine eder.

> **ÖNEMLİ — ACL Sıralama Kuralı:** Cisco IOS, ACL kurallarını **yukarıdan aşağıya (top-down)** işler ve ilk eşleşmede durur. Bu nedenle `deny` kuralları, `permit ip ... any` gibi geniş kapsamlı kurallardan **ÖNCE** yazılmalıdır. Aksi halde deny kuralları hiçbir zaman eşleşmez ve güvenlik politikası etkisiz kalır.

---

### 3.3 ACL 130: Normal Kullanıcılar (VLAN 30) - Departman Bazlı Kısıtlama

**Uygulandığı Yer:** `interface Vlan30` (Inbound)

**Amaç:** Standart çalışanların temel servislere ve internete erişimini sağlarken, finansal verilerin bulunduğu Muhasebe departmanına erişimini engellemek.

```
access-list 130 permit tcp 10.10.30.0 0.0.0.255 host 10.10.10.10 eq 80   ; Web Sunucusu
access-list 130 permit tcp 10.10.30.0 0.0.0.255 host 10.10.10.10 eq 443  ; Web Sunucusu HTTPS
access-list 130 permit udp 10.10.30.0 0.0.0.255 host 10.10.10.30 eq 53    ; DNS Sunucusu
access-list 130 permit tcp 10.10.30.0 0.0.0.255 host 10.10.10.30 eq 53    ; DNS TCP
access-list 130 permit udp 10.10.30.0 0.0.0.255 host 10.10.10.40 eq 67    ; DHCP Sunucusu
access-list 130 permit tcp 10.10.30.0 0.0.0.255 host 10.10.10.20 eq 8080 ; App Sunucusu
access-list 130 deny ip 10.10.30.0 0.0.0.255 10.10.20.0 0.0.0.255         ; Muhasebe yasak
access-list 130 deny ip 10.10.30.0 0.0.0.255 10.10.99.0 0.0.0.255         ; Yönetim yasak
access-list 130 permit ip 10.10.30.0 0.0.0.255 any                         ; Internet (en sonda)
```

**Akademik Gerekçe:**  
Kurumsal hiyerarşide, **veri sınıflandırması (data classification)** önemli bir prensiptir. Finansal veriler "gizli" olarak sınıflandırıldığında, sadece yetkili personelin erişimine açık olmalıdır. Bu ACL, **rol tabanlı erişim kontrolü (RBAC)** prensibini ağ katmanında uygular.

---

### 3.4 ACL 140: Muhasebe (VLAN 20) - Gizli Veri Koruması

**Uygulandığı Yer:** `interface Vlan20` (Inbound)

**Amaç:** Finansal verilerin bütünlüğünü ve gizliliğini korumak. Muhasebe personeli, diğer departmanlara erişemez ancak gerekli servislere ulaşabilir.

```
access-list 140 permit tcp 10.10.20.0 0.0.0.255 host 10.10.10.10 eq 80   ; Web Sunucusu
access-list 140 permit tcp 10.10.20.0 0.0.0.255 host 10.10.10.10 eq 443  ; Web Sunucusu HTTPS
access-list 140 permit udp 10.10.20.0 0.0.0.255 host 10.10.10.30 eq 53    ; DNS Sunucusu
access-list 140 permit tcp 10.10.20.0 0.0.0.255 host 10.10.10.30 eq 53    ; DNS TCP
access-list 140 permit udp 10.10.20.0 0.0.0.255 host 10.10.10.40 eq 67    ; DHCP Sunucusu
access-list 140 permit tcp 10.10.20.0 0.0.0.255 host 10.10.10.20 eq 8080 ; App Sunucusu (Muhasebe app)
access-list 140 deny ip 10.10.20.0 0.0.0.255 10.10.30.0 0.0.0.255         ; Normal kullanıcılara yasak
access-list 140 deny ip 10.10.20.0 0.0.0.255 10.10.40.0 0.0.0.255         ; Misafire yasak
access-list 140 permit ip 10.10.20.0 0.0.0.255 any                         ; Internet (en sonda)
```

**Akademik Gerekçe:**  
**"Need-to-Know"** prensibi gereği, muhasebe verileri sadece muhasebe personeli tarafından görülebilir. Bu kural seti, **yatay hareket (lateral movement)** saldırılarını önlemek için tasarlanmıştır. Eğer bir normal kullanıcı bilgisayarı ele geçirilirse, saldırgan muhasebe VLAN'ına geçemez.

---

### 3.5 ACL 101: WAN Inbound (Internet'ten Gelen Trafik)

**Uygulandığı Yer:** `Router0 - interface GigabitEthernet0/1` (Inbound)

**Amaç:** Internet'ten gelen zararlı trafiği filtrelemek, sadece meşru ve beklenen trafiğe izin vermek.

```
access-list 101 permit tcp any any established     ; Daha önce kurulmuş bağlantılar
access-list 101 permit tcp any host 203.0.113.1 eq 80   ; Web Sunucusu (Port Forwarding ile)
access-list 101 permit tcp any host 203.0.113.1 eq 443  ; Web Sunucusu HTTPS
access-list 101 permit udp any host 203.0.113.1 eq 53   ; DNS sorguları
access-list 101 permit icmp any any echo-reply        ; Ping cevapları
access-list 101 deny ip any any log                   ; Gerisi yasak
```

**Akademik Gerekçe:**  
Bu kural seti, **stateful firewall** mantığının stateless (ACL) versiyonudur. `established` anahtarı, sadece içeriden başlatılmış bağlantıların cevaplarını kabul eder. Bu, **SYN flood** ve benzeri DoS saldırılarına karşı ilk savunma hattıdır.

---

## 4. ACL Doğrulama ve Test Senaryoları

### 4.1 Beklenen Sonuçlar

| Test # | Kaynak | Hedef | Beklenen Sonuç | Açıklama |
|--------|--------|-------|----------------|----------|
| 1 | PC-Muhasebe (10.10.20.10) | Web Sunucu (10.10.10.10:80) | ✅ Başarılı | İzinli servis |
| 2 | PC-Muhasebe (10.10.20.10) | App Sunucu (10.10.10.20:8080) | ✅ Başarılı | İzinli servis |
| 3 | PC-Normal (10.10.30.10) | Web Sunucu (10.10.10.10:80) | ✅ Başarılı | İzinli servis |
| 4 | PC-Normal (10.10.30.10) | Muhasebe PC (10.10.20.10) | ❌ Engellendi | ACL 130 deny |
| 5 | PC-Misafir (10.10.40.10) | Web Sunucu (10.10.10.10:80) | ❌ Engellendi | ACL 120 deny |
| 6 | PC-Misafir (10.10.40.10) | 8.8.8.8 (Google DNS) | ✅ Başarılı | Internet çıkışı |
| 7 | PC-Normal (10.10.30.10) | 8.8.8.8 | ✅ Başarılı | Internet çıkışı |
| 8 | Internet (rastgele IP) | Muhasebe PC (10.10.20.10) | ❌ Engellendi | ACL 101 + NAT |
| 9 | PC-Muhasebe (10.10.20.10) | Misafir PC (10.10.40.10) | ❌ Engellendi | ACL 140 deny |

---

## 5. Akademik Çıkarımlar

### 5.1 OSI Modeli ile İlişki
ACL'ler **Katman 3 (Ağ Katmanı)** ve **Katman 4 (Taşıma Katmanı)** üzerinde çalışır. IP adresleri (L3) ve port numaraları (L4) kullanılarak trafik filtrelenir. Bu, ağın mantıksal yapısının korunmasını sağlar ve fiziksel konumdan bağımsız olarak güvenlik politikaları uygulanabilir.

### 5.2 Performans ve Güvenlik Dengesi
Her VLAN için ayrı ACL tanımlanması, **"distributed security"** yaklaşımına uygundur. ACL'lerin SVI'lere inbound olarak uygulanması, trafiğin gereksiz yere yönlendirilmeden önce filtrelenmesini sağlar ve switch CPU'sunu korur.

### 5.3 Ölçeklenebilirlik
ACL numaraları (`110`, `120`, `130`, `140`) ve isimlendirilmiş ACL'ler (`access-list extended ...`) gelecekte yeni VLAN'lar eklendiğinde kolayca genişletilebilir. Örneğin, yeni bir "Ar-Ge" departmanı için `150` numaralı ACL tanımlanabilir.
