using System;
using System.Collections.Generic;
using NUnit.Framework;
using inventory_stacks;

public class ItemStackTests {
    [Test]
    public void Split_DistributesRemainderToFirstStack() {
        List<ItemStack> result = new ItemStack("Камень", 10).Split(3);
        Assert.That(getCounts(result), Is.EqualTo(new int[] { 4, 3, 3 }));
    }

    [Test]
    public void Operators_CombineSubtractAndCompareByValue() {
        ItemStack first = new ItemStack("Камень", 10);
        ItemStack second = new ItemStack("камень", 5);
        ItemStack expected = new ItemStack("Камень", 15);

        Assert.That(first + second == expected, Is.True);
        Assert.That(expected - 5 == first, Is.True);
        Assert.That(first != second, Is.True);
        Assert.That(first.Equals(new ItemStack("камень", 10)), Is.True);
        Assert.That(first.Equals(second), Is.False);
        Assert.That(new ItemStack("камень", 10).GetHashCode(), Is.EqualTo(first.GetHashCode()));
        Assert.That(first == null, Is.False);
    }

    [Test]
    public void InvalidOperations_ThrowWithoutChangingStacks() {
        ItemStack stones = new ItemStack("Камень", 2);
        ItemStack torches = new ItemStack("Факел", 4);

        Assert.Throws<InvalidOperationException>(() => {
            ItemStack result = stones + torches;
            Assert.Fail(result.ToString());
        });
        Assert.Throws<InvalidOperationException>(() => {
            ItemStack result = stones - stones.Count;
            Assert.Fail(result.ToString());
        });
        Assert.Throws<InvalidOperationException>(() => stones.Split(3));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItemStack("Факел", 100));
        Assert.That(stones.Count, Is.EqualTo(2));
    }

    [TestCase("Камень", 700, 500, 999, 201)]
    [TestCase("Факел", 90, 20, 99, 11)]
    public void SplitWithOverflow_RespectsItemLimit(string item, int first, int second, int full, int remainder) {
        List<ItemStack> result = new ItemStack(item, first).SplitWithOverflow(new ItemStack(item, second));
        Assert.That(getCounts(result), Is.EqualTo(new int[] { full, remainder }));
    }

    private static int[] getCounts(List<ItemStack> stacks) {
        int[] counts = new int[stacks.Count];
        for (int i = 0; i < stacks.Count; i++) {
            counts[i] = stacks[i].Count;
        }

        return counts;
    }
}
