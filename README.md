# One More Box! 0.36

**4 • Soğuk** kar tanesi işaretli 8 kg kolidir. Temel ücret 150 TL. En az %80 sağlamlıkla rota süresinde teslim edilen her soğuk koliye 100 TL eklenir. Süre direksiyona geçince başlar. Mahalle ve Ekspres 14 sn, Slalom 20 sn, Sahil 38 sn, Liman 36 sn, Orman 44 sn. Pazar durakları için toplam sürüş sınırları 12, 24 ve 36 saniyedir.

F1 veya oyun sırasında gamepad Back ile rehberi aç. Yükleme, kayış, sürüş, rota primleri ve kariyer bölümleri arasında sol ve sağ tuşlarla geç. Rehber açıkken süre durur ve atadığın kontroller görünür.

Oyun kumandasında titreşim şiddeti ve çubuk ölü bölgesi F2 ayarlarında değişir. Kayış bağlandığında, koptuğunda ve çarpışmalarda destekleyen kumandalar titreşir. Ana menüde Esc veya gamepad B ile çıkış onayını aç. Mola ekranında B (gamepad Y) ile işi bırakmadan önce onay ver.

**Günün işi** ana menüde J veya gamepad LB + Y ile açılır. Aynı kısayolla önceki moda dön. Sabit hava ve yükle rotanın tüm hedeflerini hasarsız tamamla. Profil başına UTC gününde bir kez 250 TL ek prim kazanırsın. Tekrar oynadığında normal ödemeler sürer. Tarih cihaz saatinden alınır, internet gerekmez.

Ana menüde P veya gamepad yön tuşu aşağıyla üç kariyerden birini seç. İlk profil mevcut `delivery.cfg` dosyasını kullanır. İkinci ve üçüncü profiller `delivery-2.cfg` ve `delivery-3.cfg` dosyalarına kaydedilir. Yeni profil başlangıçta klavye, dil ve ekran ayarlarını devralır. Sonraki değişiklikler ve kariyer ilerlemesi bağımsızdır. Oyun son seçilen profili hatırlar.

**F4** veya Ayarlar → Tuşları değiştir ile yükleme ve sürüş için 14 tuşu düzenle. Tuşun üzerine tıkla veya Enter ile seç. Yeni tuş zaten atanmışsa iki eylem yer değiştirir. F4 kaydeder, Esc iptal eder. Menü kısayolları sabittir.

F2 → Grafik kalitesi ile düşük, dengeli (varsayılan) veya yüksek seçilebilir. Düşük ayar yönlü gölgeleri ve MSAA’yı kapatır. Sabit dekorlar bölgelere göre gruplanır. Çizim çağrılarını görmek için oyunu `-- --preview-profile` ile çalıştır. `--unbatched` ekleyerek sabit kutu gruplamasını kapatabilir, `--low` veya `--high` ekleyerek grafik profillerini karşılaştırabilirsin.

**Pazar** rotasında üç koli yükle. Sol ve sağdaki turuncu alanlara sırayla tamamen gir ve birer saniye dur. Son koliyi yeşil alana park ederek teslim et. İnen koliler sonraki darbelerden etkilenmez. Tüm ödemeyi son durakta alırsın. Hasarsız teslimat primi 270 TL. Yolda yükü kaybedersen üç koliyle baştan deneyebilirsin.

Depoda yön oku kapıyı, koliyi veya kamyoneti gösterir. F veya gamepad sağ çubuğuna basınca bakışın hedefe döner. Fare ya da sağ çubukla yön verirsen yardım kesilir. İkinci koliyi almak için kapıya dönüp depoya yürü, ardından F ile koliye bak. Koliyi aldıktan sonra tekrar F ile kapıya yönel.

Her rota için kuru ve yağmurlu rekorlar ayrı tutulur. Yeni rekorunun konumu sürüş boyunca saniyede beş kez örneklenir. Sonraki denemede haritadaki mor halka o anki rekor konumunu gösterir. H veya gamepad yön tuşu aşağıyla açıp kapatabilirsin. On dakikayı geçen rekorlarda ve eski kayıtlarda yalnızca süre karşılaştırılır.

**Karma yük** serbest oyunda kullanılabilir. İlk koliyi bağladıktan sonra 1 / 2 / 3 veya gamepad sol / sağ ile sıradaki koli türünü seç. G veya Y ile depodan iste. En fazla üç kolinin ücretleri ve ağırlıkları toplanır. Kayış aşınmasını toplam ağırlık belirler. Kırılabilir koli varsa yükün tamamı iki kat hassastır. Vardiyada sipariş türü sabittir.

**Garaj → Atölye** bölümünü G ve ardından Tab ile aç (gamepad X ve ardından Y). Oklarla parçayı seç, Enter veya A ile fiyatı görüp ikinci kez basarak satın al. Esc veya B onaydan vazgeçer. Kayış (350 TL) aşınmayı yarıya indirir. Fren kiti (600 TL) fren kuvvetini %25 artırır. Amortisörler (900 TL) tümsek hasarını %25 azaltır, kalan hasar yukarı yuvarlanır. Parçalar kalıcıdır. Eski kayıtlar açılır. Fren kiti veya amortisör alınca kayıt sürümü 2 olur. Daha önceki oyun sürümleri bu biçimi yükleyemez.

Hedefe son 9 metrede rota haritası otomatik olarak tepeden park görünümüne geçer. Kamyonetin tamamını yeşil kutuya sok ve 0,8 saniye dur. Harita artık kırmızı veya sarı ışıkta ve slalom kapısının arkasındaki tümseklerde de fren uyarısı verir. Windows testlerinde altı rota da gerçek sürüş fiziğiyle tamamlanır.

Ana menüde ve molada **F3** ile Türkçe ve İngilizce arasında geçiş yapabilirsin. Press **F3** in the menu or while paused to change language. Moladan çıkarken gamepad B tuşunu basılı tutmak artık teslimatı sıfırlamaz.

Windows derlemesi, gerçek kayıttan yalıtılan `--ui-test` ile fare, klavye ve sanal gamepad akışını, ardından `--test` ile fizik ve kariyer kurallarını doğrular.

Sürüşte Tab veya gamepad yön tuşu yukarıyla rota haritasını açıp kapat. Ok kamyonetin yönünü, sarı çizgiler tümsekleri, damalı alan hedefi gösterir. Yaklaşan tümsek, gümrük veya park alanında hava koşullarına ve hıza bağlı fren uyarısı çıkar.

## Kariyer

Ana menüde veya mola ekranında Tab (gamepad yön tuşu yukarı) ile kariyer ekranına geç. Altı rotanın kuru ve yağmurlu zemin rekorları ile sekiz yerel başarım burada görünür. Eski kayıtlardan doğrulanabilen başarımlar otomatik açılır. Koli sayısı ve toplam gelir 0.21 ile birlikte kaydedilmeye başlar. Steam başarımları henüz bağlı değildir.

Otomatik testlerdeki PROFILE satırı ana iş parçacığının test boyunca ayırdığı toplam yönetilen belleği, süreyi ve ortak geometrileri gösterir. Bu sayı anlık RAM tüketimini ölçmez.

Orman rotasında viraj işaretlerini izle. Bariyerlerin içinde kalmak için virajdan önce yavaşla, çıkışta kamyoneti düzleştir. Hasarsız teslimat +240 TL getirir. Eski yağmurlu rota rekorları korunur.

Görev seçiminde T veya sol çubuğa basarak yağmuru aç. Islak zeminde daha erken fren yap. Yağmurda hasarsız teslimata fazladan 60 TL ödenir. Yağmurlu ve kuru zemin için sürüş rekorları ayrı tutulur.

Görev ekranı seçilen rotayı, araç boyasını, yükün türünü ve vardiyada istenen koli sayısını gösterir. Önizlemedeki koliler sefer başladığında kaldırılır.

## Vardiya

Ana menüde V veya sağ çubuğa basarak serbest oyunla vardiya arasında geçiş yap. Dokuz farklı sipariş üçlü gruplarda döner. İstenen sayıda koliyi en az %80 sağlamlıkla teslim et. Üç siparişi tamamladığında 300 TL ek prim kazanırsın. Başarısızlıkta sipariş sırası korunur. Serbest oyuna geçip vardiyana daha sonra dönebilirsin.

### Windows x64 paketi üretme

Godot 4.8 .NET, uygun Windows şablonları ve .NET 10 veya daha yeni uyumlu bir SDK ile proje klasöründen çalıştır.

    .\Export-Windows.ps1 -Godot 'C:\Godot\Godot_v4.8-stable_mono_win64_console.exe'

Betik proje sürümüne göre yeni bir klasör açar, oyunu kaynaktan dışa aktarır ve lisansları ekler. Paketlenmiş oyunun otomatik testleri başarılı olursa build altında ZIP ve konsolda SHA-256 özeti üretir. Önceki paketlerin üzerine yazmaz. ZIP içeriğini aynı klasöre çıkarıp OneMoreBox.exe dosyasını çalıştır. Kurulum betiğinin yüklediği editör kullanılıyorsa -Godot parametresini atlayabilirsin.

## Liman

Liman gece vardiyasında iki forklift geçişi var. Sarıda yavaşla ve kırmızıda dur çizgisinin gerisinde bekle. Yeşilde geç. Kırmızıda 1,5 m/sn üzerindeki bir müdahale primi iptal eder. Hasarsız ve ihlalsiz teslimat +210 TL getirir.

## Türkçe / English

**English** — Open **F2 Ayarlar / Settings**, change **Dil / Language** to English and press Enter. Select cargo with 1–3 and a job with the arrow keys. Press Enter to start. Use WASD to walk, E to carry or release, Q to strap a settled box and G to request another. Press E near the loaded truck to drive. Slow down with Shift, brake with Space and park fully inside the green bay.

Türkçe varsayılan dildir. F2 ile ayarlara girip Dil / Language satırından dili değiştirebilirsin. Seçim kayıt dosyasına yazılır.

## Teslimat özeti

Sefer sonunda yükleme ve sürüş süreleri, brüt ücret, hasar kesintisi, prim ve bakiye gösterilir. Koli düşerse R (gamepad Y) ile kamyoneti aynı yükle başlangıç konumuna getir. Kayışı düzenleyip yeniden yola çıkabilirsin. Tamamlanmış bir seferde tekrar ödeme verilmez. Enter (gamepad A) ile görev seçimine dön.

## Ayarlar

Ana menüde veya molada F2 (gamepad Back) ile ayarlara gir. Yön tuşlarıyla değiştir, Enter veya A ile kaydet. Ses, bakış hassasiyeti, yaya görüş açısı, ters dikey bakış, tam ekran ve kare sınırı kaydedilir. F11 oyun sırasında da kullanılabilir.

## Sürüş ve park

Yol kenarına sürtünürsen kamyonet bariyer boyunca kayar. Bariyere doğru hızın 1,5 m/sn üzerindeyse koliler hasar alır. Park için kamyonetin dört köşesini de yeşil alana getir ve 0,8 saniye dur. C ile seçilen kaput kamerası geri giderken kasaya döner.

## Yükleme rehberi

Kasaya yaklaşırken kolinin izdüşümünü takip et. Kırmızı çerçeve veya kırmızı nişangâh hatalı konumu gösterir. Mesajı izleyip koliyi düzelt. Yeşilde koliyi bırak ve dengelenmesini bekle. Kenardan taşan, ön bölmedeki yüke giren veya hâlâ dönen kolileri bağlayamazsın.

## Garaj

Görev menüsünde G veya gamepad X ile garaja gir. Oklarla renkleri dene, Enter veya A ile uygula. Esc veya B ile değişiklik yapmadan dön. Bal sarısı başlangıç rengidir. Mercan, okyanus, nane, mor gece ve grafit sırasıyla 1, 3, 6, 10 ve 15 kusursuz teslimatta ücretsiz açılır.

## Kayıt kurtarma

Windows kayıt klasörü `%APPDATA%\Godot\app_userdata\One More Box!`. Oyun açılışta önce delivery.cfg dosyasını denetler. Geçersizse sırasıyla tamamlanmış geçici kayıt ve yedek denenir. Kurtarma başarılı olduğunda eski dosya .invalid- ile başlayan benzersiz bir son ekle korunur. Desteklenmeyen yeni bir kayıt sürümü veya kurtarılamayan kayıt varsa otomatik kayıt ve satın alma kapatılır. Eski 0.4 kayıtları desteklenir.

Kasaya bıraktığın koli durunca Q ile bağla. G (gamepad Y) ilk koliyi ön bölmeye sabitler ve depoya aynı türden yeni bir koli getirir. Depoya dönüp onu da yükle. Tek seferde üç koli taşıyabilirsin. İstediğin yükle yola çıkmak için yeni koli istemeden E kullan.

Taban ücret ve kayışı yıpratan toplam ağırlık koli sayısıyla çarpılır. Görev primi sefer başına bir kez ödenir. Ön bölmedeki yükler sabittir. Son koli düşerse siparişin tamamı kaybedilir. Hasar tüm siparişin ücretini etkiler.

Solda hız ve kalan mesafe, ortada görev ve prim durumu, sağda yük ile kayış sağlamlığı görünür. Tümseğe son 10 metrede hız 15 km/sa üstündeyse hız göstergesi kırmızıya döner. Park ederken ortadaki çubuk dolana kadar dur.

Ana menüde veya molada M tuşuyla ya da ses düğmesiyle ses düzeyini değiştir. %100 sonrasında ses kapanır. Tercihin kariyer kaydında saklanır. Motor sesi sürüş hızına bağlıdır. Ses efektleri oyun içinde üretilir.

## Gamepad

Menüde LB/RB ile koli, yön tuşlarıyla görev seç. Y ile güçlü kayış al. A ile başla. Sol çubukla yürü, sağ çubukla bak. A koliyi alır, bırakır veya sürüşe geçirir. LB/RB taşıma mesafesini değiştirir. X basılıyken sağ çubuk koliyi döndürür. Kasa üzerinde duran yükü X ile bağla.

RT gaz, LT geri, sol çubuk direksiyon, A fren, LB yavaş sürüş, Y kamera. B basılıyken yeniden başlat. Start ile mola ver. Molada Y ile görev seçimine dön. Fiziksel kontrolcüyle doğrulama bekleniyor.

Başlangıç menüsünde fareyle veya 1–3 ile koliyi, oklarla görevi seç. Enter ile yüklemeye başla. Esc ile mola ver, B ile menüye dön. F11 tam ekranı değiştirir. Menüde F10 oyunu kapatır.

| Görev | Hasarsız teslimat primi |
| --- | --- |
| Mahalle | Standart ücret, süre sınırı yok |
| Ekspres | Direksiyona geçtikten sonra 14 saniye içinde parkı tamamlarsan +90 TL |
| Slalom | Sol, sağ, sol sırasındaki kapılardan doğru geçtiğin her biri için +45 TL |
| Liman | Gece vardiyasında ışık ihlali yapmadan ve yükü hasarsız getirirsen +210 TL |
| Orman | S virajlarında ve üç tümsekte hasar almadan teslim et, +240 TL |
| Sahil | 129 metrelik yolda turuncu gümrük alanında 1 saniye kesintisiz dur ve hasarsız teslim et, +170 TL |

Sahil rekoru için gümrük onayı ve hasarsız teslimat gerekir. Gümrüğü kaçırırsan geri dönüp onay alabilir veya temel ücretle devam edebilirsin.

Slalomda kamyonetin merkezini kapının ortasından en fazla 1,25 m uzakta tut. Kapı başına ilk geçiş sayılır. Prim kaçsa bile temel ücret geçerlidir. Rekorlar hasarsız sürüşlerde tutulur. Slalom rekoru için üç kapıyı da geç. Kayıt dosyasının önceki sürümü delivery.cfg.bak olarak korunur.

Windows paketinde build\OneMoreBox.exe dosyasını aç. Kaynaktan çalıştırmak için geliştirme bölümüne bak.

## İş seçimi ve kazanç

Koliyi ilk kez almadan önce sayı tuşlarıyla iş seç. R ile yeniden başlamak kazanç sağlamaz. Her tur yeni bir kayışla başlar.

| Tuş | Koli | Kütle | Tam ücret | Özellik |
| --- | --- | --- | --- | --- |
| 1 | Standart | 6 kg | 120 TL | Turuncu |
| 2 | Kırılabilir | 4 kg | 210 TL | Pembe, iki kat hasar |
| 3 | Ağır | 12 kg | 180 TL | Mavi, kayışı iki kat hızlı aşındırır |

Ücret, sağlamlık yüzdesine göre hesaplanıp tam TL'ye aşağı yuvarlanır. Düşen koli ödeme getirmez. Tümseklerde hız ve ağırlık kayışı aşındırır. Dayanıklılık sıfıra düşünce koli serbest kalır. Koliyi almadan önce U ile 350 TL karşılığında kalıcı güçlü kayış alabilirsin. Aşınmayı yaklaşık yarıya indirir. Bakiye ve yükseltme Godot user://delivery.cfg dosyasında saklanır.

Koli her turda 100 sağlamlık puanıyla başlar. Tümseğin tepesinden 15 km/sa üzerinde geçersen sınırı aştığın her km/sa için yukarı yuvarlanmış 1 puan kaybedersin. Kayışsız kayıp iki katına çıkar. Geri geçişler de sayılır. Bariyer çarpışmaları da hasar verir. Sıfır puanla teslimat tamamlanır ancak koli kullanılamaz olarak değerlendirilir.

## Test sürüşü
1. Fareyle koliye bak, E ile al. Yukarı bakarak kapıdan düz geç. Tekerlekle mesafeyi, sağ tuş ve yatay fareyle dönüşü ayarla.
2. Kasadaki yeşil yüzeyin üzerine E ile bırak. Durunca Q ile sabitle. Kamyonetin yanında E ile sürüşe geç.
3. W/S gaz ve geri, A/D yön, C kamera, boşluk fren. İki tümseği aş, beyaz çizgilerde frenle ve yeşil alanda dur. Yeni tur için Enter. R tuşunu basılı tutarak başa dön. Esc duraklatır.
4. Kayışsız denemede Shift + W ile yavaş ilerle. Sonra aynı yerleşimi tam gazla dene.

## Windows üzerinde geliştirme
Kurulu klasörü yerel editöründe aç. Git, .NET 10 SDK, Godot 4.8 .NET ve dışa aktarma şablonları için bu klasörde PowerShell ile .\Kur.ps1 çalıştır. İnternet ve winget gerekir. Yaklaşık 4 GB boş alan ayır. Editörde F5 ile çalıştır. Sonraki değişikliklerde Gelistir.cmd yerel kaynağı derler ve çalıştırır. build klasöründeki hazır oyun değişmez. Yeni exe için Godot Windows profilinden dışa aktar.

Main.cs etkileşim ve durum yönetimi, Yard.cs avlu, Route.cs sürüş, Checks.cs otomatik testler. Godot .NET PATH üzerinde godot olarak kayıtlıysa test komutları aşağıda.

    dotnet build
    godot --headless --fixed-fps 60 -- --test

Tek oyunculu prototip. Kamyonet basitleştirilmiş bir hareket modeli kullanır. Koli serbestken fizik motorunda simüle edilir. Kayış kopana kadar koliyi sabitler. Çok oyunculu mod yok.
