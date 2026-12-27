/*
Copyright 2016 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.kube_openapi.pkg;

using http = net.http_package;
using strings = strings_package;
using restful = github.com.emicklei.go_restful.v3.restful_package;
using spec3 = global::go.k8s.io.kube_openapi.pkg.spec3_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using github.com.emicklei.go_restful.v3;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.validation;
using net;

partial class common_package {

public static readonly @string ExtensionPrefix = "x-kubernetes-"u8;
public static readonly @string ExtensionV2Schema = "x-kubernetes-v2-schema";

partial struct OpenAPIDefinition {
    public spec.Schema Schema;
    public slice<@string> Dependencies;
}

public delegate spec.Ref ReferenceCallback(@string path);

public delegate map<@string, OpenAPIDefinition> GetOpenAPIDefinitions(ReferenceCallback _);

partial interface OpenAPIDefinitionGetter {
    OpenAPIDefinition OpenAPIDefinition();
}

partial interface OpenAPIV3DefinitionGetter {
    OpenAPIDefinition OpenAPIV3Definition();
}

partial interface PathHandler {
    void Handle(@string path, http.Handler handler);
}

partial interface PathHandlerByGroupVersion {
    void Handle(@string path, http.Handler handler);
    void HandlePrefix(@string path, http.Handler handler);
}

partial struct Config {
    public slice<@string> ProtocolList;
    public ж<spec.Info> Info;
    public ж<spec.Response> DefaultResponse;
    public map<@string, spec.Response> ResponseDefinitions;
    public map<nint, spec.Response> CommonResponses;
    public slice<@string> IgnorePrefixes;
    public GetOpenAPIDefinitions GetDefinitions;
    public map<@string, OpenAPIDefinition> Definitions;
    public Func<ж<restful.Route>, (@string, slice<@string>, error)> GetOperationIDAndTags;
    public Func<Route, (@string, slice<@string>, error)> GetOperationIDAndTagsFromRoute;
    public Func<@string, (@string, spec.Extensions)> GetDefinitionName;
    public Func<ж<spec.Swagger>, (ж<spec.Swagger>, error)> PostProcessSpec;
    public ж<spec.SecurityDefinitions> SecurityDefinitions;
    public slice<map<@string, slice<@string>>> DefaultSecurity;
}

partial struct OpenAPIV3Config {
    public ж<spec.Info> Info;
    public ж<spec3.Response> DefaultResponse;
    public map<@string, ж<spec3.Response>> ResponseDefinitions;
    public map<nint, ж<spec3.Response>> CommonResponses;
    public slice<@string> IgnorePrefixes;
    public GetOpenAPIDefinitions GetDefinitions;
    public map<@string, OpenAPIDefinition> Definitions;
    public Func<ж<restful.Route>, (@string, slice<@string>, error)> GetOperationIDAndTags;
    public Func<Route, (@string, slice<@string>, error)> GetOperationIDAndTagsFromRoute;
    public Func<@string, (@string, spec.Extensions)> GetDefinitionName;
    public Func<ж<spec3.OpenAPI>, (ж<spec3.OpenAPI>, error)> PostProcessSpec;
    public spec3.SecuritySchemes SecuritySchemes;
    public slice<map<@string, slice<@string>>> DefaultSecurity;
}

partial struct typeInfo {
    internal @string name;
    internal @string format;
    internal any zero;
}

[GoLazy] partial class lazyᴛschemaTypeFormatMap { internal static map<@string, typeInfo> schemaTypeFormatMap = new map<@string, typeInfo>{
    ["uint"] = new("integer", "int32", 0D),
    ["uint8"] = new("integer", "byte", 0D),
    ["uint16"] = new("integer", "int32", 0D),
    ["uint32"] = new("integer", "int64", 0D),
    ["uint64"] = new("integer", "int64", 0D),
    ["int"] = new("integer", "int32", 0D),
    ["int8"] = new("integer", "byte", 0D),
    ["int16"] = new("integer", "int32", 0D),
    ["int32"] = new("integer", "int32", 0D),
    ["int64"] = new("integer", "int64", 0D),
    ["byte"] = new("integer", "byte", (nint)0),
    ["float64"] = new("number", "double", 0D),
    ["float32"] = new("number", "float", 0D),
    ["bool"] = new("boolean", "", false),
    ["time.Time"] = new("string", "date-time", (@string)""u8),
    ["string"] = new("string", "", (@string)""u8),
    ["integer"] = new("integer", "", 0D),
    ["number"] = new("number", "", 0D),
    ["boolean"] = new("boolean", "", false),
    ["[]byte"] = new("string", "byte", (@string)""u8),
    ["interface{}"] = new("object", "", (any)(default))
}; }

public static (@string, @string) OpenAPITypeFormat(@string typeName) {
    var (mapped, ok) = schemaTypeFormatMap[typeName, ꟷ];
    if (!ok) {
        return ("", "");
    }
    return (mapped.name, mapped.format);
}

public static (any, bool) OpenAPIZeroValue(@string typeName) {
    var (mapped, ok) = schemaTypeFormatMap[typeName, ꟷ];
    if (!ok) {
        return (default, false);
    }
    return (mapped.zero, true);
}

public static @string EscapeJsonPointer(@string p) {
    p = strings.Replace(p, "~", "~0", -1);
    p = strings.Replace(p, "/", "~1", -1);
    return p;
}

public static OpenAPIDefinition EmbedOpenAPIDefinitionIntoV2Extension(OpenAPIDefinition main, OpenAPIDefinition embedded) {
    if (main.Schema.Extensions == nil) {
        main.Schema.Extensions = new map<@string, any>();
    }
    main.Schema.Extensions[ExtensionV2Schema] = embedded.Schema;
    return main;
}

public static slice<spec.Schema> /*oneOf*/ GenerateOpenAPIV3OneOfSchema(slice<@string> types) {
    slice<spec.Schema> oneOf = default;

    foreach (var (_, t) in range(types)) {
        oneOf = append(oneOf, new spec.Schema(SchemaProps: new spec.SchemaProps(Type: slice<@string>([t]))));
    }
    return oneOf;
}

} // end common_package
