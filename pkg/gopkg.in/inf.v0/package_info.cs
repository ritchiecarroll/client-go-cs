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
using big = go.math.big_package;
using fmt = go.fmt_package;
using io = go.io_package;
// </ImportedTypeAliases>

using go;
using static go.gopkg.@in.inf.v0.inf_package;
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
[assembly: GoTypeAlias("Rounder", "go.gopkg.@in.inf.v0.inf_package.rounder")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<fmt_package.ScanState, io_package.RuneScanner>]
[assembly: GoImplement<fmt_package.State, io_package.Writer>]
[assembly: GoImplement<rndr, rounder>]
[assembly: GoImplement<scaleQuoExact, scaler>]
[assembly: GoImplement<sclr, scaler>]
[assembly: GoImplement<strings_package.Reader, io_package.RuneScanner>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Dec))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("gopkg.in/inf.v0@v0.9.1/dec.go", "dec.cs", "ABfGAdyCooKClLqCqoKogq7CgoKCqIKuooKqgoKqgoKqooKClAACEoKoooKCAAISgoKoooKCqoKCgoKqgoKCgqqygoKqggACGIKmgoKCgoKUgpSClAACEoIAAhy2hIKWgraCtIK2goKWhISEgpSU6oLasoKSgoKUlKaEkoKCgoKUpqakgpSmsoKUgoKUgqaCgpS2ooKUgqSCpKaElIKCgpSmpqKClIKCgoKUlISCgoKClIKCgpaCgoKCrIKCgpSmgoKSgoKCgpSClJSCgsaCgpSCtILGgrS0gpSClJSCgpQAAhCCgoKClIKClgACEIKClIKCzIKCgoKCgpSmooKClKiigoKUgqiCgpSCgpSCgoKUgqiCqIKCgpQ=", "", "", "24=NewInt/1/11/1,NewInt/2/11/1,NewInt/3/11/1,NewInt/4/11/1,NewInt/5/11/1,NewInt/6/11/2,NewInt/7/11/2,NewInt/8/11/2,NewInt/9/11/2,NewInt/10/11/2,NewInt/11/11/3;30=Invoke/1/1/7")]
[assembly: GoPositionMap("gopkg.in/inf.v0@v0.9.1/rounder.go", "rounder.cs", "AB12gqaCtpSCgoKShJSCkoKCgoKUlpSClLiClIKUpKiUgoLUpJSCgpSklIKClKSoqA==", "70-94:1;99-104:1;106-108:2;110-116:3;118-124:4;126-132:5;134-136:6;138-140:7;142-144:8")]
// </GoSourcePositionMaps>

namespace go.gopkg.@in.inf.v0;

using static go.gopkg.@in.inf.v0.inf_package;
using big = go.math.big_package;
using fmt = go.fmt_package;
using io = go.io_package;

[GoPackage("inf", ImportPath = "gopkg.in/inf.v0")]
public static partial class inf_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface scaler {}
    internal partial struct rndr {}
    internal partial struct scaleQuoExact {}
    internal partial struct sclr {}
    [GoLocalName("Rounder", Stored = typeof(go.gopkg.@in.inf.v0.inf_package.rounder))] public partial interface Rounderᴅ {}
    public partial interface rounder {}
    [GoBoxViews] public partial struct Dec {}
    public partial struct Scale {}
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
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbig() => builtin.initPackage(typeof(math.big_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(inf_package.Dec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class infᴛDec;
[GoMethodHost(typeof(inf_package.rndr)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class infᴛrndr;
[GoMethodHost(typeof(inf_package.scaleQuoExact)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class infᴛscaleQuoExact;
[GoMethodHost(typeof(inf_package.sclr)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class infᴛsclr;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class infᴛDec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Scale Scale(this ref Dec x) => inf_package.Scale⁔(ref x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64 u, bool ok) Unscaled(this ж<Dec> Ꮡx) => inf_package.Unscaled⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<big.Int> UnscaledBig(this ж<Dec> Ꮡx) => inf_package.UnscaledBig⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> SetScale(this ж<Dec> Ꮡz, Scale scale) => inf_package.SetScale⁔(Ꮡz, scale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> SetUnscaled(this ж<Dec> Ꮡz, int64 unscaled) => inf_package.SetUnscaled⁔(Ꮡz, unscaled);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> SetUnscaledBig(this ж<Dec> Ꮡz, ж<big.Int> Ꮡunscaled) => inf_package.SetUnscaledBig⁔(Ꮡz, Ꮡunscaled);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> Set(this ж<Dec> Ꮡz, ж<Dec> Ꮡx) => inf_package.Set⁔(Ꮡz, Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Sign(this ж<Dec> Ꮡx) => inf_package.Sign⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> Neg(this ж<Dec> Ꮡz, ж<Dec> Ꮡx) => inf_package.Neg⁔(Ꮡz, Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Cmp(this ж<Dec> Ꮡx, ж<Dec> Ꮡy) => inf_package.Cmp⁔(Ꮡx, Ꮡy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> Abs(this ж<Dec> Ꮡz, ж<Dec> Ꮡx) => inf_package.Abs⁔(Ꮡz, Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> Add(this ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy) => inf_package.Add⁔(Ꮡz, Ꮡx, Ꮡy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> Sub(this ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy) => inf_package.Sub⁔(Ꮡz, Ꮡx, Ꮡy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Dec> Mul(this ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy) => inf_package.Mul⁔(Ꮡz, Ꮡx, Ꮡy);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Dec> Round(this ж<Dec> Ꮡz, ж<Dec> Ꮡx, Scale s, Rounder r) => inf_package.Round⁔(Ꮡz, Ꮡx, s, r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Dec> QuoRound(this ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy, Scale s, Rounder r) => inf_package.QuoRound⁔(Ꮡz, Ꮡx, Ꮡy, s, r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<Dec> quo(this ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy, scaler s, Rounder r) => inf_package.quo⁔(Ꮡz, Ꮡx, Ꮡy, s, r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Dec> QuoExact(this ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy) => inf_package.QuoExact⁔(Ꮡz, Ꮡx, Ꮡy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Dec>, ж<big.Int>, ж<big.Int>) quoRem(this ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy, Scale s, bool useRem, ж<big.Int> ᏑremNum, ж<big.Int> ᏑremDen) => inf_package.quoRem⁔(Ꮡz, Ꮡx, Ꮡy, s, useRem, ᏑremNum, ᏑremDen);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Dec> rescale(this ж<Dec> Ꮡx, Scale newScale) => inf_package.rescale⁔(Ꮡx, newScale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Dec> Ꮡx) => inf_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Format(this ж<Dec> Ꮡx, fmt.State s, rune ch) => inf_package.Format⁔(Ꮡx, s, ch);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Dec>, error) scan(this ж<Dec> Ꮡz, io.RuneScanner r) => inf_package.scan⁔(Ꮡz, r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Dec>, bool) SetString(this ж<Dec> Ꮡz, @string s) => inf_package.SetString⁔(Ꮡz, s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Scan(this ж<Dec> Ꮡz, fmt.ScanState s, rune ch) => inf_package.Scan⁔(Ꮡz, s, ch);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) GobEncode(this ж<Dec> Ꮡx) => inf_package.GobEncode⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error GobDecode(this ж<Dec> Ꮡz, slice<byte> buf) => inf_package.GobDecode⁔(Ꮡz, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalText(this ж<Dec> Ꮡx) => inf_package.MarshalText⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalText(this ж<Dec> Ꮡz, slice<byte> data) => inf_package.UnmarshalText⁔(Ꮡz, data);
}
partial class infᴛrndr {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool UseRemainder(this rndr r) => inf_package.UseRemainder⁔(r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<Dec> Round(this rndr r, ж<Dec> Ꮡz, ж<Dec> Ꮡquo, ж<big.Int> ᏑremNum, ж<big.Int> ᏑremDen) => inf_package.Round⁔(r, Ꮡz, Ꮡquo, ᏑremNum, ᏑremDen);
}
partial class infᴛscaleQuoExact {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Scale Scale(this scaleQuoExact sqe, ж<Dec> Ꮡx, ж<Dec> Ꮡy) => inf_package.Scale⁔(sqe, Ꮡx, Ꮡy);
}
partial class infᴛsclr {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Scale Scale(this sclr s, ж<Dec> Ꮡx, ж<Dec> Ꮡy) => inf_package.Scale⁔(s, Ꮡx, Ꮡy);
}
// </MethodForwarders>
