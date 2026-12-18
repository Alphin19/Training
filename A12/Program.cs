// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Entry point for the wordle game.
// ------------------------------------------------------------------------------------------------using System.Text;
using static System.Console;
using System.Text;

Wordle wordle = new ();
WordleView view = new (wordle);
OutputEncoding = new UnicodeEncoding ();
view.Run ();