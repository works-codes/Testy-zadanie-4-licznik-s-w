using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zadanie_4_28_11_2026;

namespace ConsoleApp1
{
            [TestClass]
            public class TextAnalyzerTests
            {
            [TestMethod]
            [DataRow("Ala ma kota", 3)] //Standardowe zdanie
            [DataRow("Programowanie", 1)] //Jedno słowo
            [DataRow("  Wiele  spacji  ", 2)] //Nadmiarowe spacje
            [DataRow("", 0)] //Pusty tekst
            [DataRow("  ", 0)] //Same spacje
            [DataRow(null, 0)] //Wartość null
            public void CountWords_VaroiusText_ReturnCorrectWordCount(string text, int expectedCount)
            {
                //---1. ASSERT(Przygotowanie)---
                var analyzer = new TextAnalyzer();
                //---2. ACT(Działanie)---
                int result = analyzer.CountWords(text);
                //---3. ASSERT(Asercja)---
                Assert.AreEqual(expectedCount, result);
            }
    }
}
