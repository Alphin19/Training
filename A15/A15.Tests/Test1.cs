// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// Test1.cs
// Tests the Priority Queue implementation.
// ------------------------------------------------------------------------------------------------
using PriorityQueue;

#region class CustomPriorityQueueTest -------------------------------------------------------------
[TestClass]
///<summary>Tests the Priority Queue implementation</summary>
public sealed class CustomPriorityQueueTest {
   #region Constructor ----------------------------------------------
   public CustomPriorityQueueTest () => mQueue = new ();
   #endregion

   #region Tests ----------------------------------------------------
   [TestMethod]
   /// <summary>Tests dequeue operation on an empty Queue</summary>
   public void TestEmptyDequeue () {
      mQueue.Clear ();
      mQueue.Enqueue (45);
      bool isThrown = false;
      for (int i = 0; i < 2; i++) {
         try {
            mQueue.Dequeue ();
         } catch (InvalidOperationException) {
            isThrown = true;
         }
      }
      Assert.IsTrue (isThrown);
      Assert.IsTrue (mQueue.IsEmpty);
   }

   [TestMethod]
   /// <summary>Tests enqueue and dequeue operations with multiple elements</summary>
   public void TestEnqueueDequeue () {
      mQueue.Clear ();
      List<int> nums = [85, 42, 96, 27, 42, 18, 9, 51, 33, 0, -34];
      nums.ForEach (mQueue.Enqueue);
      nums.Sort ();
      int idx = 0,
      count = nums.Count;
      while (!mQueue.IsEmpty) {
         Assert.AreEqual (count--, mQueue.Count);
         Assert.AreEqual (nums[idx++], mQueue.Dequeue ());
      }
   }

   [TestMethod]
   /// <summary>Tests enqueue and dequeue operations with randomly generated elements</summary>
   public void TestRandom () {
      mQueue.Clear ();
      Random random = new ();
      List<int> nums = [];
      for (int i = 0; i < 10; i++) {
         int n = random.Next (100);
         mQueue.Enqueue (n);
         nums.Add (n);
      }
      nums.Sort ();
      int idx = 0;
      while (!mQueue.IsEmpty) Assert.AreEqual (nums[idx++], mQueue.Dequeue ());
   }
   #endregion

   #region Private data ---------------------------------------------
   MyPriorityQueue<int> mQueue;
   #endregion
}
#endregion