using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt15_Vysotskiy
{
    class Address
    {
        string Index;
        string Country;
        string City;
        string Street;
        string Home;
        string Corpus;
        string Office;

        public void SetIndex(string a)
        {
            Index = a;
        }
        public void SetCountry(string a)
        {
            Country = a;
        }
        public void SetCity(string a)
        {
            City = a;
        }
        public void SetStreet(string a)
        {
            Street = a;
        }
        public void SetHome(string a)
        {
            Home = a;
        }
        public void SetCorpus(string a)
        {
            Corpus = a;
        }
        public void SetOffice(string a)
        {
            Office = a;
        }
        public string GetAddress()
        {
            string adr = $"{Index}, {Country}, г. {City}, ул. {Street}, д. {Home}";
            if (!string.IsNullOrEmpty(Corpus))
            {
                adr += $", корп. {Corpus}";
            }
            if (!string.IsNullOrEmpty(Office))
            {
                adr += $", оф. {Office}";
            }
            return adr;
        }
    }
}
