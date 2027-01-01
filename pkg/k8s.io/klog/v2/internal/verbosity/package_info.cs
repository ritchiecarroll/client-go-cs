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
using static go.k8s.io.klog.v2.@internal.verbosity_package;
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
[assembly: GoImplement<levelSpec, Value>(Pointer = true)]
[assembly: GoImplement<moduleSpec, Value>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("k8s.io/klog/v2")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(VState))]
[assembly: GoFieldAccess(typeof(levelSpec))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/internal/verbosity/verbosity.go", "verbosity.cs", "ACNIgpiClAAIEoKmggASQoKogqiCqoKogqiigoKUgoKCAA0mgoKUgqaogoKUgoKClJSqgqiCppiigoKElIKClIKCgpSClIKWlIKCgqqCqqSEloKCqoIAAhCqgqqIgoKCnIKCgpSUAAISgoKEgoKUooKCpoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.klog.v2.@internal;

using static go.k8s.io.klog.v2.@internal.verbosity_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("verbosity", ImportPath = "k8s.io/klog/v2/internal/verbosity")]
public static partial class verbosity_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct levelSpec {}
    internal partial struct modulePat {}
    internal partial struct moduleSpec {}
    public partial interface Value {}
    public partial struct Level {}
    [GoBoxViews] [GoValueClone("pcs")] public partial struct VState {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸflag() => builtin.initPackage(typeof(flag_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(verbosity_package.VState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class verbosityᴛVState;
[GoMethodHost(typeof(verbosity_package.levelSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class verbosityᴛlevelSpec;
[GoMethodHost(typeof(verbosity_package.modulePat)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class verbosityᴛmodulePat;
[GoMethodHost(typeof(verbosity_package.moduleSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class verbosityᴛmoduleSpec;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class verbosityᴛVState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Value V(this ж<VState> Ꮡvs) => verbosity_package.V⁔(Ꮡvs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Value VModule(this ж<VState> Ꮡvs) => verbosity_package.VModule⁔(Ꮡvs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void set(this ж<VState> Ꮡvs, Level l, slice<modulePat> filter, bool setFilter) => verbosity_package.set⁔(Ꮡvs, l, filter, setFilter);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Enabled(this ж<VState> Ꮡvs, Level level, nint depth) => verbosity_package.Enabled⁔(Ꮡvs, level, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Level setV(this ref VState vs, uintptr pc) => verbosity_package.setV⁔(ref vs, pc);
}
partial class verbosityᴛlevelSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Level get(this ж<levelSpec> Ꮡl) => verbosity_package.get⁔(Ꮡl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void set(this ж<levelSpec> Ꮡl, Level val) => verbosity_package.set⁔(Ꮡl, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ref levelSpec l) => verbosity_package.String⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Get(this ref levelSpec l) => verbosity_package.Get⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Type(this ref levelSpec l) => verbosity_package.Type⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Set(this ж<levelSpec> Ꮡl, @string value) => verbosity_package.Set⁔(Ꮡl, value);
}
partial class verbosityᴛmodulePat {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool match(this ref modulePat m, @string @file) => verbosity_package.match⁔(ref m, @file);
}
partial class verbosityᴛmoduleSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ж<moduleSpec> Ꮡm) => verbosity_package.String⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Get(this ref moduleSpec m) => verbosity_package.Get⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Type(this ref moduleSpec m) => verbosity_package.Type⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Set(this ж<moduleSpec> Ꮡm, @string value) => verbosity_package.Set⁔(Ꮡm, value);
}
// </MethodForwarders>
