/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using fmt = fmt_package;
using yaml = global::go.go.yaml.@in.yaml.v2.yaml_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;
using ꓸꓸꓸValidationOptions = variadic<typed_package.ValidationOptions>;

partial class typed_package {

partial struct YAMLObject /*@string*/;

partial struct Parser {
    public schema.Schema Schema;
}

internal static (ж<Parser>, error) create(YAMLObject s) {
    ref var p = ref heap<Parser>(new Parser(), out var Ꮡp);
    var err = yaml.Unmarshal(slice<byte>((@string)s), Ꮡp.ᏑSchema);
    return (Ꮡp, err);
}

internal static ж<Parser> createOrDie(YAMLObject schema) {
    var (p, err) = create(schema);
    if (err != nil) {
        throw panic(fmt.Errorf("failed to create parser: %v"u8, err));
    }
    return p;
}

internal static ж<Parser> ssParser = createOrDie((YAMLObject)schema.SchemaSchemaYAML);

public static (ж<Parser>, error) NewParser(YAMLObject schema) {
    var (_, err) = ssParser.Type("schema").FromYAML(schema);
    if (err != nil) {
        return (default, fmt.Errorf("unable to validate schema: %v"u8, err));
    }
    (var p, err) = create(schema);
    if (err != nil) {
        return (default, err);
    }
    return (p, default);
}

internal static slice<@string> /*names*/ TypeNames⁔(/*this*/ ref Parser p) {
    slice<@string> names = default;

    foreach (var (_, td) in range(p.Schema.Types)) {
        names = append(names, td.Name);
    }
    return names;
}

internal static ParseableType Type⁔(/*this*/ ж<Parser> Ꮡp, @string nameʗp) {
    ref var name = ref heap(nameʗp, out var Ꮡname);

    return new ParseableType(
        Schema: Ꮡp.ᏑSchema,
        TypeRef: new schema.TypeRef(NamedType: Ꮡname)
    );
}

partial struct ParseableType {
    public schema.TypeRef TypeRef;
    public ж<schema.Schema> Schema;
}

internal static bool IsValid⁔(/*this*/ ParseableType p) {
    var (_, ok) = p.Schema.Resolve(p.TypeRef);
    return ok;
}

internal static (ж<TypedValue>, error) FromYAML⁔(/*this*/ ParseableType p, YAMLObject @object, params ꓸꓸꓸValidationOptions optsʗp) {
    var opts = optsʗp;

    ref var v = ref heap<any>(out var Ꮡv);
    var err = yaml.Unmarshal(slice<byte>((@string)@object), Ꮡv);
    if (err != nil) {
        return (default, err);
    }
    return AsTyped(value.NewValueInterface(v), p.Schema, p.TypeRef, opts.ꓸꓸꓸ);
}

internal static (ж<TypedValue>, error) FromUnstructured⁔(/*this*/ ParseableType p, any @in, params ꓸꓸꓸValidationOptions optsʗp) {
    var opts = optsʗp;

    return AsTyped(value.NewValueInterface(@in), p.Schema, p.TypeRef, opts.ꓸꓸꓸ);
}

internal static (ж<TypedValue>, error) FromStructured⁔(/*this*/ ParseableType p, any @in, params ꓸꓸꓸValidationOptions optsʗp) {
    var opts = optsʗp;

    var (v, err) = value.NewValueReflect(@in);
    if (err != nil) {
        return (default, fmt.Errorf("error creating struct value reflector: %v"u8, err));
    }
    return AsTyped(v, p.Schema, p.TypeRef, opts.ꓸꓸꓸ);
}

public static readonly ж<ParseableType> ᏑDeducedParseableType = new StaticBox<ParseableType>(createOrDie((YAMLObject)(@string)"""
types:
- name: __untyped_atomic_
  scalar: untyped
  list:
    elementType:
      namedType: __untyped_atomic_
    elementRelationship: atomic
  map:
    elementType:
      namedType: __untyped_atomic_
    elementRelationship: atomic
- name: __untyped_deduced_
  scalar: untyped
  list:
    elementType:
      namedType: __untyped_atomic_
    elementRelationship: atomic
  map:
    elementType:
      namedType: __untyped_deduced_
    elementRelationship: separable

"""u8.Raw()).Type("__untyped_deduced_"));
public static ref ParseableType DeducedParseableType => ref ((StaticBox<ParseableType>)ᏑDeducedParseableType).ValueSlot;

} // end typed_package
