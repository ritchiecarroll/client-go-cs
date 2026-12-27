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
using reflect = reflect_package;
using strconv = strconv_package;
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

partial struct Responses {
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public ResponsesProps ResponsesProps;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Responses> Ꮡr, slice<byte> data) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡr.OrTypedNil());
    }

    {
        var err = json.Unmarshal(data, Ꮡr.ᏑResponsesProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    if (reflect.DeepEqual(new ResponsesProps(), r.ResponsesProps)) {
        r.ResponsesProps = new ResponsesProps();
    }
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Responses r) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(r);
    }
    var (b1, err) = json.Marshal(r.ResponsesProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(r.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    var concated = swag.ConcatJSON(b1, b2);
    return (concated, default);
}

internal partial struct MarshalJSONTo_ArbitraryKeys /*map[@string, any]*/;

internal partial struct MarshalJSONTo_xᴛ7 /*dyn*/ {
    public MarshalJSONTo_ArbitraryKeys ArbitraryKeys; /*`json:",inline"`*/
    public ж<Response> Default; /*`json:"default,omitempty"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ Responses r, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ7 x = default;
    x.ArbitraryKeys = new map<@string, any>(len(r.Extensions) + len(r.StatusCodeResponses));
    foreach (var (k, v) in r.Extensions) {
        if (@internal.IsExtensionKey(k)) {
            x.ArbitraryKeys[k] = v;
        }
    }
    foreach (var (k, v) in r.StatusCodeResponses) {
        x.ArbitraryKeys[strconv.Itoa(k)] = v;
    }
    x.Default = r.Default;
    return jsonv2.MarshalEncode(enc, x);
}

partial struct ResponsesProps {
    public ж<Response> Default;
    public map<nint, Response> StatusCodeResponses;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ResponsesProps r) {
    var toser = new map<@string, Response>{};
    if (r.Default != nil) {
        toser["default"] = r.Default.Value;
    }
    foreach (var (k, v) in r.StatusCodeResponses) {
        toser[strconv.Itoa(k)] = v;
    }
    return json.Marshal(toser);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<ResponsesProps> Ꮡr, slice<byte> data) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡr.OrTypedNil());
    }
    ref var res = ref heap<map<@string, json.RawMessage>>(out var Ꮡres);
    {
        var err = json.Unmarshal(data, Ꮡres); if (err != nil) {
            return err;
        }
    }
    {
        var (v, ok) = res["default", ꟷ]; if (ok) {
            ref var value = ref heap<Response>(new Response(), out var Ꮡvalue);
            var err = json.Unmarshal(v, Ꮡvalue); if (err != nil) {
                return err;
            }
            r.Default = Ꮡvalue;
            delete(res, "default"u8);
        }
    }
    foreach (var (k, v) in res) {
        var (nk, err) = strconv.Atoi(k); if (err == nil) {
            if (r.StatusCodeResponses == nil) {
                r.StatusCodeResponses = new map<nint, Response>{};
            }
            ref var value = ref heap<Response>(new Response(), out var Ꮡvalue);
            var errΔ1 = json.Unmarshal(v, Ꮡvalue); if (errΔ1 != nil) {
                return errΔ1;
            }
            r.StatusCodeResponses[nk] = value;
        }
    }
    return default;
}

internal static error /*err*/ UnmarshalJSONFrom⁔(/*this*/ ref Responses r, ж<jsontext.Decoder> dec) {
    error err = default;

    (var tok, err) = dec.ReadToken();
    if (err != nil) {
        return err;
    }
    ref var ext = ref heap<any>(out var Ꮡext);
    ref var resp = ref heap(new Response(), out var Ꮡresp);
    var k = tok.Kind();
    switch (k) {
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'n'): {
        return default;
    }
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'{'): {
        for (;;) {
            var (tokΔ2, errΔ10) = dec.ReadToken();
            if (errΔ10 != nil) {
                return errΔ10;
            }
            if (tokΔ2.Kind() == (rune)'}') {
                return default;
            }
            @string kΔ2 = tokΔ2.String();
            switch (ᐧ) {
            case {} when @internal.IsExtensionKey(kΔ2): {
                ext = default;
                var errΔ15 = jsonv2.UnmarshalDecode(dec, Ꮡext); if (errΔ15 != nil) {
                    return errΔ15;
                }

                if (r.Extensions == nil) {
                    r.Extensions = new map<@string, any>();
                }
                r.Extensions[kΔ2] = ext;
                break;
            }
            case {} when kΔ2 == "default"u8: {
                resp = new Response();
                var errΔ16 = jsonv2.UnmarshalDecode(dec, Ꮡresp); if (errΔ16 != nil) {
                    return errΔ16;
                }

                ref var respCopy = ref heap<Response>(resp, out var ᏑrespCopy);
                r.ResponsesProps.Default = ᏑrespCopy;
                break;
            }
            default: {
                var (nk, errΔ17) = strconv.Atoi(kΔ2); if (errΔ17 == nil) {
                    resp = new Response();
                    var errΔ18 = jsonv2.UnmarshalDecode(dec, Ꮡresp); if (errΔ18 != nil) {
                        return errΔ18;
                    }

                    if (r.StatusCodeResponses == nil) {
                        r.StatusCodeResponses = new map<nint, Response>{};
                    }
                    r.StatusCodeResponses[nk] = resp;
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

} // end spec_package
