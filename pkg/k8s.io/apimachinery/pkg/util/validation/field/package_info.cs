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
using utilerrors = go.k8s.io.apimachinery.pkg.util.errors_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.validation.field_package;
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
[assembly: GoImplement<Error, error>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<strings_package.Builder, io_package.Writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Error))]
[assembly: GoFieldAccess(typeof(Path))]
[assembly: GoFieldAccess(typeof(pathOptions))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/validation/field/error_matcher.go", "error_matcher.cs", "AC50hoKUgpSClIIAAhCygoKUgoK4gpSClIKmgoKUgoK4gpSClIKUgqaogoKChKaqopSCgriCgpSCgoKUpoKCgpSCgpSClLiCgpSCgpSCgpSCgpSCgpSogqiCgqyCggACLoKCgqqCggACFoKCrIKCqoKCqIKCqIKCqoKCqoKGqoKGrIKGAAcogpSClJqCgoKClKaCgoKCgoKCipiCpqaClJSCgg==", "143-147:1;302-304:1;311-313:1;321-323:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/validation/field/errors.go", "errors.cs", "ADKiAYKUpKTIloKogqiC6piCgqS2goKU5rTGgoKEgoSclNaCtIKmqKKCqKKCABFsgpSkpKSkpKSkpKSkpKTKggAHFIIABhSCAAcUggAGEoIABxiigoKCgpSUAAcYggAKGIKCgoKClJSUAAcYooKCgoKUlJQABxSCrIKUgoKClJSmgoKUpgAHFoIABxaigoKCgpSUlAAJHoKCgpS6goKUqIKClKiCgpSogoKUgoKCgoKUgpSmgoKCgpSoooKClqiCgoKCpqiigqiigqiCgpSoooKogoKUpqKCpoKClKiCgpSogoKCgqasgpSCgoKUlKY=", "468-473:1", "", "215=String/1/1/2;224=String/1/1/2;232=String/1/1/2;241=String/1/1/2;249=String/1/1/2;268=String/1/1/2;277=String/1/1/2;299=String/1/1/2;320=String/1/1/2;352=String/1/1/2;361=String/1/1/2,Error/1/1/4;382=String/1/1/2;547=String/1/1/2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/validation/field/path.go", "path.cs", "ACFCgoK6ooKClAAIFqKCspSoopaoooKCqoKqgqiigpaCgqiCgoKElIKUpg==", "34-36:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util.validation;

using static go.k8s.io.apimachinery.pkg.util.validation.field_package;
using utilerrors = go.k8s.io.apimachinery.pkg.util.errors_package;
using ꓸꓸꓸerrorsꓸMatcher = variadic<go.k8s.io.apimachinery.pkg.util.errors_package.Matcher>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("field", ImportPath = "k8s.io/apimachinery/pkg/util/validation/field")]
public static partial class field_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface TestIntf {}
    public partial struct Error {}
    public partial struct ErrorList {}
    public partial struct ErrorMatcher {}
    public partial struct ErrorType {}
    public partial struct NormalizationRule {}
    public partial struct OmitValueType {}
    public partial struct Path {}
    public partial struct ValidationStabilityLevel {}
    public partial struct pathOptions {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸerrors() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸregexp() => builtin.initPackage(typeof(regexp_package));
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
[GoMethodHost(typeof(field_package.Error)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldᴛError;
[GoMethodHost(typeof(field_package.ErrorList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldᴛErrorList;
[GoMethodHost(typeof(field_package.ErrorMatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldᴛErrorMatcher;
[GoMethodHost(typeof(field_package.ErrorType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldᴛErrorType;
[GoMethodHost(typeof(field_package.Path)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldᴛPath;
[GoMethodHost(typeof(field_package.ValidationStabilityLevel)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldᴛValidationStabilityLevel;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fieldᴛError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsAlpha(this ref Error e) => field_package.IsAlpha⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsBeta(this ref Error e) => field_package.IsBeta⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref Error e) => field_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ErrorBody(this ref Error e) => field_package.ErrorBody⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Error> WithOrigin(this ж<Error> Ꮡe, @string o) => field_package.WithOrigin⁔(Ꮡe, o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Error> MarkCoveredByDeclarative(this ж<Error> Ꮡe) => field_package.MarkCoveredByDeclarative⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Error> MarkAlpha(this ж<Error> Ꮡe) => field_package.MarkAlpha⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Error> MarkShortCircuitedInDV(this ж<Error> Ꮡe) => field_package.MarkShortCircuitedInDV⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Error> MarkBeta(this ж<Error> Ꮡe) => field_package.MarkBeta⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Error> MarkFromImperative(this ж<Error> Ꮡe) => field_package.MarkFromImperative⁔(Ꮡe);
}
partial class fieldᴛErrorList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList WithOrigin(this ErrorList list, @string origin) => field_package.WithOrigin⁔(list, origin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList MarkCoveredByDeclarative(this ErrorList list) => field_package.MarkCoveredByDeclarative⁔(list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList PrefixDetail(this ErrorList list, @string prefix) => field_package.PrefixDetail⁔(list, prefix);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static utilerrors.Aggregate ToAggregate(this ErrorList list) => field_package.ToAggregate⁔(list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList Filter(this ErrorList list, params ꓸꓸꓸerrorsꓸMatcher fnsʗp) => field_package.Filter⁔(list, fnsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList ExtractCoveredByDeclarative(this ErrorList list) => field_package.ExtractCoveredByDeclarative⁔(list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList MarkAlpha(this ErrorList list) => field_package.MarkAlpha⁔(list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList MarkBeta(this ErrorList list) => field_package.MarkBeta⁔(list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList MarkFromImperative(this ErrorList list) => field_package.MarkFromImperative⁔(list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList MarkShortCircuit(this ErrorList list) => field_package.MarkShortCircuit⁔(list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorList RemoveCoveredByDeclarative(this ErrorList list) => field_package.RemoveCoveredByDeclarative⁔(list);
}
partial class fieldᴛErrorMatcher {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Matches(this ErrorMatcher m, ж<Error> Ꮡwant, ж<Error> Ꮡgot) => field_package.Matches⁔(m, Ꮡwant, Ꮡgot);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string normalizePath(this ErrorMatcher m, @string path) => field_package.normalizePath⁔(m, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Render(this ErrorMatcher m, ж<Error> Ꮡe) => field_package.Render⁔(m, Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher Exactly(this ErrorMatcher m) => field_package.Exactly⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByType(this ErrorMatcher m) => field_package.ByType⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByField(this ErrorMatcher m) => field_package.ByField⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByFieldNormalized(this ErrorMatcher m, slice<NormalizationRule> rules) => field_package.ByFieldNormalized⁔(m, rules);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByValue(this ErrorMatcher m) => field_package.ByValue⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByOrigin(this ErrorMatcher m) => field_package.ByOrigin⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher RequireOriginWhenInvalid(this ErrorMatcher m) => field_package.RequireOriginWhenInvalid⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher BySource(this ErrorMatcher m) => field_package.BySource⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher MatchAncestorShortCircuit(this ErrorMatcher m) => field_package.MatchAncestorShortCircuit⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher MatchShortCircuit(this ErrorMatcher m) => field_package.MatchShortCircuit⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByValidationStabilityLevel(this ErrorMatcher m) => field_package.ByValidationStabilityLevel⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByDetailExact(this ErrorMatcher m) => field_package.ByDetailExact⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByDetailSubstring(this ErrorMatcher m) => field_package.ByDetailSubstring⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrorMatcher ByDetailRegexp(this ErrorMatcher m) => field_package.ByDetailRegexp⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Test(this ErrorMatcher m, TestIntf tb, ErrorList want, ErrorList got) => field_package.Test⁔(m, tb, want, got);
}
partial class fieldᴛErrorType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ErrorType t) => field_package.String⁔(t);
}
partial class fieldᴛPath {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Path> Root(this ж<Path> Ꮡp) => field_package.Root⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Path> Child(this ж<Path> Ꮡp, @string name, params ꓸꓸꓸstring moreNamesʗp) => field_package.Child⁔(Ꮡp, name, moreNamesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Path> Index(this ж<Path> Ꮡp, nint index) => field_package.Index⁔(Ꮡp, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Path> Key(this ж<Path> Ꮡp, @string key) => field_package.Key⁔(Ꮡp, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Path> Ꮡp) => field_package.String⁔(Ꮡp);
}
partial class fieldᴛValidationStabilityLevel {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ValidationStabilityLevel v) => field_package.String⁔(v);
}
// </MethodForwarders>
