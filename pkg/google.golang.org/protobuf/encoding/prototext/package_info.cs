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
global using orderꓸVisitEntry = System.Func<go.google.golang.org.protobuf.reflect.protoreflect_package.MapKey, go.google.golang.org.protobuf.reflect.protoreflect_package.Value, bool>;
global using orderꓸVisitField = System.Func<go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor, go.google.golang.org.protobuf.reflect.protoreflect_package.Value, bool>;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using text = go.google.golang.org.protobuf.@internal.encoding.text_package;
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.encoding.prototext_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f72656769737472792e457874656e73696f6e547970655265736f6c7665723b20676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f72656769737472792e4d657373616765547970655265736f6c7665727d", "MarshalOptions_Resolver")]
[assembly: GoDynamicTypeLift("696e746572666163657b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f72656769737472792e4d657373616765547970655265736f6c7665723b20676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f72656769737472792e457874656e73696f6e547970655265736f6c7665727d", "UnmarshalOptions_Resolver")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<MarshalOptions_Resolver, go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1_Resolver>]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoreflect_package.Map, go.google.golang.org.protobuf.@internal.order_package.EntryRanger>]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoreflect_package.Message, go.google.golang.org.protobuf.@internal.order_package.FieldRanger>]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoregistry_package.Types, MarshalOptions_Resolver>(Pointer = true)]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoregistry_package.Types, UnmarshalOptions_Resolver>(Pointer = true)]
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
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/encoding/prototext/decode.go", "decode.cs", "AB42ggAQRIKClKyClIKmgoKUgpQABxKigoKogqiigoKmloKCpoKCpoKmgoKCpoK4goKUhIKClNiClKSClKiCgoKClJSCuMaCgoKkgoLYgoKCxILIgoKClMgAABDGlIKCtoKCyIKCyIKCuIKCgsSmgoLGgpTYqoKCgpSCtLSClKqCgoKmgqaClICC2ICC2ICC2ICC2ICC2ICC2ICC2ICCgqTYgILYgISCtoCC2LbKgoKCppSUgoKCgqaUgqSCkpS06oKSlILYlIKCgoKmlIKkgoKUtOqCgpSC2KqCgqyClJKCkpTGktiCgpSUpoKCgpSUpILG6syCgoKChIKClJSCgrSCyLSmpIKkgqSSgpS2goK2gqSCgsiCpPiClIKYtMaCqoKCgoKClIKCgqaCuIKGgoKUgoKClIKUppaCtqSCpIKkgoKUgoKCtLaCpIKkgoKUgoK0graCAAkKgqSCpIKCkoKUtoIACgqCgpSClKaCgoKYgoKWuIKUrIKCgpaUpoKCgpSUpIIACxKqgoKCgpSUpII=", "464-470:1;472-474:2", "", "815=Interface/1/1/3,Marshal/1/1/3")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/encoding/prototext/encode.go", "encode.cs", "ACBCgq6CABNkgoKUgoKCgq6CqoKsgpSClIKmgoKqgqaCkoKUgoKUgpQABxKCgoKmgoK4goK8gpKSlJSCqIK2qIKUtLSCzIKClMaCgpS6yMjIxsaCgqbItrSogoKCgpKmqIKCkoKCpIKigqaCkoKUlKqCgoKCgoKklIKCtIKCxIKCxIKCtIKCgoK0tryEgoKCgoKUloKCyIKqloKSgoKU", "183-188:1;282-299:1", "", "341=Bytes/1/1/3,Unmarshal/1/1/3")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.encoding;

using static global::go.google.golang.org.protobuf.encoding.prototext_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using text = global::go.google.golang.org.protobuf.@internal.encoding.text_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("prototext", ImportPath = "google.golang.org/protobuf/encoding/prototext")]
public static partial class prototext_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct decoder {}
    internal partial struct encoder {}
    public partial interface MarshalOptions_Resolver {}
    public partial interface UnmarshalOptions_Resolver {}
    public partial struct MarshalOptions {}
    public partial struct UnmarshalOptions {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸencodingꓸprotowire() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.encoding.protowire_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸencodingꓸmessageset() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.encoding.messageset_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸencodingꓸtext() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.encoding.text_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸerrors() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸgenid() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.genid_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸorder() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.order_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸpragma() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.pragma_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸset() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.set_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸstrs() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.strs_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸproto() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoregistry() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoregistry_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(prototext_package.MarshalOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class prototextᴛMarshalOptions;
[GoMethodHost(typeof(prototext_package.UnmarshalOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class prototextᴛUnmarshalOptions;
[GoMethodHost(typeof(prototext_package.decoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class prototextᴛdecoder;
[GoMethodHost(typeof(prototext_package.encoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class prototextᴛencoder;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class prototextᴛMarshalOptions {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Format(this MarshalOptions o, protoreflect.ProtoMessage m) => prototext_package.Format⁔(o, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<byte>, error) Marshal(this MarshalOptions o, protoreflect.ProtoMessage m) => prototext_package.Marshal⁔(o, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<byte>, error) MarshalAppend(this MarshalOptions o, slice<byte> b, protoreflect.ProtoMessage m) => prototext_package.MarshalAppend⁔(o, b, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<byte>, error) marshal(this MarshalOptions o, slice<byte> b, protoreflect.ProtoMessage m) => prototext_package.marshal⁔(o, b, m);
}
partial class prototextᴛUnmarshalOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this UnmarshalOptions o, slice<byte> b, protoreflect.ProtoMessage m) => prototext_package.Unmarshal⁔(o, b, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error unmarshal(this UnmarshalOptions o, slice<byte> b, protoreflect.ProtoMessage m) => prototext_package.unmarshal⁔(o, b, m);
}
partial class prototextᴛdecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error newError(this decoder d, nint pos, @string f, params ꓸꓸꓸany xʗp) => prototext_package.newError⁔(d, pos, f, xʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unexpectedTokenError(this decoder d, text.Token tok) => prototext_package.unexpectedTokenError⁔(d, tok);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error syntaxError(this decoder d, nint pos, @string f, params ꓸꓸꓸany xʗp) => prototext_package.syntaxError⁔(d, pos, f, xʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalMessage(this decoder d, protoreflect.Message m, bool checkDelims) => prototext_package.unmarshalMessage⁔(d, m, checkDelims);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalSingular(this decoder d, protoreflect.FieldDescriptor fd, protoreflect.Message m) => prototext_package.unmarshalSingular⁔(d, fd, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (protoreflect.Value, error) unmarshalScalar(this decoder d, protoreflect.FieldDescriptor fd) => prototext_package.unmarshalScalar⁔(d, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalList(this decoder d, protoreflect.FieldDescriptor fd, protoreflect.List list) => prototext_package.unmarshalList⁔(d, fd, list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalMap(this decoder d, protoreflect.FieldDescriptor fd, protoreflect.Map mmap) => prototext_package.unmarshalMap⁔(d, fd, mmap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalMapEntry(this decoder d, protoreflect.FieldDescriptor fd, protoreflect.Map mmap, Func<(protoreflect.Value, error)> unmarshalMapValue) => prototext_package.unmarshalMapEntry⁔(d, fd, mmap, unmarshalMapValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalAny(this decoder d, protoreflect.Message m, bool checkDelims) => prototext_package.unmarshalAny⁔(d, m, checkDelims);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<byte>, error) unmarshalExpandedAny(this decoder d, @string typeURL, nint pos) => prototext_package.unmarshalExpandedAny⁔(d, typeURL, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error skipValue(this decoder d) => prototext_package.skipValue⁔(d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error skipMessageValue(this decoder d) => prototext_package.skipMessageValue⁔(d);
}
partial class prototextᴛencoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error marshalMessage(this encoder e, protoreflect.Message m, bool inclDelims) => prototext_package.marshalMessage⁔(e, m, inclDelims);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error marshalField(this encoder e, @string name, protoreflect.Value val, protoreflect.FieldDescriptor fd) => prototext_package.marshalField⁔(e, name, val, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error marshalSingular(this encoder e, protoreflect.Value val, protoreflect.FieldDescriptor fd) => prototext_package.marshalSingular⁔(e, val, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error marshalList(this encoder e, @string name, protoreflect.List list, protoreflect.FieldDescriptor fd) => prototext_package.marshalList⁔(e, name, list, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error marshalMap(this encoder e, @string name, protoreflect.Map mmap, protoreflect.FieldDescriptor fd) => prototext_package.marshalMap⁔(e, name, mmap, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void marshalUnknown(this encoder e, slice<byte> b) => prototext_package.marshalUnknown⁔(e, b);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool marshalAny(this encoder e, protoreflect.Message any) => prototext_package.marshalAny⁔(e, any);
}
// </MethodForwarders>
