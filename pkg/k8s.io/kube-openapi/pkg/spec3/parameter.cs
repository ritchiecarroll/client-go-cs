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
using jsonreference = github.com.go_openapi.jsonreference_package;

partial class spec3_package {

partial struct Parameter {
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.Refable Refable;
    /*embed*/ public ParameterProps ParameterProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Parameter> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡp.OrTypedNil());
    }
    var (b1, err) = json.Marshal(p.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(p.ParameterProps);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(p.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}

internal partial struct MarshalJSONTo_xᴛ6 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public parameterPropsOmitZero ParameterProps; /*`json:",inline"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref Parameter p, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ6 x = default;
    x.Ref = p.Refable.Ref.ΔRef.String();
    x.Extensions = Δinternal.SanitizeExtensions(p.Extensions);
    x.ParameterProps = (parameterPropsOmitZero)p.ParameterProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Parameter> Ꮡp, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡp.OrTypedNil());
    }

    {
        var err = json.Unmarshal(data, Ꮡp.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡp.ᏑParameterProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡp.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }

    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ6 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public ParameterProps ParameterProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Parameter> Ꮡp, ж<jsontext.Decoder> dec) {
    ref var p = ref Ꮡp.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ6(), out var Ꮡx);
    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Δinternal.JSONRefFromMap(Ꮡp.of(Parameter.ᏑRef).ᏑΔRef, x.Extensions); if (err != nil) {
            return err;
        }
    }
    p.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    p.ParameterProps = x.ParameterProps;
    return default;
}

partial struct ParameterProps {
    public @string Name; /*`json:"name,omitempty"`*/
    public @string In; /*`json:"in,omitempty"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public bool Required; /*`json:"required,omitempty"`*/
    public bool Deprecated; /*`json:"deprecated,omitempty"`*/
    public bool AllowEmptyValue; /*`json:"allowEmptyValue,omitempty"`*/
    public @string Style; /*`json:"style,omitempty"`*/
    public bool Explode; /*`json:"explode,omitempty"`*/
    public bool AllowReserved; /*`json:"allowReserved,omitempty"`*/
    public ж<spec.Schema> Schema; /*`json:"schema,omitempty"`*/
    public map<@string, ж<MediaType>> Content; /*`json:"content,omitempty"`*/
    public any Example; /*`json:"example,omitempty"`*/
    public map<@string, ж<Example>> Examples; /*`json:"examples,omitempty"`*/
}

partial struct parameterPropsOmitZero {
    public @string Name; /*`json:"name,omitempty"`*/
    public @string In; /*`json:"in,omitempty"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public bool Required; /*`json:"required,omitzero"`*/
    public bool Deprecated; /*`json:"deprecated,omitzero"`*/
    public bool AllowEmptyValue; /*`json:"allowEmptyValue,omitzero"`*/
    public @string Style; /*`json:"style,omitempty"`*/
    public bool Explode; /*`json:"explode,omitzero"`*/
    public bool AllowReserved; /*`json:"allowReserved,omitzero"`*/
    public ж<spec.Schema> Schema; /*`json:"schema,omitzero"`*/
    public map<@string, ж<MediaType>> Content; /*`json:"content,omitempty"`*/
    public any Example; /*`json:"example,omitempty"`*/
    public map<@string, ж<Example>> Examples; /*`json:"examples,omitempty"`*/
}

} // end spec3_package
