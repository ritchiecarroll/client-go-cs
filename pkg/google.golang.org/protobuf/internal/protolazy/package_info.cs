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
global using protoifaceꓸUnmarshalInputFlags = byte;
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.@internal.protolazy_package;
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

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("google.golang.org/protobuf")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(XXX_lazyUnmarshalInfo))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/protolazy/bufferreader.go", "bufferreader.cs", "ABQwgqaClLKClIKCgpSCgoKCgrqCqLKClIKCgoKCgqaEgpSCgoKCpoKCgoKmgoKCgqaCgoKCpoKCgoKmgoKCgqaCgoKCpoKCgoKmgoKCgqaUgoKosoKUgoKCgoKCgqaEgpSCgoKCpoKCgoKmgoKCgqaCgoKCppSCgqiigpS0tIKCgsa0tLSoooKCgoKCgpSUtLSCgsa0tIKU2IKmqIKUhIKUpoKUlIKUlIKUlIKUlIKUlIKUlIKUlIKUlIKUlIKUlIKCqKKClIKogqiCqKKCgpSogqiC", "", "", "275=protoFieldNumber/1/2/1,protoFieldNumber/2/2/1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/protolazy/lazy.go", "lazy.cs", "ABtsgqyCqoKogqqCpoKqgoKClJSCgoKEgoKUgoKCgoKCgoKUhIKUgoKCgqaCgoKCpoKCgoKmgoKCgqaUgrqCgqqClpSGgpSClJSClJSClJSClJSClJSClJSClJSClJSClJSClIKCtrSCgoLGtLS4goKUgrqClJSCrKaigoKClJSClKaigoKClJSClIKmoqqihJSCgpKCloKUAAIaiIKigoiCgoKCgpSWlIKm", "259-263:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/protolazy/pointer_unsafe.go", "pointer_unsafe.cs", "AAwYgpSC")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.@internal;

using static go.google.golang.org.protobuf.@internal.protolazy_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("protolazy", ImportPath = "google.golang.org/protobuf/internal/protolazy")]
public static partial class protolazy_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct BufferReader {}
    public partial struct IndexEntry {}
    [GoBoxViews] public partial struct XXX_lazyUnmarshalInfo {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(go.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸencodingꓸprotowire() => builtin.initPackage(typeof(go.google.golang.org.protobuf.encoding.protowire_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸruntimeꓸprotoiface() => builtin.initPackage(typeof(go.google.golang.org.protobuf.runtime.protoiface_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(sync.atomic_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(protolazy_package.BufferReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protolazyᴛBufferReader;
[GoMethodHost(typeof(protolazy_package.XXX_lazyUnmarshalInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protolazyᴛXXX_lazyUnmarshalInfo;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class protolazyᴛBufferReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uint64 x, error err) DecodeVarintSlow(this ref BufferReader b) => protolazy_package.DecodeVarintSlow⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uint64 x, error err) DecodeVarint(this ref BufferReader b) => protolazy_package.DecodeVarint⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uint32 x, error err) DecodeVarint32(this ref BufferReader b) => protolazy_package.DecodeVarint32⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ SkipValue(this ref BufferReader b, uint32 tag) => protolazy_package.SkipValue⁔(ref b, tag);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ SkipGroup(this ref BufferReader b, uint32 tag) => protolazy_package.SkipGroup⁔(ref b, tag);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ SkipVarint(this ref BufferReader b) => protolazy_package.SkipVarint⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Skip(this ref BufferReader b, nint n) => protolazy_package.Skip⁔(ref b, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ SkipFixed64(this ref BufferReader b) => protolazy_package.SkipFixed64⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ SkipFixed32(this ref BufferReader b) => protolazy_package.SkipFixed32⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ SkipBytes(this ref BufferReader b) => protolazy_package.SkipBytes⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Done(this ref BufferReader b) => protolazy_package.Done⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Remaining(this ref BufferReader b) => protolazy_package.Remaining⁔(ref b);
}
partial class protolazyᴛXXX_lazyUnmarshalInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Buffer(this ref XXX_lazyUnmarshalInfo lazy) => protolazy_package.Buffer⁔(ref lazy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetBuffer(this ref XXX_lazyUnmarshalInfo lazy, slice<byte> b) => protolazy_package.SetBuffer⁔(ref lazy, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetUnmarshalFlags(this ref XXX_lazyUnmarshalInfo lazy, protoifaceꓸUnmarshalInputFlags f) => protolazy_package.SetUnmarshalFlags⁔(ref lazy, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoifaceꓸUnmarshalInputFlags UnmarshalFlags(this ref XXX_lazyUnmarshalInfo lazy) => protolazy_package.UnmarshalFlags⁔(ref lazy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AllowedPartial(this ref XXX_lazyUnmarshalInfo lazy) => protolazy_package.AllowedPartial⁔(ref lazy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*size*/ SizeField(this ж<XXX_lazyUnmarshalInfo> Ꮡlazy, uint32 num) => protolazy_package.SizeField⁔(Ꮡlazy, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, bool) AppendField(this ж<XXX_lazyUnmarshalInfo> Ꮡlazy, slice<byte> b, uint32 num) => protolazy_package.AppendField⁔(Ꮡlazy, b, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetIndex(this ж<XXX_lazyUnmarshalInfo> Ꮡlazy, slice<IndexEntry> indexʗp) => protolazy_package.SetIndex⁔(Ꮡlazy, indexʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uint32 start, uint32 end, bool found, bool multipleContiguous, slice<IndexEntry> multipleEntries) FindFieldInProto(this ж<XXX_lazyUnmarshalInfo> Ꮡlazy, uint32 fieldNum) => protolazy_package.FindFieldInProto⁔(Ꮡlazy, fieldNum);
}
// </MethodForwarders>
