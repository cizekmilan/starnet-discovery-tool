using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace CDPSniffer
{
    [TestClass]
    public class BoundedListTests
    {
        [TestMethod]
        public void Add_ExceedingCapacity_RemovesOldestItems()
        {
            BoundedList<int> items = new BoundedList<int>(3);
            items.Add(1);
            items.Add(2);
            items.Add(3);
            items.Add(4);

            CollectionAssert.AreEqual(new[] { 2, 3, 4 }, items.ToArray());
        }

        [TestMethod]
        public void AddRange_ExceedingCapacity_KeepsNewestItems()
        {
            BoundedList<int> items = new BoundedList<int>(2);

            items.AddRange(new[] { 1, 2, 3, 4 });

            CollectionAssert.AreEqual(new[] { 3, 4 }, items.ToArray());
        }

        [TestMethod]
        public void CapacityOfOne_KeepsOnlyTheNewestItem()
        {
            BoundedList<int> items = new BoundedList<int>(1);
            items.Add(1);
            items.Add(2);

            CollectionAssert.AreEqual(new[] { 2 }, items.ToArray());
        }

        [TestMethod]
        public void ReducingCapacity_RemovesOldestItemsImmediately()
        {
            BoundedList<int> items = new BoundedList<int>(4);
            items.AddRange(new[] { 1, 2, 3, 4 });

            items.MaxItemCount = 2;

            CollectionAssert.AreEqual(new[] { 3, 4 }, items.ToArray());
        }

        [TestMethod]
        public void CapacityMustBePositive()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BoundedList<int>(0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BoundedList<int>(-1));
        }
    }
}
