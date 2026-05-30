# Demo Kontrol Listesi ve Test Senaryoları

## Proje: KOBİ Heterojen LAN Tasarımı

**Kullanım:** Sunum videosu çekilmeden önce tüm testleri tamamlayın ve kutucukları işaretleyin.

---

## 1. Bağlantı Testleri (Ping)

| No | Test Adı | Kaynak | Hedef | Beklenen Sonuç | Durum |
|----|----------|--------|-------|----------------|-------|
| 1 | Normal -> Web Sunucu | PC-Normal (VLAN30) | 10.10.10.10 | ✅ Reply | [ ] |
| 2 | Muhasebe -> Web Sunucu | PC-Muhasebe (VLAN20) | 10.10.10.10 | ✅ Reply | [ ] |
| 3 | Misafir -> Web Sunucu | PC-Misafir (VLAN40) | 10.10.10.10 | ❌ Timeout | [ ] |
| 4 | Normal -> Muhasebe | PC-Normal (VLAN30) | 10.10.20.10 | ❌ Timeout | [ ] |
| 4b | Muhasebe -> Normal | PC-Muhasebe (VLAN20) | 10.10.30.10 | ❌ Timeout | [ ] |
| 5 | Misafir -> Muhasebe | PC-Misafir (VLAN40) | 10.10.20.10 | ❌ Timeout | [ ] |
| 6 | Normal -> Internet | PC-Normal (VLAN30) | 8.8.8.8 | ✅ Reply | [ ] |
| 7 | Muhasebe -> Internet | PC-Muhasebe (VLAN20) | 8.8.8.8 | ✅ Reply | [ ] |
| 8 | Misafir -> Internet | PC-Misafir (VLAN40) | 8.8.8.8 | ✅ Reply | [ ] |
| 9 | Yönetim -> Sunucu | PC-Yonetim (VLAN99) | 10.10.10.10 | ✅ Reply | [ ] |
| 10 | Web Sunucu -> Internet | Server0 (VLAN10) | 8.8.8.8 | ✅ Reply | [ ] |

---

## 2. Servis ve Uygulama Testleri (Layer 7)

| No | Test Adı | Kaynak | Hedef/Servis | Beklenen Sonuç | Durum |
|----|----------|--------|--------------|----------------|-------|
| 11 | HTTP Erişimi (Normal) | PC-Normal | http://10.10.10.10 | KOBİ Intranet Portalı görünür | [ ] |
| 12 | HTTP Erişimi (Muhasebe) | PC-Muhasebe | http://10.10.10.10 | KOBİ Intranet Portalı görünür | [ ] |
| 13 | HTTP Erişimi (Misafir) | PC-Misafir | http://10.10.10.10 | Sayfa yüklenemez / Timeout | [ ] |
| 14 | DNS Çözümleme (iç) | Herhangi PC | nslookup web.kobi.local | 10.10.10.10 döner | [ ] |
| 15 | DNS Çözümleme (dış) | Herhangi PC | nslookup google.com | IP adresi döner | [ ] |
| 16 | DHCP Otomatik IP | PC-Normal | ipconfig / ifconfig | 10.10.30.x IP alır | [ ] |
| 17 | DHCP Otomatik IP | PC-Muhasebe | ipconfig / ifconfig | 10.10.20.x IP alır | [ ] |
| 18 | DHCP Otomatik IP | PC-Misafir | ipconfig / ifconfig | 10.10.40.x IP alır | [ ] |

---

## 3. Güvenlik Testleri (L2 & L3)

| No | Test Adı | Kaynak | Eylem | Beklenen Sonuç | Durum |
|----|----------|--------|-------|----------------|-------|
| 19 | Port Security Testi | Switch1 F0/1 | Farklı MAC'li cihaz bağla | Port shutdown (turuncu LED) | [ ] |
| 20 | VLAN Hopping Testi | PC-Misafir | `ping 10.10.20.10` | İlk hop sonrası timeout | [ ] |
| 21 | ACL Log Kontrolü | Switch0 | `show ip access-lists` | Engelleme sayıcıları artar | [ ] |
| 22 | NAT Doğrulama | Router0 | `show ip nat translations` | Aktif çeviri kayıtları var | [ ] |
| 23 | Inter-VLAN Routing | Switch0 | `show ip route` | Tüm subnetler connected/static | [ ] |

---

## 4. Cihaz Durum Kontrolü

| Cihaz | Kontrol Komutu | Beklenen Çıktı | Durum |
|-------|---------------|----------------|-------|
| Router0 | `show ip interface brief` | Tüm interfaceler UP/UP | [ ] |
| Router0 | `show ip route` | Statik route'lar ve default route görünür | [ ] |
| Router0 | `show ip nat translations` | Inside/Outside çevirileri aktif | [ ] |
| Switch0 | `show vlan brief` | VLAN 10,20,30,40,99 listelenir | [ ] |
| Switch0 | `show ip interface brief` | Tüm SVI'ler UP | [ ] |
| Switch0 | `show ip route` | Connected ve static route'lar | [ ] |
| Switch0 | `show ip access-lists` | ACL 110,120,130,140 listelenir | [ ] |
| Switch1 | `show vlan brief` | VLAN 20,30,10,99 listelenir | [ ] |
| Switch1 | `show port-security` | Her portta 1 secure MAC | [ ] |
| Switch2 | `show vlan brief` | VLAN 10,40,99 listelenir | [ ] |
| Switch2 | `show port-security` | Her portta 1 secure MAC | [ ] |

---

## 5. Sunum Öncesi Son Kontrol

| Adım | Açıklama | Durum |
|------|----------|-------|
| 1 | Packet Tracer dosyası kaydedildi (`KobiLan_L3_Topology.pkt`) | [ ] |
| 2 | Tüm cihazlar çalışır durumda (yeşil LED'ler) | [ ] |
| 3 | Web sunucusu HTML içeriği doğru | [ ] |
| 4 | DNS kayıtları tanımlı | [ ] |
| 5 | DHCP havuzları aktif ve IP dağıtıyor | [ ] |
| 6 | Demo testleri tamamlandı | [ ] |
| 7 | Ekran kaydı yazılımı hazır (OBS, Camtasia vb.) | [ ] |
| 8 | Mikrofon test edildi | [ ] |
| 9 | Sunum senaryosu okundu | [ ] |
| 10 | Süre kontrolü yapıldı (max 5 dakika) | [ ] |

---

## 6. Hızlı Sorun Giderme

| Sorun | Olası Neden | Çözüm |
|-------|-------------|-------|
| PC IP almıyor | DHCP server kapalı / ip helper-address eksik | Server3'ü kontrol et, Switch0 SVI'lerinde `ip helper-address 10.10.10.40` var mı? |
| Ping çalışmıyor | ACL engelliyor / Gateway yanlış | `show ip access-lists` ile kontrol et, Gateway IP'leri doğrula |
| Web sayfası açılmıyor | HTTP servisi kapalı / yanlış IP | Server0'da HTTP service ON mu? IP 10.10.10.10 mi? |
| NAT çalışmıyor | NAT inside/outside tanımlanmamış | Router0'da `show ip nat statistics` kontrol et |
| Port shutdown oldu | Port Security violation | `no shutdown` ile portu aç, sonra `switchport port-security mac-address sticky` ile MAC öğren |
| Trunk çalışmıyor | VLAN listesi yanlış | `show interfaces trunk` ile allowed VLAN'ları kontrol et |

---

**Not:** Tüm kutucukları işaretledikten sonra sunum videosunu çekebilirsiniz. Başarılar!
