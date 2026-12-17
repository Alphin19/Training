// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// Test1.cs
// Tests the Priority queue implementation.
// ------------------------------------------------------------------------------------------------
using PriorityQueue;

#region class CustomPriorityQueueTest -------------------------------------------------------------
[TestClass]
///<summary>Tests the Priority queue implementation</summary>
public sealed class CustomPriorityQueueTest {
   #region Constructor ----------------------------------------------
   public CustomPriorityQueueTest () => queue = new ();
   #endregion

   #region Tests ----------------------------------------------------
   [TestMethod]
   /// <summary>Tests dequeue operation on an empty queue</summary>
   public void TestEmptyDequeue () {
      queue.Clear ();
      queue.Enqueue (45);
      bool isThrown = false;
      for (int i = 0; i < 2; i++) {
         try {
            queue.Dequeue ();
         } catch (InvalidOperationException) {
            isThrown = true;
         }
      }
      Assert.IsTrue (isThrown);
      Assert.IsTrue (queue.IsEmpty);
   }

   [TestMethod]
   /// <summary>Tests enqueue and dequeue operations with multiple elements</summary>
   public void TestEnqueueDequeue () {
      queue.Clear ();
      List<int> nums = [85, 42, 96, 27, 42, 18, 9, 51, 33, 0, -34];
      nums.ForEach (queue.Enqueue);
      nums.Sort ();
      int idx = 0,
      count = nums.Count;
      while (!queue.IsEmpty) {
         Assert.AreEqual (count--, queue.Count);
         Assert.AreEqual (nums[idx++], queue.Dequeue ());
      }
   }

   [TestMethod]
   /// <summary>Tests enqueue and dequeue operations with randomly generated elements</summary>
   public void TestRandom () {
      queue.Clear ();
      Random random = new ();
      List<int> nums = [];
      for (int i = 0; i < 10; i++) {
         int n = random.Next (100);
         queue.Enqueue (n);
         nums.Add (n);
      }
      nums.Sort ();
      int idx = 0;
      while (!queue.IsEmpty) Assert.AreEqual (nums[idx++], queue.Dequeue ());
   }
   #endregion

   #region Private data ---------------------------------------------
   MyPriorityQueue<int> queue;
   #endregion
}
#endregion