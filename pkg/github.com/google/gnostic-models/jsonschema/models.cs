// Copyright 2017 Google LLC. All Rights Reserved.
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

namespace go.github.com.google.gnostic_models;

using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using global::go.go.yaml.@in.yaml.v3;

partial class jsonschema_package {

partial struct Schema {
    public ж<@string> ΔSchema;
    public ж<@string> ID;
    public ж<@string> Ref;
    public ж<SchemaNumber> MultipleOf;
    public ж<SchemaNumber> Maximum;
    public ж<bool> ExclusiveMaximum;
    public ж<SchemaNumber> Minimum;
    public ж<bool> ExclusiveMinimum;
    public ж<int64> MaxLength;
    public ж<int64> MinLength;
    public ж<@string> Pattern;
    public ж<SchemaOrBoolean> AdditionalItems;
    public ж<SchemaOrSchemaArray> Items;
    public ж<int64> MaxItems;
    public ж<int64> MinItems;
    public ж<bool> UniqueItems;
    public ж<int64> MaxProperties;
    public ж<int64> MinProperties;
    public ж<slice<@string>> Required;
    public ж<SchemaOrBoolean> AdditionalProperties;
    public ж<slice<ж<NamedSchema>>> Properties;
    public ж<slice<ж<NamedSchema>>> PatternProperties;
    public ж<slice<ж<NamedSchemaOrStringArray>>> Dependencies;
    public ж<slice<SchemaEnumValue>> Enumeration;
    public ж<StringOrStringArray> Type;
    public ж<slice<ж<Schema>>> AllOf;
    public ж<slice<ж<Schema>>> AnyOf;
    public ж<slice<ж<Schema>>> OneOf;
    public ж<Schema> Not;
    public ж<slice<ж<NamedSchema>>> Definitions;
    public ж<@string> Title;
    public ж<@string> Description;
    public ж<yaml.Node> Default;
    public ж<@string> Format;
}

partial struct SchemaNumber {
    public ж<int64> Integer;
    public ж<float64> Float;
}

public static ж<SchemaNumber> NewSchemaNumberWithInteger(int64 iʗp) {
    ref var i = ref heap(iʗp, out var Ꮡi);

    var result = Ꮡ(new SchemaNumber());
    result.Integer = Ꮡi;
    return result;
}

public static ж<SchemaNumber> NewSchemaNumberWithFloat(float64 fʗp) {
    ref var f = ref heap(fʗp, out var Ꮡf);

    var result = Ꮡ(new SchemaNumber());
    result.Float = Ꮡf;
    return result;
}

partial struct SchemaOrBoolean {
    public ж<Schema> Schema;
    public ж<bool> Boolean;
}

public static ж<SchemaOrBoolean> NewSchemaOrBooleanWithSchema(ж<Schema> s) {
    var result = Ꮡ(new SchemaOrBoolean());
    result.Schema = s;
    return result;
}

public static ж<SchemaOrBoolean> NewSchemaOrBooleanWithBoolean(bool bʗp) {
    ref var b = ref heap(bʗp, out var Ꮡb);

    var result = Ꮡ(new SchemaOrBoolean());
    result.Boolean = Ꮡb;
    return result;
}

partial struct StringOrStringArray {
    public ж<@string> String;
    public ж<slice<@string>> StringArray;
}

public static ж<StringOrStringArray> NewStringOrStringArrayWithString(@string sʗp) {
    ref var s = ref heap(sʗp, out var Ꮡs);

    var result = Ꮡ(new StringOrStringArray());
    result.String = Ꮡs;
    return result;
}

public static ж<StringOrStringArray> NewStringOrStringArrayWithStringArray(slice<@string> aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var result = Ꮡ(new StringOrStringArray());
    result.StringArray = Ꮡa;
    return result;
}

partial struct SchemaOrStringArray {
    public ж<Schema> Schema;
    public ж<slice<@string>> StringArray;
}

partial struct SchemaOrSchemaArray {
    public ж<Schema> Schema;
    public ж<slice<ж<Schema>>> SchemaArray;
}

public static ж<SchemaOrSchemaArray> NewSchemaOrSchemaArrayWithSchema(ж<Schema> s) {
    var result = Ꮡ(new SchemaOrSchemaArray());
    result.Schema = s;
    return result;
}

public static ж<SchemaOrSchemaArray> NewSchemaOrSchemaArrayWithSchemaArray(slice<ж<Schema>> aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var result = Ꮡ(new SchemaOrSchemaArray());
    result.SchemaArray = Ꮡa;
    return result;
}

partial struct SchemaEnumValue {
    public ж<@string> String;
    public ж<bool> Bool;
}

partial struct NamedSchema {
    public @string Name;
    public ж<Schema> Value;
}

public static ж<NamedSchema> NewNamedSchema(@string name, ж<Schema> value) {
    return Ꮡ(new NamedSchema(Name: name, Value: value));
}

partial struct NamedSchemaOrStringArray {
    public @string Name;
    public ж<SchemaOrStringArray> Value;
}

internal static ж<Schema> namedSchemaArrayElementWithName(ж<slice<ж<NamedSchema>>> Ꮡarray, @string name) {
    ref var Δarray = ref Ꮡarray.DerefOrNull();

    if (Ꮡarray == nil) {
        return default;
    }
    foreach (var (_, pair) in range(Δarray)) {
        if (pair.Name == name) {
            return (~pair).Value;
        }
    }
    return default;
}

internal static ж<Schema> PropertyWithName⁔(/*this*/ ref Schema s, @string name) {
    return namedSchemaArrayElementWithName(s.Properties, name);
}

internal static ж<Schema> PatternPropertyWithName⁔(/*this*/ ref Schema s, @string name) {
    return namedSchemaArrayElementWithName(s.PatternProperties, name);
}

internal static ж<Schema> DefinitionWithName⁔(/*this*/ ref Schema s, @string name) {
    return namedSchemaArrayElementWithName(s.Definitions, name);
}

internal static void AddProperty⁔(/*this*/ ref Schema s, @string name, ж<Schema> property) {
    var evalᴛ1 = NewNamedSchema(name, property);
    s.Properties.ValueSlot = append(s.Properties.ValueSlot, evalᴛ1);
}

} // end jsonschema_package
