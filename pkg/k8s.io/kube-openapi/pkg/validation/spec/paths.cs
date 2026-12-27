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
using fmt = fmt_package;
using strings = strings_package;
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

partial struct Paths {
    /*embed*/ public VendorExtensible VendorExtensible;
    public map<@string, PathItem> ΔPaths; /*`json:"-"`*/
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Paths> Ꮡp, slice<byte> data) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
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
                p.ΔPaths = new map<@string, PathItem>();
            }
            ref var pi = ref heap(new PathItem(), out var Ꮡpi);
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
    ref var ext = ref heap<any>(out var Ꮡext);
    ref var pi = ref heap(new PathItem(), out var Ꮡpi);
    var k = tok.Kind();
    switch (k) {
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'n'): {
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
            case {} when @internal.IsExtensionKey(kΔ2): {
                ext = default;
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
                pi = new PathItem();
                var errΔ13 = jsonv2.UnmarshalDecode(dec, Ꮡpi); if (errΔ13 != nil) {
                    return errΔ13;
                }

                if (p.ΔPaths == nil) {
                    p.ΔPaths = new map<@string, PathItem>();
                }
                p.ΔPaths[kΔ2] = pi;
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

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Paths p) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(p);
    }
    var (b1, err) = json.Marshal(p.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }

    var pths = new map<@string, PathItem>();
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

internal static error MarshalJSONTo⁔(/*this*/ Paths p, ж<jsontext.Encoder> enc) {
    var m = new map<@string, any>(len(p.Extensions) + len(p.ΔPaths));
    foreach (var (k, v) in p.Extensions) {
        if (@internal.IsExtensionKey(k)) {
            m[k] = v;
        }
    }
    foreach (var (k, v) in p.ΔPaths) {
        if (strings.HasPrefix(k, "/")) {
            m[k] = v;
        }
    }
    return jsonv2.MarshalEncode(enc, m);
}

} // end spec_package
