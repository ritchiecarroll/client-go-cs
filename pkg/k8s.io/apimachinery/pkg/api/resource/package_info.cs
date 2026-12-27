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
global using infꓸRounder = go.gopkg.@in.inf.v0.inf_package.rounder;
using inf = go.gopkg.@in.inf.v0.inf_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.api.resource_package;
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
[assembly: GoImplement<fastLookup, suffixer>]
[assembly: GoImplement<infDecAmount, CanonicalValue>]
[assembly: GoImplement<int64Amount, CanonicalValue>]
// </InterfaceImplementations>

// <ImplicitConversions>
[assembly: GoImplicitConv<Scale, inf.Scale>(Inverted = true, ValueType = "int32")]
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Quantity))]
[assembly: GoFieldAccess(typeof(suffixHandler))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/amount.go", "amount.cs", "ABxAggAMIJYABhiClKSkzoKClIaUAAIQooKClKiCgoKCqILIgoKUgpSkpLa0goKUgpSkpLa2lKSkzIKUpIKCpIKClLSCgpSCgpSCtIKClIKClLSogqqClKSCgqSCgpS0goKUgpS0goKUgpS0qoKClIKsooKUgpaClIKClLSCgpS0rKKCgpSCAAYWgoKCrKKCgoSCloKCpqyigoKC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/generated.pb.go", "generated.pb.cs", "ABQslA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/math.go", "math.cs", "ABpCgoKCgoaChgAGGIKClILGgpSCxqiCgpSClIKqgoKUgpSCqoKClIKUgqqCgpSClIKqgoKUgpSCqoKUpKSkpKSkgoKCgqbOgoKmgoKCgpSCgoKClJSmgoKUpqaClKSkpKSkpKSkpKSkpKSkpKSkpKTMgoKWgpSCqrKCgoKClJaCgsiCgsaCgsaClK6ygoKCgoKUgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/quantity.go", "quantity.cs", "ADKWAoKCgpQABBaCgpjygoKWgpSCtNqCgoKCgpSUtPqCgoKCgpTGgoL6gqiCgoKCgoKClMaCggAHEpaCgoKClIKCpoKUxoKCgoKUxuqCqIKClIKmgoKmgoKmgoKClIK0gpaEtOiGgoKUgoKClIKClpSCxoLGyoKCqIKChIKCqIKCroKqgqaElIKmqoKCgpSumJgAARKCgqaCgsaElIKE2LqUgoKmgoIABBCCgoKCgpSClIKmroKUgoKUlIKUgoKClIKCpoKqgoKUqKKCgpSogoKUgoKsgoKUqIKClKqCgpSqgoKkvIKCgoKCloKUgoKCqqKCgoKUgpSClMqigoKUgpTKooKClMqCgpSqgoKkqIKCgoKUqoIABBSigpSCgoKClKiCgoKCgpSCgoaCgoKYgoKCgqamqKKqgoKCgoKUgqaCgqiCpoKCgqaCgoKmgoKmgqqiAAUQggAFFIIABRCC3oKqgq6CgoKUgqiCqIKogoKCAAYigoKClIKogqiigpSClA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/quantity_proto.go", "quantity_proto.cs", "ABkysoKCgoKUqoKCqoKCgoKWgoKChIKUpoKCgoKCgpSCpqKClpaCpoKqgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUloKClJa0goKClIKUgpTYgpSmgoKCgoKCgpSClIKCgoKmgpSCgpSClIKCpqSCpIKCgpSClIKCgoKmgoKUpIKCgoKClIKUgoKCgqaCgpSCgpSUpKSCpLaogg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/scale_int.go", "scale_int.cs", "ABw4loIAAhaigoKsgq6CgoKCgoKUqIKCgrKCgqqUmIKCpg==", "32-34:1;75-79:1", "", "", "", "64:47,65:9")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/suffix.go", "suffix.cs", "AB9EAAsYgoKUgpSClIKCpqKCgpSmsoKmsoIACxiClKSkpKSkpKSmgpiCgoKCgoaUgoKCgoKCgoKClKaClKSkgpSClKSmgpSkpIKUgpSCgoKClIKkpoSAgqSAgraCgoKUpg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABQyooKoooKCqKKClIKC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/resource/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.api;

using static go.k8s.io.apimachinery.pkg.api.resource_package;
using inf = go.gopkg.@in.inf.v0.inf_package;

[GoPackage("resource", ImportPath = "k8s.io/apimachinery/pkg/api/resource")]
public static partial class resource_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface suffixer {}
    internal partial struct bePair {}
    internal partial struct fastLookup {}
    internal partial struct infDecAmount {}
    internal partial struct listSuffixer {}
    internal partial struct suffix {}
    [GoBoxViews] internal partial struct suffixHandler {}
    public partial interface CanonicalValue {}
    public partial struct Format {}
    public partial struct Quantity {}
    public partial struct QuantityValue {}
    public partial struct Scale {}
    public partial struct int64Amount {}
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
    [GoInit] internal static void initᴛᴛimportꓸgopkg_inꓸinf_v0() => builtin.initPackage(typeof(gopkg.@in.inf.v0.inf_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcborꓸdirect() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbig() => builtin.initPackage(typeof(go.math.big_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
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
[GoMethodHost(typeof(resource_package.Quantity)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourceᴛQuantity;
[GoMethodHost(typeof(resource_package.QuantityValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourceᴛQuantityValue;
[GoMethodHost(typeof(resource_package.Scale)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourceᴛScale;
[GoMethodHost(typeof(resource_package.fastLookup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourceᴛfastLookup;
[GoMethodHost(typeof(resource_package.infDecAmount)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourceᴛinfDecAmount;
[GoMethodHost(typeof(resource_package.int64Amount)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourceᴛint64Amount;
[GoMethodHost(typeof(resource_package.listSuffixer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourceᴛlistSuffixer;
[GoMethodHost(typeof(resource_package.suffixHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourceᴛsuffixHandler;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class resourceᴛQuantity {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Quantity m) => resource_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Quantity DeepCopy(this Quantity q) => resource_package.DeepCopy⁔(q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> OpenAPISchemaType(this Quantity _) => resource_package.OpenAPISchemaType⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPISchemaFormat(this Quantity _) => resource_package.OpenAPISchemaFormat⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> OpenAPIV3OneOfTypes(this Quantity _) => resource_package.OpenAPIV3OneOfTypes⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> result, slice<byte> suffix) CanonicalizeBytes(this ref Quantity q, slice<byte> @out) => resource_package.CanonicalizeBytes⁔(ref q, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static float64 AsApproximateFloat64(this ref Quantity q) => resource_package.AsApproximateFloat64⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static float64 AsFloat64Slow(this ref Quantity q) => resource_package.AsFloat64Slow⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64, bool) AsInt64(this ref Quantity q) => resource_package.AsInt64⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Quantity> ToDec(this ж<Quantity> Ꮡq) => resource_package.ToDec⁔(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<inf.Dec> AsDec(this ref Quantity q) => resource_package.AsDec⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> result, int32 exponent) AsCanonicalBytes(this ref Quantity q, slice<byte> @out) => resource_package.AsCanonicalBytes⁔(ref q, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsZero(this ref Quantity q) => resource_package.IsZero⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Sign(this ref Quantity q) => resource_package.Sign⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (CanonicalValue, bool) AsScale(this ref Quantity q, Scale scale) => resource_package.AsScale⁔(ref q, scale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool RoundUp(this ref Quantity q, Scale scale) => resource_package.RoundUp⁔(ref q, scale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add(this ж<Quantity> Ꮡq, Quantity y) => resource_package.Add⁔(Ꮡq, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Sub(this ж<Quantity> Ꮡq, Quantity y) => resource_package.Sub⁔(Ꮡq, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Mul(this ж<Quantity> Ꮡq, int64 y) => resource_package.Mul⁔(Ꮡq, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Cmp(this ref Quantity q, Quantity y) => resource_package.Cmp⁔(ref q, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint CmpInt64(this ref Quantity q, int64 y) => resource_package.CmpInt64⁔(ref q, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Neg(this ref Quantity q) => resource_package.Neg⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this Quantity q, Quantity v) => resource_package.Equal⁔(q, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Quantity> Ꮡq) => resource_package.String⁔(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Quantity q) => resource_package.MarshalJSON⁔(q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this Quantity qʗp) => resource_package.MarshalCBOR⁔(qʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any ToUnstructured(this Quantity qʗp) => resource_package.ToUnstructured⁔(qʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ref Quantity q, slice<byte> value) => resource_package.UnmarshalJSON⁔(ref q, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ref Quantity q, slice<byte> value) => resource_package.UnmarshalCBOR⁔(ref q, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Value(this ref Quantity q) => resource_package.Value⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 MilliValue(this ref Quantity q) => resource_package.MilliValue⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 ScaledValue(this ref Quantity q, Scale scale) => resource_package.ScaledValue⁔(ref q, scale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Set(this ref Quantity q, int64 value) => resource_package.Set⁔(ref q, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetMilli(this ref Quantity q, int64 value) => resource_package.SetMilli⁔(ref q, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetScaled(this ref Quantity q, int64 value, Scale scale) => resource_package.SetScaled⁔(ref q, value, scale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> data, error err) Marshal(this ж<Quantity> Ꮡm) => resource_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Quantity> Ꮡm, slice<byte> data) => resource_package.MarshalTo⁔(Ꮡm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Quantity> Ꮡm, slice<byte> data) => resource_package.MarshalToSizedBuffer⁔(Ꮡm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Quantity> Ꮡm) => resource_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Quantity m, slice<byte> data) => resource_package.Unmarshal⁔(ref m, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Quantity> Ꮡin, ж<Quantity> Ꮡout) => resource_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Quantity @in) => resource_package.OpenAPIModelName⁔(@in);
}
partial class resourceᴛQuantityValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref QuantityValue m) => resource_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Set(this ref QuantityValue q, @string s) => resource_package.Set⁔(ref q, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Type(this QuantityValue q) => resource_package.Type⁔(q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref QuantityValue @in, ж<QuantityValue> Ꮡout) => resource_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QuantityValue> DeepCopy(this ж<QuantityValue> Ꮡin) => resource_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this QuantityValue @in) => resource_package.OpenAPIModelName⁔(@in);
}
partial class resourceᴛScale {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static inf.Scale infScale(this Scale s) => resource_package.infScale⁔(s);
}
partial class resourceᴛfastLookup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int32 @base, int32 exponent, Format format, bool ok) interpret(this fastLookup l, suffix s) => resource_package.interpret⁔(l, s);
}
partial class resourceᴛinfDecAmount {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (infDecAmount, bool) AsScale(this infDecAmount a, Scale scale) => resource_package.AsScale⁔(a, scale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte> result, int32 exponent) AsCanonicalBytes(this infDecAmount a, slice<byte> @out) => resource_package.AsCanonicalBytes⁔(a, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte> result, int32 exponent) AsCanonicalBase1024Bytes(this infDecAmount a, slice<byte> @out) => resource_package.AsCanonicalBase1024Bytes⁔(a, @out);
}
partial class resourceᴛint64Amount {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Sign(this int64Amount a) => resource_package.Sign⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64, bool) AsInt64(this int64Amount a) => resource_package.AsInt64⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64 result, bool ok) AsScaledInt64(this int64Amount a, Scale scale) => resource_package.AsScaledInt64⁔(a, scale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<inf.Dec> AsDec(this int64Amount a) => resource_package.AsDec⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Cmp(this int64Amount a, int64Amount b) => resource_package.Cmp⁔(a, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Add(this ref int64Amount a, int64Amount b) => resource_package.Add⁔(ref a, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Sub(this ref int64Amount a, int64Amount b) => resource_package.Sub⁔(ref a, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Mul(this ref int64Amount a, int64 b) => resource_package.Mul⁔(ref a, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64Amount, bool) AsScale(this int64Amount a, Scale scale) => resource_package.AsScale⁔(a, scale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> result, int32 exponent) AsCanonicalBytes(this int64Amount a, slice<byte> @out) => resource_package.AsCanonicalBytes⁔(a, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> result, int32 exponent) AsCanonicalBase1024Bytes(this int64Amount a, slice<byte> @out) => resource_package.AsCanonicalBase1024Bytes⁔(a, @out);
}
partial class resourceᴛlistSuffixer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addSuffix(this ref listSuffixer ls, suffix s, bePair pair) => resource_package.addSuffix⁔(ref ls, s, pair);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int32 @base, int32 exponent, bool ok) lookup(this ref listSuffixer ls, suffix s) => resource_package.lookup⁔(ref ls, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (suffix s, bool ok) construct(this ref listSuffixer ls, int32 @base, int32 exponent) => resource_package.construct⁔(ref ls, @base, exponent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte> s, bool ok) constructBytes(this ref listSuffixer ls, int32 @base, int32 exponent) => resource_package.constructBytes⁔(ref ls, @base, exponent);
}
partial class resourceᴛsuffixHandler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (suffix s, bool ok) construct(this ref suffixHandler sh, int32 @base, int32 exponent, Format fmt) => resource_package.construct⁔(ref sh, @base, exponent, fmt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte> s, bool ok) constructBytes(this ref suffixHandler sh, int32 @base, int32 exponent, Format format) => resource_package.constructBytes⁔(ref sh, @base, exponent, format);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int32 @base, int32 exponent, Format fmt, bool ok) interpret(this ref suffixHandler sh, suffix suffix) => resource_package.interpret⁔(ref sh, suffix);
}
// </MethodForwarders>
