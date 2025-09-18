namespace aktiehandelLib
{
    public class AktieHandelRepository
    {
        private List<AktieHandel> aktieHandler = new List<AktieHandel>();
        private int nextId = 1;

        public AktieHandelRepository()
        {
            aktieHandler.Add(new AktieHandel { Id = nextId++, Navn = "Apple", Antal = 10, Pris = 150.00m });
            aktieHandler.Add(new AktieHandel { Id = nextId++, Navn = "Microsoft", Antal = 5, Pris = 250.00m });
            aktieHandler.Add(new AktieHandel { Id = nextId++, Navn = "Google", Antal = 8, Pris = 200.00m });
        }

        public List<AktieHandel> GetAll()
        {
            return new List<AktieHandel>(aktieHandler);
        }

        public AktieHandel? GetById(int id)
        {
            return aktieHandler.FirstOrDefault(a => a.Id == id);
        }

        public AktieHandel Add(AktieHandel aktieHandel)
        {
            if (aktieHandel == null) throw new ArgumentNullException("AktieHandel må ikke være null.");
            aktieHandel.ValidateNavn(aktieHandel.Navn);
            aktieHandel.Id = nextId++;
            aktieHandler.Add(aktieHandel);
            return aktieHandel;
        }

        public AktieHandel? Delete(int id)
        {
            var aktieHandel = GetById(id);
            if (aktieHandel == null) return null;
            aktieHandler.Remove(aktieHandel);
            return aktieHandel;
        }

        public AktieHandel? Update(int id, AktieHandel aktieHandel)
        {
            if (aktieHandel == null) throw new ArgumentNullException("AktieHandel må ikke være null.");
            aktieHandel.ValidateNavn(aktieHandel.Navn);
            var existing = GetById(id);
            if (existing == null) return null;
            existing.Navn = aktieHandel.Navn;
            existing.Antal = aktieHandel.Antal;
            existing.Pris = aktieHandel.Pris;
            return existing;
        }
    }
}