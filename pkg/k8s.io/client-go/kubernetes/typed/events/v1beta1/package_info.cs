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
using rest = go.k8s.io.client_go.rest_package;
using v1beta1 = go.k8s.io.api.events.v1beta1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package;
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
[assembly: GoImplement<EventsV1beta1Client, EventsGetter>(Pointer = true)]
[assembly: GoImplement<EventsV1beta1Client, EventsV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<events, EventInterface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/events/v1beta1/event.go", "event.cs", "ADZ2gg==", "66-66:1;67-67:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/events/v1beta1/event_expansion.go", "event_expansion.cs", "ACRcooKkgowAAhKigqSCjgACEKKCpIKO", "", "", "45=NamespaceIfScoped/1/1/1,Resource/1/1/2,Body/1/1/3,Background/1/1/4,Do/1/1/4,Into/1/1/5;57=NamespaceIfScoped/1/1/1,Resource/1/1/2,Name/1/1/3,Body/1/1/4,Background/1/1/5,Do/1/1/5,Into/1/1/6;69=NamespaceIfScoped/1/1/1,Resource/1/1/2,Name/1/1/3,Body/1/1/4,Background/1/1/5,Do/1/1/5,Into/1/1/6")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/events/v1beta1/events_client.go", "events_client.cs", "ACdOgqyigoKCgpSqooKCgoKUqoKCgpSogqaCgoKClIK8ooKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.events;

using static global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using v1beta1 = global::go.k8s.io.api.events.v1beta1_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/kubernetes/typed/events/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct events {}
    public partial interface EventExpansion {}
    public partial interface EventInterface {}
    public partial interface EventsGetter {}
    public partial interface EventsV1beta1Interface {}
    public partial struct EventsV1beta1Client {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸeventsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸeventsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1beta1_package.EventsV1beta1Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛEventsV1beta1Client;
[GoMethodHost(typeof(v1beta1_package.events)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛevents;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛEventsV1beta1Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static EventInterface Events(this ж<EventsV1beta1Client> Ꮡc, @string @namespace) => v1beta1_package.Events⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<EventsV1beta1Client> Ꮡc) => v1beta1_package.RESTClient⁔(Ꮡc);
}
partial class v1beta1ᴛevents {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1beta1.Event>, error) CreateWithEventNamespace(this ref events e, ж<v1beta1.Event> Ꮡevent) => v1beta1_package.CreateWithEventNamespace⁔(ref e, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1beta1.Event>, error) UpdateWithEventNamespace(this ref events e, ж<v1beta1.Event> Ꮡevent) => v1beta1_package.UpdateWithEventNamespace⁔(ref e, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1beta1.Event>, error) PatchWithEventNamespace(this ref events e, ж<v1beta1.Event> Ꮡevent, slice<byte> data) => v1beta1_package.PatchWithEventNamespace⁔(ref e, Ꮡevent, data);
}
// </MethodForwarders>
