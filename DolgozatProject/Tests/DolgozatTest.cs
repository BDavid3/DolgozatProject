using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject.Tests
{
    [TestFixture]
    internal class DolgozatTest
    {
        Dolgozat dolgozat;

        [SetUp]
        public void SetupDolgozat()
        {
            dolgozat = new Dolgozat();
        }


        // PontFelvesz

        [Test]
        public void PontFelvesz()
        {
            dolgozat.PontFelvesz(90);
            Assert.That(() => dolgozat.pontok.Contains(90));
        }

        [Test]
        public void ErvenytelenPontFelvesz1()
        {
            Assert.That(() => dolgozat.PontFelvesz(-2), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void ErvenytelenPontFelvesz2()
        {
            Assert.That(() => dolgozat.PontFelvesz(101), Throws.TypeOf<ArgumentException>());
        }


        // MindenkiMegirta

        [Test]
        public void NemIrtaMegMindenki()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.MindenkiMegirta, Is.False);
        }

        [Test]
        public void MindenkiMegirta()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(55);

            Assert.That(dolgozat.MindenkiMegirta, Is.True);
        }

        [Test]
        public void NincsTanulo()
        {
            Assert.That(dolgozat.MindenkiMegirta, Throws.TypeOf<ArgumentException>());
        }


        // Bukás

        [Test]
        public void MennyiBukásJó()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(40);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Bukas, Is.EqualTo(1));
        }

        [Test]
        public void NincsBukás()
        {
            dolgozat.PontFelvesz(100);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Bukas, Is.EqualTo(0));
        }


        // Elégséges

        [Test]
        public void Elegseges()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(51);
            dolgozat.PontFelvesz(55);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Elegseges, Is.EqualTo(2));
        }

        [Test]
        public void SzelsoElegseges()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(50);
            dolgozat.PontFelvesz(60);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Elegseges, Is.EqualTo(2));
        }

        [Test]
        public void NincsElegseges()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(49);
            dolgozat.PontFelvesz(61);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Elegseges, Is.EqualTo(0));
        }


        // Közepes

        [Test]
        public void Kozepes()
        {
            dolgozat.PontFelvesz(65);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Kozepes, Is.EqualTo(1));
        }

        [Test]
        public void KozepesSzelso()
        {
            dolgozat.PontFelvesz(61);
            dolgozat.PontFelvesz(70);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Kozepes, Is.EqualTo(2));
        }

        [Test]
        public void KozepesNincs()
        {
            dolgozat.PontFelvesz(60);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Kozepes, Is.EqualTo(0));
        }


        // Jó 

        [Test]
        public void Jo()
        {
            dolgozat.PontFelvesz(75);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Jo, Is.EqualTo(1));
        }

        [Test]
        public void JoSzelso()
        {
            dolgozat.PontFelvesz(80);
            dolgozat.PontFelvesz(71);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Jo, Is.EqualTo(2));
        }

        [Test]
        public void NincsJo()
        {
            dolgozat.PontFelvesz(70);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Jo, Is.EqualTo(0));
        }


        // Jeles

        [Test]
        public void Jeles()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Jeles, Is.EqualTo(1));
        }

        [Test]
        public void JelesSzelso()
        {
            dolgozat.PontFelvesz(82);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Jeles, Is.EqualTo(1));
        }

        [Test]
        public void Nincsjeles()
        {
            dolgozat.PontFelvesz(80);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Jeles, Is.EqualTo(0));
        }


        // Gyanus

        [Test]
        public void KivalokTrue()
        {
            dolgozat.PontFelvesz(85);
            Assert.That(dolgozat.Gyanus(1), Is.True);
        }

        [Test]
        public void KivalokFalse()
        {
            dolgozat.PontFelvesz(85);
            Assert.That(dolgozat.Gyanus(0), Is.False);
        }

        [Test]
        public void KivalokArgumentException()
        {
            dolgozat.PontFelvesz(85);
            Assert.That(() => dolgozat.Gyanus(-1), Throws.TypeOf<ArgumentException>());
        }


        // Érvénytelen

        [Test]
        public void ErvenytelenMertFele()
        {
            dolgozat.PontFelvesz(-1);
            dolgozat.PontFelvesz(-1);
            dolgozat.PontFelvesz(50);
            dolgozat.PontFelvesz(70);

            Assert.That(dolgozat.Ervenytelen, Is.True);
        }

        [Test]
        public void NemErvenytelenDoga()
        {
            dolgozat.PontFelvesz(-1);
            dolgozat.PontFelvesz(50);
            dolgozat.PontFelvesz(70);
            dolgozat.PontFelvesz(90);

            Assert.That(dolgozat.Ervenytelen, Is.False);
        }
    }
}
