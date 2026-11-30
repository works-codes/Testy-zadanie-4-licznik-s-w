using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Testy_zadanie_4_licznik_słów;
using Zadanie_4_28_11_2026;

namespace Testy_zadanie_4_licznik_słów
{
    [TestClass]
    public class Licznik
    {
        [TestMethod]
        public void LicznikSlow(int ilosc)
        {
            //---1. ASSERT(Przygotowanie)---
            ilosc = new TextAnalyzer();
            //---2. ACT(Działanie)---
            ilosc = TextAnalyzer.CountWords;
            //---3. ASSERT(Asercja)---
            Assert.AreEqual(ilosc, 0, "Liczba słów się nie zgadza");
        }
        public void TestMethod1()
        {
        }
    }
}
