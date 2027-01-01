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
using bytes = go.bytes_package;
using io = go.io_package;
using reflect = go.reflect_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.fxamacker.cbor.v2.cbor_package;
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
[assembly: GoImplement<ByteString, Marshaler>(Pointer = true)]
[assembly: GoImplement<ByteString, Marshaler>]
[assembly: GoImplement<ByteString, Unmarshaler>(Pointer = true)]
[assembly: GoImplement<ByteStringExpectedFormatError, error>(Pointer = true)]
[assembly: GoImplement<DupMapKeyError, error>(Pointer = true)]
[assembly: GoImplement<ExtraneousDataError, error>(Pointer = true)]
[assembly: GoImplement<InadmissibleTagContentTypeError, error>(Pointer = true)]
[assembly: GoImplement<IndefiniteLengthError, error>(Pointer = true)]
[assembly: GoImplement<InvalidMapKeyTypeError, error>(Pointer = true)]
[assembly: GoImplement<InvalidUnmarshalError, error>(Pointer = true)]
[assembly: GoImplement<MarshalerError, error>(Pointer = true)]
[assembly: GoImplement<MaxArrayElementsError, error>(Pointer = true)]
[assembly: GoImplement<MaxMapPairsError, error>(Pointer = true)]
[assembly: GoImplement<MaxNestedLevelError, error>(Pointer = true)]
[assembly: GoImplement<RawMessage, Marshaler>(Pointer = true)]
[assembly: GoImplement<RawMessage, Marshaler>]
[assembly: GoImplement<RawMessage, Unmarshaler>(Pointer = true)]
[assembly: GoImplement<RawTag, Marshaler>(Pointer = true)]
[assembly: GoImplement<RawTag, Marshaler>]
[assembly: GoImplement<RawTag, Unmarshaler>(Pointer = true)]
[assembly: GoImplement<SemanticError, error>(Pointer = true)]
[assembly: GoImplement<SimpleValue, Marshaler>(Pointer = true)]
[assembly: GoImplement<SimpleValue, Marshaler>]
[assembly: GoImplement<SimpleValue, Unmarshaler>(Pointer = true)]
[assembly: GoImplement<SyntaxError, error>(Pointer = true)]
[assembly: GoImplement<TagsMdError, error>(Pointer = true)]
[assembly: GoImplement<TranscodeError, error>(Pointer = true)]
[assembly: GoImplement<UnacceptableDataItemError, error>(Pointer = true)]
[assembly: GoImplement<UnknownFieldError, error>(Pointer = true)]
[assembly: GoImplement<UnmarshalTypeError, error>(Pointer = true)]
[assembly: GoImplement<UnsupportedTypeError, error>(Pointer = true)]
[assembly: GoImplement<UnsupportedValueError, error>(Pointer = true)]
[assembly: GoImplement<WrongTagError, error>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bytewiseFieldSorter, sort_package.Interface>(Pointer = true)]
[assembly: GoImplement<bytewiseKeyValueSorter, sort_package.Interface>(Pointer = true)]
[assembly: GoImplement<decMode, DecMode>(Pointer = true)]
[assembly: GoImplement<diagMode, DiagMode>(Pointer = true)]
[assembly: GoImplement<encMode, EncMode>(Pointer = true)]
[assembly: GoImplement<encMode, UserBufferEncMode>(Pointer = true)]
[assembly: GoImplement<indexFieldSorter, sort_package.Interface>(Pointer = true)]
[assembly: GoImplement<lengthFirstFieldSorter, sort_package.Interface>(Pointer = true)]
[assembly: GoImplement<lengthFirstKeyValueSorter, sort_package.Interface>(Pointer = true)]
[assembly: GoImplement<nameLevelAndTagFieldSorter, sort_package.Interface>(Pointer = true)]
[assembly: GoImplement<syncTagSet, TagSet>(Pointer = true)]
[assembly: GoImplement<tagSet, tagProvider>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Decoder))]
[assembly: GoFieldAccess(typeof(SimpleValueRegistry))]
[assembly: GoFieldAccess(typeof(UnmarshalTypeError))]
[assembly: GoFieldAccess(typeof(decMode))]
[assembly: GoFieldAccess(typeof(decoder))]
[assembly: GoFieldAccess(typeof(decodingField))]
[assembly: GoFieldAccess(typeof(decodingStructType))]
[assembly: GoFieldAccess(typeof(diagMode))]
[assembly: GoFieldAccess(typeof(encMode))]
[assembly: GoFieldAccess(typeof(encodingField))]
[assembly: GoFieldAccess(typeof(encodingStructType))]
[assembly: GoFieldAccess(typeof(field))]
[assembly: GoFieldAccess(typeof(mapKeyValueEncodeFunc))]
[assembly: GoFieldAccess(typeof(syncTagSet))]
[assembly: GoFieldAccess(typeof(tagItem))]
[assembly: GoFieldAccess(typeof(typeInfo))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/bytestring.go", "bytestring.cs", "AAwmgqiCgpaWgoKUAAIQgoKmnoKCpq6igqqCgqaWgqaCgg==")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/cache.go", "cache.cs", "ADRqgpSCppSClIKClJSCgoKCgoKCgoKmlLSCtgAKFoKCgoKUppSUgqaClIKGgoK2griCgpaCpoKUloKmgpSm7MqCpoKChoKCtoK47LiCAAsYopSkpAAIEIKmgqaC7oKmgqaCgpSmgoKCgpSmlIKmgoKUlIKUgoKWgoKCgqiChoK2gqaCgpSClIKSlJSCgpKCmoKGpqiCuoKClIKCgoKm7oKmgoKCgpKCgoK4uIKmgoKClIKCpoKClIKCpoKCgg==", "", "", "129=Error/1/1/1,New/1/1/1;143=Errorf/1/1/1;152=Errorf/1/1/1;161=getTypeInfo/1/1/2;182=Error/1/1/1,New/1/1/1;191=getTypeInfo/1/1/2;304=Error/1/1/1,New/1/1/1;335=getAdditionalInformation/1/1/1")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/common.go", "common.cs", "ABYygpSkpKSkpKSkpAAXPoIABSCCpoKmgqaCABEugoKCgoKYgoKWgsqogsqoggAGEAACEKY=", "", "", "124=String/1/1/3;133=String/1/1/3;142=String/1/1/5,Sprintf/1/1/1")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/decode.go", "decode.cs", "ABvWAYIAAhKCAAIeggACEoIADiaCAAkWgoKClJSClAAGEoIABxKCAAYQggAHFoIABxaCpoKUpqamyIIACRyK7oKmgoLeAAg2ggAIIIIACCCCAApSggAIOoIACSKCAAgmggAIJoIACCSCAAkuggAIIIIACCaCAAkuggAGFoKCgpSCvqKCgoKmAAgiggAIJIIACCCCAApCggAIJIIACCSCAAgkggAhqgKCuoKClIKUhMqCuqiCgpSCgqiCgoKCgqaUgqaogoKUgoKUggAMIoKCgpSogoKmgqaCpoKmgqaCpoKCgqiCgoKogoKCqIKmgqaCpoKmgqaGpoKmgqaClIKCpoKmgqaCpoKmgqaCpoKmgqYAHj4AK6IBloKChqYAH0qCloKCgoKmAAISopaCgpiCqIKoAAIeggACEoKCqIIACTCEgpSCgoKClIKqtoKCgqaChIKWhIKCgoKUlIKChIKCAAYSgoKCgpSUqIKCgoKCuoKCgoKCppSClIKClKamhIKUgoKUgpSmpqqClMqCgoKCgsqCgriUlIKmgoSCgoKUgoKU3IKmgoKClIKmgoKUpoKUgqaCpoKmgtyWqKYACAqCloKUgoKUgpSClAAGEIKCgpSCgpSClIKUAAYSgoKC2qaUpKSmgqaUpKSCpqaihIKmgoKCqJaCgqaCqoSAgoSCgpSCgqiCgoK4goLIgKSCgoKClJSmgoKUgoKkpoKC3KaCgobc3KaCgpS2tramhJSCgtym3IKCgqaClIKCgpSCqoKCgqaClIKCgpSCrKKCgqaClICCgoKCgqKUpIKqpIKCgoKCgsyCgoKCgqaUgpSUlKaC7qaCgoKUpgAIDpSEgoKUgu6ClKaCpoKCgpSCgpSUlIKUgoKmpoaUgoLYgoKUpoKClJSCgoKmlKaCmoKClKaCmoKClAAIDoKUgpSmgoKClIKUqoSCgpTIhIKCgpSCgoKCgpS6goKClIKUpoKCyoKmlqimgqaCpoLYtoKCgoKUlKaugoKCgoKWgoKCgpSuAAAQlIKmlIKCpoKCpoKCquiIppSCgoKUpoKCgpSmgoKClNisgoKCgoKClJaCgoKCgoKClJSUpqKCgoKClIKCgoKCgpSUlKaygoKCgpSClIKCgoKCuKaygoKCgoKCgoSCgqaUqIKCpqaigoKCgoKCgpCEgoKUgqiCgoKClIKClIK6goKUqJaCgoKCgoSCgpSUtqaygoKCgoKClJSCgoKCgoKCgoKCgoK4kISCgoKUgoKUgqiCgoKCgoKCpoKClILMgoKClIKClKiWgoKCgoKCgoSCgpSUlLamsoKCpoKCgu6CgoKCgpSCgoLcgoKWgoKUhIKUgpSClIKCuIKCgoKUyqiCgoK8hISCqoSEgqrClIKUgoSClIKUgoK4goKClKamsoKCpoKCggAGEIKCloKCgoaClLqUlJSCmIKCppSCgoKCgoKUgqaogIKUlIKUtKSC6oCC2JSCgoKC3IKUlIKCgtyClKiAgpSUgpS0pILqgILcgu6ChIKCgoKWgoKmpoCC+qqkgoKCpoKUpoKClKqClIKUgoKClOqUtoLIgsjY3IKCqMKCgpSCpoKCgqaCgoKCpoKCgoKmgoKCgpSmgoKCgoKUgqyCgoKUpoKCgqaCpoLsgoKCgoKCgoKCloKUgqSmgpSC3ILcgqaC3IKmgoKmgoKClKaClILcgqaCgqSCgoKUpoKCgpSmgpSC3IKkpoKCgoKIppSCgoKChoKUpqaCgqaCgoSClIKUgoKCgpaCgqaUpoSCgoKGgpSmpoKCpqaCnKbIgpSmlIKk1gACEoKUpoKCtg==", "605-611:1;1671-1673:1;2120-2122:1;2619-2626:1;2687-2694:1", "", "512=Invoke/1/1/6;548=Itoa/2/3/1,Itoa/3/3/1;554=Itoa/2/3/1,Itoa/3/3/1;560=Itoa/2/3/1,Itoa/3/3/1;583=Kind/1/3/1,Kind/2/3/2,Elem/1/1/2,Kind/3/3/2;843=PointerTo/1/1/1,Implements/2/2/1;929=String/1/2/1,String/2/2/2;959=String/1/3/1,String/2/3/2,String/3/3/3;1001=String/1/1/1,FormatInt/1/1/2;1040=String/1/4/1,String/2/4/2,String/3/4/3,Type/1/1/3,String/4/4/3;1062=String/1/4/1,String/2/4/2,String/3/4/3,Type/1/1/3,String/4/4/3;1192=String/1/2/1,String/2/2/2,Sprintf/1/1/3;1204=String/1/2/1,String/2/2/2;1210=String/1/2/1,String/2/2/2,Sprintf/1/1/3;1243=String/1/2/1,String/2/2/2,Sprintf/1/1/3;1358=String/1/2/1,TypeOf/1/1/2,String/2/2/2,FormatUint/1/1/3;1393=String/1/3/1,TypeOf/1/1/2,String/2/3/2,String/3/3/3;1555=String/1/1/1,FormatInt/1/1/2;1972=String/1/2/1,String/2/2/2;1989=String/1/2/1,String/2/2/2;2099=String/1/2/1,String/2/2/2;2190=String/1/2/1,TypeOf/1/1/2,String/2/2/2,FormatUint/1/1/3;2204=String/1/2/1,TypeOf/1/1/2,String/2/2/2,FormatUint/1/1/3;2249=String/1/3/1,TypeOf/1/1/2,String/2/3/2,String/3/3/3;2464=String/1/3/1,Type/1/2/2,String/2/3/2,FormatUint/1/1/3,Type/2/2/3,String/3/3/3;2471=String/1/3/1,Type/1/2/2,String/2/3/2,FormatUint/1/1/3,Type/2/2/3,String/3/3/3;2482=String/1/3/1,Type/1/2/2,String/2/3/2,FormatUint/1/1/3,Type/2/2/3,String/3/3/3;2509=String/1/3/1,Type/1/2/2,String/2/3/2,FormatInt/1/1/3,Type/2/2/3,String/3/3/3;2544=String/1/3/1,Type/1/2/2,String/2/3/2,FormatFloat/1/1/3,Type/2/2/3,String/3/3/3", "", "1071:71,1072:21,1517:64,1518:21")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/decode_map_utils.go", "decode_map_utils.cs", "AA8qgoKClIKUroqClIKUqoKCgoKUgqYAAhAAAhKUgqaCgpSClKiC")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/diagnose.go", "diagnose.cs", "ACdsggAOWIK2goKmyoKmABQsggAMHKKooracgqiCAAgSgu6EgoKkgpSCgsiClKbaooKCpoSmpoKCgoKmgoKWgoKCloKmgsiUgoKCpoSCuIKmgpSCgoKmgoK4gqaClIKCgqaEgIK2loCCyIKmgpSCkqaChIKCgoKSpoKSpoKmgoKUpoKClIKClIKmgqaCgpSCgpaAgqSEgIK2gqaClICC7IKCkqaAgu6CgoKCkqaSgoKUgtiClIKmgqaCpoKqpoKSgtiogoKCgoKCgoKCtpKUgoKCpoKEgoKCgsqUgoKCgpSUgoKClIKUlIKCgoKUgqaCgoKCgoKCpoKCgoKCgoKmgoKCgoKCgqr+gpSCgpSUlLS0tLa2toKmgpSmtoKCtqaCpoKClIKUgqSCpIKk6IKUgqSCpIKk6IKUgqSCpILagoKChIKCpqiCgpSCgriUgpSCpoKmgsg=", "", "", "66=decMode/1/1/4;364=String/1/1/3;380=String/1/1/3")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/encode.go", "encode.cs", "ABrCAYIAAhSCAAsggqqCAAgSgqaCAAYSggAGEoIADVKCAAccgpSmpAAIMIIACzyCAAkoggAMcoIACSyCAAgkggAIMoIACCCCAAk4gpSmpqakAAgkggAIIIIACCKCABeqAYIACCaCAAkoggAIMIIABxKCuIK4gqiCgpSClIKCloKCgoKCpoKClKiCqIKClIKUgoKUgqaCgpSClIKUgpSClIKUgpSClIKUgpSClIKUgoKUgpSCgpSClIKUgpQAFSwAKGAAARAABxAABxAABxAACBiClKampqoAChaCABUslIKCgqasgpSCgqaClIIAAhSCgpSogqiUgoLIgqaigu6ihIKUgoKCpqaygpSCgpSCprKClIKCgpSCgqaygpSCprKClIKClIKUgoaCgoKCooKmgoKCgpa2goLGhoKCgoKCgryCgoKCooKmooKUpoKUlKSClKailIKmgpSCpqaCgoKCgpaEloKCgoKEhJaCpoKCgoKWhJSCyKKCgoKCgoKmooKCgoKigqaigoKCgqKCprKCgoKUgpSClIKClIKCgpSUgqaygpSCgoLusoKUgoKUgpSCgpSCgoKmAAgYsoKClIKUgoKmgoKmgoKUgoKUmIKClIKUqoKCgpSUAA0igqaCpoKCAAcQgqaCpoKCgpSmpIKCgoKUgoKCmIKCpqKCpsKCgqaCppSCgpSCgpaEgpSCuIKmpsKCgqaUgoKmgqqUgoKClIKCloiCpoKCgpSCpoKCgpSCuIKUpoKmpoSogoKCpoasgoKCmIKmooKClKaygoKClIKCgpSUlIKmgoKmgoKClIKmgqaCpoLIsoKmgoKChKaCgoSCloK4goKWhIKCggAHELKCpoKCgoKClIKClIKUgoKmooKmgoKCgpSCgpQABxCygqaCgoKCgpSCgpSCpoKCpqKCpoKCgoKUgoKUAAcQsoKmgoKCgoKmgoKmlIKmkqiCgoKmpqKCqqaygpSCgoKClIKCqIKCgqaCprKCppSEgqiUmJSCtIK4qKKCgoKmgoK4gqaCgoKCgoKmgoKCgoKCpoKCgoKC/JKSkpKSloKCgpSUpqampqakgpSChLiStoKEuJK2goa4ksiUpqampqaClKaCgpS2goKUqICCgoKCyKakpoKClIKClJKClIKClLiCpoKmgqaCpoKmgqaCpoKmgqaCpqKCgqaCpoKmgqaCloKCloiCuIKClIKmpoKCqISCgoL+nISUpKSkpKTMgpSUgsiUgsiqgoKUqIKogoSCgpSogoSUqIKCgpQ=", "1505-1509:1;1553-1556:1;2008-2016:1;2019-2027:2;2030-2039:3;2104-2113:1;2183-2186:1", "2014=github.com/fxamacker/cbor/v2.binaryMarshalerEncoder.encode;2015=github.com/fxamacker/cbor/v2.binaryMarshalerEncoder.isEmpty;2025=github.com/fxamacker/cbor/v2.textMarshalerEncoder.encode;2026=github.com/fxamacker/cbor/v2.textMarshalerEncoder.isEmpty;2037=github.com/fxamacker/cbor/v2.jsonMarshalerEncoder.encode;2038=github.com/fxamacker/cbor/v2.jsonMarshalerEncoder.isEmpty;2069=github.com/fxamacker/cbor/v2.arrayEncodeFunc.encode", "45=String/1/1/1,Error/1/1/2", "", "1632:61,1633:13,1644:61,1645:13,1656:61,1657:13")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/encode_map.go", "encode_map.cs", "ABAisoKSgpSCkoKmgoKClICCpICCtqaCgoKUgoCCpIKAgqTupoKCgoKUyoLKgrg=", "19-22:1;24-27:2;77-80:1;83-86:2", "89=github.com/fxamacker/cbor/v2.mapEncodeFunc.encode", "70=Len/1/1/3", "", "23:76,24:9,29:76,30:9")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/simplevalue.go", "simplevalue.cs", "AA4wmAAAFJSmpgAEEIKCpp6CgqasooKmlJSClIKsgg==")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/stream.go", "stream.cs", "ABQwgqiigoSmgp6ClKqCgoSmgoKogqqCrIKClISCgoKClIKmgqiChJS6goKChoKEpgAFGoSCgoKCqIKogoKmgoKCAAgWgqiCgpSClIKCxoKUgoKC6pSSgraCrIKsgqyCrIKogoKUgoKUpoKClIKUtLS0tIKClM6CgoKClKiigpSC")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/structfields.go", "structfields.cs", "AC9ogqaCpoKCgoKmAAYQgqaCpoKCgpaClIKUgpSotICCgoLMlISClIKUhIKogpSUAAQQgoKCgpSCuJaCgoKCiIKopoKolKgAABKClIKCpoKmgoKCgpSCppaCooKCgoKUlIKUlLSCxuqCgqaCgpSCAAgSgpS4rILOsoKClIKChIKCprg=")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/tag.go", "tag.cs", "ABhCgoKmnoKCpqyigqiCppaCgpSWgoKCqIKEgoKmlJSCgqaCgpSCAAkmggAIIIIAGkKEgqaCpoKCuAAJGIKmgoKCpqiCqLKClIKUgoKUgoKCgpSCpoKoooKUgoKmooKCgqaigoKCpqKClIKUgpSClIKUgpSClIKUgqaCloKClIKSlLiSAAcUgg==")]
[assembly: GoPositionMap("github.com/fxamacker/cbor/v2@v2.9.1/valid.go", "valid.cs", "ABQq3t6CAAYQggAGEIIABhCC3oIABxKCroKClIKCgqaogpKCppSCgpSUgoSUgpS2goKmgoKUpoKEpoKCpoK4goKUgoKCgoKUgri2gqaWgoKUgoKCpoLKgpSClIKCqKaogoKCgpSCgpaCgpSClIKmqIKCgoKCgpSCgpSCgpSClIKCgqaCuIKUpu6CgpSCpsKCgqaCgoKUgqaCgoKUgoKClKaCgoKUgoKCgqamgoKClIKCgoKmpoKCgpSCgoKCpqaClKSkqKaClNra", "", "", "180=String/1/1/1;372=String/1/1/1;378=String/1/1/1")]
// </GoSourcePositionMaps>

namespace go.github.com.fxamacker.cbor.v2;

using static go.github.com.fxamacker.cbor.v2.cbor_package;
using bytes = go.bytes_package;
using io = go.io_package;
using reflect = go.reflect_package;
using time = go.time_package;
using ꓸꓸꓸuint64 = variadic<uint64>;

[GoPackage("cbor", ImportPath = "github.com/fxamacker/cbor/v2")]
public static partial class cbor_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface isZeroer {}
    internal partial interface jsonMarshaler {}
    internal partial interface jsonUnmarshaler {}
    internal partial interface unmarshaler {}
    internal partial struct additionalInformation {}
    internal partial struct arrayEncodeFunc {}
    internal partial struct binaryMarshalerEncoder {}
    internal partial struct bytewiseFieldSorter {}
    internal partial struct bytewiseKeyValueSorter {}
    internal partial struct cborType {}
    internal partial struct decMode {}
    internal partial struct decoder {}
    [GoBoxViews] internal partial struct decodingField {}
    internal partial struct decodingFields {}
    internal partial struct decodingStructType {}
    internal partial struct diagMode {}
    internal partial struct diagnose {}
    internal partial struct encMode {}
    internal partial struct encodeFuncs {}
    [GoBoxViews] internal partial struct encodingField {}
    internal partial struct encodingFields {}
    internal partial struct encodingStructType {}
    internal partial struct field {}
    internal partial struct fields {}
    internal partial struct indexFieldSorter {}
    internal partial struct jsonMarshalerEncoder {}
    internal partial struct keyValue {}
    internal partial struct lengthFirstFieldSorter {}
    internal partial struct lengthFirstKeyValueSorter {}
    internal partial struct mapAction {}
    internal partial struct mapEncodeFunc {}
    [GoBoxViews] internal partial struct mapKeyValueEncodeFunc {}
    internal partial struct nameLevelAndTagFieldSorter {}
    internal partial struct specialType {}
    [GoBoxViews] internal partial struct syncTagSet {}
    internal partial struct tagSet {}
    internal partial struct textMarshalerEncoder {}
    internal partial struct typeInfo {}
    public partial interface DecMode {}
    public partial interface DiagMode {}
    public partial interface EncMode {}
    public partial interface Marshaler {}
    public partial interface TagSet {}
    public partial interface Transcoder {}
    public partial interface Unmarshaler {}
    public partial interface UserBufferEncMode {}
    public partial interface tagProvider {}
    public partial struct BigIntConvertMode {}
    public partial struct BigIntDecMode {}
    public partial struct BignumTagMode {}
    public partial struct BinaryMarshalerMode {}
    public partial struct BinaryUnmarshalerMode {}
    public partial struct ByteArrayMode {}
    public partial struct ByteSliceLaterFormatMode {}
    public partial struct ByteString {}
    public partial struct ByteStringEncoding {}
    public partial struct ByteStringExpectedFormatError {}
    public partial struct ByteStringExpectedFormatMode {}
    public partial struct ByteStringToStringMode {}
    public partial struct ByteStringToTimeMode {}
    public partial struct DecOptions {}
    public partial struct DecTagMode {}
    [GoBoxViews] public partial struct Decoder {}
    public partial struct DiagOptions {}
    public partial struct DupMapKeyError {}
    public partial struct DupMapKeyMode {}
    public partial struct EncOptions {}
    public partial struct EncTagMode {}
    public partial struct Encoder {}
    public partial struct ExtraDecErrorCond {}
    public partial struct ExtraneousDataError {}
    public partial struct FieldNameByteStringMode {}
    public partial struct FieldNameMatchingMode {}
    public partial struct FieldNameMode {}
    public partial struct InadmissibleTagContentTypeError {}
    public partial struct IndefLengthMode {}
    public partial struct IndefiniteLengthError {}
    public partial struct InfConvertMode {}
    public partial struct InfMode {}
    public partial struct IntDecMode {}
    public partial struct InvalidMapKeyTypeError {}
    public partial struct InvalidUnmarshalError {}
    public partial struct MapKeyByteStringMode {}
    public partial struct MarshalerError {}
    public partial struct MaxArrayElementsError {}
    public partial struct MaxMapPairsError {}
    public partial struct MaxNestedLevelError {}
    public partial struct NaNConvertMode {}
    public partial struct NaNMode {}
    public partial struct NilContainersMode {}
    public partial struct OmitEmptyMode {}
    public partial struct RawMessage {}
    public partial struct RawTag {}
    public partial struct SemanticError {}
    public partial struct ShortestFloatMode {}
    public partial struct SimpleValue {}
    [GoValueClone("rejected")] public partial struct SimpleValueRegistry {}
    public partial struct SortMode {}
    public partial struct StringMode {}
    public partial struct SyntaxError {}
    public partial struct Tag {}
    public partial struct TagOptions {}
    public partial struct TagsMdError {}
    public partial struct TagsMode {}
    public partial struct TextMarshalerMode {}
    public partial struct TextUnmarshalerMode {}
    public partial struct TimeMode {}
    public partial struct TimeTagToAnyMode {}
    public partial struct TranscodeError {}
    public partial struct UTF8Mode {}
    public partial struct UnacceptableDataItemError {}
    public partial struct UnknownFieldError {}
    public partial struct UnmarshalTypeError {}
    public partial struct UnrecognizedTagToAnyMode {}
    public partial struct UnsupportedTypeError {}
    public partial struct UnsupportedValueError {}
    public partial struct WrongTagError {}
    public partial struct tagItem {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase32() => builtin.initPackage(typeof(go.encoding.base32_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(go.encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(go.encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸhex() => builtin.initPackage(typeof(go.encoding.hex_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸx448ꓸfloat16() => builtin.initPackage(typeof(go.github.com.x448.float16_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbig() => builtin.initPackage(typeof(go.math.big_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(go.math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(cbor_package.BigIntConvertMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛBigIntConvertMode;
[GoMethodHost(typeof(cbor_package.BigIntDecMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛBigIntDecMode;
[GoMethodHost(typeof(cbor_package.BignumTagMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛBignumTagMode;
[GoMethodHost(typeof(cbor_package.BinaryMarshalerMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛBinaryMarshalerMode;
[GoMethodHost(typeof(cbor_package.BinaryUnmarshalerMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛBinaryUnmarshalerMode;
[GoMethodHost(typeof(cbor_package.ByteArrayMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛByteArrayMode;
[GoMethodHost(typeof(cbor_package.ByteSliceLaterFormatMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛByteSliceLaterFormatMode;
[GoMethodHost(typeof(cbor_package.ByteString)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛByteString;
[GoMethodHost(typeof(cbor_package.ByteStringEncoding)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛByteStringEncoding;
[GoMethodHost(typeof(cbor_package.ByteStringExpectedFormatError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛByteStringExpectedFormatError;
[GoMethodHost(typeof(cbor_package.ByteStringExpectedFormatMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛByteStringExpectedFormatMode;
[GoMethodHost(typeof(cbor_package.ByteStringToStringMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛByteStringToStringMode;
[GoMethodHost(typeof(cbor_package.ByteStringToTimeMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛByteStringToTimeMode;
[GoMethodHost(typeof(cbor_package.DecOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛDecOptions;
[GoMethodHost(typeof(cbor_package.DecTagMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛDecTagMode;
[GoMethodHost(typeof(cbor_package.Decoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛDecoder;
[GoMethodHost(typeof(cbor_package.DiagOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛDiagOptions;
[GoMethodHost(typeof(cbor_package.DupMapKeyError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛDupMapKeyError;
[GoMethodHost(typeof(cbor_package.DupMapKeyMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛDupMapKeyMode;
[GoMethodHost(typeof(cbor_package.EncOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛEncOptions;
[GoMethodHost(typeof(cbor_package.EncTagMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛEncTagMode;
[GoMethodHost(typeof(cbor_package.Encoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛEncoder;
[GoMethodHost(typeof(cbor_package.ExtraDecErrorCond)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛExtraDecErrorCond;
[GoMethodHost(typeof(cbor_package.ExtraneousDataError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛExtraneousDataError;
[GoMethodHost(typeof(cbor_package.FieldNameByteStringMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛFieldNameByteStringMode;
[GoMethodHost(typeof(cbor_package.FieldNameMatchingMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛFieldNameMatchingMode;
[GoMethodHost(typeof(cbor_package.FieldNameMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛFieldNameMode;
[GoMethodHost(typeof(cbor_package.InadmissibleTagContentTypeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛInadmissibleTagContentTypeError;
[GoMethodHost(typeof(cbor_package.IndefLengthMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛIndefLengthMode;
[GoMethodHost(typeof(cbor_package.IndefiniteLengthError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛIndefiniteLengthError;
[GoMethodHost(typeof(cbor_package.InfConvertMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛInfConvertMode;
[GoMethodHost(typeof(cbor_package.InfMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛInfMode;
[GoMethodHost(typeof(cbor_package.IntDecMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛIntDecMode;
[GoMethodHost(typeof(cbor_package.InvalidMapKeyTypeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛInvalidMapKeyTypeError;
[GoMethodHost(typeof(cbor_package.InvalidUnmarshalError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛInvalidUnmarshalError;
[GoMethodHost(typeof(cbor_package.MapKeyByteStringMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛMapKeyByteStringMode;
[GoMethodHost(typeof(cbor_package.MarshalerError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛMarshalerError;
[GoMethodHost(typeof(cbor_package.MaxArrayElementsError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛMaxArrayElementsError;
[GoMethodHost(typeof(cbor_package.MaxMapPairsError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛMaxMapPairsError;
[GoMethodHost(typeof(cbor_package.MaxNestedLevelError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛMaxNestedLevelError;
[GoMethodHost(typeof(cbor_package.NaNConvertMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛNaNConvertMode;
[GoMethodHost(typeof(cbor_package.NaNMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛNaNMode;
[GoMethodHost(typeof(cbor_package.NilContainersMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛNilContainersMode;
[GoMethodHost(typeof(cbor_package.OmitEmptyMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛOmitEmptyMode;
[GoMethodHost(typeof(cbor_package.RawMessage)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛRawMessage;
[GoMethodHost(typeof(cbor_package.RawTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛRawTag;
[GoMethodHost(typeof(cbor_package.SemanticError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛSemanticError;
[GoMethodHost(typeof(cbor_package.ShortestFloatMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛShortestFloatMode;
[GoMethodHost(typeof(cbor_package.SimpleValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛSimpleValue;
[GoMethodHost(typeof(cbor_package.SortMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛSortMode;
[GoMethodHost(typeof(cbor_package.StringMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛStringMode;
[GoMethodHost(typeof(cbor_package.SyntaxError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛSyntaxError;
[GoMethodHost(typeof(cbor_package.TagsMdError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛTagsMdError;
[GoMethodHost(typeof(cbor_package.TagsMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛTagsMode;
[GoMethodHost(typeof(cbor_package.TextMarshalerMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛTextMarshalerMode;
[GoMethodHost(typeof(cbor_package.TextUnmarshalerMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛTextUnmarshalerMode;
[GoMethodHost(typeof(cbor_package.TimeMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛTimeMode;
[GoMethodHost(typeof(cbor_package.TimeTagToAnyMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛTimeTagToAnyMode;
[GoMethodHost(typeof(cbor_package.TranscodeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛTranscodeError;
[GoMethodHost(typeof(cbor_package.UTF8Mode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛUTF8Mode;
[GoMethodHost(typeof(cbor_package.UnacceptableDataItemError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛUnacceptableDataItemError;
[GoMethodHost(typeof(cbor_package.UnknownFieldError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛUnknownFieldError;
[GoMethodHost(typeof(cbor_package.UnmarshalTypeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛUnmarshalTypeError;
[GoMethodHost(typeof(cbor_package.UnrecognizedTagToAnyMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛUnrecognizedTagToAnyMode;
[GoMethodHost(typeof(cbor_package.UnsupportedTypeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛUnsupportedTypeError;
[GoMethodHost(typeof(cbor_package.UnsupportedValueError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛUnsupportedValueError;
[GoMethodHost(typeof(cbor_package.WrongTagError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛWrongTagError;
[GoMethodHost(typeof(cbor_package.additionalInformation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛadditionalInformation;
[GoMethodHost(typeof(cbor_package.arrayEncodeFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛarrayEncodeFunc;
[GoMethodHost(typeof(cbor_package.binaryMarshalerEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛbinaryMarshalerEncoder;
[GoMethodHost(typeof(cbor_package.bytewiseFieldSorter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛbytewiseFieldSorter;
[GoMethodHost(typeof(cbor_package.bytewiseKeyValueSorter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛbytewiseKeyValueSorter;
[GoMethodHost(typeof(cbor_package.cborType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛcborType;
[GoMethodHost(typeof(cbor_package.decMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛdecMode;
[GoMethodHost(typeof(cbor_package.decoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛdecoder;
[GoMethodHost(typeof(cbor_package.diagMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛdiagMode;
[GoMethodHost(typeof(cbor_package.diagnose)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛdiagnose;
[GoMethodHost(typeof(cbor_package.encMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛencMode;
[GoMethodHost(typeof(cbor_package.encodingStructType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛencodingStructType;
[GoMethodHost(typeof(cbor_package.indexFieldSorter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛindexFieldSorter;
[GoMethodHost(typeof(cbor_package.jsonMarshalerEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛjsonMarshalerEncoder;
[GoMethodHost(typeof(cbor_package.lengthFirstFieldSorter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛlengthFirstFieldSorter;
[GoMethodHost(typeof(cbor_package.lengthFirstKeyValueSorter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛlengthFirstKeyValueSorter;
[GoMethodHost(typeof(cbor_package.mapEncodeFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛmapEncodeFunc;
[GoMethodHost(typeof(cbor_package.mapKeyValueEncodeFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛmapKeyValueEncodeFunc;
[GoMethodHost(typeof(cbor_package.nameLevelAndTagFieldSorter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛnameLevelAndTagFieldSorter;
[GoMethodHost(typeof(cbor_package.syncTagSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛsyncTagSet;
[GoMethodHost(typeof(cbor_package.tagItem)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛtagItem;
[GoMethodHost(typeof(cbor_package.tagSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛtagSet;
[GoMethodHost(typeof(cbor_package.textMarshalerEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛtextMarshalerEncoder;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class cborᴛBigIntConvertMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this BigIntConvertMode bim) => cbor_package.valid⁔(bim);
}
partial class cborᴛBigIntDecMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this BigIntDecMode bidm) => cbor_package.valid⁔(bidm);
}
partial class cborᴛBignumTagMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this BignumTagMode btm) => cbor_package.valid⁔(btm);
}
partial class cborᴛBinaryMarshalerMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this BinaryMarshalerMode bmm) => cbor_package.valid⁔(bmm);
}
partial class cborᴛBinaryUnmarshalerMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this BinaryUnmarshalerMode bum) => cbor_package.valid⁔(bum);
}
partial class cborᴛByteArrayMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this ByteArrayMode bam) => cbor_package.valid⁔(bam);
}
partial class cborᴛByteSliceLaterFormatMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uint64, error) encodingTag(this ByteSliceLaterFormatMode bsefm) => cbor_package.encodingTag⁔(bsefm);
}
partial class cborᴛByteString {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Bytes(this ByteString bs) => cbor_package.Bytes⁔(bs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this ByteString bs) => cbor_package.MarshalCBOR⁔(bs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ж<ByteString> Ꮡbs, slice<byte> data) => cbor_package.UnmarshalCBOR⁔(Ꮡbs, data);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error unmarshalCBOR(this ж<ByteString> Ꮡbs, slice<byte> data) => cbor_package.unmarshalCBOR⁔(Ꮡbs, data);
}
partial class cborᴛByteStringEncoding {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this ByteStringEncoding bse) => cbor_package.valid⁔(bse);
}
partial class cborᴛByteStringExpectedFormatError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref ByteStringExpectedFormatError e) => cbor_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unwrap(this ref ByteStringExpectedFormatError e) => cbor_package.Unwrap⁔(ref e);
}
partial class cborᴛByteStringExpectedFormatMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this ByteStringExpectedFormatMode bsefm) => cbor_package.valid⁔(bsefm);
}
partial class cborᴛByteStringToStringMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this ByteStringToStringMode bstsm) => cbor_package.valid⁔(bstsm);
}
partial class cborᴛByteStringToTimeMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this ByteStringToTimeMode bttm) => cbor_package.valid⁔(bttm);
}
partial class cborᴛDecOptions {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (DecMode, error) DecMode(this DecOptions opts) => cbor_package.DecMode⁔(opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error validForTags(this DecOptions opts, TagSet tags) => cbor_package.validForTags⁔(opts, tags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (DecMode, error) DecModeWithTags(this DecOptions opts, TagSet tags) => cbor_package.DecModeWithTags⁔(opts, tags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (DecMode, error) DecModeWithSharedTags(this DecOptions opts, TagSet tags) => cbor_package.DecModeWithSharedTags⁔(opts, tags);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<decMode>, error) decMode(this DecOptions opts) => cbor_package.decMode⁔(opts);
}
partial class cborᴛDecTagMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this DecTagMode dtm) => cbor_package.valid⁔(dtm);
}
partial class cborᴛDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Decode(this ж<Decoder> Ꮡdec, any v) => cbor_package.Decode⁔(Ꮡdec, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Skip(this ref Decoder dec) => cbor_package.Skip⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumBytesRead(this ref Decoder dec) => cbor_package.NumBytesRead⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.Reader Buffered(this ref Decoder dec) => cbor_package.Buffered⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) readNext(this ref Decoder dec) => cbor_package.readNext⁔(ref dec);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) read(this ref Decoder dec) => cbor_package.read⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void overwriteBuf(this ref Decoder dec, slice<byte> newBuf) => cbor_package.overwriteBuf⁔(ref dec, newBuf);
}
partial class cborᴛDiagOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (DiagMode, error) DiagMode(this DiagOptions opts) => cbor_package.DiagMode⁔(opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<diagMode>, error) diagMode(this DiagOptions opts) => cbor_package.diagMode⁔(opts);
}
partial class cborᴛDupMapKeyError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref DupMapKeyError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛDupMapKeyMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this DupMapKeyMode dmkm) => cbor_package.valid⁔(dmkm);
}
partial class cborᴛEncOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (EncMode, error) EncMode(this EncOptions opts) => cbor_package.EncMode⁔(opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (UserBufferEncMode, error) UserBufferEncMode(this EncOptions opts) => cbor_package.UserBufferEncMode⁔(opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (EncMode, error) EncModeWithTags(this EncOptions opts, TagSet tags) => cbor_package.EncModeWithTags⁔(opts, tags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (UserBufferEncMode, error) UserBufferEncModeWithTags(this EncOptions opts, TagSet tags) => cbor_package.UserBufferEncModeWithTags⁔(opts, tags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (EncMode, error) EncModeWithSharedTags(this EncOptions opts, TagSet tags) => cbor_package.EncModeWithSharedTags⁔(opts, tags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (UserBufferEncMode, error) UserBufferEncModeWithSharedTags(this EncOptions opts, TagSet tags) => cbor_package.UserBufferEncModeWithSharedTags⁔(opts, tags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<encMode>, error) encMode(this EncOptions opts) => cbor_package.encMode⁔(opts);
}
partial class cborᴛEncTagMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this EncTagMode etm) => cbor_package.valid⁔(etm);
}
partial class cborᴛEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Encode(this ref Encoder enc, any v) => cbor_package.Encode⁔(ref enc, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error StartIndefiniteByteString(this ref Encoder enc) => cbor_package.StartIndefiniteByteString⁔(ref enc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error StartIndefiniteTextString(this ref Encoder enc) => cbor_package.StartIndefiniteTextString⁔(ref enc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error StartIndefiniteArray(this ref Encoder enc) => cbor_package.StartIndefiniteArray⁔(ref enc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error StartIndefiniteMap(this ref Encoder enc) => cbor_package.StartIndefiniteMap⁔(ref enc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error EndIndefinite(this ref Encoder enc) => cbor_package.EndIndefinite⁔(ref enc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error startIndefinite(this ref Encoder enc, cborType typ) => cbor_package.startIndefinite⁔(ref enc, typ);
}
partial class cborᴛExtraDecErrorCond {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this ExtraDecErrorCond ec) => cbor_package.valid⁔(ec);
}
partial class cborᴛExtraneousDataError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref ExtraneousDataError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛFieldNameByteStringMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this FieldNameByteStringMode fnbsm) => cbor_package.valid⁔(fnbsm);
}
partial class cborᴛFieldNameMatchingMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this FieldNameMatchingMode fnmm) => cbor_package.valid⁔(fnmm);
}
partial class cborᴛFieldNameMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this FieldNameMode fnm) => cbor_package.valid⁔(fnm);
}
partial class cborᴛInadmissibleTagContentTypeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref InadmissibleTagContentTypeError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛIndefLengthMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this IndefLengthMode m) => cbor_package.valid⁔(m);
}
partial class cborᴛIndefiniteLengthError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref IndefiniteLengthError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛInfConvertMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this InfConvertMode icm) => cbor_package.valid⁔(icm);
}
partial class cborᴛInfMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this InfMode idm) => cbor_package.valid⁔(idm);
}
partial class cborᴛIntDecMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this IntDecMode idm) => cbor_package.valid⁔(idm);
}
partial class cborᴛInvalidMapKeyTypeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref InvalidMapKeyTypeError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛInvalidUnmarshalError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref InvalidUnmarshalError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛMapKeyByteStringMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this MapKeyByteStringMode mkbsm) => cbor_package.valid⁔(mkbsm);
}
partial class cborᴛMarshalerError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this ref MarshalerError e) => cbor_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unwrap(this ref MarshalerError e) => cbor_package.Unwrap⁔(ref e);
}
partial class cborᴛMaxArrayElementsError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref MaxArrayElementsError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛMaxMapPairsError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref MaxMapPairsError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛMaxNestedLevelError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref MaxNestedLevelError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛNaNConvertMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this NaNConvertMode ncm) => cbor_package.valid⁔(ncm);
}
partial class cborᴛNaNMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this NaNMode ndm) => cbor_package.valid⁔(ndm);
}
partial class cborᴛNilContainersMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this NilContainersMode m) => cbor_package.valid⁔(m);
}
partial class cborᴛOmitEmptyMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this OmitEmptyMode om) => cbor_package.valid⁔(om);
}
partial class cborᴛRawMessage {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this RawMessage m) => cbor_package.MarshalCBOR⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ж<RawMessage> Ꮡm, slice<byte> data) => cbor_package.UnmarshalCBOR⁔(Ꮡm, data);
}
partial class cborᴛRawTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ж<RawTag> Ꮡt, slice<byte> data) => cbor_package.UnmarshalCBOR⁔(Ꮡt, data);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error unmarshalCBOR(this ж<RawTag> Ꮡt, slice<byte> data) => cbor_package.unmarshalCBOR⁔(Ꮡt, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this RawTag t) => cbor_package.MarshalCBOR⁔(t);
}
partial class cborᴛSemanticError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref SemanticError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛShortestFloatMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this ShortestFloatMode sfm) => cbor_package.valid⁔(sfm);
}
partial class cborᴛSimpleValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this SimpleValue sv) => cbor_package.MarshalCBOR⁔(sv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ж<SimpleValue> Ꮡsv, slice<byte> data) => cbor_package.UnmarshalCBOR⁔(Ꮡsv, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshalCBOR(this ж<SimpleValue> Ꮡsv, slice<byte> data) => cbor_package.unmarshalCBOR⁔(Ꮡsv, data);
}
partial class cborᴛSortMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this SortMode sm) => cbor_package.valid⁔(sm);
}
partial class cborᴛStringMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (cborType, error) cborType(this StringMode st) => cbor_package.cborType⁔(st);
}
partial class cborᴛSyntaxError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref SyntaxError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛTagsMdError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref TagsMdError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛTagsMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this TagsMode tm) => cbor_package.valid⁔(tm);
}
partial class cborᴛTextMarshalerMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this TextMarshalerMode tmm) => cbor_package.valid⁔(tmm);
}
partial class cborᴛTextUnmarshalerMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this TextUnmarshalerMode tum) => cbor_package.valid⁔(tum);
}
partial class cborᴛTimeMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this TimeMode tm) => cbor_package.valid⁔(tm);
}
partial class cborᴛTimeTagToAnyMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this TimeTagToAnyMode tttam) => cbor_package.valid⁔(tttam);
}
partial class cborᴛTranscodeError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this TranscodeError e) => cbor_package.Error⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unwrap(this TranscodeError e) => cbor_package.Unwrap⁔(e);
}
partial class cborᴛUTF8Mode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this UTF8Mode um) => cbor_package.valid⁔(um);
}
partial class cborᴛUnacceptableDataItemError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this UnacceptableDataItemError e) => cbor_package.Error⁔(e);
}
partial class cborᴛUnknownFieldError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref UnknownFieldError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛUnmarshalTypeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref UnmarshalTypeError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛUnrecognizedTagToAnyMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool valid(this UnrecognizedTagToAnyMode uttam) => cbor_package.valid⁔(uttam);
}
partial class cborᴛUnsupportedTypeError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this ref UnsupportedTypeError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛUnsupportedValueError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref UnsupportedValueError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛWrongTagError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this ref WrongTagError e) => cbor_package.Error⁔(ref e);
}
partial class cborᴛadditionalInformation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isIndefiniteLength(this additionalInformation ai) => cbor_package.isIndefiniteLength⁔(ai);
}
partial class cborᴛarrayEncodeFunc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encode(this arrayEncodeFunc ae, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) => cbor_package.encode⁔(ae, Ꮡe, Ꮡem, v);
}
partial class cborᴛbinaryMarshalerEncoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error encode(this binaryMarshalerEncoder bme, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) => cbor_package.encode⁔(bme, Ꮡe, Ꮡem, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (bool, error) isEmpty(this binaryMarshalerEncoder bme, ж<encMode> Ꮡem, reflect.Value v) => cbor_package.isEmpty⁔(bme, Ꮡem, v);
}
partial class cborᴛbytewiseFieldSorter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref bytewiseFieldSorter x) => cbor_package.Len⁔(ref x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this ref bytewiseFieldSorter x, nint i, nint j) => cbor_package.Swap⁔(ref x, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this ref bytewiseFieldSorter x, nint i, nint j) => cbor_package.Less⁔(ref x, i, j);
}
partial class cborᴛbytewiseKeyValueSorter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref bytewiseKeyValueSorter x) => cbor_package.Len⁔(ref x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this ref bytewiseKeyValueSorter x, nint i, nint j) => cbor_package.Swap⁔(ref x, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this ref bytewiseKeyValueSorter x, nint i, nint j) => cbor_package.Less⁔(ref x, i, j);
}
partial class cborᴛcborType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this cborType t) => cbor_package.String⁔(t);
}
partial class cborᴛdecMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DecOptions DecOptions(this ref decMode dm) => cbor_package.DecOptions⁔(ref dm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Unmarshal(this ж<decMode> Ꮡdm, slice<byte> data, any v) => cbor_package.Unmarshal⁔(Ꮡdm, data, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte> rest, error err) UnmarshalFirst(this ж<decMode> Ꮡdm, slice<byte> data, any v) => cbor_package.UnmarshalFirst⁔(Ꮡdm, data, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Valid(this ж<decMode> Ꮡdm, slice<byte> data) => cbor_package.Valid⁔(Ꮡdm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Wellformed(this ж<decMode> Ꮡdm, slice<byte> data) => cbor_package.Wellformed⁔(Ꮡdm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Decoder> NewDecoder(this ж<decMode> Ꮡdm, io.Reader r) => cbor_package.NewDecoder⁔(Ꮡdm, r);
}
partial class cborᴛdecoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error value(this ж<decoder> Ꮡd, any v) => cbor_package.value⁔(Ꮡd, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseToValue(this ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) => cbor_package.parseToValue⁔(Ꮡd, v, ᏑtInfo);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error parseToTag(this ж<decoder> Ꮡd, reflect.Value v) => cbor_package.parseToTag⁔(Ꮡd, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (time.Time, bool, error) parseToTime(this ref decoder d) => cbor_package.parseToTime⁔(ref d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error parseToUnmarshaler(this ref decoder d, reflect.Value v) => cbor_package.parseToUnmarshaler⁔(ref d, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error parseToUnexportedUnmarshaler(this ref decoder d, reflect.Value v) => cbor_package.parseToUnexportedUnmarshaler⁔(ref d, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseToJSONUnmarshaler(this ж<decoder> Ꮡd, reflect.Value v) => cbor_package.parseToJSONUnmarshaler⁔(Ꮡd, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, error) parse(this ж<decoder> Ꮡd, bool skipSelfDescribedTag) => cbor_package.parse⁔(Ꮡd, skipSelfDescribedTag);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, bool) parseByteString(this ref decoder d) => cbor_package.parseByteString⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte> dst, bool transformed, error err) applyByteStringTextConversion(this ref decoder d, slice<byte> src, reflect.Type dstType) => cbor_package.applyByteStringTextConversion⁔(ref d, src, dstType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) parseTextString(this ref decoder d) => cbor_package.parseTextString⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<any>, error) parseArray(this ж<decoder> Ꮡd) => cbor_package.parseArray⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseArrayToSlice(this ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) => cbor_package.parseArrayToSlice⁔(Ꮡd, v, ᏑtInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseArrayToArray(this ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) => cbor_package.parseArrayToArray⁔(Ꮡd, v, ᏑtInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, error) parseMap(this ж<decoder> Ꮡd) => cbor_package.parseMap⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseMapToMap(this ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) => cbor_package.parseMapToMap⁔(Ꮡd, v, ᏑtInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseArrayToStruct(this ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) => cbor_package.parseArrayToStruct⁔(Ꮡd, v, ᏑtInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void skipMapEntriesFromIndex(this ref decoder d, nint i, nint count, bool hasSize) => cbor_package.skipMapEntriesFromIndex⁔(ref d, i, count, hasSize);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error skipMapForDupKey(this ref decoder d, any dupKey, nint i, nint count, bool hasSize) => cbor_package.skipMapForDupKey⁔(ref d, dupKey, i, count, hasSize);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error skipMapForUnknownField(this ref decoder d, nint i, nint count, bool hasSize) => cbor_package.skipMapForUnknownField⁔(ref d, i, count, hasSize);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error decodeToStructField(this ж<decoder> Ꮡd, reflect.Value v, ж<decodingField> Ꮡf, ж<typeInfo> ᏑtInfo) => cbor_package.decodeToStructField⁔(Ꮡd, v, Ꮡf, ᏑtInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseMapToStruct(this ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) => cbor_package.parseMapToStruct⁔(Ꮡd, v, ᏑtInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error validRegisteredTagNums(this ref decoder d, ж<tagItem> ᏑregisteredTag) => cbor_package.validRegisteredTagNums⁔(ref d, ᏑregisteredTag);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<tagItem> getRegisteredTagItem(this ref decoder d, reflect.Type vt) => cbor_package.getRegisteredTagItem⁔(ref d, vt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void skip(this ref decoder d) => cbor_package.skip⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (cborType t, byte ai, uint64 val, bool indefiniteLength) getHeadWithIndefiniteLengthFlag(this ref decoder d) => cbor_package.getHeadWithIndefiniteLengthFlag⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (cborType t, byte ai, uint64 val) getHead(this ref decoder d) => cbor_package.getHead⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint numOfItemsUntilBreak(this ref decoder d) => cbor_package.numOfItemsUntilBreak⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool foundBreak(this ref decoder d) => cbor_package.foundBreak⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref decoder d, slice<byte> data) => cbor_package.reset⁔(ref d, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static cborType nextCBORType(this ref decoder d) => cbor_package.nextCBORType⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextCBORNil(this ref decoder d) => cbor_package.nextCBORNil⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error wellformed(this ref decoder d, bool allowExtraData, bool checkBuiltinTags) => cbor_package.wellformed⁔(ref d, allowExtraData, checkBuiltinTags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) wellformedInternal(this ref decoder d, nint depth, bool checkBuiltinTags) => cbor_package.wellformedInternal⁔(ref d, depth, checkBuiltinTags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) wellformedIndefiniteString(this ref decoder d, cborType t, nint depth, bool checkBuiltinTags) => cbor_package.wellformedIndefiniteString⁔(ref d, t, depth, checkBuiltinTags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) wellformedIndefiniteArrayOrMap(this ref decoder d, cborType t, nint depth, bool checkBuiltinTags) => cbor_package.wellformedIndefiniteArrayOrMap⁔(ref d, t, depth, checkBuiltinTags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (cborType t, byte ai, uint64 val, bool indefiniteLength, error err) wellformedHeadWithIndefiniteLengthFlag(this ref decoder d) => cbor_package.wellformedHeadWithIndefiniteLengthFlag⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (cborType t, byte ai, uint64 val, error err) wellformedHead(this ref decoder d) => cbor_package.wellformedHead⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error acceptableFloat(this ref decoder d, float64 f) => cbor_package.acceptableFloat⁔(ref d, f);
}
partial class cborᴛdiagMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DiagOptions DiagOptions(this ref diagMode dm) => cbor_package.DiagOptions⁔(ref dm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, error) Diagnose(this ж<diagMode> Ꮡdm, slice<byte> data) => cbor_package.Diagnose⁔(Ꮡdm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string diagNotation, slice<byte> rest, error err) DiagnoseFirst(this ж<diagMode> Ꮡdm, slice<byte> data) => cbor_package.DiagnoseFirst⁔(Ꮡdm, data);
}
partial class cborᴛdiagnose {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, error) diag(this ref diagnose di, bool cborSequence) => cbor_package.diag⁔(ref di, cborSequence);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string diagNotation, slice<byte> rest, error err) diagFirst(this ref diagnose di) => cbor_package.diagFirst⁔(ref di);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error wellformed(this ref diagnose di, bool allowExtraData) => cbor_package.wellformed⁔(ref di, allowExtraData);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error item(this ref diagnose di) => cbor_package.item⁔(ref di);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeU16(this ref diagnose di, rune val) => cbor_package.writeU16⁔(ref di, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encodeByteString(this ref diagnose di, slice<byte> val) => cbor_package.encodeByteString⁔(ref di, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encodeTextString(this ref diagnose di, @string val, byte quote) => cbor_package.encodeTextString⁔(ref di, val, quote);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encodeFloat(this ref diagnose di, byte ai, uint64 val) => cbor_package.encodeFloat⁔(ref di, ai, val);
}
partial class cborᴛencMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EncOptions EncOptions(this ref encMode em) => cbor_package.EncOptions⁔(ref em);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void unexport(this ref encMode em) => cbor_package.unexport⁔(ref em);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<byte> encTagBytes(this ref encMode em, reflect.Type t) => cbor_package.encTagBytes⁔(ref em, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) Marshal(this ж<encMode> Ꮡem, any v) => cbor_package.Marshal⁔(Ꮡem, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error MarshalToBuffer(this ж<encMode> Ꮡem, any v, ж<bytes.Buffer> Ꮡbuf) => cbor_package.MarshalToBuffer⁔(Ꮡem, v, Ꮡbuf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Encoder> NewEncoder(this ж<encMode> Ꮡem, io.Writer w) => cbor_package.NewEncoder⁔(Ꮡem, w);
}
partial class cborᴛencodingStructType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static encodingFields getFields(this ref encodingStructType st, ж<encMode> Ꮡem) => cbor_package.getFields⁔(ref st, Ꮡem);
}
partial class cborᴛindexFieldSorter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref indexFieldSorter x) => cbor_package.Len⁔(ref x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this ref indexFieldSorter x, nint i, nint j) => cbor_package.Swap⁔(ref x, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this ref indexFieldSorter x, nint i, nint j) => cbor_package.Less⁔(ref x, i, j);
}
partial class cborᴛjsonMarshalerEncoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error encode(this jsonMarshalerEncoder jme, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) => cbor_package.encode⁔(jme, Ꮡe, Ꮡem, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (bool, error) isEmpty(this jsonMarshalerEncoder jme, ж<encMode> Ꮡem, reflect.Value v) => cbor_package.isEmpty⁔(jme, Ꮡem, v);
}
partial class cborᴛlengthFirstFieldSorter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref lengthFirstFieldSorter x) => cbor_package.Len⁔(ref x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this ref lengthFirstFieldSorter x, nint i, nint j) => cbor_package.Swap⁔(ref x, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this ref lengthFirstFieldSorter x, nint i, nint j) => cbor_package.Less⁔(ref x, i, j);
}
partial class cborᴛlengthFirstKeyValueSorter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref lengthFirstKeyValueSorter x) => cbor_package.Len⁔(ref x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this ref lengthFirstKeyValueSorter x, nint i, nint j) => cbor_package.Swap⁔(ref x, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this ref lengthFirstKeyValueSorter x, nint i, nint j) => cbor_package.Less⁔(ref x, i, j);
}
partial class cborᴛmapEncodeFunc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encode(this mapEncodeFunc me, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) => cbor_package.encode⁔(me, Ꮡe, Ꮡem, v);
}
partial class cborᴛmapKeyValueEncodeFunc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encodeKeyValues(this ж<mapKeyValueEncodeFunc> Ꮡme, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v, slice<keyValue> kvs) => cbor_package.encodeKeyValues⁔(Ꮡme, Ꮡe, Ꮡem, v, kvs);
}
partial class cborᴛnameLevelAndTagFieldSorter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref nameLevelAndTagFieldSorter x) => cbor_package.Len⁔(ref x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this ref nameLevelAndTagFieldSorter x, nint i, nint j) => cbor_package.Swap⁔(ref x, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this ref nameLevelAndTagFieldSorter x, nint i, nint j) => cbor_package.Less⁔(ref x, i, j);
}
partial class cborᴛsyncTagSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Add(this ж<syncTagSet> Ꮡt, TagOptions opts, reflect.Type contentType, uint64 num, params ꓸꓸꓸuint64 nestedNumʗp) => cbor_package.Add⁔(Ꮡt, opts, contentType, num, nestedNumʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Remove(this ж<syncTagSet> Ꮡt, reflect.Type contentType) => cbor_package.Remove⁔(Ꮡt, contentType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tagItem> getTagItemFromType(this ж<syncTagSet> Ꮡt, reflect.Type typ) => cbor_package.getTagItemFromType⁔(Ꮡt, typ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Type getTypeFromTagNum(this ж<syncTagSet> Ꮡt, slice<uint64> num) => cbor_package.getTypeFromTagNum⁔(Ꮡt, num);
}
partial class cborᴛtagItem {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool equalTagNum(this ref tagItem t, slice<uint64> num) => cbor_package.equalTagNum⁔(ref t, num);
}
partial class cborᴛtagSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tagItem> getTagItemFromType(this tagSet t, reflect.Type typ) => cbor_package.getTagItemFromType⁔(t, typ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Type getTypeFromTagNum(this tagSet t, slice<uint64> num) => cbor_package.getTypeFromTagNum⁔(t, num);
}
partial class cborᴛtextMarshalerEncoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error encode(this textMarshalerEncoder tme, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) => cbor_package.encode⁔(tme, Ꮡe, Ꮡem, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (bool, error) isEmpty(this textMarshalerEncoder tme, ж<encMode> Ꮡem, reflect.Value v) => cbor_package.isEmpty⁔(tme, Ꮡem, v);
}
// </MethodForwarders>
