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
// </ImportedTypeAliases>

using go;
using static go.gopkg.@in.evanphx.json_patch.v4.jsonpatch_package;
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
[assembly: GoImplement<AccumulatedCopySizeError, error>(Pointer = true)]
[assembly: GoImplement<partialArray, container>(Pointer = true)]
[assembly: GoImplement<partialDoc, container>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(lazyNode))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("gopkg.in/evanphx/json-patch.v4@v4.13.0/errors.go", "errors.cs", "AAscgqiCAAcWgqiC")]
[assembly: GoPositionMap("gopkg.in/evanphx/json-patch.v4@v4.13.0/merge.go", "merge.cs", "AAoUgpSCgqaUgqaUpoKCgoKUppSCgqaU7IKUgpSUgsqigoKUuKailIKClKaUpoKCmoKogqaClJSUlIKmgqaCpoKmhIKClKaClIKmlJSCpqamAAIQgpSClAACEIKCloKogqiqgoKUgoKmgoKmgoKmroKClIKCpoKCpoKCpoKCgpSCgqamqoKClIKUgoKmrIKClJSCgsaCgsaCgsikgoKUgoKCgpSCpqSClKiCgoKEgoKWgoKWlIKCgoKUgvaCxoKCxsj2uIKCgqY=")]
[assembly: GoPositionMap("gopkg.in/evanphx/json-patch.v4@v4.13.0/patch.go", "patch.cs", "ABU6goKCggAWNIKmgpSkpKTIgoKCgoKmooKUgoKUgoKCpqKCpoKmlIKmgqaigqaCppSCpoKmgpSCppSCpqaigqaUgqaCpqKCppSCpoKmsoKCgqa4goKCuIKmgqaClIKmgqaCpoK4poKmgqaCgriogoKUlIKmpqiCgpSUgqamqIKClJSCpqamgoKmqIKClJSCpqamgoKC+LSk+KaClJSCppSUlISUgqaCpIKmpILKpoKCpoKCpoKmgoKCpoKqgoKCpoKClIKUpoKmgoKCpoKCppSUlIKmgoKUgpSmgoKUgqaClIKmgoKUgpSmgqamgoKCppSCpoKClIKUppSClIKogoKCppSCpoKCpqaCgoKmlIKmgoKmpqKCgqaClIKCgsqUtLSmppSCpoKCpoKCpqaCgoKmlIKmgoKmgoKmgoKmlIKmgoKmpqKCgqaClJSCtIK2gqamlIKmgoKmgoKUgoKmgqamooKCppSCpoKCpoKCppSCpoKCpoKCpoKCpqiCgoKUgoKUqIKUlIKmqoKqgoKmgoKUppSCppSUgqS0tLS0tLS2griCpgACFpaC")]
// </GoSourcePositionMaps>

namespace go.gopkg.@in.evanphx.json_patch.v4;

using static go.gopkg.@in.evanphx.json_patch.v4.jsonpatch_package;

[GoPackage("jsonpatch", ImportPath = "gopkg.in/evanphx/json-patch.v4")]
public static partial class jsonpatch_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface container {}
    [GoBoxViews] internal partial struct lazyNode {}
    internal partial struct partialArray {}
    internal partial struct partialDoc {}
    public partial struct AccumulatedCopySizeError {}
    public partial struct ArraySizeError {}
    public partial struct Operation {}
    public partial struct Patch {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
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
[GoMethodHost(typeof(jsonpatch_package.AccumulatedCopySizeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpatchᴛAccumulatedCopySizeError;
[GoMethodHost(typeof(jsonpatch_package.ArraySizeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpatchᴛArraySizeError;
[GoMethodHost(typeof(jsonpatch_package.Operation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpatchᴛOperation;
[GoMethodHost(typeof(jsonpatch_package.Patch)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpatchᴛPatch;
[GoMethodHost(typeof(jsonpatch_package.lazyNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpatchᴛlazyNode;
[GoMethodHost(typeof(jsonpatch_package.partialArray)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpatchᴛpartialArray;
[GoMethodHost(typeof(jsonpatch_package.partialDoc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpatchᴛpartialDoc;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonpatchᴛAccumulatedCopySizeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref AccumulatedCopySizeError a) => jsonpatch_package.Error⁔(ref a);
}
partial class jsonpatchᴛArraySizeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref ArraySizeError a) => jsonpatch_package.Error⁔(ref a);
}
partial class jsonpatchᴛOperation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Kind(this Operation o) => jsonpatch_package.Kind⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, error) Path(this Operation o) => jsonpatch_package.Path⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, error) From(this Operation o) => jsonpatch_package.From⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<lazyNode> value(this Operation o) => jsonpatch_package.value⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, error) ValueInterface(this Operation o) => jsonpatch_package.ValueInterface⁔(o);
}
partial class jsonpatchᴛPatch {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error add(this Patch p, ж<container> Ꮡdoc, Operation op) => jsonpatch_package.add⁔(p, Ꮡdoc, op);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error remove(this Patch p, ж<container> Ꮡdoc, Operation op) => jsonpatch_package.remove⁔(p, Ꮡdoc, op);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error replace(this Patch p, ж<container> Ꮡdoc, Operation op) => jsonpatch_package.replace⁔(p, Ꮡdoc, op);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error move(this Patch p, ж<container> Ꮡdoc, Operation op) => jsonpatch_package.move⁔(p, Ꮡdoc, op);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error test(this Patch p, ж<container> Ꮡdoc, Operation op) => jsonpatch_package.test⁔(p, Ꮡdoc, op);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error copy(this Patch p, ж<container> Ꮡdoc, Operation op, ж<int64> ᏑaccumulatedCopySize) => jsonpatch_package.copy⁔(p, Ꮡdoc, op, ᏑaccumulatedCopySize);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Apply(this Patch p, slice<byte> doc) => jsonpatch_package.Apply⁔(p, doc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) ApplyIndent(this Patch p, slice<byte> doc, @string indent) => jsonpatch_package.ApplyIndent⁔(p, doc, indent);
}
partial class jsonpatchᴛlazyNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) MarshalJSON(this ref lazyNode n) => jsonpatch_package.MarshalJSON⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error UnmarshalJSON(this ref lazyNode n, slice<byte> data) => jsonpatch_package.UnmarshalJSON⁔(ref n, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<partialDoc>, error) intoDoc(this ж<lazyNode> Ꮡn) => jsonpatch_package.intoDoc⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<partialArray>, error) intoAry(this ж<lazyNode> Ꮡn) => jsonpatch_package.intoAry⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> compact(this ref lazyNode n) => jsonpatch_package.compact⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tryDoc(this ж<lazyNode> Ꮡn) => jsonpatch_package.tryDoc⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tryAry(this ж<lazyNode> Ꮡn) => jsonpatch_package.tryAry⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool equal(this ж<lazyNode> Ꮡn, ж<lazyNode> Ꮡo) => jsonpatch_package.equal⁔(Ꮡn, Ꮡo);
}
partial class jsonpatchᴛpartialArray {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error set(this ref partialArray d, @string key, ж<lazyNode> Ꮡval) => jsonpatch_package.set⁔(ref d, key, Ꮡval);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error add(this ref partialArray d, @string key, ж<lazyNode> Ꮡval) => jsonpatch_package.add⁔(ref d, key, Ꮡval);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<lazyNode>, error) get(this ref partialArray d, @string key) => jsonpatch_package.get⁔(ref d, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error remove(this ref partialArray d, @string key) => jsonpatch_package.remove⁔(ref d, key);
}
partial class jsonpatchᴛpartialDoc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error set(this ref partialDoc d, @string key, ж<lazyNode> Ꮡval) => jsonpatch_package.set⁔(ref d, key, Ꮡval);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error add(this ref partialDoc d, @string key, ж<lazyNode> Ꮡval) => jsonpatch_package.add⁔(ref d, key, Ꮡval);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<lazyNode>, error) get(this ref partialDoc d, @string key) => jsonpatch_package.get⁔(ref d, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error remove(this ref partialDoc d, @string key) => jsonpatch_package.remove⁔(ref d, key);
}
// </MethodForwarders>
