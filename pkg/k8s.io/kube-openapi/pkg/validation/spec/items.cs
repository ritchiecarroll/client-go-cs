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

internal static readonly @string jsonRef = "$ref"u8;

partial struct SimpleSchema {
    public @string Type; /*`json:"type,omitempty"`*/
    public bool Nullable; /*`json:"nullable,omitempty"`*/
    public @string Format; /*`json:"format,omitempty"`*/
    public ж<Items> Items; /*`json:"items,omitempty"`*/
    public @string CollectionFormat; /*`json:"collectionFormat,omitempty"`*/
    public any Default; /*`json:"default,omitempty"`*/
    public any Example; /*`json:"example,omitempty"`*/
}

partial struct simpleSchemaOmitZero {
    public @string Type; /*`json:"type,omitempty"`*/
    public bool Nullable; /*`json:"nullable,omitzero"`*/
    public @string Format; /*`json:"format,omitempty"`*/
    public ж<Items> Items; /*`json:"items,omitzero"`*/
    public @string CollectionFormat; /*`json:"collectionFormat,omitempty"`*/
    public any Default; /*`json:"default,omitempty"`*/
    public any Example; /*`json:"example,omitempty"`*/
}

partial struct CommonValidations {
    public ж<float64> Maximum; /*`json:"maximum,omitempty"`*/
    public bool ExclusiveMaximum; /*`json:"exclusiveMaximum,omitempty"`*/
    public ж<float64> Minimum; /*`json:"minimum,omitempty"`*/
    public bool ExclusiveMinimum; /*`json:"exclusiveMinimum,omitempty"`*/
    public ж<int64> MaxLength; /*`json:"maxLength,omitempty"`*/
    public ж<int64> MinLength; /*`json:"minLength,omitempty"`*/
    public @string Pattern; /*`json:"pattern,omitempty"`*/
    public ж<int64> MaxItems; /*`json:"maxItems,omitempty"`*/
    public ж<int64> MinItems; /*`json:"minItems,omitempty"`*/
    public bool UniqueItems; /*`json:"uniqueItems,omitempty"`*/
    public ж<float64> MultipleOf; /*`json:"multipleOf,omitempty"`*/
    public slice<any> Enum; /*`json:"enum,omitempty"`*/
}

partial struct commonValidationsOmitZero {
    public ж<float64> Maximum; /*`json:"maximum,omitempty"`*/
    public bool ExclusiveMaximum; /*`json:"exclusiveMaximum,omitzero"`*/
    public ж<float64> Minimum; /*`json:"minimum,omitempty"`*/
    public bool ExclusiveMinimum; /*`json:"exclusiveMinimum,omitzero"`*/
    public ж<int64> MaxLength; /*`json:"maxLength,omitempty"`*/
    public ж<int64> MinLength; /*`json:"minLength,omitempty"`*/
    public @string Pattern; /*`json:"pattern,omitempty"`*/
    public ж<int64> MaxItems; /*`json:"maxItems,omitempty"`*/
    public ж<int64> MinItems; /*`json:"minItems,omitempty"`*/
    public bool UniqueItems; /*`json:"uniqueItems,omitzero"`*/
    public ж<float64> MultipleOf; /*`json:"multipleOf,omitempty"`*/
    public slice<any> Enum; /*`json:"enum,omitempty"`*/
}

partial struct Items {
    /*embed*/ public Refable Refable;
    /*embed*/ public CommonValidations CommonValidations;
    /*embed*/ public SimpleSchema SimpleSchema;
    /*embed*/ public VendorExtensible VendorExtensible;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Items> Ꮡi, slice<byte> data) {
    ref var i = ref Ꮡi.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡi.OrTypedNil());
    }

    ref var validations = ref heap(new CommonValidations(), out var Ꮡvalidations);
    {
        var err = json.Unmarshal(data, Ꮡvalidations); if (err != nil) {
            return err;
        }
    }
    ref var @ref = ref heap(new Refable(), out var Ꮡref);
    {
        var err = json.Unmarshal(data, Ꮡref); if (err != nil) {
            return err;
        }
    }
    ref var simpleSchema = ref heap(new SimpleSchema(), out var ᏑsimpleSchema);
    {
        var err = json.Unmarshal(data, ᏑsimpleSchema); if (err != nil) {
            return err;
        }
    }
    ref var vendorExtensible = ref heap(new VendorExtensible(), out var ᏑvendorExtensible);
    {
        var err = json.Unmarshal(data, ᏑvendorExtensible); if (err != nil) {
            return err;
        }
    }
    i.Refable = @ref;
    i.CommonValidations = validations;
    i.SimpleSchema = simpleSchema;
    i.VendorExtensible = vendorExtensible;
    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ2 /*dyn*/ {
    /*embed*/ public CommonValidations CommonValidations;
    /*embed*/ public SimpleSchema SimpleSchema;
    public Extensions Extensions; /*`json:",inline"`*/
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Items> Ꮡi, ж<jsontext.Decoder> dec) {
    ref var i = ref Ꮡi.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ2(), out var Ꮡx);
    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }
    {
        var err = Ꮡi.ᏑRefable.ᏑRef.fromMap(x.Extensions); if (err != nil) {
            return err;
        }
    }

    i.CommonValidations = x.CommonValidations;
    i.SimpleSchema = x.SimpleSchema;
    i.Extensions = @internal.SanitizeExtensions(x.Extensions);
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Items i) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(i);
    }
    var (b1, err) = json.Marshal(i.CommonValidations);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(i.SimpleSchema);
    if (err != nil) {
        return (default, err);
    }
    (var b3, err) = json.Marshal(i.Refable);
    if (err != nil) {
        return (default, err);
    }
    (var b4, err) = json.Marshal(i.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b4, b3, b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ2 /*dyn*/ {
    public commonValidationsOmitZero CommonValidations; /*`json:",inline"`*/
    public simpleSchemaOmitZero SimpleSchema; /*`json:",inline"`*/
    public @string Ref; /*`json:"$ref,omitempty"`*/
    public Extensions Extensions; /*`json:",inline"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ Items i, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ2 x = default;
    x.CommonValidations = (commonValidationsOmitZero)i.CommonValidations;
    x.SimpleSchema = (simpleSchemaOmitZero)i.SimpleSchema;
    x.Ref = i.Refable.Ref.ΔRef.String();
    x.Extensions = @internal.SanitizeExtensions(i.Extensions);
    return jsonv2.MarshalEncode(enc, x);
}

} // end spec_package
