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
using randfill = go.sigs.k8s.io.randfill_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.intstr_package;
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
[assembly: GoImplement<IntOrString, go.sigs.k8s.io.randfill_package.NativeSelfFiller>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(IntOrString))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/intstr/generated.pb.go", "generated.pb.cs", "ABg6lMKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCpoKCgoKCgpSClLKClIKCgoKCgqaClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgti0goKClIKUgoKCgqaClLS0gpS0tKSClIKmqIKC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/intstr/instr_fuzz.go", "instr_fuzz.cs", "ABc0ooKUgoKClIKCug==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/intstr/intstr.go", "intstr.cs", "ACx4goSUqIKogqqCgoKUqKKCgpSCpqKAgoK2gIK2gqiigpSClKyCgoKUqIKUpKTIgpSkpAAEEJiYlKKClAACEIKClIKClIKClKaugoKUgoKUgoKUpqqilKSCgoKUpKailKSCgoKClJSCgpSk")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/intstr/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static go.k8s.io.apimachinery.pkg.util.intstr_package;
using randfill = go.sigs.k8s.io.randfill_package;

[GoPackage("intstr", ImportPath = "k8s.io/apimachinery/pkg/util/intstr")]
public static partial class intstr_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct IntOrString {}
    public partial struct Type {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcborꓸdirect() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸruntimeꓸdebug() => builtin.initPackage(typeof(go.runtime.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸrandfill() => builtin.initPackage(typeof(sigs.k8s.io.randfill_package));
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
[GoMethodHost(typeof(intstr_package.IntOrString)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class intstrᴛIntOrString;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class intstrᴛIntOrString {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IntOrString m) => intstr_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IntOrString> Ꮡm) => intstr_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IntOrString> Ꮡm, slice<byte> dAtA) => intstr_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IntOrString m, slice<byte> dAtA) => intstr_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IntOrString> Ꮡm) => intstr_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IntOrString m, slice<byte> dAtA) => intstr_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RandFill(this ж<IntOrString> Ꮡintstr, randfill.Continue c) => intstr_package.RandFill⁔(Ꮡintstr, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<IntOrString> Ꮡintstr, slice<byte> value) => intstr_package.UnmarshalJSON⁔(Ꮡintstr, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ж<IntOrString> Ꮡintstr, slice<byte> value) => intstr_package.UnmarshalCBOR⁔(Ꮡintstr, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IntOrString> Ꮡintstr) => intstr_package.String⁔(Ꮡintstr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint IntValue(this ref IntOrString intstr) => intstr_package.IntValue⁔(ref intstr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this IntOrString intstr) => intstr_package.MarshalJSON⁔(intstr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this IntOrString intstr) => intstr_package.MarshalCBOR⁔(intstr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> OpenAPISchemaType(this IntOrString _) => intstr_package.OpenAPISchemaType⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPISchemaFormat(this IntOrString _) => intstr_package.OpenAPISchemaFormat⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> OpenAPIV3OneOfTypes(this IntOrString _) => intstr_package.OpenAPIV3OneOfTypes⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IntOrString @in) => intstr_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
