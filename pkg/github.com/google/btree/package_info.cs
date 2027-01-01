// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
using io = go.io_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.google.btree_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<Int, Item>(Pointer = true)]
[assembly: GoImplement<Int, Item>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(copyOnWriteContext<>))]
[assembly: GoFieldAccess(typeof(node<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/google/btree@v1.1.3/btree_generic.go", "btree_generic.cs", "ACPAAYKmsoKCgoKUgoKCgqaygoKClIIACRyiqKIAAhKCqIKClAAHFqKCgoKUqoKCgoKCgqiigoKCgoKqgoKCgoK+opaClAAIHLKClIKClJSEgpSUgqaCgoKsgoKCgoKCgpSqgoKUgoKCgqyigoKCgpSCgpSCgsi0goK2qKKCgoKClKiygpSClIKUqLKClIKUgpQACBqigoKUgpS0gpS0goKClMa2gpSIhoiCspgAAiyihIKCgoKCgpSEgoKCgoKCtoKUhIKCgoKClAAMHoKUggACFLKCgpSClIKCgqaCgpSCgpSCpoKC2IKCgqaUgoKCpoKCpoKUgoKmgoLYqIKCggARaIyygoKCqIKqgqaygoIACByyhIKCgoKUpgADEqKCgoKClIKCkoKCgqaSgpSqgqqCgqqCgqaigpSCkoKCgpSClKqigpTKooKUyoKClMqCgpTKooKUyoKClMqigpTKgoKUyoKClKiCqIKogoKoggACLoKClKyigoKmzoIABBgAARCCAAQWgqiCAAQmgqqCgqqCgqqCgqqCgqiCgqiCgqiCAAIQgoKqgqqCqoKqgqqCqoKqgqqCqIIAAi6C", "136-136:1;215-217:1")]
// </GoSourcePositionMaps>

namespace go.github.com.google;

using static go.github.com.google.btree_package;
using io = go.io_package;

[GoPackage("btree", ImportPath = "github.com/google/btree")]
public static partial class btree_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct copyOnWriteContext<T> {}
    internal partial struct direction {}
    internal partial struct freeType {}
    internal partial struct items<T> {}
    [GoBoxViews] internal partial struct node<T> {}
    [GoValueClone("item")] internal partial struct optionalItem<T> {}
    internal partial struct toRemove {}
    public partial interface Item {}
    public partial interface Ordered<ΔT> {}
    public partial struct BTree {}
    public partial struct BTreeG<T> {}
    public partial struct FreeList {}
    public partial struct FreeListG<T> {}
    public partial struct Int {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(btree_package.BTree)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class btreeᴛBTree;
[GoMethodHost(typeof(btree_package.BTreeG<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class btreeᴛBTreeG;
[GoMethodHost(typeof(btree_package.FreeListG<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class btreeᴛFreeListG;
[GoMethodHost(typeof(btree_package.Int)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class btreeᴛInt;
[GoMethodHost(typeof(btree_package.copyOnWriteContext<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class btreeᴛcopyOnWriteContext;
[GoMethodHost(typeof(btree_package.items<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class btreeᴛitems;
[GoMethodHost(typeof(btree_package.node<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class btreeᴛnode;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class btreeᴛBTree {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BTree> /*t2*/ Clone(this ж<BTree> Ꮡt) => btree_package.Clone⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Item Delete(this ж<BTree> Ꮡt, Item item) => btree_package.Delete⁔(Ꮡt, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Item DeleteMax(this ж<BTree> Ꮡt) => btree_package.DeleteMax⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Item DeleteMin(this ж<BTree> Ꮡt) => btree_package.DeleteMin⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Item Get(this ж<BTree> Ꮡt, Item key) => btree_package.Get⁔(Ꮡt, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Item Max(this ж<BTree> Ꮡt) => btree_package.Max⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Item Min(this ж<BTree> Ꮡt) => btree_package.Min⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this ж<BTree> Ꮡt, Item key) => btree_package.Has⁔(Ꮡt, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Item ReplaceOrInsert(this ж<BTree> Ꮡt, Item item) => btree_package.ReplaceOrInsert⁔(Ꮡt, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AscendRange(this ж<BTree> Ꮡt, Item greaterOrEqual, Item lessThan, ItemIterator iterator) => btree_package.AscendRange⁔(Ꮡt, greaterOrEqual, lessThan, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AscendLessThan(this ж<BTree> Ꮡt, Item pivot, ItemIterator iterator) => btree_package.AscendLessThan⁔(Ꮡt, pivot, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AscendGreaterOrEqual(this ж<BTree> Ꮡt, Item pivot, ItemIterator iterator) => btree_package.AscendGreaterOrEqual⁔(Ꮡt, pivot, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Ascend(this ж<BTree> Ꮡt, ItemIterator iterator) => btree_package.Ascend⁔(Ꮡt, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DescendRange(this ж<BTree> Ꮡt, Item lessOrEqual, Item greaterThan, ItemIterator iterator) => btree_package.DescendRange⁔(Ꮡt, lessOrEqual, greaterThan, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DescendLessOrEqual(this ж<BTree> Ꮡt, Item pivot, ItemIterator iterator) => btree_package.DescendLessOrEqual⁔(Ꮡt, pivot, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DescendGreaterThan(this ж<BTree> Ꮡt, Item pivot, ItemIterator iterator) => btree_package.DescendGreaterThan⁔(Ꮡt, pivot, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Descend(this ж<BTree> Ꮡt, ItemIterator iterator) => btree_package.Descend⁔(Ꮡt, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this ж<BTree> Ꮡt) => btree_package.Len⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Clear(this ж<BTree> Ꮡt, bool addNodesToFreelist) => btree_package.Clear⁔(Ꮡt, addNodesToFreelist);
}
partial class btreeᴛBTreeG {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BTreeG<T>> /*t2*/ Clone<T>(this ref BTreeG<T> t) => btree_package.Clone⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint maxItems<T>(this ref BTreeG<T> t) => btree_package.maxItems⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint minItems<T>(this ref BTreeG<T> t) => btree_package.minItems⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, bool) ReplaceOrInsert<T>(this ref BTreeG<T> t, T item) => btree_package.ReplaceOrInsert⁔<T>(ref t, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, bool) Delete<T>(this ref BTreeG<T> t, T item) => btree_package.Delete⁔<T>(ref t, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, bool) DeleteMin<T>(this ref BTreeG<T> t) => btree_package.DeleteMin⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, bool) DeleteMax<T>(this ref BTreeG<T> t) => btree_package.DeleteMax⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, bool) deleteItem<T>(this ref BTreeG<T> t, T item, toRemove typ) => btree_package.deleteItem⁔<T>(ref t, item, typ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AscendRange<T>(this ref BTreeG<T> t, T greaterOrEqual, T lessThan, ItemIteratorG<T> iterator) => btree_package.AscendRange⁔<T>(ref t, greaterOrEqual, lessThan, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AscendLessThan<T>(this ref BTreeG<T> t, T pivot, ItemIteratorG<T> iterator) => btree_package.AscendLessThan⁔<T>(ref t, pivot, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AscendGreaterOrEqual<T>(this ref BTreeG<T> t, T pivot, ItemIteratorG<T> iterator) => btree_package.AscendGreaterOrEqual⁔<T>(ref t, pivot, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Ascend<T>(this ref BTreeG<T> t, ItemIteratorG<T> iterator) => btree_package.Ascend⁔<T>(ref t, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DescendRange<T>(this ref BTreeG<T> t, T lessOrEqual, T greaterThan, ItemIteratorG<T> iterator) => btree_package.DescendRange⁔<T>(ref t, lessOrEqual, greaterThan, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DescendLessOrEqual<T>(this ref BTreeG<T> t, T pivot, ItemIteratorG<T> iterator) => btree_package.DescendLessOrEqual⁔<T>(ref t, pivot, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DescendGreaterThan<T>(this ref BTreeG<T> t, T pivot, ItemIteratorG<T> iterator) => btree_package.DescendGreaterThan⁔<T>(ref t, pivot, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Descend<T>(this ref BTreeG<T> t, ItemIteratorG<T> iterator) => btree_package.Descend⁔<T>(ref t, iterator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, bool) Get<T>(this ref BTreeG<T> t, T key) => btree_package.Get⁔<T>(ref t, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, bool) Min<T>(this ref BTreeG<T> t) => btree_package.Min⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, bool) Max<T>(this ref BTreeG<T> t) => btree_package.Max⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<T>(this ref BTreeG<T> t, T key) => btree_package.Has⁔<T>(ref t, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this ref BTreeG<T> t) => btree_package.Len⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Clear<T>(this ref BTreeG<T> t, bool addNodesToFreelist) => btree_package.Clear⁔<T>(ref t, addNodesToFreelist);
}
partial class btreeᴛFreeListG {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node<T>> /*n*/ newNode<T>(this ж<FreeListG<T>> Ꮡf) => btree_package.newNode⁔<T>(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*out*/ freeNode<T>(this ж<FreeListG<T>> Ꮡf, ж<node<T>> Ꮡn) => btree_package.freeNode⁔<T>(Ꮡf, Ꮡn);
}
partial class btreeᴛInt {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Less(this Int a, Item b) => btree_package.Less⁔(a, b);
}
partial class btreeᴛcopyOnWriteContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node<T>> /*n*/ newNode<T>(this ж<copyOnWriteContext<T>> Ꮡc) => btree_package.newNode⁔<T>(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static freeType freeNode<T>(this ж<copyOnWriteContext<T>> Ꮡc, ж<node<T>> Ꮡn) => btree_package.freeNode⁔<T>(Ꮡc, Ꮡn);
}
partial class btreeᴛitems {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void insertAt<T>(this ref items<T> s, nint index, T item) => btree_package.insertAt⁔<T>(ref s, index, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static T removeAt<T>(this ref items<T> s, nint index) => btree_package.removeAt⁔<T>(ref s, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static T /*out*/ pop<T>(this ref items<T> s) => btree_package.pop⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void truncate<T>(this ref items<T> s, nint index) => btree_package.truncate⁔<T>(ref s, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint index, bool found) find<T>(this items<T> s, T item, Func<T, T, bool> less) => btree_package.find⁔<T>(s, item, less);
}
partial class btreeᴛnode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node<T>> mutableFor<T>(this ж<node<T>> Ꮡn, ж<copyOnWriteContext<T>> Ꮡcow) => btree_package.mutableFor⁔<T>(Ꮡn, Ꮡcow);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node<T>> mutableChild<T>(this ref node<T> n, nint i) => btree_package.mutableChild⁔<T>(ref n, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, ж<node<T>>) split<T>(this ref node<T> n, nint i) => btree_package.split⁔<T>(ref n, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool maybeSplitChild<T>(this ref node<T> n, nint i, nint maxItems) => btree_package.maybeSplitChild⁔<T>(ref n, i, maxItems);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, bool) insert<T>(this ref node<T> n, T item, nint maxItems) => btree_package.insert⁔<T>(ref n, item, maxItems);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, bool) get<T>(this ref node<T> n, T key) => btree_package.get⁔<T>(ref n, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, bool) remove<T>(this ref node<T> n, T item, nint minItems, toRemove typ) => btree_package.remove⁔<T>(ref n, item, minItems, typ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, bool) growChildAndRemove<T>(this ref node<T> n, nint i, T item, nint minItems, toRemove typ) => btree_package.growChildAndRemove⁔<T>(ref n, i, item, minItems, typ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool, bool) iterate<T>(this ref node<T> n, direction dir, optionalItem<T> start, optionalItem<T> stop, bool includeStart, bool hit, ItemIteratorG<T> iter) => btree_package.iterate⁔<T>(ref n, dir, start, stop, includeStart, hit, iter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void print<T>(this ref node<T> n, io.Writer w, nint level) => btree_package.print⁔<T>(ref n, w, level);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool reset<T>(this ж<node<T>> Ꮡn, ж<copyOnWriteContext<T>> Ꮡc) => btree_package.reset⁔<T>(Ꮡn, Ꮡc);
}
// </MethodForwarders>
