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
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.cache.testing.framework_package;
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
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(FakeControllerSource))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/testing/fake_controller_source.go", "fake_controller_source.cs", "ACVGgtyC/oIAHUaigoKCgoKYgqqCqoKsgqyCrIKmgqqigpSCgqaCgoKCpLS2gpSUgoKKlKiigpSCpoKClIKClIKClIKoooKCgoKUgoKUgoKUgqiigoKCgpSCgpSCgpSCqqKCgoKClISCqIKClIKClIKmgoyUgoKUrKKC", "", "", "39=NewBroadcaster/1/1/2;46=NewBroadcaster/1/1/3;55=NewBroadcaster/1/1/3")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools.cache.testing;

using static global::go.k8s.io.client_go.tools.cache.testing.framework_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;

[GoPackage("framework", ImportPath = "k8s.io/client-go/tools/cache/testing")]
public static partial class framework_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct FakeControllerSource {}
    [GoBoxViews] public partial struct FakePVCControllerSource {}
    [GoBoxViews] public partial struct FakePVControllerSource {}
    public partial struct nnu {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(framework_package.FakeControllerSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class frameworkᴛFakeControllerSource;
[GoMethodHost(typeof(framework_package.FakePVCControllerSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class frameworkᴛFakePVCControllerSource;
[GoMethodHost(typeof(framework_package.FakePVControllerSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class frameworkᴛFakePVControllerSource;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class frameworkᴛFakeControllerSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResetWatch(this ж<FakeControllerSource> Ꮡf) => framework_package.ResetWatch⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add(this ж<FakeControllerSource> Ꮡf, runtime.Object obj) => framework_package.Add⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Modify(this ж<FakeControllerSource> Ꮡf, runtime.Object obj) => framework_package.Modify⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this ж<FakeControllerSource> Ꮡf, runtime.Object lastValue) => framework_package.Delete⁔(Ꮡf, lastValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddDropWatch(this ж<FakeControllerSource> Ꮡf, runtime.Object obj) => framework_package.AddDropWatch⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ModifyDropWatch(this ж<FakeControllerSource> Ꮡf, runtime.Object obj) => framework_package.ModifyDropWatch⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeleteDropWatch(this ж<FakeControllerSource> Ꮡf, runtime.Object lastValue) => framework_package.DeleteDropWatch⁔(Ꮡf, lastValue);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static nnu key(this ref FakeControllerSource f, metav1.Object accessor) => framework_package.key⁔(ref f, accessor);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Change(this ж<FakeControllerSource> Ꮡf, watch.Event e, float64 watchProbability) => framework_package.Change⁔(Ꮡf, e, watchProbability);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<runtime.Object>, error) getListItemsLocked(this ref FakeControllerSource f) => framework_package.getListItemsLocked⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, error) List(this ж<FakeControllerSource> Ꮡf, metav1.ListOptions options) => framework_package.List⁔(Ꮡf, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (watch.Interface, error) Watch(this ж<FakeControllerSource> Ꮡf, metav1.ListOptions options) => framework_package.Watch⁔(Ꮡf, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Shutdown(this ж<FakeControllerSource> Ꮡf) => framework_package.Shutdown⁔(Ꮡf);
}
partial class frameworkᴛFakePVCControllerSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, error) List(this ж<FakePVCControllerSource> Ꮡf, metav1.ListOptions options) => framework_package.List⁔(Ꮡf, options);
}
partial class frameworkᴛFakePVControllerSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, error) List(this ж<FakePVControllerSource> Ꮡf, metav1.ListOptions options) => framework_package.List⁔(Ꮡf, options);
}
// </MethodForwarders>
