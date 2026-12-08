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

        [Test]
        public void PontFelvesz()
        {
            dolgozat.PontFelvesz(90);
            Assert.That(() => dolgozat.pontok.Contains(90));
        }

        [Test]
        public void ErvenytelenPont()
        {
            Assert.That(() => dolgozat.PontFelvesz(-2), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void NemIrtaMegMindenki()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.MindenkiMegirta, Is.False);
        }

        [Test]
        public void NincsTanulo()
        {
            Assert.That(dolgozat.MindenkiMegirta, Throws.TypeOf<NotImplementedException>());
        }

        [Test]
        public void MennyiBukás()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(40);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Bukas, Is.EqualTo(1));
        }

        [Test]
        public void Elegseges()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(50);
            dolgozat.PontFelvesz(55);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Elegseges, Is.EqualTo(2));
        }

        [Test]
        public void Kozepes()
        {
            dolgozat.PontFelvesz(65);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Kozepes, Is.EqualTo(1));
        }

        [Test]
        public void Jo()
        {
            dolgozat.PontFelvesz(75);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Jo, Is.EqualTo(1));
        }


        [Test]
        public void jeles()
        {
            dolgozat.PontFelvesz(82);
            dolgozat.PontFelvesz(-1);

            Assert.That(dolgozat.Jeles, Is.EqualTo(1));
        }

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
