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
using bufio = go.bufio_package;
using gzip = go.compress.gzip_package;
using http = go.net.http_package;
using net = go.net_package;
using zlib = go.compress.zlib_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.emicklei.go_restful.v3.restful_package;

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
[assembly: GoImplement<BoundedCachedCompressors, CompressorProvider>(Pointer = true)]
[assembly: GoImplement<CompressingResponseWriter, go.net.http_package.ResponseWriter>(Pointer = true)]
[assembly: GoImplement<CurlyRouter, RouteSelector>(Pointer = true)]
[assembly: GoImplement<CurlyRouter, RouteSelector>]
[assembly: GoImplement<Response, go.net.http_package.ResponseWriter>(Pointer = true)]
[assembly: GoImplement<Response, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<RouterJSR311, PathProcessor>(Pointer = true)]
[assembly: GoImplement<RouterJSR311, PathProcessor>]
[assembly: GoImplement<RouterJSR311, RouteSelector>(Pointer = true)]
[assembly: GoImplement<RouterJSR311, RouteSelector>]
[assembly: GoImplement<ServiceError, error>]
[assembly: GoImplement<SyncPoolCompessors, CompressorProvider>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<defaultPathProcessor, PathProcessor>]
[assembly: GoImplement<entityJSONAccess, EntityReaderWriter>]
[assembly: GoImplement<entityXMLAccess, EntityReaderWriter>]
[assembly: GoImplement<go.compress.gzip_package.Reader, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<go.compress.gzip_package.Writer, io_package.WriteCloser>(Pointer = true)]
[assembly: GoImplement<go.compress.zlib_package.Writer, io_package.WriteCloser>(Pointer = true)]
[assembly: GoImplement<go.net.http_package.HandlerFunc, go.net.http_package.Handler>]
[assembly: GoImplement<go.net.http_package.ResponseWriter, io_package.Writer>]
[assembly: GoImplement<routeAccessor, RouteReader>]
[assembly: GoImplement<sortableCurlyRoutes, sort_package.Interface>]
[assembly: GoImplement<sortableDispatcherCandidates, sort_package.Interface>(Pointer = true)]
[assembly: GoImplement<sortableRouteCandidates, sort_package.Interface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(BoundedCachedCompressors))]
[assembly: GoFieldAccess(typeof(CompressingResponseWriter))]
[assembly: GoFieldAccess(typeof(Container))]
[assembly: GoFieldAccess(typeof(ParameterData))]
[assembly: GoFieldAccess(typeof(Request))]
[assembly: GoFieldAccess(typeof(Response))]
[assembly: GoFieldAccess(typeof(Route))]
[assembly: GoFieldAccess(typeof(WebService))]
[assembly: GoFieldAccess(typeof(entityReaderWriters))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(pathExpression))]
[assembly: GoFieldAccess(typeof(sortableDispatcherCandidates))]
[assembly: GoFieldAccess(typeof(sortableRouteCandidates))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/compress.go", "compress.cs", "ABg6gqiCqoKClKiCqIKChJSogoKmgoKUgpaCpoKsgoKClKqCgpSCgoSCgoKUgpS6goKCgoKCgoKCgoKCgoKUlA==")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/compressor_cache.go", "compressor_cache.cs", "ABAwgu6CkqSCpKiCgtikqoSCuoKC2KSqhIK6goLYpKqEgg==")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/compressor_pools.go", "compressor_pools.cs", "ABIsggAMGoKmgqaCpoKmgqaCpoSCgpSmhoKCgoKCgoKClKaCgoKU", "25-25:1;28-28:2;31-31:3")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/compressors.go", "compressors.cs", "ABNMgqqCqIKClA==")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/container.go", "container.cs", "AB1IggANJIIABBSCrIKogqiCqLKCloKogoKCuoKUgqyyhIKCloKCgoKmgoKCpqaygoKClIKEgoKCgoSClKaCroKCgoKCgpSUgoKsooKCpqiCgpSClKi0loKCuoKCgoLMgoKCgoKCpoKGgpSC2IKohoKClIKCgoKSgoKC3IKClIKEhIKCgoLclpSWgoKClKikgoKqgoKmhIKCuIKCgpKCgoK4gpaihIKCppaCgriCgoKCkoKCgsqCrIKCgoKmgqSmqoKoooKCgoKUqKSCgoKCgoKCgoKCgt6qooKC", "213-217:1;221-226:2;233-239:3;243-250:4;329-333:1;351-381:1;361-365:1.1;388-398:1;394-396:1.1", "", "31=NewServeMux/1/1/2;203=Invoke/1/1/6", "", "185:57,186:9,192:61,193:13,290:58,291:9,322:61,323:13")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/cors_filter.go", "cors_filter.cs", "ABZesoKCgpSClIKClIKUgoKClIKUgoK4gqiygoKUuIKCgsqUgoKCgoLKuIKCqoKCgoKCuIKClIKCgpSogoKmgpSmooKCuIKCuIKCuIKCgqamgoKClIKm")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/curly.go", "curly.cs", "ABM0gqqCgoKmqriUgoKClJSCgoKUlIKClKiigoKCgqaCqLKEgoKoooSUgoKClIKCpoKChIKClIK4gpSmqoKCgoKUqIKCgrqCgqiCpoKmmIS6goKCgoKCgqaqgoKUgoKCgoKClISClJSEgoK6gpSm")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/curly_route.go", "curly_route.cs", "AAwigqaigoKUpoKUgpSCgpaClIKWgpSClA==")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/custom_verb.go", "custom_verb.cs", "AAgcAAQQgqaCpoKCgqaCloKCupaCpqaC")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/entity_accessors.go", "entity_accessors.cs", "AA0ekpIAByAACRaCgqiCgoKCmIKqgqiigoKChoKCuAAGFKKogqiigoSUhIKClIKCgoKUgpaCggAGFKKCgqiCqKKChJSEgoKUgoKCloKC")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/extensions.go", "extensions.cs", "AAgegoKU")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/filter.go", "filter.cs", "AA8kooKClAAFEqKCgoI=")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/filter_adapter.go", "filter_adapter.cs", "AAkWgoKCgoKm", "12-20:1;13-17:1.1")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/jsr311.go", "jsr311.cs", "AA8uuoKCloKCqIKqsoKCgoKCgoKUpqKCgoKmqKKCgoKCgoKmgqaCgpSogoKCgqaCgpSCgoKCgqa0gqiCgoKCgqaCgpSogoKCgpSCgqaCgpSCgpS6qoSoooKCgoKCgoLKgoKUlJaCgoKCpqiCgoKCgriCgpSUggAJGIKmgu6ClIKUgoKEgpSCloKUgpaClIKWAA0ggpSClIKChIKUgpaClIKW", "", "", "145=Join/1/1/2,Sprintf/1/1/2")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/logger.go", "logger.cs", "AAoagqqCgqiCqII=")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/mime.go", "mime.cs", "AA0cgoSCgqbOooKCgpaCgoKClKa4")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/options_filter.go", "options_filter.cs", "AAcaooKCpoKClIKCgqyC")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/parameter.go", "parameter.cs", "ABReggAbRIKogqaigpSigpSigqaigqaigqaigqiigqiigqiigqiigqiilIKClJSCgpSoooKoooKoooKoooKoooKoopKoooKosoKosoKosoKosoKosoKosoKoooI=")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/path_expression.go", "path_expression.cs", "ABI2grKCgpSo0oKEgoKClIKEgoKEgoKClKiClIKUgoKm")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/path_processor.go", "path_processor.cs", "AA4sooKCooKClJSCgqaChIKCgoKUqIKUgpS4qIKCgoSCpg==")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/request.go", "request.cs", "ABUsggAGGoKogqiCqIKogqiCgoKUqIKoooKWgoKCgoKCgoKUqIKCgpSCpqiCqIKqgoKWqoKClA==")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/response.go", "response.cs", "ACBEgoIAAhCCqoKCrIKClKiCqIKCqIKsgoKCgoKCuIKCgsyChIKUgpSCmIKCpoKmqIIAAhSigoKClKqCqoKqgqqCqoKqooKClJSoooKogoSUgoKUqKKCgoK8goKogoSUqoKCgqyCqIKogg==")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/route.go", "route.cs", "ACeCAYKCqLKCgoKCgoKmgqiCgoKCgpSUgpSCgpSCgqaCAAQQhISmhISCgoK4gqimgoKCgpSUgpSCgoKmgsyCgpSElrqCqKI=")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/route_builder.go", "route_builder.cs", "ACpyooKUqqKCqKKCqLKCqLKCqKKCqKKCqKKCqrKCgpSCgoKUgoKCgoKCqqKCgqaosoKoooKUgqqigqiCgqqi3oKUgqiigoKCgqiiuKiigpSCqKKClIKoooKuooIAGDyigqiiggACGqKCqLKCrIKClIK8ooKogoKCgpSCgpSChJQAFzCClIKCqISClAAGEIKCgoKCgoKCgoKClA==", "", "", "317=concatPath/1/1/2")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/route_reader.go", "route_reader.cs", "ABQwgpSClIKUgpSClIKUgqiClIKogoKCgoKUpg==")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/service_error.go", "service_error.cs", "AA4ogqiCqII=")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/web_service.go", "web_service.cs", "ABtIggAEFKKCrIKogoKCgpSoooKomKKCgpSCqKKClIKqgqqCgoKqgqqCgoKqgqqCgoKqgqqCgoKqgqqCgoKqgqaCgoKosoKCgpKoooKUgoKCgoKUlIKogqqygqqygqiigpaCgoKClKiCqIKoooKoooKoggACEIKogqiCqIKogqiCqII=")]
[assembly: GoPositionMap("github.com/emicklei/go-restful/v3@v3.13.0/web_service_container.go", "web_service_container.cs", "AAkcgoIABRSCqoKogg==")]
// </GoSourcePositionMaps>

namespace go.github.com.emicklei.go_restful.v3;

using static go.github.com.emicklei.go_restful.v3.restful_package;
using bufio = go.bufio_package;
using gzip = go.compress.gzip_package;
using http = go.net.http_package;
using net = go.net_package;
using zlib = go.compress.zlib_package;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("restful", ImportPath = "github.com/emicklei/go-restful/v3")]
public static partial class restful_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct curlyRoute {}
    internal partial struct defaultPathProcessor {}
    internal partial struct dispatcherCandidate {}
    internal partial struct entityJSONAccess {}
    internal partial struct entityReaderWriters {}
    internal partial struct entityXMLAccess {}
    internal partial struct mime {}
    internal partial struct pathExpression {}
    internal partial struct routeAccessor {}
    internal partial struct routeCandidate {}
    internal partial struct sortableCurlyRoutes {}
    internal partial struct sortableDispatcherCandidates {}
    internal partial struct sortableRouteCandidates {}
    public partial interface CompressorProvider {}
    public partial interface EntityReaderWriter {}
    public partial interface PathProcessor {}
    public partial interface RouteReader {}
    public partial interface RouteSelector {}
    public partial struct BoundedCachedCompressors {}
    public partial struct CollectionFormat {}
    public partial struct CompressingResponseWriter {}
    [GoBoxViews] public partial struct Container {}
    public partial struct CrossOriginResourceSharing {}
    public partial struct CurlyRouter {}
    public partial struct ExtensionProperties {}
    public partial struct FilterChain {}
    public partial struct Header {}
    public partial struct Items {}
    public partial struct Parameter {}
    [GoBoxViews] public partial struct ParameterData {}
    public partial struct Request {}
    public partial struct Response {}
    public partial struct ResponseError {}
    public partial struct Route {}
    public partial struct RouteBuilder {}
    public partial struct RouterJSR311 {}
    public partial struct ServiceError {}
    public partial struct SyncPoolCompessors {}
    [GoBoxViews] public partial struct WebService {}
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
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸgzip() => builtin.initPackage(typeof(compress.gzip_package));
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸzlib() => builtin.initPackage(typeof(compress.zlib_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸxml() => builtin.initPackage(typeof(encoding.xml_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸemickleiꓸgo_restfulꓸv3ꓸlog() => builtin.initPackage(typeof(go.github.com.emicklei.go_restful.v3.log_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸregexp() => builtin.initPackage(typeof(regexp_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(restful_package.BoundedCachedCompressors)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛBoundedCachedCompressors;
[GoMethodHost(typeof(restful_package.CollectionFormat)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛCollectionFormat;
[GoMethodHost(typeof(restful_package.CompressingResponseWriter)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛCompressingResponseWriter;
[GoMethodHost(typeof(restful_package.Container)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛContainer;
[GoMethodHost(typeof(restful_package.CrossOriginResourceSharing)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛCrossOriginResourceSharing;
[GoMethodHost(typeof(restful_package.CurlyRouter)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛCurlyRouter;
[GoMethodHost(typeof(restful_package.ExtensionProperties)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛExtensionProperties;
[GoMethodHost(typeof(restful_package.FilterChain)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛFilterChain;
[GoMethodHost(typeof(restful_package.Parameter)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛParameter;
[GoMethodHost(typeof(restful_package.Request)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛRequest;
[GoMethodHost(typeof(restful_package.Response)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛResponse;
[GoMethodHost(typeof(restful_package.Route)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛRoute;
[GoMethodHost(typeof(restful_package.RouteBuilder)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛRouteBuilder;
[GoMethodHost(typeof(restful_package.RouterJSR311)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛRouterJSR311;
[GoMethodHost(typeof(restful_package.ServiceError)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛServiceError;
[GoMethodHost(typeof(restful_package.SyncPoolCompessors)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛSyncPoolCompessors;
[GoMethodHost(typeof(restful_package.WebService)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛWebService;
[GoMethodHost(typeof(restful_package.defaultPathProcessor)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛdefaultPathProcessor;
[GoMethodHost(typeof(restful_package.entityJSONAccess)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛentityJSONAccess;
[GoMethodHost(typeof(restful_package.entityReaderWriters)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛentityReaderWriters;
[GoMethodHost(typeof(restful_package.entityXMLAccess)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛentityXMLAccess;
[GoMethodHost(typeof(restful_package.routeAccessor)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛrouteAccessor;
[GoMethodHost(typeof(restful_package.routeCandidate)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛrouteCandidate;
[GoMethodHost(typeof(restful_package.sortableCurlyRoutes)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛsortableCurlyRoutes;
[GoMethodHost(typeof(restful_package.sortableDispatcherCandidates)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛsortableDispatcherCandidates;
[GoMethodHost(typeof(restful_package.sortableRouteCandidates)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class restfulᴛsortableRouteCandidates;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class restfulᴛBoundedCachedCompressors {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<gzip.Writer> AcquireGzipWriter(this ref BoundedCachedCompressors b) => restful_package.AcquireGzipWriter⁔(ref b);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void ReleaseGzipWriter(this ref BoundedCachedCompressors b, ж<gzip.Writer> Ꮡw) => restful_package.ReleaseGzipWriter⁔(ref b, Ꮡw);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<gzip.Reader> AcquireGzipReader(this ref BoundedCachedCompressors b) => restful_package.AcquireGzipReader⁔(ref b);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void ReleaseGzipReader(this ref BoundedCachedCompressors b, ж<gzip.Reader> Ꮡr) => restful_package.ReleaseGzipReader⁔(ref b, Ꮡr);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<zlib.Writer> AcquireZlibWriter(this ref BoundedCachedCompressors b) => restful_package.AcquireZlibWriter⁔(ref b);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void ReleaseZlibWriter(this ref BoundedCachedCompressors b, ж<zlib.Writer> Ꮡw) => restful_package.ReleaseZlibWriter⁔(ref b, Ꮡw);
}
partial class restfulᴛCollectionFormat {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this CollectionFormat cf) => restful_package.String⁔(cf);
}
partial class restfulᴛCompressingResponseWriter {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static http.Header Header(this ref CompressingResponseWriter c) => restful_package.Header⁔(ref c);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void WriteHeader(this ref CompressingResponseWriter c, nint status) => restful_package.WriteHeader⁔(ref c, status);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (nint, error) Write(this ref CompressingResponseWriter c, slice<byte> bytes) => restful_package.Write⁔(ref c, bytes);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static /*<-*/channel<bool> CloseNotify(this ref CompressingResponseWriter c) => restful_package.CloseNotify⁔(ref c);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Flush(this ref CompressingResponseWriter c) => restful_package.Flush⁔(ref c);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Close(this ref CompressingResponseWriter c) => restful_package.Close⁔(ref c);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool isCompressorClosed(this ref CompressingResponseWriter c) => restful_package.isCompressorClosed⁔(ref c);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (net.Conn, ж<bufio.ReadWriter>, error) Hijack(this ref CompressingResponseWriter c) => restful_package.Hijack⁔(ref c);
}
partial class restfulᴛContainer {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void RecoverHandler(this ref Container c, RecoverHandleFunction handler) => restful_package.RecoverHandler⁔(ref c, handler);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void ServiceErrorHandler(this ref Container c, ServiceErrorHandleFunction handler) => restful_package.ServiceErrorHandler⁔(ref c, handler);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void DoNotRecover(this ref Container c, bool doNot) => restful_package.DoNotRecover⁔(ref c, doNot);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void Router(this ref Container c, RouteSelector aRouter) => restful_package.Router⁔(ref c, aRouter);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void EnableContentEncoding(this ref Container c, bool enabled) => restful_package.EnableContentEncoding⁔(ref c, enabled);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Container> Add(this ж<Container> Ꮡc, ж<WebService> Ꮡservice) => restful_package.Add⁔(Ꮡc, Ꮡservice);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool addHandler(this ж<Container> Ꮡc, ж<WebService> Ꮡservice, ж<http.ServeMux> ᏑserveMux) => restful_package.addHandler⁔(Ꮡc, Ꮡservice, ᏑserveMux);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error Remove(this ж<Container> Ꮡc, ж<WebService> Ꮡws) => restful_package.Remove⁔(Ꮡc, Ꮡws);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void Dispatch(this ж<Container> Ꮡc, http.ResponseWriter httpWriter, ж<http.Request> ᏑhttpRequest) => restful_package.Dispatch⁔(Ꮡc, httpWriter, ᏑhttpRequest);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void dispatch(this ж<Container> Ꮡc, http.ResponseWriter httpWriter, ж<http.Request> ᏑhttpRequest) => restful_package.dispatch⁔(Ꮡc, httpWriter, ᏑhttpRequest);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void ServeHTTP(this ж<Container> Ꮡc, http.ResponseWriter httpWriter, ж<http.Request> ᏑhttpRequest) => restful_package.ServeHTTP⁔(Ꮡc, httpWriter, ᏑhttpRequest);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Handle(this ж<Container> Ꮡc, @string pattern, http.Handler handler) => restful_package.Handle⁔(Ꮡc, pattern, handler);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void HandleWithFilter(this ж<Container> Ꮡc, @string pattern, http.Handler handler) => restful_package.HandleWithFilter⁔(Ꮡc, pattern, handler);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void Filter(this ref Container c, FilterFunction filter) => restful_package.Filter⁔(ref c, filter);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static slice<ж<WebService>> RegisteredWebServices(this ж<Container> Ꮡc) => restful_package.RegisteredWebServices⁔(Ꮡc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<@string> computeAllowedMethods(this ж<Container> Ꮡc, ж<Request> Ꮡreq) => restful_package.computeAllowedMethods⁔(Ꮡc, Ꮡreq);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void OPTIONSFilter(this ж<Container> Ꮡc, ж<Request> Ꮡreq, ж<Response> Ꮡresp, ж<FilterChain> Ꮡchain) => restful_package.OPTIONSFilter⁔(Ꮡc, Ꮡreq, Ꮡresp, Ꮡchain);
}
partial class restfulᴛCrossOriginResourceSharing {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Filter(this CrossOriginResourceSharing cʗp, ж<Request> Ꮡreq, ж<Response> Ꮡresp, ж<FilterChain> Ꮡchain) => restful_package.Filter⁔(cʗp, Ꮡreq, Ꮡresp, Ꮡchain);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void doActualRequest(this CrossOriginResourceSharing c, ж<Request> Ꮡreq, ж<Response> Ꮡresp) => restful_package.doActualRequest⁔(c, Ꮡreq, Ꮡresp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void doPreflightRequest(this ж<CrossOriginResourceSharing> Ꮡc, ж<Request> Ꮡreq, ж<Response> Ꮡresp) => restful_package.doPreflightRequest⁔(Ꮡc, Ꮡreq, Ꮡresp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void setOptionsHeaders(this CrossOriginResourceSharing c, ж<Request> Ꮡreq, ж<Response> Ꮡresp) => restful_package.setOptionsHeaders⁔(c, Ꮡreq, Ꮡresp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool isOriginAllowed(this CrossOriginResourceSharing c, @string origin) => restful_package.isOriginAllowed⁔(c, origin);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void setAllowOriginHeader(this CrossOriginResourceSharing c, ж<Request> Ꮡreq, ж<Response> Ꮡresp) => restful_package.setAllowOriginHeader⁔(c, Ꮡreq, Ꮡresp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void checkAndSetExposeHeaders(this CrossOriginResourceSharing c, ж<Response> Ꮡresp) => restful_package.checkAndSetExposeHeaders⁔(c, Ꮡresp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void checkAndSetAllowCredentials(this CrossOriginResourceSharing c, ж<Response> Ꮡresp) => restful_package.checkAndSetAllowCredentials⁔(c, Ꮡresp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool isValidAccessControlRequestMethod(this CrossOriginResourceSharing c, @string method, slice<@string> allowedMethods) => restful_package.isValidAccessControlRequestMethod⁔(c, method, allowedMethods);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool isValidAccessControlRequestHeader(this CrossOriginResourceSharing c, @string header) => restful_package.isValidAccessControlRequestHeader⁔(c, header);
}
partial class restfulᴛCurlyRouter {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<WebService> selectedService, ж<Route> selected, error err) SelectRoute(this CurlyRouter c, slice<ж<WebService>> webServices, ж<http.Request> ᏑhttpRequest) => restful_package.SelectRoute⁔(c, webServices, ᏑhttpRequest);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static sortableCurlyRoutes selectRoutes(this CurlyRouter c, ж<WebService> Ꮡws, slice<@string> requestTokens) => restful_package.selectRoutes⁔(c, Ꮡws, requestTokens);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (bool matches, nint paramCount, nint staticCount) matchesRouteByPathTokens(this CurlyRouter c, slice<@string> routeTokens, slice<@string> requestTokens, bool routeHasCustomVerb) => restful_package.matchesRouteByPathTokens⁔(c, routeTokens, requestTokens, routeHasCustomVerb);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (bool matchesToken, bool matchesRemainder) regularMatchesPathToken(this CurlyRouter c, @string routeToken, nint colon, @string requestToken) => restful_package.regularMatchesPathToken⁔(c, routeToken, colon, requestToken);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (ж<Route>, error) detectRoute(this CurlyRouter c, sortableCurlyRoutes candidateRoutes, ж<http.Request> ᏑhttpRequest) => restful_package.detectRoute⁔(c, candidateRoutes, ᏑhttpRequest);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<WebService> detectWebService(this CurlyRouter c, slice<@string> requestTokens, slice<ж<WebService>> webServices) => restful_package.detectWebService⁔(c, requestTokens, webServices);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (bool, nint) computeWebserviceScore(this CurlyRouter c, slice<@string> requestTokens, slice<@string> routeTokens) => restful_package.computeWebserviceScore⁔(c, requestTokens, routeTokens);
}
partial class restfulᴛExtensionProperties {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void AddExtension(this ref ExtensionProperties ep, @string key, any value) => restful_package.AddExtension⁔(ref ep, key, value);
}
partial class restfulᴛFilterChain {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void ProcessFilter(this ж<FilterChain> Ꮡf, ж<Request> Ꮡrequest, ж<Response> Ꮡresponse) => restful_package.ProcessFilter⁔(Ꮡf, Ꮡrequest, Ꮡresponse);
}
partial class restfulᴛParameter {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ParameterData Data(this ref Parameter p) => restful_package.Data⁔(ref p);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static nint Kind(this ref Parameter p) => restful_package.Kind⁔(ref p);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<Parameter> bePath(this ж<Parameter> Ꮡp) => restful_package.bePath⁔(Ꮡp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<Parameter> beQuery(this ж<Parameter> Ꮡp) => restful_package.beQuery⁔(Ꮡp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<Parameter> beBody(this ж<Parameter> Ꮡp) => restful_package.beBody⁔(Ꮡp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<Parameter> beHeader(this ж<Parameter> Ꮡp) => restful_package.beHeader⁔(Ꮡp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<Parameter> beForm(this ж<Parameter> Ꮡp) => restful_package.beForm⁔(Ꮡp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<Parameter> beMultiPartForm(this ж<Parameter> Ꮡp) => restful_package.beMultiPartForm⁔(Ꮡp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> Required(this ж<Parameter> Ꮡp, bool @required) => restful_package.Required⁔(Ꮡp, @required);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> AllowMultiple(this ж<Parameter> Ꮡp, bool multiple) => restful_package.AllowMultiple⁔(Ꮡp, multiple);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> AddExtension(this ж<Parameter> Ꮡp, @string key, any value) => restful_package.AddExtension⁔(Ꮡp, key, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> AllowEmptyValue(this ж<Parameter> Ꮡp, bool multiple) => restful_package.AllowEmptyValue⁔(Ꮡp, multiple);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> AllowableValues(this ж<Parameter> Ꮡp, map<@string, @string> values) => restful_package.AllowableValues⁔(Ꮡp, values);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> PossibleValues(this ж<Parameter> Ꮡp, slice<@string> values) => restful_package.PossibleValues⁔(Ꮡp, values);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> DataType(this ж<Parameter> Ꮡp, @string typeName) => restful_package.DataType⁔(Ꮡp, typeName);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> DataFormat(this ж<Parameter> Ꮡp, @string formatName) => restful_package.DataFormat⁔(Ꮡp, formatName);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> DefaultValue(this ж<Parameter> Ꮡp, @string stringRepresentation) => restful_package.DefaultValue⁔(Ꮡp, stringRepresentation);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> Description(this ж<Parameter> Ꮡp, @string doc) => restful_package.Description⁔(Ꮡp, doc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> CollectionFormat(this ж<Parameter> Ꮡp, CollectionFormat format) => restful_package.CollectionFormat⁔(Ꮡp, format);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> Pattern(this ж<Parameter> Ꮡp, @string pattern) => restful_package.Pattern⁔(Ꮡp, pattern);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> Minimum(this ж<Parameter> Ꮡp, float64 minimumʗp) => restful_package.Minimum⁔(Ꮡp, minimumʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> Maximum(this ж<Parameter> Ꮡp, float64 maximumʗp) => restful_package.Maximum⁔(Ꮡp, maximumʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> MinLength(this ж<Parameter> Ꮡp, int64 minLengthʗp) => restful_package.MinLength⁔(Ꮡp, minLengthʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> MaxLength(this ж<Parameter> Ꮡp, int64 maxLengthʗp) => restful_package.MaxLength⁔(Ꮡp, maxLengthʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> MinItems(this ж<Parameter> Ꮡp, int64 minItemsʗp) => restful_package.MinItems⁔(Ꮡp, minItemsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> MaxItems(this ж<Parameter> Ꮡp, int64 maxItemsʗp) => restful_package.MaxItems⁔(Ꮡp, maxItemsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> UniqueItems(this ж<Parameter> Ꮡp, bool uniqueItems) => restful_package.UniqueItems⁔(Ꮡp, uniqueItems);
}
partial class restfulᴛRequest {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string PathParameter(this ref Request r, @string name) => restful_package.PathParameter⁔(ref r, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static map<@string, @string> PathParameters(this ref Request r) => restful_package.PathParameters⁔(ref r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string QueryParameter(this ref Request r, @string name) => restful_package.QueryParameter⁔(ref r, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static slice<@string> QueryParameters(this ref Request r, @string name) => restful_package.QueryParameters⁔(ref r, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (@string, error) BodyParameter(this ref Request r, @string name) => restful_package.BodyParameter⁔(ref r, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string HeaderParameter(this ref Request r, @string name) => restful_package.HeaderParameter⁔(ref r, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error /*err*/ ReadEntity(this ж<Request> Ꮡr, any entityPointer) => restful_package.ReadEntity⁔(Ꮡr, entityPointer);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void SetAttribute(this ref Request r, @string name, any value) => restful_package.SetAttribute⁔(ref r, name, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static any Attribute(this Request r, @string name) => restful_package.Attribute⁔(r, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string SelectedRoutePath(this Request r) => restful_package.SelectedRoutePath⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static RouteReader SelectedRoute(this Request r) => restful_package.SelectedRoute⁔(r);
}
partial class restfulᴛResponse {
    [global::go.GoPromoted(Depth = 1)] [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static http.Header Header(this Response recvᴛ) => restful_package.Header⁔(recvᴛ);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static Response InternalServerError(this Response r) => restful_package.InternalServerError⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (net.Conn, ж<bufio.ReadWriter>, error) Hijack(this ref Response r) => restful_package.Hijack⁔(ref r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void PrettyPrint(this ref Response r, bool bePretty) => restful_package.PrettyPrint⁔(ref r, bePretty);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static Response AddHeader(this Response r, @string header, @string value) => restful_package.AddHeader⁔(r, header, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void SetRequestAccepts(this ref Response r, @string mime) => restful_package.SetRequestAccepts⁔(ref r, mime);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (EntityReaderWriter, bool) EntityWriter(this ref Response r) => restful_package.EntityWriter⁔(ref r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error WriteEntity(this ж<Response> Ꮡr, any value) => restful_package.WriteEntity⁔(Ꮡr, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error WriteHeaderAndEntity(this ж<Response> Ꮡr, nint status, any value) => restful_package.WriteHeaderAndEntity⁔(Ꮡr, status, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error WriteAsXml(this ж<Response> Ꮡr, any value) => restful_package.WriteAsXml⁔(Ꮡr, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error WriteHeaderAndXml(this ж<Response> Ꮡr, nint status, any value) => restful_package.WriteHeaderAndXml⁔(Ꮡr, status, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error WriteAsJson(this ж<Response> Ꮡr, any value) => restful_package.WriteAsJson⁔(Ꮡr, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error WriteJson(this ж<Response> Ꮡr, any value, @string contentType) => restful_package.WriteJson⁔(Ꮡr, value, contentType);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error WriteHeaderAndJson(this ж<Response> Ꮡr, nint status, any value, @string contentType) => restful_package.WriteHeaderAndJson⁔(Ꮡr, status, value, contentType);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error /*writeErr*/ WriteError(this ref Response r, nint httpStatus, error err) => restful_package.WriteError⁔(ref r, httpStatus, err);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error WriteServiceError(this ж<Response> Ꮡr, nint httpStatus, ServiceError err) => restful_package.WriteServiceError⁔(Ꮡr, httpStatus, err);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error WriteErrorString(this ref Response r, nint httpStatus, @string errorReason) => restful_package.WriteErrorString⁔(ref r, httpStatus, errorReason);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Flush(this ж<Response> Ꮡr) => restful_package.Flush⁔(Ꮡr);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void WriteHeader(this ref Response r, nint httpStatus) => restful_package.WriteHeader⁔(ref r, httpStatus);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static nint StatusCode(this Response r) => restful_package.StatusCode⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (nint, error) Write(this ref Response r, slice<byte> bytes) => restful_package.Write⁔(ref r, bytes);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static nint ContentLength(this Response r) => restful_package.ContentLength⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static /*<-*/channel<bool> CloseNotify(this Response r) => restful_package.CloseNotify⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error Error(this Response r) => restful_package.Error⁔(r);
}
partial class restfulᴛRoute {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void postBuild(this ref Route r) => restful_package.postBuild⁔(ref r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (ж<Request>, ж<Response>) wrapRequestResponse(this ж<Route> Ꮡr, http.ResponseWriter httpWriter, ж<http.Request> ᏑhttpRequest, map<@string, @string> pathParams) => restful_package.wrapRequestResponse⁔(Ꮡr, httpWriter, ᏑhttpRequest, pathParams);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool matchesAccept(this Route r, @string mimeTypesWithQuality) => restful_package.matchesAccept⁔(r, mimeTypesWithQuality);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool matchesContentType(this Route r, @string mimeTypes) => restful_package.matchesContentType⁔(r, mimeTypes);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this ref Route r) => restful_package.String⁔(ref r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void EnableContentEncoding(this ref Route r, bool enabledʗp) => restful_package.EnableContentEncoding⁔(ref r, enabledʗp);
}
partial class restfulᴛRouteBuilder {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Do(this ж<RouteBuilder> Ꮡb, params variadic<Action<ж<RouteBuilder>>> oneArgBlocksʗp) => restful_package.Do⁔(Ꮡb, oneArgBlocksʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> To(this ж<RouteBuilder> Ꮡb, RouteFunction function) => restful_package.To⁔(Ꮡb, function);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Method(this ж<RouteBuilder> Ꮡb, @string method) => restful_package.Method⁔(Ꮡb, method);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Produces(this ж<RouteBuilder> Ꮡb, params ꓸꓸꓸstring mimeTypesʗp) => restful_package.Produces⁔(Ꮡb, mimeTypesʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Consumes(this ж<RouteBuilder> Ꮡb, params ꓸꓸꓸstring mimeTypesʗp) => restful_package.Consumes⁔(Ꮡb, mimeTypesʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Path(this ж<RouteBuilder> Ꮡb, @string subPath) => restful_package.Path⁔(Ꮡb, subPath);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Doc(this ж<RouteBuilder> Ꮡb, @string documentation) => restful_package.Doc⁔(Ꮡb, documentation);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Notes(this ж<RouteBuilder> Ꮡb, @string notes) => restful_package.Notes⁔(Ꮡb, notes);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<RouteBuilder> Reads(this ж<RouteBuilder> Ꮡb, any sample, params ꓸꓸꓸstring optionalDescriptionʗp) => restful_package.Reads⁔(Ꮡb, sample, optionalDescriptionʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> /*p*/ ParameterNamed(this RouteBuilder b, @string name) => restful_package.ParameterNamed⁔(b, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Writes(this ж<RouteBuilder> Ꮡb, params ꓸꓸꓸany samplesʗp) => restful_package.Writes⁔(Ꮡb, samplesʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Param(this ж<RouteBuilder> Ꮡb, ж<Parameter> Ꮡparameter) => restful_package.Param⁔(Ꮡb, Ꮡparameter);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Operation(this ж<RouteBuilder> Ꮡb, @string name) => restful_package.Operation⁔(Ꮡb, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> ReturnsError(this ж<RouteBuilder> Ꮡb, nint code, @string message, any model) => restful_package.ReturnsError⁔(Ꮡb, code, message, model);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Returns(this ж<RouteBuilder> Ꮡb, nint code, @string message, any model) => restful_package.Returns⁔(Ꮡb, code, message, model);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> ReturnsWithHeaders(this ж<RouteBuilder> Ꮡb, nint code, @string message, any model, map<@string, Header> headers) => restful_package.ReturnsWithHeaders⁔(Ꮡb, code, message, model, headers);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> DefaultReturns(this ж<RouteBuilder> Ꮡb, @string message, any model) => restful_package.DefaultReturns⁔(Ꮡb, message, model);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Metadata(this ж<RouteBuilder> Ꮡb, @string key, any value) => restful_package.Metadata⁔(Ꮡb, key, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> AddExtension(this ж<RouteBuilder> Ꮡb, @string key, any value) => restful_package.AddExtension⁔(Ꮡb, key, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Deprecate(this ж<RouteBuilder> Ꮡb) => restful_package.Deprecate⁔(Ꮡb);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> AllowedMethodsWithoutContentType(this ж<RouteBuilder> Ꮡb, slice<@string> methods) => restful_package.AllowedMethodsWithoutContentType⁔(Ꮡb, methods);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<RouteBuilder> servicePath(this ж<RouteBuilder> Ꮡb, @string path) => restful_package.servicePath⁔(Ꮡb, path);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Filter(this ж<RouteBuilder> Ꮡb, FilterFunction filter) => restful_package.Filter⁔(Ꮡb, filter);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> If(this ж<RouteBuilder> Ꮡb, RouteSelectionConditionFunction condition) => restful_package.If⁔(Ꮡb, condition);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> ContentEncodingEnabled(this ж<RouteBuilder> Ꮡb, bool enabledʗp) => restful_package.ContentEncodingEnabled⁔(Ꮡb, enabledʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void copyDefaults(this ref RouteBuilder b, slice<@string> rootProduces, slice<@string> rootConsumes) => restful_package.copyDefaults⁔(ref b, rootProduces, rootConsumes);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<RouteBuilder> typeNameHandler(this ж<RouteBuilder> Ꮡb, TypeNameHandleFunction handler) => restful_package.typeNameHandler⁔(Ꮡb, handler);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static Route Build(this ref RouteBuilder b) => restful_package.Build⁔(ref b);
}
partial class restfulᴛRouterJSR311 {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (ж<WebService> selectedService, ж<Route> selectedRoute, error err) SelectRoute(this RouterJSR311 r, slice<ж<WebService>> webServices, ж<http.Request> ᏑhttpRequest) => restful_package.SelectRoute⁔(r, webServices, ᏑhttpRequest);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static map<@string, @string> ExtractParameters(this RouterJSR311 r, ж<Route> Ꮡroute, ж<WebService> ᏑwebService, @string urlPath) => restful_package.ExtractParameters⁔(r, Ꮡroute, ᏑwebService, urlPath);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static map<@string, @string> extractParams(this RouterJSR311 _, ж<pathExpression> ᏑpathExpr, slice<@string> matches) => restful_package.extractParams⁔(_, ᏑpathExpr, matches);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (ж<Route>, error) detectRoute(this RouterJSR311 r, slice<Route> routes, ж<http.Request> ᏑhttpRequest) => restful_package.detectRoute⁔(r, routes, ᏑhttpRequest);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<Route> bestMatchByMedia(this RouterJSR311 r, slice<Route> routes, @string contentType, @string accept) => restful_package.bestMatchByMedia⁔(r, routes, contentType, accept);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<Route> selectRoutes(this RouterJSR311 r, ж<WebService> Ꮡdispatcher, @string pathRemainder) => restful_package.selectRoutes⁔(r, Ꮡdispatcher, pathRemainder);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (ж<WebService>, @string, error) detectDispatcher(this RouterJSR311 r, @string requestPath, slice<ж<WebService>> dispatchers) => restful_package.detectDispatcher⁔(r, requestPath, dispatchers);
}
partial class restfulᴛServiceError {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string Error(this ServiceError s) => restful_package.Error⁔(s);
}
partial class restfulᴛSyncPoolCompessors {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<gzip.Writer> AcquireGzipWriter(this ref SyncPoolCompessors s) => restful_package.AcquireGzipWriter⁔(ref s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void ReleaseGzipWriter(this ref SyncPoolCompessors s, ж<gzip.Writer> Ꮡw) => restful_package.ReleaseGzipWriter⁔(ref s, Ꮡw);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<gzip.Reader> AcquireGzipReader(this ref SyncPoolCompessors s) => restful_package.AcquireGzipReader⁔(ref s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void ReleaseGzipReader(this ref SyncPoolCompessors s, ж<gzip.Reader> Ꮡr) => restful_package.ReleaseGzipReader⁔(ref s, Ꮡr);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<zlib.Writer> AcquireZlibWriter(this ref SyncPoolCompessors s) => restful_package.AcquireZlibWriter⁔(ref s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void ReleaseZlibWriter(this ref SyncPoolCompessors s, ж<zlib.Writer> Ꮡw) => restful_package.ReleaseZlibWriter⁔(ref s, Ꮡw);
}
partial class restfulᴛWebService {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void SetDynamicRoutes(this ref WebService w, bool enable) => restful_package.SetDynamicRoutes⁔(ref w, enable);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> TypeNameHandler(this ж<WebService> Ꮡw, TypeNameHandleFunction handler) => restful_package.TypeNameHandler⁔(Ꮡw, handler);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void compilePathExpression(this ref WebService w) => restful_package.compilePathExpression⁔(ref w);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> ApiVersion(this ж<WebService> Ꮡw, @string apiVersion) => restful_package.ApiVersion⁔(Ꮡw, apiVersion);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string Version(this ref WebService w) => restful_package.Version⁔(ref w);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> Path(this ж<WebService> Ꮡw, @string root) => restful_package.Path⁔(Ꮡw, root);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> Param(this ж<WebService> Ꮡw, ж<Parameter> Ꮡparameter) => restful_package.Param⁔(Ꮡw, Ꮡparameter);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> PathParameter(this ref WebService w, @string name, @string description) => restful_package.PathParameter⁔(ref w, name, description);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> QueryParameter(this ref WebService w, @string name, @string description) => restful_package.QueryParameter⁔(ref w, name, description);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> BodyParameter(this ref WebService w, @string name, @string description) => restful_package.BodyParameter⁔(ref w, name, description);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> HeaderParameter(this ref WebService w, @string name, @string description) => restful_package.HeaderParameter⁔(ref w, name, description);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> FormParameter(this ref WebService w, @string name, @string description) => restful_package.FormParameter⁔(ref w, name, description);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Parameter> MultiPartFormParameter(this ref WebService w, @string name, @string description) => restful_package.MultiPartFormParameter⁔(ref w, name, description);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> Route(this ж<WebService> Ꮡw, ж<RouteBuilder> Ꮡbuilder) => restful_package.Route⁔(Ꮡw, Ꮡbuilder);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error RemoveRoute(this ж<WebService> Ꮡw, @string path, @string method) => restful_package.RemoveRoute⁔(Ꮡw, path, method);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> Method(this ref WebService w, @string httpMethod) => restful_package.Method⁔(ref w, httpMethod);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> Produces(this ж<WebService> Ꮡw, params ꓸꓸꓸstring contentTypesʗp) => restful_package.Produces⁔(Ꮡw, contentTypesʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> Consumes(this ж<WebService> Ꮡw, params ꓸꓸꓸstring acceptsʗp) => restful_package.Consumes⁔(Ꮡw, acceptsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static slice<Route> Routes(this ж<WebService> Ꮡw) => restful_package.Routes⁔(Ꮡw);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string RootPath(this ref WebService w) => restful_package.RootPath⁔(ref w);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static slice<ж<Parameter>> PathParameters(this ref WebService w) => restful_package.PathParameters⁔(ref w);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> Filter(this ж<WebService> Ꮡw, FilterFunction filter) => restful_package.Filter⁔(Ꮡw, filter);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<WebService> Doc(this ж<WebService> Ꮡw, @string plainText) => restful_package.Doc⁔(Ꮡw, plainText);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string Documentation(this ref WebService w) => restful_package.Documentation⁔(ref w);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> HEAD(this ref WebService w, @string subPath) => restful_package.HEAD⁔(ref w, subPath);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> GET(this ref WebService w, @string subPath) => restful_package.GET⁔(ref w, subPath);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> POST(this ref WebService w, @string subPath) => restful_package.POST⁔(ref w, subPath);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> PUT(this ref WebService w, @string subPath) => restful_package.PUT⁔(ref w, subPath);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> PATCH(this ref WebService w, @string subPath) => restful_package.PATCH⁔(ref w, subPath);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> DELETE(this ref WebService w, @string subPath) => restful_package.DELETE⁔(ref w, subPath);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<RouteBuilder> OPTIONS(this ref WebService w, @string subPath) => restful_package.OPTIONS⁔(ref w, subPath);
}
partial class restfulᴛdefaultPathProcessor {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static map<@string, @string> ExtractParameters(this defaultPathProcessor d, ж<Route> Ꮡr, ж<WebService> _, @string urlPath) => restful_package.ExtractParameters⁔(d, Ꮡr, _, urlPath);
}
partial class restfulᴛentityJSONAccess {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Read(this entityJSONAccess e, ж<Request> Ꮡreq, any v) => restful_package.Read⁔(e, Ꮡreq, v);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Write(this entityJSONAccess e, ж<Response> Ꮡresp, nint status, any v) => restful_package.Write⁔(e, Ꮡresp, status, v);
}
partial class restfulᴛentityReaderWriters {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (EntityReaderWriter, bool) accessorAt(this ж<entityReaderWriters> Ꮡr, @string mime) => restful_package.accessorAt⁔(Ꮡr, mime);
}
partial class restfulᴛentityXMLAccess {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static error Read(this entityXMLAccess e, ж<Request> Ꮡreq, any v) => restful_package.Read⁔(e, Ꮡreq, v);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static error Write(this entityXMLAccess e, ж<Response> Ꮡresp, nint status, any v) => restful_package.Write⁔(e, Ꮡresp, status, v);
}
partial class restfulᴛrouteAccessor {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static @string Method(this routeAccessor r) => restful_package.Method⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<@string> Consumes(this routeAccessor r) => restful_package.Consumes⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static @string Path(this routeAccessor r) => restful_package.Path⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static @string Doc(this routeAccessor r) => restful_package.Doc⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static @string Notes(this routeAccessor r) => restful_package.Notes⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static @string Operation(this routeAccessor r) => restful_package.Operation⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<ж<Parameter>> ParameterDocs(this routeAccessor r) => restful_package.ParameterDocs⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static map<@string, any> Metadata(this routeAccessor r) => restful_package.Metadata⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool Deprecated(this routeAccessor r) => restful_package.Deprecated⁔(r);
}
partial class restfulᴛrouteCandidate {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static @string expressionToMatch(this routeCandidate r) => restful_package.expressionToMatch⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static @string String(this routeCandidate r) => restful_package.String⁔(r);
}
partial class restfulᴛsortableCurlyRoutes {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void add(this ref sortableCurlyRoutes s, curlyRoute route) => restful_package.add⁔(ref s, route);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<Route> /*routes*/ routes(this sortableCurlyRoutes s) => restful_package.routes⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static nint Len(this sortableCurlyRoutes s) => restful_package.Len⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void Swap(this sortableCurlyRoutes s, nint i, nint j) => restful_package.Swap⁔(s, i, j);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool Less(this sortableCurlyRoutes s, nint i, nint j) => restful_package.Less⁔(s, i, j);
}
partial class restfulᴛsortableDispatcherCandidates {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static nint Len(this ref sortableDispatcherCandidates dc) => restful_package.Len⁔(ref dc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void Swap(this ref sortableDispatcherCandidates dc, nint i, nint j) => restful_package.Swap⁔(ref dc, i, j);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool Less(this ref sortableDispatcherCandidates dc, nint i, nint j) => restful_package.Less⁔(ref dc, i, j);
}
partial class restfulᴛsortableRouteCandidates {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static nint Len(this ref sortableRouteCandidates rcs) => restful_package.Len⁔(ref rcs);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void Swap(this ref sortableRouteCandidates rcs, nint i, nint j) => restful_package.Swap⁔(ref rcs, i, j);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool Less(this ref sortableRouteCandidates rcs, nint i, nint j) => restful_package.Less⁔(ref rcs, i, j);
}
// </MethodForwarders>
