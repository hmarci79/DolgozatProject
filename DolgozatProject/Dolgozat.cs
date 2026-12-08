namespace DolgozatProject
{
    public class Dolgozat
    {
        private List<int> pontok = new List<int>();

        internal List<int> Pontok { get => pontok; }
        internal int Bukas
        {
            get
            {
                int bukas = 0;
                foreach (var item in this.pontok)
                {
                    if (item != -1 && item <= 50)
                    {
                        bukas++;
                    }
                }
                return bukas;
            }
        }
        internal int Elegseges
        {
            get
            {
                int elegseges = 0;
                foreach (var item in this.pontok)
                {
                    if (item != -1 && item <= 60 && item > 50)
                    {
                        elegseges++;
                    }
                }
                return elegseges;
            }
        }
        internal int Kozepes
        {
            get
            {
                int kozepes = 0;
                foreach (var item in this.pontok)
                {
                    if (item != -1 && item <= 70 && item > 60)
                    {
                        kozepes++;
                    }
                }
                return kozepes;
            }
        }
        internal int Jo
        {
            get
            {
                int jo = 0;
                foreach (var item in this.pontok)
                {
                    if (item != -1 && item <= 80 && item > 70)
                    {
                        jo++;
                    }
                }
                return jo;
            }
        }
        internal int Jeles
        {
            get
            {
                int jeles = 0;
                foreach (var item in this.pontok)
                {
                    if (item != -1 && item > 80)
                    {
                        jeles++;
                    }
                }
                return jeles;
            }
        }

        internal bool Ervenytelen
        {
            get
            {
                int nemirt = 0;
                foreach(var item in this.pontok)
                {
                    if (item == -1)
                    {
                        nemirt++;
                    }
                }
                if (2*nemirt >= this.pontok.Count())
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public Dolgozat()
        {
            List<int> pontok = new List<int>();
        }

        public void PontFelvesz(int x)
        {
            if (x < -1 || x > 100)
            {
                throw new NotImplementedException("Érvénytelen pontszám");
            }
            else
            {
                this.pontok.Add(x);
            }
        }

        public bool MindenkiMegirta()
        {
            if (this.pontok.Count != 0)
            {
                foreach(var item in this.pontok)
                {
                    if(item == -1)
                    {
                        return false;
                    }
                }
                return true;
            }
            else
            {
                throw new NotImplementedException("A lista üres");
            }
        }

        public bool Gyanus(int kivalok)
        {
            if (kivalok > this.pontok.Count())
            {
                throw new NotImplementedException("Több kiváló van, mint tanuló");
            }
            else if (kivalok < 0)
            {
                throw new NotImplementedException("Nem lehet nullánál kevesebb");
            }
            else if (kivalok < Jeles)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
