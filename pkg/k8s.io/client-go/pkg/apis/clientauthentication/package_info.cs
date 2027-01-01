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
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.pkg.apis.clientauthentication_package;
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
[assembly: GoImplement<ExecCredential, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Cluster))]
[assembly: GoFieldAccess(typeof(ExecCredential))]
[assembly: GoFieldAccess(typeof(ExecCredentialSpec))]
[assembly: GoFieldAccess(typeof(ExecCredentialStatus))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/pkg/apis/clientauthentication/register.go", "register.cs", "ABs4poKogsiilqKW")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/pkg/apis/clientauthentication/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABk6soKCgoKUgpSogoKUgoKosoKCgoKCgpSogoKUgoKogoKUqLKCgoKClKiCgpSCgqiygoKClKiCgpSCgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.pkg.apis;

using static global::go.k8s.io.client_go.pkg.apis.clientauthentication_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("clientauthentication", ImportPath = "k8s.io/client-go/pkg/apis/clientauthentication")]
public static partial class clientauthentication_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct Cluster {}
    [GoBoxViews] public partial struct ExecCredential {}
    [GoBoxViews] public partial struct ExecCredentialSpec {}
    [GoBoxViews] public partial struct ExecCredentialStatus {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(clientauthentication_package.Cluster)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientauthenticationᴛCluster;
[GoMethodHost(typeof(clientauthentication_package.ExecCredential)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientauthenticationᴛExecCredential;
[GoMethodHost(typeof(clientauthentication_package.ExecCredentialSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientauthenticationᴛExecCredentialSpec;
[GoMethodHost(typeof(clientauthentication_package.ExecCredentialStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientauthenticationᴛExecCredentialStatus;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class clientauthenticationᴛCluster {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void DeepCopyInto(this ж<Cluster> Ꮡin, ж<Cluster> Ꮡout) => clientauthentication_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Cluster> DeepCopy(this ж<Cluster> Ꮡin) => clientauthentication_package.DeepCopy⁔(Ꮡin);
}
partial class clientauthenticationᴛExecCredential {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExecCredential> Ꮡin, ж<ExecCredential> Ꮡout) => clientauthentication_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExecCredential> DeepCopy(this ж<ExecCredential> Ꮡin) => clientauthentication_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExecCredential> Ꮡin) => clientauthentication_package.DeepCopyObject⁔(Ꮡin);
}
partial class clientauthenticationᴛExecCredentialSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExecCredentialSpec> Ꮡin, ж<ExecCredentialSpec> Ꮡout) => clientauthentication_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExecCredentialSpec> DeepCopy(this ж<ExecCredentialSpec> Ꮡin) => clientauthentication_package.DeepCopy⁔(Ꮡin);
}
partial class clientauthenticationᴛExecCredentialStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExecCredentialStatus> Ꮡin, ж<ExecCredentialStatus> Ꮡout) => clientauthentication_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExecCredentialStatus> DeepCopy(this ж<ExecCredentialStatus> Ꮡin) => clientauthentication_package.DeepCopy⁔(Ꮡin);
}
// </MethodForwarders>
