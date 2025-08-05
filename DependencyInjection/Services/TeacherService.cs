namespace DependencyInjection.Services
{
    public class TeacherService : ITeacherService
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public TeacherService()
        {
            
            this.FirstName = "Mustafa";
            this.LastName = "Kamaci"; //sabit deger veriyorum
        }

        public string GetInfo()
        {
            return $"Öğretmen: {FirstName} {LastName}";  // getinfo metodu cagrildiginda bu degerleri donduruyor
        }
    }
}
