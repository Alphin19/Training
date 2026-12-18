// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Wordle.cs
// Implements the Wordle game logic and manages game state.
// ------------------------------------------------------------------------------------------------
using System.Reflection;

#region class Wordle ------------------------------------------------------------------------------
class Wordle {
   #region Constructor ----------------------------------------------
   /// <summary>Initializes the game by loading word lists and selecting a secret word</summary>
   public Wordle () {
      mValidWords = [.. ReadWordList ("Validate 1.txt")];
      mSecretWord = ReadWordList ("guess 1.txt")[Random.Shared.Next (
         ReadWordList ("guess 1.txt").Length)];
      mLetters = new LetterColor[ATTEMPTS * WORDSIZE];
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Validates the guess and updates the game state</summary>
   public EState UpdateState (string guess) {
      if (!mValidWords.Contains (guess)) return EState.Invalid;
      int[] remaining = new int[26];
      int rowStart = mRow * WORDSIZE;
      // Counts the occurrences of each letter in the secret word
      foreach (char letter in mSecretWord)
         remaining[letter - 'A']++;
      // Identifies letters in their correct positions
      for (int i = 0; i < WORDSIZE; i++) {
         char letter = guess[i];
         if (letter == mSecretWord[i]) {
            mLetters[rowStart + i] = new (letter, ConsoleColor.Green);
            remaining[letter - 'A']--;
            UpdateKeyColor (letter, ConsoleColor.Green);
         }
      }

      // Identifies misplaced and absent letters
      for (int i = 0; i < WORDSIZE; i++) {
         char letter = guess[i];
         int position = rowStart + i;
         if (mLetters[position].color == ConsoleColor.Green) continue;
         int index = letter - 'A';
         if (remaining[index] > 0) {
            mLetters[position] = new (letter, ConsoleColor.Blue);
            remaining[index]--;
            UpdateKeyColor (letter, ConsoleColor.Blue);
         } else {
            mLetters[position] = new (letter, ConsoleColor.DarkGray);
            UpdateKeyColor (letter, ConsoleColor.DarkGray);
         }
      }
      mRow++;
      if (guess == mSecretWord) {
         IsGameOver = true;
         return EState.Correct;
      }
      if (mRow == ATTEMPTS) {
         IsGameOver = true;
         return EState.AttemptsExhausted;
      }
      return EState.Valid;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Updates keyboard color based on the highest priority color
   void UpdateKeyColor (char letter, ConsoleColor color) {
      if (!mKeyColor.TryGetValue (letter, out ConsoleColor currentColor) ||
          GetPriority (color) > GetPriority (currentColor))
         mKeyColor[letter] = color;
   }

   // Returns the priority of each letter status
   static int GetPriority (ConsoleColor color) => color switch {
      ConsoleColor.Green => 3,
      ConsoleColor.Blue => 2,
      ConsoleColor.DarkGray => 1,
      _ => 0
   };

   // Reads words from an embedded text file and returns them as an array
   static string[] ReadWordList (string name) {
      var assembly = Assembly.GetExecutingAssembly ();
      string? resourceName = assembly.GetManifestResourceNames ()
         .FirstOrDefault (resource => resource.Replace ('_', ' ')
         .EndsWith (name, StringComparison.OrdinalIgnoreCase))
         ?? throw new FileNotFoundException ($"Embedded resource {name} was not found.");
      using var stream = assembly.GetManifestResourceStream (resourceName)!;
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ()
         .Split (["\r\n", "\r", "\n"], StringSplitOptions.RemoveEmptyEntries)
         .Select (word => word.Trim ().ToUpperInvariant ())
         .Where (word => word.Length == WORDSIZE && word.All (char.IsAsciiLetter))
         .Distinct ()
         .ToArray ();
   }
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Returns true if the game is over</summary>
   public bool IsGameOver { get; private set; }

   /// <summary>Returns the secret word</summary>
   public string SecretWord => mSecretWord;

   /// <summary>Returns the current row</summary>
   public int Row => mRow;

   /// <summary>Returns the letters and their display colors</summary>
   public LetterColor[] Letters => mLetters;

   /// <summary>Returns the keyboard colors</summary>
   public Dictionary<char, ConsoleColor> KeyColor => mKeyColor;
   #endregion

   #region Private Data ---------------------------------------------
   readonly HashSet<string> mValidWords;
   readonly string mSecretWord;
   readonly LetterColor[] mLetters;
   readonly Dictionary<char, ConsoleColor> mKeyColor = [];
   int mRow = 0;
   #endregion

   #region Constants ------------------------------------------------
   public const int ATTEMPTS = 6;
   public const int WORDSIZE = 5;
   #endregion
}
#endregion

#region Struct LetterColor ------------------------------------------
/// <summary>Stores a character and its associated display color</summary>
record struct LetterColor (char letter, ConsoleColor color);
#endregion

#region Enum EState -------------------------------------------------
/// <summary>Represents the possible states of a submitted guess</summary>
enum EState {
   Valid,
   Invalid,
   Correct,
   AttemptsExhausted
}
#endregion