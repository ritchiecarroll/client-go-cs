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
using strconv = strconv_package;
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

partial struct Responses {
    /*embed*/ public ResponsesProps ResponsesProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Responses> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡr.OrTypedNil());
    }
    var (b1, err) = json.Marshal(r.ResponsesProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(r.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_ArbitraryKeys /*map[@string, any]*/;

internal partial struct MarshalJSONTo_xᴛ9 /*dyn*/ {
    public MarshalJSONTo_ArbitraryKeys ArbitraryKeys; /*`json:",inline"`*/
    public ж<Response> Default; /*`json:"default,omitzero"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ Responses r, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ9 x = default;
    x.ArbitraryKeys = new map<@string, any>(len(r.Extensions) + len(r.StatusCodeResponses));
    foreach (var (k, v) in r.Extensions) {
        if (Δinternal.IsExtensionKey(k)) {
            x.ArbitraryKeys[k] = v;
        }
    }
    foreach (var (k, v) in r.StatusCodeResponses) {
        x.ArbitraryKeys[strconv.Itoa(k)] = v.OrTypedNil();
    }
    x.Default = r.Default;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Responses> Ꮡr, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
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
    return default;
}

partial struct ResponsesProps {
    public ж<Response> Default; /*`json:"-"`*/
    public map<nint, ж<Response>> StatusCodeResponses; /*`json:"-"`*/
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ResponsesProps r) {
    var toser = new map<@string, ж<Response>>{};
    if (r.Default != nil) {
        toser["default"] = r.Default;
    }
    foreach (var (k, v) in r.StatusCodeResponses) {
        toser[strconv.Itoa(k)] = v;
    }
    return json.Marshal(toser);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<ResponsesProps> Ꮡr, slice<byte> data) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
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
                r.StatusCodeResponses = new map<nint, ж<Response>>{};
            }
            ref var value = ref heap<Response>(new Response(), out var Ꮡvalue);
            var errΔ1 = json.Unmarshal(v, Ꮡvalue); if (errΔ1 != nil) {
                return errΔ1;
            }
            r.StatusCodeResponses[nk] = Ꮡvalue;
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
    var k = tok.Kind();
    switch (k) {
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'n'): {
        r = new Responses();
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
            case {} when Δinternal.IsExtensionKey(kΔ2): {
                ref var ext = ref heap<any>(out var Ꮡext);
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
                ref var resp = ref heap<Response>(new Response(), out var Ꮡresp);
                var errΔ16 = jsonv2.UnmarshalDecode(dec, Ꮡresp); if (errΔ16 != nil) {
                    return errΔ16;
                }
                r.ResponsesProps.Default = Ꮡresp;
                break;
            }
            default: {
                var (nk, errΔ17) = strconv.Atoi(kΔ2); if (errΔ17 == nil) {
                    ref var resp = ref heap<Response>(new Response(), out var Ꮡresp);
                    var errΔ18 = jsonv2.UnmarshalDecode(dec, Ꮡresp); if (errΔ18 != nil) {
                        return errΔ18;
                    }

                    if (r.StatusCodeResponses == nil) {
                        r.StatusCodeResponses = new map<nint, ж<Response>>{};
                    }
                    r.StatusCodeResponses[nk] = Ꮡresp;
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

partial struct Response {
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.Refable Refable;
    /*embed*/ public ResponseProps ResponseProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Response> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡr.OrTypedNil());
    }
    var (b1, err) = json.Marshal(r.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(r.ResponseProps);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(r.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}

internal partial struct MarshalJSONTo_xᴛ10 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public ResponseProps ResponseProps; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ Response r, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ10 x = new(nil);
    x.Ref = r.Refable.Ref.ΔRef.String();
    x.Extensions = Δinternal.SanitizeExtensions(r.Extensions);
    x.ResponseProps = r.ResponseProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Response> Ꮡr, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡr.OrTypedNil());
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑResponseProps); if (err != nil) {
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

internal partial struct UnmarshalJSONFrom_xᴛ9 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public ResponseProps ResponseProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Response> Ꮡr, ж<jsontext.Decoder> dec) {
    ref var r = ref Ꮡr.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ9(), out var Ꮡx);
    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Δinternal.JSONRefFromMap(Ꮡr.of(Response.ᏑRef).ᏑΔRef, x.Extensions); if (err != nil) {
            return err;
        }
    }
    r.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    r.ResponseProps = x.ResponseProps;
    return default;
}

partial struct ResponseProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public map<@string, ж<Header>> Headers; /*`json:"headers,omitempty"`*/
    public map<@string, ж<MediaType>> Content; /*`json:"content,omitempty"`*/
    public map<@string, ж<Link>> Links; /*`json:"links,omitempty"`*/
}

partial struct Link {
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.Refable Refable;
    /*embed*/ public LinkProps LinkProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Link> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡr.OrTypedNil());
    }
    var (b1, err) = json.Marshal(r.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(r.LinkProps);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(r.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}

internal partial struct MarshalJSONTo_xᴛ11 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public LinkProps LinkProps; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref Link r, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ11 x = new(nil);
    x.Ref = r.Refable.Ref.ΔRef.String();
    x.Extensions = Δinternal.SanitizeExtensions(r.Extensions);
    x.LinkProps = r.LinkProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Link> Ꮡr, slice<byte> data) {
    if (Δinternal.UseOptimizedJSONUnmarshalingV3) {
        return jsonv2.Unmarshal(data, Ꮡr.OrTypedNil());
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑLinkProps); if (err != nil) {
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

internal partial struct UnmarshalJSONFrom_xᴛ10 /*dyn*/ {
    public spec.Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public LinkProps LinkProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Link> Ꮡl, ж<jsontext.Decoder> dec) {
    ref var l = ref Ꮡl.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ10(), out var Ꮡx);
    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Δinternal.JSONRefFromMap(Ꮡl.of(Link.ᏑRef).ᏑΔRef, x.Extensions); if (err != nil) {
            return err;
        }
    }
    l.Extensions = Δinternal.SanitizeExtensions(x.Extensions);
    l.LinkProps = x.LinkProps;
    return default;
}

partial struct LinkProps {
    public @string OperationId; /*`json:"operationId,omitempty"`*/
    public map<@string, any> Parameters; /*`json:"parameters,omitempty"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public any RequestBody; /*`json:"requestBody,omitempty"`*/
    public ж<Server> Server; /*`json:"server,omitempty"`*/
}

} // end spec3_package
