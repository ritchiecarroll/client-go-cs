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
using jsontext = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.kube_openapi.pkg.spec3_package;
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
[assembly: GoImplicitConv<EncodingProps, encodingPropsOmitZero>]
[assembly: GoImplicitConv<HeaderProps, headerPropsOmitZero>]
[assembly: GoImplicitConv<MediaTypeProps, mediaTypePropsOmitZero>]
[assembly: GoImplicitConv<OperationProps, operationPropsOmitZero>]
[assembly: GoImplicitConv<ParameterProps, parameterPropsOmitZero>]
[assembly: GoImplicitConv<RequestBodyProps, requestBodyPropsOmitZero>]
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Encoding))]
[assembly: GoFieldAccess(typeof(Example))]
[assembly: GoFieldAccess(typeof(ExternalDocumentation))]
[assembly: GoFieldAccess(typeof(Header))]
[assembly: GoFieldAccess(typeof(Link))]
[assembly: GoFieldAccess(typeof(MediaType))]
[assembly: GoFieldAccess(typeof(OAuthFlow))]
[assembly: GoFieldAccess(typeof(OpenAPI))]
[assembly: GoFieldAccess(typeof(Operation))]
[assembly: GoFieldAccess(typeof(Parameter))]
[assembly: GoFieldAccess(typeof(Path))]
[assembly: GoFieldAccess(typeof(Paths))]
[assembly: GoFieldAccess(typeof(RequestBody))]
[assembly: GoFieldAccess(typeof(Response))]
[assembly: GoFieldAccess(typeof(Responses))]
[assembly: GoFieldAccess(typeof(ResponsesProps))]
[assembly: GoFieldAccess(typeof(SecurityScheme))]
[assembly: GoFieldAccess(typeof(Server))]
[assembly: GoFieldAccess(typeof(ServerVariable))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.ExternalDocumentation))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.Info))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.Ref))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.Schema))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.SchemaOrArray))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.SchemaOrBool))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.SchemaOrStringArray))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/encoding.go", "encoding.cs", "ACZGooKUgoKUgoKU9oKIgoKmgoKUgIKkgIKk9oKIgqaCgg==")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/example.go", "example.cs", "AChOooKUgoKUgoKUgoKU9IKKgoKCpoKClICCpICCpICCpPaiiICCpICCpIKU")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/external_documentation.go", "external_documentation.cs", "ACtUooKUgoKUgoKU9oKIgoKmgoKUgIKkgIKk9oKIgpSCgg==")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/fuzz.go", "fuzz.cs", "ABAmgoKClKaagqaCgoKCpoKC3pS0grSC2oKCtoKCgpSCgoLIgoKUlIKClLS05rSCgoKCgoK0grSmlLS0tLS02IKClIKUlrS02IKClIKmgoKUgqaCgoKChIKCuIKClIKmhIKCpoKC3IKCgpTYgqamlIKUgoK4goKCgpSCgoKCgs6CgoKUyoKClISCgoKUgoKCgpiCgoI=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/header.go", "header.cs", "AChOooKUgoKUgoKUgoKUAAgGgoqCgoKmgoKUgIKkgIKkgIK29qKIgIKkgIKkgoI=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/media_type.go", "media_type.cs", "ACZMooKUgoKUgoKU9oKIgoKmgoKUgIKkgIKk9oKIgpSClA==")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/operation.go", "operation.cs", "ACZMooKUgoKUgoKU9oKIgoKogoKUgpT2goiClIKC")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/parameter.go", "parameter.cs", "AChOooKUgoKUgoKUgoKUAAgGgoqCgoKmgoKmgIKkgIKkgIK29qKIgIKkgIKkgoI=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/path.go", "path.cs", "AClMooKUgoKmgoKCpoKClIKmgoKCgqaCgqaoooKUgoCCpIKCgpSCgpSUgoKUgoKUpqaCgoKUpIKkgoKCpoKmpIKCpoKUtIKCpoKUtIKCAAgKAAocooKUgoKUgoKUgoKUAAgGgoqCgoKmgoKUgIKkgIKkgIKk9qKagIKkgIKkgpQ=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/request_body.go", "request_body.cs", "AChOooKUgoKUgoKUgoKUAAgGgoqCgoKmgoKUgIKkgIKkgIKkABMmooiAgqSAgqSCgg==")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/response.go", "response.cs", "AClQooKUgoKUgoKUAAkGgoqCgoKmgpSCpoKClICCpICCpAAHGIKCgpSClKiigpSCgIKkgIKCgpSCpISCgpSCgpSmpqKCgpSkgqSCgoKUgpSkgoKmgpS0goKUtIKCgqaClAAICgAKHKKClIKClIKClIKClAAIBoKKgoKCpoKClICCpICCpICCpPaiiICCpICCpIKCAA8uooKUgoKUgoKUgoKUAAgGgoqCgoKmgoKUgIKkgIKkgIK29qKIgIKkgIKkgoI=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/security_scheme.go", "security_scheme.cs", "ACdKooKUgoKUgoKUgoKUAAgGgoqCgoKogoCCpICCpAASPIKCgpSCgpSogoKU")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/server.go", "server.cs", "ACxYooKUgoKUgoKU9oKIgoKmgoKmgIKkgIKk9oKIgpSClAANJKKClIKClIKClPaCiIKCpoKClICCpICCpPaCiIKUgpQ=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/spec3/spec.go", "spec.cs", "ACtcgoSClMaCgpSEAAwGggAAFA==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.kube_openapi.pkg;

using static global::go.k8s.io.kube_openapi.pkg.spec3_package;
using jsontext = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;

[GoPackage("spec3", ImportPath = "k8s.io/kube-openapi/pkg/spec3")]
public static partial class spec3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("ArbitraryKeys")] internal partial struct MarshalJSONTo_ArbitraryKeys {}
    [GoLocalName("OpenAPIOmitZero")] internal partial struct MarshalJSONTo_OpenAPIOmitZero {}
    internal partial struct MarshalJSONTo_x {}
    internal partial struct MarshalJSONTo_xᴛ1 {}
    internal partial struct MarshalJSONTo_xᴛ10 {}
    internal partial struct MarshalJSONTo_xᴛ11 {}
    internal partial struct MarshalJSONTo_xᴛ12 {}
    internal partial struct MarshalJSONTo_xᴛ13 {}
    internal partial struct MarshalJSONTo_xᴛ14 {}
    internal partial struct MarshalJSONTo_xᴛ2 {}
    internal partial struct MarshalJSONTo_xᴛ3 {}
    internal partial struct MarshalJSONTo_xᴛ4 {}
    internal partial struct MarshalJSONTo_xᴛ5 {}
    internal partial struct MarshalJSONTo_xᴛ6 {}
    internal partial struct MarshalJSONTo_xᴛ7 {}
    internal partial struct MarshalJSONTo_xᴛ8 {}
    internal partial struct MarshalJSONTo_xᴛ9 {}
    [GoLocalName("OpenAPIWithNoFunctions")] internal partial struct MarshalJSON_OpenAPIWithNoFunctions {}
    internal partial struct UnmarshalJSONFrom_x {}
    internal partial struct UnmarshalJSONFrom_xᴛ1 {}
    internal partial struct UnmarshalJSONFrom_xᴛ10 {}
    internal partial struct UnmarshalJSONFrom_xᴛ11 {}
    internal partial struct UnmarshalJSONFrom_xᴛ12 {}
    internal partial struct UnmarshalJSONFrom_xᴛ2 {}
    internal partial struct UnmarshalJSONFrom_xᴛ3 {}
    internal partial struct UnmarshalJSONFrom_xᴛ4 {}
    internal partial struct UnmarshalJSONFrom_xᴛ5 {}
    internal partial struct UnmarshalJSONFrom_xᴛ6 {}
    internal partial struct UnmarshalJSONFrom_xᴛ7 {}
    internal partial struct UnmarshalJSONFrom_xᴛ8 {}
    internal partial struct UnmarshalJSONFrom_xᴛ9 {}
    [GoLocalName("OpenAPIWithNoFunctions")] internal partial struct UnmarshalJSON_OpenAPIWithNoFunctions {}
    internal partial struct encodingPropsOmitZero {}
    internal partial struct headerPropsOmitZero {}
    internal partial struct mediaTypePropsOmitZero {}
    internal partial struct operationPropsOmitZero {}
    internal partial struct parameterPropsOmitZero {}
    internal partial struct requestBodyPropsOmitZero {}
    public partial struct Components {}
    [GoBoxViews] public partial struct Encoding {}
    public partial struct EncodingProps {}
    [GoBoxViews] public partial struct Example {}
    public partial struct ExampleProps {}
    [GoBoxViews] public partial struct ExternalDocumentation {}
    public partial struct ExternalDocumentationProps {}
    [GoBoxViews] public partial struct Header {}
    public partial struct HeaderProps {}
    [GoBoxViews] public partial struct Link {}
    public partial struct LinkProps {}
    [GoBoxViews] public partial struct MediaType {}
    public partial struct MediaTypeProps {}
    [GoBoxViews] public partial struct OAuthFlow {}
    public partial struct OAuthFlowProps {}
    public partial struct OpenAPI {}
    [GoBoxViews] public partial struct Operation {}
    public partial struct OperationProps {}
    [GoBoxViews] public partial struct Parameter {}
    public partial struct ParameterProps {}
    [GoBoxViews] public partial struct Path {}
    public partial struct PathProps {}
    [GoBoxViews] public partial struct Paths {}
    [GoBoxViews] public partial struct RequestBody {}
    public partial struct RequestBodyProps {}
    [GoBoxViews] public partial struct Response {}
    public partial struct ResponseProps {}
    [GoBoxViews] public partial struct Responses {}
    [GoBoxViews] public partial struct ResponsesProps {}
    [GoBoxViews] public partial struct SecurityScheme {}
    public partial struct SecuritySchemeProps {}
    public partial struct SecuritySchemes {}
    [GoBoxViews] public partial struct Server {}
    public partial struct ServerProps {}
    [GoBoxViews] public partial struct ServerVariable {}
    public partial struct ServerVariableProps {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswag() => builtin.initPackage(typeof(github.com.go_openapi.swag_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjsonꓸjsontext() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸvalidationꓸspec() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.validation.spec_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸrandfill() => builtin.initPackage(typeof(sigs.k8s.io.randfill_package));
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
[GoMethodHost(typeof(spec3_package.Encoding)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛEncoding;
[GoMethodHost(typeof(spec3_package.Example)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛExample;
[GoMethodHost(typeof(spec3_package.ExternalDocumentation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛExternalDocumentation;
[GoMethodHost(typeof(spec3_package.Header)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛHeader;
[GoMethodHost(typeof(spec3_package.Link)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛLink;
[GoMethodHost(typeof(spec3_package.MediaType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛMediaType;
[GoMethodHost(typeof(spec3_package.OAuthFlow)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛOAuthFlow;
[GoMethodHost(typeof(spec3_package.OpenAPI)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛOpenAPI;
[GoMethodHost(typeof(spec3_package.Operation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛOperation;
[GoMethodHost(typeof(spec3_package.Parameter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛParameter;
[GoMethodHost(typeof(spec3_package.Path)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛPath;
[GoMethodHost(typeof(spec3_package.Paths)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛPaths;
[GoMethodHost(typeof(spec3_package.RequestBody)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛRequestBody;
[GoMethodHost(typeof(spec3_package.Response)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛResponse;
[GoMethodHost(typeof(spec3_package.Responses)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛResponses;
[GoMethodHost(typeof(spec3_package.ResponsesProps)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛResponsesProps;
[GoMethodHost(typeof(spec3_package.SecurityScheme)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛSecurityScheme;
[GoMethodHost(typeof(spec3_package.Server)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛServer;
[GoMethodHost(typeof(spec3_package.ServerVariable)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spec3ᴛServerVariable;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class spec3ᴛEncoding {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Encoding> Ꮡe) => spec3_package.MarshalJSON⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Encoding e, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref e, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Encoding> Ꮡe, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡe, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Encoding e, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(ref e, Ꮡdec);
}
partial class spec3ᴛExample {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Example> Ꮡe) => spec3_package.MarshalJSON⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Example e, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref e, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Example> Ꮡe, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡe, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Example> Ꮡe, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(Ꮡe, Ꮡdec);
}
partial class spec3ᴛExternalDocumentation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<ExternalDocumentation> Ꮡe) => spec3_package.MarshalJSON⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref ExternalDocumentation e, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref e, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<ExternalDocumentation> Ꮡe, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡe, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref ExternalDocumentation e, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(ref e, Ꮡdec);
}
partial class spec3ᴛHeader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Header> Ꮡh) => spec3_package.MarshalJSON⁔(Ꮡh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Header h, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref h, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Header> Ꮡh, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡh, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Header> Ꮡh, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(Ꮡh, Ꮡdec);
}
partial class spec3ᴛLink {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Link> Ꮡr) => spec3_package.MarshalJSON⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Link r, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref r, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Link> Ꮡr, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡr, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Link> Ꮡl, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(Ꮡl, Ꮡdec);
}
partial class spec3ᴛMediaType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<MediaType> Ꮡm) => spec3_package.MarshalJSON⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref MediaType e, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref e, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<MediaType> Ꮡm, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref MediaType m, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(ref m, Ꮡdec);
}
partial class spec3ᴛOAuthFlow {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ref OAuthFlow o) => spec3_package.MarshalJSON⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<OAuthFlow> Ꮡo, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡo, data);
}
partial class spec3ᴛOpenAPI {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<OpenAPI> Ꮡo, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡo, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<OpenAPI> Ꮡo) => spec3_package.MarshalJSON⁔(Ꮡo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ж<OpenAPI> Ꮡo, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(Ꮡo, Ꮡenc);
}
partial class spec3ᴛOperation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Operation> Ꮡo) => spec3_package.MarshalJSON⁔(Ꮡo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Operation o, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref o, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Operation> Ꮡo, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡo, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Operation o, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(ref o, Ꮡdec);
}
partial class spec3ᴛParameter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Parameter> Ꮡp) => spec3_package.MarshalJSON⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Parameter p, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref p, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Parameter> Ꮡp, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡp, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Parameter> Ꮡp, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(Ꮡp, Ꮡdec);
}
partial class spec3ᴛPath {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Path> Ꮡp) => spec3_package.MarshalJSON⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Path p, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref p, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Path> Ꮡp, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡp, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Path> Ꮡp, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(Ꮡp, Ꮡdec);
}
partial class spec3ᴛPaths {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Paths> Ꮡp) => spec3_package.MarshalJSON⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Paths p, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref p, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Paths> Ꮡp, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡp, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Paths p, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(ref p, Ꮡdec);
}
partial class spec3ᴛRequestBody {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<RequestBody> Ꮡr) => spec3_package.MarshalJSON⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref RequestBody r, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref r, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<RequestBody> Ꮡr, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡr, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<RequestBody> Ꮡr, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(Ꮡr, Ꮡdec);
}
partial class spec3ᴛResponse {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Response> Ꮡr) => spec3_package.MarshalJSON⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this Response r, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(r, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Response> Ꮡr, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡr, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Response> Ꮡr, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(Ꮡr, Ꮡdec);
}
partial class spec3ᴛResponses {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Responses> Ꮡr) => spec3_package.MarshalJSON⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this Responses r, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(r, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Responses> Ꮡr, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡr, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ UnmarshalJSONFrom(this ref Responses r, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(ref r, Ꮡdec);
}
partial class spec3ᴛResponsesProps {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ResponsesProps r) => spec3_package.MarshalJSON⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<ResponsesProps> Ꮡr, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡr, data);
}
partial class spec3ᴛSecurityScheme {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<SecurityScheme> Ꮡs) => spec3_package.MarshalJSON⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref SecurityScheme s, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref s, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<SecurityScheme> Ꮡs, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡs, data);
}
partial class spec3ᴛServer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<Server> Ꮡs) => spec3_package.MarshalJSON⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref Server s, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref s, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Server> Ꮡs, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡs, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Server s, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(ref s, Ꮡdec);
}
partial class spec3ᴛServerVariable {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ж<ServerVariable> Ꮡs) => spec3_package.MarshalJSON⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this ref ServerVariable s, ж<jsontext.Encoder> Ꮡenc) => spec3_package.MarshalJSONTo⁔(ref s, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<ServerVariable> Ꮡs, slice<byte> data) => spec3_package.UnmarshalJSON⁔(Ꮡs, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref ServerVariable s, ж<jsontext.Decoder> Ꮡdec) => spec3_package.UnmarshalJSONFrom⁔(ref s, Ꮡdec);
}
// </MethodForwarders>
