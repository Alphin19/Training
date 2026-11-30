// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Entry point for the Wordle game.
// ------------------------------------------------------------------------------------------------
using System.Text;

#region class Program -----------------------------------------------------------------------------
class Program {
   #region Methods --------------------------------------------------
   /// <summary>Starts the Wordle game</summary>
   static void Main () {
      Console.OutputEncoding = Encoding.UTF8;
      Console.InputEncoding = Encoding.UTF8;
      Wordle game = new ();
      game.Run ();
   }
   #endregion
}
#endregion