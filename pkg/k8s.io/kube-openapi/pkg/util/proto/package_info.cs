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
using openapi_v2 = go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using openapi_v3 = go.github.com.google.gnostic_models.openapiv3.openapi_v3_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.kube_openapi.pkg.util.proto_package;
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
[assembly: GoImplement<Arbitrary, Schema>(Pointer = true)]
[assembly: GoImplement<Definitions, Models>(Pointer = true)]
[assembly: GoImplement<Kind, Schema>(Pointer = true)]
[assembly: GoImplement<Map, Schema>(Pointer = true)]
[assembly: GoImplement<Primitive, Schema>(Pointer = true)]
[assembly: GoImplement<Ref, Reference>(Pointer = true)]
[assembly: GoImplement<Ref, Schema>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.kube_openapi.pkg.util.proto_package.Array, Schema>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(BaseSchema))]
[assembly: GoFieldAccess(typeof(Definitions))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv3.openapi_v3_package.AdditionalPropertiesItem_SchemaOrReference))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv3.openapi_v3_package.NamedAny))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv3.openapi_v3_package.SchemaOrReference_Reference))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv3.openapi_v3_package.SchemaOrReference_Schema))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/util/proto/document.go", "document.cs", "ABw4ooKClKiClIKClIKUgoKCpqYABhKWgryCuIKCgoKUtqqkgpaCqIKUgoKUkoKU7qKClIKClKaigoKUAAcSooKUhIKSgpS4goKCppKClNyCgoKUgpQADQ6kkoKU7qKClIKUhpSCgpSSgpTcooKUgqaClIKCgoKCgpSmkoKUAAcQgpKClM6ihpSCmoaaxoKUgpTGpKrMgqaClIKmggAIFJSCpoKmgqaC", "", "", "139=GetDescription/1/1/1,GetVendorExtension/1/1/3,VendorExtensionToMap/1/1/3;211=GetFormat/1/1/3;274=GetRequired/1/1/2")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/util/proto/document_v3.go", "document_v3.cs", "ABw8griCgqqCuIKClIKmgoKGyKayuIjKgoKmAAgSgoKUAAIQtMS2qqKkgoa4gpSkpKTIooKCgqaClIKCgoKCgpSmgoKmAAgQgoKClMqCAA4OpoKCpgAIDqKCgoimgoKmgoKU3qKClJSmgoKU2IKUyMS2goKU3IKClIKClKaigqaCgqYABxCClIKClIKUgoKCpqY=", "", "", "171=GetRequired/1/1/2;214=GetType/1/1/2,GetFormat/1/1/3;318=GetDescription/1/1/1,GetSpecificationExtension/1/1/3,SpecificationExtensionToMap/1/1/3")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/util/proto/openapi.go", "openapi.cs", "AEC4AYKmooKUgpSmgqaCqILeggAMHoKmgqaCpoIABxSUgqaCAAkklIKmgoKClKiCgoKmqIKCgpSCAAcWlIKmggAIGpSCpoKClAAGEJSCgriC", "", "", "90=Sprintf/1/1/2;97=Sprintf/1/1/2")]
// </GoSourcePositionMaps>

namespace go.k8s.io.kube_openapi.pkg.util;

using static global::go.k8s.io.kube_openapi.pkg.util.proto_package;
using openapi_v2 = global::go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using openapi_v3 = global::go.github.com.google.gnostic_models.openapiv3.openapi_v3_package;

[GoPackage("proto", ImportPath = "k8s.io/kube-openapi/pkg/util/proto")]
public static partial class proto_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface Models {}
    public partial interface Reference {}
    public partial interface Schema {}
    public partial interface SchemaVisitor {}
    public partial interface SchemaVisitorArbitrary {}
    public partial struct Arbitrary {}
    public partial struct Array {}
    [GoBoxViews] public partial struct BaseSchema {}
    public partial struct Definitions {}
    public partial struct Kind {}
    public partial struct Map {}
    public partial struct Path {}
    public partial struct Primitive {}
    public partial struct Ref {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸopenapiv2() => builtin.initPackage(typeof(github.com.google.gnostic_models.openapiv2.openapi_v2_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸopenapiv3() => builtin.initPackage(typeof(github.com.google.gnostic_models.openapiv3.openapi_v3_package));
    [GoInit] internal static void initᴛᴛimportꓸgo_yaml_inꓸyamlꓸv2() => builtin.initPackage(typeof(global::go.go.yaml.@in.yaml.v2.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸgo_yaml_inꓸyamlꓸv3() => builtin.initPackage(typeof(global::go.go.yaml.@in.yaml.v3.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(proto_package.Arbitrary)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛArbitrary;
[GoMethodHost(typeof(proto_package.Array)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛArray;
[GoMethodHost(typeof(proto_package.BaseSchema)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛBaseSchema;
[GoMethodHost(typeof(proto_package.Definitions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛDefinitions;
[GoMethodHost(typeof(proto_package.Kind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛKind;
[GoMethodHost(typeof(proto_package.Map)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛMap;
[GoMethodHost(typeof(proto_package.Path)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛPath;
[GoMethodHost(typeof(proto_package.Primitive)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛPrimitive;
[GoMethodHost(typeof(proto_package.Ref)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoᴛRef;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class protoᴛArbitrary {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Accept(this ж<Arbitrary> Ꮡa, SchemaVisitor v) => proto_package.Accept⁔(Ꮡa, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ref Arbitrary a) => proto_package.GetName⁔(ref a);
}
partial class protoᴛArray {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Accept(this ж<Array> Ꮡa, SchemaVisitor v) => proto_package.Accept⁔(Ꮡa, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string GetName(this ref Array a) => proto_package.GetName⁔(ref a);
}
partial class protoᴛBaseSchema {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetDescription(this ref BaseSchema b) => proto_package.GetDescription⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, any> GetExtensions(this ref BaseSchema b) => proto_package.GetExtensions⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any GetDefault(this ref BaseSchema b) => proto_package.GetDefault⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Path> GetPath(this ж<BaseSchema> Ꮡb) => proto_package.GetPath⁔(Ꮡb);
}
partial class protoᴛDefinitions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseReference(this ж<Definitions> Ꮡd, ж<openapi_v2.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseReference⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (BaseSchema, error) parseBaseSchema(this ref Definitions d, ж<openapi_v2.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseBaseSchema⁔(ref d, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseMap(this ж<Definitions> Ꮡd, ж<openapi_v2.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseMap⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parsePrimitive(this ref Definitions d, ж<openapi_v2.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parsePrimitive⁔(ref d, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseArray(this ж<Definitions> Ꮡd, ж<openapi_v2.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseArray⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseKind(this ж<Definitions> Ꮡd, ж<openapi_v2.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseKind⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseArbitrary(this ref Definitions d, ж<openapi_v2.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseArbitrary⁔(ref d, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Schema, error) ParseSchema(this ж<Definitions> Ꮡd, ж<openapi_v2.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.ParseSchema⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Schema LookupModel(this ref Definitions d, @string model) => proto_package.LookupModel⁔(ref d, model);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ListModels(this ref Definitions d) => proto_package.ListModels⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Schema, error) ParseV3SchemaReference(this ж<Definitions> Ꮡd, ж<openapi_v3.Reference> Ꮡs, ж<Path> Ꮡpath) => proto_package.ParseV3SchemaReference⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Schema, error) ParseV3SchemaOrReference(this ж<Definitions> Ꮡd, ж<openapi_v3.SchemaOrReference> Ꮡs, ж<Path> Ꮡpath) => proto_package.ParseV3SchemaOrReference⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Schema, error) ParseSchemaV3(this ж<Definitions> Ꮡd, ж<openapi_v3.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.ParseSchemaV3⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseV3Kind(this ж<Definitions> Ꮡd, ж<openapi_v3.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseV3Kind⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseV3Arbitrary(this ref Definitions d, ж<openapi_v3.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseV3Arbitrary⁔(ref d, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseV3Primitive(this ref Definitions d, ж<openapi_v3.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseV3Primitive⁔(ref d, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseV3Array(this ж<Definitions> Ꮡd, ж<openapi_v3.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseV3Array⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Schema, error) parseV3Map(this ж<Definitions> Ꮡd, ж<openapi_v3.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseV3Map⁔(Ꮡd, Ꮡs, Ꮡpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<BaseSchema>, error) parseV3BaseSchema(this ref Definitions d, ж<openapi_v3.Schema> Ꮡs, ж<Path> Ꮡpath) => proto_package.parseV3BaseSchema⁔(ref d, Ꮡs, Ꮡpath);
}
partial class protoᴛKind {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Accept(this ж<Kind> Ꮡk, SchemaVisitor v) => proto_package.Accept⁔(Ꮡk, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ref Kind k) => proto_package.GetName⁔(ref k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsRequired(this ref Kind k, @string field) => proto_package.IsRequired⁔(ref k, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> Keys(this ref Kind k) => proto_package.Keys⁔(ref k);
}
partial class protoᴛMap {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Accept(this ж<Map> Ꮡm, SchemaVisitor v) => proto_package.Accept⁔(Ꮡm, v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string GetName(this ref Map m) => proto_package.GetName⁔(ref m);
}
partial class protoᴛPath {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> Get(this ж<Path> Ꮡp) => proto_package.Get⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this ж<Path> Ꮡp) => proto_package.Len⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Path> Ꮡp) => proto_package.String⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Path ArrayPath(this ж<Path> Ꮡp, nint i) => proto_package.ArrayPath⁔(Ꮡp, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Path FieldPath(this ж<Path> Ꮡp, @string field) => proto_package.FieldPath⁔(Ꮡp, field);
}
partial class protoᴛPrimitive {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Accept(this ж<Primitive> Ꮡp, SchemaVisitor v) => proto_package.Accept⁔(Ꮡp, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ref Primitive p) => proto_package.GetName⁔(ref p);
}
partial class protoᴛRef {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Reference(this ref Ref r) => proto_package.Reference⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Schema SubSchema(this ref Ref r) => proto_package.SubSchema⁔(ref r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Accept(this ж<Ref> Ꮡr, SchemaVisitor v) => proto_package.Accept⁔(Ꮡr, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ref Ref r) => proto_package.GetName⁔(ref r);
}
// </MethodForwarders>
