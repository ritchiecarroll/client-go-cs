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

partial struct MediaType {
    /*embed*/ public MediaTypeProps MediaTypeProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<MediaType> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡm.OrTypedNil());
    }
    var (b1, err) = json.Marshal(m.MediaTypeProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(m.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ4 /*dyn*/ {
    public mediaTypePropsOmitZero MediaTypeProps; /*`json:",inline"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref MediaType e, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ4 x = default;
    x.Extensions = Δinternal.SanitizeExtensions(e.Extensions);
    x.MediaTypeProps = (mediaTypePropsOmitZero)e.MediaTypeProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<MediaType> Ꮡm, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡm.OrTypedNil());
    }
    {
        var err = json.Unmarshal(data, Ꮡm.ᏑMediaTypeProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡm.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ4 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public MediaTypeProps MediaTypeProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref MediaType m, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ4(), out var Ꮡx);
    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    m.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    m.MediaTypeProps = x.MediaTypeProps;

    return default;
}

partial struct MediaTypeProps {
    public ж<spec.Schema> Schema; /*`json:"schema,omitempty"`*/
    public any Example; /*`json:"example,omitempty"`*/
    public map<@string, ж<Example>> Examples; /*`json:"examples,omitempty"`*/
    public map<@string, ж<Encoding>> Encoding; /*`json:"encoding,omitempty"`*/
}

partial struct mediaTypePropsOmitZero {
    public ж<spec.Schema> Schema; /*`json:"schema,omitzero"`*/
    public any Example; /*`json:"example,omitempty"`*/
    public map<@string, ж<Example>> Examples; /*`json:"examples,omitempty"`*/
    public map<@string, ж<Encoding>> Encoding; /*`json:"encoding,omitempty"`*/
}

} // end spec3_package
