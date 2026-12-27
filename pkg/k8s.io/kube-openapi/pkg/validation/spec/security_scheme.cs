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

partial struct SecuritySchemeProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public @string Type; /*`json:"type"`*/
    public @string Name; /*`json:"name,omitempty"`*/
    public @string In; /*`json:"in,omitempty"`*/
    public @string Flow; /*`json:"flow,omitempty"`*/
    public @string AuthorizationURL; /*`json:"authorizationUrl,omitempty"`*/
    public @string TokenURL; /*`json:"tokenUrl,omitempty"`*/
    public map<@string, @string> Scopes; /*`json:"scopes,omitempty"`*/
}

partial struct SecurityScheme {
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public SecuritySchemeProps SecuritySchemeProps;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ SecurityScheme s) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(s);
    }
    var (b1, err) = json.Marshal(s.SecuritySchemeProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(s.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ9 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public SecuritySchemeProps SecuritySchemeProps;
}

internal static error MarshalJSONTo⁔(/*this*/ SecurityScheme s, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ9 x = new(nil);
    x.Extensions = @internal.SanitizeExtensions(s.Extensions);
    x.SecuritySchemeProps = s.SecuritySchemeProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<SecurityScheme> Ꮡs, slice<byte> data) {
    var err = json.Unmarshal(data, Ꮡs.ᏑSecuritySchemeProps); if (err != nil) {
        return err;
    }
    return json.Unmarshal(data, Ꮡs.ᏑVendorExtensible);
}

internal partial struct UnmarshalJSONFrom_xᴛ8 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public SecuritySchemeProps SecuritySchemeProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref SecurityScheme s, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ8(), out var Ꮡx);
    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    s.Extensions = @internal.SanitizeExtensions(x.Extensions);
    s.SecuritySchemeProps = x.SecuritySchemeProps;
    return default;
}

} // end spec_package
