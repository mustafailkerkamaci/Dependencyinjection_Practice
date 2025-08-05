# Dependency Injection (DI) Pratik Projesi

Bu proje, bir ASP.NET Core Web API projesi üzerinde Dependency Injection (Bağımlılık Enjeksiyonu) tasarım deseninin temel prensiplerini uygulamak için oluşturulmuş basit bir pratik örneğidir.

## Proje Amacı

Uygulamanın ana amacı, `ClassRoomController`'ın, doğrudan `TeacherService` sınıfını oluşturmak yerine, bir servis arayüzü (`ITeacherService`) üzerinden bu bağımlılığı almasını sağlamaktır. Bu sayede, sınıflar arasındaki sıkı bağımlılık (tight coupling) azaltılarak daha esnek, test edilebilir ve sürdürülebilir bir kod yapısı oluşturulmuştur.

## Kullanılan Temel Kavramlar

-   **Interface (Arayüz):** `ITeacherService` arayüzü, `TeacherService` sınıfının hangi metotları uygulayacağını belirleyen bir "kontrat" görevi görür.
-   **Dependency Injection (DI):** Bir sınıfın ihtiyaç duyduğu bağımlılıkların (bu örnekte `ITeacherService`), sınıfın kendisi tarafından değil, dışarıdan (bu örnekte DI konteyneri tarafından) sağlanmasıdır.
-   **Constructor Injection:** Bağımlılıkların, sınıfın yapıcı metodu (`constructor`) aracılığıyla enjekte edilmesi yöntemidir. `ClassRoomController`, `ITeacherService` bağımlılığını yapıcı metodu üzerinden alır.
-   **DI Konteyneri (Inversion of Control - IoC Container):** `Program.cs` dosyasında `builder.Services` ile yapılandırılan konteyner, servisleri yönetmek ve gerektiğinde doğru bağımlılıkları sağlamakla görevlidir.

## Proje Yapısı

-   **`Services/ITeacherService.cs`**: `Teacher` hizmetinin kontratını tanımlayan arayüz.
-   **`Services/TeacherService.cs`**: `ITeacherService` arayüzünü uygulayan ve öğretmen bilgilerini içeren somut sınıf.
-   **`Controllers/ClassRoomController.cs`**: `ITeacherService` bağımlılığını yapıcı metodu ile alan ve bu hizmeti kullanan API kontrolcüsü.
-   **`Program.cs`**: DI konteynerini yapılandırdığımız ve `ITeacherService` ile `TeacherService` arasındaki eşleşmeyi (`builder.Services.AddScoped`) tanımladığımız ana dosya.

<img width="960" height="600" alt="image" src="https://github.com/user-attachments/assets/ee66572b-c748-4aba-8b7f-693045d5d257" />
