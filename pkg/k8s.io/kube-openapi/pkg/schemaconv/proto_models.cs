/*
Copyright 2022 The Kubernetes Authors.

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

using errors = errors_package;
using path = path_package;
using strings = strings_package;
using proto = global::go.k8s.io.kube_openapi.pkg.util.proto_package;
using schema = sigs.k8s.io.structured_merge_diff.v6.schema_package;
using global::go.k8s.io.kube_openapi.pkg.util;
using sigs.k8s.io.structured_merge_diff.v6;

partial class schemaconv_package {

public static (ж<schema.Schema>, error) ToSchema(proto.Models models) {
    return ToSchemaWithPreserveUnknownFields(models, false);
}

public static (ж<schema.Schema>, error) ToSchemaWithPreserveUnknownFields(proto.Models models, bool preserveUnknownFields) {
    var c = new convert(
        preserveUnknownFields: preserveUnknownFields,
        output: Ꮡ(new schema.Schema())
    );
    foreach (var (_, name) in range(models.ListModels())) {
        var model = models.LookupModel(name);

        ref var a = ref heap(new schema.Atom(), out var Ꮡa);
        var c2 = c.push(name, Ꮡa);
        model.Accept(new convertжSchemaVisitor(c2));
        c.pop(c2);

        c.insertTypeDef(name, a);
    }

    if (len(c.errorMessages) > 0) {
        return (default, errors.New(strings.Join(c.errorMessages, "\n")));
    }

    c.addCommonTypes();
    return (c.output, default);
}

internal static partial schema.TypeRef makeRef⁔(/*this*/ ref convert c, proto.Schema model, bool preserveUnknownFields) {
    ref var tr = ref heap(new schema.TypeRef(), out var Ꮡtr);
    var (r, ok) = model._<ж<proto.Ref>>(ᐧ); if (ok) {
        if (r.Reference() == "io.k8s.apimachinery.pkg.runtime.RawExtension"u8) {
            return new schema.TypeRef(
                NamedType: ᏑuntypedName
            );
        }
        ref var n = ref heap<@string>(out var Ꮡn);
        (_, n) = path.Split(r.Reference());
        tr.NamedType = Ꮡn;

        ref var mapRelationship = ref heap<schema.ElementRelationship>(out var ᏑmapRelationship);
        (mapRelationship, var err) = getMapElementRelationship(model.GetExtensions());

        if (err != nil) {
            c.reportError("%v", err);
        }

        if (len(mapRelationship) > 0) {
            tr.ElementRelationship = ᏑmapRelationship;
        }
    } else {
        var c2 = c.push("inlined in "u8 + c.currentName, Ꮡtr.ᏑInlined);
        c2.preserveUnknownFields = preserveUnknownFields;
        model.Accept(new convertжSchemaVisitor(c2));
        c.pop(c2);

        if (tr == (new schema.TypeRef())) {
            tr.NamedType = ᏑuntypedName;
        }
    }
    return tr;
}

internal static void VisitKind⁔(/*this*/ ref convert c, ж<proto.Kind> Ꮡk) {
    ref var k = ref Ꮡk.DerefOrNull();

    var preserveUnknownFields = c.preserveUnknownFields;
    var (p, ok) = Ꮡk.of(proto.Kind.ᏑBaseSchema).GetExtensions()["x-kubernetes-preserve-unknown-fields", ꟷ]; if (ok && AreEqual(p, true)) {
        preserveUnknownFields = true;
    }

    var a = c.top();
    a.Map = Ꮡ(new schema.Map());
    foreach (var (_, name) in range(k.FieldOrder)) {
        var member = k.Fields[name];
        var tr = c.makeRef(member, preserveUnknownFields);
        var evalᴛ1 = member.GetDefault();
        a.Map.Fields = append(a.Map.Fields, new schema.StructField(
            Name: name,
            Type: tr,
            Default: evalᴛ1
        ));
    }

    var (unions, err) = makeUnions(Ꮡk.of(proto.Kind.ᏑBaseSchema).GetExtensions());
    if (err != nil) {
        c.reportError("%v", err);
        return;
    }
    a.Map.Unions = unions;

    if (preserveUnknownFields) {
        a.Map.ElementType = new schema.TypeRef(
            NamedType: ᏑdeducedName
        );
    }

    var evalᴛ2 = Ꮡk.of(proto.Kind.ᏑBaseSchema).GetExtensions();

    var (ᴛ1, ᴛ2) = getMapElementRelationship(evalᴛ2);
    (a.Map.ElementRelationship, err) = (ᴛ1, ᴛ2);
    if (err != nil) {
        c.reportError("%v", err);
    }
}

internal static void VisitArray⁔(/*this*/ ref convert c, ж<proto.Array> Ꮡa) {
    ref var a = ref Ꮡa.DerefOrNull();

    ref var relationship = ref heap<schema.ElementRelationship>(out var Ꮡrelationship);
    (relationship, var mapKeys, var err) = getListElementRelationship(Ꮡa.of(proto.Array.ᏑBaseSchema).GetExtensions());
    if (err != nil) {
        c.reportError("%v", err);
    }

    var atom = c.top();
    atom.List = Ꮡ(new schema.List(
        ElementType: c.makeRef(a.SubType, c.preserveUnknownFields),
        ElementRelationship: relationship,
        Keys: mapKeys
    ));
}

internal static void VisitMap⁔(/*this*/ ref convert c, ж<proto.Map> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    ref var relationship = ref heap<schema.ElementRelationship>(out var Ꮡrelationship);
    (relationship, var err) = getMapElementRelationship(Ꮡm.of(proto.Map.ᏑBaseSchema).GetExtensions());
    if (err != nil) {
        c.reportError("%v", err);
    }

    var a = c.top();
    a.Map = Ꮡ(new schema.Map(
        ElementType: c.makeRef(m.SubType, c.preserveUnknownFields),
        ElementRelationship: relationship
    ));
}

internal static void VisitPrimitive⁔(/*this*/ ref convert c, ж<proto.Primitive> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var a = c.top();
    if (c.currentName == quantityResource) {
        a.Scalar = ptr((schema.Scalar)(@string)untypedˢ);
    } else {
        a.Value = convertPrimitive(p.Type, p.Format);
    }
}

internal static void VisitArbitrary⁔(/*this*/ ref convert c, ж<proto.Arbitrary> a) {
    c.top().Value = deducedDef.Atom;
}

internal static void VisitReference⁔(/*this*/ ref convert c, proto.Reference _) {
}

} // end schemaconv_package
