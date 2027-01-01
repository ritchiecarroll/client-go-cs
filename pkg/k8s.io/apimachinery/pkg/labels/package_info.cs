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
using selection = go.k8s.io.apimachinery.pkg.selection_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.labels_package;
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
[assembly: GoImplement<ByKey, sort_package.Interface>]
[assembly: GoImplement<Set, Labels>(Pointer = true)]
[assembly: GoImplement<Set, Labels>]
[assembly: GoImplement<ValidatedSetSelector, Selector>(Pointer = true)]
[assembly: GoImplement<ValidatedSetSelector, Selector>]
[assembly: GoImplement<internalSelector, Selector>]
[assembly: GoImplement<nothingSelector, Selector>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Requirement))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/labels/labels.go", "labels.cs", "ACNYgoKCloKogoKogqiCgqyCqoIAAhSCqIKCgpSqgoKCgoKmgoKCyqqClIKUgpSogoKmgoKClIKmqqKUgqaCgoKClIKAgqSCgIKklA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/labels/selector.go", "selector.cs", "AChIpsq8gpSigpSmAA1CloLagoKCgoKCgqiWggACEIKogsqCgpSCgpSmgsyUlAAHNqKCgoCCtoKUgsaCxoLGgpSCgti2gpKmpoKCgqYACRyipIKClKSCgpSkpKSCgpSChIKohIKmgoKChIKmpMqCqIKogoKClKiCgoKogoKUgpSogoKUrIKCnoKUlKS0tLS0tLS0pqS0gpimpLSogoKUgoKCqKKCgoKCrIKCgqammIKCgpSqgoKCpILGpgATTgASKoKogpSkAAccooKCgpSogqiCgoKCpLSCtOaCgpSqgoKCgoKktIKCgoKCxoLmgpSqgoKClLyCpKSCpIIAEDSCkoKUxqiCgpKClMaqgoKCgoLOgpSCgoKUgoKUgoKUpIKCxtak2oKCgpSClIKClIKUtLSClK6CgoKCgpSCgpSAgqSCgqaqooKWtLS0tLS0tKSogoKClIKUgoKUgpSkgqTMgoKCgpSCgpS0pNaClIKCgpSCxtyCgoKCgpSCgoKUAAJEooKClK6CgoKClIKmgoKUpoKClK6CrIKClIKCgoKUloIAAhCCgpSCgpaCAAIQogAEHoKCgoKmpoKmgoKCloKCgoKCgpSCgpSmoqaCpoKCgpSmgoKmgqY=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/labels/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABQysoKCgoKUqIKClIKC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg;

using static go.k8s.io.apimachinery.pkg.labels_package;
using selection = go.k8s.io.apimachinery.pkg.selection_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using ꓸꓸꓸRequirement = variadic<labels_package.Requirement>;

[GoPackage("labels", ImportPath = "k8s.io/apimachinery/pkg/labels")]
public static partial class labels_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct internalSelector {}
    internal partial struct nothingSelector {}
    public partial interface Labels {}
    public partial interface Selector {}
    public partial struct ByKey {}
    public partial struct Lexer {}
    public partial struct Parser {}
    public partial struct ParserContext {}
    [GoBoxViews] public partial struct Requirement {}
    public partial struct Requirements {}
    public partial struct ScannedItem {}
    public partial struct Set {}
    public partial struct Token {}
    public partial struct ValidatedSetSelector {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidateꓸcontent() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.api.validate.content_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidation() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidationꓸfield() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.validation.field_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(go.k8s.io.klog.v2.klog_package));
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
[GoMethodHost(typeof(labels_package.ByKey)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛByKey;
[GoMethodHost(typeof(labels_package.Lexer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛLexer;
[GoMethodHost(typeof(labels_package.Parser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛParser;
[GoMethodHost(typeof(labels_package.Requirement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛRequirement;
[GoMethodHost(typeof(labels_package.Requirements)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛRequirements;
[GoMethodHost(typeof(labels_package.Set)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛSet;
[GoMethodHost(typeof(labels_package.ValidatedSetSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛValidatedSetSelector;
[GoMethodHost(typeof(labels_package.internalSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛinternalSelector;
[GoMethodHost(typeof(labels_package.nothingSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class labelsᴛnothingSelector;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class labelsᴛByKey {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this ByKey a) => labels_package.Len⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Swap(this ByKey a, nint i, nint j) => labels_package.Swap⁔(a, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Less(this ByKey a, nint i, nint j) => labels_package.Less⁔(a, i, j);
}
partial class labelsᴛLexer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static byte /*b*/ read(this ref Lexer l) => labels_package.read⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void unread(this ref Lexer l) => labels_package.unread⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token tok, @string lit) scanIDOrKeyword(this ref Lexer l) => labels_package.scanIDOrKeyword⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, @string) scanSpecialSymbol(this ref Lexer l) => labels_package.scanSpecialSymbol⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static byte skipWhiteSpaces(this ref Lexer l, byte ch) => labels_package.skipWhiteSpaces⁔(ref l, ch);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Token tok, @string lit) Lex(this ref Lexer l) => labels_package.Lex⁔(ref l);
}
partial class labelsᴛParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, @string) lookahead(this ref Parser p, ParserContext context) => labels_package.lookahead⁔(ref p, context);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, @string) consume(this ref Parser p, ParserContext context) => labels_package.consume⁔(ref p, context);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scan(this ref Parser p) => labels_package.scan⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (internalSelector, error) parse(this ref Parser p) => labels_package.parse⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Requirement>, error) parseRequirement(this ref Parser p) => labels_package.parseRequirement⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, selection.Operator, error) parseKeyAndInferOperator(this ref Parser p) => labels_package.parseKeyAndInferOperator⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (selection.Operator op, error err) parseOperator(this ref Parser p) => labels_package.parseOperator⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (sets.String, error) parseValues(this ref Parser p) => labels_package.parseValues⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (sets.String, error) parseIdentifiersList(this ref Parser p) => labels_package.parseIdentifiersList⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (sets.String, error) parseExactValue(this ref Parser p) => labels_package.parseExactValue⁔(ref p);
}
partial class labelsᴛRequirement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasValue(this ref Requirement r, @string value) => labels_package.hasValue⁔(ref r, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Matches(this ж<Requirement> Ꮡr, Labels ls) => labels_package.Matches⁔(Ꮡr, ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Key(this ref Requirement r) => labels_package.Key⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static selection.Operator Operator(this ref Requirement r) => labels_package.Operator⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static sets.String Values(this ref Requirement r) => labels_package.Values⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ValuesUnsorted(this ref Requirement r) => labels_package.ValuesUnsorted⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this Requirement r, Requirement x) => labels_package.Equal⁔(r, x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref Requirement r) => labels_package.String⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Requirement> Ꮡin, ж<Requirement> Ꮡout) => labels_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Requirement> DeepCopy(this ж<Requirement> Ꮡin) => labels_package.DeepCopy⁔(Ꮡin);
}
partial class labelsᴛRequirements {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Requirements r) => labels_package.String⁔(r);
}
partial class labelsᴛSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Set ls) => labels_package.String⁔(ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this Set ls, @string label) => labels_package.Has⁔(ls, label);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Get(this Set ls, @string label) => labels_package.Get⁔(ls, label);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, bool) Lookup(this Set ls, @string label) => labels_package.Lookup⁔(ls, label);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Selector AsSelector(this Set ls) => labels_package.AsSelector⁔(ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Selector, error) AsValidatedSelector(this Set ls) => labels_package.AsValidatedSelector⁔(ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Selector AsSelectorPreValidated(this Set ls) => labels_package.AsSelectorPreValidated⁔(ls);
}
partial class labelsᴛValidatedSetSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Matches(this ValidatedSetSelector s, Labels labels) => labels_package.Matches⁔(s, labels);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this ValidatedSetSelector s) => labels_package.Empty⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ValidatedSetSelector s) => labels_package.String⁔(s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Selector Add(this ValidatedSetSelector s, params ꓸꓸꓸRequirement rʗp) => labels_package.Add⁔(s, rʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (Requirements requirements, bool selectable) Requirements(this ValidatedSetSelector s) => labels_package.Requirements⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Selector DeepCopySelector(this ValidatedSetSelector s) => labels_package.DeepCopySelector⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string value, bool found) RequiresExactMatch(this ValidatedSetSelector s, @string label) => labels_package.RequiresExactMatch⁔(s, label);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector toFullSelector(this ValidatedSetSelector s) => labels_package.toFullSelector⁔(s);
}
partial class labelsᴛinternalSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static internalSelector DeepCopy(this internalSelector s) => labels_package.DeepCopy⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector DeepCopySelector(this internalSelector s) => labels_package.DeepCopySelector⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Empty(this internalSelector s) => labels_package.Empty⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector Add(this internalSelector s, params ꓸꓸꓸRequirement reqsʗp) => labels_package.Add⁔(s, reqsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Matches(this internalSelector s, Labels l) => labels_package.Matches⁔(s, l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Requirements, bool) Requirements(this internalSelector s) => labels_package.Requirements⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this internalSelector s) => labels_package.String⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string value, bool found) RequiresExactMatch(this internalSelector s, @string label) => labels_package.RequiresExactMatch⁔(s, label);
}
partial class labelsᴛnothingSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Matches(this nothingSelector n, Labels _) => labels_package.Matches⁔(n, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Empty(this nothingSelector n) => labels_package.Empty⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this nothingSelector n) => labels_package.String⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector Add(this nothingSelector n, params ꓸꓸꓸRequirement _ʗp) => labels_package.Add⁔(n, _ʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Requirements, bool) Requirements(this nothingSelector n) => labels_package.Requirements⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector DeepCopySelector(this nothingSelector n) => labels_package.DeepCopySelector⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string value, bool found) RequiresExactMatch(this nothingSelector n, @string label) => labels_package.RequiresExactMatch⁔(n, label);
}
// </MethodForwarders>
