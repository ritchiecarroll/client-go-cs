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

partial struct SecurityScheme {
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.Refable Refable;
    /*embed*/ public SecuritySchemeProps SecuritySchemeProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<SecurityScheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (Δinternal.UseOptimizedJSONMarshalingV3) {
        return Δinternal.DeterministicMarshal(Ꮡs.OrTypedNil());
    }
    var (b1, err) = json.Marshal(s.SecuritySchemeProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(s.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(s.Refable);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2, b3), default);
}

internal partial struct MarshalJSONTo_xᴛ12 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    /*embed*/ public SecuritySchemeProps SecuritySchemeProps; /*`json:",inline"`*/
    public spec.Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ ref SecurityScheme s, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ12 x = new(nil);
    x.Ref = s.Refable.Ref.ΔRef.String();
    x.Extensions = Δinternal.SanitizeExtensions(s.Extensions);
    x.SecuritySchemeProps = s.SecuritySchemeProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<SecurityScheme> Ꮡs, slice<byte> data) {
    {
        var err = json.Unmarshal(data, Ꮡs.ᏑSecuritySchemeProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡs.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return json.Unmarshal(data, Ꮡs.ᏑRefable);
}

partial struct SecuritySchemeProps {
    public @string Type; /*`json:"type,omitempty"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public @string Name; /*`json:"name,omitempty"`*/
    public @string In; /*`json:"in,omitempty"`*/
    public @string Scheme; /*`json:"scheme,omitempty"`*/
    public @string BearerFormat; /*`json:"bearerFormat,omitempty"`*/
    public map<@string, ж<OAuthFlow>> Flows; /*`json:"flows,omitempty"`*/
    public @string OpenIdConnectUrl; /*`json:"openIdConnectUrl,omitempty"`*/
}

partial struct OAuthFlow {
    /*embed*/ public OAuthFlowProps OAuthFlowProps;
    /*embed*/ public global::go.k8s.io.kube_openapi.pkg.validation.spec_package.VendorExtensible VendorExtensible;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ref OAuthFlow o) {
    var (b1, err) = json.Marshal(o.OAuthFlowProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(o.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<OAuthFlow> Ꮡo, slice<byte> data) {
    var err = json.Unmarshal(data, Ꮡo.ᏑOAuthFlowProps); if (err != nil) {
        return err;
    }
    return json.Unmarshal(data, Ꮡo.ᏑVendorExtensible);
}

partial struct OAuthFlowProps {
    public @string AuthorizationUrl; /*`json:"authorizationUrl,omitempty"`*/
    public @string TokenUrl; /*`json:"tokenUrl,omitempty"`*/
    public @string RefreshUrl; /*`json:"refreshUrl,omitempty"`*/
    public map<@string, @string> Scopes; /*`json:"scopes,omitempty"`*/
}

} // end spec3_package
