# CarBook — Agent çalışma rehberi

Bu dosya, depodaki mevcut kodu ve erişilebilen Git geçmişi kayıtlarını inceleyerek hazırlanmıştır. Kod tabanı gelişmeye devam eder; önce dosyanın güncel halini ve ilgili katmanın mevcut örneklerini incele, sonra bu rehbere göre uyumlu değişiklik yap. Buradaki gözlemler özellikle belirtilmedikçe mevcut uygulamayı tarif eder; eksik parçaları varmış gibi varsayma.

## Ürün ve kapsam

CarBook, araç kiralama ve filo yönetimi alanında geliştirilen ASP.NET Core tabanlı bir projedir. Kapsam; araç, marka, kategori, araç özellikleri ve fiyatlandırma; lokasyon, rezervasyon, kiralama süreci ve müşteri; ayrıca blog, yazar, yorum, etiket bulutu ve kurumsal içerik (About, banner, hizmetler, iletişim, footer, testimonial, sosyal medya) yönetimidir.

README projeyi Onion Architecture, CQRS, MediatR ve Repository/Unit of Work olarak tanımlar. Kodda katmanlı bağımlılık ve CQRS/MediatR/Repository kullanımı görülür. Bununla birlikte ayrı bir Unit of Work implementasyonu veya tüm uygulama genelinde tek tip CQRS akışı görünmüyor; mimariyi tarif ederken mevcut somut örüntüleri esas al.

## Çözüm yapısı ve bağımlılıklar

`CarBook.slnx` altında ana projeler:

- `Core/CarBook.Domain`: EF Core'dan bağımsız domain entity sınıfları.
- `Core/CarBook.Application`: özellik bazlı CQRS istekleri, handler'lar, MediatR özellikleri, DTO benzeri query result tipleri, repository arayüzleri ve servis kaydı.
- `Infrastructure/CarBook.Persistence`: `CarBookContext`, EF Core SQL Server konfigürasyonu, migration'lar ve repository implementasyonları.
- `Presentation/CarBook.WebApi`: REST API controller'ları ve DI composition root.
- `Frontends/CarBook.Dto`: MVC ile API arasındaki DTO sözleşmeleri.
- `Frontends/CarBook.WebUI`: Razor MVC istemcisi, yönetim alanı, ViewComponent'ler ve statik tema varlıkları.

Bağımlılık yönü genel olarak Domain → Application → Persistence → WebApi şeklindedir; WebUI API'yi `IHttpClientFactory` ile HTTP üzerinden tüketir. `CarBook.Oto` adlı ek klasör/proje izi ve çözümün eski yapısına işaret eden README şeması da bulunuyor; bu proje güncel çözümde listeli değildir. Yeni dosya/proje eklemeden önce `.slnx` ve ilgili `.csproj`'ları doğrula.

Çözümde `net10.0`, nullable ve implicit usings açıktır. Paketlerde MediatR 12.1.1, EF Core/SQL Server 10.0.11, ASP.NET Core OpenAPI ve Swashbuckle 10.2.3 görülür. Paket sürümlerini rastgele yükseltme; hedef framework ve tüm projelerin uyumunu incele.

## Katmanların sorumlulukları

### Core / Domain

`CarBook.Domain.Entities` altında her iş kavramı için tekil entity sınıfları vardır: `Car`, `Brand`, `Category`, `CarFeature`, `CarDescription`, `CarPricing`, `RentACar`, `RentACarProcess`, `Reservation`, `Customer`, `Location`; ayrıca blog ve kurumsal içerik sınıfları. Entity'ler çoğunlukla public property ve navigation property'lerden oluşur. EF konvansiyonları, `XId` anahtarları ve navigation collection'ları kullanılır.

Yeni entity ilişkilerinde iki yönlü navigation ve nullable FK gereksinimini mevcut modelle uyumlu tanımla. Nullability şu anda her sınıfta tutarlı değil; eski entity'lere dokunurken kapsam dışı toplu nullability düzeltmesi yapma. Örneğin Reservation'da lokasyon FK'leri nullable, araç FK'si zorunlu, bazı navigation/property'ler nullable anotasyonu taşımıyor. `status` gibi bazı alan adlarında mevcut PascalCase kuralından sapma vardır. Yeni kodda PascalCase kullan, ama DB migration etkisini ve mevcut API sözleşmesini düşünmeden eski kolonları yeniden adlandırma.

### Core / Application

Uygulama özellikleri çoğunlukla `Features` altında, iş nesnesine göre dizinlenmiştir.

- `Features/CQRS/Commands/<Feature>Commands`: komut taşıyıcıları (`Create...Command`, `Update...Command`, `Remove...Command`).
- `Features/CQRS/Queries/<Feature>Queries`: sorgu istekleri (`Get...Query`, `Get...ByIdQuery`).
- `Features/CQRS/Handlers/<Feature>Handlers`: komut ve sorguları işleyen handler sınıfları.
- `Features/CQRS/Results/<Feature>Results`: sorgu sonuç tipleri.
- `Features/Mediator/Commands`, `Queries`, `Handlers`, `Results`: MediatR tabanlı ikinci, daha geniş özellik ailesi.
- `Interfaces` ve `Features/RepositoryPattern`: persistence soyutlamaları.

Uygulama her yerde tek CQRS biçimine geçmiş değildir. API'de About, Banner, Brand, Car, Category ve Contact gibi bazı akışlar controller tarafından doğrudan handler sınıflarına bağlanır. Diğer akışların büyük kısmında `IMediator` kullanılır ve handler'lar `IRequestHandler<TRequest,TResponse>` düzenindedir. Yeni geliştirmede mevcut özelliğin kullandığı yolu takip et; aynı özellik için gerekçesiz üçüncü bir mediator/handler standardı oluşturma. Yeni bir dikey dilim eklerken request, handler ve result tiplerini aynı feature klasör ağacında tut.

MediatR taraması `ServiceRegistiration.AddApplicationService` içinde Application assembly'si üzerinden yapılır. Ancak `WebApi/Program.cs` ayrıca ilk CQRS handler grubunu tek tek `AddScoped` ile kaydeder. Doğrudan handler enjeksiyonu mevcut bir API örüntüsüdür; MediatR üzerinden çalışan yeni controller'larda istekleri `IMediator` ile gönder.

Command'lar genellikle `Id`, `Name`, `Description` gibi taşınan property'leri içerir. Handler'lar repository'yi çağırıp DB işlemini gerçekleştirir. Query result'ları UI/API için gereken alanları projection ederek sunar; `GetCarWithBrand` gibi özel sorgular ilişkili veriyi getirir. Yazma komutlarını query sorumluluklarından ayrı tut.

Repository arayüzleri `Core/CarBook.Application/Interfaces/...Interfaces` altında entity bazlı dizinlerde yer alır. İsimlendirme örnekleri `ICarRepository`, `IBlogRepository`, `IRentACarRepository`, `IStatisticsRepository`, `ITagCloudRepository`, `ICarPricingRepository` şeklindedir. Uygulamada genel CRUD için hem `IRepository<T>` (async) hem `IGenericRepository<T>` (sync ve Comment'e özel `GetCommentsByBlogId`) bulunur. Bunlar paralel/eski yaklaşımlardır; hangisini kullanacağını çağıran controller/handler ve DI kaydından teyit et.

`AddApplicationService` imlası `ServiceRegistiration` olarak mevcut; public tip veya namespace yeniden adlandırması çok sayıda referansı etkiler, sırf yazım düzeltmesi için geniş çaplı değişiklik yapma.

### Infrastructure / Persistence

`CarBookContext`, `CarBook.Domain.Entities` tipleri için `DbSet<T>` tanımlar. `OnModelCreating` içinde Reservation'ın pickup ve dropoff Location ilişkileri ayrı ayrı yapılandırılır; ikisi de `DeleteBehavior.ClientSetNull` kullanır. Yeni çoklu ilişki isimlerinde (iki FK aynı entity tipine gidiyorsa) ilişkileri açıkça konfigüre et ve migration/snapshot tutarlılığını kontrol et.

Genel `Repository<T>` `IRepository<T>` uygular; EF `Set<T>()`, `ToListAsync`, `FindAsync`, `Add`, `Update`, `Remove` kullanır ve her Create/Update/Remove içinde `SaveChangesAsync` çağırır. Ayrı entity repository'leri ilişkili veri getirme, projection ve özel sorguları kapsar. Özel sorgu gerekiyorsa generic CRUD'a iş mantığı doldurmak yerine uygun feature arayüzü ve persistence implementasyonu ekle.

Migration'lar `Infrastructure/CarBook.Persistence/Migrations` içindedir ve EF Core generated migration + model snapshot düzenindedir. Tarihçedeki migration adları şema gelişimini gösterir: ilk şema ve CarPricing ilişki düzeltmesi; Blog-Author bağı ve Description, TagCloud ve Comment; RentACar, Customer ve RentACarProcess; Reservation-Lokasyon, Reservation-Car ve Reservation status. Migration eklerken önce entity, Fluent API ve snapshot uyumunu incele. Migration dosyalarını elle geçmişten silme/düzenleme; şema değişikliğini ileri migration ile ifade et. Geri alma gerekiyorsa Up/Down davranışını ve veri kaybı riskini açıkça ele al.

**SQL Server / SSMS kanıt notu:** Persistence projesi `Microsoft.EntityFrameworkCore.SqlServer` ve `UseSqlServer` kullanıyor; migration'lar MSSQL için üretilmiş. `CarBookContext.OnConfiguring` içinde yerel bir SQL Server instance/database bağlantısı doğrudan kodlanmış. Bu nedenle yeni bağlantı ayarlarını koda gömme; mevcut config akışını incelerken gizli/kişisel bağlantı değerlerini yanıta veya dokümana kopyalama, uygun yapılandırma/secret kaynağını kullan. Depoda SSMS proje dosyası, `.sql` script koleksiyonu veya SSMS kullanım prosedürü tespit edilmedi. Geliştiricinin SSMS GUI'sini hangi işlerde kullandığı Git geçmişinden veya dosyalardan kanıtlanamaz; SSMS'e özgü adımlar varsayma. Veritabanı şeması için kaynak gerçek EF migration'ları ve SQL Server modelidir.

### Presentation / Web API

Controller'lar `Presentation/CarBook.WebApi/Controllers` altında çoğul kaynak adıyla bulunur: `CarsController`, `ReservationsController`, `BlogsController` vb. Genel desen `[Route("api/[controller]")]`, `[ApiController]`, HTTP verb attribute'ları ve `IActionResult` dönüşleridir. Başarıda çoğunlukla `Ok(...)` veya Türkçe mesaj döner. Özel sorgular için ek route segmentleri kullanılmıştır.

API'nin DI kayıtları `Program.cs` içindedir: persistence repository'leri, bazı handler'lar ve Application MediatR kaydı. Yeni servis/implementasyon eklerken doğru composition root'a kaydet. WebApi development modunda Swagger açar, HTTPS yönlendirme ve authorization middleware kullanır; mevcut kodda authentication middleware/kimlik doğrulama kurulumunu varsayma. API davranışını değiştirirken WebUI'nin çağırdığı route ve JSON sözleşmelerini de kontrol et.

### Frontends / DTO ve MVC WebUI

`CarBook.Dto` içinde her iş nesnesi için klasör bulunur (`CarDtos`, `ReservationDtos`, `BlogDtos` vb.). DTO adları çoğunlukla `Create...Dto`, `Update...Dto`, `Result...Dto` ve özel sorgu adı + `Dto` biçimindedir. Entity'leri doğrudan MVC view modeline/API istemci sözleşmesine yaymak yerine mevcut DTO biçimini izle.

`CarBook.WebUI` public MVC sayfaları için `Controllers`, yönetim için hem `Areas/Admin/Controllers` hem de kökte `AdminCarController`, `AdminBrandController`, `AdminFeatureController`, `AdminLayoutController` gibi controller'lar barındırır. View dosyaları `Views/<Controller>/<Action>.cshtml` veya `Areas/Admin/Views/<Controller>/...` altındadır. Yeni admin ekranı eklerken aynı entity için mevcut admin controller'ın hangi konumda olduğuna bak ve tutarlı gruba ekle; area routing'i ve `Views/_ViewImports.cshtml`/Area karşılıklarını unutma.

MVC API çağrıları `IHttpClientFactory` üzerinden yapılır; JSON serileştirme/deserileştirmede `Newtonsoft.Json` kullanımı, `StringContent` ve sabit localhost API adresleri görülür. Yeni çağrılarda mevcut route/DTO davranışını takip et, HTTP başarısızlığını ve boş/başarısız deserialize ihtimallerini ele al. API base URL'lerini yeni kodda dağınık sabitler halinde çoğaltma; mevcut appsettings ve istemci konfigürasyonunu inceleyerek yapılandırılabilir bir yaklaşım kullan. MVC `Program.cs` şu anda `AddControllersWithViews` ve `AddHttpClient` kaydeder; statik dosya, routing ve authorization pipeline'ı burada tanımlanır.

Arayüzde Razor, ViewComponent ve partial pattern'i kullanılır. `ViewComponents/<Feature>...` dizinlerindeki sınıflar çoğunlukla `_...ComponentPartial` adlandırması taşır; bunlara eşlik eden view'ları `Views/Shared/Components/...` yapısından bul. Public sitede `wwwroot/carbook-master` teması, admin için `wwwroot/Admin` varlıkları ve Bootstrap/JS/CSS kütüphaneleri bulunur. Üçüncü taraf tema dosyalarını değiştirmek yerine mümkünse uygulama CSS/partial katmanında özelleştir; statik vendor dosyalarını gereksizce çoğaltma.

## İsimlendirme ve stil gözlemleri

- C# namespace ve public tiplerde çoğunlukla `CarBook.<Layer>...`; domain `CarBook.Domain.Entities`, API `CarBook.WebApi.Controllers`, UI `CarBook.WebUI.Controllers` kullanılır.
- C# tipi ve property'ler için hedeflenen biçim PascalCase; yerel değişken ve parametrelerde camelCase'tir.
- Dosya ve sınıf genellikle aynı adı taşır. Controller çoğul entity adı + `Controller`; repository arayüzü `I` + entity + `Repository`; implementasyon `<Entity>Repository`; istekler `Create/Update/Remove...Command`, `Get...Query`; handler `...CommandHandler`/`...QueryHandler` biçimindedir.
- Özellik klasörleri çoğunlukla entity adı + `Commands`, `Handlers`, `Queries`, `Results` son eklerini taşır. Yeni dosyaları bu yapıya göre yerleştir.
- Mevcut kodda yazım ve standardizasyon farklılıkları var: `CarCommends`/`CarCommands`, CQRS/Mediator adlandırma farkı, `Quary`, `Commend`, `Statistisc`, `Componets`, `Servive`, `İnterfaces` gibi yazımlar; `About Results` boşluklu klasörü ve bazı özel controller/action isimleri. Bunlar repo gerçekleridir. Yakın çevrede aynı namespace/path'i kullan ve yeni kodda doğru İngilizce/PascalCase seç; eski dosya/namespace'i kapsam dışı topluca taşıma.
- Bir kısım sınıf eski tarz block namespace ve gereksiz using'lere, bir kısmı file-scoped/implicit using yaklaşımına sahiptir. Dosyanın yerel tarzını izle; salt format için komşu dosyaları değiştirme.
- ViewBag başlıkları ve kullanıcıya gösterilen mesajların bir bölümü Türkçedir. Yeni kullanıcı metninde yakın sayfanın dilini koru.

## Özellikleri geliştirme akışı

Yeni API destekli bir özellikte mevcut dikey dilimi takip et:

1. İhtiyaç domain değişikliği gerektiriyorsa `Core/CarBook.Domain/Entities` içindeki ilişki ve alanları belirle.
2. Application'da feature'ın mevcut CQRS mi MediatR mı kullandığını kontrol et. Request/Command, Handler, Query ve gerekiyorsa Result tiplerini ilgili feature klasörlerine ekle.
3. Persistence repository arayüzü/implementasyonu ve EF ilişkisini ekle veya güncelle. Gereken DI kaydını WebApi composition root'a ekle.
4. Şema değişikliğinde EF migration ve snapshot oluştur/güncelle; migration isimleri `mig_<kısa_aciklama>` biçimindedir ve zaman damgalıdır.
5. Çoğul API controller route'unu ekle/güncelle; response ve HTTP verb davranışını çevre controller'larla uyumlu tut.
6. UI ihtiyacı varsa `CarBook.Dto` sözleşmelerini ve MVC controller, Razor view veya ViewComponent'i ekle. WebUI API URL ve DTO route eşleşmesini kontrol et.
7. İlgili katmanların konfigürasyon, null/empty durumları, ilişki yükleme ve hata davranışlarını gözden geçir. Bu rehber test çalıştırıldığını iddia etmez; kullanıcı ayrıca doğrulama istediğinde mevcut SDK/ortamla uygun komutları seç.

## SQL Server ve şema değişikliği notları

- EF Core provider SQL Server'dır; tablo/kolon ve ilişki değişikliklerini provider'ın davranışına göre değerlendir.
- `CarBookContext`'teki mevcut ilişkisel Fluent API konfigürasyonunu, entity navigation'larını ve migration snapshot'ını birlikte kontrol et.
- Migration adı kısa, anlaşılır, küçük harf ve alt çizgi kullanımına yakındır (`mig_add_reservation_car_relation`). Yeni migration'a değişikliği anlatan ad ver.
- `Up` ve `Down` işlemlerinin veri etkisini düşün. Non-null yeni kolonlarda default/önceki kayıtlar konusu migration örneklerinde özellikle gözlenmelidir.
- Veritabanına bağlanma ya da migration uygulama komutlarını kullanıcı adına çalıştırmadan önce mevcut ortam, hedef veritabanı ve connection string kaynağını doğrula. Canlı/ortak veritabanında yıkıcı şema/veri değişikliğini açık talimat olmadan uygulama.
- SSMS, migration üretiminin yerine geçmez; eldeki depoda SQL elle yazım/SSMS kullanımı için doğrulanmış süreç yoktur.

## Git ve GitHub çalışma akışı gözlemleri

`.git/config` origin'i `https://github.com/talhavural316-create/CarBook.git`, aktif branch `main` olarak gösteriyor. Yerel reflogda 51 HEAD geçişi kayıtlıdır; başlangıç commit'i `proje başlatıldı`, erken anlamlı commit'ler `fix carpricing relation and table`, `CQRS GetAboutById handler eklendi`, `Car CQRS and Repository completed`, `feat: Add ContactsController, CQRS handlers and fix DI registrations`, `feat: add pricing mediator handlers and controller`, `Add UILayout ViewComponents and fix static assets`, `feat: About component dynamic data binding completed` şeklindedir. İlerleyen commit'lerin önemli bir kısmı yalnızca `.` mesajını taşır; arada origin'den fast-forward pull kayıtları da vardır. Bu, tek `main` dalı üzerinden yerel commit/push ve zaman zaman pull kullanımına dair kanıttır; feature branch, PR zorunluluğu, review veya release etiketi politikası kanıtı değildir.

`.github` altında yalnızca .NET sürüm yükseltme senaryosu bulundu; CI workflow, test pipeline'ı veya PR şablonu görünmüyor. Commit mesajı yazarken değişikliği açıklayan mevcut anlamlı örnekleri izle: kısa, eylem/özellik odaklı; gerekiyorsa `feat:`/`fix:` öneki. Nokta gibi anlamsız mesaj kullanma. Push/PR yapmadan önce çalışma ağacındaki kullanıcı değişikliklerini koru; commit, push, pull, reset veya branch işlemi talep edilmedikçe Git geçmişini değiştirme.

## Güvenli değişiklik ilkeleri

- Başlamadan önce ilgili dosyaları ve mevcut çalışma ağacı farklarını incele. Kullanıcı değişikliklerini ezme.
- Katman sınırını koru: Domain'e EF/API/UI bağımlılığı ekleme; WebUI'nin API'yi HTTP ile kullanma biçimini koru.
- Sırf bu rehberde belirtiliyor diye geniş kapsamlı refactor, isim düzeltmesi, generic repository birleştirmesi veya migration yeniden yazımı yapma.
- Bağlantı dizeleri, kişisel makine isimleri, sırlar ve yerel IDE dosyalarını dokümana/log'a aktarma. `appsettings` içinde güvenli olmayan değer görürsen değeri tekrar etmeden kaynağı düzelt.
- Yeni paket/proje eklemeden önce mevcut bağımlılıklarla çözülüp çözülemeyeceğini araştır; `.slnx` ve proje referanslarını güncelle.
- README iddialarıyla kod çelişirse kodu ve migration geçmişini kanıt kabul et; iddia ile gerçek uygulamayı ayrı ifade et.

## Kaynaklarda görülen sınırlamalar

Bu rehber depodaki mevcut kaynak, proje dosyaları, migration isimleri ve yerel Git reflog'una dayanır. Yerel ortamda Git çalıştırılabilir dosyası mevcut PATH'te bulunmadığı için commit diff'lerinin tamamı ve reflog mesajı `.` olan commit'lerin içerikleri ayrı ayrı çözümlenemedi. Dolayısıyla özellik evrimi, geçmişteki anlamlı commit mesajları ve bugünkü katman yapısı ile çapraz kontrol edilmiştir; her commit'in dosya bazlı özeti olduğu iddia edilmez. SSMS kullanımı ve GitHub PR/review alışkanlıkları için de depoda doğrudan kanıt yoktur.
