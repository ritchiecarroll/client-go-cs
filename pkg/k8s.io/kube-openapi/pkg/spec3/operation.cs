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
using swag = github.com.go_openapi.swag_package;
using Δinternal = global::go.k8s.io.kube_openapi.pkg.internal_package;
using jsonv2 = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package;
using jsontext = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using encoding;
using github.com.go_openapi;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json;
using global::go.k8s.io.kube_openapi.pkg.validation;
using jsonopts = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package;

partial class spec3_package {

partial struct Operation {
    /*embed*/ public OperationProps OperationProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Operation> Ꮡo) {
    ref var o = ref Ꮡo.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡo.OrTypedNil());
    }
    var (b1, err) = json.Marshal(o.OperationProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(o.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ5 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    public operationPropsOmitZero OperationProps; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref Operation o, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ5 x = default;
    x.Extensions = Δinternal.SanitizeExtensions(o.Extensions);
    x.OperationProps = (operationPropsOmitZero)o.OperationProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Operation> Ꮡo, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡo.OrTypedNil());
    }
    var err = json.Unmarshal(data, Ꮡo.ᏑOperationProps); if (err != nil) {
        return err;
    }
    return json.Unmarshal(data, Ꮡo.ᏑVendorExtensible);
}

internal partial struct UnmarshalJSONFrom_xᴛ5 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public OperationProps OperationProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref Operation o, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ5(), out var Ꮡx);
    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    o.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    o.OperationProps = x.OperationProps;
    return default;
}

partial struct OperationProps {
    public slice<@string> Tags; /*`json:"tags,omitempty"`*/
    public @string Summary; /*`json:"summary,omitempty"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitempty"`*/
    public @string OperationId; /*`json:"operationId,omitempty"`*/
    public slice<ж<Parameter>> Parameters; /*`json:"parameters,omitempty"`*/
    public ж<RequestBody> RequestBody; /*`json:"requestBody,omitempty"`*/
    public ж<Responses> Responses; /*`json:"responses,omitempty"`*/
    public bool Deprecated; /*`json:"deprecated,omitempty"`*/
    public slice<map<@string, slice<@string>>> SecurityRequirement; /*`json:"security,omitempty"`*/
    public slice<ж<Server>> Servers; /*`json:"servers,omitempty"`*/
}

partial struct operationPropsOmitZero {
    public slice<@string> Tags; /*`json:"tags,omitempty"`*/
    public @string Summary; /*`json:"summary,omitempty"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitzero"`*/
    public @string OperationId; /*`json:"operationId,omitempty"`*/
    public slice<ж<Parameter>> Parameters; /*`json:"parameters,omitempty"`*/
    public ж<RequestBody> RequestBody; /*`json:"requestBody,omitzero"`*/
    public ж<Responses> Responses; /*`json:"responses,omitzero"`*/
    public bool Deprecated; /*`json:"deprecated,omitzero"`*/
    public slice<map<@string, slice<@string>>> SecurityRequirement; /*`json:"security,omitempty"`*/
    public slice<ж<Server>> Servers; /*`json:"servers,omitempty"`*/
}

} // end spec3_package
