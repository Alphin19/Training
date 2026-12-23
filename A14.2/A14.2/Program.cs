// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Console based Wordle game
// ------------------------------------------------------------------------------------------------
using System.Reflection;
using System.Text;
using static System.Console;
using static System.ConsoleColor;

namespace WordleGame;

#region class Wordle ------------------------------------------------------------------------------
/// <summary>Handles the game state, key presses and display of the board</summary>
public class Wordle {
   #region Constructor ----------------------------------------------
   /// <summary>Loads the word lists and picks the secret word</summary>
   /// <param name="secret">Forces the secret word (used by the tests), random if null</param>
   public Wordle (string? secret = null) {
      mDict = LoadStrings ("dict-5.txt");
      if (secret == null) {
         var puzzle = LoadStrings ("puzzle-5.txt");
         secret = puzzle[new Random ().Next (puzzle.Length)];
      }
      mWord = secret.ToUpper ();
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Runs the game till the word is found or all tries are used</summary>
   public void Run () {
      ClearScreen ();
      DisplayBoard ();
      while (!GameOver) {
         UpdateGameState (ReadKey (true));
         DisplayBoard ();
      }
      PrintResult ();
      Put (mCenter - 11, RESULTY + 4, White, "Press any key to quit");
      ReadKey ();
      WriteLine ();
   }

   /// <summary>Updates the game state based on the key the user pressed</summary>
   public void UpdateGameState (ConsoleKeyInfo info) {
      if (GameOver) return;
      mBadWord = null;
      if (info.Key is ConsoleKey.LeftArrow or ConsoleKey.Backspace && mX > 0) {
         // Erase the last character
         Set (--mX, ' ');
         return;
      }
      if (info.Key is ConsoleKey.Enter && mX == LETTERS) {
         // Submit the word, only if it is in the dictionary
         if (!mDict.Contains (mGuess[mY])) {
            mBadWord = mGuess[mY];
            return;
         }
         mX = 0;
         if (mGuess[mY++] == mWord) mSucceeded = true;
         else if (mY == TRIES) mFailed = true;
         return;
      }
      char ch = char.ToUpper (info.KeyChar);
      if (ch is >= 'A' and <= 'Z' && mX < LETTERS) Set (mX++, ch);

      // Sets a character in the current guess
      void Set (int x, char ch) {
         var array = mGuess[mY].ToCharArray ();
         array[x] = ch;
         mGuess[mY] = new string (array);
      }
   }

   /// <summary>Writes the board (and the result, if the game is over) to a text file.
   /// Colors are marked as {green}, [blue], (dark gray) and &lt;yellow&gt;</summary>
   public void SaveBoard (string file) {
      mOutput = new StringBuilder ();
      mRow = -1;
      DisplayBoard ();
      if (GameOver) PrintResult ();
      File.WriteAllText (file, mOutput.AppendLine ().ToString ());
      mOutput = null;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Set up suitable colors and clear the screen
   void ClearScreen () {
      BackgroundColor = Black;
      Clear ();
      mCenter = WindowWidth / 2;
      CursorVisible = false;
      OutputEncoding = Encoding.Unicode;
   }

   // Display the current state of the board
   void DisplayBoard () {
      // The grid of guesses
      for (int y = 0; y < TRIES; y++) {
         var colors = y < mY ? Score (mGuess[y]) : null;
         for (int x = 0; x < LETTERS; x++) {
            char ch = mGuess[y][x];
            if (ch == ' ') ch = '\u00b7';
            if (x == mX && y == mY) ch = '\u25cc';
            Put (mCenter - 7 + x * 3, GRIDY + y * 2, colors?[x] ?? Gray, ch);
         }
      }

      // The keyboard hint display
      int left = mCenter - 16;
      Put (left, KBDY - 2, DarkGray, new string ('_', 31));
      for (int i = 0; i < 26; i++) {
         char ch = (char)('A' + i);
         Put (left + i % 7 * 5, KBDY + i / 7, KeyColor (ch), ch);
      }

      // Message for a word which is not in the dictionary
      string error = mBadWord != null ? $"{mBadWord} is not a word" : new string (' ', 20);
      Put (mCenter - 10, RESULTY + 1, Yellow, error);
   }

   // Returns the color of each letter of a submitted guess. A letter is marked (green or blue)
   // only as many times as it occurs in the secret word, and green gets the first priority
   ConsoleColor[] Score (string guess) {
      var colors = new ConsoleColor[LETTERS];
      var unmatched = new List<char> ();
      for (int i = 0; i < LETTERS; i++) {
         if (guess[i] == mWord[i]) colors[i] = Green;
         else unmatched.Add (mWord[i]);
      }
      for (int i = 0; i < LETTERS; i++)
         if (colors[i] != Green) colors[i] = unmatched.Remove (guess[i]) ? Blue : DarkGray;
      return colors;
   }

   // Returns the color of a letter in the keyboard
   ConsoleColor KeyColor (char ch) {
      if (mY == 0) return White;                                        // Nothing submitted yet
      string recent = mGuess[mY - 1];
      if (recent.Contains (ch) && mWord.Contains (ch))                  // In the recent guess
         return Enumerable.Range (0, LETTERS).Any (i => recent[i] == ch && mWord[i] == ch) ? Green : Blue;
      return mGuess.Take (mY).Any (a => a.Contains (ch)) ? DarkGray : White;
   }

   // Print the final result
   void PrintResult () {
      Put (mCenter - 16, RESULTY, Gray, new string ('_', 31));
      if (mSucceeded) Put (mCenter - 15, RESULTY + 2, Green, $"You found the word in {mY} tries");
      else Put (mCenter - 13, RESULTY + 2, Yellow, $"Sorry - the word was {mWord}");
   }

   // Writes to the console, or to the text buffer while saving the board
   void Put (int x, int y, ConsoleColor color, object data) {
      if (mOutput != null) {
         if (mRow != -1 && y != mRow) mOutput.AppendLine ();
         mRow = y;
         mOutput.Append (color switch {
            Green => $"{{{data}}}",
            Blue => $"[{data}]",
            DarkGray => $"({data})",
            Yellow => $"<{data}>",
            _ => $" {data} "
         });
         return;
      }
      CursorLeft = x; CursorTop = y; ForegroundColor = color;
      Write (data);
      ResetColor ();
   }

   // Loads strings from an assembly-manifest resource file
   static string[] LoadStrings (string file) {
      using var stream = Assembly.GetExecutingAssembly ().GetManifestResourceStream ($"Wordle.data.{file}")
         ?? throw new FileNotFoundException ($"Resource not found: {file}");
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ().Split ('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
   }
   #endregion

   #region Private data ---------------------------------------------
   const int TRIES = 6, LETTERS = 5;
   const int GRIDY = 1, KBDY = 14, RESULTY = 18;   // Screen rows

   bool GameOver => mSucceeded || mFailed;
   bool mSucceeded;           // User succeeded in guessing the word
   bool mFailed;              // User failed to guess the word
   readonly string[] mDict;   // The dictionary of all possible words
   readonly string mWord;     // The secret word
   readonly string[] mGuess = { "     ", "     ", "     ", "     ", "     ", "     " };
   int mY;                    // The word we're typing into now
   int mX;                    // The letter within that word we're typing in
   string? mBadWord;          // Set if the user types a word not in the dictionary
   int mCenter = 16;          // Center column of the console window
   StringBuilder? mOutput;    // Non-null while saving the board to a file
   int mRow;                  // Last row written to mOutput
   #endregion
}
#endregion

#region class Program -----------------------------------------------------------------------------
class Program {
   static void Main () => new Wordle ().Run ();
}
#endregion

