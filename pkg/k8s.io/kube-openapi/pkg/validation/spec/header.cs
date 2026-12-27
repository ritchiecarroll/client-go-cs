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

internal static readonly @string jsonArray = "array"u8;

partial struct HeaderProps {
    public @string Description; /*`json:"description,omitempty"`*/
}

partial struct Header {
    /*embed*/ public CommonValidations CommonValidations;
    /*embed*/ public SimpleSchema SimpleSchema;
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public HeaderProps HeaderProps;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Header h) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(h);
    }
    var (b1, err) = json.Marshal(h.CommonValidations);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(h.SimpleSchema);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(h.HeaderProps);
    if (err != nil) {
        return (default, err);
    }
    (var b4, err) = json.Marshal(h.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3, b4), default);
}

internal partial struct MarshalJSONTo_x /*dyn*/ {
    public commonValidationsOmitZero CommonValidations; /*`json:",inline"`*/
    public simpleSchemaOmitZero SimpleSchema; /*`json:",inline"`*/
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public HeaderProps HeaderProps;
}

internal static error MarshalJSONTo⁔(/*this*/ Header h, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_x x = new(nil);
    x.CommonValidations = (commonValidationsOmitZero)h.CommonValidations;
    x.SimpleSchema = (simpleSchemaOmitZero)h.SimpleSchema;
    x.Extensions = @internal.SanitizeExtensions(h.Extensions);
    x.HeaderProps = h.HeaderProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Header> Ꮡh, slice<byte> data) {
    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡh.OrTypedNil());
    }

    {
        var err = json.Unmarshal(data, Ꮡh.ᏑCommonValidations); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡh.ᏑSimpleSchema); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡh.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return json.Unmarshal(data, Ꮡh.ᏑHeaderProps);
}

internal partial struct UnmarshalJSONFrom_x /*dyn*/ {
    /*embed*/ public CommonValidations CommonValidations;
    /*embed*/ public SimpleSchema SimpleSchema;
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public HeaderProps HeaderProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref Header h, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_x(), out var Ꮡx);

    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }

    h.CommonValidations = x.CommonValidations;
    h.SimpleSchema = x.SimpleSchema;
    h.Extensions = @internal.SanitizeExtensions(x.Extensions);
    h.HeaderProps = x.HeaderProps;

    return default;
}

} // end spec_package
