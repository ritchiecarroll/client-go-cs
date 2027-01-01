// Copyright 2014-2022 Google Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.github.com.google;

using fmt = fmt_package;
using io = io_package;
using sort = sort_package;
using strings = strings_package;
using sync = sync_package;

partial class btree_package {

partial interface Item {
    bool Less(Item than);
}

public static UntypedInt DefaultFreeListSize => 32;

partial struct FreeListG<T> {
    internal sync.Mutex mu;
    internal slice<ж<node<T>>> freelist;
}

public static ж<FreeListG<T>> NewFreeListG<T>(nint size) {
    return Ꮡ(new FreeListG<T>(freelist: new slice<ж<node<T>>>(0, size)));
}

internal static ж<node<T>> /*n*/ newNode⁔<T>(/*this*/ ж<FreeListG<T>> Ꮡf) {
    ж<node<T>> n = default;
    ref var f = ref Ꮡf.DerefOrNull();

    f.mu.Lock();
    nint index = len(f.freelist) - 1;
    if (index < 0) {
        f.mu.Unlock();
        return @new<node<T>>();
    }
    n = f.freelist[index];
    f.freelist[index] = default;
    f.freelist = f.freelist.slice(0, index);
    f.mu.Unlock();
    return n;
}

internal static bool /*out*/ freeNode⁔<T>(/*this*/ ж<FreeListG<T>> Ꮡf, ж<node<T>> n) {
    bool @out = default;
    ref var f = ref Ꮡf.DerefOrNull();

    f.mu.Lock();
    if (len(f.freelist) < cap(f.freelist)) {
        f.freelist = append(f.freelist, n);
        @out = true;
    }
    f.mu.Unlock();
    return @out;
}

public delegate bool ItemIteratorG<T>(T item);

partial interface Ordered<ΔT> /*operators = Sum, Comparable, Ordered*/ {
    //  Type constraints: ~int | ~int8 | ~int16 | ~int32 | ~int64 | ~uint | ~uint8 | ~uint16 | ~uint32 | ~uint64 | ~float32 | ~float64 | ~string
    // Derived operators: +, ==, !=, <, <=, >, >=
}

public static LessFunc<T> Less<T>()
    where T : /* Ordered */ IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return [GoFunc("Less[...].func1")] (T a, T b) => a < b;
}

public static ж<BTreeG<T>> NewOrderedG<T>(nint degree)
    where T : /* Ordered */ IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return NewG<T>(degree, Less<T>());
}

public static ж<BTreeG<T>> NewG<T>(nint degree, LessFunc<T> less) {
    return NewWithFreeListG<T>(degree, less, NewFreeListG<T>(DefaultFreeListSize));
}

public static ж<BTreeG<T>> NewWithFreeListG<T>(nint degree, LessFunc<T> less, ж<FreeListG<T>> f) {
    if (degree <= 1) {
        throw panic("bad degree");
    }
    return Ꮡ(new BTreeG<T>(
        degree: degree,
        cow: Ꮡ(new copyOnWriteContext<T>(freelist: f, less: less))
    ));
}

partial struct items<T> /*[]T*/;

internal static void insertAt⁔<T>(/*this*/ ref items<T> s, nint index, T item) {
    item = item.ΔCopy();

    T zero = builtin.GoZero<T>();
    s = append(s, zero.ΔCopy());
    if (index < len(s)) {
        copy((s).slice(index + 1), (s).slice(index));
    }
    assign(ref (s)[index], item);
}

internal static T removeAt⁔<T>(/*this*/ ref items<T> s, nint index) {
    var item = (s)[index].ΔCopy();
    copy((s).slice(index), (s).slice(index + 1));
    T zero = builtin.GoZero<T>();
    assign(ref (s)[len(s) - 1], zero);
    s = (s).slice(0, len(s) - 1);
    return item;
}

internal static T /*out*/ pop⁔<T>(/*this*/ ref items<T> s) {
    T @out = builtin.GoZero<T>();

    nint index = len(s) - 1;
    @out = (s)[index].ΔCopy();
    T zero = builtin.GoZero<T>();
    assign(ref (s)[index], zero);
    s = (s).slice(0, index);
    return @out;
}

internal static void truncate⁔<T>(/*this*/ ref items<T> s, nint index) {
    items<T> toClear = default;
    (s, toClear) = ((s).slice(0, index), (s).slice(index));
    T zero = builtin.GoZero<T>();
    for (nint i = 0; i < len(toClear); i++) {
        assign(ref toClear[i], zero);
    }
}

internal static (nint index, bool found) find⁔<T>(/*this*/ items<T> s, T item, Func<T, T, bool> less) {
    item = item.ΔCopy();

    var sʗ1 = s;
    nint i = sort.Search(len(s), [GoFunc("items[...].find.func1")] (nint iΔ1) => less(item, sʗ1[iΔ1]));
    if (i > 0 && !less(s[i - 1], item)) {
        return (i - 1, true);
    }
    return (i, false);
}

partial struct node<T> {
    internal items<T> items;
    internal items<ж<node<T>>> children;
    internal ж<copyOnWriteContext<T>> cow;
}

internal static ж<node<T>> mutableFor⁔<T>(/*this*/ ж<node<T>> Ꮡn, ж<copyOnWriteContext<T>> Ꮡcow) {
    ref var n = ref Ꮡn.DerefOrNull();
    ref var cow = ref Ꮡcow.DerefOrNull();

    if (n.cow == Ꮡcow) {
        return Ꮡn;
    }
    var @out = Ꮡcow.newNode();
    if (cap(@out.items) >= len(n.items)) {
        @out.items = @out.items.slice(0, len(n.items));
    } else {
        @out.items = new items<T>(len(n.items), cap(n.items));
    }
    copy(@out.items, n.items);
    if (cap(@out.children) >= len(n.children)) {
        @out.children = @out.children.slice(0, len(n.children));
    } else {
        @out.children = new items<ж<node<T>>>(len(n.children), cap(n.children));
    }
    copy(@out.children, n.children);
    return @out;
}

internal static ж<node<T>> mutableChild⁔<T>(/*this*/ ref node<T> n, nint i) {
    var c = n.children[i].mutableFor(n.cow);
    n.children[i] = c;
    return c;
}

internal static (T, ж<node<T>>) split⁔<T>(/*this*/ ref node<T> n, nint i) {
    var item = n.items[i].ΔCopy();
    var next = n.cow.newNode();
    next.items = appendꓸꓸꓸ(next.items, n.items.slice(i + 1));
    n.items.truncate(i);
    if (len(n.children) > 0) {
        next.children = appendꓸꓸꓸ(next.children, n.children.slice(i + 1));
        n.children.truncate(i + 1);
    }
    return (item, next);
}

internal static bool maybeSplitChild⁔<T>(/*this*/ ref node<T> n, nint i, nint maxItems) {
    if (len(n.children[i].items) < maxItems) {
        return false;
    }
    var first = n.mutableChild(i);
    var (item, second) = first.split(maxItems / 2);
    n.items.insertAt(i, item);
    n.children.insertAt(i + 1, second);
    return true;
}

internal static (T, bool) insert⁔<T>(/*this*/ ref node<T> n, T item, nint maxItems) {
    item = item.ΔCopy();

    var (i, found) = n.items.find(item, (n.cow.less is {} fnᴛ1 ? new Func<T, T, bool>(fnᴛ1) : null));
    if (found) {
        var @out = n.items[i].ΔCopy();
        assign(ref n.items[i], item);
        return (@out, true);
    }
    if (len(n.children) == 0) {
        n.items.insertAt(i, item);
        return (builtin.GoZero<T>(), default);
    }
    if (n.maybeSplitChild(i, maxItems)) {
        var inTree = n.items[i].ΔCopy();
        switch (ᐧ) {
        case {} when n.cow.less(item, inTree): {
            break;
        }
        case {} when n.cow.less(inTree, item): {
            i++;
            break;
        }
        default: {
            var @out = n.items[i].ΔCopy();
            assign(ref n.items[i], item);
            return (@out, true);
        }}

    }
    return n.mutableChild(i).insert(item, maxItems);
}

internal static (T, bool) get⁔<T>(/*this*/ ref node<T> n, T key) {
    key = key.ΔCopy();

    var (i, found) = n.items.find(key, (n.cow.less is {} fnᴛ1 ? new Func<T, T, bool>(fnᴛ1) : null));
    if (found) {
        return (n.items[i].ΔCopy(), true);
    } else if (len(n.children) > 0) {
        return n.children[i].get(key);
    }
    return (builtin.GoZero<T>(), default);
}

internal static (T, bool found) min<T>(ж<node<T>> Ꮡn) {
    bool found = default;
    ref var n = ref Ꮡn.DerefOrNull();

    if (Ꮡn == nil) {
        return (builtin.GoZero<T>(), found);
    }
    while (len(n.children) > 0) {
        Ꮡn = n.children[0]; n = ref Ꮡn.DerefOrNull();
    }
    if (len(n.items) == 0) {
        return (builtin.GoZero<T>(), found);
    }
    return (n.items[0].ΔCopy(), true);
}

internal static (T, bool found) max<T>(ж<node<T>> Ꮡn) {
    bool found = default;
    ref var n = ref Ꮡn.DerefOrNull();

    if (Ꮡn == nil) {
        return (builtin.GoZero<T>(), found);
    }
    while (len(n.children) > 0) {
        Ꮡn = n.children[len(n.children) - 1]; n = ref Ꮡn.DerefOrNull();
    }
    if (len(n.items) == 0) {
        return (builtin.GoZero<T>(), found);
    }
    return (n.items[len(n.items) - 1].ΔCopy(), true);
}

partial struct toRemove /*num:nint*/;

internal static toRemove removeItem => /* iota */ 0;
internal static toRemove removeMin => 1;
internal static toRemove removeMax => 2;

internal static (T, bool) remove⁔<T>(/*this*/ ref node<T> n, T item, nint minItems, toRemove typ) {
    item = item.ΔCopy();

    nint i = default;
    bool found = default;
    switch (typ) {
    case var ᴛ when ᴛ == removeMax: {
        if (len(n.children) == 0) {
            return (n.items.pop(), true);
        }
        i = len(n.items);
        break;
    }
    case var ᴛ when ᴛ == removeMin: {
        if (len(n.children) == 0) {
            return (n.items.removeAt(0), true);
        }
        i = 0;
        break;
    }
    case var ᴛ when ᴛ == removeItem: {
        (i, found) = n.items.find(item, (n.cow.less is {} fnᴛ1 ? new Func<T, T, bool>(fnᴛ1) : null));
        if (len(n.children) == 0) {
            if (found) {
                return (n.items.removeAt(i), true);
            }
            return (builtin.GoZero<T>(), default);
        }
        break;
    }
    default: {
        throw panic("invalid type");
        break;
    }}

    if (len(n.children[i].items) <= minItems) {
        return n.growChildAndRemove(i, item, minItems, typ);
    }
    var child = n.mutableChild(i);
    if (found) {
        var @out = n.items[i].ΔCopy();
        T zero = builtin.GoZero<T>();
        var (ᴛ1, ᴛ2) = child.remove(zero, minItems, removeMax);
        ref var nᴛ1 = ref n.items[i];
        (var nᴛ2, _) = (ᴛ1, ᴛ2);
        assign(ref nᴛ1, nᴛ2);
        return (@out, true);
    }
    return child.remove(item, minItems, typ);
}

internal static (T, bool) growChildAndRemove⁔<T>(/*this*/ ref node<T> n, nint i, T item, nint minItems, toRemove typ) {
    item = item.ΔCopy();

    if (i > 0 && len(n.children[i - 1].items) > minItems) {
        var child = n.mutableChild(i);
        var stealFrom = n.mutableChild(i - 1);
        var stolenItem = stealFrom.Ꮡitems.pop();
        child.Ꮡitems.insertAt(0, n.items[i - 1]);
        assign(ref n.items[i - 1], stolenItem);
        if (len(stealFrom.children) > 0) {
            child.Ꮡchildren.insertAt(0, stealFrom.Ꮡchildren.pop());
        }
    } else if (i < len(n.items) && len(n.children[i + 1].items) > minItems) {
        var child = n.mutableChild(i);
        var stealFrom = n.mutableChild(i + 1);
        var stolenItem = stealFrom.Ꮡitems.removeAt(0);
        child.items = append(child.items, n.items[i].ΔCopy());
        assign(ref n.items[i], stolenItem);
        if (len(stealFrom.children) > 0) {
            var evalᴛ1 = stealFrom.Ꮡchildren.removeAt(0);
            child.children = append(child.children, evalᴛ1);
        }
    } else {
        if (i >= len(n.items)) {
            i--;
        }
        var child = n.mutableChild(i);
        var mergeItem = n.items.removeAt(i);
        var mergeChild = n.children.removeAt(i + 1);
        child.items = append(child.items, mergeItem.ΔCopy());
        child.items = appendꓸꓸꓸ(child.items, mergeChild.items);
        child.children = appendꓸꓸꓸ(child.children, mergeChild.children);
        n.cow.freeNode(mergeChild);
    }
    return n.remove(item, minItems, typ);
}

partial struct direction /*num:nint*/;

internal static direction descend => /* direction(-1) */ -1;
internal static direction ascend => /* direction(+1) */ 1;

partial struct optionalItem<T> {
    internal T item;
    internal bool valid;
}

internal static optionalItem<T> optional<T>(T item) {
    return new optionalItem<T>(item: item.ΔCopy(), valid: true);
}
internal static optionalItem<T> empty<T>() {
    return new optionalItem<T>();
}

internal static (bool, bool) iterate⁔<T>(/*this*/ ref node<T> n, direction dir, optionalItem<T> start, optionalItem<T> stop, bool includeStart, bool hit, ItemIteratorG<T> iter) {
    start = start.ΔClone();
    stop = stop.ΔClone();

    bool ok = default, found = default;
    nint index = default;
    switch (dir) {
    case var ᴛ when ᴛ == ascend: {
        if (start.valid) {
            (index, _) = n.items.find(start.item, (n.cow.less is {} fnᴛ1 ? new Func<T, T, bool>(fnᴛ1) : null));
        }
        for (nint i = index; i < len(n.items); i++) {
            if (len(n.children) > 0) {
                (hit, ok) = n.children[i].iterate(dir, start, stop, includeStart, hit, iter); if (!ok) {
                    return (hit, false);
                }
            }
            if (!includeStart && !hit && start.valid && !n.cow.less(start.item, n.items[i])) {
                hit = true;
                continue;
            }
            hit = true;
            if (stop.valid && !n.cow.less(n.items[i], stop.item)) {
                return (hit, false);
            }
            if (!iter(n.items[i])) {
                return (hit, false);
            }
        }
        if (len(n.children) > 0) {
            (hit, ok) = n.children[len(n.children) - 1].iterate(dir, start, stop, includeStart, hit, iter); if (!ok) {
                return (hit, false);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == descend: {
        if (start.valid) {
            (index, found) = n.items.find(start.item, (n.cow.less is {} fnᴛ2 ? new Func<T, T, bool>(fnᴛ2) : null));
            if (!found) {
                index = index - 1;
            }
        } else {
            index = len(n.items) - 1;
        }
        for (nint i = index; i >= 0; i--) {
            if (start.valid && !n.cow.less(n.items[i], start.item)) {
                if (!includeStart || hit || n.cow.less(start.item, n.items[i])) {
                    continue;
                }
            }
            if (len(n.children) > 0) {
                (hit, ok) = n.children[i + 1].iterate(dir, start, stop, includeStart, hit, iter); if (!ok) {
                    return (hit, false);
                }
            }
            if (stop.valid && !n.cow.less(stop.item, n.items[i])) {
                return (hit, false);
            }
            hit = true;
            if (!iter(n.items[i])) {
                return (hit, false);
            }
        }
        if (len(n.children) > 0) {
            (hit, ok) = n.children[0].iterate(dir, start, stop, includeStart, hit, iter); if (!ok) {
                return (hit, false);
            }
        }
        break;
    }}

    return (hit, true);
}

internal static void print⁔<T>(/*this*/ ref node<T> n, io.Writer w, nint level) {
    fmt.Fprintf(w, "%sNODE:%v\n"u8, strings.Repeat("  ", level), n.items);
    foreach (var (_, c) in range<ж<node<T>>>(n.children)) {
        c.print(w, level + 1);
    }
}

partial struct BTreeG<T> {
    internal nint degree;
    internal nint length;
    internal ж<node<T>> root;
    internal ж<copyOnWriteContext<T>> cow;
}

public delegate bool LessFunc<T>(T a, T b);

partial struct copyOnWriteContext<T> {
    internal ж<FreeListG<T>> freelist;
    internal LessFunc<T> less;
}

internal static ж<BTreeG<T>> /*t2*/ Clone⁔<T>(/*this*/ ref BTreeG<T> t) {
    ref var cow1 = ref heap<copyOnWriteContext<T>>(out var Ꮡcow1);
    cow1 = t.cow.Value;
    ref var cow2 = ref heap<copyOnWriteContext<T>>(out var Ꮡcow2);
    cow2 = t.cow.Value;
    ref var @out = ref heap<BTreeG<T>>(t, out var Ꮡout);
    t.cow = Ꮡcow1;
    @out.cow = Ꮡcow2;
    return Ꮡout;
}

internal static nint maxItems⁔<T>(/*this*/ ref BTreeG<T> t) {
    return t.degree * 2 - 1;
}

internal static nint minItems⁔<T>(/*this*/ ref BTreeG<T> t) {
    return t.degree - 1;
}

internal static ж<node<T>> /*n*/ newNode⁔<T>(/*this*/ ж<copyOnWriteContext<T>> Ꮡc) {
    ж<node<T>> n = default;
    ref var c = ref Ꮡc.DerefOrNull();

    n = c.freelist.newNode();
    n.cow = Ꮡc;
    return n;
}

partial struct freeType /*num:nint*/;

internal static freeType ftFreelistFull => /* iota */ 0;
internal static freeType ftStored => 1;
internal static freeType ftNotOwned => 2;

internal static freeType freeNode⁔<T>(/*this*/ ж<copyOnWriteContext<T>> Ꮡc, ж<node<T>> Ꮡn) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var n = ref Ꮡn.DerefOrNull();

    if (n.cow == Ꮡc) {
        n.items.truncate(0);
        n.children.truncate(0);
        n.cow = default;
        if (c.freelist.freeNode(Ꮡn)) {
            return ftStored;
        } else {
            return ftFreelistFull;
        }
    } else {
        return ftNotOwned;
    }
}

internal static (T, bool) ReplaceOrInsert⁔<T>(/*this*/ ref BTreeG<T> t, T item) {
    item = item.ΔCopy();

    if (t.root == nil) {
        t.root = t.cow.newNode();
        t.root.items = append(t.root.items, item.ΔCopy());
        t.length++;
        return (builtin.GoZero<T>(), default);
    } else {
        t.root = t.root.mutableFor(t.cow);
        if (len(t.root.items) >= t.maxItems()) {
            var evalᴛ1 = t.maxItems();
            var (item2, second) = t.root.split(evalᴛ1 / 2);
            var oldroot = t.root;
            t.root = t.cow.newNode();
            t.root.items = append(t.root.items, item2.ΔCopy());
            t.root.children = append(t.root.children, oldroot, second);
        }
    }
    var evalᴛ2 = t.maxItems();
    var (@out, outb) = t.root.insert(item, evalᴛ2);
    if (!outb) {
        t.length++;
    }
    return (@out, outb);
}

internal static (T, bool) Delete⁔<T>(/*this*/ ref BTreeG<T> t, T item) {
    return t.deleteItem(item, removeItem);
}

internal static (T, bool) DeleteMin⁔<T>(/*this*/ ref BTreeG<T> t) {
    T zero = builtin.GoZero<T>();
    return t.deleteItem(zero, removeMin);
}

internal static (T, bool) DeleteMax⁔<T>(/*this*/ ref BTreeG<T> t) {
    T zero = builtin.GoZero<T>();
    return t.deleteItem(zero, removeMax);
}

internal static (T, bool) deleteItem⁔<T>(/*this*/ ref BTreeG<T> t, T item, toRemove typ) {
    item = item.ΔCopy();

    if (t.root == nil || len(t.root.items) == 0) {
        return (builtin.GoZero<T>(), default);
    }
    t.root = t.root.mutableFor(t.cow);
    var evalᴛ1 = t.minItems();
    var (@out, outb) = t.root.remove(item, evalᴛ1, typ);
    if (len(t.root.items) == 0 && len(t.root.children) > 0) {
        var oldroot = t.root;
        t.root = t.root.children[0];
        t.cow.freeNode(oldroot);
    }
    if (outb) {
        t.length--;
    }
    return (@out, outb);
}

internal static void AscendRange⁔<T>(/*this*/ ref BTreeG<T> t, T greaterOrEqual, T lessThan, ItemIteratorG<T> iterator) {
    lessThan = lessThan.ΔCopy();

    if (t.root == nil) {
        return;
    }
    var evalᴛ1 = optional<T>(greaterOrEqual);
    var evalᴛ2 = optional<T>(lessThan);
    t.root.iterate(ascend, evalᴛ1, evalᴛ2, true, false, iterator);
}

internal static void AscendLessThan⁔<T>(/*this*/ ref BTreeG<T> t, T pivot, ItemIteratorG<T> iterator) {
    pivot = pivot.ΔCopy();

    if (t.root == nil) {
        return;
    }
    var evalᴛ1 = empty<T>();
    var evalᴛ2 = optional<T>(pivot);
    t.root.iterate(ascend, evalᴛ1, evalᴛ2, false, false, iterator);
}

internal static void AscendGreaterOrEqual⁔<T>(/*this*/ ref BTreeG<T> t, T pivot, ItemIteratorG<T> iterator) {
    if (t.root == nil) {
        return;
    }
    var evalᴛ1 = optional<T>(pivot);
    var evalᴛ2 = empty<T>();
    t.root.iterate(ascend, evalᴛ1, evalᴛ2, true, false, iterator);
}

internal static void Ascend⁔<T>(/*this*/ ref BTreeG<T> t, ItemIteratorG<T> iterator) {
    if (t.root == nil) {
        return;
    }
    var evalᴛ1 = empty<T>();
    var evalᴛ2 = empty<T>();
    t.root.iterate(ascend, evalᴛ1, evalᴛ2, false, false, iterator);
}

internal static void DescendRange⁔<T>(/*this*/ ref BTreeG<T> t, T lessOrEqual, T greaterThan, ItemIteratorG<T> iterator) {
    greaterThan = greaterThan.ΔCopy();

    if (t.root == nil) {
        return;
    }
    var evalᴛ1 = optional<T>(lessOrEqual);
    var evalᴛ2 = optional<T>(greaterThan);
    t.root.iterate(descend, evalᴛ1, evalᴛ2, true, false, iterator);
}

internal static void DescendLessOrEqual⁔<T>(/*this*/ ref BTreeG<T> t, T pivot, ItemIteratorG<T> iterator) {
    if (t.root == nil) {
        return;
    }
    var evalᴛ1 = optional<T>(pivot);
    var evalᴛ2 = empty<T>();
    t.root.iterate(descend, evalᴛ1, evalᴛ2, true, false, iterator);
}

internal static void DescendGreaterThan⁔<T>(/*this*/ ref BTreeG<T> t, T pivot, ItemIteratorG<T> iterator) {
    pivot = pivot.ΔCopy();

    if (t.root == nil) {
        return;
    }
    var evalᴛ1 = empty<T>();
    var evalᴛ2 = optional<T>(pivot);
    t.root.iterate(descend, evalᴛ1, evalᴛ2, false, false, iterator);
}

internal static void Descend⁔<T>(/*this*/ ref BTreeG<T> t, ItemIteratorG<T> iterator) {
    if (t.root == nil) {
        return;
    }
    var evalᴛ1 = empty<T>();
    var evalᴛ2 = empty<T>();
    t.root.iterate(descend, evalᴛ1, evalᴛ2, false, false, iterator);
}

internal static (T, bool) Get⁔<T>(/*this*/ ref BTreeG<T> t, T key) {
    if (t.root == nil) {
        return (builtin.GoZero<T>(), default);
    }
    return t.root.get(key);
}

internal static (T, bool) Min⁔<T>(/*this*/ ref BTreeG<T> t) {
    return min(t.root);
}

internal static (T, bool) Max⁔<T>(/*this*/ ref BTreeG<T> t) {
    return max(t.root);
}

internal static bool Has⁔<T>(/*this*/ ref BTreeG<T> t, T key) {
    var (_, ok) = t.Get(key);
    return ok;
}

internal static nint Len⁔<T>(/*this*/ ref BTreeG<T> t) {
    return t.length;
}

internal static void Clear⁔<T>(/*this*/ ref BTreeG<T> t, bool addNodesToFreelist) {
    if (t.root != nil && addNodesToFreelist) {
        t.root.reset(t.cow);
    }
    (t.root, t.length) = (default, 0);
}

internal static bool reset⁔<T>(/*this*/ ж<node<T>> Ꮡn, ж<copyOnWriteContext<T>> c) {
    ref var n = ref Ꮡn.DerefOrNull();

    foreach (var (_, child) in range<ж<node<T>>>(n.children)) {
        if (!child.reset(c)) {
            return false;
        }
    }
    return c.freeNode(Ꮡn) != ftFreelistFull;
}

partial struct Int /*num:nint*/;

internal static bool Less⁔(/*this*/ Int a, Item b) {
    return a < b._<Int>();
}

partial struct BTree /*BTreeG<Item>*/;

internal static LessFunc<Item> itemLess = [GoFunc("init.func1")] (Item a, Item b) => a.Less(b);

public static ж<BTree> New(nint degree) {
    return NewG<Item>(degree, itemLess).Reinterpret<BTreeG<Item>, BTree>();
}

partial struct FreeList /*FreeListG<Item>*/;

public static ж<FreeList> NewFreeList(nint size) {
    return NewFreeListG<Item>(size).Reinterpret<FreeListG<Item>, FreeList>();
}

public static ж<BTree> NewWithFreeList(nint degree, ж<FreeList> f) {
    return NewWithFreeListG<Item>(degree, itemLess, f.Reinterpret<FreeList, FreeListG<Item>>()).Reinterpret<BTreeG<Item>, BTree>();
}

public delegate bool ItemIterator(Item item);

internal static ж<BTree> /*t2*/ Clone⁔(/*this*/ ж<BTree> Ꮡt) {
    return (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Clone().Reinterpret<BTreeG<Item>, BTree>();
}

internal static Item Delete⁔(/*this*/ ж<BTree> Ꮡt, Item item) {
    var (i, _) = (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Delete(item);
    return i;
}

internal static Item DeleteMax⁔(/*this*/ ж<BTree> Ꮡt) {
    var (i, _) = (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).DeleteMax();
    return i;
}

internal static Item DeleteMin⁔(/*this*/ ж<BTree> Ꮡt) {
    var (i, _) = (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).DeleteMin();
    return i;
}

internal static Item Get⁔(/*this*/ ж<BTree> Ꮡt, Item key) {
    var (i, _) = (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Get(key);
    return i;
}

internal static Item Max⁔(/*this*/ ж<BTree> Ꮡt) {
    var (i, _) = (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Max();
    return i;
}

internal static Item Min⁔(/*this*/ ж<BTree> Ꮡt) {
    var (i, _) = (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Min();
    return i;
}

internal static bool Has⁔(/*this*/ ж<BTree> Ꮡt, Item key) {
    return (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Has(key);
}

internal static Item ReplaceOrInsert⁔(/*this*/ ж<BTree> Ꮡt, Item item) {
    var (i, _) = (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).ReplaceOrInsert(item);
    return i;
}

internal static void AscendRange⁔(/*this*/ ж<BTree> Ꮡt, Item greaterOrEqual, Item lessThan, ItemIterator iterator) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).AscendRange(greaterOrEqual, lessThan, iterator is {} fnᴛ1 ? new ItemIteratorG<Item>(fnᴛ1) : null);
}

internal static void AscendLessThan⁔(/*this*/ ж<BTree> Ꮡt, Item pivot, ItemIterator iterator) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).AscendLessThan(pivot, iterator is {} fnᴛ1 ? new ItemIteratorG<Item>(fnᴛ1) : null);
}

internal static void AscendGreaterOrEqual⁔(/*this*/ ж<BTree> Ꮡt, Item pivot, ItemIterator iterator) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).AscendGreaterOrEqual(pivot, iterator is {} fnᴛ1 ? new ItemIteratorG<Item>(fnᴛ1) : null);
}

internal static void Ascend⁔(/*this*/ ж<BTree> Ꮡt, ItemIterator iterator) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Ascend(iterator is {} fnᴛ1 ? new ItemIteratorG<Item>(fnᴛ1) : null);
}

internal static void DescendRange⁔(/*this*/ ж<BTree> Ꮡt, Item lessOrEqual, Item greaterThan, ItemIterator iterator) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).DescendRange(lessOrEqual, greaterThan, iterator is {} fnᴛ1 ? new ItemIteratorG<Item>(fnᴛ1) : null);
}

internal static void DescendLessOrEqual⁔(/*this*/ ж<BTree> Ꮡt, Item pivot, ItemIterator iterator) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).DescendLessOrEqual(pivot, iterator is {} fnᴛ1 ? new ItemIteratorG<Item>(fnᴛ1) : null);
}

internal static void DescendGreaterThan⁔(/*this*/ ж<BTree> Ꮡt, Item pivot, ItemIterator iterator) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).DescendGreaterThan(pivot, iterator is {} fnᴛ1 ? new ItemIteratorG<Item>(fnᴛ1) : null);
}

internal static void Descend⁔(/*this*/ ж<BTree> Ꮡt, ItemIterator iterator) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Descend(iterator is {} fnᴛ1 ? new ItemIteratorG<Item>(fnᴛ1) : null);
}

internal static nint Len⁔(/*this*/ ж<BTree> Ꮡt) {
    return (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Len();
}

internal static void Clear⁔(/*this*/ ж<BTree> Ꮡt, bool addNodesToFreelist) {
    (Ꮡt.Reinterpret<BTree, BTreeG<Item>>()).Clear(addNodesToFreelist);
}

} // end btree_package
