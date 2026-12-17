// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Priority queue implementation.
// ------------------------------------------------------------------------------------------------
namespace PriorityQueue;

#region Class MyPriorityQueue ---------------------------------------------------------------------
public class MyPriorityQueue<T> where T : IComparable<T> {
   #region Properties -----------------------------------------------
   /// <summary>Returns true if the queue contains no elements</summary>
   public bool IsEmpty => Count == 0;

   /// <summary>Returns the number of elements in the queue</summary>
   public int Count => mItems.Count;

   /// <summary>Removes all elements</summary>
   public void Clear () => mItems.Clear ();
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds an element and maintains the heap property</summary>
   public void Enqueue (T value) {
      mItems.Add (value);
      MoveUp (Count - 1);
   }

   /// <summary>Removes and returns the smallest element</summary>
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("Queue is empty.");
      T result = mItems[0];
      int lastIndex = Count - 1;
      mItems[0] = mItems[lastIndex];
      mItems.RemoveAt (lastIndex);
      if (!IsEmpty) MoveDown (0);
      return result;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Moves an element towards the root
   void MoveUp (int index) {
      while (index > 0) {
         int parent = (index - 1) / 2;
         if (mItems[index].CompareTo (mItems[parent]) >= 0) break;
         Swap (index, parent);
         index = parent;
      }
   }

   // Moves an element towards the leaves
   void MoveDown (int index) {
      while (true) {
         int left = 2 * index + 1, right = 2 * index + 2, smallest = index;
         if (left < Count && mItems[left].CompareTo (mItems[smallest]) < 0) smallest = left;
         if (right < Count && mItems[right].CompareTo (mItems[smallest]) < 0) smallest = right;
         if (smallest == index) break;
         Swap (index, smallest);
         index = smallest;
      }
   }

   // Exchanges two elements
   void Swap (int first, int second) => (mItems[first], mItems[second]) = (mItems[second], mItems[first]);
   #endregion

   #region Private data ---------------------------------------------
   readonly List<T> mItems = [];
   #endregion
}
#endregion