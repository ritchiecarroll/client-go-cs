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

partial struct Swagger {
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public SwaggerProps SwaggerProps;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Swagger s) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(s);
    }
    var (b1, err) = json.Marshal(s.SwaggerProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(s.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ10 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public SwaggerProps SwaggerProps;
}

internal static error MarshalJSONTo⁔(/*this*/ Swagger s, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ10 x = new(nil);
    x.Extensions = @internal.SanitizeExtensions(s.Extensions);
    x.SwaggerProps = s.SwaggerProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Swagger> Ꮡs, slice<byte> data) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡs.OrTypedNil());
    }
    ref var sw = ref heap(new Swagger(), out var Ꮡsw);
    {
        var err = json.Unmarshal(data, Ꮡsw.ᏑSwaggerProps); if (err != nil) {
            return err;
        }
    }
    {
        var err = json.Unmarshal(data, Ꮡsw.ᏑVendorExtensible); if (err != nil) {
            return err;
        }
    }
    s = sw;
    return default;
}

internal partial struct UnmarshalJSONFrom_xᴛ9 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public SwaggerProps SwaggerProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref Swagger s, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ9(), out var Ꮡx);

    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    s.Extensions = @internal.SanitizeExtensions(x.Extensions);
    s.SwaggerProps = x.SwaggerProps;
    return default;
}

partial struct SwaggerProps {
    public @string ID; /*`json:"id,omitempty"`*/
    public slice<@string> Consumes; /*`json:"consumes,omitempty"`*/
    public slice<@string> Produces; /*`json:"produces,omitempty"`*/
    public slice<@string> Schemes; /*`json:"schemes,omitempty"`*/
    public @string Swagger; /*`json:"swagger,omitempty"`*/
    public ж<Info> Info; /*`json:"info,omitempty"`*/
    public @string Host; /*`json:"host,omitempty"`*/
    public @string BasePath; /*`json:"basePath,omitempty"`*/
    public ж<Paths> Paths; /*`json:"paths"`*/
    public Definitions Definitions; /*`json:"definitions,omitempty"`*/
    public map<@string, Parameter> Parameters; /*`json:"parameters,omitempty"`*/
    public map<@string, Response> Responses; /*`json:"responses,omitempty"`*/
    public SecurityDefinitions SecurityDefinitions; /*`json:"securityDefinitions,omitempty"`*/
    public slice<map<@string, slice<@string>>> Security; /*`json:"security,omitempty"`*/
    public slice<Tag> Tags; /*`json:"tags,omitempty"`*/
    public ж<ExternalDocumentation> ExternalDocs; /*`json:"externalDocs,omitempty"`*/
}

partial struct Dependencies /*map[@string, SchemaOrStringArray]*/;

partial struct SchemaOrBool {
    public bool Allows;
    public ж<Schema> Schema;
}

internal static slice<byte> jsTrue = slice<byte>("true"u8);
internal static slice<byte> jsFalse = slice<byte>("false"u8);

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ SchemaOrBool s) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(s);
    }
    if (s.Schema != nil) {
        return json.Marshal(s.Schema.OrTypedNil());
    }

    if (s.Schema == nil && !s.Allows) {
        return (jsFalse, default);
    }
    return (jsTrue, default);
}

internal static error MarshalJSONTo⁔(/*this*/ SchemaOrBool s, ж<jsontext.Encoder> enc) {
    if (s.Schema != nil) {
        return jsonv2.MarshalEncode(enc, s.Schema.OrTypedNil());
    }

    if (s.Schema == nil && !s.Allows) {
        return enc.WriteToken(jsontext.False);
    }
    return enc.WriteToken(jsontext.True);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<SchemaOrBool> Ꮡs, slice<byte> data) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡs.OrTypedNil());
    }

    ref var nw = ref heap(new SchemaOrBool(), out var Ꮡnw);
    if (len(data) > 0 && data[0] == '{') {
        ref var sch = ref heap(new Schema(), out var Ꮡsch);
        var err = json.Unmarshal(data, Ꮡsch); if (err != nil) {
            return err;
        }
        nw.Schema = Ꮡsch;
        nw.Allows = true;
    } else {
        json.Unmarshal(data, Ꮡnw.ᏑAllows);
    }
    s = nw;
    return default;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<SchemaOrBool> Ꮡs, ж<jsontext.Decoder> dec) {
    ref var s = ref Ꮡs.DerefOrNull();

    var k = dec.PeekKind();
    switch (k) {
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'{'): {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡs.ᏑSchema);
        if (err != nil) {
            return err;
        }
        s.Allows = true;
        return default;
    }
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'t') || ᴛ == (jsontext.Kind)((rune)'f'): {
        var err = jsonv2.UnmarshalDecode(dec, Ꮡs.ᏑAllows);
        if (err != nil) {
            return err;
        }
        return default;
    }
    default: {
        return fmt.Errorf("expected object or bool, not '%v'"u8, k.String());
    }}

}

partial struct SchemaOrStringArray {
    public ж<Schema> Schema;
    public slice<@string> Property;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ SchemaOrStringArray s) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(s);
    }
    if (len(s.Property) > 0) {
        return json.Marshal(s.Property);
    }
    if (s.Schema != nil) {
        return json.Marshal(s.Schema.OrTypedNil());
    }
    return (slice<byte>("null"u8), default);
}

internal static error MarshalJSONTo⁔(/*this*/ SchemaOrStringArray s, ж<jsontext.Encoder> enc) {
    if (len(s.Property) > 0) {
        return jsonv2.MarshalEncode(enc, s.Property);
    }
    if (s.Schema != nil) {
        return jsonv2.MarshalEncode(enc, s.Schema.OrTypedNil());
    }
    return enc.WriteToken(jsontext.Null);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<SchemaOrStringArray> Ꮡs, slice<byte> data) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡs.OrTypedNil());
    }

    byte first = default;
    if (len(data) > 1) {
        first = data[0];
    }
    ref var nw = ref heap(new SchemaOrStringArray(), out var Ꮡnw);
    if (first == '{') {
        ref var sch = ref heap(new Schema(), out var Ꮡsch);
        var err = json.Unmarshal(data, Ꮡsch); if (err != nil) {
            return err;
        }
        nw.Schema = Ꮡsch;
    }
    if (first == '[') {
        var err = json.Unmarshal(data, Ꮡnw.ᏑProperty); if (err != nil) {
            return err;
        }
    }
    s = nw;
    return default;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<SchemaOrStringArray> Ꮡs, ж<jsontext.Decoder> dec) {
    switch (dec.PeekKind()) {
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'{'): {
        return jsonv2.UnmarshalDecode(dec, Ꮡs.ᏑSchema);
    }
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'['): {
        return jsonv2.UnmarshalDecode(dec, Ꮡs.ᏑProperty);
    }
    default: {
        var (_, err) = dec.ReadValue();
        return err;
    }}

}

partial struct Definitions /*map[@string, Schema]*/;

partial struct SecurityDefinitions /*map[@string, ж<SecurityScheme>]*/;

partial struct StringOrArray /*[]@string*/;

internal static bool Contains⁔(/*this*/ StringOrArray s, @string value) {
    foreach (var (_, str) in range<@string>(s)) {
        if (str == value) {
            return true;
        }
    }
    return false;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<StringOrArray> Ꮡs, slice<byte> data) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡs.OrTypedNil());
    }

    byte first = default;
    if (len(data) > 1) {
        first = data[0];
    }

    if (first == '[') {
        ref var parsed = ref heap<slice<@string>>(out var Ꮡparsed);
        var err = json.Unmarshal(data, Ꮡparsed); if (err != nil) {
            return err;
        }
        s = (StringOrArray)parsed;
        return default;
    }

    ref var single = ref heap<any>(out var Ꮡsingle);
    {
        var err = json.Unmarshal(data, Ꮡsingle); if (err != nil) {
            return err;
        }
    }
    if (single == nil) {
        return default;
    }
    switch (single.type()) {
    case @string v: {
        s = (StringOrArray)slice<@string>([v]);
        return default;
    }
    default: {
        var v = single;
        return fmt.Errorf("only string or array is allowed, not %T"u8, single);
    }}
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<StringOrArray> Ꮡs, ж<jsontext.Decoder> dec) {
    ref var s = ref Ꮡs.DerefOrNull();

    var k = dec.PeekKind();
    switch (k) {
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'['): {
        s = new StringOrArray(new @string[]{}.slice());
        return jsonv2.UnmarshalDecode(dec, Ꮡs.of(StringOrArray.Ꮡm_value).OrTypedNil());
    }
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'"'): {
        s = new StringOrArray(new @string[]{""}.slice());
        return jsonv2.UnmarshalDecode(dec, Ꮡ((s), 0));
    }
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'n'): {
        (_, _) = dec.ReadToken();
        return default;
    }
    default: {
        return fmt.Errorf("expected string or array, not '%v'"u8, k.String());
    }}

}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ StringOrArray s) {
    if (len(s) == 1) {
        return json.Marshal((((slice<@string>)s))[0]);
    }
    return json.Marshal((slice<@string>)s);
}

partial struct SchemaOrArray {
    public ж<Schema> Schema;
    public slice<Schema> Schemas;
}

internal static nint Len⁔(/*this*/ SchemaOrArray s) {
    if (s.Schema != nil) {
        return 1;
    }
    return len(s.Schemas);
}

internal static bool ContainsType⁔(/*this*/ ref SchemaOrArray s, @string name) {
    if (s.Schema != nil) {
        return s.Schema.Type != nil && s.Schema.Type.Contains(name);
    }
    return false;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ SchemaOrArray s) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(s);
    }
    if (s.Schemas != nil) {
        return json.Marshal(s.Schemas);
    }
    return json.Marshal(s.Schema.OrTypedNil());
}

internal static error MarshalJSONTo⁔(/*this*/ SchemaOrArray s, ж<jsontext.Encoder> enc) {
    if (s.Schemas != nil) {
        return jsonv2.MarshalEncode(enc, s.Schemas);
    }
    return jsonv2.MarshalEncode(enc, s.Schema.OrTypedNil());
}

internal static error UnmarshalJSON⁔(/*this*/ ж<SchemaOrArray> Ꮡs, slice<byte> data) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡs.OrTypedNil());
    }

    ref var nw = ref heap(new SchemaOrArray(), out var Ꮡnw);
    byte first = default;
    if (len(data) > 1) {
        first = data[0];
    }
    if (first == '{') {
        ref var sch = ref heap(new Schema(), out var Ꮡsch);
        var err = json.Unmarshal(data, Ꮡsch); if (err != nil) {
            return err;
        }
        nw.Schema = Ꮡsch;
    }
    if (first == '[') {
        var err = json.Unmarshal(data, Ꮡnw.ᏑSchemas); if (err != nil) {
            return err;
        }
    }
    s = nw;
    return default;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ж<SchemaOrArray> Ꮡs, ж<jsontext.Decoder> dec) {
    switch (dec.PeekKind()) {
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'{'): {
        return jsonv2.UnmarshalDecode(dec, Ꮡs.ᏑSchema);
    }
    case var ᴛ when ᴛ == (jsontext.Kind)((rune)'['): {
        return jsonv2.UnmarshalDecode(dec, Ꮡs.ᏑSchemas);
    }
    default: {
        var (_, err) = dec.ReadValue();
        return err;
    }}

}

} // end spec_package
