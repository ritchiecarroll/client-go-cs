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
using fmt = fmt_package;
using strings = strings_package;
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

partial struct Paths {
    public map<@string, ж<Path>> ΔPaths;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Paths> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡp.OrTypedNil());
    }
    var (b1, err) = json.Marshal(p.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }

    var pths = new map<@string, ж<Path>>();
    foreach (var (k, v) in p.ΔPaths) {
        if (strings.HasPrefix(k, "/")) {
            pths[k] = v;
        }
    }
    (var b2, err) = json.Marshal(pths);
    if (err != nil) {
        return (default, err);
    }
    var concated = swag.ConcatJSON(b1, b2);
    return (concated, default);
}

internal static error MarshalJSONTo⁔(/*this*/ ref Paths p, ж<jsontext.Encoder> enc) {
    var m = new map<@string, any>(len(p.Extensions) + len(p.ΔPaths));
    foreach (var (k, v) in p.Extensions) {
        if (Δinternal.IsExtensionKey(k)) {
            m[k] = v;
        }
    }
    foreach (var (k, v) in p.ΔPaths) {
        if (strings.HasPrefix(k, "/")) {
            m[k] = v.OrTypedNil();
        }
    }
    return jsonv2.MarshalEncode(enc, m);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Paths> Ꮡp, slice<byte> data) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡp.OrTypedNil());
    }
    ref var res = ref heap<map<@string, json.RawMessage>>(out var Ꮡres);
    {
        var err = json.Unmarshal(data, Ꮡres); if (err != nil) {
            return err;
        }
    }
    foreach (var (k, v) in res) {
        if (strings.HasPrefix(strings.ToLower(k), "x-")) {
            if (p.Extensions == nil) {
                p.Extensions = new map<@string, any>();
            }
            ref var d = ref heap<any>(out var Ꮡd);
            var err = json.Unmarshal(v, Ꮡd); if (err != nil) {
                return err;
            }
            p.Extensions[k] = d;
        }
        if (strings.HasPrefix(k, "/")) {
            if (p.ΔPaths == nil) {
                p.ΔPaths = new map<@string, ж<Path>>();
            }
            ref var pi = ref heap<ж<Path>>(out var Ꮡpi);
            var err = json.Unmarshal(v, Ꮡpi); if (err != nil) {
                return err;
            }
            p.ΔPaths[k] = pi;
        }
    }
    return default;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref Paths p, ж<jsontext.Decoder> dec) {
    var (tok, err) = dec.ReadToken();
    if (err != nil) {
        return err;
    }
    var k = tok.Kind();
    switch (k) {
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'n'): {
        p = new Paths();
        return default;
    }
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'{'): {
        for (;;) {
            var (tokΔ2, errΔ8) = dec.ReadToken();
            if (errΔ8 != nil) {
                return errΔ8;
            }

            if (tokΔ2.Kind() == (rune)'}') {
                return default;
            }

            @string kΔ2 = tokΔ2.String();
            switch (ᐧ) {
            case {} when Δinternal.IsExtensionKey(kΔ2): {
                ref var ext = ref heap<any>(out var Ꮡext);
                var errΔ12 = jsonv2.UnmarshalDecode(dec, Ꮡext); if (errΔ12 != nil) {
                    return errΔ12;
                }

                if (p.Extensions == nil) {
                    p.Extensions = new map<@string, any>();
                }
                p.Extensions[kΔ2] = ext;
                break;
            }
            case {} when len(kΔ2) > 0 && kΔ2[0] == (byte)'/': {
                ref var pi = ref heap<Path>(new Path(), out var Ꮡpi);
                var errΔ13 = jsonv2.UnmarshalDecode(dec, Ꮡpi); if (errΔ13 != nil) {
                    return errΔ13;
                }

                if (p.ΔPaths == nil) {
                    p.ΔPaths = new map<@string, ж<Path>>();
                }
                p.ΔPaths[kΔ2] = Ꮡpi;
                break;
            }
            default: {
                var (_, errΔ14) = dec.ReadValue();
                if (errΔ14 != nil) {
                    return errΔ14;
                }
                break;
            }}

        }
        break;
    }
    default: {
        return fmt.Errorf("unknown JSON kind: %v"u8, k);
    }}

}

partial struct Path {
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.Refable Refable;
    /*embed*/ public PathProps PathProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Path> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡp.OrTypedNil());
    }
    var (b1, err) = json.Marshal(p.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(p.PathProps);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(p.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}

internal partial struct MarshalJSONTo_xᴛ7 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public PathProps PathProps;
}

internal static error MarshalJSONTo⁔(/*this*/ ref Path p, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ7 x = new(nil);
    x.Ref = p.Refable.Ref.ΔRef.String();
    x.Extensions = Δinternal.SanitizeExtensions(p.Extensions);
    x.PathProps = p.PathProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Path> Ꮡp, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡp.OrTypedNil());
    }
    {
        var err = json.Unmarshal(data, Ꮡp.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡp.ᏑPathProps); if (err != nil) {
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

internal partial struct UnmarshalJSONFrom_xᴛ7 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public PathProps PathProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Path> Ꮡp, ж<jsontext.Decoder> dec) {
    ref var p = ref Ꮡp.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ7(), out var Ꮡx);

    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Δinternal.JSONRefFromMap(Ꮡp.of(Path.ᏑRef).ᏑΔRef, x.Extensions); if (err != nil) {
            return err;
        }
    }
    p.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    p.PathProps = x.PathProps;

    return default;
}

partial struct PathProps {
    public @string Summary; /*`json:"summary,omitempty"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public ж<Operation> Get; /*`json:"get,omitempty"`*/
    public ж<Operation> Put; /*`json:"put,omitempty"`*/
    public ж<Operation> Post; /*`json:"post,omitempty"`*/
    public ж<Operation> Delete; /*`json:"delete,omitempty"`*/
    public ж<Operation> Options; /*`json:"options,omitempty"`*/
    public ж<Operation> Head; /*`json:"head,omitempty"`*/
    public ж<Operation> Patch; /*`json:"patch,omitempty"`*/
    public ж<Operation> Trace; /*`json:"trace,omitempty"`*/
    public slice<ж<Server>> Servers; /*`json:"servers,omitempty"`*/
    public slice<ж<Parameter>> Parameters; /*`json:"parameters,omitempty"`*/
}

} // end spec3_package
