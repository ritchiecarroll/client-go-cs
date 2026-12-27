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
using http = go.net.http_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.util.testing_package;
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
[assembly: GoImplement<os_package.File, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<testMux, go.k8s.io.kube_openapi.pkg.common_package.PathHandlerByGroupVersion>(Pointer = true)]
[assembly: GoImplement<testMux, go.net.http_package.Handler>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(testMux))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/testing/fake_handler.go", "fake_handler.cs", "ADF2ooKCgpSygpSCgoKCpoKCpoKCgpSCgpSCgpSUooKCgoKClIKosoKCgpSUgoKUgoKUgpSClIKUgoKm")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/testing/fake_openapi_handler.go", "fake_openapi_handler.cs", "AC1egqaUgoKCpoKUkoKCppKCgqaCgpSUkoKmgqaCgoKCpoKmAA0oooKUgpSClKKClIKUgpSygpSCpoKUpoKCpoKCgriC", "62-78:1;80-87:2", "", "", "69:21")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/testing/remove_file.go", "remove_file.cs", "ABkyooaCgpSAgqSAgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/testing/tmpdir.go", "tmpdir.cs", "ABY2goKClKqCgoKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.util;

using static global::go.k8s.io.client_go.util.testing_package;
using http = global::go.net.http_package;

[GoPackage("testing", ImportPath = "k8s.io/client-go/util/testing")]
public static partial class testing_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct testMux {}
    public partial interface LogInterface {}
    public partial interface TestInterface {}
    public partial struct FakeHandler {}
    public partial struct FakeOpenAPIServer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸfs() => builtin.initPackage(typeof(global::go.io.fs_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸhandler3() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.handler3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸspec3() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.spec3_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttpꓸhttptest() => builtin.initPackage(typeof(net.http.httptest_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtesting() => builtin.initPackage(typeof(global::go.testing_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(testing_package.FakeHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛFakeHandler;
[GoMethodHost(typeof(testing_package.testMux)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛtestMux;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class testingᴛFakeHandler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetResponseBody(this ж<FakeHandler> Ꮡf, @string responseBody) => testing_package.SetResponseBody⁔(Ꮡf, responseBody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ServeHTTP(this ж<FakeHandler> Ꮡf, http.ResponseWriter response, ж<http.Request> Ꮡrequest) => testing_package.ServeHTTP⁔(Ꮡf, response, Ꮡrequest);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ValidateRequestCount(this ж<FakeHandler> Ꮡf, TestInterface t, nint count) => testing_package.ValidateRequestCount⁔(Ꮡf, t, count);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ValidateRequest(this ж<FakeHandler> Ꮡf, TestInterface t, @string expectedPath, @string expectedMethod, ж<@string> Ꮡbody) => testing_package.ValidateRequest⁔(Ꮡf, t, expectedPath, expectedMethod, Ꮡbody);
}
partial class testingᴛtestMux {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Handle(this ж<testMux> Ꮡt, @string path, http.Handler handler) => testing_package.Handle⁔(Ꮡt, path, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void HandlePrefix(this ж<testMux> Ꮡt, @string path, http.Handler handler) => testing_package.HandlePrefix⁔(Ꮡt, path, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ServeHTTP(this ж<testMux> Ꮡt, http.ResponseWriter w, ж<http.Request> Ꮡreq) => testing_package.ServeHTTP⁔(Ꮡt, w, Ꮡreq);
}
// </MethodForwarders>
