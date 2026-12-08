using Microsoft.Testing.Platform.Extensions.Messages;

namespace DolgozatProject
{
    public class Dolgozat
    {
        internal List<int> pontok;

        public Dolgozat()
        {
            pontok = new List<int>();
        }

        public List<int> Pontok { get => pontok; }

        public void PontFelvesz(int x)
        {
            if (x < -1 || x > 100)
            {
                throw new ArgumentException("Nem megfelelő pontfelvétel!");
            }
            pontok.Add(x);
        }

        public bool MindenkiMegirta()
        {
            CountChecker();

            foreach (var i in Pontok)
            {
                if (i == -1)
                {
                    return false;
                }
            }
            return true;
        }

        public int Bukas()
        {
            CountChecker();

            int TempCounter = 0;

            foreach (var i in Pontok)
            {
                if (i < 50 && i > -1)
                {
                    TempCounter++;
                }
            }
            return TempCounter;
        }

        public int Elegseges()
        {
            CountChecker();

            int TempCounter = 0;

            foreach (var i in Pontok)
            {
                if (i >= 50 && i <= 60)
                {
                    TempCounter++;
                }
            }
            return TempCounter;
        }

        public int Kozepes()
        {
            CountChecker();

            int TempCounter = 0;

            foreach (var i in Pontok)
            {
                if (i >= 61 && i <= 70)
                {
                    TempCounter++;
                }
            }
            return TempCounter;
        }

        public int Jo()
        {
            CountChecker();

            int TempCounter = 0;

            foreach (var i in Pontok)
            {
                if (i >= 71 && i <= 80)
                {
                    TempCounter++;
                }
            }
            return TempCounter;
        }

        public int Jeles()
        {
            CountChecker();

            int TempCounter = 0;

            foreach (var i in Pontok)
            {
                if (i > 81)
                {
                    TempCounter++;
                }
            }
            return TempCounter;
        }

        public bool Gyanus(int kivalok)
        {
            CountChecker();

            if (kivalok < 0)
            {
                throw new ArgumentException("Helytelen kiválók száma!");
            }

            int TempJelesCounter = kivalok;

            foreach (var i in Pontok)
            {
                if (i <= 100 && i > 81)
                {
                    TempJelesCounter++;
                }
            }

            if (kivalok != 0 && TempJelesCounter != kivalok)
            {
                return true;
            }

            return false;
        }

        public bool Ervenytelen()
        {
            CountChecker();

            int ossz = 0;
            int tempNemIrt = 0;

            foreach (var i in Pontok)
            {
                ossz++;
                if (i == -1)
                {
                    tempNemIrt++;
                }
            }

            if (tempNemIrt >= ossz / 2)
            {
                return true;
            }

            return false;
        }

        public void CountChecker()
        {
            if (Pontok.Count < 1)
            {
                throw new ArgumentException("Nincsen Tanuló!");
            }
        }
    }
}
