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

partial struct Example {
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.Refable Refable;
    /*embed*/ public ExampleProps ExampleProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Example> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡe.OrTypedNil());
    }
    var (b1, err) = json.Marshal(e.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(e.ExampleProps);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(e.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}
internal partial struct MarshalJSONTo_xᴛ1 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    /*embed*/ public ExampleProps ExampleProps; /*`json:",inline"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref Example e, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ1 x = new(nil);
    x.Ref = e.Refable.Ref.ΔRef.String();
    x.Extensions = Δinternal.SanitizeExtensions(e.Extensions);
    x.ExampleProps = e.ExampleProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Example> Ꮡe, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡe.OrTypedNil());
    }
    {
        var err = json.Unmarshal(data, Ꮡe.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡe.ᏑExampleProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡe.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ1 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public ExampleProps ExampleProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Example> Ꮡe, ж<jsontext.Decoder> dec) {
    ref var e = ref Ꮡe.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ1(), out var Ꮡx);
    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Δinternal.JSONRefFromMap(Ꮡe.of(Example.ᏑRef).ᏑΔRef, x.Extensions); if (err != nil) {
            return err;
        }
    }
    e.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    e.ExampleProps = x.ExampleProps;

    return default;
}

partial struct ExampleProps {
    public @string Summary; /*`json:"summary,omitempty"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public any Value; /*`json:"value,omitempty"`*/
    public @string ExternalValue; /*`json:"externalValue,omitempty"`*/
}

} // end spec3_package
