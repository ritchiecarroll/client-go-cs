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

partial struct ResponseProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public ж<Schema> Schema; /*`json:"schema,omitempty"`*/
    public map<@string, Header> Headers; /*`json:"headers,omitempty"`*/
    public map<@string, any> Examples; /*`json:"examples,omitempty"`*/
}

partial struct responsePropsOmitZero {
    public @string Description; /*`json:"description,omitempty"`*/
    public ж<Schema> Schema; /*`json:"schema,omitzero"`*/
    public map<@string, Header> Headers; /*`json:"headers,omitempty"`*/
    public map<@string, any> Examples; /*`json:"examples,omitempty"`*/
}

partial struct Response {
    /*embed*/ public Refable Refable;
    /*embed*/ public ResponseProps ResponseProps;
    /*embed*/ public VendorExtensible VendorExtensible;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Response> Ꮡr, slice<byte> data) {
    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡr.OrTypedNil());
    }

    {
        var err = json.Unmarshal(data, Ꮡr.ᏑResponseProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡr.ᏑRefable); if (err != nil) {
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

internal partial struct UnmarshalJSONFrom_xᴛ6 /*dyn*/ {
    /*embed*/ public ResponseProps ResponseProps;
    public Extensions Extensions; /*`json:",inline"`*/
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Response> Ꮡr, ж<jsontext.Decoder> dec) {
    ref var r = ref Ꮡr.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ6(), out var Ꮡx);

    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }

    {
        var err = Ꮡr.ᏑRefable.ᏑRef.fromMap(x.Extensions); if (err != nil) {
            return err;
        }
    }
    r.Extensions = @internal.SanitizeExtensions(x.Extensions);
    r.ResponseProps = x.ResponseProps;

    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Response r) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(r);
    }
    var (b1, err) = json.Marshal(r.ResponseProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(r.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(r.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}

internal partial struct MarshalJSONTo_xᴛ6 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public Extensions Extensions; /*`json:",inline"`*/
    public responsePropsOmitZero ResponseProps; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ Response r, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ6 x = default;
    x.Ref = r.Refable.Ref.ΔRef.String();
    x.Extensions = @internal.SanitizeExtensions(r.Extensions);
    x.ResponseProps = (responsePropsOmitZero)r.ResponseProps;
    return jsonv2.MarshalEncode(enc, x);
}

public static ж<Response> NewResponse() {
    return @new<Response>();
}

public static ж<Response> ResponseRef(@string url) {
    var resp = NewResponse();
    resp.Ref = MustCreateRef(url);
    return resp;
}

} // end spec_package
