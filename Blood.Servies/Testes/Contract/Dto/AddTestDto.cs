namespace Blood.Servies.Testes.Contract.Dto
{
    public class AddTestDto
    {

        public double RBC { get; set; }
        public double WBC { get; set; }
        public double HB { get; set; }
        public double Hct { get; set; }
        public double Plt { get; set; }
        public double FBS { get; set; }

        public int  PersonId {  get; set; }
        public string NationalId { get; set; } = default!;






    }
}