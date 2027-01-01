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
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.go.yaml.@in.yaml.v2.yaml_package;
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
[assembly: GoDynamicTypeLift("7374727563747b616e63686f72205b5d627974653b20616c69617320626f6f6c7d", "yaml_emitter_t_anchor_data")]
[assembly: GoDynamicTypeLift("7374727563747b68616e646c65205b5d627974653b20737566666978205b5d627974657d", "yaml_emitter_t_tag_data")]
[assembly: GoDynamicTypeLift("7374727563747b6974656d735f64617461205b5d676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f6e6f64655f6974656d5f743b207374796c6520676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f73657175656e63655f7374796c655f747d", "yaml_node_t_sequence")]
[assembly: GoDynamicTypeLift("7374727563747b70616972735f64617461205b5d676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f6e6f64655f706169725f743b2070616972735f7374617274202a676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f6e6f64655f706169725f743b2070616972735f656e64202a676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f6e6f64655f706169725f743b2070616972735f746f70202a676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f6e6f64655f706169725f743b207374796c6520676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f6d617070696e675f7374796c655f747d", "yaml_node_t_mapping")]
[assembly: GoDynamicTypeLift("7374727563747b7265666572656e63657320696e743b20616e63686f7220696e743b2073657269616c697a656420626f6f6c7d", "yaml_emitter_t_anchors")]
[assembly: GoDynamicTypeLift("7374727563747b76616c7565205b5d627974653b206c656e67746820696e743b207374796c6520676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f7363616c61725f7374796c655f747d", "yaml_node_t_scalar")]
[assembly: GoDynamicTypeLift("7374727563747b76616c7565205b5d627974653b206d756c74696c696e6520626f6f6c3b20666c6f775f706c61696e5f616c6c6f77656420626f6f6c3b20626c6f636b5f706c61696e5f616c6c6f77656420626f6f6c3b2073696e676c655f71756f7465645f616c6c6f77656420626f6f6c3b20626c6f636b5f616c6c6f77656420626f6f6c3b207374796c6520676f2e79616d6c2e696e2f79616d6c2f76322e79616d6c5f7363616c61725f7374796c655f747d", "yaml_emitter_t_scalar_data")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<TypeError, error>(Pointer = true)]
[assembly: GoImplement<keyList, sort_package.Interface>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(MapItem))]
[assembly: GoFieldAccess(typeof(TypeError))]
[assembly: GoFieldAccess(typeof(decoder))]
[assembly: GoFieldAccess(typeof(encoder))]
[assembly: GoFieldAccess(typeof(node))]
[assembly: GoFieldAccess(typeof(parser))]
[assembly: GoFieldAccess(typeof(structInfo))]
[assembly: GoFieldAccess(typeof(yaml_simple_key_t))]
[assembly: GoFieldAccess(typeof(yaml_tag_directive_t))]
[assembly: GoFieldAccess(typeof(yaml_token_t))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/apic.go", "apic.cs", "7oiCgpSClIKClIKogriogqiygpSCgqiiqIKClIKCqIKClIKogoKUzILcgrqCqKKCqqKCqKKClIKogoKUgqiCgpSogqiCgpSogoKUqIKoggACtAGC3oLMjAAHEoIABT6CAAgSqILuqIKmqIIACBSCzII=")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/decode.go", "decode.cs", "ACZYgoKClIKUgqaCgoKUgqaigpSCpqKClKqigoKmgpSCgpSCqqKClIKUpoKCgoKEgpSClIKUgoKUlKaCgriigpSkpKSkpqTYgu6igoKCgpKCpqKCgoKClIKmooKCgoKCgqaigoKCgqSCpqKCgoKCtIIADSaCgoKCgpaCgoKmooKUgoKClKbWooKSgoKCgoKUlIKClIKUAAIUsoKUgoKCgoKUgpSCgoK4AAYggpamqsjCgoKUgpSUpKSCgpSUtLS0tKaygoKClKbChJSCgoKCgsqCgriigoKCgpSCgoKClKaCgpSUlICEgqiCgoKCgpqUgoKUppSCgpSCgsaCgoyUlKSUgoLGgoLGgoLGgoLGgoKCgvqUgoLGgoLGgoLGgoLolILGlIKkgqSCpILGgoLGhIKCgsaCpoKCgoKmspSClLSCyIK0gqSUgoKCgoKmgpSClKaylKTYgoKClIKClILGgqSCgpSCgqaClIKCgoKUgoKCgpSClIKCuIKmooKilKaygoKCpoKUgoKCgoKUgoKCgoK4goKmsoKClIKUgoKCgoKmgoKUgoKCgpSClJKCgrKUlIKClJSCgoKUgoKCgtamgqailLSClLaCgoKClIKUxtiC", "270-279:1", "", "", "294:21")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/emitterc.go", "emitterc.cs", "AAcSooKUqKKClIKCgqiigpSUgrSCtIKCtLSCgqiigpSCgpSCpIKkgqSkpIKCgqiCgoKmqKKCgpSUgpSClKiCgoKoooKCgoKUgpSClAACFIKClIKUgrSCtIK0pIKUgoKUtLSCpqiCgoKClLy4goKCqIKCgoKUlIKUqKLGpqampqampqampqampqampqakqKKClIKCgqaClIKUgpSCpoKCgoKUgoKmgqi0hIKCuIKCgpSCuIKCgriCgqaCgpSCuIKCgpSClIK4goKCgoKUgpSClILKgpSCgpSClIKCyoKmgoKClIKmgpSCpqiigqiigpSClISClIKmgpSCgqiygoKUgpSmgoKCgoKClIKmgpSClKaCgriCgqaCqLKCgpSClKaCgoKCgoKUgqaClIKCpoKCpoKCuIKClIKUgqiigoKmgoKmgqaCqLKCgqaCgoKCgpSClIKUgqiygoKmgoKCgoKUgpSCgpSClIKoooKCpoKUgqaCqLaCgoKUlKSkpKTcooKUgoKoooKUgpSClIKUgpSCgoKCqLKClIKUhJSUqLKClIKUhJSUqIKogoKUqoKClKqCgpS0gpS6gpS4gpS4pKikgoKmgoKUgpSCpoKElIKUgqaCgqaCgriClIKoooKUgoKUgpSoooKUgoKUgoK6gpSClIKmqKKUpqampqSogoKUqIKCgoKUgpSClIKCpoKUqIKCgoKUlIKCgoKUpoKCqKKClIKCgoKCpoKoggAOJpSCgoKCgoKmgoKmgoKClIKUgrSCgsaCgtiUtIKCxoKC6oKUgoKUgpSClIKCgoKClIKUgpSClIKopoKCgoKUgoKUgpSCgoKUgoKCgpSCgpSClIKUqKSCgoKUlILIgoKmgoKmgsiCgqaCgtqCgqaCgtioooKUgoKCgoKmooKClIKCpoKCpoKCpqKCgqaClIKCgqaigpSCgqaigoKmgpSCgqaigoKmgoKUtLSCgqaCgoKCgqaCgpSUgqaCgpSUgsqCgqaigoK4goKCgoKClKSCpoKCgoKmgpSClIKCpoKUgoK4goKCpqakgqaCgoKCgoKUpIKmgoKCgqaClIKUgoKmgoKmgpSCgqaClIKCpqKCgqaCiJSCgpS0tLS0goKUlIKmgpS0tLS0tLS0tLS0tLS0tLSCgoKCgpSClIKCgpTYgpSCgoKClIKCppKClJSClKaClIKCpqKCgoK4lIKClIKClIKCgoKUgoKUgoK4goKmpqKClIKUgpSCgoKCgoKUgpSCgqaClIK4pqKClIKmgpSClIKCgoKCgoKUgoK4gpSClIKClJSCgpSkgqaCpg==", "", "", "704=Sprintf/1/1/1;756=yaml_emitter_check_empty_sequence/1/1/1;774=yaml_emitter_check_empty_mapping/1/1/1;1507=is_bom/1/1/1,is_break/1/1/1")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/encode.go", "encode.cs", "AB9OgoKCgoKmgoKCgoKmooKUgoKmooKCpqKmpKaCgoKClLiigoKCgoKmgoKClIKUgoSClIKEgpYACA6CgpSCgpS0goKUtIKUlLS0gpTGgpTGgpTGtIKUxrS0tNiCkoKCgoLKgpKCgoLKgoKClKKCgoKUlIKUgoKUgoKCgoKCgpKUgoLuooKCgoKUgoKCgqaigoKCgpSCgoKClIIAAhCEgpSCgpaqlIKCgoKUgpSCmIK6grqUtLS0poKCgpSUpoKCpoKCpoKCgqaEgoKmgpS0tLSmgqaigoI=", "188-195:1;199-205:1;213-244:1")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/parserc.go", "parserc.cs", "AAZcooKUqIKCgoKopJaCqKiCgoKCpoKCgoKCgqimlKampqampqampqampqampqampqampqam3qKCgpSClILcggACEKSCgqiCgoKCgsqKgpSClMyEgoKCgpSCgpSClJSCgpQABxCYgsqmrqKCgpSKgoKmAAIQooKCpoKUgoKCgqaUgtwAAjqmgoKmgoKC3IKmgpSCgoKCgoKCgoKClIKCgoKCgoKCgqaCgoKCgoKCgoKClIKCgoKCgsqCgoKClIKCgoKmgqbKgoKCggAIEpSCgoKCgoKUgpQAChaClISCggAIEpSCgoIACBKUgoKCAAgSlIKCggAIEpSCgpQACRSmgoKUlK6igoKCpoKCpoKCgoKClIKClIKmgoKClNyCpoKCAAQQooKCpoKCgoKClIiClIKUgpTKAAIaooKCgqaCgqaCgoKCgpSGgpSClIKCgoLKgqaCggAEHqKCgpSCgoKCgpSGgpSClIIAAh6igoKClIKClIKCgoKCgqaCgtyCgu6CgoKCuIKClNyCAAIQooKClIaClIKCgq6igoKUgoKCgpSCgqaCrqKCgpSCygACHqKCgoKmgoKmgoKCgoKCpoKC3IKCgoKUhoKUgpSCgriCgoLKgq6igoKUgoKUgoKCgpSCgqaCqIIABxCm3LiClIKCpoKCgpSUgpSUuIK4gpSmgoKCuIKCuIKUgpSogoKCgpS8uIKCgg==")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/readerc.go", "readerc.cs", "AAYQgoKCgoIABhikgoK6goKCgoKCgoKCgoKCgoKUlKiiloKogqiClIKWgoKCgoKUrqKCAAIQAAIUgqiCgrqCgoKCgoKCqJaChoKCgqaWgoKClJYAASqClLS0tLbMgoK4qJS0tLS0uIKWgsyoAA0MzILsgoKUAAI4goK4qJiCzIKWgoK4qJiCzJTIvgAZFMyCloSCgoSCgoKEgoKCloKCgoKmyIKCgoIAAhCCgpSC")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/resolve.go", "resolve.cs", "ABEigvSCgoKCgpSClJQADiaCgoLuhIKUpoKClKaClKSmlIKCpoKkpIKUgoKkgoLYqoKClISCrsyCgs6CgoK4goKCgpSmgoKUgoKCpoKCgoKUpoKClIKCgoKU6saqgoKCgoKCgoKCgoKClIKCgqaqAAYYioKCgqaClIKCpg==", "91-110:1", "", "39=NaN/1/1/12,Inf/1/3/13,Inf/2/3/14,Inf/3/3/15", "", "94:43,95:9")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/scannerc.go", "scannerc.cs", "AAjKB6SogoKCgraCgoKCgoKCgoKCgoLKgoKClIKUgoKClIKUgoKCqIKCgpaCgoK2graCtoK0pIKCgoKopJaCqIKCuoKCgpSClKiCgoKCgoKmgoKClKaigoKCkLqkgoaCgoKCgoKogriCqKSCqIKogqiCqoKogqiCpoKWgqiCqIKogqiCuoK6gqiCqIKogqiCqIKogqiCqIKogqiCAAIuAAAcqMqCggACFoSCuIKUqoqagu6ClIKUqIKChIK6gpTOhAAGEIKC2KiCgoKCgpQABBKEgqaGgoKC7MqClJSshIKohMqWgpSohpaUlpaW3IKohoKCqIKogqaWyoKopIKogqaWgoKWgqiEgqiCppaUgoKUlsyCqISCqIKoloKClsyCqISCqIKomIKClsyCqISCqJaCgpbKgqiEhIKoggAEEoKoloKClsqCqIaEgqiCuoKoloKClsqCqKSWgoSGypamqIKWnIaCuoK6qIKClsqCqKSCqJaCgpSCqKSCqJaCgpSCqKSCqJaCgpSCqKSCqJaCgpSCqKSCqJaCgpSCqKaEgpSCAAIQgqaCgoK6goKCgsyCgpSWgqa4AAIWpIKWgoKohIKClJYABhKEkoKUlgAHFJSogqaCgoK4goKCgsyClKiCgpSmAAIWpIKmgoKCgrqClKiClJSCAAIQpIKUgoKCuoKogriWgpQABBimgpSChIKCpoKCgrqCpoIAAhKipoKmgoKCuoKogpSClKiCgoK6gqiClIKUpoKCpqKWgpaCpoKCgrgAARKMgoKUlKjurqKkloKmiIKWgqiClKaagqiEgqiCqJiCzIKUgpSmlu6opIKUgpSmlpaClIKCgrqCmIKUuIKopIKagqiCAAISAAAYgoKmlIKUpoKUlIKopoKEgqaGupaCgoK6gsyCgoKClKikgpaCqIKEgpSUloKUhIKUqIKWhoKUlIKUgpSCgpSUuoKUgoKCpoKCgoLMgpSogoKUppaCgoKUupKCqIKUgoiWhIKmlJaClpaCgoK6gqaWgrqClIKo7oKUqqKWgoSClIKCgqaCqIK6gqiCloKogoKClIKmqKSCloKEgqYAABCUqIKUqIKChIKChISChISEgpSCgoKEhJaUtLS0tLS0tLS0tLS0tIK0grSCgrSCgrS0tLSUpoKWgpaClIKClJSogpSUgoKCgoKCgoKUgoKCqIK6lIK4gqiCgqaCuoKEgpSmgqiCgoKUpoK6hIKClKaClIKUgrqClu6ClKikgoKUgpaEgpQAABCogqiGjKiChIKClKaClIKClIK6lIKCuoKogqaChoKUqIKUpoKogoKClKaCuoK6AAcSgpQ=", "621-621:1", "", "281=is_blank/1/1/10,is_blankz/2/2/13;353=Sprintf/1/1/2;383=Sprintf/1/1/2;1080=is_blankz/1/1/1;1256=is_hex/1/2/1,is_hex/2/2/2;1506=is_blankz/1/1/7;1771=is_blankz/1/1/7")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/sorter.go", "sorter.cs", "AAkUgoKCgoKCgoKClIKClIKCgoKUgpSUgpSCgoKUgoKClIKUgoKCgoKCgriClIKUgpSClJSqgpSkpKSClKSqgpSkpKSk")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/writerc.go", "writerc.cs", "yIKCgqiigqiCpoKUgg==")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/yaml.go", "yaml.cs", "ABqgAYKuggAHGoLOggACELKCgoKClIKClIKClKaigoKCkoKCgoKUlIKUAAJcooKCkoKCggAFFoIABBiygpKqsoKCpqKCgpSm3IKmogAGFoIAEUC2goKCgoKmgoKCgoKCgqaUgoKUgqaCgoKClLS0tLamgpSClIKUtIKClKKCgpSClJSCgsikpoKUpoKCpoKCptyCgoIABhaCgoKClJSUpKSkpKSkpKSCgoKUgqakAAIWgg==", "", "", "41=newParserFromReader/1/1/1;110=newEncoderWithWriter/1/1/1", "55:17,74:17,96:17,119:17,129:17")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/yamlh.go", "yamlh.cs", "AGCgAoKUpKSkpKSkpKSkpKSkpKSkpKSkpKSkpAAbaAANHIKClAAQUoKCAGm4AoKUpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSk")]
[assembly: GoPositionMap("go.yaml.in/yaml/v2@v2.4.4/yamlprivateh.go", "yamlprivateh.cs", "AAw0gqiCqIKogqiCgoKUgpSogqiCAAIYgqiCqIKogqiEqIKugqiEAAIWhAACGIQAAhiGgpSClIKUgpQ=")]
// </GoSourcePositionMaps>

namespace go.go.yaml.@in.yaml.v2;

using static global::go.go.yaml.@in.yaml.v2.yaml_package;
using reflect = global::go.reflect_package;

[GoPackage("yaml", ImportPath = "go.yaml.in/yaml/v2")]
public static partial class yaml_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface jsonNumber {}
    internal partial struct decoder {}
    [GoBoxViews] internal partial struct encoder {}
    internal partial struct init_type {}
    internal partial struct keyList {}
    internal partial struct node {}
    [GoBoxViews] internal partial struct parser {}
    internal partial struct resolveMapItem {}
    internal partial struct structInfo {}
    internal partial struct yamlError {}
    internal partial struct yaml_alias_data_t {}
    internal partial struct yaml_break_t {}
    internal partial struct yaml_document_t {}
    internal partial struct yaml_emitter_state_t {}
    internal partial struct yaml_emitter_t {}
    internal partial struct yaml_emitter_t_anchor_data {}
    internal partial struct yaml_emitter_t_anchors {}
    internal partial struct yaml_emitter_t_scalar_data {}
    internal partial struct yaml_emitter_t_tag_data {}
    internal partial struct yaml_encoding_t {}
    internal partial struct yaml_error_type_t {}
    internal partial struct yaml_event_t {}
    internal partial struct yaml_event_type_t {}
    internal partial struct yaml_mapping_style_t {}
    internal partial struct yaml_mark_t {}
    internal partial struct yaml_node_item_t {}
    internal partial struct yaml_node_pair_t {}
    internal partial struct yaml_node_t {}
    internal partial struct yaml_node_t_mapping {}
    internal partial struct yaml_node_t_scalar {}
    internal partial struct yaml_node_t_sequence {}
    internal partial struct yaml_node_type_t {}
    internal partial struct yaml_parser_state_t {}
    internal partial struct yaml_parser_t {}
    internal partial struct yaml_scalar_style_t {}
    internal partial struct yaml_sequence_style_t {}
    internal partial struct yaml_simple_key_t {}
    internal partial struct yaml_style_t {}
    internal partial struct yaml_tag_directive_t {}
    internal partial struct yaml_token_t {}
    internal partial struct yaml_token_type_t {}
    internal partial struct yaml_version_directive_t {}
    public partial interface IsZeroer {}
    public partial interface Marshaler {}
    public partial interface Unmarshaler {}
    public partial struct Decoder {}
    public partial struct Encoder {}
    [GoBoxViews] public partial struct MapItem {}
    public partial struct MapSlice {}
    public partial struct TypeError {}
    public partial struct fieldInfo {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(global::go.encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸregexp() => builtin.initPackage(typeof(regexp_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(global::go.unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(yaml_package.Decoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛDecoder;
[GoMethodHost(typeof(yaml_package.Encoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛEncoder;
[GoMethodHost(typeof(yaml_package.TypeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛTypeError;
[GoMethodHost(typeof(yaml_package.decoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛdecoder;
[GoMethodHost(typeof(yaml_package.encoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛencoder;
[GoMethodHost(typeof(yaml_package.keyList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛkeyList;
[GoMethodHost(typeof(yaml_package.parser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛparser;
[GoMethodHost(typeof(yaml_package.yaml_event_t)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛyaml_event_t;
[GoMethodHost(typeof(yaml_package.yaml_event_type_t)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛyaml_event_type_t;
[GoMethodHost(typeof(yaml_package.yaml_parser_state_t)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛyaml_parser_state_t;
[GoMethodHost(typeof(yaml_package.yaml_token_type_t)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛyaml_token_type_t;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class yamlᴛDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetStrict(this ref Decoder dec, bool strict) => yaml_package.SetStrict⁔(ref dec, strict);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Decode(this ж<Decoder> Ꮡdec, any v) => yaml_package.Decode⁔(Ꮡdec, v);
}
partial class yamlᴛEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Encode(this ж<Encoder> Ꮡe, any v) => yaml_package.Encode⁔(Ꮡe, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Close(this ж<Encoder> Ꮡe) => yaml_package.Close⁔(Ꮡe);
}
partial class yamlᴛTypeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref TypeError e) => yaml_package.Error⁔(ref e);
}
partial class yamlᴛdecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void terror(this ref decoder d, ж<node> Ꮡn, @string tag, reflect.Value @out) => yaml_package.terror⁔(ref d, Ꮡn, tag, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*good*/ callUnmarshaler(this ж<decoder> Ꮡd, ж<node> Ꮡn, Unmarshaler u) => yaml_package.callUnmarshaler⁔(Ꮡd, Ꮡn, u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (reflect.Value newout, bool unmarshaled, bool good) prepare(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.prepare⁔(Ꮡd, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*good*/ unmarshal(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.unmarshal⁔(Ꮡd, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*good*/ document(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.document⁔(Ꮡd, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*good*/ alias(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.alias⁔(Ꮡd, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool scalar(this ref decoder d, ж<node> Ꮡn, reflect.Value @out) => yaml_package.scalar⁔(ref d, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*good*/ sequence(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.sequence⁔(Ꮡd, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*good*/ mapping(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.mapping⁔(Ꮡd, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setMapIndex(this ref decoder d, ж<node> Ꮡn, reflect.Value @out, reflect.Value k, reflect.Value v) => yaml_package.setMapIndex⁔(ref d, Ꮡn, @out, k, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*good*/ mappingSlice(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.mappingSlice⁔(Ꮡd, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*good*/ mappingStruct(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.mappingStruct⁔(Ꮡd, Ꮡn, @out);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void merge(this ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) => yaml_package.merge⁔(Ꮡd, Ꮡn, @out);
}
partial class yamlᴛencoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void init(this ж<encoder> Ꮡe) => yaml_package.init⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finish(this ж<encoder> Ꮡe) => yaml_package.finish⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void destroy(this ж<encoder> Ꮡe) => yaml_package.destroy⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void emit(this ж<encoder> Ꮡe) => yaml_package.emit⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void must(this ref encoder e, bool ok) => yaml_package.must⁔(ref e, ok);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void marshalDoc(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.marshalDoc⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void marshal(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.marshal⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void mapv(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.mapv⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void itemsv(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.itemsv⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void structv(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.structv⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void mappingv(this ж<encoder> Ꮡe, @string tag, Action f) => yaml_package.mappingv⁔(Ꮡe, tag, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void slicev(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.slicev⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void stringv(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.stringv⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void boolv(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.boolv⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void intv(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.intv⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void uintv(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.uintv⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void timev(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.timev⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void floatv(this ж<encoder> Ꮡe, @string tag, reflect.Value @in) => yaml_package.floatv⁔(Ꮡe, tag, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void nilv(this ж<encoder> Ꮡe) => yaml_package.nilv⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void emitScalar(this ж<encoder> Ꮡe, @string value, @string anchor, @string tag, yaml_scalar_style_t style) => yaml_package.emitScalar⁔(Ꮡe, value, anchor, tag, style);
}
partial class yamlᴛkeyList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this keyList l) => yaml_package.Len⁔(l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this keyList l, nint i, nint j) => yaml_package.Swap⁔(l, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this keyList l, nint i, nint j) => yaml_package.Less⁔(l, i, j);
}
partial class yamlᴛparser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void init(this ж<parser> Ꮡp) => yaml_package.init⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void destroy(this ж<parser> Ꮡp) => yaml_package.destroy⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void expect(this ж<parser> Ꮡp, yaml_event_type_t e) => yaml_package.expect⁔(Ꮡp, e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static yaml_event_type_t peek(this ж<parser> Ꮡp) => yaml_package.peek⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void fail(this ref parser p) => yaml_package.fail⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void anchor(this ref parser p, ж<node> Ꮡn, slice<byte> anchor) => yaml_package.anchor⁔(ref p, Ꮡn, anchor);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node> parse(this ж<parser> Ꮡp) => yaml_package.parse⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node> node(this ref parser p, nint kind) => yaml_package.node⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node> document(this ж<parser> Ꮡp) => yaml_package.document⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node> alias(this ж<parser> Ꮡp) => yaml_package.alias⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node> scalar(this ж<parser> Ꮡp) => yaml_package.scalar⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node> sequence(this ж<parser> Ꮡp) => yaml_package.sequence⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<node> mapping(this ж<parser> Ꮡp) => yaml_package.mapping⁔(Ꮡp);
}
partial class yamlᴛyaml_event_t {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static yaml_scalar_style_t scalar_style(this ref yaml_event_t e) => yaml_package.scalar_style⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static yaml_sequence_style_t sequence_style(this ref yaml_event_t e) => yaml_package.sequence_style⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static yaml_mapping_style_t mapping_style(this ref yaml_event_t e) => yaml_package.mapping_style⁔(ref e);
}
partial class yamlᴛyaml_event_type_t {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this yaml_event_type_t e) => yaml_package.String⁔(e);
}
partial class yamlᴛyaml_parser_state_t {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this yaml_parser_state_t ps) => yaml_package.String⁔(ps);
}
partial class yamlᴛyaml_token_type_t {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this yaml_token_type_t tt) => yaml_package.String⁔(tt);
}
// </MethodForwarders>
