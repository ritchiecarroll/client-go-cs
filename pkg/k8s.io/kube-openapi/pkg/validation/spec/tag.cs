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

partial struct TagProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public @string Name; /*`json:"name,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitempty"`*/
}

partial struct Tag {
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public TagProps TagProps;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Tag t) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(t);
    }
    var (b1, err) = json.Marshal(t.TagProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(t.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ11 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public TagProps TagProps;
}

internal static error MarshalJSONTo⁔(/*this*/ Tag t, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ11 x = new(nil);
    x.Extensions = @internal.SanitizeExtensions(t.Extensions);
    x.TagProps = t.TagProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Tag> Ꮡt, slice<byte> data) {
    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡt.OrTypedNil());
    }

    var err = json.Unmarshal(data, Ꮡt.ᏑTagProps); if (err != nil) {
        return err;
    }
    return json.Unmarshal(data, Ꮡt.ᏑVendorExtensible);
}

internal partial struct UnmarshalJSONFrom_xᴛ10 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public TagProps TagProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref Tag t, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ10(), out var Ꮡx);
    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    t.Extensions = @internal.SanitizeExtensions(x.Extensions);
    t.TagProps = x.TagProps;
    return default;
}

} // end spec_package
