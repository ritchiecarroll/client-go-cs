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

partial struct RequestBody {
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.Refable Refable;
    /*embed*/ public RequestBodyProps RequestBodyProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<RequestBody> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡr.OrTypedNil());
    }
    var (b1, err) = json.Marshal(r.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(r.RequestBodyProps);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(r.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}

internal partial struct MarshalJSONTo_xᴛ8 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public requestBodyPropsOmitZero RequestBodyProps; /*`json:",inline"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref RequestBody r, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ8 x = default;
    x.Ref = r.Refable.Ref.ΔRef.String();
    x.Extensions = Δinternal.SanitizeExtensions(r.Extensions);
    x.RequestBodyProps = (requestBodyPropsOmitZero)r.RequestBodyProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<RequestBody> Ꮡr, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡr.OrTypedNil());
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑRequestBodyProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return default;
}

partial struct RequestBodyProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public map<@string, ж<MediaType>> Content; /*`json:"content,omitempty"`*/
    public bool Required; /*`json:"required,omitempty"`*/
}

partial struct requestBodyPropsOmitZero {
    public @string Description; /*`json:"description,omitempty"`*/
    public map<@string, ж<MediaType>> Content; /*`json:"content,omitempty"`*/
    public bool Required; /*`json:"required,omitzero"`*/
}

internal partial struct UnmarshalJSONFrom_xᴛ8 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public RequestBodyProps RequestBodyProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<RequestBody> Ꮡr, ж<jsontext.Decoder> dec) {
    ref var r = ref Ꮡr.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ8(), out var Ꮡx);
    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Δinternal.JSONRefFromMap(Ꮡr.of(RequestBody.ᏑRef).ᏑΔRef, x.Extensions); if (err != nil) {
            return err;
        }
    }
    r.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    r.RequestBodyProps = x.RequestBodyProps;
    return default;
}

} // end spec3_package
