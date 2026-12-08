using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

namespace DolgozatProject.Tests
{
    [TestFixture]
    internal class DolgozatTest
    {
        //Pontfelvesz
        [Test]
        public void PontFelvesz_Ervenyes()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(50);
            d.Pontok.Add(50);
            Assert.That(d.Pontok[0], Is.EqualTo(50));
        }

        [Test]
        public void PontFelvesz_Ervenytelen()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(() => d.PontFelvesz(150), Throws.Exception.With.Message.Contains("Érvénytelen pontszám"));
            Assert.That(() => d.PontFelvesz(-5), Throws.Exception.With.Message.Contains("Érvénytelen pontszám"));
        }

        [Test]
        public void PontFelvesz_Hatarertek()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(100);
            Assert.That(d.Pontok.Count, Is.EqualTo(2));
            Assert.That(() => d.PontFelvesz(101), Throws.Exception.With.Message.Contains("Érvénytelen pontszám"));
            Assert.That(() => d.PontFelvesz(-2), Throws.Exception.With.Message.Contains("Érvénytelen pontszám"));
        }


        //MindenkiMegirta
        [Test]
        public void MindenkiMegirta_UresLista()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(() => d.MindenkiMegirta(), Throws.Exception.With.Message.Contains("A lista üres"));
        }

        [Test]
        public void MindenkiMegirta_False()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            Assert.That(d.MindenkiMegirta, Is.False);
        }

        [Test]
        public void MindenkiMegirta_True()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(50);
            Assert.That(d.MindenkiMegirta, Is.True);
        }


        //Bukas
        [Test]
        public void Bukas_Nulla()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(d.Bukas, Is.EqualTo(0));
        }

        [Test]
        public void Bukas_NemIrokkal()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(25);
            Assert.That(d.Bukas, Is.EqualTo(1));
        }

        [Test]
        public void Bukas_Hatarertek()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(50);
            d.PontFelvesz(51);
            Assert.That(d.Bukas, Is.EqualTo(1));
        }


        //Elegseges
        [Test]
        public void Elegseges_Nulla()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(d.Elegseges, Is.EqualTo(0));
        }

        [Test]
        public void Elegseges_NemIrokkal()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(55);
            Assert.That(d.Elegseges, Is.EqualTo(1));
        }

        [Test]
        public void Elegseges_Hatarertek()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(50);
            d.PontFelvesz(51);
            d.PontFelvesz(60);
            d.PontFelvesz(61);
            Assert.That(d.Elegseges, Is.EqualTo(2));
        }


        //Kozepes
        [Test]
        public void Kozepes_Nulla()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(d.Kozepes, Is.EqualTo(0));
        }

        [Test]
        public void Kozepes_NemIrokkal()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(65);
            Assert.That(d.Kozepes, Is.EqualTo(1));
        }

        [Test]
        public void Kozepes_Hatarertek()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(70);
            d.PontFelvesz(71);
            d.PontFelvesz(60);
            d.PontFelvesz(61);
            Assert.That(d.Kozepes, Is.EqualTo(2));
        }

        //Jo
        [Test]
        public void Jo_Nulla()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(d.Jo, Is.EqualTo(0));
        }

        [Test]
        public void Jo_NemIrokkal()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(75);
            Assert.That(d.Jo, Is.EqualTo(1));
        }

        [Test]
        public void Jo_Hatarertek()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(70);
            d.PontFelvesz(71);
            d.PontFelvesz(80);
            d.PontFelvesz(81);
            Assert.That(d.Jo, Is.EqualTo(2));
        }


        //Jeles
        [Test]
        public void Jeles_Nulla()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(d.Jeles, Is.EqualTo(0));
        }

        [Test]
        public void Jeles_NemIrokkal()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(90);
            Assert.That(d.Jeles, Is.EqualTo(1));
        }

        [Test]
        public void Jeles_Hatarertek()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(80);
            d.PontFelvesz(81);
            Assert.That(d.Jeles, Is.EqualTo(1));
        }


        //Gyanus
        [Test]
        public void Gyanus_TobbMintTanulo()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            Assert.That(() => d.Gyanus(5), Throws.Exception.Message.Contains("Több kiváló van, mint tanuló"));
        }

        [Test]
        public void Gyanus_NegtivKivalo()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            Assert.That(() => d.Gyanus(-2), Throws.Exception.Message.Contains("Nem lehet nullánál kevesebb"));
        }

        [Test]
        public void Gyanus_True()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            Assert.That(d.Gyanus(1), Is.True);
        }

        [Test]
        public void Gyanus_False()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            Assert.That(d.Gyanus(4), Is.False);
        }

        [Test]
        public void Gyanus_Hatarertek()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            Assert.That(d.Gyanus(3), Is.False);
            Assert.That(d.Gyanus(2), Is.True);
        }


        //Ervenytelen
        [Test]
        public void Ervenytelen_True()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            Assert.That(d.Ervenytelen, Is.True);
        }

        [Test]
        public void Ervenytelen_False()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            Assert.That(d.Ervenytelen, Is.False);
        }

        [Test]
        public void Ervenytelen_HatarertekTrue()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            Assert.That(d.Ervenytelen, Is.True);
        }

        [Test]
        public void Ervenytelen_HatarrtekFalse()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            Assert.That(d.Ervenytelen, Is.False);
        }

        [Test]
        public void Ervenytelen_Egyenlo()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(90);
            d.PontFelvesz(85);
            d.PontFelvesz(95);
            d.PontFelvesz(65);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            Assert.That(d.Ervenytelen, Is.True);
        }
    }
}
