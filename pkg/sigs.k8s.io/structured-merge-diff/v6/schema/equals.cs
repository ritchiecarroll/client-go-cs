/*
Copyright 2019 The Kubernetes Authors.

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

using reflect = reflect_package;

partial class schema_package {

internal static bool ΔEquals⁔(/*this*/ ж<Schema> Ꮡa, ж<Schema> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }

    if (len(a.Types) != len(b.Types)) {
        return false;
    }
    foreach (var i in range(len(a.Types))) {
        if (!Ꮡ(a.Types, i).ΔEquals(Ꮡ(b.Types, i))) {
            return false;
        }
    }
    return true;
}

internal static bool ΔEquals⁔(/*this*/ ж<TypeRef> Ꮡa, ж<TypeRef> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }
    if ((a.NamedType == nil) != (b.NamedType == nil)) {
        return false;
    }
    if (a.NamedType != nil) {
        if (a.NamedType.Value != b.NamedType.Value) {
            return false;
        }
    }
    if (a.ElementRelationship != b.ElementRelationship) {
        return false;
    }
    if (a.Nullable != b.Nullable) {
        return false;
    }
    return Ꮡa.ᏑInlined.ΔEquals(Ꮡb.ᏑInlined);
}

internal static bool ΔEquals⁔(/*this*/ ж<TypeDef> Ꮡa, ж<TypeDef> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }
    if (a.Name != b.Name) {
        return false;
    }
    return Ꮡa.ᏑAtom.ΔEquals(Ꮡb.ᏑAtom);
}

internal static bool ΔEquals⁔(/*this*/ ж<Atom> Ꮡa, ж<Atom> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }
    if ((a.Scalar == nil) != (b.Scalar == nil)) {
        return false;
    }
    if ((a.List == nil) != (b.List == nil)) {
        return false;
    }
    if ((a.Map == nil) != (b.Map == nil)) {
        return false;
    }
    switch (ᐧ) {
    case {} when a.Scalar != nil: {
        return a.Scalar.Value == b.Scalar.Value;
    }
    case {} when a.List != nil: {
        return a.List.ΔEquals(b.List);
    }
    case {} when a.Map != nil: {
        return a.Map.ΔEquals(b.Map);
    }}

    return true;
}

internal static bool ΔEquals⁔(/*this*/ ж<Map> Ꮡa, ж<Map> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }
    if (!Ꮡa.ᏑElementType.ΔEquals(Ꮡb.ᏑElementType)) {
        return false;
    }
    if (a.ElementRelationship != b.ElementRelationship) {
        return false;
    }
    if (len(a.Fields) != len(b.Fields)) {
        return false;
    }
    foreach (var i in range(len(a.Fields))) {
        if (!Ꮡ(a.Fields, i).ΔEquals(Ꮡ(b.Fields, i))) {
            return false;
        }
    }
    if (len(a.Unions) != len(b.Unions)) {
        return false;
    }
    foreach (var i in range(len(a.Unions))) {
        if (!Ꮡ(a.Unions, i).ΔEquals(Ꮡ(b.Unions, i))) {
            return false;
        }
    }
    return true;
}

internal static bool ΔEquals⁔(/*this*/ ж<Union> Ꮡa, ж<Union> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }
    if ((a.Discriminator == nil) != (b.Discriminator == nil)) {
        return false;
    }
    if (a.Discriminator != nil) {
        if (a.Discriminator.Value != b.Discriminator.Value) {
            return false;
        }
    }
    if (a.DeduceInvalidDiscriminator != b.DeduceInvalidDiscriminator) {
        return false;
    }
    if (len(a.Fields) != len(b.Fields)) {
        return false;
    }
    foreach (var i in range(len(a.Fields))) {
        if (!Ꮡ(a.Fields, i).ΔEquals(Ꮡ(b.Fields, i))) {
            return false;
        }
    }
    return true;
}

internal static bool ΔEquals⁔(/*this*/ ж<UnionField> Ꮡa, ж<UnionField> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }
    if (a.FieldName != b.FieldName) {
        return false;
    }
    if (a.DiscriminatorValue != b.DiscriminatorValue) {
        return false;
    }
    return true;
}

internal static bool ΔEquals⁔(/*this*/ ж<StructField> Ꮡa, ж<StructField> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }
    if (a.Name != b.Name) {
        return false;
    }
    if (!reflect.DeepEqual(a.Default, b.Default)) {
        return false;
    }
    return Ꮡa.ᏑType.ΔEquals(Ꮡb.ᏑType);
}

internal static bool ΔEquals⁔(/*this*/ ж<List> Ꮡa, ж<List> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == nil || Ꮡb == nil) {
        return Ꮡa == nil && Ꮡb == nil;
    }
    if (!Ꮡa.ᏑElementType.ΔEquals(Ꮡb.ᏑElementType)) {
        return false;
    }
    if (a.ElementRelationship != b.ElementRelationship) {
        return false;
    }
    if (len(a.Keys) != len(b.Keys)) {
        return false;
    }
    foreach (var i in range(len(a.Keys))) {
        if (a.Keys[i] != b.Keys[i]) {
            return false;
        }
    }
    return true;
}

} // end schema_package
