/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.kube_openapi.pkg.util;

using fmt = fmt_package;
using sort = sort_package;
using strings = strings_package;

partial class proto_package {

public static readonly @string Integer = "integer"u8;
public static readonly @string Number = "number"u8;
public static readonly @string String = "string"u8;
public static readonly @string Boolean = "boolean"u8;
internal static readonly @string Δarray = "array"u8;
internal static readonly @string @object = "object"u8;

partial interface Models {
    Schema LookupModel(@string _);
    slice<@string> ListModels();
}

partial interface SchemaVisitor {
    void VisitArray(ж<Array> _);
    void VisitMap(ж<Map> _);
    void VisitPrimitive(ж<Primitive> _);
    void VisitKind(ж<Kind> _);
    void VisitReference(Reference _);
}

partial interface SchemaVisitorArbitrary :
    SchemaVisitor
{
    void VisitArbitrary(ж<Arbitrary> _);
}

partial interface Schema {
    void Accept(SchemaVisitor _);
    @string GetName();
    ж<Path> GetPath();
    @string GetDescription();
    any GetDefault();
    map<@string, any> GetExtensions();
}

partial struct Path {
    internal ж<Path> parent;
    internal @string key;
}

public static Path NewPath(@string key) {
    return new Path(key: key);
}

internal static slice<@string> Get⁔(/*this*/ ж<Path> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil) {
        return [];
    }
    if (p.key == ""u8) {
        return p.parent.Get();
    }
    return append(p.parent.Get(), p.key);
}

internal static nint Len⁔(/*this*/ ж<Path> Ꮡp) {
    return len(Ꮡp.Get());
}

internal static @string String⁔(/*this*/ ж<Path> Ꮡp) {
    return strings.Join(Ꮡp.Get(), "");
}

internal static Path ArrayPath⁔(/*this*/ ж<Path> Ꮡp, nint i) {
    return new Path(
        parent: Ꮡp,
        key: fmt.Sprintf("[%d]"u8, i)
    );
}

internal static Path FieldPath⁔(/*this*/ ж<Path> Ꮡp, @string field) {
    return new Path(
        parent: Ꮡp,
        key: fmt.Sprintf(".%s"u8, field)
    );
}

partial struct BaseSchema {
    public @string Description;
    public map<@string, any> Extensions;
    public any Default;
    public Path Path;
}

internal static @string GetDescription⁔(/*this*/ ref BaseSchema b) {
    return b.Description;
}

internal static map<@string, any> GetExtensions⁔(/*this*/ ref BaseSchema b) {
    return b.Extensions;
}

internal static any GetDefault⁔(/*this*/ ref BaseSchema b) {
    return b.Default;
}

internal static ж<Path> GetPath⁔(/*this*/ ж<BaseSchema> Ꮡb) {
    return Ꮡb.ᏑPath;
}

partial struct Array {
    /*embed*/ public BaseSchema BaseSchema;
    public Schema SubType;
}

internal static Schema _ᴛ3ʗ = new ArrayжSchema(Ꮡ(new Array()));

internal static partial void Accept⁔(/*this*/ ж<Array> Ꮡa, SchemaVisitor v) {
    v.VisitArray(Ꮡa);
}

internal static partial @string GetName⁔(/*this*/ ref Array a) {
    return fmt.Sprintf("Array of %s"u8, a.SubType.GetName());
}

partial struct Kind {
    /*embed*/ public BaseSchema BaseSchema;
    public slice<@string> RequiredFields;
    public map<@string, Schema> Fields;
    public slice<@string> FieldOrder;
}

internal static Schema _ᴛ4ʗ = new KindжSchema(Ꮡ(new Kind()));

internal static partial void Accept⁔(/*this*/ ж<Kind> Ꮡk, SchemaVisitor v) {
    v.VisitKind(Ꮡk);
}

internal static @string GetName⁔(/*this*/ ref Kind k) {
    var properties = slice<@string>([]);
    foreach (var (key, _) in k.Fields) {
        properties = append(properties, key);
    }
    return fmt.Sprintf("Kind(%v)"u8, properties);
}

internal static bool IsRequired⁔(/*this*/ ref Kind k, @string field) {
    foreach (var (_, f) in range(k.RequiredFields)) {
        if (f == field) {
            return true;
        }
    }
    return false;
}

internal static slice<@string> Keys⁔(/*this*/ ref Kind k) {
    var keys = new slice<@string>(0);
    foreach (var (key, _) in k.Fields) {
        keys = append(keys, key);
    }
    sort.Strings(keys);
    return keys;
}

partial struct Map {
    /*embed*/ public BaseSchema BaseSchema;
    public Schema SubType;
}

internal static Schema _ᴛ5ʗ = new MapжSchema(Ꮡ(new Map()));

internal static partial void Accept⁔(/*this*/ ж<Map> Ꮡm, SchemaVisitor v) {
    v.VisitMap(Ꮡm);
}

internal static partial @string GetName⁔(/*this*/ ref Map m) {
    return fmt.Sprintf("Map of %s"u8, m.SubType.GetName());
}

partial struct Primitive {
    /*embed*/ public BaseSchema BaseSchema;
    public @string Type;
    public @string Format;
}

internal static Schema _ᴛ6ʗ = new PrimitiveжSchema(Ꮡ(new Primitive()));

internal static partial void Accept⁔(/*this*/ ж<Primitive> Ꮡp, SchemaVisitor v) {
    v.VisitPrimitive(Ꮡp);
}

internal static @string GetName⁔(/*this*/ ref Primitive p) {
    if (p.Format == ""u8) {
        return p.Type;
    }
    return fmt.Sprintf("%s (%s)"u8, p.Type, p.Format);
}

partial struct Arbitrary {
    /*embed*/ public BaseSchema BaseSchema;
}

internal static Schema _ᴛ7ʗ = new ArbitraryжSchema(Ꮡ(new Arbitrary()));

internal static partial void Accept⁔(/*this*/ ж<Arbitrary> Ꮡa, SchemaVisitor v) {
    var (visitor, ok) = v._<SchemaVisitorArbitrary>(ᐧ); if (ok) {
        visitor.VisitArbitrary(Ꮡa);
    }
}

internal static @string GetName⁔(/*this*/ ref Arbitrary a) {
    return "Arbitrary value (primitive, object or array)";
}

partial interface Reference :
    Schema
{
    @string Reference();
    Schema SubSchema();
}

} // end proto_package
