using System;
using System.Collections.Generic;

namespace inventory_stacks;

public class ItemStack {
    private static StringComparer ITEM_COMPARER = StringComparer.OrdinalIgnoreCase;

    private string item;
    private int count;
    private int maxCount = 999;

    public ItemStack(string item, int count) {
        if (string.IsNullOrWhiteSpace(item)) {
            throw new ArgumentException("Укажите название предмета.");
        }

        this.item = item.Trim();
        if (ITEM_COMPARER.Equals(this.item, "Факел")) {
            maxCount = 99;
        }

        if (count < 1 || count > maxCount) {
            throw new ArgumentOutOfRangeException("count", "Для предмета «" + this.item + "» допустимо от 1 до " + maxCount + " штук.");
        }

        this.count = count;
    }

    public int Count {
        get {
            return count;
        }
    }

    public static ItemStack operator +(ItemStack first, ItemStack second) {
        int total = getCombinedCount(first, second);
        if (total > first.maxCount) {
            throw new InvalidOperationException("Сумма превышает максимальный размер стопки.");
        }

        return new ItemStack(first.item, total);
    }

    public static ItemStack operator -(ItemStack stack, int amount) {
        if (amount < 1 || amount >= stack.count) {
            throw new InvalidOperationException("Нужно убрать хотя бы один предмет и хотя бы один оставить.");
        }

        return new ItemStack(stack.item, stack.count - amount);
    }

    public List<ItemStack> Split(int parts) {
        if (parts < 1 || parts > count) {
            throw new InvalidOperationException("Нельзя разделить стопку на столько частей.");
        }

        int partSize = count / parts;
        int remainder = count % parts;

        List<ItemStack> result = new List<ItemStack>(parts);
        result.Add(new ItemStack(item, partSize + remainder));
        for (int i = 1; i < parts; i++) {
            result.Add(new ItemStack(item, partSize));
        }

        return result;
    }

    public List<ItemStack> SplitWithOverflow(ItemStack other) {
        int total = getCombinedCount(this, other);
        List<ItemStack> result = new List<ItemStack>();
        result.Add(new ItemStack(item, Math.Min(total, maxCount)));
        if (total > maxCount) {
            result.Add(new ItemStack(item, total - maxCount));
        }

        return result;
    }

    public override bool Equals(object other) {
        if (!(other is ItemStack)) {
            return false;
        }

        ItemStack stack = (ItemStack)other;
        return ITEM_COMPARER.Equals(item, stack.item) && count == stack.count;
    }

    public override int GetHashCode() {
        return HashCode.Combine(ITEM_COMPARER.GetHashCode(item), count);
    }

    public static bool operator ==(ItemStack first, ItemStack second) {
        if (ReferenceEquals(first, second)) {
            return true;
        }

        return !ReferenceEquals(first, null) && first.Equals(second);
    }

    public static bool operator !=(ItemStack first, ItemStack second) {
        return !(first == second);
    }

    public override string ToString() {
        return item + " x" + count;
    }

    private static int getCombinedCount(ItemStack first, ItemStack second) {
        if (!ITEM_COMPARER.Equals(first.item, second.item)) {
            throw new InvalidOperationException("Объединять можно только одинаковые предметы.");
        }

        return first.count + second.count;
    }
}
