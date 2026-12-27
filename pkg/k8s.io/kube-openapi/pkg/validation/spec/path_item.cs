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

partial struct PathItemProps {
    public ж<Operation> Get; /*`json:"get,omitempty"`*/
    public ж<Operation> Put; /*`json:"put,omitempty"`*/
    public ж<Operation> Post; /*`json:"post,omitempty"`*/
    public ж<Operation> Delete; /*`json:"delete,omitempty"`*/
    public ж<Operation> Options; /*`json:"options,omitempty"`*/
    public ж<Operation> Head; /*`json:"head,omitempty"`*/
    public ж<Operation> Patch; /*`json:"patch,omitempty"`*/
    public slice<Parameter> Parameters; /*`json:"parameters,omitempty"`*/
}

partial struct PathItem {
    /*embed*/ public Refable Refable;
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public PathItemProps PathItemProps;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<PathItem> Ꮡp, slice<byte> data) {
    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡp.OrTypedNil());
    }

    {
        var err = json.Unmarshal(data, Ꮡp.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡp.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return json.Unmarshal(data, Ꮡp.ᏑPathItemProps);
}

internal partial struct UnmarshalJSONFrom_xᴛ5 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public PathItemProps PathItemProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<PathItem> Ꮡp, ж<jsontext.Decoder> dec) {
    ref var p = ref Ꮡp.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ5(), out var Ꮡx);

    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Ꮡp.ᏑRefable.ᏑRef.fromMap(x.Extensions); if (err != nil) {
            return err;
        }
    }
    p.Extensions = @internal.SanitizeExtensions(x.Extensions);
    p.PathItemProps = x.PathItemProps;

    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ PathItem p) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(p);
    }
    var (b3, err) = json.Marshal(p.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b4, err) = json.Marshal(p.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    (var b5, err) = json.Marshal(p.PathItemProps);
    if (err != nil) {
        return (default, err);
    }
    var concated = swag.ConcatJSON(b3, b4, b5);
    return (concated, default);
}

internal partial struct MarshalJSONTo_xᴛ5 /*dyn*/ {
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public PathItemProps PathItemProps;
}

internal static error MarshalJSONTo⁔(/*this*/ PathItem p, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ5 x = new(nil);
    x.Ref = p.Refable.Ref.ΔRef.String();
    x.Extensions = @internal.SanitizeExtensions(p.Extensions);
    x.PathItemProps = p.PathItemProps;
    return jsonv2.MarshalEncode(enc, x);
}

} // end spec_package
