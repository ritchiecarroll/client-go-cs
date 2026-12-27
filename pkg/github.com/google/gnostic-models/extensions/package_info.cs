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
global using protoimplꓸDescBuilder = go.google.golang.org.protobuf.@internal.filedesc_package.Builder;
global using protoimplꓸMessageState = go.google.golang.org.protobuf.@internal.impl_package.MessageState;
global using protoimplꓸPointer = go.google.golang.org.protobuf.@internal.impl_package.Pointer;
global using protoimplꓸSizeCache = int;
global using protoimplꓸTypeBuilder = go.google.golang.org.protobuf.@internal.filetype_package.Builder;
global using protoimplꓸUnknownFields = go.slice<byte>;
using anypb = go.google.golang.org.protobuf.types.known.anypb_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.google.gnostic_models.extensions.gnostic_extension_v1_package;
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
[assembly: GoImplement<ExtensionHandlerRequest, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<ExtensionHandlerResponse, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<Wrapper, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.extensions.gnostic_extension_v1_package.Version, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<go.google.golang.org.protobuf.@internal.impl_package.messageState, go.google.golang.org.protobuf.reflect.protoreflect_package.Message>(Pointer = true)]
[assembly: GoImplement<os_package.File, io_package.Reader>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ExtensionHandlerRequest))]
[assembly: GoFieldAccess(typeof(ExtensionHandlerResponse))]
[assembly: GoFieldAccess(typeof(Wrapper))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/extensions/extension.pb.go", "extension.pb.cs", "ACpoooKCgqaCppSCgoKCgpSUqIKmooKUpqKClKaigpSmooKUAAoeooKCgqaCppSCgoKCgpSUqIKmooKUpqKClAALMqKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUAAsgooKCgqaCppSCgoKCgpSUqIKmooKUpqKClKaigpTKAC1cloKClKaS7gAKFrKCgpQADByCgoI=", "355-357:1")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/extensions/extensions.go", "extensions.cs", "AB86hIKCgpSCgpSCgoKCloS4gpKCgoKCtoI=")]
// </GoSourcePositionMaps>

namespace go.github.com.google.gnostic_models.extensions;

using static global::go.github.com.google.gnostic_models.extensions.gnostic_extension_v1_package;
using anypb = global::go.google.golang.org.protobuf.types.known.anypb_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;

[GoPackage("gnostic_extension_v1", ImportPath = "github.com/google/gnostic-models/extensions")]
public static partial class gnostic_extension_v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("x")] internal partial struct file_extensions_extension_proto_init_x {}
    public partial struct ExtensionHandlerRequest {}
    public partial struct ExtensionHandlerResponse {}
    public partial struct Version {}
    public partial struct Wrapper {}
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
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸproto() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸruntimeꓸprotoimpl() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.runtime.protoimpl_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸtypesꓸknownꓸanypb() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.types.known.anypb_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸioutil() => builtin.initPackage(typeof(io.ioutil_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(gnostic_extension_v1_package.ExtensionHandlerRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gnostic_extension_v1ᴛExtensionHandlerRequest;
[GoMethodHost(typeof(gnostic_extension_v1_package.ExtensionHandlerResponse)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gnostic_extension_v1ᴛExtensionHandlerResponse;
[GoMethodHost(typeof(gnostic_extension_v1_package.Version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gnostic_extension_v1ᴛVersion;
[GoMethodHost(typeof(gnostic_extension_v1_package.Wrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gnostic_extension_v1ᴛWrapper;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class gnostic_extension_v1ᴛExtensionHandlerRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<ExtensionHandlerRequest> Ꮡx) => gnostic_extension_v1_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExtensionHandlerRequest> Ꮡx) => gnostic_extension_v1_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref ExtensionHandlerRequest _) => gnostic_extension_v1_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<ExtensionHandlerRequest> Ꮡx) => gnostic_extension_v1_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref ExtensionHandlerRequest _) => gnostic_extension_v1_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Wrapper> GetWrapper(this ж<ExtensionHandlerRequest> Ꮡx) => gnostic_extension_v1_package.GetWrapper⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Version> GetCompilerVersion(this ж<ExtensionHandlerRequest> Ꮡx) => gnostic_extension_v1_package.GetCompilerVersion⁔(Ꮡx);
}
partial class gnostic_extension_v1ᴛExtensionHandlerResponse {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<ExtensionHandlerResponse> Ꮡx) => gnostic_extension_v1_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExtensionHandlerResponse> Ꮡx) => gnostic_extension_v1_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref ExtensionHandlerResponse _) => gnostic_extension_v1_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<ExtensionHandlerResponse> Ꮡx) => gnostic_extension_v1_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref ExtensionHandlerResponse _) => gnostic_extension_v1_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetHandled(this ж<ExtensionHandlerResponse> Ꮡx) => gnostic_extension_v1_package.GetHandled⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetErrors(this ж<ExtensionHandlerResponse> Ꮡx) => gnostic_extension_v1_package.GetErrors⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<anypb.Any> GetValue(this ж<ExtensionHandlerResponse> Ꮡx) => gnostic_extension_v1_package.GetValue⁔(Ꮡx);
}
partial class gnostic_extension_v1ᴛVersion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<Version> Ꮡx) => gnostic_extension_v1_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Version> Ꮡx) => gnostic_extension_v1_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref Version _) => gnostic_extension_v1_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<Version> Ꮡx) => gnostic_extension_v1_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref Version _) => gnostic_extension_v1_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetMajor(this ж<Version> Ꮡx) => gnostic_extension_v1_package.GetMajor⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetMinor(this ж<Version> Ꮡx) => gnostic_extension_v1_package.GetMinor⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetPatch(this ж<Version> Ꮡx) => gnostic_extension_v1_package.GetPatch⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSuffix(this ж<Version> Ꮡx) => gnostic_extension_v1_package.GetSuffix⁔(Ꮡx);
}
partial class gnostic_extension_v1ᴛWrapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<Wrapper> Ꮡx) => gnostic_extension_v1_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Wrapper> Ꮡx) => gnostic_extension_v1_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref Wrapper _) => gnostic_extension_v1_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<Wrapper> Ꮡx) => gnostic_extension_v1_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref Wrapper _) => gnostic_extension_v1_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetVersion(this ж<Wrapper> Ꮡx) => gnostic_extension_v1_package.GetVersion⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetExtensionName(this ж<Wrapper> Ꮡx) => gnostic_extension_v1_package.GetExtensionName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetYaml(this ж<Wrapper> Ꮡx) => gnostic_extension_v1_package.GetYaml⁔(Ꮡx);
}
// </MethodForwarders>
