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
using context = go.context_package;
using field = go.k8s.io.apimachinery.pkg.util.validation.field_package;
using io = go.io_package;
using operation = go.k8s.io.apimachinery.pkg.api.operation_package;
using reflect = go.reflect_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using url = go.net.url_package;
using Δconversion = go.k8s.io.apimachinery.pkg.conversion_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.runtime_package;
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
[assembly: GoTypeAlias("Codec", "go.k8s.io.apimachinery.pkg.runtime_package.Serializer")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<Allocator, MemoryAllocator>(Pointer = true)]
[assembly: GoImplement<MultiObjectTyper, ObjectTyper>(Pointer = true)]
[assembly: GoImplement<MultiObjectTyper, ObjectTyper>]
[assembly: GoImplement<NegotiateError, error>]
[assembly: GoImplement<NoopDecoder, Decoder>(Pointer = true)]
[assembly: GoImplement<NoopDecoder, Encoder>(Promoted = true)]
[assembly: GoImplement<NoopDecoder, Serializer>]
[assembly: GoImplement<NoopEncoder, Decoder>(Promoted = true)]
[assembly: GoImplement<NoopEncoder, Encoder>(Pointer = true)]
[assembly: GoImplement<NoopEncoder, Serializer>]
[assembly: GoImplement<RawExtension, ProtobufMarshaller>(Pointer = true)]
[assembly: GoImplement<RawExtension, ProtobufReverseMarshaller>(Pointer = true)]
[assembly: GoImplement<Scheme, ObjectConvertor>(Pointer = true)]
[assembly: GoImplement<Scheme, ObjectCreater>(Pointer = true)]
[assembly: GoImplement<Scheme, ObjectDefaulter>(Pointer = true)]
[assembly: GoImplement<Scheme, ObjectTyper>(Pointer = true)]
[assembly: GoImplement<Scheme, ObjectVersioner>(Pointer = true)]
[assembly: GoImplement<SimpleAllocator, MemoryAllocator>(Pointer = true)]
[assembly: GoImplement<StreamSerializerInfo, Framer>(Promoted = true)]
[assembly: GoImplement<StreamSerializerInfo, Framer>]
[assembly: GoImplement<StreamSerializerInfo, Serializer>(Promoted = true)]
[assembly: GoImplement<StreamSerializerInfo, Serializer>]
[assembly: GoImplement<TypeMeta, ProtobufMarshaller>(Pointer = true)]
[assembly: GoImplement<TypeMeta, ProtobufReverseMarshaller>(Pointer = true)]
[assembly: GoImplement<TypeMeta, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<Unknown, ProtobufMarshaller>(Pointer = true)]
[assembly: GoImplement<Unknown, ProtobufReverseMarshaller>(Pointer = true)]
[assembly: GoImplement<Unknown, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<WithVersionEncoder, Encoder>(Promoted = true)]
[assembly: GoImplement<WithVersionEncoder, Encoder>]
[assembly: GoImplement<WithVersionEncoder, ObjectTyper>(Promoted = true)]
[assembly: GoImplement<WithVersionEncoder, ObjectTyper>]
[assembly: GoImplement<WithoutVersionDecoder, Decoder>(Pointer = true)]
[assembly: GoImplement<WithoutVersionDecoder, Decoder>(Promoted = true)]
[assembly: GoImplement<WithoutVersionDecoder, Decoder>]
[assembly: GoImplement<base64Serializer, Decoder>(Promoted = true)]
[assembly: GoImplement<base64Serializer, Encoder>(Promoted = true)]
[assembly: GoImplement<base64Serializer, Serializer>(Pointer = true)]
[assembly: GoImplement<base64Serializer, Serializer>]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<clientNegotiator, ClientNegotiator>(Pointer = true)]
[assembly: GoImplement<codec, Decoder>(Promoted = true)]
[assembly: GoImplement<codec, Encoder>(Promoted = true)]
[assembly: GoImplement<codec, Serializer>]
[assembly: GoImplement<defaultFramer, Framer>]
[assembly: GoImplement<disabledGroupVersioner, GroupVersioner>]
[assembly: GoImplement<encodable, go.k8s.io.apimachinery.pkg.runtime_package.Object>]
[assembly: GoImplement<encoderWithAllocator, Encoder>(Pointer = true)]
[assembly: GoImplement<equivalentResourceRegistry, EquivalentResourceMapper>(Pointer = true)]
[assembly: GoImplement<equivalentResourceRegistry, EquivalentResourceRegistry>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion, GroupVersioner>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersions, GroupVersioner>]
[assembly: GoImplement<internalGroupVersioner, GroupVersioner>]
[assembly: GoImplement<missingKindErr, error>(Pointer = true)]
[assembly: GoImplement<missingVersionErr, error>(Pointer = true)]
[assembly: GoImplement<multiGroupVersioner, GroupVersioner>]
[assembly: GoImplement<nondeterministicEncoderToEncoderAdapter, Decoder>(Promoted = true)]
[assembly: GoImplement<nondeterministicEncoderToEncoderAdapter, NondeterministicEncoder>(Promoted = true)]
[assembly: GoImplement<nondeterministicEncoderToEncoderAdapter, NondeterministicEncoder>]
[assembly: GoImplement<nondeterministicEncoderToEncoderAdapter, Serializer>]
[assembly: GoImplement<notRegisteredErr, error>(Pointer = true)]
[assembly: GoImplement<parameterCodec, ParameterCodec>(Pointer = true)]
[assembly: GoImplement<simpleNegotiatedSerializer, NegotiatedSerializer>(Pointer = true)]
[assembly: GoImplement<spliceBuffer, Splice>(Pointer = true)]
[assembly: GoImplement<strictDecodingError, error>(Pointer = true)]
[assembly: GoImplement<unsafeObjectConvertor, ObjectConvertor>]
[assembly: GoImplement<unsafeObjectConvertor, ObjectCreater>]
[assembly: GoImplement<unsafeObjectConvertor, ObjectDefaulter>]
[assembly: GoImplement<unsafeObjectConvertor, ObjectTyper>]
[assembly: GoImplement<unsafeObjectConvertor, ObjectVersioner>]
[assembly: GoImplement<unstructuredConverter, UnstructuredConverter>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(RawExtension))]
[assembly: GoFieldAccess(typeof(Scheme))]
[assembly: GoFieldAccess(typeof(StreamSerializerInfo))]
[assembly: GoFieldAccess(typeof(Unknown))]
[assembly: GoFieldAccess(typeof(equivalentResourceRegistry))]
[assembly: GoFieldAccess(typeof(fieldInfo))]
[assembly: GoFieldAccess(typeof(fieldsCache))]
[assembly: GoFieldAccess(typeof(fromUnstructuredContext))]
[assembly: GoFieldAccess(typeof(go.go.ast_package.Field))]
[assembly: GoFieldAccess(typeof(go.go.ast_package.FieldList))]
[assembly: GoFieldAccess(typeof(go.go.ast_package.GenDecl))]
[assembly: GoFieldAccess(typeof(go.go.ast_package.Ident))]
[assembly: GoFieldAccess(typeof(go.go.ast_package.StructType))]
[assembly: GoFieldAccess(typeof(go.go.ast_package.TypeSpec))]
[assembly: GoFieldAccess(typeof(go.go.doc_package.Package))]
[assembly: GoFieldAccess(typeof(go.go.doc_package.Type))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.conversion_package.Meta))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/allocator.go", "allocator.cs", "ABZGAAgcnoKCgpaCgoLelII=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/codec.go", "codec.cs", "ACxUgqiCgoKUqIKCqIKCgpSClKiCgoKUqoKCgoKUgoK4AAYQuIaoggAGEJSCqIIADiCYooKUgoKUgoKCloKUuJKClIKWgpSqgoKClIKCgoKUlAAIFILugqaClIKElKaCgILEpoKCgoKogqaCgoKClKqCgoKmgoKmqoQABxaCgoKmgpSogtyCqIKogoIABxSigpQAAiCiqoKCgoKUgpSmgpSogoKClNyChJQ=", "", "237=k8s.io/apimachinery/pkg/runtime.base64Serializer.doEncode", "199=identifier/1/1/3;349=String/1/1/2,Join/1/1/3,FormatBool/1/1/4")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/codec_check.go", "codec_check.cs", "ABw+ooCCpIK4goKUgoKUgpSCpg==", "", "", "38=GroupVersion/1/1/2,String/1/1/2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/conversion.go", "conversion.cs", "ABpAgpSkpMiygoKUgqaygoKUgoKClIKusoKClJS0tK6ygoKClJSCtIK0poKmsoKClIKClIKmsoKClIKClIKmsoKClJKClIKmsoKClJKClIKmooCGpICGpICGpICGpA==", "162-164:1;167-169:2;172-174:3;177-179:4")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/converter.go", "converter.cs", "AEOGAYKCgqiCgpYABRSCgpSCgpQAByKCqoIADUqCgqasgoKmgoKUAAIUgoKmgoKCgoKCyoKCpoKCgoK2goKmtoKCpoKUroKCgoKmpoKCgoKElISmgpSCmJSqgqaCgoKUpoKCgoKUlMqCgpqClJSC1pSC2JaCpILWlIKkgoLGyoKCppSkpKSkpMqCgoKogoKCgoSmgoKEgoSmgoKUgriUgoKCgoKUgoKmgoKUpoKCgqaCpoKClIKCgoKCppSClKamooKIgoKCloKCgpSUlJSCpoKClJSCgpSCgoKUlKaClIKClIKUpMiigoKmgoKCgpSClIKClIaCgpSegoKCgoKClIKUuIKUpoSCqoKCgoKUgoKClIKUgoKChJSEpoKUrIKsgpSElIKClKSElIKClAAIBLTIgoKClKaEgoKCgpSClJSClIKkgqSCpIKClIKkgqSkpKSkpMiCgoKClIKCgoKmgqaCpoKCgpSClKamgoKCgpSCgoKClIKClIKUgoKClIKUgoKmpoKElKaClKSkpKSmpKSmgoKCkoKUgpSUgoKUhJSElISUhIKUlJTExMSCgpS0xIKAgqTGpoKCgpSmgoKU", "266-269:1;495-497:1;532-535:1", "", "78=Getenv/1/1/1,parseBool/1/1/1,EqualitiesOrDie/1/1/2", "", "445:57,446:9,486:58,487:9")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/embedded.go", "embedded.cs", "ACFAgoKCgoKqooKUpoKqgqqigoKCgpSUpqKClIKCgoKqhIKUgpSmsoKClIKCgoKUlIKClIKmsoKClIKCgpS8pqKAhqSAhqQ=", "138-140:1;143-145:2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/error.go", "error.cs", "ACFEgqaCpoKmgqaCgpSCgpSClIKUgqa6goKUgu6CpoKqgoKUgu6CpoKqgoKUggAGFILKgoKCgoKUlKaCqoKClIKqgoKUgg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/extension.go", "extension.cs", "ABs+gpSCgIKkpIKAgqSkyIKUpJbWpqKClIKUgqiClqKClIKIlJSqgoyClKaCgqaCgpSmgoKClKaCgqaCgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/fieldinfo_126.go", "fieldinfo_126.cs", "ABYuhA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/generated.pb.go", "generated.pb.cs", "ABo+lJSUwoKCgoKUpqKCpoKCgoKCgoKCgoKUpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCgoKCgoKClIKCgpSClIKCpoKCgoKCgpSClLKClIKCgoKUprKClIKCgoKCgqaygpSCgoKCgoKUgoKCgqaClIKUooKUuJSigpTKlKKClO6UgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKClLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoKUtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgpSCgpSClIKC2LSCgoKUgpSCgoKCpoKUtLSClLS0pIKUgqaogoI=", "", "", "241=valueToStringGenerated/1/1/1;253=Sprintf/1/2/1,Sprintf/2/2/2;266=String/1/1/1,Replace/1/2/1,Replace/2/2/1,valueToStringGenerated/1/1/2,Sprintf/1/2/3,Sprintf/2/2/4")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/helper.go", "helper.cs", "ACNEmIKsgqqCgoKUgoKClIKClKqCgoKUgoKUgoKUgoKUrIKCgpSCgpSCgoKUgoKUqoKCgoKCgpaUpqKEgoKClJSYgoKmrKKCgpSCgoKUtsyUwoKCgqamgoKCpqiCgoKUgqrYggAHFIKCgoKUlIKCgoKCgrqCgrYABhKCgoKElAAHEoLegqiCqgAGEIKsgoKU")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/mapper.go", "mapper.cs", "ACBQgpaCrIKmooKCpKKCgpSigoKClIKUloKCgpSCpoKUlIKUgpSC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/negotiate.go", "negotiate.cs", "AB1AgoKUAAcQhoKCgoKUlKaCgoKCgpSUpoKCgoKClJSClKyCAAkUgqaCpoKmgg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/register.go", "register.cs", "ABcsgqiCpg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/scheme.go", "scheme.cs", "ADrKAYIAChaWgoKoggACFKKCgoKCgoKClAADEKKCgoKClIIAAxCCgoKClIKUgoKmgqaUgoKmloCCgISEgpTsgoKCgqaUqoKCgoKmqIKCgoKUuKiCqoSEgoKUgpSmgoKUlIKClJSqgoKmgoKClJSClIKqgoCCtoCCpKyCrIKsgqqCggACEIK4gpIAAxKCvKKSlKyikpSsgpIAAhKCgoKYgqqCgpSCgpSWgoKClIKCqIKCloKClIKClIKqgoKUtoKCqoKCgpQAAhCCrIKogpSCgoKmhJiCgpSCgriCgqaChoKClJSogoK6gIKClLaCgqaCpoKCgqaCrISCgpSCgpSSlKiCuIKClIKogoaClKqigoKCgqaClIKmkqiCgoKUgoKUgoKCgqaCuKqCgoKCpoKCgoKCpoKmqoKCgoKCpoKCgoKCpoK4qIKCgqaogoKCuKaCgpSCgrimgqoAASKCgpSCgqiCpoKClJSCggACJoKEgpSmgoKClA==", "196-202:1", "", "60=GetNameFromCallsite/1/1/9")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/scheme_builder.go", "scheme_builder.cs", "ABY2goKCpqiigrqigoI=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/splice.go", "splice.cs", "ACRUgqiCqIKClKiCgpSogoKUgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/swagger_doc_generator.go", "swagger_doc_generator.cs", "AChUgoKUgoKCpoKUpoKCgoK6lKKCgpSCAAkIgoKUlNiCgoKClKqCgoKCgoKUhIK4goKClJQACxqCyoKmgoKCgoKmpqKCpqKUgoKCgqaigoKCAAMQgoKUlIKCgqSCgoKCgqa4qoKCgpaCgoK4gqaClIKCgpSCuKqCgpSigoKCgoKUlIKCgoKCyoKU", "60-64:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/types_proto.go", "types_proto.cs", "ACdwopaCkoKogoKCgqaCgqaCgoKmgoKCuoKCgoKmgoKCpoKCgpSCuoKCgoKmgoKCpoKCgrqCgoKCpoKCgqaCgoKmqqSCgqiCgoKCgoKCgoKCgoKCgoKUgoamgoKClIamgoKUgoKUgoKCgg==", "61-64:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABQysoKCgoKUgpSogoKUgoKosoKCgoKClKiCgpSCgqiCgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg;

using static global::go.k8s.io.apimachinery.pkg.runtime_package;
using context = global::go.context_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using io = global::go.io_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using reflect = global::go.reflect_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using url = global::go.net.url_package;
using Δconversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using ꓸꓸꓸObject = variadic<runtime_package.Object>;
using ꓸꓸꓸschemaꓸGroupVersion = variadic<global::go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("runtime", ImportPath = "k8s.io/apimachinery/pkg/runtime")]
public static partial class runtime_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct base64Serializer {}
    internal partial struct buffer {}
    internal partial struct bufferedLine {}
    internal partial struct clientNegotiator {}
    internal partial struct codec {}
    internal partial struct disabledGroupVersioner {}
    internal partial struct encodable {}
    internal partial struct encoderWithAllocator {}
    [GoBoxViews] internal partial struct equivalentResourceRegistry {}
    internal partial struct fieldInfo {}
    [GoBoxViews] internal partial struct fieldsCache {}
    internal partial struct fieldsCacheMap {}
    internal partial struct fromUnstructuredContext {}
    internal partial struct internalGroupVersioner {}
    internal partial struct missingKindErr {}
    internal partial struct missingVersionErr {}
    internal partial struct multiGroupVersioner {}
    internal partial struct nondeterministicEncoderToEncoderAdapter {}
    internal partial struct notRegisteredErr {}
    internal partial struct parameterCodec {}
    internal partial struct simpleNegotiatedSerializer {}
    internal partial struct spliceBuffer {}
    internal partial struct structField {}
    internal partial struct unsafeObjectConvertor {}
    public partial interface ApplyConfiguration {}
    public partial interface CacheableObject {}
    public partial interface ClientNegotiator {}
    [GoLocalName("Codec", Stored = typeof(global::go.k8s.io.apimachinery.pkg.runtime_package.Serializer))] public partial interface Codecᴅ {}
    public partial interface Decoder {}
    public partial interface Encoder {}
    public partial interface EncoderWithAllocator {}
    public partial interface EquivalentResourceMapper {}
    public partial interface EquivalentResourceRegistry {}
    public partial interface Framer {}
    public partial interface GroupVersioner {}
    public partial interface MemoryAllocator {}
    public partial interface Namer {}
    public partial interface NegotiatedSerializer {}
    public partial interface NestedObjectDecoder {}
    public partial interface NestedObjectEncoder {}
    public partial interface NondeterministicEncoder {}
    public partial interface Object {}
    public partial interface ObjectConvertor {}
    public partial interface ObjectCreater {}
    public partial interface ObjectDefaulter {}
    public partial interface ObjectTyper {}
    public partial interface ObjectVersioner {}
    public partial interface ParameterCodec {}
    public partial interface ProtobufMarshaller {}
    public partial interface ProtobufReverseMarshaller {}
    public partial interface ResourceVersioner {}
    public partial interface Serializer {}
    public partial interface Splice {}
    public partial interface StorageSerializer {}
    public partial interface Unstructured {}
    public partial interface UnstructuredConverter {}
    public partial struct Allocator {}
    public partial struct Identifier {}
    public partial struct KubeTypes {}
    public partial struct MultiObjectTyper {}
    public partial struct NegotiateError {}
    public partial struct NoopDecoder {}
    public partial struct NoopEncoder {}
    public partial struct Pair {}
    [GoBoxViews] public partial struct RawExtension {}
    public partial struct Scheme {}
    public partial struct SchemeBuilder {}
    public partial struct SerializerInfo {}
    public partial struct SimpleAllocator {}
    public partial struct StreamSerializerInfo {}
    public partial struct TypeMeta {}
    [GoBoxViews] public partial struct Unknown {}
    public partial struct WithVersionEncoder {}
    public partial struct WithoutVersionDecoder {}
    public partial struct defaultFramer {}
    public partial struct strictDecodingError {}
    public partial struct unstructuredConverter {}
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
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoꓸast() => builtin.initPackage(typeof(global::go.go.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgoꓸdoc() => builtin.initPackage(typeof(global::go.go.doc_package));
    [GoInit] internal static void initᴛᴛimportꓸgoꓸparser() => builtin.initPackage(typeof(global::go.go.parser_package));
    [GoInit] internal static void initᴛᴛimportꓸgoꓸtoken() => builtin.initPackage(typeof(global::go.go.token_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸoperation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.operation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversionꓸqueryparams() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion.queryparams_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcborꓸdirect() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnaming() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.naming_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidationꓸfield() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation.field_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸutil() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.util_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(global::go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸvalue() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.value_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(global::go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(runtime_package.Allocator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛAllocator;
[GoMethodHost(typeof(runtime_package.MultiObjectTyper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛMultiObjectTyper;
[GoMethodHost(typeof(runtime_package.NegotiateError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛNegotiateError;
[GoMethodHost(typeof(runtime_package.NoopDecoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛNoopDecoder;
[GoMethodHost(typeof(runtime_package.NoopEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛNoopEncoder;
[GoMethodHost(typeof(runtime_package.Pair)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛPair;
[GoMethodHost(typeof(runtime_package.RawExtension)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛRawExtension;
[GoMethodHost(typeof(runtime_package.Scheme)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛScheme;
[GoMethodHost(typeof(runtime_package.SchemeBuilder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛSchemeBuilder;
[GoMethodHost(typeof(runtime_package.SerializerInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛSerializerInfo;
[GoMethodHost(typeof(runtime_package.SimpleAllocator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛSimpleAllocator;
[GoMethodHost(typeof(runtime_package.StreamSerializerInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛStreamSerializerInfo;
[GoMethodHost(typeof(runtime_package.TypeMeta)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛTypeMeta;
[GoMethodHost(typeof(runtime_package.Unknown)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛUnknown;
[GoMethodHost(typeof(runtime_package.WithVersionEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛWithVersionEncoder;
[GoMethodHost(typeof(runtime_package.WithoutVersionDecoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛWithoutVersionDecoder;
[GoMethodHost(typeof(runtime_package.base64Serializer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛbase64Serializer;
[GoMethodHost(typeof(runtime_package.buffer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛbuffer;
[GoMethodHost(typeof(runtime_package.clientNegotiator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛclientNegotiator;
[GoMethodHost(typeof(runtime_package.defaultFramer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛdefaultFramer;
[GoMethodHost(typeof(runtime_package.disabledGroupVersioner)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛdisabledGroupVersioner;
[GoMethodHost(typeof(runtime_package.encodable)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛencodable;
[GoMethodHost(typeof(runtime_package.encoderWithAllocator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛencoderWithAllocator;
[GoMethodHost(typeof(runtime_package.equivalentResourceRegistry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛequivalentResourceRegistry;
[GoMethodHost(typeof(runtime_package.fromUnstructuredContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛfromUnstructuredContext;
[GoMethodHost(typeof(runtime_package.internalGroupVersioner)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛinternalGroupVersioner;
[GoMethodHost(typeof(runtime_package.missingKindErr)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛmissingKindErr;
[GoMethodHost(typeof(runtime_package.missingVersionErr)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛmissingVersionErr;
[GoMethodHost(typeof(runtime_package.multiGroupVersioner)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛmultiGroupVersioner;
[GoMethodHost(typeof(runtime_package.nondeterministicEncoderToEncoderAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛnondeterministicEncoderToEncoderAdapter;
[GoMethodHost(typeof(runtime_package.notRegisteredErr)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛnotRegisteredErr;
[GoMethodHost(typeof(runtime_package.parameterCodec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛparameterCodec;
[GoMethodHost(typeof(runtime_package.simpleNegotiatedSerializer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛsimpleNegotiatedSerializer;
[GoMethodHost(typeof(runtime_package.spliceBuffer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛspliceBuffer;
[GoMethodHost(typeof(runtime_package.strictDecodingError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛstrictDecodingError;
[GoMethodHost(typeof(runtime_package.unsafeObjectConvertor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛunsafeObjectConvertor;
[GoMethodHost(typeof(runtime_package.unstructuredConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class runtimeᴛunstructuredConverter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class runtimeᴛAllocator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Allocate(this ref Allocator a, uint64 n) => runtime_package.Allocate⁔(ref a, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Allocator @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛMultiObjectTyper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionKind> gvks, bool unversionedType, error err) ObjectKinds(this MultiObjectTyper m, Object obj) => runtime_package.ObjectKinds⁔(m, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Recognizes(this MultiObjectTyper m, schema.GroupVersionKind gvk) => runtime_package.Recognizes⁔(m, gvk);
}
partial class runtimeᴛNegotiateError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this NegotiateError e) => runtime_package.Error⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NegotiateError @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛNoopDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Object, ж<schema.GroupVersionKind>, error) Decode(this NoopDecoder n, slice<byte> data, ж<schema.GroupVersionKind> Ꮡgvk, Object into) => runtime_package.Decode⁔(n, data, Ꮡgvk, into);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NoopDecoder @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛNoopEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Encode(this NoopEncoder n, Object obj, io.Writer w) => runtime_package.Encode⁔(n, obj, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Identifier Identifier(this NoopEncoder n) => runtime_package.Identifier⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NoopEncoder @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛPair {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Pair @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛRawExtension {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string guessContentType(this RawExtension re) => runtime_package.guessContentType⁔(re);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<RawExtension> Ꮡre, slice<byte> @in) => runtime_package.UnmarshalJSON⁔(Ꮡre, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ж<RawExtension> Ꮡre, slice<byte> @in) => runtime_package.UnmarshalCBOR⁔(Ꮡre, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this RawExtension re) => runtime_package.MarshalJSON⁔(re);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this RawExtension re) => runtime_package.MarshalCBOR⁔(re);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref RawExtension m) => runtime_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<RawExtension> Ꮡm) => runtime_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<RawExtension> Ꮡm, slice<byte> dAtA) => runtime_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref RawExtension m, slice<byte> dAtA) => runtime_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<RawExtension> Ꮡm) => runtime_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<RawExtension> Ꮡthis) => runtime_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref RawExtension m, slice<byte> dAtA) => runtime_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void DeepCopyInto(this ж<RawExtension> Ꮡin, ж<RawExtension> Ꮡout) => runtime_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RawExtension> DeepCopy(this ж<RawExtension> Ꮡin) => runtime_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this RawExtension @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛScheme {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Δconversion.Converter> Converter(this ref Scheme s) => runtime_package.Converter⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddUnversionedTypes(this ref Scheme s, schema.GroupVersion version, params ꓸꓸꓸObject typesʗp) => runtime_package.AddUnversionedTypes⁔(ref s, version, typesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddKnownTypes(this ref Scheme s, schema.GroupVersion gv, params ꓸꓸꓸObject typesʗp) => runtime_package.AddKnownTypes⁔(ref s, gv, typesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddKnownTypeWithName(this ref Scheme s, schema.GroupVersionKind gvk, Object obj) => runtime_package.AddKnownTypeWithName⁔(ref s, gvk, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, reflect.Type> KnownTypes(this ref Scheme s, schema.GroupVersion gv) => runtime_package.KnownTypes⁔(ref s, gv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<schema.GroupVersion> VersionsForGroupKind(this ref Scheme s, schema.GroupKind gk) => runtime_package.VersionsForGroupKind⁔(ref s, gk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<schema.GroupVersionKind, reflect.Type> AllKnownTypes(this ref Scheme s) => runtime_package.AllKnownTypes⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionKind>, bool, error) ObjectKinds(this ref Scheme s, Object obj) => runtime_package.ObjectKinds⁔(ref s, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Recognizes(this ref Scheme s, schema.GroupVersionKind gvk) => runtime_package.Recognizes⁔(ref s, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (bool, bool) IsUnversioned(this ref Scheme s, Object obj) => runtime_package.IsUnversioned⁔(ref s, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Object, error) New(this ref Scheme s, schema.GroupVersionKind kind) => runtime_package.New⁔(ref s, kind);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error AddIgnoredConversionType(this ref Scheme s, any from, any to) => runtime_package.AddIgnoredConversionType⁔(ref s, from, to);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error AddConversionFunc(this ref Scheme s, any a, any b, Δconversion.ConversionFunc fn) => runtime_package.AddConversionFunc⁔(ref s, a, b, fn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error AddGeneratedConversionFunc(this ref Scheme s, any a, any b, Δconversion.ConversionFunc fn) => runtime_package.AddGeneratedConversionFunc⁔(ref s, a, b, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AddFieldLabelConversionFunc(this ref Scheme s, schema.GroupVersionKind gvk, FieldLabelConversionFunc conversionFunc) => runtime_package.AddFieldLabelConversionFunc⁔(ref s, gvk, conversionFunc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddTypeDefaultingFunc(this ref Scheme s, Object srcType, Action<any> fn) => runtime_package.AddTypeDefaultingFunc⁔(ref s, srcType, fn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Default(this ref Scheme s, Object src) => runtime_package.Default⁔(ref s, src);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddValidationFunc(this ref Scheme s, Object srcType, Func<context.Context, operation.Operation, any, any, field.ErrorList> fn) => runtime_package.AddValidationFunc⁔(ref s, srcType, fn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static field.ErrorList Validate(this ref Scheme s, context.Context ctx, map<@string, bool> options, Object @object, params ꓸꓸꓸstring subresourcesʗp) => runtime_package.Validate⁔(ref s, ctx, options, @object, subresourcesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static field.ErrorList ValidateUpdate(this ref Scheme s, context.Context ctx, map<@string, bool> options, Object @object, Object oldObject, params ꓸꓸꓸstring subresourcesʗp) => runtime_package.ValidateUpdate⁔(ref s, ctx, options, @object, oldObject, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasValidationFunc(this ref Scheme s, Object obj) => runtime_package.HasValidationFunc⁔(ref s, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Convert(this ref Scheme s, any @in, any @out, any context) => runtime_package.Convert⁔(ref s, @in, @out, context);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string, @string, error) ConvertFieldLabel(this ref Scheme s, schema.GroupVersionKind gvk, @string label, @string value) => runtime_package.ConvertFieldLabel⁔(ref s, gvk, label, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Object, error) ConvertToVersion(this ref Scheme s, Object @in, GroupVersioner target) => runtime_package.ConvertToVersion⁔(ref s, @in, target);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Object, error) UnsafeConvertToVersion(this ref Scheme s, Object @in, GroupVersioner target) => runtime_package.UnsafeConvertToVersion⁔(ref s, @in, target);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Object, error) convertToVersion(this ref Scheme s, bool copy, Object @in, GroupVersioner target) => runtime_package.convertToVersion⁔(ref s, copy, @in, target);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Object, error) unstructuredToTyped(this ref Scheme s, Unstructured @in) => runtime_package.unstructuredToTyped⁔(ref s, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Δconversion.Meta> generateConvertMeta(this ref Scheme s, any @in) => runtime_package.generateConvertMeta⁔(ref s, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetVersionPriority(this ref Scheme s, params ꓸꓸꓸschemaꓸGroupVersion versionsʗp) => runtime_package.SetVersionPriority⁔(ref s, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<schema.GroupVersion> PrioritizedVersionsForGroup(this ref Scheme s, @string group) => runtime_package.PrioritizedVersionsForGroup⁔(ref s, group);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<schema.GroupVersion> PrioritizedVersionsAllGroups(this ref Scheme s) => runtime_package.PrioritizedVersionsAllGroups⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<schema.GroupVersion> PreferredVersionAllGroups(this ref Scheme s) => runtime_package.PreferredVersionAllGroups⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsGroupRegistered(this ref Scheme s, @string group) => runtime_package.IsGroupRegistered⁔(ref s, group);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsVersionRegistered(this ref Scheme s, schema.GroupVersion version) => runtime_package.IsVersionRegistered⁔(ref s, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addObservedVersion(this ref Scheme s, schema.GroupVersion version) => runtime_package.addObservedVersion⁔(ref s, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ref Scheme s) => runtime_package.Name⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string, error) ToOpenAPIDefinitionName(this ref Scheme s, schema.GroupVersionKind groupVersionKind) => runtime_package.ToOpenAPIDefinitionName⁔(ref s, groupVersionKind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Scheme @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛSchemeBuilder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AddToScheme(this ref SchemeBuilder sb, ж<Scheme> Ꮡs) => runtime_package.AddToScheme⁔(ref sb, Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Register(this ref SchemeBuilder sb, params variadic<Func<ж<Scheme>, error>> funcsʗp) => runtime_package.Register⁔(ref sb, funcsʗp);
}
partial class runtimeᴛSerializerInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SerializerInfo @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛSimpleAllocator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Allocate(this ref SimpleAllocator sa, uint64 n) => runtime_package.Allocate⁔(ref sa, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SimpleAllocator @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛStreamSerializerInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StreamSerializerInfo @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛTypeMeta {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref TypeMeta m) => runtime_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<TypeMeta> Ꮡm) => runtime_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<TypeMeta> Ꮡm, slice<byte> dAtA) => runtime_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref TypeMeta m, slice<byte> dAtA) => runtime_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<TypeMeta> Ꮡm) => runtime_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<TypeMeta> Ꮡthis) => runtime_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref TypeMeta m, slice<byte> dAtA) => runtime_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref TypeMeta obj, schema.GroupVersionKind gvk) => runtime_package.SetGroupVersionKind⁔(ref obj, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref TypeMeta obj) => runtime_package.GroupVersionKind⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<TypeMeta> Ꮡobj) => runtime_package.GetObjectKind⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TypeMeta @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛUnknown {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Unknown> Ꮡe, slice<byte> @in) => runtime_package.UnmarshalJSON⁔(Ꮡe, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Unknown e) => runtime_package.MarshalJSON⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Unknown m) => runtime_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Unknown> Ꮡm) => runtime_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Unknown> Ꮡm, slice<byte> dAtA) => runtime_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Unknown m, slice<byte> dAtA) => runtime_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Unknown> Ꮡm) => runtime_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Unknown> Ꮡthis) => runtime_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Unknown m, slice<byte> dAtA) => runtime_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToWriter(this ж<Unknown> Ꮡm, io.Writer w, nint rawSize, Func<io.Writer, (nint, error)> writeRaw) => runtime_package.MarshalToWriter⁔(Ꮡm, w, rawSize, writeRaw);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (nint, error) NestedMarshalTo(this ж<Unknown> Ꮡm, slice<byte> data, ProtobufMarshaller b, uint64 size) => runtime_package.NestedMarshalTo⁔(Ꮡm, data, b, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Unknown> Ꮡin, ж<Unknown> Ꮡout) => runtime_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Unknown> DeepCopy(this ж<Unknown> Ꮡin) => runtime_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Object DeepCopyObject(this ж<Unknown> Ꮡin) => runtime_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Unknown @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛWithVersionEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Encode(this WithVersionEncoder e, Object obj, io.Writer stream) => runtime_package.Encode⁔(e, obj, stream);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WithVersionEncoder @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛWithoutVersionDecoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (Object, ж<schema.GroupVersionKind>, error) Decode(this WithoutVersionDecoder d, slice<byte> data, ж<schema.GroupVersionKind> Ꮡdefaults, Object into) => runtime_package.Decode⁔(d, data, Ꮡdefaults, into);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WithoutVersionDecoder @in) => runtime_package.OpenAPIModelName⁔(@in);
}
partial class runtimeᴛbase64Serializer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Encode(this base64Serializer s, Object obj, io.Writer stream) => runtime_package.Encode⁔(s, obj, stream);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error doEncode(this base64Serializer s, Object obj, io.Writer stream) => runtime_package.doEncode⁔(s, obj, stream);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Identifier Identifier(this base64Serializer s) => runtime_package.Identifier⁔(s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Object, ж<schema.GroupVersionKind>, error) Decode(this base64Serializer s, slice<byte> data, ж<schema.GroupVersionKind> Ꮡdefaults, Object into) => runtime_package.Decode⁔(s, data, Ꮡdefaults, into);
}
partial class runtimeᴛbuffer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addLine(this ref buffer b, @string line, nint indent) => runtime_package.addLine⁔(ref b, line, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error flushLines(this ref buffer b, io.Writer w) => runtime_package.flushLines⁔(ref b, w);
}
partial class runtimeᴛclientNegotiator {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Encoder, error) Encoder(this ref clientNegotiator n, @string contentType, map<@string, @string> @params) => runtime_package.Encoder⁔(ref n, contentType, @params);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Decoder, error) Decoder(this ref clientNegotiator n, @string contentType, map<@string, @string> @params) => runtime_package.Decoder⁔(ref n, contentType, @params);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Decoder, Serializer, Framer, error) StreamDecoder(this ref clientNegotiator n, @string contentType, map<@string, @string> @params) => runtime_package.StreamDecoder⁔(ref n, contentType, @params);
}
partial class runtimeᴛdefaultFramer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.ReadCloser NewFrameReader(this defaultFramer _, io.ReadCloser r) => runtime_package.NewFrameReader⁔(_, r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.Writer NewFrameWriter(this defaultFramer _, io.Writer w) => runtime_package.NewFrameWriter⁔(_, w);
}
partial class runtimeᴛdisabledGroupVersioner {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (schema.GroupVersionKind, bool) KindForGroupVersionKinds(this disabledGroupVersioner _, slice<schema.GroupVersionKind> kinds) => runtime_package.KindForGroupVersionKinds⁔(_, kinds);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Identifier(this disabledGroupVersioner _) => runtime_package.Identifier⁔(_);
}
partial class runtimeᴛencodable {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static schema.ObjectKind GetObjectKind(this encodable e) => runtime_package.GetObjectKind⁔(e);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static Object DeepCopyObject(this encodable e) => runtime_package.DeepCopyObject⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error UnmarshalJSON(this encodable e, slice<byte> @in) => runtime_package.UnmarshalJSON⁔(e, @in);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<byte>, error) MarshalJSON(this encodable e) => runtime_package.MarshalJSON⁔(e);
}
partial class runtimeᴛencoderWithAllocator {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Encode(this ref encoderWithAllocator e, Object obj, io.Writer w) => runtime_package.Encode⁔(ref e, obj, w);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static Identifier Identifier(this ref encoderWithAllocator e) => runtime_package.Identifier⁔(ref e);
}
partial class runtimeᴛequivalentResourceRegistry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<schema.GroupVersionResource> EquivalentResourcesFor(this ж<equivalentResourceRegistry> Ꮡr, schema.GroupVersionResource resource, @string subresource) => runtime_package.EquivalentResourcesFor⁔(Ꮡr, resource, subresource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static schema.GroupVersionKind KindFor(this ж<equivalentResourceRegistry> Ꮡr, schema.GroupVersionResource resource, @string subresource) => runtime_package.KindFor⁔(Ꮡr, resource, subresource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RegisterKindFor(this ж<equivalentResourceRegistry> Ꮡr, schema.GroupVersionResource resource, @string subresource, schema.GroupVersionKind kind) => runtime_package.RegisterKindFor⁔(Ꮡr, resource, subresource, kind);
}
partial class runtimeᴛfromUnstructuredContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pushMatchedKeyTracker(this ref fromUnstructuredContext c) => runtime_package.pushMatchedKeyTracker⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void recordMatchedKey(this ref fromUnstructuredContext c, @string key) => runtime_package.recordMatchedKey⁔(ref c, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void popAndVerifyMatchedKeys(this ref fromUnstructuredContext c, reflect.Value mapValue) => runtime_package.popAndVerifyMatchedKeys⁔(ref c, mapValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void recordUnknownField(this ref fromUnstructuredContext c, @string field) => runtime_package.recordUnknownField⁔(ref c, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pushIndex(this ref fromUnstructuredContext c, nint index) => runtime_package.pushIndex⁔(ref c, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pushKey(this ref fromUnstructuredContext c, @string key) => runtime_package.pushKey⁔(ref c, key);
}
partial class runtimeᴛinternalGroupVersioner {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (schema.GroupVersionKind, bool) KindForGroupVersionKinds(this internalGroupVersioner _, slice<schema.GroupVersionKind> kinds) => runtime_package.KindForGroupVersionKinds⁔(_, kinds);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Identifier(this internalGroupVersioner _) => runtime_package.Identifier⁔(_);
}
partial class runtimeᴛmissingKindErr {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref missingKindErr k) => runtime_package.Error⁔(ref k);
}
partial class runtimeᴛmissingVersionErr {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref missingVersionErr k) => runtime_package.Error⁔(ref k);
}
partial class runtimeᴛmultiGroupVersioner {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (schema.GroupVersionKind, bool) KindForGroupVersionKinds(this multiGroupVersioner v, slice<schema.GroupVersionKind> kinds) => runtime_package.KindForGroupVersionKinds⁔(v, kinds);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Identifier(this multiGroupVersioner v) => runtime_package.Identifier⁔(v);
}
partial class runtimeᴛnondeterministicEncoderToEncoderAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Encode(this nondeterministicEncoderToEncoderAdapter e, Object obj, io.Writer w) => runtime_package.Encode⁔(e, obj, w);
}
partial class runtimeᴛnotRegisteredErr {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref notRegisteredErr k) => runtime_package.Error⁔(ref k);
}
partial class runtimeᴛparameterCodec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error DecodeParameters(this ref parameterCodec c, url.Values parametersʗp, schema.GroupVersion from, Object into) => runtime_package.DecodeParameters⁔(ref c, parametersʗp, from, into);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (url.Values, error) EncodeParameters(this ref parameterCodec c, Object obj, schema.GroupVersion to) => runtime_package.EncodeParameters⁔(ref c, obj, to);
}
partial class runtimeᴛsimpleNegotiatedSerializer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<SerializerInfo> SupportedMediaTypes(this ref simpleNegotiatedSerializer n) => runtime_package.SupportedMediaTypes⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Encoder EncoderForVersion(this ref simpleNegotiatedSerializer n, Encoder e, GroupVersioner _) => runtime_package.EncoderForVersion⁔(ref n, e, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Decoder DecoderToVersion(this ref simpleNegotiatedSerializer n, Decoder d, GroupVersioner _gv) => runtime_package.DecoderToVersion⁔(ref n, d, _gv);
}
partial class runtimeᴛspliceBuffer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Splice(this ref spliceBuffer sb, slice<byte> raw) => runtime_package.Splice⁔(ref sb, raw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this ref spliceBuffer sb, slice<byte> p) => runtime_package.Write⁔(ref sb, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Reset(this ref spliceBuffer sb) => runtime_package.Reset⁔(ref sb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> Bytes(this ref spliceBuffer sb) => runtime_package.Bytes⁔(ref sb);
}
partial class runtimeᴛstrictDecodingError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref strictDecodingError e) => runtime_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<error> Errors(this ref strictDecodingError e) => runtime_package.Errors⁔(ref e);
}
partial class runtimeᴛunsafeObjectConvertor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Object, error) ConvertToVersion(this unsafeObjectConvertor c, Object @in, GroupVersioner outVersion) => runtime_package.ConvertToVersion⁔(c, @in, outVersion);
}
partial class runtimeᴛunstructuredConverter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error FromUnstructuredWithValidation(this ref unstructuredConverter c, map<@string, any> u, any obj, bool returnUnknownFields) => runtime_package.FromUnstructuredWithValidation⁔(ref c, u, obj, returnUnknownFields);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error FromUnstructured(this ref unstructuredConverter c, map<@string, any> u, any obj) => runtime_package.FromUnstructured⁔(ref c, u, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (map<@string, any>, error) ToUnstructured(this ref unstructuredConverter c, any obj) => runtime_package.ToUnstructured⁔(ref c, obj);
}
// </MethodForwarders>
