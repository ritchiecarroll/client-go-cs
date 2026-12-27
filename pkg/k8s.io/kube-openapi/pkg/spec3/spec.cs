/*
Copyright 2021 The Kubernetes Authors.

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

using json = encoding.json_package;
using Δinternal = global::go.k8s.io.kube_openapi.pkg.internal_package;
using jsonv2 = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package;
using jsontext = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using encoding;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json;
using global::go.k8s.io.kube_openapi.pkg.validation;
using jsonopts = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package;

partial class spec3_package {

partial struct OpenAPI {
    public @string Version; /*`json:"openapi"`*/
    public ж<spec.Info> Info; /*`json:"info"`*/
    public ж<Paths> Paths; /*`json:"paths,omitempty"`*/
    public slice<ж<Server>> Servers; /*`json:"servers,omitempty"`*/
    public ж<Components> Components; /*`json:"components,omitempty"`*/
    public slice<map<@string, slice<@string>>> SecurityRequirement; /*`json:"security,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitempty"`*/
}

internal partial struct UnmarshalJSON_OpenAPIWithNoFunctions /*OpenAPI*/;

internal static error UnmarshalJSON⁔(/*this*/ ж<OpenAPI> Ꮡo, slice<byte> data) {
    ref var p = ref heap<ж<UnmarshalJSON_OpenAPIWithNoFunctions>>(Ꮡo.Reinterpret<OpenAPI, UnmarshalJSON_OpenAPIWithNoFunctions>(), out var Ꮡp);
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡp);
    }
    return json.Unmarshal(data, Ꮡp);
}

internal partial struct MarshalJSON_OpenAPIWithNoFunctions /*OpenAPI*/;

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<OpenAPI> Ꮡo) {
    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡo.OrTypedNil());
    }
    ref var p = ref heap<ж<MarshalJSON_OpenAPIWithNoFunctions>>(Ꮡo.Reinterpret<OpenAPI, MarshalJSON_OpenAPIWithNoFunctions>(), out var Ꮡp);
    return json.Marshal(Ꮡp);
}

internal partial struct MarshalJSONTo_OpenAPIOmitZero /*dyn*/ {
    public @string Version; /*`json:"openapi"`*/
    public ж<spec.Info> Info; /*`json:"info"`*/
    public ж<Paths> Paths; /*`json:"paths,omitzero"`*/
    public slice<ж<Server>> Servers; /*`json:"servers,omitempty"`*/
    public ж<Components> Components; /*`json:"components,omitzero"`*/
    public slice<map<@string, slice<@string>>> SecurityRequirement; /*`json:"security,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitzero"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ж<OpenAPI> Ꮡo, ж<jsontext.Encoder> enc) {
    var x = Ꮡo.Reinterpret<OpenAPI, MarshalJSONTo_OpenAPIOmitZero>();
    return jsonv2.MarshalEncode(enc, x.OrTypedNil());
}

} // end spec3_package
