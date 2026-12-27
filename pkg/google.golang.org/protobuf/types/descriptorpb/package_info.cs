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
global using protoimplꓸExtensionFields = go.map<int, go.google.golang.org.protobuf.@internal.impl_package.ExtensionField>;
global using protoimplꓸMessageState = go.google.golang.org.protobuf.@internal.impl_package.MessageState;
global using protoimplꓸPointer = go.google.golang.org.protobuf.@internal.impl_package.Pointer;
global using protoimplꓸSizeCache = int;
global using protoimplꓸTypeBuilder = go.google.golang.org.protobuf.@internal.filetype_package.Builder;
global using protoimplꓸUnknownFields = go.slice<byte>;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.types.descriptorpb_package;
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
[assembly: GoImplement<DescriptorProto, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<DescriptorProto_ExtensionRange, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<DescriptorProto_ReservedRange, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<EnumDescriptorProto, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<EnumDescriptorProto_EnumReservedRange, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<EnumOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<EnumValueDescriptorProto, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<EnumValueOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<ExtensionRangeOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<ExtensionRangeOptions_Declaration, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FeatureSet, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FeatureSetDefaults, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FeatureSetDefaults_FeatureSetEditionDefault, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FeatureSet_VisibilityFeature, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FieldDescriptorProto, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FieldOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FieldOptions_EditionDefault, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FieldOptions_FeatureSupport, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FileDescriptorProto, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FileDescriptorSet, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<FileOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<GeneratedCodeInfo, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<GeneratedCodeInfo_Annotation, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<MessageOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<MethodDescriptorProto, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<MethodOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<OneofDescriptorProto, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<OneofOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<ServiceDescriptorProto, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<ServiceOptions, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<SourceCodeInfo, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<SourceCodeInfo_Location, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<UninterpretedOption, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<UninterpretedOption_NamePart, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<go.google.golang.org.protobuf.@internal.impl_package.EnumInfo, go.google.golang.org.protobuf.reflect.protoreflect_package.EnumType>(Pointer = true)]
[assembly: GoImplement<go.google.golang.org.protobuf.@internal.impl_package.messageState, go.google.golang.org.protobuf.reflect.protoreflect_package.Message>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
[assembly: GoImplicitConv<Edition, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<ExtensionRangeOptions_VerificationState, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FeatureSet_EnforceNamingStyle, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FeatureSet_EnumType, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FeatureSet_FieldPresence, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FeatureSet_JsonFormat, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FeatureSet_MessageEncoding, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FeatureSet_RepeatedFieldEncoding, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FeatureSet_Utf8Validation, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FeatureSet_VisibilityFeature_DefaultSymbolVisibility, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FieldDescriptorProto_Label, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FieldDescriptorProto_Type, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FieldOptions_CType, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FieldOptions_JSType, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FieldOptions_OptionRetention, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FieldOptions_OptionTargetType, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<FileOptions_OptimizeMode, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<GeneratedCodeInfo_Annotation_Semantic, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<MethodOptions_IdempotencyLevel, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<SymbolVisibility, protoreflect.EnumNumber>(Inverted = false, ValueType = "int32")]
// </ImplicitConversions>

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/types/descriptorpb/descriptor.pb.go", "descriptor.pb.cs", "ADyyAQAPHgAQIoKCgqaCtoKmgqaCqKKSgpSCqIIACCTa7oKCgqaCtoKmgqaCqKKSgpSCqIIABxzI3IKCgqaCtoKmgqaCqKKSgpSCqIIAF1AAFCgAFSyCgoKmgraCpoKmgqiikoKUgqiCAAgi2u6CgoKmgraCpoKmgqiikoKUgqiCAAge2u6CgoKmgraCpoKmgqiikoKUgqiCAAgo2u6CgoKmgraCpoKmgqiikoKUgqiCAAgg2u6CgoKmgraCpoKmgqiikoKUgqiCAAgc2u6CgoKmgraCpoKmgqiikoKUgqiCAA8uAAwYAA0cgoKCpoK2gqaCpoKoopKClIKoggAIINrugoKCpoK2gqaCpoKoopKClIKoggAJHOwABxCCgoKmgraCpoKmgqiikoKUgqiCAAga2u6CgoKmgraCpoKmgqiikoKUgqiCAAga2u6CgoKmgraCpoKmgqiikoKUgqiCAAga2u6CgoKmgraCpoKmgqiikoKUgqiCAAga2u6CgoKmgraCpoKmgqiikoKUgqiCAAga2u6CgoKmgraCpoKmgqiikoKUgqiCAAga2u6CgoKmgraCpoKmgqiikoKUgqiCAAoq/gAIEoKCgqaCtoKmgqaCqKKSgpSCqIIACCTa7oKCgqaCtoKmgqaCqKKSgpSCqIIAChqigoKCpoKmlIKCgoKClJSogqaigpQAFlyigoKCpoKmlIKCgoKClJSogqaigpSmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUABMwooKCgqaCppSCgoKCgpSUqIKmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClAAPNqKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClAATeqKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpQAChiigoKCpoKmlIKCgoKClJSogqaigpSmooKUAA4sooKCgqaCppSCgoKCgpSUqIKmooKUpqKClKaigpSmooKUpqKClKaigpQACxqigoKCpoKmlIKCgoKClJSogqaigpSmooKUpqKClAALGqKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUABE0ooKCgqaCppSCgoKCgpSUqIKmooKUpqKClKaigpSmooKUpqKClKaigpQAJ+gBooKCgqaCppSCgoKCgpSUqIKmooKUpqKClKaigpSoooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpQAFLgBooKCgqaCppSCgoKCgpSUqIKmooKUpqKClKaigpSmooKUqKKClKaigpSmooKUAB/IAaKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClKaigpSmooKUqKKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpQACyKigoKCpoKmlIKCgoKClJSogqaigpSmooKUABBOooKCgqaCppSCgoKCgpSUqIKmooKUpqKClKiigpSmooKUpqKClAARRKKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClKaigpQADjaigoKCpoKmlIKCgoKClJSogqaigpSmooKUpqKClAAQOqKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClAAPMKKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClAARMKKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigpQACyiigoKCpoKmlIKCgoKClJSogqaigpSmooKUpqKClAAKeqKCgoKmgqaUgoKCgoKUlKiCpqKClAAJHqKCgoKmgqaUgoKCgoKUlKiCpqKClAALGKKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUAAocooKCgqaCppSCgoKCgpSUqIKmooKUpqKClAANMqKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClKaigpQACiKigoKCpoKmlIKCgoKClJSogqaigpSmooKUAAoWooKCgqaCppSCgoKCgpSUqIKmooKUpqKClAAMMKKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClAAKIKKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpQACBKigoKCpoKmlIKCgoKClJSoggALJKKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUAA3IAaKCgoKmgqaUgoKCgoKUlKiCpqKClKaigpSmooKUpqKClKaigpQADSyigoKCpoKmlIKCgoKClJSogqaigpSmooKUpqKClKaigpSmooKUAAqWBoKClKaSkgA3cABYsgGygoKUAA0egoI=", "5067-5069:1")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.types;

using static global::go.google.golang.org.protobuf.types.descriptorpb_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;

[GoPackage("descriptorpb", ImportPath = "google.golang.org/protobuf/types/descriptorpb")]
public static partial class descriptorpb_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("x")] internal partial struct file_google_protobuf_descriptor_proto_init_x {}
    public partial struct DescriptorProto {}
    public partial struct DescriptorProto_ExtensionRange {}
    public partial struct DescriptorProto_ReservedRange {}
    public partial struct Edition {}
    public partial struct EnumDescriptorProto {}
    public partial struct EnumDescriptorProto_EnumReservedRange {}
    public partial struct EnumOptions {}
    public partial struct EnumValueDescriptorProto {}
    public partial struct EnumValueOptions {}
    public partial struct ExtensionRangeOptions {}
    public partial struct ExtensionRangeOptions_Declaration {}
    public partial struct ExtensionRangeOptions_VerificationState {}
    public partial struct FeatureSet {}
    public partial struct FeatureSetDefaults {}
    public partial struct FeatureSetDefaults_FeatureSetEditionDefault {}
    public partial struct FeatureSet_EnforceNamingStyle {}
    public partial struct FeatureSet_EnumType {}
    public partial struct FeatureSet_FieldPresence {}
    public partial struct FeatureSet_JsonFormat {}
    public partial struct FeatureSet_MessageEncoding {}
    public partial struct FeatureSet_RepeatedFieldEncoding {}
    public partial struct FeatureSet_Utf8Validation {}
    public partial struct FeatureSet_VisibilityFeature {}
    public partial struct FeatureSet_VisibilityFeature_DefaultSymbolVisibility {}
    public partial struct FieldDescriptorProto {}
    public partial struct FieldDescriptorProto_Label {}
    public partial struct FieldDescriptorProto_Type {}
    public partial struct FieldOptions {}
    public partial struct FieldOptions_CType {}
    public partial struct FieldOptions_EditionDefault {}
    public partial struct FieldOptions_FeatureSupport {}
    public partial struct FieldOptions_JSType {}
    public partial struct FieldOptions_OptionRetention {}
    public partial struct FieldOptions_OptionTargetType {}
    public partial struct FileDescriptorProto {}
    public partial struct FileDescriptorSet {}
    public partial struct FileOptions {}
    public partial struct FileOptions_OptimizeMode {}
    public partial struct GeneratedCodeInfo {}
    public partial struct GeneratedCodeInfo_Annotation {}
    public partial struct GeneratedCodeInfo_Annotation_Semantic {}
    public partial struct MessageOptions {}
    public partial struct MethodDescriptorProto {}
    public partial struct MethodOptions {}
    public partial struct MethodOptions_IdempotencyLevel {}
    public partial struct OneofDescriptorProto {}
    public partial struct OneofOptions {}
    public partial struct ServiceDescriptorProto {}
    public partial struct ServiceOptions {}
    public partial struct SourceCodeInfo {}
    public partial struct SourceCodeInfo_Location {}
    public partial struct SymbolVisibility {}
    public partial struct UninterpretedOption {}
    public partial struct UninterpretedOption_NamePart {}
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
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸruntimeꓸprotoimpl() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.runtime.protoimpl_package));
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
[GoMethodHost(typeof(descriptorpb_package.DescriptorProto)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛDescriptorProto;
[GoMethodHost(typeof(descriptorpb_package.DescriptorProto_ExtensionRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛDescriptorProto_ExtensionRange;
[GoMethodHost(typeof(descriptorpb_package.DescriptorProto_ReservedRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛDescriptorProto_ReservedRange;
[GoMethodHost(typeof(descriptorpb_package.Edition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛEdition;
[GoMethodHost(typeof(descriptorpb_package.EnumDescriptorProto)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛEnumDescriptorProto;
[GoMethodHost(typeof(descriptorpb_package.EnumDescriptorProto_EnumReservedRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛEnumDescriptorProto_EnumReservedRange;
[GoMethodHost(typeof(descriptorpb_package.EnumOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛEnumOptions;
[GoMethodHost(typeof(descriptorpb_package.EnumValueDescriptorProto)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛEnumValueDescriptorProto;
[GoMethodHost(typeof(descriptorpb_package.EnumValueOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛEnumValueOptions;
[GoMethodHost(typeof(descriptorpb_package.ExtensionRangeOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛExtensionRangeOptions;
[GoMethodHost(typeof(descriptorpb_package.ExtensionRangeOptions_Declaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛExtensionRangeOptions_Declaration;
[GoMethodHost(typeof(descriptorpb_package.ExtensionRangeOptions_VerificationState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛExtensionRangeOptions_VerificationState;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet;
[GoMethodHost(typeof(descriptorpb_package.FeatureSetDefaults)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSetDefaults;
[GoMethodHost(typeof(descriptorpb_package.FeatureSetDefaults_FeatureSetEditionDefault)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSetDefaults_FeatureSetEditionDefault;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_EnforceNamingStyle)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_EnforceNamingStyle;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_EnumType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_EnumType;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_FieldPresence)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_FieldPresence;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_JsonFormat)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_JsonFormat;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_MessageEncoding)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_MessageEncoding;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_RepeatedFieldEncoding)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_RepeatedFieldEncoding;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_Utf8Validation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_Utf8Validation;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_VisibilityFeature)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_VisibilityFeature;
[GoMethodHost(typeof(descriptorpb_package.FeatureSet_VisibilityFeature_DefaultSymbolVisibility)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFeatureSet_VisibilityFeature_DefaultSymbolVisibility;
[GoMethodHost(typeof(descriptorpb_package.FieldDescriptorProto)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldDescriptorProto;
[GoMethodHost(typeof(descriptorpb_package.FieldDescriptorProto_Label)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldDescriptorProto_Label;
[GoMethodHost(typeof(descriptorpb_package.FieldDescriptorProto_Type)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldDescriptorProto_Type;
[GoMethodHost(typeof(descriptorpb_package.FieldOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldOptions;
[GoMethodHost(typeof(descriptorpb_package.FieldOptions_CType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldOptions_CType;
[GoMethodHost(typeof(descriptorpb_package.FieldOptions_EditionDefault)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldOptions_EditionDefault;
[GoMethodHost(typeof(descriptorpb_package.FieldOptions_FeatureSupport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldOptions_FeatureSupport;
[GoMethodHost(typeof(descriptorpb_package.FieldOptions_JSType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldOptions_JSType;
[GoMethodHost(typeof(descriptorpb_package.FieldOptions_OptionRetention)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldOptions_OptionRetention;
[GoMethodHost(typeof(descriptorpb_package.FieldOptions_OptionTargetType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFieldOptions_OptionTargetType;
[GoMethodHost(typeof(descriptorpb_package.FileDescriptorProto)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFileDescriptorProto;
[GoMethodHost(typeof(descriptorpb_package.FileDescriptorSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFileDescriptorSet;
[GoMethodHost(typeof(descriptorpb_package.FileOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFileOptions;
[GoMethodHost(typeof(descriptorpb_package.FileOptions_OptimizeMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛFileOptions_OptimizeMode;
[GoMethodHost(typeof(descriptorpb_package.GeneratedCodeInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛGeneratedCodeInfo;
[GoMethodHost(typeof(descriptorpb_package.GeneratedCodeInfo_Annotation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛGeneratedCodeInfo_Annotation;
[GoMethodHost(typeof(descriptorpb_package.GeneratedCodeInfo_Annotation_Semantic)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛGeneratedCodeInfo_Annotation_Semantic;
[GoMethodHost(typeof(descriptorpb_package.MessageOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛMessageOptions;
[GoMethodHost(typeof(descriptorpb_package.MethodDescriptorProto)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛMethodDescriptorProto;
[GoMethodHost(typeof(descriptorpb_package.MethodOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛMethodOptions;
[GoMethodHost(typeof(descriptorpb_package.MethodOptions_IdempotencyLevel)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛMethodOptions_IdempotencyLevel;
[GoMethodHost(typeof(descriptorpb_package.OneofDescriptorProto)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛOneofDescriptorProto;
[GoMethodHost(typeof(descriptorpb_package.OneofOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛOneofOptions;
[GoMethodHost(typeof(descriptorpb_package.ServiceDescriptorProto)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛServiceDescriptorProto;
[GoMethodHost(typeof(descriptorpb_package.ServiceOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛServiceOptions;
[GoMethodHost(typeof(descriptorpb_package.SourceCodeInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛSourceCodeInfo;
[GoMethodHost(typeof(descriptorpb_package.SourceCodeInfo_Location)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛSourceCodeInfo_Location;
[GoMethodHost(typeof(descriptorpb_package.SymbolVisibility)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛSymbolVisibility;
[GoMethodHost(typeof(descriptorpb_package.UninterpretedOption)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛUninterpretedOption;
[GoMethodHost(typeof(descriptorpb_package.UninterpretedOption_NamePart)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descriptorpbᴛUninterpretedOption_NamePart;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class descriptorpbᴛDescriptorProto {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref DescriptorProto _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref DescriptorProto _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<FieldDescriptorProto>> GetField(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetField⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<FieldDescriptorProto>> GetExtension(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetExtension⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<DescriptorProto>> GetNestedType(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetNestedType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<EnumDescriptorProto>> GetEnumType(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetEnumType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<DescriptorProto_ExtensionRange>> GetExtensionRange(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetExtensionRange⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<OneofDescriptorProto>> GetOneofDecl(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetOneofDecl⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MessageOptions> GetOptions(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<DescriptorProto_ReservedRange>> GetReservedRange(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetReservedRange⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetReservedName(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetReservedName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SymbolVisibility GetVisibility(this ж<DescriptorProto> Ꮡx) => descriptorpb_package.GetVisibility⁔(Ꮡx);
}
partial class descriptorpbᴛDescriptorProto_ExtensionRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<DescriptorProto_ExtensionRange> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DescriptorProto_ExtensionRange> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref DescriptorProto_ExtensionRange _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<DescriptorProto_ExtensionRange> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref DescriptorProto_ExtensionRange _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetStart(this ж<DescriptorProto_ExtensionRange> Ꮡx) => descriptorpb_package.GetStart⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetEnd(this ж<DescriptorProto_ExtensionRange> Ꮡx) => descriptorpb_package.GetEnd⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExtensionRangeOptions> GetOptions(this ж<DescriptorProto_ExtensionRange> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
}
partial class descriptorpbᴛDescriptorProto_ReservedRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<DescriptorProto_ReservedRange> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DescriptorProto_ReservedRange> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref DescriptorProto_ReservedRange _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<DescriptorProto_ReservedRange> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref DescriptorProto_ReservedRange _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetStart(this ж<DescriptorProto_ReservedRange> Ꮡx) => descriptorpb_package.GetStart⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetEnd(this ж<DescriptorProto_ReservedRange> Ꮡx) => descriptorpb_package.GetEnd⁔(Ꮡx);
}
partial class descriptorpbᴛEdition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Edition> Enum(this Edition x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Edition x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this Edition _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this Edition _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this Edition x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Edition> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this Edition _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛEnumDescriptorProto {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref EnumDescriptorProto _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref EnumDescriptorProto _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<EnumValueDescriptorProto>> GetValue(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.GetValue⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnumOptions> GetOptions(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<EnumDescriptorProto_EnumReservedRange>> GetReservedRange(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.GetReservedRange⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetReservedName(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.GetReservedName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SymbolVisibility GetVisibility(this ж<EnumDescriptorProto> Ꮡx) => descriptorpb_package.GetVisibility⁔(Ꮡx);
}
partial class descriptorpbᴛEnumDescriptorProto_EnumReservedRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<EnumDescriptorProto_EnumReservedRange> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<EnumDescriptorProto_EnumReservedRange> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref EnumDescriptorProto_EnumReservedRange _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<EnumDescriptorProto_EnumReservedRange> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref EnumDescriptorProto_EnumReservedRange _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetStart(this ж<EnumDescriptorProto_EnumReservedRange> Ꮡx) => descriptorpb_package.GetStart⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetEnd(this ж<EnumDescriptorProto_EnumReservedRange> Ꮡx) => descriptorpb_package.GetEnd⁔(Ꮡx);
}
partial class descriptorpbᴛEnumOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<EnumOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<EnumOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref EnumOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<EnumOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref EnumOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetAllowAlias(this ж<EnumOptions> Ꮡx) => descriptorpb_package.GetAllowAlias⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecated(this ж<EnumOptions> Ꮡx) => descriptorpb_package.GetDeprecated⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecatedLegacyJsonFieldConflicts(this ж<EnumOptions> Ꮡx) => descriptorpb_package.GetDeprecatedLegacyJsonFieldConflicts⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<EnumOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<EnumOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
}
partial class descriptorpbᴛEnumValueDescriptorProto {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<EnumValueDescriptorProto> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<EnumValueDescriptorProto> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref EnumValueDescriptorProto _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<EnumValueDescriptorProto> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref EnumValueDescriptorProto _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ж<EnumValueDescriptorProto> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetNumber(this ж<EnumValueDescriptorProto> Ꮡx) => descriptorpb_package.GetNumber⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnumValueOptions> GetOptions(this ж<EnumValueDescriptorProto> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
}
partial class descriptorpbᴛEnumValueOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<EnumValueOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<EnumValueOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref EnumValueOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<EnumValueOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref EnumValueOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecated(this ж<EnumValueOptions> Ꮡx) => descriptorpb_package.GetDeprecated⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<EnumValueOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDebugRedact(this ж<EnumValueOptions> Ꮡx) => descriptorpb_package.GetDebugRedact⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldOptions_FeatureSupport> GetFeatureSupport(this ж<EnumValueOptions> Ꮡx) => descriptorpb_package.GetFeatureSupport⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<EnumValueOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
}
partial class descriptorpbᴛExtensionRangeOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<ExtensionRangeOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExtensionRangeOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref ExtensionRangeOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<ExtensionRangeOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref ExtensionRangeOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<ExtensionRangeOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ExtensionRangeOptions_Declaration>> GetDeclaration(this ж<ExtensionRangeOptions> Ꮡx) => descriptorpb_package.GetDeclaration⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<ExtensionRangeOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ExtensionRangeOptions_VerificationState GetVerification(this ж<ExtensionRangeOptions> Ꮡx) => descriptorpb_package.GetVerification⁔(Ꮡx);
}
partial class descriptorpbᴛExtensionRangeOptions_Declaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<ExtensionRangeOptions_Declaration> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExtensionRangeOptions_Declaration> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref ExtensionRangeOptions_Declaration _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<ExtensionRangeOptions_Declaration> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref ExtensionRangeOptions_Declaration _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetNumber(this ж<ExtensionRangeOptions_Declaration> Ꮡx) => descriptorpb_package.GetNumber⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetFullName(this ж<ExtensionRangeOptions_Declaration> Ꮡx) => descriptorpb_package.GetFullName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ΔGetType(this ж<ExtensionRangeOptions_Declaration> Ꮡx) => descriptorpb_package.ΔGetType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetReserved(this ж<ExtensionRangeOptions_Declaration> Ꮡx) => descriptorpb_package.GetReserved⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetRepeated(this ж<ExtensionRangeOptions_Declaration> Ꮡx) => descriptorpb_package.GetRepeated⁔(Ꮡx);
}
partial class descriptorpbᴛExtensionRangeOptions_VerificationState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExtensionRangeOptions_VerificationState> Enum(this ExtensionRangeOptions_VerificationState x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ExtensionRangeOptions_VerificationState x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this ExtensionRangeOptions_VerificationState _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this ExtensionRangeOptions_VerificationState _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this ExtensionRangeOptions_VerificationState x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<ExtensionRangeOptions_VerificationState> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this ExtensionRangeOptions_VerificationState _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFeatureSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FeatureSet> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FeatureSet> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FeatureSet _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FeatureSet> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FeatureSet _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FeatureSet_FieldPresence GetFieldPresence(this ж<FeatureSet> Ꮡx) => descriptorpb_package.GetFieldPresence⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FeatureSet_EnumType GetEnumType(this ж<FeatureSet> Ꮡx) => descriptorpb_package.GetEnumType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FeatureSet_RepeatedFieldEncoding GetRepeatedFieldEncoding(this ж<FeatureSet> Ꮡx) => descriptorpb_package.GetRepeatedFieldEncoding⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FeatureSet_Utf8Validation GetUtf8Validation(this ж<FeatureSet> Ꮡx) => descriptorpb_package.GetUtf8Validation⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FeatureSet_MessageEncoding GetMessageEncoding(this ж<FeatureSet> Ꮡx) => descriptorpb_package.GetMessageEncoding⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FeatureSet_JsonFormat GetJsonFormat(this ж<FeatureSet> Ꮡx) => descriptorpb_package.GetJsonFormat⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FeatureSet_EnforceNamingStyle GetEnforceNamingStyle(this ж<FeatureSet> Ꮡx) => descriptorpb_package.GetEnforceNamingStyle⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FeatureSet_VisibilityFeature_DefaultSymbolVisibility GetDefaultSymbolVisibility(this ж<FeatureSet> Ꮡx) => descriptorpb_package.GetDefaultSymbolVisibility⁔(Ꮡx);
}
partial class descriptorpbᴛFeatureSetDefaults {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FeatureSetDefaults> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FeatureSetDefaults> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FeatureSetDefaults _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FeatureSetDefaults> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FeatureSetDefaults _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<FeatureSetDefaults_FeatureSetEditionDefault>> GetDefaults(this ж<FeatureSetDefaults> Ꮡx) => descriptorpb_package.GetDefaults⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Edition GetMinimumEdition(this ж<FeatureSetDefaults> Ꮡx) => descriptorpb_package.GetMinimumEdition⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Edition GetMaximumEdition(this ж<FeatureSetDefaults> Ꮡx) => descriptorpb_package.GetMaximumEdition⁔(Ꮡx);
}
partial class descriptorpbᴛFeatureSetDefaults_FeatureSetEditionDefault {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FeatureSetDefaults_FeatureSetEditionDefault> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FeatureSetDefaults_FeatureSetEditionDefault> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FeatureSetDefaults_FeatureSetEditionDefault _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FeatureSetDefaults_FeatureSetEditionDefault> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FeatureSetDefaults_FeatureSetEditionDefault _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Edition GetEdition(this ж<FeatureSetDefaults_FeatureSetEditionDefault> Ꮡx) => descriptorpb_package.GetEdition⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetOverridableFeatures(this ж<FeatureSetDefaults_FeatureSetEditionDefault> Ꮡx) => descriptorpb_package.GetOverridableFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFixedFeatures(this ж<FeatureSetDefaults_FeatureSetEditionDefault> Ꮡx) => descriptorpb_package.GetFixedFeatures⁔(Ꮡx);
}
partial class descriptorpbᴛFeatureSet_EnforceNamingStyle {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet_EnforceNamingStyle> Enum(this FeatureSet_EnforceNamingStyle x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FeatureSet_EnforceNamingStyle x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FeatureSet_EnforceNamingStyle _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FeatureSet_EnforceNamingStyle _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FeatureSet_EnforceNamingStyle x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FeatureSet_EnforceNamingStyle> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FeatureSet_EnforceNamingStyle _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFeatureSet_EnumType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet_EnumType> Enum(this FeatureSet_EnumType x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FeatureSet_EnumType x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FeatureSet_EnumType _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FeatureSet_EnumType _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FeatureSet_EnumType x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FeatureSet_EnumType> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FeatureSet_EnumType _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFeatureSet_FieldPresence {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet_FieldPresence> Enum(this FeatureSet_FieldPresence x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FeatureSet_FieldPresence x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FeatureSet_FieldPresence _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FeatureSet_FieldPresence _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FeatureSet_FieldPresence x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FeatureSet_FieldPresence> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FeatureSet_FieldPresence _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFeatureSet_JsonFormat {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet_JsonFormat> Enum(this FeatureSet_JsonFormat x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FeatureSet_JsonFormat x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FeatureSet_JsonFormat _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FeatureSet_JsonFormat _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FeatureSet_JsonFormat x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FeatureSet_JsonFormat> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FeatureSet_JsonFormat _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFeatureSet_MessageEncoding {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet_MessageEncoding> Enum(this FeatureSet_MessageEncoding x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FeatureSet_MessageEncoding x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FeatureSet_MessageEncoding _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FeatureSet_MessageEncoding _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FeatureSet_MessageEncoding x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FeatureSet_MessageEncoding> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FeatureSet_MessageEncoding _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFeatureSet_RepeatedFieldEncoding {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet_RepeatedFieldEncoding> Enum(this FeatureSet_RepeatedFieldEncoding x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FeatureSet_RepeatedFieldEncoding x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FeatureSet_RepeatedFieldEncoding _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FeatureSet_RepeatedFieldEncoding _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FeatureSet_RepeatedFieldEncoding x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FeatureSet_RepeatedFieldEncoding> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FeatureSet_RepeatedFieldEncoding _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFeatureSet_Utf8Validation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet_Utf8Validation> Enum(this FeatureSet_Utf8Validation x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FeatureSet_Utf8Validation x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FeatureSet_Utf8Validation _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FeatureSet_Utf8Validation _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FeatureSet_Utf8Validation x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FeatureSet_Utf8Validation> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FeatureSet_Utf8Validation _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFeatureSet_VisibilityFeature {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FeatureSet_VisibilityFeature> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FeatureSet_VisibilityFeature> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FeatureSet_VisibilityFeature _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FeatureSet_VisibilityFeature> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FeatureSet_VisibilityFeature _) => descriptorpb_package.Descriptor⁔(ref _);
}
partial class descriptorpbᴛFeatureSet_VisibilityFeature_DefaultSymbolVisibility {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet_VisibilityFeature_DefaultSymbolVisibility> Enum(this FeatureSet_VisibilityFeature_DefaultSymbolVisibility x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FeatureSet_VisibilityFeature_DefaultSymbolVisibility x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FeatureSet_VisibilityFeature_DefaultSymbolVisibility _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FeatureSet_VisibilityFeature_DefaultSymbolVisibility _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FeatureSet_VisibilityFeature_DefaultSymbolVisibility x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FeatureSet_VisibilityFeature_DefaultSymbolVisibility> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FeatureSet_VisibilityFeature_DefaultSymbolVisibility _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFieldDescriptorProto {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FieldDescriptorProto _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FieldDescriptorProto _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetNumber(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetNumber⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FieldDescriptorProto_Label GetLabel(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetLabel⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FieldDescriptorProto_Type ΔGetType(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.ΔGetType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetTypeName(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetTypeName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetExtendee(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetExtendee⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetDefaultValue(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetDefaultValue⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetOneofIndex(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetOneofIndex⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetJsonName(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetJsonName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldOptions> GetOptions(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetProto3Optional(this ж<FieldDescriptorProto> Ꮡx) => descriptorpb_package.GetProto3Optional⁔(Ꮡx);
}
partial class descriptorpbᴛFieldDescriptorProto_Label {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldDescriptorProto_Label> Enum(this FieldDescriptorProto_Label x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FieldDescriptorProto_Label x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FieldDescriptorProto_Label _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FieldDescriptorProto_Label _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FieldDescriptorProto_Label x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FieldDescriptorProto_Label> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FieldDescriptorProto_Label _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFieldDescriptorProto_Type {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldDescriptorProto_Type> Enum(this FieldDescriptorProto_Type x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FieldDescriptorProto_Type x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FieldDescriptorProto_Type _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FieldDescriptorProto_Type _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FieldDescriptorProto_Type x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FieldDescriptorProto_Type> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FieldDescriptorProto_Type _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFieldOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FieldOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FieldOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FieldOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FieldOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FieldOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FieldOptions_CType GetCtype(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetCtype⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetPacked(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetPacked⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FieldOptions_JSType GetJstype(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetJstype⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetLazy(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetLazy⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetUnverifiedLazy(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetUnverifiedLazy⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecated(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetDeprecated⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetWeak(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetWeak⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDebugRedact(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetDebugRedact⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FieldOptions_OptionRetention GetRetention(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetRetention⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<FieldOptions_OptionTargetType> GetTargets(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetTargets⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<FieldOptions_EditionDefault>> GetEditionDefaults(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetEditionDefaults⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldOptions_FeatureSupport> GetFeatureSupport(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetFeatureSupport⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<FieldOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
}
partial class descriptorpbᴛFieldOptions_CType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldOptions_CType> Enum(this FieldOptions_CType x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FieldOptions_CType x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FieldOptions_CType _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FieldOptions_CType _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FieldOptions_CType x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FieldOptions_CType> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FieldOptions_CType _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFieldOptions_EditionDefault {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FieldOptions_EditionDefault> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FieldOptions_EditionDefault> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FieldOptions_EditionDefault _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FieldOptions_EditionDefault> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FieldOptions_EditionDefault _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Edition GetEdition(this ж<FieldOptions_EditionDefault> Ꮡx) => descriptorpb_package.GetEdition⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetValue(this ж<FieldOptions_EditionDefault> Ꮡx) => descriptorpb_package.GetValue⁔(Ꮡx);
}
partial class descriptorpbᴛFieldOptions_FeatureSupport {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FieldOptions_FeatureSupport> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FieldOptions_FeatureSupport> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FieldOptions_FeatureSupport _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FieldOptions_FeatureSupport> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FieldOptions_FeatureSupport _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Edition GetEditionIntroduced(this ж<FieldOptions_FeatureSupport> Ꮡx) => descriptorpb_package.GetEditionIntroduced⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Edition GetEditionDeprecated(this ж<FieldOptions_FeatureSupport> Ꮡx) => descriptorpb_package.GetEditionDeprecated⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetDeprecationWarning(this ж<FieldOptions_FeatureSupport> Ꮡx) => descriptorpb_package.GetDeprecationWarning⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Edition GetEditionRemoved(this ж<FieldOptions_FeatureSupport> Ꮡx) => descriptorpb_package.GetEditionRemoved⁔(Ꮡx);
}
partial class descriptorpbᴛFieldOptions_JSType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldOptions_JSType> Enum(this FieldOptions_JSType x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FieldOptions_JSType x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FieldOptions_JSType _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FieldOptions_JSType _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FieldOptions_JSType x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FieldOptions_JSType> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FieldOptions_JSType _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFieldOptions_OptionRetention {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldOptions_OptionRetention> Enum(this FieldOptions_OptionRetention x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FieldOptions_OptionRetention x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FieldOptions_OptionRetention _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FieldOptions_OptionRetention _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FieldOptions_OptionRetention x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FieldOptions_OptionRetention> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FieldOptions_OptionRetention _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFieldOptions_OptionTargetType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldOptions_OptionTargetType> Enum(this FieldOptions_OptionTargetType x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FieldOptions_OptionTargetType x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FieldOptions_OptionTargetType _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FieldOptions_OptionTargetType _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FieldOptions_OptionTargetType x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FieldOptions_OptionTargetType> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FieldOptions_OptionTargetType _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛFileDescriptorProto {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FileDescriptorProto _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FileDescriptorProto _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetPackage(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetPackage⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetDependency(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetDependency⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int32> GetPublicDependency(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetPublicDependency⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int32> GetWeakDependency(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetWeakDependency⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetOptionDependency(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetOptionDependency⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<DescriptorProto>> GetMessageType(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetMessageType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<EnumDescriptorProto>> GetEnumType(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetEnumType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ServiceDescriptorProto>> GetService(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetService⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<FieldDescriptorProto>> GetExtension(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetExtension⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FileOptions> GetOptions(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SourceCodeInfo> GetSourceCodeInfo(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetSourceCodeInfo⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSyntax(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetSyntax⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Edition GetEdition(this ж<FileDescriptorProto> Ꮡx) => descriptorpb_package.GetEdition⁔(Ꮡx);
}
partial class descriptorpbᴛFileDescriptorSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FileDescriptorSet> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FileDescriptorSet> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FileDescriptorSet _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FileDescriptorSet> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FileDescriptorSet _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<FileDescriptorProto>> GetFile(this ж<FileDescriptorSet> Ꮡx) => descriptorpb_package.GetFile⁔(Ꮡx);
}
partial class descriptorpbᴛFileOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FileOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FileOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref FileOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<FileOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref FileOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetJavaPackage(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetJavaPackage⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetJavaOuterClassname(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetJavaOuterClassname⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetJavaMultipleFiles(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetJavaMultipleFiles⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetJavaGenerateEqualsAndHash(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetJavaGenerateEqualsAndHash⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetJavaStringCheckUtf8(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetJavaStringCheckUtf8⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FileOptions_OptimizeMode GetOptimizeFor(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetOptimizeFor⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetGoPackage(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetGoPackage⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetCcGenericServices(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetCcGenericServices⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetJavaGenericServices(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetJavaGenericServices⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetPyGenericServices(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetPyGenericServices⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecated(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetDeprecated⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetCcEnableArenas(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetCcEnableArenas⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetObjcClassPrefix(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetObjcClassPrefix⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetCsharpNamespace(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetCsharpNamespace⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSwiftPrefix(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetSwiftPrefix⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetPhpClassPrefix(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetPhpClassPrefix⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetPhpNamespace(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetPhpNamespace⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetPhpMetadataNamespace(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetPhpMetadataNamespace⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetRubyPackage(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetRubyPackage⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<FileOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
}
partial class descriptorpbᴛFileOptions_OptimizeMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FileOptions_OptimizeMode> Enum(this FileOptions_OptimizeMode x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FileOptions_OptimizeMode x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this FileOptions_OptimizeMode _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this FileOptions_OptimizeMode _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this FileOptions_OptimizeMode x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FileOptions_OptimizeMode> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this FileOptions_OptimizeMode _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛGeneratedCodeInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<GeneratedCodeInfo> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GeneratedCodeInfo> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref GeneratedCodeInfo _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<GeneratedCodeInfo> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref GeneratedCodeInfo _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<GeneratedCodeInfo_Annotation>> GetAnnotation(this ж<GeneratedCodeInfo> Ꮡx) => descriptorpb_package.GetAnnotation⁔(Ꮡx);
}
partial class descriptorpbᴛGeneratedCodeInfo_Annotation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<GeneratedCodeInfo_Annotation> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GeneratedCodeInfo_Annotation> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref GeneratedCodeInfo_Annotation _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<GeneratedCodeInfo_Annotation> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref GeneratedCodeInfo_Annotation _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int32> GetPath(this ж<GeneratedCodeInfo_Annotation> Ꮡx) => descriptorpb_package.GetPath⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSourceFile(this ж<GeneratedCodeInfo_Annotation> Ꮡx) => descriptorpb_package.GetSourceFile⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetBegin(this ж<GeneratedCodeInfo_Annotation> Ꮡx) => descriptorpb_package.GetBegin⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 GetEnd(this ж<GeneratedCodeInfo_Annotation> Ꮡx) => descriptorpb_package.GetEnd⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GeneratedCodeInfo_Annotation_Semantic GetSemantic(this ж<GeneratedCodeInfo_Annotation> Ꮡx) => descriptorpb_package.GetSemantic⁔(Ꮡx);
}
partial class descriptorpbᴛGeneratedCodeInfo_Annotation_Semantic {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GeneratedCodeInfo_Annotation_Semantic> Enum(this GeneratedCodeInfo_Annotation_Semantic x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this GeneratedCodeInfo_Annotation_Semantic x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this GeneratedCodeInfo_Annotation_Semantic _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this GeneratedCodeInfo_Annotation_Semantic _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this GeneratedCodeInfo_Annotation_Semantic x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<GeneratedCodeInfo_Annotation_Semantic> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this GeneratedCodeInfo_Annotation_Semantic _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛMessageOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<MessageOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MessageOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref MessageOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<MessageOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref MessageOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetMessageSetWireFormat(this ж<MessageOptions> Ꮡx) => descriptorpb_package.GetMessageSetWireFormat⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetNoStandardDescriptorAccessor(this ж<MessageOptions> Ꮡx) => descriptorpb_package.GetNoStandardDescriptorAccessor⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecated(this ж<MessageOptions> Ꮡx) => descriptorpb_package.GetDeprecated⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetMapEntry(this ж<MessageOptions> Ꮡx) => descriptorpb_package.GetMapEntry⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecatedLegacyJsonFieldConflicts(this ж<MessageOptions> Ꮡx) => descriptorpb_package.GetDeprecatedLegacyJsonFieldConflicts⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<MessageOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<MessageOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
}
partial class descriptorpbᴛMethodDescriptorProto {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref MethodDescriptorProto _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref MethodDescriptorProto _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetInputType(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.GetInputType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetOutputType(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.GetOutputType⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MethodOptions> GetOptions(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetClientStreaming(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.GetClientStreaming⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetServerStreaming(this ж<MethodDescriptorProto> Ꮡx) => descriptorpb_package.GetServerStreaming⁔(Ꮡx);
}
partial class descriptorpbᴛMethodOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<MethodOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MethodOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref MethodOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<MethodOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref MethodOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecated(this ж<MethodOptions> Ꮡx) => descriptorpb_package.GetDeprecated⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static MethodOptions_IdempotencyLevel GetIdempotencyLevel(this ж<MethodOptions> Ꮡx) => descriptorpb_package.GetIdempotencyLevel⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<MethodOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<MethodOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
}
partial class descriptorpbᴛMethodOptions_IdempotencyLevel {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MethodOptions_IdempotencyLevel> Enum(this MethodOptions_IdempotencyLevel x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this MethodOptions_IdempotencyLevel x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this MethodOptions_IdempotencyLevel _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this MethodOptions_IdempotencyLevel _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this MethodOptions_IdempotencyLevel x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<MethodOptions_IdempotencyLevel> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this MethodOptions_IdempotencyLevel _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛOneofDescriptorProto {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<OneofDescriptorProto> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<OneofDescriptorProto> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref OneofDescriptorProto _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<OneofDescriptorProto> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref OneofDescriptorProto _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ж<OneofDescriptorProto> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OneofOptions> GetOptions(this ж<OneofDescriptorProto> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
}
partial class descriptorpbᴛOneofOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<OneofOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<OneofOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref OneofOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<OneofOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref OneofOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<OneofOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<OneofOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
}
partial class descriptorpbᴛServiceDescriptorProto {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<ServiceDescriptorProto> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceDescriptorProto> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref ServiceDescriptorProto _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<ServiceDescriptorProto> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref ServiceDescriptorProto _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ж<ServiceDescriptorProto> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<MethodDescriptorProto>> GetMethod(this ж<ServiceDescriptorProto> Ꮡx) => descriptorpb_package.GetMethod⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceOptions> GetOptions(this ж<ServiceDescriptorProto> Ꮡx) => descriptorpb_package.GetOptions⁔(Ꮡx);
}
partial class descriptorpbᴛServiceOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<ServiceOptions> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceOptions> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref ServiceOptions _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<ServiceOptions> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref ServiceOptions _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FeatureSet> GetFeatures(this ж<ServiceOptions> Ꮡx) => descriptorpb_package.GetFeatures⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetDeprecated(this ж<ServiceOptions> Ꮡx) => descriptorpb_package.GetDeprecated⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption>> GetUninterpretedOption(this ж<ServiceOptions> Ꮡx) => descriptorpb_package.GetUninterpretedOption⁔(Ꮡx);
}
partial class descriptorpbᴛSourceCodeInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<SourceCodeInfo> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SourceCodeInfo> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref SourceCodeInfo _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<SourceCodeInfo> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref SourceCodeInfo _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<SourceCodeInfo_Location>> GetLocation(this ж<SourceCodeInfo> Ꮡx) => descriptorpb_package.GetLocation⁔(Ꮡx);
}
partial class descriptorpbᴛSourceCodeInfo_Location {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<SourceCodeInfo_Location> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SourceCodeInfo_Location> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref SourceCodeInfo_Location _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<SourceCodeInfo_Location> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref SourceCodeInfo_Location _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int32> GetPath(this ж<SourceCodeInfo_Location> Ꮡx) => descriptorpb_package.GetPath⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int32> GetSpan(this ж<SourceCodeInfo_Location> Ꮡx) => descriptorpb_package.GetSpan⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetLeadingComments(this ж<SourceCodeInfo_Location> Ꮡx) => descriptorpb_package.GetLeadingComments⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetTrailingComments(this ж<SourceCodeInfo_Location> Ꮡx) => descriptorpb_package.GetTrailingComments⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetLeadingDetachedComments(this ж<SourceCodeInfo_Location> Ꮡx) => descriptorpb_package.GetLeadingDetachedComments⁔(Ꮡx);
}
partial class descriptorpbᴛSymbolVisibility {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SymbolVisibility> Enum(this SymbolVisibility x) => descriptorpb_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this SymbolVisibility x) => descriptorpb_package.String⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this SymbolVisibility _) => descriptorpb_package.Descriptor⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType Type(this SymbolVisibility _) => descriptorpb_package.Type⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumNumber Number(this SymbolVisibility x) => descriptorpb_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<SymbolVisibility> Ꮡx, slice<byte> b) => descriptorpb_package.UnmarshalJSON⁔(Ꮡx, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) EnumDescriptor(this SymbolVisibility _) => descriptorpb_package.EnumDescriptor⁔(_);
}
partial class descriptorpbᴛUninterpretedOption {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref UninterpretedOption _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref UninterpretedOption _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<UninterpretedOption_NamePart>> GetName(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.GetName⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetIdentifierValue(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.GetIdentifierValue⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static uint64 GetPositiveIntValue(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.GetPositiveIntValue⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 GetNegativeIntValue(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.GetNegativeIntValue⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static float64 GetDoubleValue(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.GetDoubleValue⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> GetStringValue(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.GetStringValue⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetAggregateValue(this ж<UninterpretedOption> Ꮡx) => descriptorpb_package.GetAggregateValue⁔(Ꮡx);
}
partial class descriptorpbᴛUninterpretedOption_NamePart {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<UninterpretedOption_NamePart> Ꮡx) => descriptorpb_package.Reset⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<UninterpretedOption_NamePart> Ꮡx) => descriptorpb_package.String⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ProtoMessage(this ref UninterpretedOption_NamePart _) => descriptorpb_package.ProtoMessage⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message ProtoReflect(this ж<UninterpretedOption_NamePart> Ꮡx) => descriptorpb_package.ProtoReflect⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, slice<nint>) Descriptor(this ref UninterpretedOption_NamePart _) => descriptorpb_package.Descriptor⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetNamePart(this ж<UninterpretedOption_NamePart> Ꮡx) => descriptorpb_package.GetNamePart⁔(Ꮡx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetIsExtension(this ж<UninterpretedOption_NamePart> Ꮡx) => descriptorpb_package.GetIsExtension⁔(Ꮡx);
}
// </MethodForwarders>
