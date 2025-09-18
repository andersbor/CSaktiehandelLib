namespace aktiehandelLib
{
    public class AktieHandel
    {
        public int Id { get; set; }
        public string? Navn { get; set; }
        public int Antal { get; set; }
        public decimal Pris { get; set; }

        public void ValidateNavn(string navn)
        {
            if (navn == null) throw new ArgumentNullException("Navn må ikke være null.");
            navn = navn.Trim();

            if (navn.Length < 2)
            {
                throw new ArgumentException("Navn skal være mellem 2 og 50 tegn langt.");
            }
        }

        public override string ToString()
        {
            return $"{Id}: {Navn} - {Antal} stk. á {Pris} kr.";
        }
    }
}