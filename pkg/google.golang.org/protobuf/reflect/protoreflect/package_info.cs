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
using static go.google.golang.org.protobuf.reflect.protoreflect_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b46696e64457874656e73696f6e42794e616d65286669656c6420676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e46756c6c4e616d65292028676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e457874656e73696f6e547970652c206572726f72293b2046696e64457874656e73696f6e42794e756d626572286d65737361676520676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e46756c6c4e616d652c206669656c6420676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4669656c644e756d626572292028676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e457874656e73696f6e547970652c206572726f72297d", "unmarshalInputᴛ1_Resolver")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b20427566205b5d627974657d", "marshalOutputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b20457175616c20626f6f6c7d", "equalOutputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b20466c61677320676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e737570706f7274466c6167733b2053697a652066756e6328676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e73697a65496e7075742920676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e73697a654f75747075743b204d61727368616c2066756e6328676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e6d61727368616c496e707574292028676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e6d61727368616c4f75747075742c206572726f72293b20556e6d61727368616c2066756e6328676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e756e6d61727368616c496e707574292028676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e756e6d61727368616c4f75747075742c206572726f72293b204d657267652066756e6328676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e6d65726765496e7075742920676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e6d657267654f75747075743b20436865636b496e697469616c697a65642066756e6328676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e636865636b496e697469616c697a6564496e707574292028676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e636865636b496e697469616c697a65644f75747075742c206572726f72293b20457175616c2066756e6328676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e657175616c496e7075742920676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e657175616c4f75747075747d", "methodsᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b20466c6167732075696e74387d", "unmarshalOutputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b204d65737361676520676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167653b20427566205b5d627974653b20466c6167732075696e74383b205265736f6c76657220696e746572666163657b46696e64457874656e73696f6e42794e616d65286669656c6420676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e46756c6c4e616d65292028676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e457874656e73696f6e547970652c206572726f72293b2046696e64457874656e73696f6e42794e756d626572286d65737361676520676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e46756c6c4e616d652c206669656c6420676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4669656c644e756d626572292028676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e457874656e73696f6e547970652c206572726f72297d3b20446570746820696e747d", "unmarshalInputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b204d65737361676520676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167653b20427566205b5d627974653b20466c6167732075696e74387d", "marshalInputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b204d65737361676520676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167653b20466c6167732075696e74387d", "sizeInputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b204d65737361676520676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167657d", "checkInitializedInputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b204d6573736167654120676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167653b204d6573736167654220676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167657d", "equalInputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b2053697a6520696e747d", "sizeOutputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c733b20536f7572636520676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167653b2044657374696e6174696f6e20676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167657d", "mergeInputᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f707261676d612e4e6f556e6b657965644c69746572616c737d", "checkInitializedOutputᴛ1")]
[assembly: GoTypeAlias("ExtensionDescriptor", "go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor")]
[assembly: GoTypeAlias("FieldNumber", "go.google.golang.org.protobuf.encoding.protowire_package.Number")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<FileImport, FileDescriptor>(Promoted = true)]
[assembly: GoImplement<FileImport, FileDescriptor>]
// </InterfaceImplementations>

// <ImplicitConversions>
[assembly: GoImplicitConv<MapKey, Value>]
[assembly: GoImplicitConv<Value, MapKey>]
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ifaceHeader))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/reflect/protoreflect/proto.go", "proto.cs", "AB7EAoKUpMqClKSkpMqClKSkAAwigpSkyoKUpKSkyoKUpKSkABtAgp6kyoKUpKSkpKSkpKSkpKSkpKSkpKSkyoKUpKSkpKSkpKSkpKSkpKSkpKSkACBoggAMMoKCgpSCgpSCgoKUlKaigpSCgpSUgpSCqoKClKqCgpSsgoKU")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/reflect/protoreflect/source.go", "source.cs", "AB+OAYKClIKCpgACGKKCgoKUyqKClIKCgoKUpqKCgpSCgoKCgpQ=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/reflect/protoreflect/source_gen.go", "source_gen.cs", "AAgSooKUlLS0tLS0tLS0tLS0tLS0pqKClJS0tLS0tLS0tLS0tKaigpSUtLS0tLS0pqKClJS0tLSmooKUlLS0tLS0tLS0tLS0pqKClJS0tLS0tLS0tLS0tLS0tLS0tLS0tLSmooKUlLSmooKUlLS0tKaigpSUtLSmooKUlLS0tLS0tLSmooKUlLS0pqKClJS0tLSmooKUlLS0tLS0pqKClJS0tKaigpSUtLS0tLS0pqKClJS0tLSmooKUlLS0tLS0tLS0tLS0tLS0pqKClJS0tLS0tLS0tKaigpSUtLS0tLS0tKaigpSUtLS0tLSmooKUlLS0tLSmooKUlLS0pqKClJS0tLS0tKaigpSUtLS0tKaigpSUtLSmooKUlLS0tLSmooKUlLS0pqKClJS0tLS0tA==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/reflect/protoreflect/value.go", "value.cs", "ACbMAoKCgoKUlA==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/reflect/protoreflect/value_equal.go", "value_equal.cs", "AA9SgqaCgpSkpKSkpKSkpKSCpIKkgrT8goKUqIKCpoKCgoKCgpSClIKCgpSCpqiCgpSCgqaogoKUgoKCgpSqgoKUgqaCgoKCgpSCgoKU", "97-102:1;107-110:2;137-141:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/reflect/protoreflect/value_union.go", "value_union.cs", "AA2wAYKUpKSkpKSkpKSkpNSkxMqCgpS6gqiCqIKogqiCuIK4gqiCqIKogqiCqIKogqyClKSkpKSkpKSkpKSkyIKUpKSkpKSkpKSkpKSkpKS06oKogpSk2oKUpNqClKTagpSk3IKUpMqClKTagpSk2oKktMqCpLTKgqS0yoKUpAAHOoKogqiCqIKogqqCqII=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/reflect/protoreflect/value_unsafe.go", "value_unsafe.cs", "ABIsgoKCgoKCgoKCgpqiAAk0gpSClKKCpoKUgpSigg==")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.reflect;

using static go.google.golang.org.protobuf.reflect.protoreflect_package;

[GoPackage("protoreflect", ImportPath = "google.golang.org/protobuf/reflect/protoreflect")]
public static partial class protoreflect_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("doNotImplement", Stored = typeof(go.google.golang.org.protobuf.@internal.pragma_package.DoNotImplement))] internal partial interface doNotImplementᴅ {}
    internal partial struct ifaceHeader {}
    public partial interface Descriptor {}
    public partial interface Enum {}
    public partial interface EnumDescriptor {}
    public partial interface EnumDescriptors {}
    public partial interface EnumRanges {}
    public partial interface EnumType {}
    public partial interface EnumValueDescriptor {}
    public partial interface EnumValueDescriptors {}
    public partial interface ExtensionDescriptors {}
    public partial interface ExtensionType {}
    public partial interface ExtensionTypeDescriptor {}
    public partial interface FieldDescriptor {}
    public partial interface FieldDescriptors {}
    public partial interface FieldNumbers {}
    public partial interface FieldRanges {}
    public partial interface FileDescriptor {}
    public partial interface FileImports {}
    public partial interface List {}
    public partial interface Map {}
    public partial interface Message {}
    public partial interface MessageDescriptor {}
    public partial interface MessageDescriptors {}
    public partial interface MessageFieldTypes {}
    public partial interface MessageType {}
    public partial interface MethodDescriptor {}
    public partial interface MethodDescriptors {}
    public partial interface Names {}
    public partial interface OneofDescriptor {}
    public partial interface OneofDescriptors {}
    public partial interface ProtoMessage {}
    public partial interface ServiceDescriptor {}
    public partial interface ServiceDescriptors {}
    public partial interface SourceLocations {}
    public partial interface isEnumDescriptor {}
    public partial interface isEnumValueDescriptor {}
    public partial interface isFieldDescriptor {}
    public partial interface isFileDescriptor {}
    public partial interface isMessageDescriptor {}
    public partial interface isMethodDescriptor {}
    public partial interface isOneofDescriptor {}
    public partial interface isServiceDescriptor {}
    public partial interface unmarshalInputᴛ1_Resolver {}
    public partial struct Cardinality {}
    public partial struct EnumNumber {}
    public partial struct FileImport {}
    public partial struct FullName {}
    public partial struct Kind {}
    public partial struct MapKey {}
    public partial struct Name {}
    public partial struct RawFields {}
    public partial struct SourceLocation {}
    public partial struct SourcePath {}
    public partial struct Syntax {}
    public partial struct Value {}
    public partial struct cardinality {}
    public partial struct checkInitializedInputᴛ1 {}
    public partial struct checkInitializedOutputᴛ1 {}
    public partial struct equalInputᴛ1 {}
    public partial struct equalOutputᴛ1 {}
    public partial struct kind {}
    public partial struct marshalInputᴛ1 {}
    public partial struct marshalOutputᴛ1 {}
    public partial struct mergeInputᴛ1 {}
    public partial struct methodsᴛ1 {}
    public partial struct sizeInputᴛ1 {}
    public partial struct sizeOutputᴛ1 {}
    public partial struct syntax {}
    public partial struct unmarshalInputᴛ1 {}
    public partial struct unmarshalOutputᴛ1 {}
    public partial struct value {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸencodingꓸprotowire() => builtin.initPackage(typeof(go.google.golang.org.protobuf.encoding.protowire_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸpragma() => builtin.initPackage(typeof(go.google.golang.org.protobuf.@internal.pragma_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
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
[GoMethodHost(typeof(protoreflect_package.Cardinality)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛCardinality;
[GoMethodHost(typeof(protoreflect_package.FullName)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛFullName;
[GoMethodHost(typeof(protoreflect_package.Kind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛKind;
[GoMethodHost(typeof(protoreflect_package.MapKey)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛMapKey;
[GoMethodHost(typeof(protoreflect_package.Name)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛName;
[GoMethodHost(typeof(protoreflect_package.RawFields)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛRawFields;
[GoMethodHost(typeof(protoreflect_package.SourcePath)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛSourcePath;
[GoMethodHost(typeof(protoreflect_package.Syntax)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛSyntax;
[GoMethodHost(typeof(protoreflect_package.Value)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoreflectᴛValue;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class protoreflectᴛCardinality {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this Cardinality c) => protoreflect_package.IsValid⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Cardinality c) => protoreflect_package.String⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GoString(this Cardinality c) => protoreflect_package.GoString⁔(c);
}
partial class protoreflectᴛFullName {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this FullName s) => protoreflect_package.IsValid⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Name Name(this FullName n) => protoreflect_package.Name⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FullName Parent(this FullName n) => protoreflect_package.Parent⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FullName Append(this FullName n, Name s) => protoreflect_package.Append⁔(n, s);
}
partial class protoreflectᴛKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this Kind k) => protoreflect_package.IsValid⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Kind k) => protoreflect_package.String⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GoString(this Kind k) => protoreflect_package.GoString⁔(k);
}
partial class protoreflectᴛMapKey {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this MapKey k) => protoreflect_package.IsValid⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Interface(this MapKey k) => protoreflect_package.Interface⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Bool(this MapKey k) => protoreflect_package.Bool⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Int(this MapKey k) => protoreflect_package.Int⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static uint64 Uint(this MapKey k) => protoreflect_package.Uint⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this MapKey k) => protoreflect_package.String⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Value Value(this MapKey k) => protoreflect_package.Value⁔(k);
}
partial class protoreflectᴛName {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this Name s) => protoreflect_package.IsValid⁔(s);
}
partial class protoreflectᴛRawFields {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this RawFields b) => protoreflect_package.IsValid⁔(b);
}
partial class protoreflectᴛSourcePath {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this SourcePath p1, SourcePath p2) => protoreflect_package.Equal⁔(p1, p2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this SourcePath pʗp) => protoreflect_package.String⁔(pʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<byte> appendSingularField(this ж<SourcePath> Ꮡp, slice<byte> b, @string name, appendFunc f) => protoreflect_package.appendSingularField⁔(Ꮡp, b, name, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<byte> appendRepeatedField(this ж<SourcePath> Ꮡp, slice<byte> b, @string name, appendFunc f) => protoreflect_package.appendRepeatedField⁔(Ꮡp, b, name, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendFileDescriptorProto(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendFileDescriptorProto⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendDescriptorProto(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendDescriptorProto⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendEnumDescriptorProto(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendEnumDescriptorProto⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendServiceDescriptorProto(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendServiceDescriptorProto⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendFieldDescriptorProto(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendFieldDescriptorProto⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendFileOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendFileOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendSourceCodeInfo(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendSourceCodeInfo⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendDescriptorProto_ExtensionRange(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendDescriptorProto_ExtensionRange⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendOneofDescriptorProto(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendOneofDescriptorProto⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendMessageOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendMessageOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendDescriptorProto_ReservedRange(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendDescriptorProto_ReservedRange⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendEnumValueDescriptorProto(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendEnumValueDescriptorProto⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendEnumOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendEnumOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendEnumDescriptorProto_EnumReservedRange(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendEnumDescriptorProto_EnumReservedRange⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendMethodDescriptorProto(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendMethodDescriptorProto⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendServiceOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendServiceOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendFieldOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendFieldOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendFeatureSet(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendFeatureSet⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendUninterpretedOption(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendUninterpretedOption⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendSourceCodeInfo_Location(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendSourceCodeInfo_Location⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendExtensionRangeOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendExtensionRangeOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendOneofOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendOneofOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendEnumValueOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendEnumValueOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendMethodOptions(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendMethodOptions⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendFieldOptions_EditionDefault(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendFieldOptions_EditionDefault⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendFieldOptions_FeatureSupport(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendFieldOptions_FeatureSupport⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendUninterpretedOption_NamePart(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendUninterpretedOption_NamePart⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendExtensionRangeOptions_Declaration(this ж<SourcePath> Ꮡp, slice<byte> b) => protoreflect_package.appendExtensionRangeOptions_Declaration⁔(Ꮡp, b);
}
partial class protoreflectᴛSyntax {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this Syntax s) => protoreflect_package.IsValid⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Syntax s) => protoreflect_package.String⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GoString(this Syntax s) => protoreflect_package.GoString⁔(s);
}
partial class protoreflectᴛValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this Value v1, Value v2) => protoreflect_package.Equal⁔(v1, v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this Value v) => protoreflect_package.IsValid⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Interface(this Value v) => protoreflect_package.Interface⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string typeName(this Value v) => protoreflect_package.typeName⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string panicMessage(this Value v, @string what) => protoreflect_package.panicMessage⁔(v, what);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Bool(this Value v) => protoreflect_package.Bool⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Int(this Value v) => protoreflect_package.Int⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static uint64 Uint(this Value v) => protoreflect_package.Uint⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static float64 Float(this Value v) => protoreflect_package.Float⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Value v) => protoreflect_package.String⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Bytes(this Value v) => protoreflect_package.Bytes⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static EnumNumber Enum(this Value v) => protoreflect_package.Enum⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Message Message(this Value v) => protoreflect_package.Message⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static List List(this Value v) => protoreflect_package.List⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Map Map(this Value v) => protoreflect_package.Map⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static MapKey MapKey(this Value v) => protoreflect_package.MapKey⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getString(this Value v) => protoreflect_package.getString⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> getBytes(this Value v) => protoreflect_package.getBytes⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any /*x*/ getIface(this Value v) => protoreflect_package.getIface⁔(v);
}
// </MethodForwarders>
