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
using url = net.url_package;
using strings = strings_package;
using swag = github.com.go_openapi.swag_package;
using @internal = global::go.k8s.io.kube_openapi.pkg.internal_package;
using jsonv2 = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package;
using jsontext = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;
using encoding;
using github.com.go_openapi;
using github.com.go_openapi.jsonpointer;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json;
using jsonopts = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package;
using net;
using ꓸꓸꓸSchema = variadic<spec_package.Schema>;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸstring = variadic<@string>;

partial class spec_package {

public static ж<Schema> BooleanProperty() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["boolean"]))));
}

public static ж<Schema> BoolProperty() { return BooleanProperty(); }

public static ж<Schema> StringProperty() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["string"]))));
}

public static ж<Schema> CharProperty() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["string"]))));
}

public static ж<Schema> Float64Property() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["number"]), Format: "double")));
}

public static ж<Schema> Float32Property() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["number"]), Format: "float")));
}

public static ж<Schema> Int8Property() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["integer"]), Format: "int8")));
}

public static ж<Schema> Int16Property() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["integer"]), Format: "int16")));
}

public static ж<Schema> Int32Property() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["integer"]), Format: "int32")));
}

public static ж<Schema> Int64Property() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["integer"]), Format: "int64")));
}

public static ж<Schema> StrFmtProperty(@string format) {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["string"]), Format: format)));
}

public static ж<Schema> DateProperty() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["string"]), Format: "date")));
}

public static ж<Schema> DateTimeProperty() {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["string"]), Format: "date-time")));
}

public static ж<Schema> MapProperty(ж<Schema> property) {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["object"]),
        AdditionalProperties: Ꮡ(new SchemaOrBool(Allows: true, Schema: property)))
    ));
}

public static ж<Schema> RefProperty(@string name) {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Ref: MustCreateRef(name))));
}

public static ж<Schema> RefSchema(@string name) {
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Ref: MustCreateRef(name))));
}

public static ж<Schema> ArrayProperty(ж<Schema> items) {
    if (items == nil) {
        return Ꮡ(new Schema(SchemaProps: new SchemaProps(Type: slice<@string>(["array"]))));
    }
    return Ꮡ(new Schema(SchemaProps: new SchemaProps(Items: Ꮡ(new SchemaOrArray(Schema: items)), Type: slice<@string>(["array"]))));
}

public static ж<Schema> ComposedSchema(params ꓸꓸꓸSchema schemasʗp) {
    var schemas = schemasʗp.slice();

    var s = @new<Schema>();
    s.AllOf = schemas;
    return s;
}

partial struct SchemaURL /*@string*/;

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ SchemaURL r) {
    if (r == ""u8) {
        return (slice<byte>("{}"u8), default);
    }
    var v = new map<@string, any>{["$schema"] = ((@string)r)};
    return json.Marshal(v);
}

internal static error UnmarshalJSON⁔(/*this*/ ref SchemaURL r, slice<byte> data) {
    ref var v = ref heap<map<@string, any>>(out var Ꮡv);
    var err = json.Unmarshal(data, Ꮡv); if (err != nil) {
        return err;
    }
    return r.fromMap(v);
}

internal static error fromMap⁔(/*this*/ ref SchemaURL r, map<@string, any> v) {
    if (v == nil) {
        return default;
    }
    var (vv, ok) = v["$schema", ꟷ]; if (ok) {
        var (str, okΔ1) = vv._<@string>(ᐧ); if (okΔ1) {
            var (u, err) = url.Parse(str);
            if (err != nil) {
                return err;
            }

            r = (SchemaURL)u.String();
        }
    }
    return default;
}

partial struct SchemaProps {
    public @string ID; /*`json:"id,omitempty"`*/
    public Ref Ref; /*`json:"-"`*/
    public SchemaURL Schema; /*`json:"-"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public StringOrArray Type; /*`json:"type,omitempty"`*/
    public bool Nullable; /*`json:"nullable,omitempty"`*/
    public @string Format; /*`json:"format,omitempty"`*/
    public @string Title; /*`json:"title,omitempty"`*/
    public any Default; /*`json:"default,omitempty"`*/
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
    public ж<int64> MaxProperties; /*`json:"maxProperties,omitempty"`*/
    public ж<int64> MinProperties; /*`json:"minProperties,omitempty"`*/
    public slice<@string> Required; /*`json:"required,omitempty"`*/
    public ж<SchemaOrArray> Items; /*`json:"items,omitempty"`*/
    [global::go.golib.GoTwinField(typeof(slice<Schema>), "AllOf")] internal global::go.golib.GoSliceCell ᵂAllOf; /*`json:"allOf,omitempty"`*/
    public slice<Schema> AllOf { readonly get => global::go.golib.GoTwin.Slice<Schema>(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in ᵂAllOf)); set => global::go.golib.GoTwin.Slice<Schema>(ref ᵂAllOf) = value; }
    [global::go.golib.GoTwinField(typeof(slice<Schema>), "OneOf")] internal global::go.golib.GoSliceCell ᵂOneOf; /*`json:"oneOf,omitempty"`*/
    public slice<Schema> OneOf { readonly get => global::go.golib.GoTwin.Slice<Schema>(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in ᵂOneOf)); set => global::go.golib.GoTwin.Slice<Schema>(ref ᵂOneOf) = value; }
    [global::go.golib.GoTwinField(typeof(slice<Schema>), "AnyOf")] internal global::go.golib.GoSliceCell ᵂAnyOf; /*`json:"anyOf,omitempty"`*/
    public slice<Schema> AnyOf { readonly get => global::go.golib.GoTwin.Slice<Schema>(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in ᵂAnyOf)); set => global::go.golib.GoTwin.Slice<Schema>(ref ᵂAnyOf) = value; }
    public ж<Schema> Not; /*`json:"not,omitempty"`*/
    [global::go.golib.GoTwinField(typeof(map<@string, Schema>), "Properties")] internal global::go.golib.GoMapCell ᵂProperties; /*`json:"properties,omitempty"`*/
    public map<@string, Schema> Properties { readonly get => global::go.golib.GoTwin.Map<@string, Schema>(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in ᵂProperties)); set => global::go.golib.GoTwin.Map<@string, Schema>(ref ᵂProperties) = value; }
    public ж<SchemaOrBool> AdditionalProperties; /*`json:"additionalProperties,omitempty"`*/
    [global::go.golib.GoTwinField(typeof(map<@string, Schema>), "PatternProperties")] internal global::go.golib.GoMapCell ᵂPatternProperties; /*`json:"patternProperties,omitempty"`*/
    public map<@string, Schema> PatternProperties { readonly get => global::go.golib.GoTwin.Map<@string, Schema>(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in ᵂPatternProperties)); set => global::go.golib.GoTwin.Map<@string, Schema>(ref ᵂPatternProperties) = value; }
    public Dependencies Dependencies; /*`json:"dependencies,omitempty"`*/
    public ж<SchemaOrBool> AdditionalItems; /*`json:"additionalItems,omitempty"`*/
    public Definitions Definitions; /*`json:"definitions,omitempty"`*/
}

partial struct schemaPropsOmitZero {
    public @string ID; /*`json:"id,omitempty"`*/
    public Ref Ref; /*`json:"-"`*/
    public SchemaURL Schema; /*`json:"-"`*/
    public @string Description; /*`json:"description,omitempty"`*/
    public StringOrArray Type; /*`json:"type,omitzero"`*/
    public bool Nullable; /*`json:"nullable,omitzero"`*/
    public @string Format; /*`json:"format,omitempty"`*/
    public @string Title; /*`json:"title,omitempty"`*/
    public any Default; /*`json:"default,omitzero"`*/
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
    public ж<int64> MaxProperties; /*`json:"maxProperties,omitempty"`*/
    public ж<int64> MinProperties; /*`json:"minProperties,omitempty"`*/
    public slice<@string> Required; /*`json:"required,omitempty"`*/
    public ж<SchemaOrArray> Items; /*`json:"items,omitzero"`*/
    public slice<Schema> AllOf; /*`json:"allOf,omitempty"`*/
    public slice<Schema> OneOf; /*`json:"oneOf,omitempty"`*/
    public slice<Schema> AnyOf; /*`json:"anyOf,omitempty"`*/
    public ж<Schema> Not; /*`json:"not,omitzero"`*/
    public map<@string, Schema> Properties; /*`json:"properties,omitempty"`*/
    public ж<SchemaOrBool> AdditionalProperties; /*`json:"additionalProperties,omitzero"`*/
    public map<@string, Schema> PatternProperties; /*`json:"patternProperties,omitempty"`*/
    public Dependencies Dependencies; /*`json:"dependencies,omitempty"`*/
    public ж<SchemaOrBool> AdditionalItems; /*`json:"additionalItems,omitzero"`*/
    public Definitions Definitions; /*`json:"definitions,omitempty"`*/
}

partial struct SwaggerSchemaProps {
    public @string Discriminator; /*`json:"discriminator,omitempty"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitempty"`*/
    public any Example; /*`json:"example,omitempty"`*/
}

partial struct swaggerSchemaPropsOmitZero {
    public @string Discriminator; /*`json:"discriminator,omitempty"`*/
    public bool ReadOnly; /*`json:"readOnly,omitzero"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitzero"`*/
    public any Example; /*`json:"example,omitempty"`*/
}

partial struct Schema {
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public SchemaProps SchemaProps;
    /*embed*/ public SwaggerSchemaProps SwaggerSchemaProps;
    public map<@string, any> ExtraProps; /*`json:"-"`*/
}

internal static ж<Schema> WithID⁔(/*this*/ ж<Schema> Ꮡs, @string id) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.ID = id;
    return Ꮡs;
}

internal static ж<Schema> WithTitle⁔(/*this*/ ж<Schema> Ꮡs, @string title) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Title = title;
    return Ꮡs;
}

internal static ж<Schema> WithDescription⁔(/*this*/ ж<Schema> Ꮡs, @string description) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Description = description;
    return Ꮡs;
}

internal static ж<Schema> WithProperties⁔(/*this*/ ж<Schema> Ꮡs, map<@string, Schema> schemas) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Properties = schemas;
    return Ꮡs;
}

internal static ж<Schema> SetProperty⁔(/*this*/ ж<Schema> Ꮡs, @string name, Schema schema) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.Properties == nil) {
        s.Properties = new map<@string, Schema>();
    }
    s.Properties[name] = schema;
    return Ꮡs;
}

internal static ж<Schema> WithAllOf⁔(/*this*/ ж<Schema> Ꮡs, params ꓸꓸꓸSchema schemasʗp) {
    var schemas = schemasʗp.slice();
    ref var s = ref Ꮡs.DerefOrNull();

    s.AllOf = schemas;
    return Ꮡs;
}

internal static ж<Schema> WithMaxProperties⁔(/*this*/ ж<Schema> Ꮡs, int64 maxʗp) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var max = ref heap(maxʗp, out var Ꮡmax);

    s.MaxProperties = Ꮡmax;
    return Ꮡs;
}

internal static ж<Schema> WithMinProperties⁔(/*this*/ ж<Schema> Ꮡs, int64 minʗp) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var min = ref heap(minʗp, out var Ꮡmin);

    s.MinProperties = Ꮡmin;
    return Ꮡs;
}

internal static ж<Schema> Typed⁔(/*this*/ ж<Schema> Ꮡs, @string tpe, @string format) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Type = slice<@string>([tpe]);
    s.Format = format;
    return Ꮡs;
}

internal static ж<Schema> AddType⁔(/*this*/ ж<Schema> Ꮡs, @string tpe, @string format) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Type = append(s.Type, tpe);
    if (format != ""u8) {
        s.Format = format;
    }
    return Ꮡs;
}

internal static ж<Schema> AsNullable⁔(/*this*/ ж<Schema> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Nullable = true;
    return Ꮡs;
}

internal static ж<Schema> CollectionOf⁔(/*this*/ ж<Schema> Ꮡs, Schema itemsʗp) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var items = ref heap(itemsʗp, out var Ꮡitems);

    s.Type = slice<@string>([jsonArray]);
    s.Items = Ꮡ(new SchemaOrArray(Schema: Ꮡitems));
    return Ꮡs;
}

internal static ж<Schema> WithDefault⁔(/*this*/ ж<Schema> Ꮡs, any defaultValue) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Default = defaultValue;
    return Ꮡs;
}

internal static ж<Schema> WithRequired⁔(/*this*/ ж<Schema> Ꮡs, params ꓸꓸꓸstring itemsʗp) {
    var items = itemsʗp.slice();
    ref var s = ref Ꮡs.DerefOrNull();

    s.Required = items;
    return Ꮡs;
}

internal static ж<Schema> AddRequired⁔(/*this*/ ж<Schema> Ꮡs, params ꓸꓸꓸstring itemsʗp) {
    var items = itemsʗp.sslice();
    ref var s = ref Ꮡs.DerefOrNull();

    s.Required = appendꓸꓸꓸ(s.Required, items);
    return Ꮡs;
}

internal static ж<Schema> WithMaxLength⁔(/*this*/ ж<Schema> Ꮡs, int64 maxʗp) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var max = ref heap(maxʗp, out var Ꮡmax);

    s.MaxLength = Ꮡmax;
    return Ꮡs;
}

internal static ж<Schema> WithMinLength⁔(/*this*/ ж<Schema> Ꮡs, int64 minʗp) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var min = ref heap(minʗp, out var Ꮡmin);

    s.MinLength = Ꮡmin;
    return Ꮡs;
}

internal static ж<Schema> WithPattern⁔(/*this*/ ж<Schema> Ꮡs, @string pattern) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Pattern = pattern;
    return Ꮡs;
}

internal static ж<Schema> WithMultipleOf⁔(/*this*/ ж<Schema> Ꮡs, float64 numberʗp) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var number = ref heap(numberʗp, out var Ꮡnumber);

    s.MultipleOf = Ꮡnumber;
    return Ꮡs;
}

internal static ж<Schema> WithMaximum⁔(/*this*/ ж<Schema> Ꮡs, float64 maxʗp, bool exclusive) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var max = ref heap(maxʗp, out var Ꮡmax);

    s.Maximum = Ꮡmax;
    s.ExclusiveMaximum = exclusive;
    return Ꮡs;
}

internal static ж<Schema> WithMinimum⁔(/*this*/ ж<Schema> Ꮡs, float64 minʗp, bool exclusive) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var min = ref heap(minʗp, out var Ꮡmin);

    s.Minimum = Ꮡmin;
    s.ExclusiveMinimum = exclusive;
    return Ꮡs;
}

internal static ж<Schema> WithEnum⁔(/*this*/ ж<Schema> Ꮡs, params ꓸꓸꓸany valuesʗp) {
    var values = valuesʗp.sslice();
    ref var s = ref Ꮡs.DerefOrNull();

    s.Enum = appendꓸꓸꓸ(slice<any>([]), values);
    return Ꮡs;
}

internal static ж<Schema> WithMaxItems⁔(/*this*/ ж<Schema> Ꮡs, int64 sizeʗp) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var size = ref heap(sizeʗp, out var Ꮡsize);

    s.MaxItems = Ꮡsize;
    return Ꮡs;
}

internal static ж<Schema> WithMinItems⁔(/*this*/ ж<Schema> Ꮡs, int64 sizeʗp) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var size = ref heap(sizeʗp, out var Ꮡsize);

    s.MinItems = Ꮡsize;
    return Ꮡs;
}

internal static ж<Schema> UniqueValues⁔(/*this*/ ж<Schema> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.UniqueItems = true;
    return Ꮡs;
}

internal static ж<Schema> AllowDuplicates⁔(/*this*/ ж<Schema> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.UniqueItems = false;
    return Ꮡs;
}

internal static ж<Schema> AddToAllOf⁔(/*this*/ ж<Schema> Ꮡs, params ꓸꓸꓸSchema schemasʗp) {
    var schemas = schemasʗp.sslice();
    ref var s = ref Ꮡs.DerefOrNull();

    s.AllOf = appendꓸꓸꓸ(s.AllOf, schemas);
    return Ꮡs;
}

internal static ж<Schema> WithDiscriminator⁔(/*this*/ ж<Schema> Ꮡs, @string discriminator) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Discriminator = discriminator;
    return Ꮡs;
}

internal static ж<Schema> AsReadOnly⁔(/*this*/ ж<Schema> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.ReadOnly = true;
    return Ꮡs;
}

internal static ж<Schema> AsWritable⁔(/*this*/ ж<Schema> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.ReadOnly = false;
    return Ꮡs;
}

internal static ж<Schema> WithExample⁔(/*this*/ ж<Schema> Ꮡs, any example) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.Example = example;
    return Ꮡs;
}

internal static ж<Schema> WithExternalDocs⁔(/*this*/ ж<Schema> Ꮡs, @string description, @string url) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (description == ""u8 && url == ""u8) {
        s.ExternalDocs = default;
        return Ꮡs;
    }

    if (s.ExternalDocs == nil) {
        s.ExternalDocs = Ꮡ(new ExternalDocumentation());
    }
    s.ExternalDocs.Description = description;
    s.ExternalDocs.URL = url;
    return Ꮡs;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Schema s) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(s);
    }
    var (b1, err) = json.Marshal(s.SchemaProps);
    if (err != nil) {
        return (default, fmt.Errorf("schema props %v"u8, err));
    }
    (var b2, err) = json.Marshal(s.VendorExtensible);
    if (err != nil) {
        return (default, fmt.Errorf("vendor props %v"u8, err));
    }
    (var b3, err) = s.Ref.MarshalJSON();
    if (err != nil) {
        return (default, fmt.Errorf("ref prop %v"u8, err));
    }
    (var b4, err) = s.ΔSchema.MarshalJSON();
    if (err != nil) {
        return (default, fmt.Errorf("schema prop %v"u8, err));
    }
    (var b5, err) = json.Marshal(s.SwaggerSchemaProps);
    if (err != nil) {
        return (default, fmt.Errorf("common validations %v"u8, err));
    }
    slice<byte> b6 = default;
    if (s.ExtraProps != nil) {
        var (jj, errΔ1) = json.Marshal(s.ExtraProps);
        if (errΔ1 != nil) {
            return (default, fmt.Errorf("extra props %v"u8, errΔ1));
        }
        b6 = jj;
    }
    return (swag.ConcatJSON(b1, b2, b3, b4, b5, b6), default);
}

internal partial struct MarshalJSONTo_ArbitraryKeysᴛ1 /*map[@string, any]*/;

internal partial struct MarshalJSONTo_xᴛ8 /*dyn*/ {
    public MarshalJSONTo_ArbitraryKeysᴛ1 ArbitraryKeys; /*`json:",inline"`*/
    public schemaPropsOmitZero SchemaProps; /*`json:",inline"`*/
    public swaggerSchemaPropsOmitZero SwaggerSchemaProps; /*`json:",inline"`*/
    public @string Schema; /*`json:"$schema,omitempty"`*/
    public @string Ref; /*`json:"$ref,omitempty"`*/
}

internal static error MarshalJSONTo⁔(/*this*/ Schema s, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ8 x = new();
    x.ArbitraryKeys = new map<@string, any>(len(s.Extensions) + len(s.ExtraProps));
    foreach (var (k, v) in s.Extensions) {
        if (@internal.IsExtensionKey(k)) {
            x.ArbitraryKeys[k] = v;
        }
    }
    foreach (var (k, v) in s.ExtraProps) {
        x.ArbitraryKeys[k] = v;
    }
    x.SchemaProps = (schemaPropsOmitZero)s.SchemaProps;
    x.SwaggerSchemaProps = (swaggerSchemaPropsOmitZero)s.SwaggerSchemaProps;
    x.Ref = s.Ref.ΔRef.String();
    x.Schema = (@string)s.ΔSchema;
    return jsonv2.MarshalEncode(enc, x);
}

internal partial struct UnmarshalJSON_props /*dyn*/ {
    /*embed*/ public SchemaProps SchemaProps;
    /*embed*/ public SwaggerSchemaProps SwaggerSchemaProps;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Schema> Ꮡs, slice<byte> data) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡs.OrTypedNil());
    }

    ref var props = ref heap<UnmarshalJSON_props>(new UnmarshalJSON_props(), out var Ꮡprops);
    {
        var err = json.Unmarshal(data, Ꮡprops); if (err != nil) {
            return err;
        }
    }

    ref var sch = ref heap<Schema>(new Schema(
        SchemaProps: props.SchemaProps,
        SwaggerSchemaProps: props.SwaggerSchemaProps
    ), out var Ꮡsch);

    ref var d = ref heap<map<@string, any>>(out var Ꮡd);
    {
        var err = json.Unmarshal(data, Ꮡd); if (err != nil) {
            return err;
        }
    }

    _ = Ꮡsch.of(Schema.ᏑRef).fromMap(d);
    _ = sch.ΔSchema.fromMap(d);

    delete(d, "$ref"u8);
    delete(d, "$schema"u8);
    foreach (var (_, pn) in range(swag.DefaultJSONNameProvider.GetJSONNames(Ꮡs.OrTypedNil()))) {
        delete(d, pn);
    }

    foreach (var (k, vv) in d) {
        @string lk = strings.ToLower(k);
        if (strings.HasPrefix(lk, "x-")) {
            if (sch.Extensions == nil) {
                sch.Extensions = new map<@string, any>{};
            }
            sch.Extensions[k] = vv;
            continue;
        }
        if (sch.ExtraProps == nil) {
            sch.ExtraProps = new map<@string, any>{};
        }
        sch.ExtraProps[k] = vv;
    }

    s = sch;

    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ7 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public SchemaProps SchemaProps;
    /*embed*/ public SwaggerSchemaProps SwaggerSchemaProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<Schema> Ꮡs, ж<jsontext.Decoder> dec) {
    ref var s = ref Ꮡs.DerefOrNull();

    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ7(), out var Ꮡx);
    {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
            return err;
        }
    }

    {
        var err = Ꮡx.of(UnmarshalJSONFrom_xᴛ7.ᏑRef).fromMap(x.Extensions); if (err != nil) {
            return err;
        }
    }

    {
        var err = x.Schema.fromMap(x.Extensions); if (err != nil) {
            return err;
        }
    }

    delete(x.Extensions, "$ref"u8);
    delete(x.Extensions, "$schema"u8);

    foreach (var (_, pn) in range(swag.DefaultJSONNameProvider.GetJSONNames(Ꮡs.OrTypedNil()))) {
        delete(x.Extensions, pn);
    }
    if (len(x.Extensions) == 0) {
        x.Extensions = default;
    }

    s.ExtraProps = x.Extensions.sanitizeWithExtra();
    s.Extensions = @internal.SanitizeExtensions(x.Extensions);
    s.SchemaProps = x.SchemaProps;
    s.SwaggerSchemaProps = x.SwaggerSchemaProps;
    return default;
}

} // end spec_package
