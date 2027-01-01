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
global using protoifaceꓸCheckInitializedInput = go.google.golang.org.protobuf.reflect.protoreflect_package.checkInitializedInputᴛ1;
global using protoifaceꓸEqualInput = go.google.golang.org.protobuf.reflect.protoreflect_package.equalInputᴛ1;
global using protoifaceꓸMarshalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.marshalInputᴛ1;
global using protoifaceꓸMarshalInputFlags = byte;
global using protoifaceꓸMarshalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.marshalOutputᴛ1;
global using protoifaceꓸMergeInput = go.google.golang.org.protobuf.reflect.protoreflect_package.mergeInputᴛ1;
global using protoifaceꓸMergeOutputFlags = byte;
global using protoifaceꓸMethods = go.google.golang.org.protobuf.reflect.protoreflect_package.methodsᴛ1;
global using protoifaceꓸSizeInput = go.google.golang.org.protobuf.reflect.protoreflect_package.sizeInputᴛ1;
global using protoifaceꓸSupportFlags = ulong;
global using protoifaceꓸUnmarshalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1;
global using protoifaceꓸUnmarshalInputFlags = byte;
global using protoifaceꓸUnmarshalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalOutputᴛ1;
global using protoifaceꓸUnmarshalOutputFlags = byte;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.proto_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b526573657428297d", "Reset_type")]
[assembly: GoInlineConstraintLift("ValueOrDefault", 0, "ValueOrDefault_T")]
[assembly: GoTypeAlias("Message", "go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoreflect_package.Map, go.google.golang.org.protobuf.@internal.order_package.EntryRanger>]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoreflect_package.Message, go.google.golang.org.protobuf.@internal.order_package.FieldRanger>]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoregistry_package.Types, go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1_Resolver>(Pointer = true)]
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
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/checkinit.go", "checkinit.cs", "ABAchoKmqIKCppSmgoKCgoKCpoKClIKUgsaClIKCxoKUtJQ=", "45-69:1;58-61:1.1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/decode.go", "decode.cs", "ACF6goKqgoKUgq6CgpSssoKUgpSCgoKChNyCpoaUgqaUgpSUgpSClKaCgqaCgoKUgoSCgpSCqIKCgoKUgqaCgqiCxrS0tIKClIKClIKmlKaygoKUlIKCyLSmsoKUgpSCgpQABRCUuIKCgpSClIKClIKClLSCgoKUlILGtLSCgoKUgpSWgpSCxsaCrJSU")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/decode_gen.go", "decode_gen.cs", "ABMsopSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClKSClIKClIKUpIKUgoKUpIKUgoKUpIKUgoKUpMiClIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKCgpSCgoKUgpSUgpSCgpSCpIKUgoKUgpSCpIKUgoKUgqSClIKClIKClIKkgpSCgpSCgpSCpA==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/encode.go", "encode.cs", "AB+mAYKagqaCpgACEISCpoKClKiEgqaCgpQAAhiCgpQAAhCEgqaCroKssoKChMqCuIKClJSUlIKCgpSUgpSmgoIAAhKigoKIlIKClIKmpoKClIKIlIKSgpSClJKmgpSkpKLIgoKCgoKCgoKmgqaCgoKCgoKmpoKCgoKClIKykoKUkoKUgoKUgpQABBCCgoKmgoKCgoKUgpSC", "255-258:1;313-328:1", "", "97=flags/1/1/3")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/encode_gen.go", "encode_gen.cs", "ABMmABQqgpS0tLS0tLS0tLS0tLS0tIKUtLSCgoKCgpS0goKClLSk")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/equal.go", "equal.cs", "AA5UgoKUhJSCgoKogoKCpoKC")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/extension.go", "extension.cs", "AAsahoKqgoKCpqyCAAJihIKmAAJGgoKWgpS0tLSCgqYAAhCEgqaCgoKClA==", "158-165:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/merge.go", "merge.cs", "AA4yiIKCkpSUqgAAEoKUgoKUgoKqwt6CgoK4goK4gqaSlLS0tLS0poK4hIKkgoK0tOqEkpSCgrS0tLiC", "89-103:1;128-140:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/messageset.go", "messageset.cs", "ABQiopKikrKUoqaCgqSCgpSCkoKUgpS2goKCgoKCgoKUgpSCpoKClJKCgoKCgoKUuIKCgpSCgpSClIKClA==", "18-23:1;37-40:1;68-78:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/proto.go", "proto.cs", "ABFEgqqCgpQ=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/proto_methods.go", "proto_methods.cs", "AA8kgg==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/reset.go", "reset.cs", "ABAggoKClKaCgqiCgqiCgqg=", "36-39:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/size.go", "size.cs", "ABEmggACEISCpqyCgoK4lIa4lKaigpSSkpSSpoKClKSkyKKUgoKClKaClKailJKC4pQ=", "65-68:1;105-109:1", "", "33=flags/1/1/2;40=flags/1/1/2")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/size_gen.go", "size_gen.cs", "AA0cgpSkpKSkpKSkpKSkpKSkpKSkpKQ=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/wrapperopaque.go", "wrapperopaque.cs", "AAgugoKUggAJRqiClKqCgpQ=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/proto/wrappers.go", "wrappers.cs", "AAgQoKagpqCmoKagpqCmoKag")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf;

using static global::go.google.golang.org.protobuf.proto_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

[GoPackage("proto", ImportPath = "google.golang.org/protobuf/proto")]
public static partial class proto_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface Reset_type {}
    internal partial struct mergeOptions {}
    public partial interface ValueOrDefault_T<P> {}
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
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸencodingꓸprotowire() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.encoding.protowire_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸencodingꓸmessageset() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.encoding.messageset_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸerrors() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸgenid() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.genid_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸorder() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.order_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸpragma() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.pragma_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸstrs() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.strs_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoregistry() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoregistry_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸruntimeꓸprotoiface() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.runtime.protoiface_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>

    // A generic declaration under a non-self method-set constraint can take a SHAPE WITNESS: its type
    // parameter stays the Go type itself, and a method call through it goes through a witness struct.
    // Each constraint's witness interface, its generic witness for a type that implements it in C#, and
    // one witness per (pointer, constraint) pair are declared once here, so every use names the same type.

    // <ShapeWitnesses>
    public interface protoreflectꓸProtoMessageΔshape<T> { static abstract global::go.google.golang.org.protobuf.reflect.protoreflect_package.Message ProtoReflect(T self); }
    public readonly partial struct protoreflectꓸProtoMessageΔshapeDyn<T> : protoreflectꓸProtoMessageΔshape<T> { static global::System.Func<T, global::go.google.golang.org.protobuf.reflect.protoreflect_package.Message> ᴛProtoReflect; public static global::go.google.golang.org.protobuf.reflect.protoreflect_package.Message ProtoReflect(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛProtoReflect, typeof(T), "ProtoReflect")(self); }
    public readonly partial struct protoreflectꓸProtoMessageΔshapeOf<T> : protoreflectꓸProtoMessageΔshape<T> where T : global::go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage { public static global::go.google.golang.org.protobuf.reflect.protoreflect_package.Message ProtoReflect(T self) => self.ProtoReflect(); }
    // </ShapeWitnesses>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(proto_package.MarshalOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛMarshalOptions;
[GoMethodHost(typeof(proto_package.UnmarshalOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛUnmarshalOptions;
[GoMethodHost(typeof(proto_package.mergeOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛmergeOptions;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class protoᴛMarshalOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoifaceꓸMarshalInputFlags flags(this MarshalOptions o) => proto_package.flags⁔(o);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<byte>, error) Marshal(this MarshalOptions o, Message m) => proto_package.Marshal⁔(o, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<byte>, error) MarshalAppend(this MarshalOptions o, slice<byte> b, Message m) => proto_package.MarshalAppend⁔(o, b, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (protoifaceꓸMarshalOutput, error) MarshalState(this MarshalOptions o, protoifaceꓸMarshalInput @in) => proto_package.MarshalState⁔(o, @in);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (protoifaceꓸMarshalOutput @out, error err) marshal(this MarshalOptions o, slice<byte> b, protoreflect.Message m) => proto_package.marshal⁔(o, b, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) marshalMessage(this MarshalOptions o, slice<byte> b, protoreflect.Message m) => proto_package.marshalMessage⁔(o, b, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) marshalMessageSlow(this MarshalOptions o, slice<byte> b, protoreflect.Message m) => proto_package.marshalMessageSlow⁔(o, b, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) marshalField(this MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.Value value) => proto_package.marshalField⁔(o, b, fd, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) marshalList(this MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.List list) => proto_package.marshalList⁔(o, b, fd, list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) marshalMap(this MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.Map mapv) => proto_package.marshalMap⁔(o, b, fd, mapv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) marshalSingular(this MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.Value v) => proto_package.marshalSingular⁔(o, b, fd, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*size*/ sizeMessageSet(this MarshalOptions o, protoreflect.Message m) => proto_package.sizeMessageSet⁔(o, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) marshalMessageSet(this MarshalOptions o, slice<byte> b, protoreflect.Message m) => proto_package.marshalMessageSet⁔(o, b, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<byte>, error) marshalMessageSetField(this MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.Value value) => proto_package.marshalMessageSetField⁔(o, b, fd, value);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static nint Size(this MarshalOptions o, Message m) => proto_package.Size⁔(o, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static nint /*size*/ size(this MarshalOptions o, protoreflect.Message m) => proto_package.size⁔(o, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*size*/ sizeMessageSlow(this MarshalOptions o, protoreflect.Message m) => proto_package.sizeMessageSlow⁔(o, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*size*/ sizeField(this MarshalOptions o, protoreflect.FieldDescriptor fd, protoreflect.Value value) => proto_package.sizeField⁔(o, fd, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*size*/ sizeList(this MarshalOptions o, protowire.Number num, protoreflect.FieldDescriptor fd, protoreflect.List list) => proto_package.sizeList⁔(o, num, fd, list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*size*/ sizeMap(this MarshalOptions o, protowire.Number num, protoreflect.FieldDescriptor fd, protoreflect.Map mapv) => proto_package.sizeMap⁔(o, num, fd, mapv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint sizeSingular(this MarshalOptions o, protowire.Number num, protoreflect.Kind kind, protoreflect.Value v) => proto_package.sizeSingular⁔(o, num, kind, v);
}
partial class protoᴛUnmarshalOptions {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Unmarshal(this UnmarshalOptions o, slice<byte> b, Message m) => proto_package.Unmarshal⁔(o, b, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (protoifaceꓸUnmarshalOutput, error) UnmarshalState(this UnmarshalOptions o, protoifaceꓸUnmarshalInput @in) => proto_package.UnmarshalState⁔(o, @in);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (protoifaceꓸUnmarshalOutput @out, error err) unmarshal(this UnmarshalOptions o, slice<byte> b, protoreflect.Message m) => proto_package.unmarshal⁔(o, b, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalMessage(this UnmarshalOptions o, slice<byte> b, protoreflect.Message m) => proto_package.unmarshalMessage⁔(o, b, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalMessageSlow(this UnmarshalOptions o, slice<byte> b, protoreflect.Message m) => proto_package.unmarshalMessageSlow⁔(o, b, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) unmarshalSingular(this UnmarshalOptions o, slice<byte> b, protowire.Type wtyp, protoreflect.Message m, protoreflect.FieldDescriptor fd) => proto_package.unmarshalSingular⁔(o, b, wtyp, m, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) unmarshalMap(this UnmarshalOptions o, slice<byte> b, protowire.Type wtyp, protoreflect.Map mapv, protoreflect.FieldDescriptor fd) => proto_package.unmarshalMap⁔(o, b, wtyp, mapv, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (protoreflect.Value val, nint n, error err) unmarshalScalar(this UnmarshalOptions o, slice<byte> b, protowire.Type wtyp, protoreflect.FieldDescriptor fd) => proto_package.unmarshalScalar⁔(o, b, wtyp, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) unmarshalList(this UnmarshalOptions o, slice<byte> b, protowire.Type wtyp, protoreflect.List list, protoreflect.FieldDescriptor fd) => proto_package.unmarshalList⁔(o, b, wtyp, list, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalMessageSet(this UnmarshalOptions o, slice<byte> b, protoreflect.Message m) => proto_package.unmarshalMessageSet⁔(o, b, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error unmarshalMessageSetField(this UnmarshalOptions o, protoreflect.Message m, protowire.Number num, slice<byte> v) => proto_package.unmarshalMessageSetField⁔(o, m, num, v);
}
partial class protoᴛmergeOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void mergeMessage(this mergeOptions o, protoreflect.Message dst, protoreflect.Message src) => proto_package.mergeMessage⁔(o, dst, src);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void mergeList(this mergeOptions o, protoreflect.List dst, protoreflect.List src, protoreflect.FieldDescriptor fd) => proto_package.mergeList⁔(o, dst, src, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void mergeMap(this mergeOptions o, protoreflect.Map dst, protoreflect.Map src, protoreflect.FieldDescriptor fd) => proto_package.mergeMap⁔(o, dst, src, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value cloneBytes(this mergeOptions o, protoreflect.Value v) => proto_package.cloneBytes⁔(o, v);
}
// </MethodForwarders>
