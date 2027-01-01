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
// </ImportedTypeAliases>

using go;
using static go.github.com.go_openapi.swag.mangling_package;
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
[assembly: GoImplement<byInitialism, sort_package.Interface>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(indexOfInitialisms))]
[assembly: GoFieldAccess(typeof(options))]
[assembly: GoFieldAccess(typeof(splitter))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-openapi/swag/mangling@v0.27.1/initialism_index.go", "initialism_index.cs", "AA54ggAxZoLKsoSUgoKqgqSmlKaCgoKUgqaiAAoYgoKCggAIHoKUpKSkAAQYgoKmgqaCpoKmyoKUgqyCgqamgoKCpqaClIKmqIKCgqY=")]
[assembly: GoPositionMap("github.com/go-openapi/swag/mangling@v0.27.1/name_lexem.go", "name_lexem.cs", "ABg4gu6CAAUUooKUpoKmhIKWlKSUqMiAhJaUpIKUptqChqaCgpSsooKUpoKmhIKWlKSUqMiAhJaUpIKUptqChqaCgpSmgqaC", "", "", "34=trim/1/1/2")]
[assembly: GoPositionMap("github.com/go-openapi/swag/mangling@v0.27.1/name_mangler.go", "name_mangler.cs", "ABVgoriYvMwAAiKiqIIAAhCClJSkpIKCkqaCgqYABBiCgoKUgpSUAAIWgoKClIKUlAACGoKCgpSCgpS4lAACFoKClIKCgoKUppQAAhaCgoKUgoKClKaUAAIiggACQoKmgoKCkpSUgqaCkqaCgoqCpgAAEIK4iIa4pqKCqIKCgpSCpJQ=", "111-113:1;301-303:1;311-313:2", "", "25=optionsWithDefaults/1/1/1,newIndexOfInitialisms/1/1/2;31=withInitialismsCache/1/1/1,withReplaceFunc/1/1/2;35=withInitialismsCache/1/1/1,withReplaceFunc/1/1/2", "", "67:60,68:13,173:60,174:9,184:60,185:9")]
[assembly: GoPositionMap("github.com/go-openapi/swag/mangling@v0.27.1/options.go", "options.cs", "ABY4goKmAAIggoIAAx6CggADGKKSvqKSAAMegoK4gqiClKSkpKSkpKTIgtyCpg==", "50-52:1;67-69:1;81-83:1;90-92:1;107-109:1", "", "101=DefaultInitialisms/1/1/1")]
[assembly: GoPositionMap("github.com/go-openapi/swag/mangling@v0.27.1/pools.go", "pools.cs", "ABxMppS6AAQQppS6ppTMgoKUpoKClIKmpoKClKaCgpSmgqaCpoKmgg==")]
[assembly: GoPositionMap("github.com/go-openapi/swag/mangling@v0.27.1/split.go", "split.cs", "AA4coqaCgriCggAMHoK6ggAIFKKUgqaCpqaCgoKCpqaCgoKEqJSCjJaihIKmhAACEIKEqAAAKIKWhIKCgoKIuoKCgoKWqoCGyIKqppSCqKakgoKmgqgACBKilIKCgqaCgqSUpoKmgoKkqIKCgoKCppSmgqaCgpKmgraCtoKCsoKClLimqoKCgoKmgqamgoKCpqaCgpSmpoKU", "19-21:1;25-27:1;274-276:1;278-280:2;282-284:3;288-298:4", "", "", "", "233:73,234:9")]
[assembly: GoPositionMap("github.com/go-openapi/swag/mangling@v0.27.1/string_bytes.go", "string_bytes.cs", "AAkSgg==")]
[assembly: GoPositionMap("github.com/go-openapi/swag/mangling@v0.27.1/util.go", "util.cs", "AAwaloKoggACFoKElIKEgpSUqIKClKaCpoKCpoSCpoKCpoKUqIKClIKmgqiChIKUlKiCgqam")]
// </GoSourcePositionMaps>

namespace go.github.com.go_openapi.swag;

using static go.github.com.go_openapi.swag.mangling_package;
using bytes = go.bytes_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("mangling", ImportPath = "github.com/go-openapi/swag/mangling")]
public static partial class mangling_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct buffersPool {}
    internal partial struct byInitialism {}
    [GoBoxViews] internal partial struct indexOfInitialisms {}
    internal partial struct initialismMatch {}
    internal partial struct initialismMatches {}
    internal partial struct initialismsCache {}
    internal partial struct lexemKind {}
    internal partial struct lexemsPool {}
    internal partial struct matchesPool {}
    internal partial struct nameLexem {}
    internal partial struct pluralForm {}
    internal partial struct splitter {}
    internal partial struct stringsPool {}
    public partial struct NameMangler {}
    public partial struct options {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(go.unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(mangling_package.NameMangler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛNameMangler;
[GoMethodHost(typeof(mangling_package.buffersPool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛbuffersPool;
[GoMethodHost(typeof(mangling_package.byInitialism)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛbyInitialism;
[GoMethodHost(typeof(mangling_package.indexOfInitialisms)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛindexOfInitialisms;
[GoMethodHost(typeof(mangling_package.initialismMatch)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛinitialismMatch;
[GoMethodHost(typeof(mangling_package.initialismsCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛinitialismsCache;
[GoMethodHost(typeof(mangling_package.lexemsPool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛlexemsPool;
[GoMethodHost(typeof(mangling_package.matchesPool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛmatchesPool;
[GoMethodHost(typeof(mangling_package.nameLexem)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛnameLexem;
[GoMethodHost(typeof(mangling_package.options)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛoptions;
[GoMethodHost(typeof(mangling_package.pluralForm)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛpluralForm;
[GoMethodHost(typeof(mangling_package.splitter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛsplitter;
[GoMethodHost(typeof(mangling_package.stringsPool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class manglingᴛstringsPool;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class manglingᴛNameMangler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddInitialisms(this ref NameMangler m, params ꓸꓸꓸstring wordsʗp) => mangling_package.AddInitialisms⁔(ref m, wordsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> Initialisms(this ref NameMangler m) => mangling_package.Initialisms⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Camelize(this NameMangler m, @string word) => mangling_package.Camelize⁔(m, word);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ToFileName(this NameMangler m, @string name) => mangling_package.ToFileName⁔(m, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ToCommandName(this NameMangler m, @string name) => mangling_package.ToCommandName⁔(m, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ToHumanNameLower(this NameMangler m, @string name) => mangling_package.ToHumanNameLower⁔(m, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ToHumanNameTitle(this NameMangler m, @string name) => mangling_package.ToHumanNameTitle⁔(m, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ToJSONName(this NameMangler m, @string name) => mangling_package.ToJSONName⁔(m, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ToVarName(this NameMangler m, @string name) => mangling_package.ToVarName⁔(m, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ToGoName(this NameMangler m, @string name) => mangling_package.ToGoName⁔(m, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string goIdentifier(this NameMangler m, @string name, bool exported) => mangling_package.goIdentifier⁔(m, name, exported);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addInitialisms(this ref NameMangler m, params ꓸꓸꓸstring wordsʗp) => mangling_package.addInitialisms⁔(ref m, wordsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<@string>> split(this NameMangler m, @string str) => mangling_package.split⁔(m, str);
}
partial class manglingᴛbuffersPool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<bytes.Buffer> BorrowBuffer(this buffersPool p, nint size) => mangling_package.BorrowBuffer⁔(p, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RedeemBuffer(this buffersPool p, ж<bytes.Buffer> Ꮡs) => mangling_package.RedeemBuffer⁔(p, Ꮡs);
}
partial class manglingᴛbyInitialism {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this byInitialism s) => mangling_package.Len⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this byInitialism s, nint i, nint j) => mangling_package.Swap⁔(s, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this byInitialism s, nint i, nint j) => mangling_package.Less⁔(s, i, j);
}
partial class manglingᴛindexOfInitialisms {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<indexOfInitialisms> add(this ж<indexOfInitialisms> Ꮡm, params ꓸꓸꓸstring wordsʗp) => mangling_package.add⁔(Ꮡm, wordsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> sorted(this ref indexOfInitialisms m) => mangling_package.sorted⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void buildCache(this ж<indexOfInitialisms> Ꮡm) => mangling_package.buildCache⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static pluralForm pluralForm(this ref indexOfInitialisms m, @string key) => mangling_package.pluralForm⁔(ref m, key);
}
partial class manglingᴛinitialismMatch {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this initialismMatch m) => mangling_package.String⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isZero(this initialismMatch m) => mangling_package.isZero⁔(m);
}
partial class manglingᴛinitialismsCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void build(this ref initialismsCache c, slice<@string> @in, Func<@string, pluralForm> pluralfunc) => mangling_package.build⁔(ref c, @in, pluralfunc);
}
partial class manglingᴛlexemsPool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<nameLexem>> BorrowLexems(this lexemsPool p) => mangling_package.BorrowLexems⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RedeemLexems(this lexemsPool p, ж<slice<nameLexem>> Ꮡs) => mangling_package.RedeemLexems⁔(p, Ꮡs);
}
partial class manglingᴛmatchesPool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<initialismMatches> BorrowMatches(this matchesPool p) => mangling_package.BorrowMatches⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RedeemMatches(this matchesPool p, ж<initialismMatches> Ꮡs) => mangling_package.RedeemMatches⁔(p, Ꮡs);
}
partial class manglingᴛnameLexem {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool WriteTitleized(this nameLexem l, ж<bytes.Buffer> Ꮡw, bool alwaysUpper) => mangling_package.WriteTitleized⁔(l, Ꮡw, alwaysUpper);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool WriteLower(this nameLexem l, ж<bytes.Buffer> Ꮡw, bool alwaysLower) => mangling_package.WriteLower⁔(l, Ꮡw, alwaysLower);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetOriginal(this nameLexem l) => mangling_package.GetOriginal⁔(l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsInitialism(this nameLexem l) => mangling_package.IsInitialism⁔(l);
}
partial class manglingᴛoptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PrefixFunc prefixFunc(this ref options o) => mangling_package.prefixFunc⁔(ref o);
}
partial class manglingᴛpluralForm {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this pluralForm f) => mangling_package.String⁔(f);
}
partial class manglingᴛsplitter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<nameLexem>> split(this splitter s, @string name) => mangling_package.split⁔(s, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<initialismMatches> gatherInitialismMatches(this splitter s, slice<rune> nameRunes) => mangling_package.gatherInitialismMatches⁔(s, nameRunes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void findMatches(this splitter s, ж<initialismMatches> ᏑnewMatches, slice<rune> nameRunes, rune currentRune, nint currentRunePosition) => mangling_package.findMatches⁔(s, ᏑnewMatches, nameRunes, currentRune, currentRunePosition);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<nameLexem>> mapMatchesToNameLexems(this splitter s, slice<rune> nameRunes, ж<initialismMatches> Ꮡmatches) => mangling_package.mapMatchesToNameLexems⁔(s, nameRunes, Ꮡmatches);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nameLexem breakInitialism(this splitter s, @string original) => mangling_package.breakInitialism⁔(s, original);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void appendBrokenDownCasualString(this splitter s, ж<slice<nameLexem>> Ꮡsegments, slice<rune> str) => mangling_package.appendBrokenDownCasualString⁔(s, Ꮡsegments, str);
}
partial class manglingᴛstringsPool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<@string>> BorrowStrings(this stringsPool p) => mangling_package.BorrowStrings⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RedeemStrings(this stringsPool p, ж<slice<@string>> Ꮡs) => mangling_package.RedeemStrings⁔(p, Ꮡs);
}
// </MethodForwarders>
