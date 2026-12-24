// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTest.cs
// Simulates key presses and compares the saved board with a reference file
// ------------------------------------------------------------------------------------------------
using System.Diagnostics;
using WordleGame;

namespace A14.Test;

#region class WordleTest --------------------------------------------------------------------------
[TestClass]
public class WordleTest {
   #region Tests ----------------------------------------------------
   // In the key strings, '\n' is Enter, '<' is Backspace and '[' is LeftArrow

   /// <summary>Correct word on the third try (typed in lower case)</summary>
   [TestMethod]
   public void TestWin () => Check ("PLANT", "house\nlight\nplant\n", "Win");

   /// <summary>Six wrong words. Keys typed after that are ignored</summary>
   [TestMethod]
   public void TestLoss () => Check ("PLANT", "HOUSE\nLIGHT\nCHAIR\nBEACH\nSMILE\nFIELD\nPLANT\n", "Loss");

   /// <summary>Backspace and LeftArrow erase letters, and do nothing on an empty row</summary>
   [TestMethod]
   public void TestErase () => Check ("PLANT", "<[HOUSE<<<[[WAT", "Erase");

   /// <summary>Enter on a short word, a sixth letter, digits and symbols are all ignored</summary>
   [TestMethod]
   public void TestIgnoredKeys () => Check ("PLANT", "LIG\nH1 ?TS", "IgnoredKeys");

   /// <summary>A word not in the dictionary is not accepted</summary>
   [TestMethod]
   public void TestBadWord () => Check ("PLANT", "HOUSE\nQQQQQ\n", "BadWord");

   /// <summary>The message disappears on the next key press </summary>
   [TestMethod]
   public void TestBadWordCleared () => Check ("PLANT", "QQQQQ\n<", "BadWordCleared");

   /// <summary> Guess has three P's, secret has two: one green, one blue, one gray </summary>
   [TestMethod]
   public void TestRepeatedLetters () => Check ("APPLE", "PUPPY\n", "RepeatedLetters");

   /// <summary> Guess has two P's, secret has one: only the first is blue </summary>
   [TestMethod]
   public void TestExtraLetter () => Check ("PLANT", "APPLE\n", "ExtraLetter");
   #endregion

   #region Implementation -------------------------------------------
   // Plays the keys and compares the final board with Reference\<name>.txt
   static void Check (string secret, string keys, string name) {
      var game = new Wordle (secret);
      foreach (char c in keys)
         game.UpdateGameState (c switch {
            '\n' => new ('\r', ConsoleKey.Enter, false, false, false),
            '<' => new ('\b', ConsoleKey.Backspace, false, false, false),
            '[' => new ('\0', ConsoleKey.LeftArrow, false, false, false),
            _ => new (c, ConsoleKey.NoName, false, false, false)
         });
      string actual = Path.Combine (AppContext.BaseDirectory, $"{name}.out.txt");
      game.SaveBoard (actual);
      string expected = Path.Combine (AppContext.BaseDirectory, "Reference", $"{name}.txt");
      Assert.IsTrue (CheckTextFilesEqual (expected, actual), $"Board differs: {expected} and {actual}");
   }

   // Compares two text files, and shows the difference in WinMerge if they differ
   static bool CheckTextFilesEqual (string f1, string f2) {
      if (File.ReadAllText (f1).ReplaceLineEndings () == File.ReadAllText (f2).ReplaceLineEndings ()) return true;
      try {
         using var p = Process.Start (@"C:\Program Files\WinMerge\WinMergeU.exe", $"\"{f1}\" \"{f2}\"");
         p.WaitForExit ();
      } catch (System.ComponentModel.Win32Exception) { }  // WinMerge is not installed
      return false;
   }
   #endregion
}
#endregion