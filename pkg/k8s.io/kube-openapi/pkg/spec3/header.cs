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

partial struct Header {
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.Refable Refable;
    /*embed*/ public HeaderProps HeaderProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Header> Ꮡh) {
    ref var h = ref Ꮡh.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡh.OrTypedNil());
    }
    var (b1, err) = json.Marshal(h.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(h.HeaderProps);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(h.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}

internal partial struct MarshalJSONTo_xᴛ3 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public headerPropsOmitZero HeaderProps; /*`json:",inline"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref Header h, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ3 x = default;
    x.Ref = h.Refable.Ref.ΔRef.String();
    x.Extensions = Δinternal.SanitizeExtensions(h.Extensions);
    x.HeaderProps = (headerPropsOmitZero)h.HeaderProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Header> Ꮡh, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡh.OrTypedNil());
    }
    {
        var err = json.Unmarshal(data, Ꮡh.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡh.ᏑHeaderProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡh.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }

    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ3 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public HeaderProps HeaderProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Header> Ꮡh, ж<jsontext.Decoder> dec) {
    ref var h = ref Ꮡh.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ3(), out var Ꮡx);
    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Δinternal.JSONRefFromMap(Ꮡh.of(Header.ᏑRef).ᏑΔRef, x.Extensions); if (err != nil) {
            return err;
        }
    }
    h.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    h.HeaderProps = x.HeaderProps;
    return default;
}

partial struct HeaderProps {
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

partial struct headerPropsOmitZero {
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
