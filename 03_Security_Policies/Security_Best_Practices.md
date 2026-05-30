# Güvenlik En İyi Uygulamaları ve Öneriler

## Proje: KOBİ Heterojen LAN Tasarımı

---

## 1. Genel Güvenlik Prensipleri

Bu tasarım, aşağıdaki uluslararası güvenlik standartları ve prensiplerine dayanmaktadır:

- **ISO/IEC 27001**: Bilgi güvenliği yönetim sistemi prensipleri
- **NIST Cybersecurity Framework**: Kimliklendirme, Koruma, Algılama, Yanıt, Kurtarma
- **CIS Controls**: Center for Internet Security kontrol listesi
- **Zero Trust Architecture**: "Asla güven, her zaman doğrula"

---

## 2. Cihaz Yönetimi Güvenliği

### 2.1 Parola Politikası
Tüm cihazlarda aşağıdaki parola standartları uygulanmıştır:

| Cihaz | Erişim Modu | Parola | Şifreleme |
|-------|-------------|--------|-----------|
| Tüm Cihazlar | Console | `KobiCons2024!` | `service password-encryption` |
| Tüm Cihazlar | VTY (Telnet/SSH) | `KobiVTY2024!` | `service password-encryption` |
| Tüm Cihazlar | Privileged (Enable) | `KobiEnable2024!` | `enable secret` (MD5 hash) |

**Öneri:** Üretim ortamında parolaların düzenli olarak (90 günde bir) değiştirilmesi ve bir parola yöneticisi kullanılması gerekir.

### 2.2 SSH Kullanımı
Telnet yerine SSH kullanılması önerilir (VTY hatlarında `transport input ssh`):

```
ip domain-name kobi.local
crypto key generate rsa modulus 2048
line vty 0 15
 transport input ssh
```

**Not:** Packet Tracer'da SSH sınırlı desteklenebilir. Alternatif olarak console erişimi veya Telnet kullanılabilir.

### 2.3 Yönetim VLAN'ı (VLAN 99)
Ağ cihazlarının yönetimi için ayrılmış VLAN (`10.10.99.0/24`) kullanılmıştır. Bu, yönetim trafiğini kullanıcı trafiğinden izole eder.

---

## 3. Ağ İzleme ve Loglama

### 3.1 Syslog Önerisi
Gerçek bir üretim ortamında tüm cihazlar bir syslog sunucusuna log göndermelidir:

```
logging 10.10.10.50           ; Syslog sunucusu IP'si
logging trap informational
service timestamps log datetime msec
```

### 3.2 ACL Loglama
Tüm deny kurallarında `log` anahtarı kullanılmıştır. Bu, engellenen trafiklerin izlenmesini sağlar:

```
access-list 120 deny ip any any log
```

**Önemli:** `log` anahtarı, CPU kullanımını artırabilir. Yoğun trafik ortamlarında dikkatli kullanılmalıdır.

---

## 4. NAT ve Public IP Güvenliği

### 4.1 PAT (Port Address Translation) Avantajları
- **IP Masquerading**: İç ağdaki tüm cihazlar tek bir public IP üzerinden internete çıkar.
- **Gizlilik**: Dışarıdan iç ağdaki cihazların IP'leri görünmez.
- **Güvenlik**: Dışarıdan gelen bağlantı istekleri (unsolicited) NAT tablosunda olmadığı için reddedilir.

### 4.2 Statik NAT / Port Forwarding Riski
Web sunucusuna dışarıdan erişim gerekiyorsa, sadece gerekli portlar açılmalıdır:

```
ip nat inside source static tcp 10.10.10.10 80 203.0.113.1 80
```

**Risk:** Port forwarding, iç ağı dışarıya açar. Bu nedenle sunucu üzerinde güvenlik yamaları ve WAF (Web Application Firewall) uygulanmalıdır.

---

## 5. Yedekleme ve Kurtarma

### 5.1 Konfigürasyon Yedekleme
Cihaz konfigürasyonları düzenli olarak yedeklenmelidir:

```
copy running-config tftp:
copy running-config startup-config
```

### 5.2 Konfigürasyon Değişiklik Yönetimi
- `archive` özelliği ile otomatik yedekleme
- `configuration replace` ile hızlı geri dönüş

---

## 6. Fiziksel Güvenlik

### 6.1 Cihaz Yerleşimi
- **Data Center / Server Odası**: Sunucular ve core switch'ler kilitli bir odada bulunmalıdır.
- **Patch Panel ve Rack**: Düzenli kablo yönetimi, hatalı bağlantıları azaltır.
- **UPS (Uninterruptible Power Supply)**: Elektrik kesintisine karşı koruma.

### 6.2 Port Fiziksel Güvenliği
- Kullanılmayan portlar kapatılmalıdır.
- Açık portlar etiketlenmelidir.
- Public alanlardaki portlar (misafir alanları) ayrı VLAN'da olmalıdır.

---

## 7. Kablosuz Ağ Güvenliği (Genişletme)

Eğer KOBİ'de kablosuz ağ (WiFi) eklenecekse:

- **SSID Ayrımı**: Kurumsal WiFi ve Misafir WiFi ayrı SSID'lerde olmalıdır.
- **WPA3 / WPA2-Enterprise**: En az WPA2-Enterprise ile 802.1X kimlik doğrulama.
- **Wireless VLAN Mapping**: Her SSID farklı VLAN'a map edilmelidir.

---

## 8. Güvenlik Test ve Denetimleri

### 8.1 Düzenli Testler
| Test Türü | Sıklık | Amaç |
|-----------|--------|------|
| Port Tarama (Nmap) | Aylık | Açık portları tespit etme |
| VLAN Hopping Testi | 3 Aylık | VLAN izolasyonunu doğrulama |
| DHCP Snooping Doğrulama | 3 Aylık | Rogue DHCP kontrolü |
| ARP Tablosu İnceleme | Aylık | ARP spoofing belirtileri |
| ACL Etkinlik Denetimi | 6 Aylık | Gereksiz kuralları temizleme |

### 8.2 Penetrasyon Testi (Pentest)
Yılda bir kez dışarıdan profesyonel bir penetrasyon testi yapılması önerilir.

---

## 9. Güvenlik Katmanları Özeti (Defense in Depth)

```
+-------------------------------------------------------------+
|                 DEFENSE IN DEPTH (DERINLIGINE SAVUNMA)       |
+-------------------------------------------------------------+
| Katman 7 | Uygulama: Web sunucusu HTML, DNS kayıtları      |
| Katman 4 | Transport: TCP/UDP port filtreleme (ACL)       |
| Katman 3 | Ağ: Inter-VLAN routing, ACL, NAT, Static Routes|
| Katman 2 | Veri Bağlantı: VLAN, Port Security, DAI, DHCP  |
|          |               Snooping, STP Guard, Native VLAN |
| Katman 1 | Fiziksel: Kilitli oda, UPS, port kapatma     |
+-------------------------------------------------------------+
```

Her katman, bir önceki katmanın başarısız olması durumunda ikinci bir savunma hattı oluşturur.

---

## 10. Sonuç ve Öneriler

Bu KOBİ LAN tasarımı, **"güvenlik sadece bir ürün değil, süreçtir"** anlayışına dayanmaktadır. Teknik önlemler (ACL, VLAN, Port Security) kadar, politikaların (parola değiştirme, fiziksel güvenlik, düzenli denetimler) de uygulanması gerekir.

**Anahtar Başarı Faktörleri:**
1. **Dokümantasyon**: Tüm değişiklikler kaydedilmelidir.
2. **Eğitim**: Kullanıcılar sosyal mühendislik saldırılarına karşı eğitilmelidir.
3. **Güncelleme**: Cihaz yazılımları (IOS) düzenli olarak yamalanmalıdır.
4. **İzleme**: Ağ trafiği anomali algılama sistemleri (IDS/IPS) düşünülmelidir.
