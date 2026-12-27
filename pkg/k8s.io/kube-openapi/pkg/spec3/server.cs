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

partial struct Server {
    /*embed*/ public ServerProps ServerProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

partial struct ServerProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public @string URL; /*`json:"url"`*/
    public map<@string, ж<ServerVariable>> Variables; /*`json:"variables,omitempty"`*/
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Server> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡs.OrTypedNil());
    }
    var (b1, err) = json.Marshal(s.ServerProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(s.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ13 /*dyn*/ {
    /*embed*/ public ServerProps ServerProps; /*`json:",inline"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref Server s, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ13 x = new(nil);
    x.Extensions = Δinternal.SanitizeExtensions(s.Extensions);
    x.ServerProps = s.ServerProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Server> Ꮡs, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡs.OrTypedNil());
    }

    {
        var err = json.Unmarshal(data, Ꮡs.ᏑServerProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡs.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ11 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public ServerProps ServerProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref Server s, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ11(), out var Ꮡx);
    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    s.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    s.ServerProps = x.ServerProps;

    return default;
}

partial struct ServerVariable {
    /*embed*/ public ServerVariableProps ServerVariableProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

partial struct ServerVariableProps {
    public slice<@string> Enum; /*`json:"enum,omitempty"`*/
    public @string Default; /*`json:"default"`*/
    public @string Description; /*`json:"description,omitempty"`*/
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<ServerVariable> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡs.OrTypedNil());
    }
    var (b1, err) = json.Marshal(s.ServerVariableProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(s.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ14 /*dyn*/ {
    /*embed*/ public ServerVariableProps ServerVariableProps; /*`json:",inline"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref ServerVariable s, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ14 x = new(nil);
    x.Extensions = Δinternal.SanitizeExtensions(s.Extensions);
    x.ServerVariableProps = s.ServerVariableProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<ServerVariable> Ꮡs, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡs.OrTypedNil());
    }
    {
        var err = json.Unmarshal(data, Ꮡs.ᏑServerVariableProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡs.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ12 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public ServerVariableProps ServerVariableProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref ServerVariable s, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ12(), out var Ꮡx);
    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    s.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    s.ServerVariableProps = x.ServerVariableProps;

    return default;
}

} // end spec3_package
