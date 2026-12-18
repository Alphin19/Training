// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleView.cs
// Implements the Wordle game Console UI Logic.
// ------------------------------------------------------------------------------------------------
using static System.Console;

#region class WordleView --------------------------------------------------------------------------
class WordleView {
   #region Constructor ----------------------------------------------------------------------------
   readonly Wordle mGame;
   int mColumn = 0;
   string mMessage = "";

   public WordleView (Wordle game) => mGame = game;
   #endregion

   #region Public Methods -------------------------------------------------------------------------
   // Runs the game
   public void Run () {
      CursorVisible = false;
      Clear ();
      try {
         Display ();
         while (!mGame.IsGameOver) {
            ConsoleKeyInfo key = ReadKey (true);
            mMessage = "";
            switch (key.Key) {
               case ConsoleKey.Backspace or ConsoleKey.LeftArrow:
                  if (mColumn > 0) {
                     mColumn--;
                     mGame.Letters[mGame.Row * Wordle.WORDSIZE + mColumn] = new ('\0', ConsoleColor.White);
                  }
                  break;
               case ConsoleKey.Enter:
                  if (mColumn == Wordle.WORDSIZE) {
                     string guess = GetGuess ();
                     EState state = mGame.UpdateState (guess);
                     if (state == EState.Invalid) mMessage = "Invalid word";
                     else {
                        mColumn = 0;
                        if (state == EState.Correct)
                           mMessage = $"You found the word in {mGame.Row} tries";
                        else if (state == EState.AttemptsExhausted)
                           mMessage = $"The word was {mGame.SecretWord}";
                     }
                  }
                  break;
               default:
                  if (char.IsAsciiLetter (key.KeyChar) && mColumn < Wordle.WORDSIZE) {
                     char letter = char.ToUpperInvariant (key.KeyChar);
                     mGame.Letters[mGame.Row * Wordle.WORDSIZE + mColumn] =
                        new (letter, ConsoleColor.White);
                     mColumn++;
                  }
                  break;
            }
            Display ();
         }
         SetCursorPosition (0, 27);
         Write (new string (' ', WindowWidth));
         SetCursorPosition (0, 27);
         Write ("Press any key to quit".PadLeft ((WindowWidth + 21) / 2));
         ReadKey (true);
      } finally {
         ResetColor ();
         CursorVisible = true;
      }
   }
   #endregion

   #region Implementation -------------------------------------------------------------------------
   // Displays the game
   void Display () {
      if (mWindowWidth != WindowWidth) {
         Clear ();
         mWindowWidth = WindowWidth;
      }
      int boardX = Math.Max (0, (mWindowWidth - 15) / 2);
      int lineX = Math.Max (0, (mWindowWidth - 36) / 2);
      int keyboardX = Math.Max (0, (mWindowWidth - 21) / 2);
      // Display word grid
      for (int row = 0; row < Wordle.ATTEMPTS; row++) {
         SetCursorPosition (boardX, row * 2);
         for (int col = 0; col < Wordle.WORDSIZE; col++) {
            int index = row * Wordle.WORDSIZE + col;
            LetterColor item = mGame.Letters[index];
            if (item.letter != '\0') DisplayLetter (item.letter, item.color);
            else if (row == mGame.Row && col == mColumn && !mGame.IsGameOver) Write ('\u25cc');
            else Write ('\u00b7');
            Write ("  ");
         }
      }
      // Separator above keyboard
      SetCursorPosition (lineX, 13);
      Write (new string ('─', 36));
      // Display alphabetical keyboard
      SetCursorPosition (keyboardX, 15);
      for(int i = 0; i < 26; i++) {
         char c = (char)('A' + i);
         ConsoleColor color = mGame.KeyColor.TryGetValue (c, out var keyColor)
               ? keyColor : ConsoleColor.White;
         DisplayLetter (c, color);
         Write ("  ");
         if (i % 7 == 6) {
            WriteLine ();
            CursorLeft = keyboardX;
         }
      }
      // Separator below keyboard
      SetCursorPosition (lineX, 20);
      Write (new string ('─', 36));
      // Display centred message
      SetCursorPosition (0, 23);
      Write (new string (' ', WindowWidth));
      int messageX = Math.Max (0, (WindowWidth - mMessage.Length) / 2);
      SetCursorPosition (messageX, 23);
      ForegroundColor = ConsoleColor.Green;
      Write (mMessage);
      ResetColor ();
   }

   // Displays a coloured letter
   void DisplayLetter (char letter, ConsoleColor color) {
      ForegroundColor = color;
      Write (letter);
      ResetColor ();
   }

   // Gets the entered word
   string GetGuess () {
      return new string (
         Enumerable.Range (0, Wordle.WORDSIZE)
         .Select (i => mGame.Letters[mGame.Row * Wordle.WORDSIZE + i].letter).ToArray ());
   }
   #endregion
   int mWindowWidth = WindowWidth;
}
#endregion