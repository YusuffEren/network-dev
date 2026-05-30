# Sunum Videosu Senaryosu ve Rehberi

## Proje: KOBİ Heterojen LAN Tasarımı

**Maksimum Süre:** 5 Dakika

---

## 1. Genel Yapı (5 Dakikalık Zaman Planı)

| Bölüm | Süre | İçerik |
|-------|------|--------|
| **Giriş** | 0:00 - 0:30 | Proje amacı, kapsam ve senaryo tanıtımı |
| **Topoloji Tanıtımı** | 0:30 - 1:15 | Cihazlar, VLAN'lar, IP şema, bağlantı şeması |
| **OSI Modeli Analizi** | 1:15 - 2:15 | Her katmanda uygulanan güvenlik önlemleri |
| **Canlı Demo** | 2:15 - 4:00 | Ekran kaydı üzerinden çalışan sistem demosu |
| **Sonuç ve Değerlendirme** | 4:00 - 4:45 | Güçlü yönler, öğrenilenler, akademik çıkarımlar |
| **Kapanış** | 4:45 - 5:00 | Teşekkür ve soru-cevap |

---

## 2. Sunum Senaryosu (Detaylı Metin)

### 2.1 Giriş (0:00 - 0:30)

**[Ekranda: Proje başlığı ve isim bilgileri]**

> "Merhaba, bu sunumda [Adınız] olarak, bitirme projem olan 'KOBİ Heterojen LAN Tasarımı ve Güvenlik Projesi'ni sunuyorum. Projenin temel amacı, farklı güvenlik seviyelerine sahip kullanıcı gruplarını barındıran bir KOBİ için, servis sürekliliği ve veri güvenliği prensiplerine dayalı bir ağ hiyerarşisi kurgulamaktır. Tasarımımızda OSI Referans Modeli'nin her katmanında güvenlik stratejileri geliştirilmiştir."

---

### 2.2 Topoloji Tanıtımı (0:30 - 1:15)

**[Ekranda: Packet Tracer topolojisi veya logical network diagram]**

> "Tasarımımızda iki router, bir Layer 3 core switch, iki access switch, dört sunucu ve yirmi kullanıcı istemcisi bulunmaktadır. Cihazlarımız şu şekilde konumlandırılmıştır: Router0, edge router olarak internet çıkışını ve NAT işlemlerini yönetir. Switch0, Layer 3 core switch olarak inter-VLAN routing'i üstlenir. Switch1, muhasebe ve normal kullanıcıları; Switch2 ise sunucuları ve misafir kullanıcıları bağlar."

> "IP adresleme şemamızda RFC 1918 A sınıfı blok olan on-on-x-x-yirmidört kullanılmıştır. Sunucular on-ten-ten sıfır, muhasebe yirmi, normal kullanıcılar otuz, misafirler kırk ve yönetim doksandokuz subnetlerinde yer almaktadır."

**[Ekranda: IP şema tablosu]**

---

### 2.3 OSI Modeli Analizi (1:15 - 2:15)

**[Ekranda: OSI katmanları ve karşılık gelen teknolojiler tablosu]**

> "OSI Modeli'nin katmanlarına göre güvenlik önlemlerimizi inceleyelim:"

> **Katman 2:** VLAN segmentasyonu ile departmanları mantıksal olarak ayırdık. Port security ile her porta sadece bir cihaz bağlanmasını sağladık. DHCP snooping ile sahte DHCP sunucularını engelledik. Dynamic ARP Inspection ile ARP zehirlenmesi saldırılarını önledik. Spanning tree guard ile ağ topolojisinin manipüle edilmesini engelledik.

> **Katman 3:** Layer 3 switch üzerinde inter-VLAN routing yaptık. Her VLAN için access control lists, yani ACL'ler tanımladık. Misafirler sadece internete çıkabilir, muhasebeye erişemez. Normal kullanıcılar muhasebe verilerine erişemez. NAT overload ile tüm iç ağı tek bir public IP üzerinden internete taşıdık.

> **Katman 7:** Web sunucumuz üzerinde 'KOBİ Intranet Portalı' çalışmaktadır. Bu, uygulama katmanının da aktif olduğunu gösterir.

---

### 2.4 Canlı Demo (2:15 - 4:00)

**[Ekranda: Packet Tracer simülasyon penceresi]**

#### Demo 1: Web Sunucusuna Erişim (Katman 7 Doğrulama)

> "Şimdi canlı demo'ya geçiyoruz. Normal kullanıcı PC'sinden web sunucumuza erişelim."

**[Eylem: PC'nin Desktop -> Web Browser'ını açın, adres çubuğuna `10.10.10.10` yazın, Enter'a basın]**

> "Gördüğünüz gibi, KOBİ Intranet Portalı sayfası açıldı. Bu, hem VLAN otuz'dan VLAN on'a routing'in çalıştığını, hem de HTTP servisinin katman yedi'de aktif olduğunu gösterir."

**[Ekranda: "KOBİ Intranet Portalı" HTML sayfası görünür]**

---

#### Demo 2: VLAN İzolasyonu (ACL Doğrulama)

> "Şimdi misafir PC'sinden muhasebe PC'sine ping atmayı deneyelim. Erişim ACL tarafından engellenmelidir."

**[Eylem: Misafir PC -> Desktop -> Command Prompt]
[Yazın: `ping 10.10.20.10`]
[Enter]**

> "Gördüğünüz gibi, ping istekleri zaman aşımına uğruyor. Çünkü misafir VLAN'ından muhasebe VLAN'ına erişim, ACL yüz-yirmi tarafından engellenmiştir. Bu, kurumsal kaynakların izole edilmesini sağlar."

**[Ekranda: Request timed out mesajları]**

---

#### Demo 3: İzinli Erişim (Muhasebe -> Web Sunucu)

> "Şimdi muhasebe PC'sinden web sunucusuna ping atalım. Bu erişim izinlidir."

**[Eylem: Muhasebe PC -> Command Prompt]
[Yazın: `ping 10.10.10.10`]
[Enter]**

> "Ping başarılı! Çünkü ACL yüz-kırk, muhasebeden web sunucusuna erişime izin vermektedir."

**[Ekranda: Reply from 10.10.10.10 mesajları]**

---

#### Demo 4: Internet Çıkışı (NAT Doğrulama)

> "Son olarak, normal kullanıcı PC'sinden internete ping atalım."

**[Eylem: Normal PC -> Command Prompt]
[Yazın: `ping 8.8.8.8`]
[Enter]**

> "Ping başarılı! Bu, NAT overload'ın çalıştığını ve internet çıkışının aktif olduğunu gösterir."

**[Ekranda: Reply from 8.8.8.8 mesajları]**

---

### 2.5 Sonuç ve Değerlendirme (4:00 - 4:45)

**[Ekranda: Tasarımın güçlü yönleri listesi]**

> "Sonuç olarak, tasarımımız şu güçlü yönleri barındırmaktadır: Birinci, ölçeklenebilirlik - on-on-x-x / onaltı bloğu yeni departman ve şubeler için kolayca genişletilebilir. İkinci, akademik bütünlük - OSI modelinin her katmanında teknoloji seçimleri gerekçelendirilmiştir. Üçüncü, gerçek dünya uyumu - Layer 3 switch, DHCP snooping, DAI gibi modern teknolojiler kullanılmıştır."

> "Karşılaştığımız zorluklardan biri, farklı VLAN'lardaki DHCP istemcilerine IP dağıtımıydı. Bunu `ip helper-address` komutuyla çözdük."

---

### 2.6 Kapanış (4:45 - 5:00)

> "Sunumumu burada noktalıyorum. Dinlediğiniz için teşekkür ederim. Sorularınız varsa memnuniyetle yanıtlarım."

**[Ekranda: Teşekkürler ve iletişim bilgileri]**

---

## 3. Demo Kontrol Listesi (Demo_Checklist.md)

Sunumdan önce aşağıdaki testleri mutlaka yapın:

### 3.1 Bağlantı Testleri (Ping)

| Test | Kaynak | Hedef | Beklenen Sonuç | Durum |
|------|--------|-------|----------------|-------|
| 1 | Normal PC (10.10.30.10) | Web Sunucu (10.10.10.10) | Reply | [ ] |
| 2 | Muhasebe PC (10.10.20.10) | Web Sunucu (10.10.10.10) | Reply | [ ] |
| 3 | Misafir PC (10.10.40.10) | Web Sunucu (10.10.10.10) | Timeout | [ ] |
| 4 | Normal PC (10.10.30.10) | Muhasebe PC (10.10.20.10) | Timeout | [ ] |
| 5 | Misafir PC (10.10.40.10) | Muhasebe PC (10.10.20.10) | Timeout | [ ] |
| 6 | Normal PC (10.10.30.10) | 8.8.8.8 (Google DNS) | Reply | [ ] |
| 7 | Muhasebe PC (10.10.20.10) | 8.8.8.8 | Reply | [ ] |
| 8 | Misafir PC (10.10.40.10) | 8.8.8.8 | Reply | [ ] |

### 3.2 Servis Testleri

| Test | Kaynak | Hedef/Servis | Beklenen Sonuç | Durum |
|------|--------|--------------|----------------|-------|
| 9 | Normal PC | http://10.10.10.10 | KOBİ Intranet Portalı görünür | [ ] |
| 10 | Muhasebe PC | http://10.10.10.10 | KOBİ Intranet Portalı görünür | [ ] |
| 11 | Misafir PC | http://10.10.10.10 | Sayfa yüklenemez / Timeout | [ ] |
| 12 | Herhangi PC | nslookup web.kobi.local | 10.10.10.10 döner | [ ] |
| 13 | DHCP Client PC | ipconfig (Windows) veya ifconfig | 10.10.x.x IP alır | [ ] |

### 3.3 Güvenlik Testleri

| Test | Kaynak | Eylem | Beklenen Sonuç | Durum |
|------|--------|-------|----------------|-------|
| 14 | Switch1 F0/1 | Farklı MAC adresli cihaz bağla | Port shutdown (turuncu LED) | [ ] |
| 15 | Misafir PC | `tracert 10.10.20.10` | İlk hop sonrası timeout | [ ] |
| 16 | Router0 | `show ip nat translations` | NAT kayıtları görünür | [ ] |

### 3.4 Komut Doğrulama (Switch0)

| Komut | Beklenen Çıktı | Durum |
|-------|----------------|-------|
| `show vlan brief` | VLAN 10,20,30,40,99 listelenir | [ ] |
| `show ip route` | Tüm subnetler connected/static olarak görünür | [ ] |
| `show ip access-lists` | ACL 110,120,130,140 listelenir | [ ] |
| `show port-security` | Her portta 1 secure MAC görünür | [ ] |
| `show ip dhcp snooping` | VLAN'lar ve trusted portlar görünür | [ ] |

---

## 4. Sunum Teknik Notları

### 4.1 Ekran Kaydı Ayarları
- **Çözünürlük:** 1920x1080 (Full HD) önerilir.
- **Yakınlaştırma:** Packet Tracer'da fontları büyütmek için `Ctrl + +` kullanın.
- **Fare İmleci:** Büyük ve renkli bir imleç kullanın (Windows Ayarları -> Erişilebilirlik).

### 4.2 Ses ve Anlatım
- **Konuşma Hızı:** Normalden biraz yavaş, net ve anlaşılır.
- **Terimler:** Teknik terimleri (VLAN, ACL, NAT) açıklayın.
- **Arka Plan:** Sessiz bir ortamda kaydedin.

### 4.3 Yedekleme
- Sunum öncesi Packet Tracer dosyasını (`KobiLan_L3_Topology.pkt`) yedekleyin.
- Eğer simülasyon çökerse, kaydedilmiş konfigürasyonlardan hızlıca yeniden oluşturun.

---

## 5. Sık Sorulan Sorular ve Yanıtları (SSS)

**S: Neden Layer 3 switch kullandınız, router-on-a-stick olmaz mıydı?**
**C:** Router-on-a-stick, tek bir fiziksel interface üzerinden subinterface'ler kullanır. Bu, trunk bandwith'ini daraltır ve router CPU'sunu yorar. Layer 3 switch, donanımsal (ASIC tabanlı) routing yapar ve çok daha yüksek throughput sağlar. Modern ağlarda L3 switch standarttır.

**S: Misafir ağını neden tamamen izole ettiniz?**
**C:** Misafir kullanıcılar, güvenlik seviyesi bilinmeyen cihazlar kullanır. BYOD (Bring Your Own Device) politikaları gereği, bu cihazlar kurumsal kaynaklara erişememelidir. Aksi halde malware veya virüsler kurumsal ağa sıçrayabilir.

**S: DHCP sunucusunu niye ayrı bir makine olarak koydunuz?**
**C:** DHCP, kritik bir altyapı servisidir. Router üzerinde DHCP pool kullanmak pratik olsa da, servis izolasyonu açısından ayrı bir sunucu daha gerçekçi ve yönetilebilirdir. Ayrıca, DHCP veritabanının yedeklenmesi ve loglanması daha kolaydır.

---

**Başarılar!**
