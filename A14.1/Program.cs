// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Finds anagrams in a word list and sorts them by the number of words in each group.
// ------------------------------------------------------------------------------------------------

#region class program------------------------------------------------------------------------------
class Program {
   #region methods---------------------------------------------------
   /// <summary>
   /// Finds anagrams in a word list and sorts groups by word count in descending order
   /// </summary>
   static void Main () {
      string[] words = File.ReadAllLines ("anagram.txt");
      var anagramGroups = words.GroupBy (word => new string ([.. word.Order ()]))
          .Where (group => group.Skip (1).Any ()).OrderByDescending (group => group.Count ());
      var result = anagramGroups.Select (group => group.Count () + " " + string.Join (" ", group));
      File.WriteAllLines ("anagrams.txt", result);
   }
   #endregion
}
#endregion