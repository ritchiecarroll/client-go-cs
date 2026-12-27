namespace go.github.com.peterbourgon;

using sync = sync_package;
using btree = go.github.com.google.btree_package;
using go.github.com.google;

partial class diskv_package {

partial interface Index {
    void Initialize(LessFunction less, /*<-*/channel<@string> keys);
    void Insert(@string key);
    void Delete(@string key);
    slice<@string> Keys(@string from, nint n);
}

public delegate bool LessFunction(@string _Δp0, @string _Δp1);

partial struct btreeString {
    internal @string s;
    internal LessFunction l;
}

internal static partial bool Less⁔(/*this*/ btreeString s, btree.Item i) {
    return s.l(s.s, i._<btreeString>().s);
}

partial struct BTreeIndex {
    /*embed*/ public sync_package.RWMutex RWMutex;
    /*embed*/ public LessFunction LessFunction;
    /*embed*/ public ж<go.github.com.google.btree_package.BTree> BTree;
}

internal static void Initialize⁔(/*this*/ ж<BTreeIndex> Ꮡi, LessFunction less, /*<-*/channel<@string> keys) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var i = ref Ꮡi.DerefOrNull();

    Ꮡi.of(BTreeIndex.ᏑRWMutex).Lock();
    /* defer i.Unlock() */ ᒐd1 = true;
    i.LessFunction = less;
    i.BTree = rebuild(less, keys);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡi.of(BTreeIndex.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void Insert⁔(/*this*/ ж<BTreeIndex> Ꮡi, @string key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var i = ref Ꮡi.DerefOrNull();

    Ꮡi.of(BTreeIndex.ᏑRWMutex).Lock();
    /* defer i.Unlock() */ ᒐd1 = true;
    if (i.BTree == nil || i.LessFunction == nil) {
        throw panic("uninitialized index");
    }
    i.BTree.ReplaceOrInsert(new btreeString(s: key, l: i.LessFunction));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡi.of(BTreeIndex.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void Delete⁔(/*this*/ ж<BTreeIndex> Ꮡi, @string key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var i = ref Ꮡi.DerefOrNull();

    Ꮡi.of(BTreeIndex.ᏑRWMutex).Lock();
    /* defer i.Unlock() */ ᒐd1 = true;
    if (i.BTree == nil || i.LessFunction == nil) {
        throw panic("uninitialized index");
    }
    i.BTree.Delete(new btreeString(s: key, l: i.LessFunction));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡi.of(BTreeIndex.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static slice<@string> Keys⁔(/*this*/ ж<BTreeIndex> Ꮡi, @string from, nint n) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var i = ref Ꮡi.DerefOrNull();

    Ꮡi.of(BTreeIndex.ᏑRWMutex).RLock();
    /* defer i.RUnlock() */ ᒐd1 = true;

    if (i.BTree == nil || i.LessFunction == nil) {
        throw panic("uninitialized index");
    }

    if (i.BTree.Len() <= 0) {
        return [];
    }

    var btreeFrom = new btreeString(s: from, l: i.LessFunction);
    var skipFirst = true;
    if (len(from) <= 0 || !i.BTree.Has(btreeFrom)) {
        btreeFrom = new btreeString(s: "", l: [GoFunc("(*BTreeIndex).Keys.func1")] (@string _Δp0, @string _Δp1) => true);
        skipFirst = false;
    }

    ref var keys = ref heap<slice<@string>>(slice<@string>([]), out var Ꮡkeys);
    var iterator = [GoFunc("(*BTreeIndex).Keys.func2")] (btree.Item iΔ1) => {
        Ꮡkeys.ValueSlot = append(Ꮡkeys.ValueSlot, iΔ1._<btreeString>().s);
        return len(Ꮡkeys.ValueSlot) < n;
    };
    i.BTree.AscendGreaterOrEqual(btreeFrom, (iterator is {} fnᴛ1 ? new btree.ItemIterator(fnᴛ1) : null));

    if (skipFirst && len(keys) > 0) {
        keys = keys[1..];
    }

    return keys;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡi.of(BTreeIndex.ᏑRWMutex).RUnlock(); ᒐ.Run(); } }

internal static ж<btree.BTree> rebuild(LessFunction less, /*<-*/channel<@string> keys) {
    var tree = btree.New(2);
    foreach (var key in keys) {
        tree.ReplaceOrInsert(new btreeString(s: key, l: less));
    }
    return tree;
}

} // end diskv_package
