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
using bytes = go.bytes_package;
using io = go.io_package;
using iter = go.iter_package;
using jsoniter = go.github.com.json_iterator.go.jsoniter_package;
using schema = go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = go.sigs.k8s.io.structured_merge_diff.v6.value_package;
// </ImportedTypeAliases>

using go;
using static go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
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
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<excludeFilter, Filter>]
[assembly: GoImplement<includeMatcherFilter, Filter>]
[assembly: GoImplement<sortedMemberMatcher, sort_package.Interface>]
[assembly: GoImplement<strings_package.Builder, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<versionedSet, VersionedSet>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(PathElementSet))]
[assembly: GoFieldAccess(typeof(Set))]
[assembly: GoFieldAccess(typeof(SetMemberMatcher))]
[assembly: GoFieldAccess(typeof(SetNodeMap))]
[assembly: GoFieldAccess(typeof(go.github.com.json_iterator.go.jsoniter_package.Iterator))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.schema_package.List))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.schema_package.Map))]
[assembly: GoFieldAccess(typeof(reusableBuilder))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/fieldpath/element.go", "element.cs", "ACRooqiiggACEKKooqiiqIKogoKClIKCpoKClIKCpoKClIKCpoKClIKCgpSCgqaogoKClIKClIKClIKClIKClIKClIKClIKClKiClKSCgpakpKTMgoKUgoKUgpSClAACEKKClIKCtIIABhKCAAYSgoKYgoKClKiChoKUqKKUkoKCgpSCgpS4gpSClKiilJKCgpSCgpS4qKKUkoKCgpSClKaClKiWgoaoooKUgoKmqIKCuoKCgoI=", "258-260:1;341-343:1;369-375:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/fieldpath/fromvalue.go", "fromvalue.cs", "ABcwgpTYtoIACRaiABAagoKCgoKCgpKClKqCgpKCgoKClKiClJgABhayiKaCgoKCgoKWgpSUgoKU", "31-31:1;78-84:1", "", "27=NewFreelistAllocator/1/1/3")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/fieldpath/managers.go", "managers.cs", "ACNKgu6CpoKmggAEEoKCpoKCgpSClIKmqIKCgpSugpSCgoKClKyCgqaCgriChJSCuKaCgoKCgoKU")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/fieldpath/path.go", "path.cs", "ABw8goKClKiCgpSCgqaogoKChJSElISUgpa4goKCqKKCgpTIxLSClMjEpqqigoKU")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/fieldpath/pathelementmap.go", "pathelementmap.cs", "ABxEggAGEoKClJiCqoKCgpQACxqCzoKGgoKUqoKGgpQ=", "85-87:1;98-100:1", "", "30=MakePathElementMap/1/1/1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/fieldpath/serialize-pe.go", "serialize-pe.cs", "AB48AAcogoKCgpyigoKUrIKogoKClJKClJiCyIKCkoKYgoKUlKSCgpSCgoKClIKYgoKUlIKkkoKUyMqCmIKCgqaCgoKUgpS0gpSUgoKUgpS0gpS0gpS0pIKKgg==", "114-122:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/fieldpath/serialize.go", "serialize.cs", "ABo2goKCgpSmooKUlIKCgpSCpqiCgoKUlO6CgqaCgqaykoKCgoKUpoKCgqaCgpSCgoKUgoKCgoKAgqSCgoCCpIKUgoCCpIKCgIKkgoK4gpSCgpSCgqaClIKAgqSCgoCCpIKmqISUgoKUlIKUhIKUgpSqsoKCgoKUgoiCgoKCgpSCgoKUhoKClKaCgpiCgoKUppSCpg==", "82-88:1;195-243:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/fieldpath/set.go", "set.cs", "ACZYooKClKqCAAUQooaUgoKClIK6ggAHEoIABx6CAAceggAHFIKmgoKEgoK4AAYQooKClAACGKKCgoKClra2gpTGxsbElO6ogqiCrKKCAAkigoKCggAEEKKClIKCgoTapgAMOoKmgoKCgpSmgoKCgpSosoKmgoKCgoK47oKsgoKUqKKElIKClIKCgpS6gqiCgoKkrIKogoKCyoKQkqqCgoKUqoKCgpaCgpSCgoKCgoKClKaCxgAQLIKCmIKCgpSogoaClIKogoKClKiCgoKmqIKGgpSqooKUgoKUgqaoopSSgoKClIKSlJS4gpSClKiilJKCgpSCgoKUlKaoopSSgoKClISEgqaUuIKUAAIUopSSgoKClJSCgoKCppS4goKCyqiCgoKCgoKCgpSClNzMsoKmgoKCgoKCysrMgoK6goKCyoKCgryCgoKC2gAGHoKogoKClO6irKKClIKCpu6C", "248-250:1;387-389:1;402-406:1;403-405:1.1;410-410:1;490-492:1;521-523:1;731-735:1;732-734:1.1", "", "50=Copy/1/2/1,Copy/2/2/2;73=Union/1/2/1,Union/2/2/2;82=Intersection/1/2/1,Intersection/2/2/2;91=Difference/1/2/1,Difference/2/2/2;100=Difference/1/1/1,RecursiveDifference/1/1/2;109=Size/1/1/1;121=EnsureNamedFieldsAreMembers/1/1/2;231=Merge/1/1/2;292=FilterIncludeMatches/1/1/2;397=Leaves/1/1/2;614=EnsureNamedFieldsAreMembers/1/1/2;679=Leaves/1/1/2")]
// </GoSourcePositionMaps>

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using static global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using bytes = global::go.bytes_package;
using io = global::go.io_package;
using iter = global::go.iter_package;
using jsoniter = global::go.github.com.json_iterator.go.jsoniter_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;

[GoPackage("fieldpath", ImportPath = "sigs.k8s.io/structured-merge-diff/v6/fieldpath")]
public static partial class fieldpath_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct excludeFilter {}
    internal partial struct includeMatcherFilter {}
    internal partial struct objectWalker {}
    internal partial struct pathElementValue {}
    [GoBoxViews] internal partial struct reusableBuilder {}
    internal partial struct setNode {}
    internal partial struct sortedMemberMatcher {}
    internal partial struct sortedPathElementValues {}
    internal partial struct sortedPathElements {}
    internal partial struct sortedSetNode {}
    internal partial struct versionedSet {}
    public partial interface Filter {}
    public partial interface VersionedSet {}
    public partial struct APIVersion {}
    public partial struct ManagedFields {}
    public partial struct Path {}
    public partial struct PathElement {}
    public partial struct PathElementMap {}
    public partial struct PathElementMatcher {}
    [GoBoxViews] public partial struct PathElementSet {}
    public partial struct PathElementValueMap {}
    [GoBoxViews] public partial struct Set {}
    public partial struct SetMatcher {}
    public partial struct SetMemberMatcher {}
    [GoBoxViews] public partial struct SetNodeMap {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸjson_iteratorꓸgo() => builtin.initPackage(typeof(github.com.json_iterator.go.jsoniter_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸschema() => builtin.initPackage(typeof(global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸvalue() => builtin.initPackage(typeof(global::go.sigs.k8s.io.structured_merge_diff.v6.value_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(fieldpath_package.ManagedFields)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛManagedFields;
[GoMethodHost(typeof(fieldpath_package.Path)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛPath;
[GoMethodHost(typeof(fieldpath_package.PathElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛPathElement;
[GoMethodHost(typeof(fieldpath_package.PathElementMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛPathElementMap;
[GoMethodHost(typeof(fieldpath_package.PathElementMatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛPathElementMatcher;
[GoMethodHost(typeof(fieldpath_package.PathElementSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛPathElementSet;
[GoMethodHost(typeof(fieldpath_package.PathElementValueMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛPathElementValueMap;
[GoMethodHost(typeof(fieldpath_package.Set)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛSet;
[GoMethodHost(typeof(fieldpath_package.SetMatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛSetMatcher;
[GoMethodHost(typeof(fieldpath_package.SetNodeMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛSetNodeMap;
[GoMethodHost(typeof(fieldpath_package.excludeFilter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛexcludeFilter;
[GoMethodHost(typeof(fieldpath_package.includeMatcherFilter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛincludeMatcherFilter;
[GoMethodHost(typeof(fieldpath_package.objectWalker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛobjectWalker;
[GoMethodHost(typeof(fieldpath_package.reusableBuilder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛreusableBuilder;
[GoMethodHost(typeof(fieldpath_package.sortedMemberMatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛsortedMemberMatcher;
[GoMethodHost(typeof(fieldpath_package.sortedPathElementValues)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛsortedPathElementValues;
[GoMethodHost(typeof(fieldpath_package.sortedPathElements)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛsortedPathElements;
[GoMethodHost(typeof(fieldpath_package.sortedSetNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛsortedSetNode;
[GoMethodHost(typeof(fieldpath_package.versionedSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldpathᴛversionedSet;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fieldpathᴛManagedFields {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ManagedFields lhs, ManagedFields rhs) => fieldpath_package.ΔEquals⁔(lhs, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ManagedFields Copy(this ManagedFields lhs) => fieldpath_package.Copy⁔(lhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ManagedFields Difference(this ManagedFields lhs, ManagedFields rhs) => fieldpath_package.Difference⁔(lhs, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ManagedFields lhs) => fieldpath_package.String⁔(lhs);
}
partial class fieldpathᴛPath {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Path fp) => fieldpath_package.String⁔(fp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this Path fp, Path fp2) => fieldpath_package.ΔEquals⁔(fp, fp2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Compare(this Path fp, Path rhs) => fieldpath_package.Compare⁔(fp, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Path Copy(this Path fp) => fieldpath_package.Copy⁔(fp);
}
partial class fieldpathᴛPathElement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Less(this PathElement e, PathElement rhs) => fieldpath_package.Less⁔(e, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Compare(this PathElement e, PathElement rhs) => fieldpath_package.Compare⁔(e, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this PathElement e, PathElement rhs) => fieldpath_package.ΔEquals⁔(e, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this PathElement e) => fieldpath_package.String⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static PathElement Copy(this PathElement e) => fieldpath_package.Copy⁔(e);
}
partial class fieldpathᴛPathElementMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Insert(this ref PathElementMap s, PathElement pe, any v) => fieldpath_package.Insert⁔(ref s, pe, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, bool) Get(this ref PathElementMap s, PathElement pe) => fieldpath_package.Get⁔(ref s, pe);
}
partial class fieldpathᴛPathElementMatcher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this PathElementMatcher p, PathElementMatcher p2) => fieldpath_package.ΔEquals⁔(p, p2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Less(this PathElementMatcher p, PathElementMatcher p2) => fieldpath_package.Less⁔(p, p2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Compare(this PathElementMatcher p, PathElementMatcher p2) => fieldpath_package.Compare⁔(p, p2);
}
partial class fieldpathᴛPathElementSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static PathElementSet Copy(this PathElementSet s) => fieldpath_package.Copy⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Insert(this ref PathElementSet s, PathElement pe) => fieldpath_package.Insert⁔(ref s, pe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PathElementSet> Union(this ref PathElementSet s, ж<PathElementSet> Ꮡs2) => fieldpath_package.Union⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PathElementSet> Intersection(this ref PathElementSet s, ж<PathElementSet> Ꮡs2) => fieldpath_package.Intersection⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PathElementSet> Difference(this ref PathElementSet s, ж<PathElementSet> Ꮡs2) => fieldpath_package.Difference⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size(this ref PathElementSet s) => fieldpath_package.Size⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this ref PathElementSet s, PathElement pe) => fieldpath_package.Has⁔(ref s, pe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ref PathElementSet s, ж<PathElementSet> Ꮡs2) => fieldpath_package.ΔEquals⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Iterate(this ref PathElementSet s, Action<PathElement> f) => fieldpath_package.Iterate⁔(ref s, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<PathElement> All(this ж<PathElementSet> Ꮡs) => fieldpath_package.All⁔(Ꮡs);
}
partial class fieldpathᴛPathElementValueMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Insert(this ref PathElementValueMap s, PathElement pe, value.Value v) => fieldpath_package.Insert⁔(ref s, pe, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (value.Value, bool) Get(this ref PathElementValueMap s, PathElement pe) => fieldpath_package.Get⁔(ref s, pe);
}
partial class fieldpathᴛSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) ToJSON(this ж<Set> Ꮡs) => fieldpath_package.ToJSON⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error ToJSONStream(this ж<Set> Ꮡs, io.Writer w) => fieldpath_package.ToJSONStream⁔(Ꮡs, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error emitContentsV1(this ref Set s, bool includeSelf, ж<jsoniter.Stream> Ꮡstream, ж<reusableBuilder> Ꮡr) => fieldpath_package.emitContentsV1⁔(ref s, includeSelf, Ꮡstream, Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error FromJSON(this ref Set s, io.Reader r) => fieldpath_package.FromJSON⁔(ref s, r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> Copy(this ref Set s) => fieldpath_package.Copy⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Insert(this ж<Set> Ꮡs, Path p) => fieldpath_package.Insert⁔(Ꮡs, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> Union(this ref Set s, ж<Set> Ꮡs2) => fieldpath_package.Union⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> Intersection(this ref Set s, ж<Set> Ꮡs2) => fieldpath_package.Intersection⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> Difference(this ref Set s, ж<Set> Ꮡs2) => fieldpath_package.Difference⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> RecursiveDifference(this ref Set s, ж<Set> Ꮡs2) => fieldpath_package.RecursiveDifference⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> EnsureNamedFieldsAreMembers(this ref Set s, ж<schema.Schema> Ꮡsc, schema.TypeRef tr) => fieldpath_package.EnsureNamedFieldsAreMembers⁔(ref s, Ꮡsc, tr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> FilterIncludeMatches(this ж<Set> Ꮡs, ж<SetMatcher> Ꮡpattern) => fieldpath_package.FilterIncludeMatches⁔(Ꮡs, Ꮡpattern);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size(this ref Set s) => fieldpath_package.Size⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this ref Set s) => fieldpath_package.Empty⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this ж<Set> Ꮡs, Path p) => fieldpath_package.Has⁔(Ꮡs, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ref Set s, ж<Set> Ꮡs2) => fieldpath_package.ΔEquals⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref Set s) => fieldpath_package.String⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Iterate(this ref Set s, Action<Path> f) => fieldpath_package.Iterate⁔(ref s, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<Path> All(this ж<Set> Ꮡs) => fieldpath_package.All⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void iteratePrefix(this ref Set s, Path prefix, Action<Path> f) => fieldpath_package.iteratePrefix⁔(ref s, prefix, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> WithPrefix(this ref Set s, PathElement pe) => fieldpath_package.WithPrefix⁔(ref s, pe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> Leaves(this ref Set s) => fieldpath_package.Leaves⁔(ref s);
}
partial class fieldpathᴛSetMatcher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetMatcher> Merge(this ref SetMatcher s, ж<SetMatcher> Ꮡs2) => fieldpath_package.Merge⁔(ref s, Ꮡs2);
}
partial class fieldpathᴛSetNodeMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SetNodeMap Copy(this ref SetNodeMap s) => fieldpath_package.Copy⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set> Descend(this ref SetNodeMap s, PathElement pe) => fieldpath_package.Descend⁔(ref s, pe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size(this ref SetNodeMap s) => fieldpath_package.Size⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this ref SetNodeMap s) => fieldpath_package.Empty⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Set>, bool) Get(this ref SetNodeMap s, PathElement pe) => fieldpath_package.Get⁔(ref s, pe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ref SetNodeMap s, ж<SetNodeMap> Ꮡs2) => fieldpath_package.ΔEquals⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetNodeMap> Union(this ref SetNodeMap s, ж<SetNodeMap> Ꮡs2) => fieldpath_package.Union⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetNodeMap> Intersection(this ref SetNodeMap s, ж<SetNodeMap> Ꮡs2) => fieldpath_package.Intersection⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetNodeMap> Difference(this ref SetNodeMap s, ж<Set> Ꮡs2) => fieldpath_package.Difference⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetNodeMap> RecursiveDifference(this ref SetNodeMap s, ж<Set> Ꮡs2) => fieldpath_package.RecursiveDifference⁔(ref s, Ꮡs2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetNodeMap> EnsureNamedFieldsAreMembers(this ref SetNodeMap s, ж<schema.Schema> Ꮡsc, schema.TypeRef tr) => fieldpath_package.EnsureNamedFieldsAreMembers⁔(ref s, Ꮡsc, tr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetNodeMap> FilterIncludeMatches(this ж<SetNodeMap> Ꮡs, ж<SetMatcher> Ꮡpattern) => fieldpath_package.FilterIncludeMatches⁔(Ꮡs, Ꮡpattern);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Iterate(this ref SetNodeMap s, Action<PathElement> f) => fieldpath_package.Iterate⁔(ref s, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<PathElement> All(this ж<SetNodeMap> Ꮡs) => fieldpath_package.All⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void iteratePrefix(this ref SetNodeMap s, Path prefix, Action<Path> f) => fieldpath_package.iteratePrefix⁔(ref s, prefix, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetNodeMap> Leaves(this ref SetNodeMap s) => fieldpath_package.Leaves⁔(ref s);
}
partial class fieldpathᴛexcludeFilter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Set> Filter(this excludeFilter t, ж<Set> Ꮡset) => fieldpath_package.Filter⁔(t, Ꮡset);
}
partial class fieldpathᴛincludeMatcherFilter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Set> Filter(this includeMatcherFilter pf, ж<Set> Ꮡset) => fieldpath_package.Filter⁔(pf, Ꮡset);
}
partial class fieldpathᴛobjectWalker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void walk(this ж<objectWalker> Ꮡw) => fieldpath_package.walk⁔(Ꮡw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PathElement GuessBestListPathElement(this ж<objectWalker> Ꮡw, nint indexʗp, value.Value item) => fieldpath_package.GuessBestListPathElement⁔(Ꮡw, indexʗp, item);
}
partial class fieldpathᴛreusableBuilder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string unsafeString(this ref reusableBuilder r) => fieldpath_package.unsafeString⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<bytes.Buffer> reset(this ж<reusableBuilder> Ꮡr) => fieldpath_package.reset⁔(Ꮡr);
}
partial class fieldpathᴛsortedMemberMatcher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this sortedMemberMatcher s) => fieldpath_package.Len⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this sortedMemberMatcher s, nint i, nint j) => fieldpath_package.Less⁔(s, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this sortedMemberMatcher s, nint i, nint j) => fieldpath_package.Swap⁔(s, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint location, bool ok) Find(this sortedMemberMatcher s, PathElementMatcher p) => fieldpath_package.Find⁔(s, p);
}
partial class fieldpathᴛsortedPathElementValues {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this sortedPathElementValues spev) => fieldpath_package.Len⁔(spev);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this sortedPathElementValues spev, nint i, nint j) => fieldpath_package.Less⁔(spev, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this sortedPathElementValues spev, nint i, nint j) => fieldpath_package.Swap⁔(spev, i, j);
}
partial class fieldpathᴛsortedPathElements {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this sortedPathElements spe) => fieldpath_package.Len⁔(spe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this sortedPathElements spe, nint i, nint j) => fieldpath_package.Less⁔(spe, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this sortedPathElements spe, nint i, nint j) => fieldpath_package.Swap⁔(spe, i, j);
}
partial class fieldpathᴛsortedSetNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this sortedSetNode s) => fieldpath_package.Len⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this sortedSetNode s, nint i, nint j) => fieldpath_package.Less⁔(s, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this sortedSetNode s, nint i, nint j) => fieldpath_package.Swap⁔(s, i, j);
}
partial class fieldpathᴛversionedSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Set> Set(this versionedSet v) => fieldpath_package.Set⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static APIVersion APIVersion(this versionedSet v) => fieldpath_package.APIVersion⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Applied(this versionedSet v) => fieldpath_package.Applied⁔(v);
}
// </MethodForwarders>
