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
global using protoifaceꓸCheckInitializedInput = go.google.golang.org.protobuf.reflect.protoreflect_package.checkInitializedInputᴛ1;
global using protoifaceꓸCheckInitializedOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.checkInitializedOutputᴛ1;
global using protoifaceꓸEqualInput = go.google.golang.org.protobuf.reflect.protoreflect_package.equalInputᴛ1;
global using protoifaceꓸEqualOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.equalOutputᴛ1;
global using protoifaceꓸMarshalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.marshalInputᴛ1;
global using protoifaceꓸMarshalInputFlags = byte;
global using protoifaceꓸMarshalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.marshalOutputᴛ1;
global using protoifaceꓸMergeInput = go.google.golang.org.protobuf.reflect.protoreflect_package.mergeInputᴛ1;
global using protoifaceꓸMergeOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalOutputᴛ1;
global using protoifaceꓸMethods = go.google.golang.org.protobuf.reflect.protoreflect_package.methodsᴛ1;
global using protoifaceꓸSizeInput = go.google.golang.org.protobuf.reflect.protoreflect_package.sizeInputᴛ1;
global using protoifaceꓸSizeOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.sizeOutputᴛ1;
global using protoifaceꓸSupportFlags = ulong;
global using protoifaceꓸUnmarshalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1;
global using protoifaceꓸUnmarshalInputFlags = byte;
global using protoifaceꓸUnmarshalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalOutputᴛ1;
global using protoifaceꓸUnmarshalOutputFlags = byte;
global using protoreflectꓸExtensionDescriptor = go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor;
global using protoreflectꓸFieldNumber = go.google.golang.org.protobuf.encoding.protowire_package.Number;
using pragma = go.google.golang.org.protobuf.@internal.pragma_package;
using proto = go.google.golang.org.protobuf.proto_package;
using protoiface = go.google.golang.org.protobuf.runtime.protoiface_package;
using protolazy = go.google.golang.org.protobuf.@internal.protolazy_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.@internal.impl_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b50726f746f4d657373616765496e666f2829202a676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f696e7465726e616c2f696d706c2e4d657373616765496e666f7d", "getMessageInfo_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b526573657428297d", "Reset_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b5858585f4d6573736167654e616d65282920737472696e677d", "aberrantDeriveMessageName_type")]
[assembly: GoTypeAlias("ExtensionFields", "go.map<int, go.google.golang.org.protobuf.@internal.impl_package.ExtensionField>")]
[assembly: GoTypeAlias("SizeCache", "int")]
[assembly: GoTypeAlias("UnknownFields", "go.slice<byte>")]
[assembly: GoTypeAlias("WeakFields", "go.map<int, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<ExtensionInfo, go.google.golang.org.protobuf.reflect.protoreflect_package.ExtensionType>(Pointer = true)]
[assembly: GoImplement<MessageInfo, go.google.golang.org.protobuf.reflect.protoreflect_package.MessageType>(Pointer = true)]
[assembly: GoImplement<aberrantMessage, go.google.golang.org.protobuf.reflect.protoreflect_package.Message>]
[assembly: GoImplement<aberrantMessage, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>]
[assembly: GoImplement<aberrantMessageType, go.google.golang.org.protobuf.reflect.protoreflect_package.MessageType>]
[assembly: GoImplement<boolConverter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<bytesConverter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<enumConverter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<errInvalidUTF8, error>]
[assembly: GoImplement<extensionTypeDescriptor, go.google.golang.org.protobuf.reflect.protoreflect_package.ExtensionTypeDescriptor>(Pointer = true)]
[assembly: GoImplement<extensionTypeDescriptor, go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor>]
[assembly: GoImplement<extensionTypeDescriptor, protoreflectꓸExtensionDescriptor>(Promoted = true)]
[assembly: GoImplement<float32Converter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<float64Converter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<go.compress.gzip_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoregistry_package.Types, go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1_Resolver>(Pointer = true)]
[assembly: GoImplement<int32Converter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<int64Converter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<legacyEnumType, go.google.golang.org.protobuf.reflect.protoreflect_package.EnumType>(Pointer = true)]
[assembly: GoImplement<legacyEnumWrapper, go.google.golang.org.protobuf.reflect.protoreflect_package.Enum>(Pointer = true)]
[assembly: GoImplement<legacyEnumWrapper, unwrapper>(Pointer = true)]
[assembly: GoImplement<legacyMessageWrapper, go.google.golang.org.protobuf.runtime.protoiface_package.MessageV1>]
[assembly: GoImplement<listConverter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<listPtrConverter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<listReflect, go.google.golang.org.protobuf.reflect.protoreflect_package.List>(Pointer = true)]
[assembly: GoImplement<mapConverter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<mapEntryType, go.google.golang.org.protobuf.reflect.protoreflect_package.MessageType>]
[assembly: GoImplement<mapReflect, go.google.golang.org.protobuf.reflect.protoreflect_package.Map>(Pointer = true)]
[assembly: GoImplement<messageConverter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<messageIfaceWrapper, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>(Pointer = true)]
[assembly: GoImplement<messageIfaceWrapper, unwrapper>(Pointer = true)]
[assembly: GoImplement<messageReflectWrapper, go.google.golang.org.protobuf.reflect.protoreflect_package.Message>(Pointer = true)]
[assembly: GoImplement<messageReflectWrapper, unwrapper>(Pointer = true)]
[assembly: GoImplement<messageState, go.google.golang.org.protobuf.reflect.protoreflect_package.Message>(Pointer = true)]
[assembly: GoImplement<messageState, unwrapper>(Pointer = true)]
[assembly: GoImplement<placeholderEnumValues, go.google.golang.org.protobuf.reflect.protoreflect_package.EnumValueDescriptors>(Promoted = true)]
[assembly: GoImplement<placeholderEnumValues, go.google.golang.org.protobuf.reflect.protoreflect_package.EnumValueDescriptors>]
[assembly: GoImplement<placeholderExtension, go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor>]
[assembly: GoImplement<presenceList, pvalueList>(Promoted = true)]
[assembly: GoImplement<resolverOnly, go.google.golang.org.protobuf.@internal.filedesc_package.Builder_FileRegistry>]
[assembly: GoImplement<stringConverter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<uint32Converter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
[assembly: GoImplement<uint64Converter, go.google.golang.org.protobuf.@internal.impl_package.Converter>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("google.golang.org/protobuf")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ExtensionInfo))]
[assembly: GoFieldAccess(typeof(MessageInfo))]
[assembly: GoFieldAccess(typeof(atomicNilMessage))]
[assembly: GoFieldAccess(typeof(atomicV1MessageInfo))]
[assembly: GoFieldAccess(typeof(coderFieldInfo))]
[assembly: GoFieldAccess(typeof(extensionFieldInfo))]
[assembly: GoFieldAccess(typeof(fieldInfo))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.Enum))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.EnumL2))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.EnumValue))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.Extension))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.ExtensionL2))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.Field))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.File))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.Message))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.MessageL2))]
[assembly: GoFieldAccess(typeof(go.google.golang.org.protobuf.@internal.filedesc_package.Oneof))]
[assembly: GoFieldAccess(typeof(lazyExtensionValue))]
[assembly: GoFieldAccess(typeof(legacyEnumType))]
[assembly: GoFieldAccess(typeof(listReflect))]
[assembly: GoFieldAccess(typeof(mapConverter))]
[assembly: GoFieldAccess(typeof(mapInfo))]
[assembly: GoFieldAccess(typeof(mapReflect))]
[assembly: GoFieldAccess(typeof(oneofInfo))]
[assembly: GoFieldAccess(typeof(pointerOfIface_ifaceHeader))]
[assembly: GoFieldAccess(typeof(validate_validationState))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/api_export.go", "api_export.cs", "AB0yogACEoKUpLS8gpSktLyClKS0vIKCgpQABhSCgpiClKSkpLTIgpSkpKS0zIKClIKUqoKClIKUqoKClIKUqoKClIKUqoI=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/api_export_opaque.go", "api_export_opaque.cs", "ABAeggACEIaCroaCgoKCAAQQpoKshoKCgoIABBCCpoKmgq6irrKqggACEIKCvIKCgpQ=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/bitmap.go", "bitmap.cs", "AAsagoKCnJyc")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/checkinit.go", "checkinit.cs", "ABIegoKClJSmooKClIKCgqamgoKmgoKCpoKCpoKCgpSUgoKCgoKElJSSuKaCgoKUlIKUgIK2pqKClLKCgpSCgpSCpgAHFoKCgqaCgqaCAAAWgpSCgpSClIKUgoSClIKCpg==", "153-155:1", "", "", "", "153:56,154:9")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_extension.go", "codec_extension.cs", "ABowgoKCAAEQpoKCgrSUAAQQlLSCxgAQKKKClIKCkqaCgpSClKyCrqaClIKCpqKCgoKUgoKCgoKCgoKCgpSCgoKUlIKCgoKCgpSUlJSCgoKYgoKCqqKCgpSUqoKqgqqCgoKUgrSCxJSCgpSCgoKUooKU", "", "", "44=SizeVarint/1/1/2,encoderFuncsForValue/1/1/3")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_field.go", "codec_field.cs", "ABgmgoIAARKCgoKCgoKCgo6CgoKCgoKUooKCgpSUooKUgpSCpqKCgpSCgpSUspKCgpSUkoKClJSigoKUgoKClJSCkoKClMqCgILcgpSUlIKmgqaCgpSmgv6itqKSgoKCkoKUpsKClIKClIKUkoKUgoKmoraCpoKCgoKCgoKClKaygpSCgpS4gpSCgqaCgqaCgqaCgoKmgoK2AAcQgoKmgoKmgoKCtgAHEIKCgILcgpSUlIKmgqaCgpSmgv6ixqKCkoKmsoKUgpS2gqaCgoKCprKClIKClLiClIKCpoKC3IKUlAAIIqKCgoKUpqKCgoKCgoKCgoKUgqamwoKUgoKUgoKCgpSCgoKmooKCgqamgoKCgoKClKaCgoKCgoKCgoKCgoKUgqamsoKUgoKUgriClIKCgqaCgoKCgqaqgoKCgoKClKaCgoKCgoKCgoKCgoKUgqamsoKClIKClIK4gpSCgoKmgoKCgoKmtgAHEIKCgoKCgpSmgoKCgoKCgoKClJSmsoKClIKClIK4gpSCgoK2AAcQgoKC3IKUlAAIIoKCgoKCgpSmgoKCgoKCgoKUlKaygpSCgpSCuIKUgoKCpqKCgoKkpqKCgoKCgoKUlKaigpSCgoKClIKmgoKU", "53-70:1;72-82:2;84-90:3;91-97:4;98-109:5;111-117:6;135-138:1;139-142:2;143-149:3;150-153:4;304-307:1;308-311:2;312-318:3;319-322:4;394-396:1;397-399:2;400-402:3;403-405:4;682-684:1;685-687:2;688-690:3;691-693:4", "", "251=ProtoReflect/1/1/2;413=ProtoReflect/1/1/2;559=asMessage/1/1/2,ProtoReflect/1/1/2;628=Message/1/1/2;701=Message/1/1/2;784=asMessage/1/1/2,ProtoReflect/1/1/2")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_field_opaque.go", "codec_field_opaque.cs", "ABEggoKClJQACBAACBCmoraigoKCgoKCgpSmwoKUgoKUgoKUgoKUgoKmooKClKaigoKUtqLGooKSgqaygpSCgpSCpoKClIKCgpSUAAgQAAgQpqKCgoKUpqKCgoKCgoKCgoKUgqamwoKUgoKUgoKClIKClIKCgqaigoKUgoKCpqaigoKUgoKCuKKCgoKkpqKCgoKCgoKUlKbCgpSCgoKUgoKUgg==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_gen.go", "codec_gen.cs", "ABAkooLIooKCgqiigpSCgoKCgoKClJSClIKCtgAGEqKCgpTKooKClIKCtgAGEqKCyqKCgoKoooKUgoKCgoKCgpSUgpSCgpSSgrYABhCygoK0qKKCgoKUqKKCgoKClIKCgqaClIKCgoKCgoKCgpSUgpSClIKClIKUgoKCgoKCgpSUgpSSgrYABhCigoKUgoKUuKKCgpSCgoKUgoKUtgAGEIKogoKCqKKClIKCgoKCgoKUlIKUgrYABhCigoKClKiCgoKCgpSoooKCgoKUgoKCgoKCgoKUlIKUgpSClIKUgoKCgoKCgpSUgpSCgrYABhCCgoKClIKCgpSogoKCgpSCgoKClIKCgpS2AAYQgqiCgoKoooKUgoKCgoKCgpSUgpSCtgAGEKKCgoKUqIKCgoKClKiigoKCgpSCgoKCgoKCgpSUgpSClIKUgpSCgoKCgoKClJSClIKCtgAGEIKCgoKUgoKClKiCgoKClIKCgoKUgoKClLYABhCigriigoKCqKKClIKCgoKCgoKUlIKUgoK2AAYSooKClLqigoKUgoK2AAYSooK6ooKCgqiigpSCgoKCgoKClJSClIKClIKCtgAGELKCgqSoooKCgpSoooKCgoKUgoKCpoKUgoKCgoKCgoKClJSClIKUgoKUgpSCgoKCgoKClJSClIKCtgAGEKKCgpSCgpS4ooKClIKCgpSCgpS2AAYQgqiCgoKoooKUgoKCgoKCgpSUgpSCtgAGEKKCgoKUqIKCgoKClKiigoKCgpSCgoKCgoKCgpSUgpSClIKUgpSCgoKCgoKClJSClIKCtgAGEIKCgoKUgoKClKiCgoKClIKCgoKUgoKClLYABhCigsiigoKCqKKClIKCgoKCgoKUlIKUgoK2AAYSooKClMqigoKUgoK2AAYSooLKooKCgqiigpSCgoKCgoKClJSClIKClJKCtgAGELKCgrSoooKCgpSoooKCgoKUgoKCpoKUgoKCgoKCgoKClJSClIKUgoKUgpSCgoKCgoKClJSClJKCtgAGEKKCgpSCgpS4ooKClIKCgpSCgpS2AAYQgqiCgoKoooKUgoKCgoKCgpSUgpSCtgAGEKKCgoKUqIKCgoKClKiigoKCgpSCgoKCgoKCgpSUgpSClIKUgpSCgoKCgoKClJSClIKCtgAGEIKCgoKUgoKClKiCgoKClIKCgoKUgoKClLYABhCigriigoKCqKKClIKCgoKCgoKUlIKUgoK2AAYSooKClLqigoKUgoK2AAYSooK6ooKCgqiigpSCgoKCgoKClJSClIKClIKCtgAGELKCgqSoooKCgpSoooKCgoKUgoKCpoKUgoKCgoKCgoKClJSClIKUgoKUgpSCgoKCgoKClJSClIKCtgAGEKKCgpSCgpS4ooKClIKCgpSCgpS2AAYQgqiCgoKoooKUgoKCgoKCgpSUgpSCtgAGEKKCgoKUqIKCgoKClKiigoKCgpSCgoKCgoKCgpSUgpSClIKUgpSCgoKCgoKClJSClIKCtgAGEIKCgoKUgoKClKiCgoKClIKCgoKUgoKClLYABhCigriigoKCqKKClIKCgoKCgoKUlIKUgoK2AAYSooKClLqigoKUgoK2AAYSooK6ooKCgqiigpSCgoKCgoKClJSClIKClIKCtgAGELKCgqSoooKCgpSoooKCgoKUgoKCpoKUgoKCgoKCgoKClJSClIKUgoKUgpSCgoKCgoKClJSClIKCtgAGEKKCgpSCgpS4ooKClIKCgpSCgpS2AAYQgqiCgoKoooKUgoKCgoKCgpSUgpSCtgAGEKKCgoKUqIKCgoKClKiigoKCgpSCgoKCgoKCgpSUgpSClIKUgpSCgoKCgoKClJSClIKCtgAGEIKCgoKUgoKClKiCgoKClIKCgoKUgoKClLYABhCigsiigoKCqKKClIKCgoKCgoKUlIKUgoK2AAYSooKClMqigoKUgoK2AAYSooLKooKCgqiigpSCgoKCgoKClJSClIKClJKCtgAGELKCgrSoooKCgpSoooKCgoKUgoKCpoKUgoKCgoKCgoKClJSClIKUgoKUgpSCgoKCgoKClJSClJKCtgAGEKKCgpSCgpS4ooKClIKCgpSCgpS2AAYQgqiCgoKoooKUgoKCgoKCgpSUgpSCtgAGEKKCgoKUqIKCgoKClKiigoKCgpSCgoKCgoKCgpSUgpSClIKUgpSCgoKCgoKClJSClIKCtgAGEIKCgoKUgoKClKiCgoKClIKCgoKUgoKClLYABhCigriigoKCqKKClIKCgoKCgoKUlIKUgoK2AAYSooKClLqigoKUgoK2AAYSooK6ooKCgqiigpSCgoKCgoKClJSClIKClIKCtgAGELKCgqSoooKCgpSoooKCgoKUgoKCpoKUgoKCgoKCgoKClJSClIKUgoKUgpSCgoKCgoKClJSClIKCtgAGEKKCgpSCgpS4ooKClIKCgpSCgpS2AAYQgqiCgoKoooKUgoKCgoKCgpSUgpSCtgAGEKKCgoKUqIKCgoKClKiigoKCgpSCgoKCgoKCgpSUgpSClIKUgpSCgoKCgoKClJSClIKCtgAGEIKCgoKUgoKClKiCgoKClIKCgoKUgoKClLYABhCkuKKCgoKoooKUgoKUgoK2AAYSooKClLqigoKUgoK2AAYSorqigoKCqKKClIKClIKClIKCtgAGELKCoqiigoKClKiigoKCgpSCgpSCgoKClIKUgoKUgpSCgpSCgrYABhCigoKUgriigoKUgoKCgpS2AAYQgqiCgoKoooKUgoKUgrYABhCigoKogoKCgoKUqKKCgoKClIKCgpSClIKUgpSCgpSCgrYABhCCgoKClIKogoKCgpSCgoKCgpS2AAYQpLiigoKCqKKClIKClIKCtgAGEqKCgpS6ooKClIKCtgAGEqK6ooKCgqiigpSCgpSCgpSCgrYABhCygqKoooKCgpSoooKCgoKUgoKUgoKCgpSClIKClIKUgoKUgoK2AAYQooKClIK4ooKClIKCgoKUtgAGEIKogoKCqKKClIKClIK2AAYQooKCqIKCgoKClKiigoKCgpSCgoKUgpSClIKUgoKUgoK2AAYQgoKCgpSCqIKCgoKUgoKCgoKUtgAGEKS4ooKCgqiigpSCgpSCgrYABhKigoKUuqKCgpSCgrYABhKiuqKCgoKoooKUgoKUgoKUkoK2AAYQsoKiqKKCgoKUqKKCgoKClIKClIKCgoKUgpSCgpSClIKClJKCtgAGEKKCgpSCuKKCgpSCgoKClLYABhCCqIKCgqiigpSCgpSCtgAGEKKCgqiCgoKCgpSoooKCgoKUgoKClIKUgpSClIKClIKCtgAGEIKCgoKUgqiCgoKClIKCgoKClLYABhCkuKKCgoKoooKUgoKUgoK2AAYSooKClLqigoKUgoK2AAYSorqigoKCqKKClIKClIKClIKCtgAGELKCoqiigoKClKiigoKCgpSCgpSCgoKClIKUgoKUgpSCgpSCgrYABhCigoKUgriigoKUgoKCgpS2AAYQgqiCgoKoooKUgoKUgrYABhCigoKogoKCgoKUqKKCgoKClIKCgpSClIKUgpSCgpSCgrYABhCCgoKClIKogoKCgpSCgoKCgpS2AAYQpLiigoKCqKKClIKClIKCtgAGEqKCgpS6ooKClIKCtgAGEqK6ooKCgqiigpSCgpSCgpSCgrYABhCygqKoooKCgpSoooKCgoKUgoKUgoKCgpSClIKClIKUgoKUgoK2AAYQooKClIK4ooKClIKCgoKUtgAGEIKogoKCqKKClIKClIK2AAYQooKCqIKCgoKClKiigoKCgpSCgoKUgpSClIKUgoKUgoK2AAYQgoKCgpSCqIKCgoKUgoKCgoKUtgAGEKS4ooKCgqiigpSCgpSCgrYABhKigoKUuqKCgpSCgrYABhKiuqKCgoKoooKUgoKUgoKUkoK2AAYQsoKiqKKCgoKUqKKCgoKClIKClIKCgoKUgpSCgpSClIKClJKCtgAGEKKCgpSCuKKCgpSCgoKClLYABhCCqIKCgqiigpSCgpSCtgAGEKKCgqiCgoKCgpSoooKCgoKUgoKClIKUgpSClIKClIKCtgAGEIKCgoKUgqiCgoKClIKCgoKClLYABhCigsiigoKCqKKClIKClIKCtgAGEKKCgoKClKiigpSCgpSClIKCtgAGEqKCgpTKooKClIKCtgAGEqKCgpSCgoKUtgAGEqKCyqKCgoKoooKUgoKUgoKUgoK2AAYSooKCgoKUqKKClIKClIKUgoKUgoK2AAYQsoKCtKiigoKClKiigoKUgoKUgoK2AAYQooKCgoKCpqiigpSCgpSClIKCgrYABhCCqIKCgqiigpSCgpSCtgAGEIKCgoKUqKKClIKClIKUgrYABhCigoKClKiCgoKCgpSoooKClIKClIKCtgAGEKKCyKKCgoKoooKUgoKUgoK2AAYQooKCgoKUqKKClIKClIKUgoK2AAYSooKClMqigoKUgoKqooKUgoKUgoK2AAYSooKClIKCgpSoooKUgoKUgpSCgrYABhCygoK0qKKCgoKUqKKCgpSCgpSCgrYABhCigoKCgoKmqKKClIKClIKUgoKCtgAGEIKogoKCqKKClIKClIK2AAYQooKCgpSogoKCgoKUqKKCgpSCgpSCgrYACBQ=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_map.go", "codec_map.cs", "AB04tIKCkpKCgpQACRSCpgAIEIKClIKUuJS0tLSCqAAFEIKClIKCgpKSgpKClIKClKSmooKUgpSCgpSYgoKClIKUgoKUgoKCgpSCtIKCgoKUgrSCgoKUgpSUgoKmooKUgpSCgpSYgoKClIKUgoKUgoKCgpSCtIKUgoKClIKShsaCgoKUgpSUgoKmgoKCgoKSgoKCkoKUgoKUlIKCgoKSgoKSgpSCgoKCgpS4goKUgpSCgoKCgoKmpoKCkpSkpKSkpMaCgoKCgqamgoKCgpSCgoKCuIKCkoK4pqKCgoKUgpSCgriigoKClIKUgoK4ooKCgpSClIKCgoLElA==", "53-55:1;56-58:2;59-69:3;80-82:4;304-319:1", "", "44=Default/1/1/6,Kind/1/1/7")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_message.go", "codec_message.cs", "ADh2ooKCgoKUgpSCgpSCpoKCgoKUgoKClIKCgrSUgoKCmgAIEKam2LSCtIIADRyClIKCpoKClIKUlJiCgoKUlIKCgpSogpKCgriCgoKClIKClIKUgpSCvoKClLyCgoKClJQ=", "104-106:1;107-109:2;110-112:3;113-115:4;116-118:5;158-160:6;179-183:7", "", "133=Number/1/1/1,SizeVarint/1/1/5,newFieldValidationInfo/1/1/8,Cardinality/1/2/9,HasPresence/1/1/9,Cardinality/2/2/10")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_message_opaque.go", "codec_message_opaque.cs", "ABYoooKCgoKClIKCgpSCgpSCgoK0lIKCgpS0goKUxoK0AA0sgpSCpoKUgoKmgoKUgpSUmIKCgpSUgoKClKiCkoKCuIKCgoKUgoKUgpSClII=", "107-109:1;128-132:2", "", "74=Number/1/1/1,SizeVarint/1/1/5,newFieldValidationInfo/1/1/8,Cardinality/1/2/9,Kind/1/2/10,Kind/2/2/11,Cardinality/2/2/12")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_messageset.go", "codec_messageset.cs", "ABIgsoKmgrKCgpSCgoSGgqbGgqamooKmgsiCgoKC3IKClIKCgoKC2oKCgoK4pqKCgpSEhoKCgriigpSCpsKCpoKClIKCsoKCgoKClIKUlIKC", "129-141:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_tables.go", "codec_tables.cs", "ACJKgpSmgpSClILGgsaCxoLGgsaCxoLGgsaCxoLGgsaCxoLGgsaClIKUgpSCxoKUgsak3oKUgpSCxoLGgsaCxoLGgsaCxoLGgsaCxoLGgsaCxoL4pKiUgsaCxoLGgsaCxoLGgsaCxoLGgsaCxoLGgsaCxoKUgpSClILGgpSC+IKUgsaCxoLGgsaCxoLGgsaCxoLGgsaCxoLGgsaCxoKUgsaC+JSCxoLGgsaCxoLGgsaCxoLGgsaCxoLGgsaCxoLGgpSClIKUgsaClIL4qoKUlKSkpKSkpKSkpKSkpKSqpKSk1pSkpKSkpKSkpKSkpKSk1sakpKSkpKSkpKSkpKSkpIKUpKSk1g==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/codec_unsafe.go", "codec_unsafe.cs", "AAkUkpKSkg==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/convert.go", "convert.cs", "ABpqgpSkpMqCgoKCgoKCgoKYgoKCgoKCgoKWgoKElJSUgsaCxoLGgsaCxoLGgsaCxoLIgsakAAcQgoKUlIKUgoKUgpSC7oKClJSClIKClIKUgu6CgpSUgpSCgpSClILugoKUlIKUgoKUgpSC7oKClJSClIKClIKUgu6CgpSUgpSCgpSClILugoKUlIKUgoKUgpSC7oKClJSGgoKUlIKClIKUgu6CgpSClJSClIKClIKUgu6CgoKUlKaCgpSmgqaCgqaCpoKmgu6CpoKClIKClKaClKaCgoKClJSCgpSClKaClKaCgoKClJSClKaCpoKClKaCqoI=", "90-96:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/convert_list.go", "convert_list.cs", "AA0cgpSkpAAHEIKClIKCpoKCgpSmgoKClKaCpoKmggAHEIKClKaCpoKCgpSmgqaCpoIABxCCgpSUgrSClIKUgoKUgoKUgpSClIKUgg==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/convert_map.go", "convert_map.cs", "ABImgoKU7oKClKaCpoKCgpSmgqaCpoIACBKClIKSgpSCkoKClJSCkoKUgpKUgoKUgoKClJSCgoKSkoK4gpSClII=", "", "", "23=Key/1/1/2,MapKey/1/1/2,newSingularConverter/1/2/2,Elem/1/1/3,MapValue/1/1/3,newSingularConverter/2/2/3")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/decode.go", "decode.cs", "ABgmkgAIFoIACRSCpoKCgqaCgpa2AAwcgoKClJTKgoKUAAUWlLKCgpSCpoKClIKUqqSCgpSCgqaChIKCgoKCgpSCgoKUlIKClJSUgoKUgqaCgpSUgoKUgpSCkoKClIKCpoLKgoKCpoKUgoKClIKCxoKClIKClIKCgqaUgpSClIKUgqaygoKCgoKCgpSmgoKUgoKClIKCgsb6goiUgoKUgpSCgqaigpSClIKUgoKmgoKCpoKCpIKUgqQ=", "", "", "37=DiscardUnknown/1/1/3,NoLazyDecoding/1/1/6")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/encode.go", "encode.cs", "ABksgu6CloKCgpSUpqaigoKUiIKmprKCgoKUlIKCpoKCgoKCuIKClJSCgqaCgoKUpoKmgpSUgoKmgoiapqiigoKUlKamooKClIKUhIKEgoK4goKCgoK4goKUlIKClISCgoKUuIKClIKClIKClKaClIKCpoKCpqiIqIimsoKUsoKClISEgqakpqKCppSmgrKChIKCpqSogoKUgoKCgoKEgoKmkoKm", "", "", "27=Deterministic/1/1/2,UseCachedSize/1/1/3")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/enum.go", "enum.cs", "ABEkgpQ=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/equal.go", "equal.cs", "ABAegqyCgpSCpoKClIKCpoKCgpSIgoKUlIKCgpSClIKCtIKCgpSClIKCgraCvoKCgrKCgoKCgpaCgpSmgriEsoSCqIKouKaEgqiCgpSmgqasgoKUgoKCgpSCgpSqgoKUhIKmrIKClIKmgoKCgoKUgoKClIKmgoK4", "163-171:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/extension.go", "extension.cs", "ACSsAaKCgqaClIKUgpSClIKUgpSCgpSmooKUpqKClIKUlIKUgoKUgoKk7oKUgg==", "", "", "", "88:17")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/lazy.go", "lazy.cs", "ABwugoKUqIKCgpSogqiClLTEyIKCgpSUgpSCgoKYgoKCppSmooKChIKCgoKCgpSCgoKUlIKClJSCgoKCgpSCpoKClJSmsoKCgoKUgoKClIKCgqaClIKUgoKUgoKkgpSCpO6igoKCgoKCgoKCgoKIgoKUgoiClK6sgoKCgoSCgoKCgoKUgoKClJSCgpSUlIKClIKmgoKUlIKCgoKUgpSCloKWgoKCgpSCtKS0gpSMgoKCmvyC+oKCpoKSgoKUgoKUgsiCgoKmgpSCgoKUgoLWgoKUgoKUgoKCpoKCgoLcgoKmgpSClIKUhIKClIKClIKUpoKCrIKmlIKUgpSC", "413-417:1", "", "29=Invoke/1/1/5")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/legacy_enum.go", "legacy_enum.cs", "ABIqgoKCgoKUgpSqgoLehICCuIKCuICCpAAIEqKClIKClIIACBKClIKUgpSClIKCgqiCAAQShIKogoKUgoKUlIKClIKClJSClAAFGoSAgriCgoKCmIKCgpyAgqQAAhCCgpSkpLaCgoKmgoKCpg==", "196-205:1")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/legacy_export.go", "legacy_export.cs", "ABYugqqCgpSsgoKCgpSCgpSUgoKUvKSWgoKWgqKWgoKCgoKClIKCgoKUgg==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/legacy_extension.go", "legacy_extension.cs", "ABcogoKCgoSCgoKogoK8gpS4goKogoKogoKmgoKCgoKqpoK4gqiCgoKCgoKUlLS0tLiCgpSWgoKCgoKCgoKCgpaCpoKClIIABxCCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgg==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/legacy_file.go", "legacy_file.cs", "AB5WhICCuIKClIKCpriAgqTugpSClII=", "", "", "47=Build/1/1/3")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/legacy_message.go", "legacy_message.cs", "ABgwgoKClIKsgoKUAAUQhICCuMqCgoKclIKUgqaAgqQABRKClISCqIKClIKCrpKClJSCrIKCgoKCgoKmgsqCgpSClIKUAAYagoKCgpSUhIKsgoKClIKogoKClLSCgtyEgoKAgqSAgqSCgoKC3oCCgoKC+MqCgoCCgoKkgIKCgoKCgoKClIKCgoKCgoKC/uaCgpSCgJKClIKClIKU5qKCgoKClJaCgoKygoKUgpKCgpS6gqTUxoKk1NSCgoKCgoKCgpSCgoKCpoKUgpQAChKCAA4kAAcYgoKCgpSCgpTKgoKCgpSmhIKCgoKqgoKClIKCgpSKlIKClIKClAAGEIKClJSClIKUggAKGoKCgpSCuIKmgpSClIKClJSClIKUgpSClIKClJSClIKUgpSClIKUloKClJSClII=", "113-118:1;114-116:1.1;280-285:1;281-281:1.1;314-320:1;350-354:2", "", "51=legacyLoadMessageDesc/1/1/1;98=Invoke/1/1/5;209=FieldByName/1/2/1,Int/1/2/1,FieldByName/2/2/2,Int/2/2/2;269=Invoke/1/1/5", "", "100:63,101:13,270:67,271:13")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/merge.go", "merge.cs", "ABUkgqiCgoKUgoKUgqaigoKUgqaCgoKCpoKClJSCgpSCgoKUgqaSgqaClKSCgoKClLKCgoKUgoKClIKUkoKmgoKCgsqCpoKmgoKCgpSmgoKCgoKClKaCgoKCgoKUpoKCpqKCgpS0goKClLiigoKCpJS4gqaCgoK4goKC")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/merge_gen.go", "merge_gen.cs", "AAgWgqaCgoK4goKCgriCgoKmgqaCgoK4goKCgriCgoKmgqaCgoK4goKCgriCgoKmgqaCgoK4goKCgriCgoKmgqaCgoK4goKCgriCgoKmgqaCgoK4goKCgriCgoKmgqaCgoK4goKCgriCgoKmgqaCgoK4goKCgriCgoI=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/message.go", "message.cs", "AC1sgoKClIKClKaIgriigoKClIKmgoKUlIKClIKagpSklAADGpKSkgAQKIIADBqCgrSCgsaCgsaCgsa0tIKCgoKmgIKCAAkMgoKAgqSAgqSCgoK4goKCgoKCgoLKpqKCgpSUopSClKKCgqSigoKUxAAKEoKUgpSClIKCgpSUgoKClA==")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/message_opaque.go", "message_opaque.cs", "ABg6hoKClKaigriCppSCgoKCgoKUluS0trS4tLa0tKSCgoLGgoKC2IKCgpKUkriCgoKUpqKCgoKCgoKUgpSUlqaCgoKUgoIAEAaCmIKmgqaClIKClKaCgpSCpoKClAAFEKKCgpSCgoIAEAaClIKmgqaClIKClKaCgpSCgqaCAAUQooKClIKCgoIAEAaClIKUgoSClIKmgoKCgpSCpoKUgpSChIKUgoKUpoKCgoKUgoKClLiCgoKEgpSCpoIABRCCgoKUgoIAEAaClIKClKaCgriClIKClIKUpoKClIKClLiCgpQABRCigoKClIKCgpSCgoKCgpSUAAsGgpSClIKUpKSkpKTYgpaCuoKCgpSmgoKUggAGEqKCgoKCgoIADQaClKaCpoKUgoKEgpSCpoKClIKmgoKChIKUgoKmAA8sgoKUgoKsgoKCgoKCgpSCpoKUpoKCpoKmgqaC", "123-131:1;147-155:1;156-159:2;160-169:3;170-177:4;178-184:5;185-187:6;201-207:1;208-211:2;212-221:3;222-230:4;231-234:5;235-237:6;252-267:1;268-277:2;278-296:3;297-311:4;312-327:5;328-330:6;343-352:1;353-358:2;359-371:3;372-383:4;384-390:5;391-393:6;419-441:1;442-449:2;452-468:3;469-471:4;484-489:1;490-493:2;494-507:3;508-515:4;516-531:5;532-534:6;535-537:7", "", "37=makeStructInfo/1/1/1", "45:17")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/message_opaque_gen.go", "message_opaque_gen.cs", "AAwegoKClISSgpSCppSCgpSCtoKClIK2goKUgraCgpSCtoKClIK2goKUgraCgpSCtoKCgpSCgpSClKaCgpSCgpS2goKClIKmgoKUgrY=", "22-28:1;32-38:2;40-46:3;48-54:4;56-62:5;64-70:6;72-78:7;80-86:8;89-101:9;103-112:10;115-121:11;123-129:12")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/message_reflect.go", "message_reflect.cs", "AB1SooKCggACEoKCgoKCgoKCgpSClLTEtLS0tLaCgoLGgoKC2IKCgpKUkrqCgriiloKClJSCgpTIgoKUgoKUlIKClIKClMaGgoL8goKSgpSCpqqCgoKCgoKCgoKUgpS0gsaClLSClIKotIKCxoK0gpSCgpQACQ6igrKCgoKUgsqygpSigpSElJSkpJSCpKKCoqaUgoKClLS0tLSCpoKUgoKkgoKUopSCggALbIIACiSCgoKcooKUgoKUpoKWgoKClIKCpoKUgrqCgoKUlIKCkpSUpoKUlIKUgoKUlA==", "118-123:1;124-129:2;132-141:3;142-151:4;153-155:5;156-160:6;166-172:1;174-176:2")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/message_reflect_field.go", "message_reflect_field.cs", "ABo4iLy8pqamgpTKgoKClIKUgpSCloIAEg6ClIKClKaChpSmgpSCgpSCpoKClIKmgpSCgpSCgpQABhaCgoKUloIAEAaClIKmgqaClIKClKaCgoKUpoKClAAFEIKCgpSWggAQBoKUgqaCpoKUgoKUpoKCgpSmggAGEpKWgoKCgoKCiJSCpoKWgpSmAAsGgpSClIKUpKSkpKTYgrqCgoKUlIKCgpQABxSCgpaCABIGgpSCgpSmgqaClIKmgoKCuIKClAALIIKCgoKCkoKUgoKUpoKCooKUgoKUgoKUpg==", "34-36:1;37-39:2;40-42:3;43-45:4;46-48:5;49-51:6;52-57:7;83-92:1;93-101:2;102-112:3;113-120:4;121-134:5;135-137:6;138-140:7;155-161:1;162-165:2;166-175:3;176-183:4;184-190:5;191-193:6;208-214:1;215-218:2;219-228:3;229-236:4;237-240:5;241-243:6;280-302:1;303-306:2;309-325:3;326-328:4;340-349:1;350-353:2;354-360:3;361-367:4;368-374:5;375-377:6;378-380:7;394-403:1;407-420:2")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/message_reflect_field_gen.go", "message_reflect_field_gen.cs", "AAwegoKClIKEkoKUgoKUppSCgpSCgpS2goKUgoKUtoKClIKClLaCgpSCgpS2goKUgoKUtoKClIKClLaCgpSCgpS2goKClIKClIKUpoKClIKClLaCgoKUgoKUpoKClIKClLamgoKEkoKUgqaUgoKUgraCgpSCtoKClIK2goKUgraCgpSCtoKClIK2goKUgraCgoKUgoKUpoKClIK2goKClIKmgoKUgrY=", "23-32:1;36-45:2;47-56:3;58-67:4;69-78:5;80-89:6;91-100:7;102-111:8;114-126:9;128-137:10;140-149:11;151-160:12;169-175:1;179-185:2;187-193:3;195-201:4;203-209:5;211-217:6;219-225:7;227-233:8;236-245:9;247-253:10;256-262:11;264-270:12")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/message_reflect_gen.go", "message_reflect_gen.cs", "AA8cgpSClIKUgpSClIKCggACEIKmgoKCgpSCotiCgqLalIKCgoKUpoKCgoKUpoKCgoKUpoKCgoKUpoKCgoKUpoKCgoKUpoKCgpKUlIKCgpSCgoKUgqaClIKUgpSigpSUgpSCgoIAAhCCpoKCgoKUgqLYgoKi2pSCgoKClKaCgoKClKaCgoKClKaCgoKClKaCgoKClKaCgoKClKaCgoKSlJSCgoKUgoKClII=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/pointer_unsafe.go", "pointer_unsafe.cs", "ABUygqgACRiCqIL4ogACEIKqgoKUqoKqhKaCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgqaCpoKshqiCqIKmgoKCgoKmgoKCgoKmgqaCpoKCgoKCpoKmgsyElISUgoKClJSClILqgoKUgoI=")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/pointer_unsafe_opaque.go", "pointer_unsafe_opaque.cs", "AAwYgqaCpoKmgoKU6oKmgoKU")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/presence.go", "presence.cs", "ABIqop6CqIKogqqCqIIAAhCCgpQAAhCygoKCgpSogoKCgoKCgqYABxqCiIKmgpSCAAccgoiC")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/impl/validate.go", "validate.cs", "ACRcgpSkpKQABBCigoKUgpSClMqClAAZRoKClJSCgILWgoCC1oL4tIqCgqamgoKUlJSEpoLGlISmgsaCgsaktLQACQiClILGlIKCxoL4lIK0grSCgsaktLS0AAkIAAsGsoIAABSCuIKClIKUgoKCgoKEgoKCgoKClIKCgpSUgoCClKSUgoKUlIKUlLSCguaU5oKClJSCggABFIKClILGiIKUtLS0tLSCuJSClLS0tLS0tLS0tLS2lLS0tLS0tLS0tLS2tIKCgoKCgpSCgoKUlIKUgoKkgpSCpIKU7oaCpoKmgoKClLiCuIK2guiClLSClLSUgpSCyoKUtIKClIKUtKSCgpTKhoKmguaCgpTmtoKUgpSCgoKUgriClLqClLSCgpQ=")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.@internal;

using static global::go.google.golang.org.protobuf.@internal.impl_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using protolazy = global::go.google.golang.org.protobuf.@internal.protolazy_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using reflect = global::go.reflect_package;
using ꓸꓸꓸany = variadic<any>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("impl", ImportPath = "google.golang.org/protobuf/internal/impl")]
public static partial class impl_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface Reset_type {}
    internal partial interface aberrantDeriveMessageName_type {}
    internal partial interface enumV1 {}
    internal partial interface getMessageInfo_type {}
    internal partial interface legacyMarshaler {}
    internal partial interface legacyMerger {}
    internal partial interface legacyUnmarshaler {}
    internal partial interface messageV1 {}
    internal partial interface pvalueList {}
    internal partial interface unwrapper {}
    internal partial struct aberrantMessage {}
    internal partial struct aberrantMessageType {}
    [GoBoxViews] internal partial struct atomicNilMessage {}
    [GoBoxViews] internal partial struct atomicV1MessageInfo {}
    internal partial struct boolConverter {}
    internal partial struct bytesConverter {}
    internal partial struct coderFieldInfo {}
    internal partial struct coderMessageInfo {}
    internal partial struct enumConverter {}
    internal partial struct errInvalidUTF8 {}
    internal partial struct extensionFieldInfo {}
    internal partial struct extensionMap {}
    internal partial struct extensionTypeDescriptor {}
    internal partial struct fieldInfo {}
    [GoBoxViews] [GoValueClone("a")] internal partial struct findPointerToRaceDetectData_template {}
    internal partial struct float32Converter {}
    internal partial struct float64Converter {}
    internal partial struct int32Converter {}
    internal partial struct int64Converter {}
    [GoBoxViews] internal partial struct lazyExtensionValue {}
    [GoBoxViews] internal partial struct legacyEnumType {}
    internal partial struct legacyEnumWrapper {}
    internal partial struct legacyMessageWrapper {}
    internal partial struct listConverter {}
    internal partial struct listPtrConverter {}
    internal partial struct listReflect {}
    internal partial struct mapConverter {}
    internal partial struct mapEntryType {}
    internal partial struct mapInfo {}
    internal partial struct mapReflect {}
    internal partial struct marshalOptions {}
    internal partial struct mergeOptions {}
    internal partial struct messageConverter {}
    internal partial struct messageDataType {}
    internal partial struct messageIfaceWrapper {}
    internal partial struct messageReflectWrapper {}
    internal partial struct offset {}
    internal partial struct oneofInfo {}
    internal partial struct opaqueStructInfo {}
    internal partial struct placeholderEnumValues {}
    internal partial struct placeholderExtension {}
    internal partial struct pointer {}
    internal partial struct pointerCoderFuncs {}
    [GoLocalName("ifaceHeader")] internal partial struct pointerOfIface_ifaceHeader {}
    internal partial struct presence {}
    internal partial struct presenceList {}
    internal partial struct presenceSize {}
    internal partial struct reflectMessageInfo {}
    internal partial struct resolverOnly {}
    internal partial struct stringConverter {}
    internal partial struct structInfo {}
    [GoBoxViews] [GoValueClone("a")] internal partial struct toRaceDetectData_template {}
    internal partial struct uint32Converter {}
    internal partial struct uint64Converter {}
    internal partial struct unmarshalOptions {}
    internal partial struct unmarshalOutput {}
    [GoLocalName("lazyAction")] internal partial struct unmarshalPointerLazy_lazyAction {}
    [GoLocalName("validationState")] internal partial struct validate_validationState {}
    internal partial struct validationInfo {}
    internal partial struct validationType {}
    internal partial struct valueCoderFuncs {}
    public partial interface Converter {}
    public partial struct EnumInfo {}
    public partial struct Export {}
    public partial struct ExtensionField {}
    [GoBoxViews] public partial struct ExtensionInfo {}
    [GoBoxViews] public partial struct MessageInfo {}
    public partial struct MessageState {}
    public partial struct Pointer {}
    public partial struct RaceDetectHookData {}
    public partial struct ValidationStatus {}
    [GoBoxViews] public partial struct messageState {}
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
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸgzip() => builtin.initPackage(typeof(compress.gzip_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(global::go.encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(global::go.encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸencodingꓸprototext() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.encoding.prototext_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸencodingꓸprotowire() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.encoding.protowire_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸdescopts() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.descopts_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸdetrand() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.detrand_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸencodingꓸmessageset() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.encoding.messageset_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸencodingꓸtag() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.encoding.tag_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸerrors() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸfiledesc() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.filedesc_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸgenid() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.genid_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸorder() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.order_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸpragma() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.pragma_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸprotolazy() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.protolazy_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸstrs() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.strs_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸproto() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoregistry() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoregistry_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸruntimeꓸprotoiface() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.runtime.protoiface_package));
    [GoInit] internal static void initᴛᴛimportꓸhashꓸcrc32() => builtin.initPackage(typeof(hash.crc32_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(global::go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(global::go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(impl_package.EnumInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛEnumInfo;
[GoMethodHost(typeof(impl_package.Export)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛExport;
[GoMethodHost(typeof(impl_package.ExtensionField)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛExtensionField;
[GoMethodHost(typeof(impl_package.ExtensionInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛExtensionInfo;
[GoMethodHost(typeof(impl_package.MessageInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛMessageInfo;
[GoMethodHost(typeof(impl_package.ValidationStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛValidationStatus;
[GoMethodHost(typeof(impl_package.aberrantMessage)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛaberrantMessage;
[GoMethodHost(typeof(impl_package.aberrantMessageType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛaberrantMessageType;
[GoMethodHost(typeof(impl_package.atomicNilMessage)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛatomicNilMessage;
[GoMethodHost(typeof(impl_package.atomicV1MessageInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛatomicV1MessageInfo;
[GoMethodHost(typeof(impl_package.boolConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛboolConverter;
[GoMethodHost(typeof(impl_package.bytesConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛbytesConverter;
[GoMethodHost(typeof(impl_package.enumConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛenumConverter;
[GoMethodHost(typeof(impl_package.errInvalidUTF8)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛerrInvalidUTF8;
[GoMethodHost(typeof(impl_package.extensionMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛextensionMap;
[GoMethodHost(typeof(impl_package.extensionTypeDescriptor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛextensionTypeDescriptor;
[GoMethodHost(typeof(impl_package.float32Converter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛfloat32Converter;
[GoMethodHost(typeof(impl_package.float64Converter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛfloat64Converter;
[GoMethodHost(typeof(impl_package.int32Converter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛint32Converter;
[GoMethodHost(typeof(impl_package.int64Converter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛint64Converter;
[GoMethodHost(typeof(impl_package.legacyEnumType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛlegacyEnumType;
[GoMethodHost(typeof(impl_package.legacyEnumWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛlegacyEnumWrapper;
[GoMethodHost(typeof(impl_package.legacyMessageWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛlegacyMessageWrapper;
[GoMethodHost(typeof(impl_package.listConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛlistConverter;
[GoMethodHost(typeof(impl_package.listPtrConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛlistPtrConverter;
[GoMethodHost(typeof(impl_package.listReflect)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛlistReflect;
[GoMethodHost(typeof(impl_package.mapConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmapConverter;
[GoMethodHost(typeof(impl_package.mapEntryType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmapEntryType;
[GoMethodHost(typeof(impl_package.mapReflect)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmapReflect;
[GoMethodHost(typeof(impl_package.marshalOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmarshalOptions;
[GoMethodHost(typeof(impl_package.mergeOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmergeOptions;
[GoMethodHost(typeof(impl_package.messageConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmessageConverter;
[GoMethodHost(typeof(impl_package.messageIfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmessageIfaceWrapper;
[GoMethodHost(typeof(impl_package.messageReflectWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmessageReflectWrapper;
[GoMethodHost(typeof(impl_package.messageState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛmessageState;
[GoMethodHost(typeof(impl_package.offset)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛoffset;
[GoMethodHost(typeof(impl_package.placeholderEnumValues)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛplaceholderEnumValues;
[GoMethodHost(typeof(impl_package.placeholderExtension)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛplaceholderExtension;
[GoMethodHost(typeof(impl_package.pointer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛpointer;
[GoMethodHost(typeof(impl_package.presence)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛpresence;
[GoMethodHost(typeof(impl_package.presenceList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛpresenceList;
[GoMethodHost(typeof(impl_package.resolverOnly)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛresolverOnly;
[GoMethodHost(typeof(impl_package.stringConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛstringConverter;
[GoMethodHost(typeof(impl_package.uint32Converter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛuint32Converter;
[GoMethodHost(typeof(impl_package.uint64Converter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛuint64Converter;
[GoMethodHost(typeof(impl_package.unmarshalOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class implᴛunmarshalOptions;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class implᴛEnumInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Enum New(this ref EnumInfo t, protoreflect.EnumNumber n) => impl_package.New⁔(ref t, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor Descriptor(this ref EnumInfo t) => impl_package.Descriptor⁔(ref t);
}
partial class implᴛExport {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error NewError(this Export _, @string f, params ꓸꓸꓸany xʗp) => impl_package.NewError⁔(_, f, xʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Enum EnumOf(this Export _, @enum e) => impl_package.EnumOf⁔(_, e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumDescriptor EnumDescriptorOf(this Export _, @enum e) => impl_package.EnumDescriptorOf⁔(_, e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.EnumType EnumTypeOf(this Export _, @enum e) => impl_package.EnumTypeOf⁔(_, e);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string EnumStringOf(this Export _, protoreflect.EnumDescriptor ed, protoreflect.EnumNumber n) => impl_package.EnumStringOf⁔(_, ed, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoiface.MessageV1 ProtoMessageV1Of(this Export _, message m) => impl_package.ProtoMessageV1Of⁔(_, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.ProtoMessage protoMessageV2Of(this Export _, message m) => impl_package.protoMessageV2Of⁔(_, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.ProtoMessage ProtoMessageV2Of(this Export _, message m) => impl_package.ProtoMessageV2Of⁔(_, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Message MessageOf(this Export _, message m) => impl_package.MessageOf⁔(_, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.MessageDescriptor MessageDescriptorOf(this Export _, message m) => impl_package.MessageDescriptorOf⁔(_, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.MessageType MessageTypeOf(this Export _, message m) => impl_package.MessageTypeOf⁔(_, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string MessageStringOf(this Export _, protoreflect.ProtoMessage m) => impl_package.MessageStringOf⁔(_, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void UnmarshalField(this Export _, any msg, int32 fieldNum) => impl_package.UnmarshalField⁔(_, msg, fieldNum);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Present(this Export _, ж<uint32> Ꮡpart, uint32 num) => impl_package.Present⁔(_, Ꮡpart, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetPresent(this Export _, ж<uint32> Ꮡpart, uint32 num, uint32 size) => impl_package.SetPresent⁔(_, Ꮡpart, num, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetPresentNonAtomic(this Export _, ж<uint32> Ꮡpart, uint32 num, uint32 size) => impl_package.SetPresentNonAtomic⁔(_, Ꮡpart, num, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ClearPresent(this Export _, ж<uint32> Ꮡpart, uint32 num) => impl_package.ClearPresent⁔(_, Ꮡpart, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AtomicCheckPointerIsNil(this Export _, any ptrʗp) => impl_package.AtomicCheckPointerIsNil⁔(_, ptrʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AtomicSetPointer(this Export _, any dstPtrʗp, any valPtrʗp) => impl_package.AtomicSetPointer⁔(_, dstPtrʗp, valPtrʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AtomicLoadPointer(this Export _, Pointer ptr, Pointer dst) => impl_package.AtomicLoadPointer⁔(_, ptr, dst);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AtomicInitializePointer(this Export _, Pointer ptr, Pointer dst) => impl_package.AtomicInitializePointer⁔(_, ptr, dst);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string MessageFieldStringOf(this Export _, protoreflect.MessageDescriptor md, protowire.Number n) => impl_package.MessageFieldStringOf⁔(_, md, n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string LegacyEnumName(this Export _, protoreflect.EnumDescriptor ed) => impl_package.LegacyEnumName⁔(_, ed);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.MessageType LegacyMessageTypeOf(this Export _, protoiface.MessageV1 m, protoreflect.FullName name) => impl_package.LegacyMessageTypeOf⁔(_, m, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (protoreflect.EnumNumber, error) UnmarshalJSONEnum(this Export _, protoreflect.EnumDescriptor ed, slice<byte> b) => impl_package.UnmarshalJSONEnum⁔(_, ed, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> /*out*/ CompressGZIP(this Export _, slice<byte> @in) => impl_package.CompressGZIP⁔(_, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<messageState> MessageStateOf(this Export _, Pointer p) => impl_package.MessageStateOf⁔(_, p);
}
partial class implᴛExtensionField {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void appendLazyBytes(this ref ExtensionField f, protoreflect.ExtensionType xt, ж<extensionFieldInfo> Ꮡxi, protowire.Number num, protowire.Type wtyp, slice<byte> b) => impl_package.appendLazyBytes⁔(ref f, xt, Ꮡxi, num, wtyp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canLazy(this ref ExtensionField f, protoreflect.ExtensionType xt) => impl_package.canLazy⁔(ref f, xt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isUnexpandedLazy(this ref ExtensionField f) => impl_package.isUnexpandedLazy⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> lazyBuffer(this ж<ExtensionField> Ꮡf) => impl_package.lazyBuffer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void lazyInit(this ж<ExtensionField> Ꮡf) => impl_package.lazyInit⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Set(this ref ExtensionField f, protoreflect.ExtensionType t, protoreflect.Value v) => impl_package.Set⁔(ref f, t, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Value Value(this ж<ExtensionField> Ꮡf) => impl_package.Value⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.ExtensionType Type(this ExtensionField f) => impl_package.Type⁔(f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSet(this ExtensionField f) => impl_package.IsSet⁔(f);
}
partial class implᴛExtensionInfo {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Value New(this ж<ExtensionInfo> Ꮡxi) => impl_package.New⁔(Ꮡxi);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Value Zero(this ж<ExtensionInfo> Ꮡxi) => impl_package.Zero⁔(Ꮡxi);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Value ValueOf(this ж<ExtensionInfo> Ꮡxi, any v) => impl_package.ValueOf⁔(Ꮡxi, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static any InterfaceOf(this ж<ExtensionInfo> Ꮡxi, protoreflect.Value v) => impl_package.InterfaceOf⁔(Ꮡxi, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool IsValidValue(this ж<ExtensionInfo> Ꮡxi, protoreflect.Value v) => impl_package.IsValidValue⁔(Ꮡxi, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool IsValidInterface(this ж<ExtensionInfo> Ꮡxi, any v) => impl_package.IsValidInterface⁔(Ꮡxi, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.ExtensionTypeDescriptor TypeDescriptor(this ж<ExtensionInfo> Ꮡxi) => impl_package.TypeDescriptor⁔(Ꮡxi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Converter lazyInit(this ж<ExtensionInfo> Ꮡxi) => impl_package.lazyInit⁔(Ꮡxi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void lazyInitSlow(this ж<ExtensionInfo> Ꮡxi) => impl_package.lazyInitSlow⁔(Ꮡxi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initToLegacy(this ref ExtensionInfo xi) => impl_package.initToLegacy⁔(ref xi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initFromLegacy(this ж<ExtensionInfo> Ꮡxi) => impl_package.initFromLegacy⁔(Ꮡxi);
}
partial class implᴛMessageInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (protoifaceꓸCheckInitializedOutput, error) checkInitialized(this ж<MessageInfo> Ꮡmi, protoifaceꓸCheckInitializedInput @in) => impl_package.checkInitialized⁔(Ꮡmi, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error checkInitializedPointer(this ж<MessageInfo> Ꮡmi, pointer p) => impl_package.checkInitializedPointer⁔(Ꮡmi, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error isInitExtensions(this ref MessageInfo mi, ж<map<int32, ExtensionField>> Ꮡext) => impl_package.isInitExtensions⁔(ref mi, Ꮡext);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initOneofFieldCoders(this ref MessageInfo mi, protoreflect.OneofDescriptor od, structInfo si) => impl_package.initOneofFieldCoders⁔(ref mi, od, si);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void makeCoderMethods(this ж<MessageInfo> Ꮡmi, reflect.Type t, structInfo si) => impl_package.makeCoderMethods⁔(Ꮡmi, t, si);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<byte>> getUnknownBytes(this ref MessageInfo mi, pointer p) => impl_package.getUnknownBytes⁔(ref mi, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<byte>> mutableUnknownBytes(this ref MessageInfo mi, pointer p) => impl_package.mutableUnknownBytes⁔(ref mi, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void makeOpaqueCoderMethods(this ж<MessageInfo> Ꮡmi, reflect.Type t, opaqueStructInfo si) => impl_package.makeOpaqueCoderMethods⁔(Ꮡmi, t, si);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (protoifaceꓸUnmarshalOutput, error) unmarshal(this ж<MessageInfo> Ꮡmi, protoifaceꓸUnmarshalInput @in) => impl_package.unmarshal⁔(Ꮡmi, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (unmarshalOutput @out, error err) unmarshalPointer(this ж<MessageInfo> Ꮡmi, slice<byte> b, pointer p, protowire.Number groupTag, unmarshalOptions opts) => impl_package.unmarshalPointer⁔(Ꮡmi, b, p, groupTag, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (unmarshalOutput @out, error err) unmarshalPointerEager(this ref MessageInfo mi, slice<byte> b, pointer p, protowire.Number groupTag, unmarshalOptions opts) => impl_package.unmarshalPointerEager⁔(ref mi, b, p, groupTag, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (unmarshalOutput @out, error err) unmarshalExtension(this ref MessageInfo mi, slice<byte> b, protowire.Number num, protowire.Type wtyp, map<int32, ExtensionField> exts, unmarshalOptions opts) => impl_package.unmarshalExtension⁔(ref mi, b, num, wtyp, exts, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoifaceꓸSizeOutput size(this ж<MessageInfo> Ꮡmi, protoifaceꓸSizeInput @in) => impl_package.size⁔(Ꮡmi, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*size*/ sizePointer(this ж<MessageInfo> Ꮡmi, pointer p, marshalOptions opts) => impl_package.sizePointer⁔(Ꮡmi, p, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*size*/ sizePointerSlow(this ж<MessageInfo> Ꮡmi, pointer p, marshalOptions opts) => impl_package.sizePointerSlow⁔(Ꮡmi, p, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (protoifaceꓸMarshalOutput @out, error err) marshal(this ж<MessageInfo> Ꮡmi, protoifaceꓸMarshalInput @in) => impl_package.marshal⁔(Ꮡmi, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) marshalAppendPointer(this ж<MessageInfo> Ꮡmi, slice<byte> b, pointer p, marshalOptions opts) => impl_package.marshalAppendPointer⁔(Ꮡmi, b, p, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*n*/ sizeExtensions(this ref MessageInfo mi, ж<map<int32, ExtensionField>> Ꮡext, marshalOptions opts) => impl_package.sizeExtensions⁔(ref mi, Ꮡext, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) appendExtensions(this ref MessageInfo mi, slice<byte> b, ж<map<int32, ExtensionField>> Ꮡext, marshalOptions opts) => impl_package.appendExtensions⁔(ref mi, b, Ꮡext, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void lazyUnmarshal(this ref MessageInfo mi, pointer p, protowire.Number num) => impl_package.lazyUnmarshal⁔(ref mi, p, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalField(this ref MessageInfo mi, slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, ж<protolazy.XXX_lazyUnmarshalInfo> ᏑlazyInfo, protoifaceꓸUnmarshalInputFlags flags) => impl_package.unmarshalField⁔(ref mi, b, p, Ꮡf, ᏑlazyInfo, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (unmarshalOutput @out, ValidationStatus) skipField(this ref MessageInfo mi, slice<byte> b, ж<coderFieldInfo> Ꮡf, protowire.Type wtyp, unmarshalOptions opts) => impl_package.skipField⁔(ref mi, b, Ꮡf, wtyp, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (unmarshalOutput @out, error err) unmarshalPointerLazy(this ref MessageInfo mi, slice<byte> b, pointer p, protowire.Number groupTag, unmarshalOptions opts) => impl_package.unmarshalPointerLazy⁔(ref mi, b, p, groupTag, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoifaceꓸMergeOutput merge(this ж<MessageInfo> Ꮡmi, protoifaceꓸMergeInput @in) => impl_package.merge⁔(Ꮡmi, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void mergePointer(this ж<MessageInfo> Ꮡmi, pointer dst, pointer src, mergeOptions opts) => impl_package.mergePointer⁔(Ꮡmi, dst, src, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void init(this ж<MessageInfo> Ꮡmi) => impl_package.init⁔(Ꮡmi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initOnce(this ж<MessageInfo> Ꮡmi) => impl_package.initOnce⁔(Ꮡmi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (pointer p, bool ok) getPointer(this ж<MessageInfo> Ꮡmi, protoreflect.Message m) => impl_package.getPointer⁔(Ꮡmi, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static structInfo makeStructInfo(this ref MessageInfo mi, reflect.Type t) => impl_package.makeStructInfo⁔(ref mi, t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Message New(this ж<MessageInfo> Ꮡmi) => impl_package.New⁔(Ꮡmi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message Zero(this ж<MessageInfo> Ꮡmi) => impl_package.Zero⁔(Ꮡmi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.MessageDescriptor Descriptor(this ref MessageInfo mi) => impl_package.Descriptor⁔(ref mi);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.EnumType Enum(this ж<MessageInfo> Ꮡmi, nint i) => impl_package.Enum⁔(Ꮡmi, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.MessageType Message(this ж<MessageInfo> Ꮡmi, nint i) => impl_package.Message⁔(Ꮡmi, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fieldInfo fieldInfoForMapOpaque(this ref MessageInfo mi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) => impl_package.fieldInfoForMapOpaque⁔(ref mi, si, fd, fs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fieldInfo fieldInfoForScalarListOpaque(this ж<MessageInfo> Ꮡmi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) => impl_package.fieldInfoForScalarListOpaque⁔(Ꮡmi, si, fd, fs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fieldInfo fieldInfoForMessageListOpaque(this ж<MessageInfo> Ꮡmi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) => impl_package.fieldInfoForMessageListOpaque⁔(Ꮡmi, si, fd, fs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fieldInfo fieldInfoForMessageListOpaqueNoPresence(this ref MessageInfo mi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) => impl_package.fieldInfoForMessageListOpaqueNoPresence⁔(ref mi, si, fd, fs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fieldInfo fieldInfoForScalarOpaque(this ж<MessageInfo> Ꮡmi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) => impl_package.fieldInfoForScalarOpaque⁔(Ꮡmi, si, fd, fs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fieldInfo fieldInfoForMessageOpaque(this ж<MessageInfo> Ꮡmi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) => impl_package.fieldInfoForMessageOpaque⁔(Ꮡmi, si, fd, fs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setPresent(this ref MessageInfo mi, pointer p, uint32 index) => impl_package.setPresent⁔(ref mi, p, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void clearPresent(this ref MessageInfo mi, pointer p, uint32 index) => impl_package.clearPresent⁔(ref mi, p, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool present(this ref MessageInfo mi, pointer p, uint32 index) => impl_package.present⁔(ref mi, p, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void makeReflectFuncs(this ж<MessageInfo> Ꮡmi, reflect.Type t, structInfo si) => impl_package.makeReflectFuncs⁔(Ꮡmi, t, si);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void makeKnownFieldsFunc(this ref MessageInfo mi, structInfo si) => impl_package.makeKnownFieldsFunc⁔(ref mi, si);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void makeUnknownFieldsFunc(this ж<MessageInfo> Ꮡmi, reflect.Type t, structInfo si) => impl_package.makeUnknownFieldsFunc⁔(Ꮡmi, t, si);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void makeExtensionFieldsFunc(this ref MessageInfo mi, reflect.Type t, structInfo si) => impl_package.makeExtensionFieldsFunc⁔(ref mi, t, si);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void makeFieldTypes(this ref MessageInfo mi, structInfo si) => impl_package.makeFieldTypes⁔(ref mi, si);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.Message MessageOf(this ж<MessageInfo> Ꮡmi, any m) => impl_package.MessageOf⁔(Ꮡmi, m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<fieldInfo>, protoreflect.ExtensionTypeDescriptor) checkField(this ref MessageInfo mi, protoreflect.FieldDescriptor fd) => impl_package.checkField⁔(ref mi, fd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (unmarshalOutput @out, ValidationStatus result) validate(this ж<MessageInfo> Ꮡmi, slice<byte> b, protowire.Number groupTag, unmarshalOptions opts) => impl_package.validate⁔(Ꮡmi, b, groupTag, opts);
}
partial class implᴛValidationStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ValidationStatus v) => impl_package.String⁔(v);
}
partial class implᴛaberrantMessage {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Reset(this aberrantMessage m) => impl_package.Reset⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Message ProtoReflect(this aberrantMessage m) => impl_package.ProtoReflect⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageDescriptor Descriptor(this aberrantMessage m) => impl_package.Descriptor⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageType Type(this aberrantMessage m) => impl_package.Type⁔(m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Message New(this aberrantMessage m) => impl_package.New⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.ProtoMessage Interface(this aberrantMessage m) => impl_package.Interface⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Range(this aberrantMessage m, Func<protoreflect.FieldDescriptor, protoreflect.Value, bool> f) => impl_package.Range⁔(m, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Has(this aberrantMessage m, protoreflect.FieldDescriptor _) => impl_package.Has⁔(m, _);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Clear(this aberrantMessage m, protoreflect.FieldDescriptor _) => impl_package.Clear⁔(m, _);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Get(this aberrantMessage m, protoreflect.FieldDescriptor fd) => impl_package.Get⁔(m, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Set(this aberrantMessage m, protoreflect.FieldDescriptor _Δp1, protoreflect.Value _Δp2) => impl_package.Set⁔(m, _Δp1, _Δp2);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Mutable(this aberrantMessage m, protoreflect.FieldDescriptor _) => impl_package.Mutable⁔(m, _);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value NewField(this aberrantMessage m, protoreflect.FieldDescriptor _) => impl_package.NewField⁔(m, _);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.FieldDescriptor WhichOneof(this aberrantMessage m, protoreflect.OneofDescriptor _) => impl_package.WhichOneof⁔(m, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.RawFields GetUnknown(this aberrantMessage m) => impl_package.GetUnknown⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetUnknown(this aberrantMessage m, protoreflect.RawFields _) => impl_package.SetUnknown⁔(m, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValid(this aberrantMessage m) => impl_package.IsValid⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<protoifaceꓸMethods> ProtoMethods(this aberrantMessage m) => impl_package.ProtoMethods⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any protoUnwrap(this aberrantMessage m) => impl_package.protoUnwrap⁔(m);
}
partial class implᴛaberrantMessageType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Message New(this aberrantMessageType mt) => impl_package.New⁔(mt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Message Zero(this aberrantMessageType mt) => impl_package.Zero⁔(mt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Type ΔGoType(this aberrantMessageType mt) => impl_package.ΔGoType⁔(mt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageDescriptor Descriptor(this aberrantMessageType mt) => impl_package.Descriptor⁔(mt);
}
partial class implᴛatomicNilMessage {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<messageReflectWrapper> Init(this ж<atomicNilMessage> Ꮡm, ж<MessageInfo> Ꮡmi) => impl_package.Init⁔(Ꮡm, Ꮡmi);
}
partial class implᴛatomicV1MessageInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Pointer Get(this ж<atomicV1MessageInfo> Ꮡmi) => impl_package.Get⁔(Ꮡmi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Pointer SetIfNil(this ж<atomicV1MessageInfo> Ꮡmi, Pointer p) => impl_package.SetIfNil⁔(Ꮡmi, p);
}
partial class implᴛboolConverter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref boolConverter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref boolConverter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref boolConverter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref boolConverter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref boolConverter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref boolConverter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛbytesConverter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value PBValueOf(this ref bytesConverter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref bytesConverter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref bytesConverter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref bytesConverter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref bytesConverter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref bytesConverter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛenumConverter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref enumConverter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref enumConverter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref enumConverter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref enumConverter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref enumConverter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref enumConverter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛerrInvalidUTF8 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this errInvalidUTF8 _) => impl_package.Error⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool InvalidUTF8(this errInvalidUTF8 _) => impl_package.InvalidUTF8⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Unwrap(this errInvalidUTF8 _) => impl_package.Unwrap⁔(_);
}
partial class implᴛextensionMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Range(this ж<extensionMap> Ꮡm, Func<protoreflect.FieldDescriptor, protoreflect.Value, bool> f) => impl_package.Range⁔(Ꮡm, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*ok*/ Has(this ж<extensionMap> Ꮡm, protoreflect.ExtensionTypeDescriptor xd) => impl_package.Has⁔(Ꮡm, xd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Clear(this ref extensionMap m, protoreflect.ExtensionTypeDescriptor xd) => impl_package.Clear⁔(ref m, xd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Get(this ж<extensionMap> Ꮡm, protoreflect.ExtensionTypeDescriptor xd) => impl_package.Get⁔(Ꮡm, xd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this ref extensionMap m, protoreflect.ExtensionTypeDescriptor xd, protoreflect.Value v) => impl_package.Set⁔(ref m, xd, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Mutable(this ref extensionMap m, protoreflect.ExtensionTypeDescriptor xd) => impl_package.Mutable⁔(ref m, xd);
}
partial class implᴛextensionTypeDescriptor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.ExtensionType Type(this ref extensionTypeDescriptor xtd) => impl_package.Type⁔(ref xtd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflectꓸExtensionDescriptor Descriptor(this ref extensionTypeDescriptor xtd) => impl_package.Descriptor⁔(ref xtd);
}
partial class implᴛfloat32Converter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref float32Converter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref float32Converter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref float32Converter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref float32Converter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref float32Converter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref float32Converter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛfloat64Converter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref float64Converter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref float64Converter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref float64Converter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref float64Converter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref float64Converter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref float64Converter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛint32Converter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref int32Converter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref int32Converter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref int32Converter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref int32Converter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref int32Converter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref int32Converter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛint64Converter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref int64Converter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref int64Converter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref int64Converter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref int64Converter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref int64Converter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref int64Converter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛlegacyEnumType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Enum New(this ж<legacyEnumType> Ꮡt, protoreflect.EnumNumber n) => impl_package.New⁔(Ꮡt, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.EnumDescriptor Descriptor(this ref legacyEnumType t) => impl_package.Descriptor⁔(ref t);
}
partial class implᴛlegacyEnumWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.EnumDescriptor Descriptor(this ref legacyEnumWrapper e) => impl_package.Descriptor⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.EnumType Type(this ref legacyEnumWrapper e) => impl_package.Type⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.EnumNumber Number(this ref legacyEnumWrapper e) => impl_package.Number⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Enum ProtoReflect(this ж<legacyEnumWrapper> Ꮡe) => impl_package.ProtoReflect⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any protoUnwrap(this ref legacyEnumWrapper e) => impl_package.protoUnwrap⁔(ref e);
}
partial class implᴛlegacyMessageWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Reset(this legacyMessageWrapper m) => impl_package.Reset⁔(m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string String(this legacyMessageWrapper m) => impl_package.String⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ProtoMessage(this legacyMessageWrapper m) => impl_package.ProtoMessage⁔(m);
}
partial class implᴛlistConverter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref listConverter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref listConverter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool IsValidPB(this ref listConverter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref listConverter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref listConverter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref listConverter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛlistPtrConverter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref listPtrConverter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref listPtrConverter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref listPtrConverter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref listPtrConverter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value New(this ref listPtrConverter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref listPtrConverter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛlistReflect {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref listReflect ls) => impl_package.Len⁔(ref ls);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Get(this ref listReflect ls, nint i) => impl_package.Get⁔(ref ls, i);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Set(this ref listReflect ls, nint i, protoreflect.Value v) => impl_package.Set⁔(ref ls, i, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Append(this ref listReflect ls, protoreflect.Value v) => impl_package.Append⁔(ref ls, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value AppendMutable(this ref listReflect ls) => impl_package.AppendMutable⁔(ref ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Truncate(this ref listReflect ls, nint i) => impl_package.Truncate⁔(ref ls, i);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value NewElement(this ref listReflect ls) => impl_package.NewElement⁔(ref ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValid(this ref listReflect ls) => impl_package.IsValid⁔(ref ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any protoUnwrap(this ref listReflect ls) => impl_package.protoUnwrap⁔(ref ls);
}
partial class implᴛmapConverter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref mapConverter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref mapConverter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref mapConverter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref mapConverter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref mapConverter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref mapConverter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛmapEntryType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Message New(this mapEntryType mt) => impl_package.New⁔(mt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Message Zero(this mapEntryType mt) => impl_package.Zero⁔(mt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageDescriptor Descriptor(this mapEntryType mt) => impl_package.Descriptor⁔(mt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.EnumType Enum(this mapEntryType mt, nint i) => impl_package.Enum⁔(mt, i);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.MessageType Message(this mapEntryType mt, nint i) => impl_package.Message⁔(mt, i);
}
partial class implᴛmapReflect {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref mapReflect ms) => impl_package.Len⁔(ref ms);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Has(this ref mapReflect ms, protoreflect.MapKey k) => impl_package.Has⁔(ref ms, k);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Get(this ref mapReflect ms, protoreflect.MapKey k) => impl_package.Get⁔(ref ms, k);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Set(this ref mapReflect ms, protoreflect.MapKey k, protoreflect.Value v) => impl_package.Set⁔(ref ms, k, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Clear(this ref mapReflect ms, protoreflect.MapKey k) => impl_package.Clear⁔(ref ms, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Mutable(this ref mapReflect ms, protoreflect.MapKey k) => impl_package.Mutable⁔(ref ms, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Range(this ref mapReflect ms, Func<protoreflect.MapKey, protoreflect.Value, bool> f) => impl_package.Range⁔(ref ms, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value NewValue(this ref mapReflect ms) => impl_package.NewValue⁔(ref ms);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValid(this ref mapReflect ms) => impl_package.IsValid⁔(ref ms);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any protoUnwrap(this ref mapReflect ms) => impl_package.protoUnwrap⁔(ref ms);
}
partial class implᴛmarshalOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static proto.MarshalOptions Options(this marshalOptions o) => impl_package.Options⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Deterministic(this marshalOptions o) => impl_package.Deterministic⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool UseCachedSize(this marshalOptions o) => impl_package.UseCachedSize⁔(o);
}
partial class implᴛmergeOptions {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Merge(this mergeOptions o, protoreflect.ProtoMessage dst, protoreflect.ProtoMessage src) => impl_package.Merge⁔(o, dst, src);
}
partial class implᴛmessageConverter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value PBValueOf(this ref messageConverter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static reflect.Value GoValueOf(this ref messageConverter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool IsValidPB(this ref messageConverter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref messageConverter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value New(this ref messageConverter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Zero(this ref messageConverter c) => impl_package.Zero⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isNonPointer(this ref messageConverter c) => impl_package.isNonPointer⁔(ref c);
}
partial class implᴛmessageIfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Reset(this ref messageIfaceWrapper m) => impl_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Message ProtoReflect(this ж<messageIfaceWrapper> Ꮡm) => impl_package.ProtoReflect⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static any protoUnwrap(this ref messageIfaceWrapper m) => impl_package.protoUnwrap⁔(ref m);
}
partial class implᴛmessageReflectWrapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static pointer pointer(this ref messageReflectWrapper m) => impl_package.pointer⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<MessageInfo> messageInfo(this ref messageReflectWrapper m) => impl_package.messageInfo⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageDescriptor Descriptor(this ref messageReflectWrapper m) => impl_package.Descriptor⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageType Type(this ref messageReflectWrapper m) => impl_package.Type⁔(ref m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Message New(this ref messageReflectWrapper m) => impl_package.New⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.ProtoMessage Interface(this ж<messageReflectWrapper> Ꮡm) => impl_package.Interface⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static any protoUnwrap(this ref messageReflectWrapper m) => impl_package.protoUnwrap⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<protoifaceꓸMethods> ProtoMethods(this ref messageReflectWrapper m) => impl_package.ProtoMethods⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<MessageInfo> ProtoMessageInfo(this ref messageReflectWrapper m) => impl_package.ProtoMessageInfo⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Range(this ref messageReflectWrapper m, Func<protoreflect.FieldDescriptor, protoreflect.Value, bool> f) => impl_package.Range⁔(ref m, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Has(this ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) => impl_package.Has⁔(ref m, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Clear(this ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) => impl_package.Clear⁔(ref m, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Get(this ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) => impl_package.Get⁔(ref m, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Set(this ref messageReflectWrapper m, protoreflect.FieldDescriptor fd, protoreflect.Value v) => impl_package.Set⁔(ref m, fd, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value Mutable(this ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) => impl_package.Mutable⁔(ref m, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.Value NewField(this ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) => impl_package.NewField⁔(ref m, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.FieldDescriptor WhichOneof(this ref messageReflectWrapper m, protoreflect.OneofDescriptor od) => impl_package.WhichOneof⁔(ref m, od);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static protoreflect.RawFields GetUnknown(this ref messageReflectWrapper m) => impl_package.GetUnknown⁔(ref m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void SetUnknown(this ref messageReflectWrapper m, protoreflect.RawFields b) => impl_package.SetUnknown⁔(ref m, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValid(this ref messageReflectWrapper m) => impl_package.IsValid⁔(ref m);
}
partial class implᴛmessageState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.MessageDescriptor Descriptor(this ж<messageState> Ꮡm) => impl_package.Descriptor⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.MessageType Type(this ж<messageState> Ꮡm) => impl_package.Type⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Message New(this ж<messageState> Ꮡm) => impl_package.New⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static protoreflect.ProtoMessage Interface(this ж<messageState> Ꮡm) => impl_package.Interface⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static any protoUnwrap(this ж<messageState> Ꮡm) => impl_package.protoUnwrap⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<protoifaceꓸMethods> ProtoMethods(this ж<messageState> Ꮡm) => impl_package.ProtoMethods⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MessageInfo> ProtoMessageInfo(this ж<messageState> Ꮡm) => impl_package.ProtoMessageInfo⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Range(this ж<messageState> Ꮡm, Func<protoreflect.FieldDescriptor, protoreflect.Value, bool> f) => impl_package.Range⁔(Ꮡm, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Has(this ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) => impl_package.Has⁔(Ꮡm, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Clear(this ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) => impl_package.Clear⁔(Ꮡm, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Value Get(this ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) => impl_package.Get⁔(Ꮡm, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Set(this ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd, protoreflect.Value v) => impl_package.Set⁔(Ꮡm, fd, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Value Mutable(this ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) => impl_package.Mutable⁔(Ꮡm, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.Value NewField(this ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) => impl_package.NewField⁔(Ꮡm, fd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.FieldDescriptor WhichOneof(this ж<messageState> Ꮡm, protoreflect.OneofDescriptor od) => impl_package.WhichOneof⁔(Ꮡm, od);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static protoreflect.RawFields GetUnknown(this ж<messageState> Ꮡm) => impl_package.GetUnknown⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void SetUnknown(this ж<messageState> Ꮡm, protoreflect.RawFields b) => impl_package.SetUnknown⁔(Ꮡm, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this ж<messageState> Ꮡm) => impl_package.IsValid⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static pointer pointer(this ж<messageState> Ꮡms) => impl_package.pointer⁔(Ꮡms);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<MessageInfo> messageInfo(this ж<messageState> Ꮡms) => impl_package.messageInfo⁔(Ꮡms);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MessageInfo> LoadMessageInfo(this ж<messageState> Ꮡms) => impl_package.LoadMessageInfo⁔(Ꮡms);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void StoreMessageInfo(this ж<messageState> Ꮡms, ж<MessageInfo> Ꮡmi) => impl_package.StoreMessageInfo⁔(Ꮡms, Ꮡmi);
}
partial class implᴛoffset {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValid(this offset f) => impl_package.IsValid⁔(f);
}
partial class implᴛplaceholderEnumValues {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.EnumValueDescriptor ByNumber(this placeholderEnumValues _, protoreflect.EnumNumber n) => impl_package.ByNumber⁔(_, n);
}
partial class implᴛplaceholderExtension {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.FileDescriptor ParentFile(this placeholderExtension x) => impl_package.ParentFile⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Descriptor Parent(this placeholderExtension x) => impl_package.Parent⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Index(this placeholderExtension x) => impl_package.Index⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Syntax Syntax(this placeholderExtension x) => impl_package.Syntax⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Name Name(this placeholderExtension x) => impl_package.Name⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.FullName FullName(this placeholderExtension x) => impl_package.FullName⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsPlaceholder(this placeholderExtension x) => impl_package.IsPlaceholder⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.ProtoMessage Options(this placeholderExtension x) => impl_package.Options⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protowire.Number Number(this placeholderExtension x) => impl_package.Number⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Cardinality Cardinality(this placeholderExtension x) => impl_package.Cardinality⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Kind Kind(this placeholderExtension x) => impl_package.Kind⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool HasJSONName(this placeholderExtension x) => impl_package.HasJSONName⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string JSONName(this placeholderExtension x) => impl_package.JSONName⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string TextName(this placeholderExtension x) => impl_package.TextName⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool HasPresence(this placeholderExtension x) => impl_package.HasPresence⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool HasOptionalKeyword(this placeholderExtension x) => impl_package.HasOptionalKeyword⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsExtension(this placeholderExtension x) => impl_package.IsExtension⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsWeak(this placeholderExtension x) => impl_package.IsWeak⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsLazy(this placeholderExtension x) => impl_package.IsLazy⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsPacked(this placeholderExtension x) => impl_package.IsPacked⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsList(this placeholderExtension x) => impl_package.IsList⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsMap(this placeholderExtension x) => impl_package.IsMap⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.FieldDescriptor MapKey(this placeholderExtension x) => impl_package.MapKey⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.FieldDescriptor MapValue(this placeholderExtension x) => impl_package.MapValue⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool HasDefault(this placeholderExtension x) => impl_package.HasDefault⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Default(this placeholderExtension x) => impl_package.Default⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.EnumValueDescriptor DefaultEnumValue(this placeholderExtension x) => impl_package.DefaultEnumValue⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.OneofDescriptor ContainingOneof(this placeholderExtension x) => impl_package.ContainingOneof⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageDescriptor ContainingMessage(this placeholderExtension x) => impl_package.ContainingMessage⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.EnumDescriptor Enum(this placeholderExtension x) => impl_package.Enum⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageDescriptor Message(this placeholderExtension x) => impl_package.Message⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ProtoType(this placeholderExtension x, protoreflect.FieldDescriptor _) => impl_package.ProtoType⁔(x, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ProtoInternal(this placeholderExtension x, pragma.DoNotImplement _) => impl_package.ProtoInternal⁔(x, _);
}
partial class implᴛpointer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static pointer atomicGetPointer(this pointer p) => impl_package.atomicGetPointer⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void atomicSetPointer(this pointer p, pointer q) => impl_package.atomicSetPointer⁔(p, q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsNil(this pointer p) => impl_package.IsNil⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static pointer Apply(this pointer p, offset f) => impl_package.Apply⁔(p, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value AsValueOf(this pointer p, reflect.Type t) => impl_package.AsValueOf⁔(p, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any AsIfaceOf(this pointer p, reflect.Type t) => impl_package.AsIfaceOf⁔(p, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<bool> Bool(this pointer p) => impl_package.Bool⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<bool>> BoolPtr(this pointer p) => impl_package.BoolPtr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<bool>> BoolSlice(this pointer p) => impl_package.BoolSlice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<int32> Int32(this pointer p) => impl_package.Int32⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<int32>> Int32Ptr(this pointer p) => impl_package.Int32Ptr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<int32>> Int32Slice(this pointer p) => impl_package.Int32Slice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<int64> Int64(this pointer p) => impl_package.Int64⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<int64>> Int64Ptr(this pointer p) => impl_package.Int64Ptr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<int64>> Int64Slice(this pointer p) => impl_package.Int64Slice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<uint32> Uint32(this pointer p) => impl_package.Uint32⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<uint32>> Uint32Ptr(this pointer p) => impl_package.Uint32Ptr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<uint32>> Uint32Slice(this pointer p) => impl_package.Uint32Slice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<uint64> Uint64(this pointer p) => impl_package.Uint64⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<uint64>> Uint64Ptr(this pointer p) => impl_package.Uint64Ptr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<uint64>> Uint64Slice(this pointer p) => impl_package.Uint64Slice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<float32> Float32(this pointer p) => impl_package.Float32⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<float32>> Float32Ptr(this pointer p) => impl_package.Float32Ptr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<float32>> Float32Slice(this pointer p) => impl_package.Float32Slice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<float64> Float64(this pointer p) => impl_package.Float64⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<float64>> Float64Ptr(this pointer p) => impl_package.Float64Ptr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<float64>> Float64Slice(this pointer p) => impl_package.Float64Slice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<@string> String(this pointer p) => impl_package.String⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<@string>> StringPtr(this pointer p) => impl_package.StringPtr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<@string>> StringSlice(this pointer p) => impl_package.StringSlice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<byte>> Bytes(this pointer p) => impl_package.Bytes⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<slice<byte>>> BytesPtr(this pointer p) => impl_package.BytesPtr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<slice<byte>>> BytesSlice(this pointer p) => impl_package.BytesSlice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<map<int32, ExtensionField>> Extensions(this pointer p) => impl_package.Extensions⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ж<protolazy.XXX_lazyUnmarshalInfo>> LazyInfoPtr(this pointer p) => impl_package.LazyInfoPtr⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static presence PresenceInfo(this pointer p) => impl_package.PresenceInfo⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static pointer Elem(this pointer p) => impl_package.Elem⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<pointer> PointerSlice(this pointer p) => impl_package.PointerSlice⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AppendPointerSlice(this pointer p, pointer v) => impl_package.AppendPointerSlice⁔(p, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetPointer(this pointer p, pointer v) => impl_package.SetPointer⁔(p, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void growBoolSlice(this pointer p, nint addCap) => impl_package.growBoolSlice⁔(p, addCap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void growInt32Slice(this pointer p, nint addCap) => impl_package.growInt32Slice⁔(p, addCap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void growUint32Slice(this pointer p, nint addCap) => impl_package.growUint32Slice⁔(p, addCap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void growFloat32Slice(this pointer p, nint addCap) => impl_package.growFloat32Slice⁔(p, addCap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void growInt64Slice(this pointer p, nint addCap) => impl_package.growInt64Slice⁔(p, addCap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void growUint64Slice(this pointer p, nint addCap) => impl_package.growUint64Slice⁔(p, addCap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void growFloat64Slice(this pointer p, nint addCap) => impl_package.growFloat64Slice⁔(p, addCap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static pointer AtomicGetPointer(this pointer p) => impl_package.AtomicGetPointer⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AtomicSetPointer(this pointer p, pointer v) => impl_package.AtomicSetPointer⁔(p, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AtomicSetNilPointer(this pointer p) => impl_package.AtomicSetNilPointer⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static pointer AtomicSetPointerIfNil(this pointer p, pointer v) => impl_package.AtomicSetPointerIfNil⁔(p, v);
}
partial class implᴛpresence {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void raceDetectHookPresent(this presence _, uint32 num) => impl_package.raceDetectHookPresent⁔(_, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void raceDetectHookSetPresent(this presence _, uint32 num, presenceSize size) => impl_package.raceDetectHookSetPresent⁔(_, num, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void raceDetectHookClearPresent(this presence _, uint32 num) => impl_package.raceDetectHookClearPresent⁔(_, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void raceDetectHookAllocAndCopy(this presence _, presence src) => impl_package.raceDetectHookAllocAndCopy⁔(_, src);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<uint32> /*ret*/ toElem(this presence p, uint32 num) => impl_package.toElem⁔(p, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Present(this presence p, uint32 num) => impl_package.Present⁔(p, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetPresent(this presence p, uint32 num, presenceSize size) => impl_package.SetPresent⁔(p, num, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetPresentUnatomic(this presence p, uint32 num, presenceSize size) => impl_package.SetPresentUnatomic⁔(p, num, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ClearPresent(this presence p, uint32 num) => impl_package.ClearPresent⁔(p, num);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uint32 /*current*/ LoadPresenceCache(this presence p) => impl_package.LoadPresenceCache⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool PresentInCache(this presence p, uint32 num, ж<uint32> ᏑcachedElement, ж<uint32> Ꮡcurrent) => impl_package.PresentInCache⁔(p, num, ᏑcachedElement, Ꮡcurrent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool AnyPresent(this presence p, presenceSize size) => impl_package.AnyPresent⁔(p, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<RaceDetectHookData> toRaceDetectData(this presence p) => impl_package.toRaceDetectData⁔(p);
}
partial class implᴛpresenceList {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Append(this presenceList list, protoreflect.Value v) => impl_package.Append⁔(list, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Truncate(this presenceList list, nint i) => impl_package.Truncate⁔(list, i);
}
partial class implᴛresolverOnly {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (protoreflect.FileDescriptor, error) FindFileByPath(this resolverOnly r, @string path) => impl_package.FindFileByPath⁔(r, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (protoreflect.Descriptor, error) FindDescriptorByName(this resolverOnly r, protoreflect.FullName name) => impl_package.FindDescriptorByName⁔(r, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error RegisterFile(this resolverOnly _Δp0, protoreflect.FileDescriptor _Δp1) => impl_package.RegisterFile⁔(_Δp0, _Δp1);
}
partial class implᴛstringConverter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref stringConverter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static reflect.Value GoValueOf(this ref stringConverter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref stringConverter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref stringConverter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref stringConverter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref stringConverter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛuint32Converter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref uint32Converter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref uint32Converter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref uint32Converter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref uint32Converter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref uint32Converter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref uint32Converter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛuint64Converter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value PBValueOf(this ref uint64Converter c, reflect.Value v) => impl_package.PBValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value GoValueOf(this ref uint64Converter c, protoreflect.Value v) => impl_package.GoValueOf⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidPB(this ref uint64Converter c, protoreflect.Value v) => impl_package.IsValidPB⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValidGo(this ref uint64Converter c, reflect.Value v) => impl_package.IsValidGo⁔(ref c, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value New(this ref uint64Converter c) => impl_package.New⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Value Zero(this ref uint64Converter c) => impl_package.Zero⁔(ref c);
}
partial class implᴛunmarshalOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static proto.UnmarshalOptions Options(this unmarshalOptions o) => impl_package.Options⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool DiscardUnknown(this unmarshalOptions o) => impl_package.DiscardUnknown⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool AliasBuffer(this unmarshalOptions o) => impl_package.AliasBuffer⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Validated(this unmarshalOptions o) => impl_package.Validated⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool NoLazyDecoding(this unmarshalOptions o) => impl_package.NoLazyDecoding⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool CanBeLazy(this unmarshalOptions o) => impl_package.CanBeLazy⁔(o);
}
// </MethodForwarders>
