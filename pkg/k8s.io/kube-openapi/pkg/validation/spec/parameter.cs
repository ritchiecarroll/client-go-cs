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

partial struct ParamProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public @string Name; /*`json:"name,omitempty"`*/
    public @string In; /*`json:"in,omitempty"`*/
    public bool Required; /*`json:"required,omitempty"`*/
    public ж<Schema> Schema; /*`json:"schema,omitempty"`*/
    public bool AllowEmptyValue; /*`json:"allowEmptyValue,omitempty"`*/
}

partial struct paramPropsOmitZero {
    public @string Description; /*`json:"description,omitempty"`*/
    public @string Name; /*`json:"name,omitempty"`*/
    public @string In; /*`json:"in,omitempty"`*/
    public bool Required; /*`json:"required,omitzero"`*/
    public ж<Schema> Schema; /*`json:"schema,omitzero"`*/
    public bool AllowEmptyValue; /*`json:"allowEmptyValue,omitzero"`*/
}

partial struct Parameter {
    /*embed*/ public Refable Refable;
    /*embed*/ public CommonValidations CommonValidations;
    /*embed*/ public SimpleSchema SimpleSchema;
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public ParamProps ParamProps;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Parameter> Ꮡp, slice<byte> data) {
    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡp.OrTypedNil());
    }

    {
        var err = json.Unmarshal(data, Ꮡp.ᏑCommonValidations); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡp.ᏑRefable); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡp.ᏑSimpleSchema); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡp.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    return json.Unmarshal(data, Ꮡp.ᏑParamProps);
}

internal partial struct UnmarshalJSONFrom_xᴛ4 /*dyn*/ {
    /*embed*/ public CommonValidations CommonValidations;
    /*embed*/ public SimpleSchema SimpleSchema;
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public ParamProps ParamProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Parameter> Ꮡp, ж<jsontext.Decoder> dec) {
    ref var p = ref Ꮡp.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ4(), out var Ꮡx);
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
    p.CommonValidations = x.CommonValidations;
    p.SimpleSchema = x.SimpleSchema;
    p.Extensions = @internal.SanitizeExtensions(x.Extensions);
    p.ParamProps = x.ParamProps;
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Parameter p) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(p);
    }
    var (b1, err) = json.Marshal(p.CommonValidations);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(p.SimpleSchema);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(p.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b4, err) = json.Marshal(p.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    (var b5, err) = json.Marshal(p.ParamProps);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b3, b1, b2, b4, b5), default);
}

internal partial struct MarshalJSONTo_xᴛ4 /*dyn*/ {
    public commonValidationsOmitZero CommonValidations; /*`json:",inline"`*/
    public simpleSchemaOmitZero SimpleSchema; /*`json:",inline"`*/
    public paramPropsOmitZero ParamProps; /*`json:",inline"`*/
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ Parameter p, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ4 x = default;
    x.CommonValidations = (commonValidationsOmitZero)p.CommonValidations;
    x.SimpleSchema = (simpleSchemaOmitZero)p.SimpleSchema;
    x.Extensions = @internal.SanitizeExtensions(p.Extensions);
    x.ParamProps = (paramPropsOmitZero)p.ParamProps;
    x.Ref = p.Refable.Ref.ΔRef.String();
    return jsonv2.MarshalEncode(enc, x);
}

} // end spec_package
