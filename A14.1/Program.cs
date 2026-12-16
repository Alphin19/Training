// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch- July 2026.
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Finds anagrams in a word list and sorts them by the number of words in each group.
// ------------------------------------------------------------------------------------------------

#region class program------------------------------------------------------------------------------
class Program {
   // Finds anagrams in a word list and sorts groups by word count in descending order
   static void Main () {
      var result = File.ReadLines ("anagram.txt").GroupBy (word => new string ([.. word.Order ()]))
         .Where (group => group.Count () > 1).OrderByDescending (group => group.Count ())
         .Select (group => $"{group.Count ()} {string.Join (' ', group)}");
      File.WriteAllLines ("anagrams.txt", result);
   }
}
#endregion