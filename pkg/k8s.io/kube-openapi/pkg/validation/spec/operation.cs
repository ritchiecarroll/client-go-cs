// Copyright 2015 go-swagger maintainers
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//    http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.k8s.io.kube_openapi.pkg.validation;

using json = encoding.json_package;
using swag = github.com.go_openapi.swag_package;
using @internal = global::go.k8s.io.kube_openapi.pkg.internal_package;
using jsonv2 = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package;
using jsontext = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;
using encoding;
using github.com.go_openapi;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json;
using jsonopts = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package;

partial class spec_package {

partial struct OperationProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public slice<@string> Consumes; /*`json:"consumes,omitempty"`*/
    public slice<@string> Produces; /*`json:"produces,omitempty"`*/
    public slice<@string> Schemes; /*`json:"schemes,omitempty"`*/
    public slice<@string> Tags; /*`json:"tags,omitempty"`*/
    public @string Summary; /*`json:"summary,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitempty"`*/
    public @string ID; /*`json:"operationId,omitempty"`*/
    public bool Deprecated; /*`json:"deprecated,omitempty"`*/
    public slice<map<@string, slice<@string>>> Security; /*`json:"security,omitempty"`*/
    public slice<Parameter> Parameters; /*`json:"parameters,omitempty"`*/
    public ж<Responses> Responses; /*`json:"responses,omitempty"`*/
}

partial struct operationPropsOmitZero {
    public @string Description; /*`json:"description,omitempty"`*/
    public slice<@string> Consumes; /*`json:"consumes,omitempty"`*/
    public slice<@string> Produces; /*`json:"produces,omitempty"`*/
    public slice<@string> Schemes; /*`json:"schemes,omitempty"`*/
    public slice<@string> Tags; /*`json:"tags,omitempty"`*/
    public @string Summary; /*`json:"summary,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitzero"`*/
    public @string ID; /*`json:"operationId,omitempty"`*/
    public bool Deprecated; /*`json:"deprecated,omitempty,omitzero"`*/
    public slice<map<@string, slice<@string>>> Security; /*`json:"security,omitempty"`*/
    public slice<Parameter> Parameters; /*`json:"parameters,omitempty"`*/
    public ж<Responses> Responses; /*`json:"responses,omitzero"`*/
}

internal partial struct MarshalJSON_Alias /*OperationProps*/;

internal partial struct MarshalJSON_type /*dyn*/ {
    public slice<map<@string, slice<@string>>> Security; /*`json:"security,omitempty"`*/
    /*embed*/ public ж<MarshalJSON_Alias> Alias;
}

internal partial struct MarshalJSON_typeᴛ1 /*dyn*/ {
    public slice<map<@string, slice<@string>>> Security; /*`json:"security"`*/
    /*embed*/ public ж<MarshalJSON_Alias> Alias;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ OperationProps opʗp) {
    ref var op = ref heap(opʗp, out var Ꮡop);

    if (op.Security == nil) {
        return json.Marshal(Ꮡ(new MarshalJSON_type(
            Security: op.Security,
            Alias: Ꮡop.Reinterpret<OperationProps, MarshalJSON_Alias>()
        )));
    }
    return json.Marshal(Ꮡ(new MarshalJSON_typeᴛ1(
        Security: op.Security,
        Alias: Ꮡop.Reinterpret<OperationProps, MarshalJSON_Alias>()
    )));
}

partial struct Operation {
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public OperationProps OperationProps;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Operation> Ꮡo, slice<byte> data) {
    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡo.OrTypedNil());
    }

    var err = json.Unmarshal(data, Ꮡo.ᏑOperationProps); if (err != nil) {
        return err;
    }
    return json.Unmarshal(data, Ꮡo.ᏑVendorExtensible);
}

internal partial struct UnmarshalJSONFrom_OperationPropsNoMethods /*OperationProps*/;

internal partial struct UnmarshalJSONFrom_xᴛ3 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public UnmarshalJSONFrom_OperationPropsNoMethods OperationPropsNoMethods;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref Operation o, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ3(), out var Ꮡx);
    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    o.Extensions = @internal.SanitizeExtensions(x.Extensions);
    o.OperationProps = (OperationProps)x.OperationPropsNoMethods;
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Operation o) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(o);
    }
    var (b1, err) = json.Marshal(o.OperationProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(o.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    var concated = swag.ConcatJSON(b1, b2);
    return (concated, default);
}

internal partial struct MarshalJSONTo_xᴛ3 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    public operationPropsOmitZero OperationProps; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ Operation o, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ3 x = default;
    x.Extensions = @internal.SanitizeExtensions(o.Extensions);
    x.OperationProps = (operationPropsOmitZero)o.OperationProps;
    return jsonv2.MarshalEncode(enc, x);
}

} // end spec_package
