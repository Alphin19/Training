// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Wordle.cs
// Implements the Wordle game by handling user input, word validation and result display.
// ------------------------------------------------------------------------------------------------
using System.Reflection;
using static System.Console;

#region class Wordle ------------------------------------------------------------------------------
class Wordle {
   #region Constructor ----------------------------------------------
   /// <summary>Initializes the game by loading word lists and selecting a secret word</summary>
   public Wordle () {
      mValidWords = [.. ReadWordList ("Validate 1.txt")];
      mSelectWords = ReadWordList ("guess 1.txt");
      if (mSelectWords.Length == 0) throw new InvalidOperationException ("Puzzle word list is empty.");
      mSecretWord = SelectWord ();
      mLetters = new LetterColor[ATTEMPTS * WORDSIZE];
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Runs the game until the word is guessed or attempts are exhausted</summary>
   public void Run () {
      CursorVisible = false;
      try {
         Clear ();
         Display ();
         while (!mGameOver) {
            string guess = ReadGuess ();
            EState state = UpdateState (guess);
            Display ();
            switch (state) {
               case EState.Invalid:
                  PrintMessage ($"{guess} is not a valid word", ConsoleColor.Yellow);
                  break;

               case EState.Correct:
                  PrintMessage ($"You guessed the word {mSecretWord}!", ConsoleColor.Green);
                  break;

               case EState.AttemptsExhausted:
                  PrintMessage ($"The word was {mSecretWord}", ConsoleColor.Red);
                  break;
            }
         }
         SetCursorPosition (0, MESSAGE_ROW + 2);
         WriteLine ("Press any key to exit...");
         ReadKey (true);
      } finally {
         CursorVisible = true;
         ResetColor ();
      }
   }
   #endregion

   #region Implementation ------------------------------------------
   // Displays the complete game board and keyboard
   void Display () {
      int gamePosition = Math.Max (0, WindowWidth / 2 - 5);
      CursorTop = 0;
      for (int i = 0; i < ATTEMPTS; i++) {
         CursorLeft = gamePosition;
         for (int j = 0; j < WORDSIZE; j++) {
            int position = i * WORDSIZE + j;
            LetterColor item = mLetters[position];
            if (item.letter != default) DisplayLetter (item.letter, item.color);
            else if (i == mRow && j == mColumn && !mGameOver)
               DisplayLetter (mCircle, ConsoleColor.White);
            else DisplayLetter (mDot, ConsoleColor.DarkGray);
         }

         WriteLine ();
      }
      int keyPosition = Math.Max (0, WindowWidth / 2 - 7);
      CursorLeft = Math.Max (0, keyPosition - 2);
      WriteLine (new string ('-', 17));
      CursorLeft = keyPosition;
      for (int i = 0; i < 26; i++) {
         char letter = (char)('A' + i);
         DisplayLetter (letter,
            mKeyColor.TryGetValue (letter, out ConsoleColor color) ? color : ConsoleColor.White);
         if ((i + 1) % KEYPERROW == 0) {
            WriteLine ();
            CursorLeft = keyPosition;
         }
      }

      // Clears the previous message
      SetCursorPosition (0, MESSAGE_ROW);
      Write (new string (' ', Math.Max (0, WindowWidth - 1)));
   }

   // Displays a character in the specified foreground color
   void DisplayLetter (char letter, ConsoleColor color) {
      ForegroundColor = color;
      Write ($"{letter} ");
      ResetColor ();
   }

   // Accepts keyboard input and constructs a five-letter guess
   string ReadGuess () {
      while (true) {
         var key = ReadKey (true);
         switch (key.Key) {
            case ConsoleKey.Backspace or ConsoleKey.LeftArrow:
               if (mColumn > 0) {
                  mColumn--;
                  mLetters[mRow * WORDSIZE + mColumn] = default;
                  Display ();
               }
               break;
            case ConsoleKey.Enter:
               if (mColumn == WORDSIZE)
                  return GetGuess ();
               break;
            default:
               if (char.IsAsciiLetter (key.KeyChar) && mColumn < WORDSIZE) {
                  char letter = char.ToUpperInvariant (key.KeyChar);
                  mLetters[mRow * WORDSIZE + mColumn] = new LetterColor (letter, ConsoleColor.White);
                  mColumn++;
                  Display ();
               }
               break;
         }
      }
   }

   // Returns the current five-letter guess
   string GetGuess () {
      char[] letters = new char[WORDSIZE];
      for (int i = 0; i < WORDSIZE; i++)
         letters[i] = mLetters[mRow * WORDSIZE + i].letter;
      return new string (letters);
   }

   // Selects a random word from the puzzle word list
   string SelectWord () => mSelectWords[Random.Shared.Next (mSelectWords.Length)];

   // Displays a centered message in the specified foreground color
   void PrintMessage (string message, ConsoleColor color) {
      int x = Math.Max (0, WindowWidth / 2 - message.Length / 2);
      SetCursorPosition (0, MESSAGE_ROW);
      Write (new string (' ', Math.Max (0, WindowWidth - 1)));
      SetCursorPosition (x, MESSAGE_ROW);
      ForegroundColor = color;
      Write (message);
      ResetColor ();
   }

   // Validates the guess, evaluates letter positions and updates keyboard colors
   EState UpdateState (string guess) {
      if (!mValidWords.Contains (guess)) return EState.Invalid;
      int[] remaining = new int[26];
      int rowStart = mRow * WORDSIZE;
      // Counts the occurrences of each letter in the secret word
      foreach (char letter in mSecretWord) remaining[letter - 'A']++;
      // First pass: identifies letters in their correct positions
      for (int i = 0; i < WORDSIZE; i++) {
         char letter = guess[i];
         if (letter == mSecretWord[i]) {
            mLetters[rowStart + i] = new LetterColor (letter, ConsoleColor.Green);
            remaining[letter - 'A']--;
            UpdateKeyColor (letter, ConsoleColor.Green);
         }
      }
      // Second pass: identifies misplaced and absent letters
      for (int i = 0; i < WORDSIZE; i++) {
         char letter = guess[i];
         int position = rowStart + i;
         if (mLetters[position].color == ConsoleColor.Green) continue;
         int index = letter - 'A';
         if (remaining[index] > 0) {
            mLetters[position] = new LetterColor (letter, ConsoleColor.Blue);
            remaining[index]--;
            UpdateKeyColor (letter, ConsoleColor.Blue);
         } else {
            mLetters[position] = new LetterColor (letter, ConsoleColor.DarkGray);
            UpdateKeyColor (letter, ConsoleColor.DarkGray);
         }
      }
      mRow++;
      mColumn = 0;
      if (guess == mSecretWord) {
         mGameOver = true;
         return EState.Correct;
      }
      if (mRow == ATTEMPTS) {
         mGameOver = true;
         return EState.AttemptsExhausted;
      }
      return EState.Valid;
   }

   // Updates keyboard color based on the highest priority color
   void UpdateKeyColor (char letter, ConsoleColor color) {
      if (!mKeyColor.TryGetValue (letter, out ConsoleColor currentColor) ||
          GetPriority (color) > GetPriority (currentColor))
         mKeyColor[letter] = color;
   }

   // Returns the priority of each letter status
   int GetPriority (ConsoleColor color) => color switch {
      ConsoleColor.Green => 3,
      ConsoleColor.Blue => 2,
      ConsoleColor.DarkGray => 1,
      _ => 0
   };

   // Reads words from an embedded text file and returns them as an array
   string[] ReadWordList (string name) {
      var assembly = Assembly.GetExecutingAssembly ();
      string? resourceName = assembly.GetManifestResourceNames ()
         .FirstOrDefault (resource => resource.Replace ('_', ' ').
         EndsWith (name, StringComparison.OrdinalIgnoreCase)) ?? throw new FileNotFoundException (
            $"Embedded resource {name} was not found.");
      using var stream = assembly.GetManifestResourceStream (resourceName)!;
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ()
         .Split (["\r\n", "\r", "\n"],
            StringSplitOptions.RemoveEmptyEntries).Select (word => word.Trim ().ToUpperInvariant ())
         .Where (word => word.Length == WORDSIZE && word.All (char.IsAsciiLetter)).Distinct ()
         .ToArray ();
   }
   #endregion

   #region Private Data ---------------------------------------------
   readonly HashSet<string> mValidWords;
   readonly string[] mSelectWords;
   readonly string mSecretWord;
   LetterColor[] mLetters;
   Dictionary<char, ConsoleColor> mKeyColor = [];
   int mRow = 0, mColumn = 0;
   bool mGameOver = false;
   const char mCircle = '\u25cc';
   const char mDot = '\u00b7';
   #endregion

   #region Constants ------------------------------------------------
   const int KEYPERROW = 7;
   const int ATTEMPTS = 6;
   const int WORDSIZE = 5;
   const int MESSAGE_ROW = 15;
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