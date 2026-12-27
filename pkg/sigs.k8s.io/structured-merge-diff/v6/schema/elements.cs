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

using sync = sync_package;
using atomic = go.sync.atomic_package;
using go.sync;

partial class schema_package {

partial struct Schema {
    public slice<TypeDef> Types; /*`yaml:"types,omitempty"`*/
    internal sync.Once once;
    internal atomic.Pointer<map<@string, TypeDef>> m;
    internal sync.Mutex @lock;
    internal map<TypeRef, Atom> resolvedTypes;
}

partial struct TypeSpecifier {
    public TypeRef Type; /*`yaml:"type,omitempty"`*/
    public Schema Schema; /*`yaml:"schema,omitempty"`*/
}

partial struct TypeDef {
    public @string Name; /*`yaml:"name,omitempty"`*/
    /*embed*/ public Atom Atom; /*`yaml:"atom,omitempty,inline"`*/
}

partial struct TypeRef {
    public ж<@string> NamedType; /*`yaml:"namedType,omitempty"`*/
    public Atom Inlined; /*`yaml:",inline,omitempty"`*/
    public ж<ElementRelationship> ElementRelationship; /*`yaml:"elementRelationship,omitempty"`*/
    public bool Nullable; /*`yaml:"nullable,omitempty"`*/
}

partial struct Atom {
    /*embed*/ public ж<Scalar> Scalar; /*`yaml:"scalar,omitempty"`*/
    /*embed*/ public ж<List> List; /*`yaml:"list,omitempty"`*/
    /*embed*/ public ж<Map> Map; /*`yaml:"map,omitempty"`*/
}

partial struct Scalar /*@string*/;

public static readonly Scalar Numeric = "numeric"u8;
public static readonly Scalar String = "string"u8;
public static readonly Scalar Boolean = "boolean"u8;
public static readonly Scalar Untyped = "untyped"u8;

partial struct ElementRelationship /*@string*/;

public static readonly ElementRelationship Associative = "associative"u8;
public static readonly ElementRelationship Atomic = "atomic"u8;
public static readonly ElementRelationship Separable = "separable"u8;

partial struct Map {
    public slice<StructField> Fields; /*`yaml:"fields,omitempty"`*/
    public slice<Union> Unions; /*`yaml:"unions,omitempty"`*/
    public TypeRef ElementType; /*`yaml:"elementType,omitempty"`*/
    public ElementRelationship ElementRelationship; /*`yaml:"elementRelationship,omitempty"`*/
    internal sync.Once once;
    internal atomic.Pointer<map<@string, StructField>> m;
}

internal static (StructField, bool) FindField⁔(/*this*/ ж<Map> Ꮡm, @string name) {
    Ꮡm.Ꮡonce.Do([GoFunc("(*Map).FindField.func1")] () => {
        ref var mm = ref heap<map<@string, StructField>>(new map<@string, StructField>(len(Ꮡm.Value.Fields)), out var Ꮡmm);
        foreach (var (_, field) in range(Ꮡm.Value.Fields)) {
            mm[field.Name] = field;
        }
        Ꮡm.Ꮡm.Store(Ꮡmm);
    });
    var (sf, ok) = (Ꮡm.Ꮡm.Load().ValueSlot)[name, ꟷ];
    return (sf, ok);
}

internal static void CopyInto⁔(/*this*/ ж<Map> Ꮡm, ж<Map> Ꮡdst) {
    ref var m = ref Ꮡm.DerefOrNull();
    ref var dst = ref Ꮡdst.DerefOrNull();

    if (Ꮡdst == nil) {
        return;
    }

    dst.Fields = m.Fields;
    dst.ElementType = m.ElementType;
    dst.Unions = m.Unions;
    dst.ElementRelationship = m.ElementRelationship;

    var mm = Ꮡm.Ꮡm.Load();
    if (mm != nil) {
        dst.once = new sync.Once();
        var mmʗ1 = mm;
        Ꮡdst.Ꮡonce.Do([GoFunc("(*Map).CopyInto.func1")] () => {
            Ꮡdst.Ꮡm.Store(mmʗ1);
        });
    }
}

partial struct UnionField {
    public @string FieldName; /*`yaml:"fieldName"`*/
    public @string DiscriminatorValue; /*`yaml:"discriminatorValue"`*/
}

partial struct Union {
    public ж<@string> Discriminator; /*`yaml:"discriminator,omitempty"`*/
    public bool DeduceInvalidDiscriminator; /*`yaml:"deduceInvalidDiscriminator,omitempty"`*/
    public slice<UnionField> Fields; /*`yaml:"fields,omitempty"`*/
}

partial struct StructField {
    public @string Name; /*`yaml:"name,omitempty"`*/
    public TypeRef Type; /*`yaml:"type,omitempty"`*/
    public any Default; /*`yaml:"default,omitempty"`*/
}

partial struct List {
    public TypeRef ElementType; /*`yaml:"elementType,omitempty"`*/
    public ElementRelationship ElementRelationship; /*`yaml:"elementRelationship,omitempty"`*/
    public slice<@string> Keys; /*`yaml:"keys,omitempty"`*/
}

internal static (TypeDef, bool) FindNamedType⁔(/*this*/ ж<Schema> Ꮡs, @string name) {
    Ꮡs.Ꮡonce.Do([GoFunc("(*Schema).FindNamedType.func1")] () => {
        ref var sm = ref heap<map<@string, TypeDef>>(new map<@string, TypeDef>(len(Ꮡs.Value.Types)), out var Ꮡsm);
        foreach (var (_, tΔ1) in range(Ꮡs.Value.Types)) {
            sm[tΔ1.Name] = tΔ1;
        }
        Ꮡs.Ꮡm.Store(Ꮡsm);
    });
    var (t, ok) = (Ꮡs.Ꮡm.Load().ValueSlot)[name, ꟷ];
    return (t, ok);
}

internal static (Atom, bool) resolveNoOverrides⁔(/*this*/ ж<Schema> Ꮡs, TypeRef tr) {
    var result = new Atom();

    if (tr.NamedType != nil) {
        var (t, ok) = Ꮡs.FindNamedType(tr.NamedType.Value);
        if (!ok) {
            return (new Atom(), false);
        }

        result = t.Atom;
    } else {
        result = tr.Inlined;
    }

    return (result, true);
}

internal static (Atom, bool) Resolve⁔(/*this*/ ж<Schema> Ꮡs, TypeRef tr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    if (tr.ElementRelationship == nil) {
        return Ꮡs.resolveNoOverrides(tr);
    }

    s.@lock.Lock();
    /* defer s.lock.Unlock() */ ᒐd1 = true;

    if (s.resolvedTypes == nil) {
        s.resolvedTypes = new map<TypeRef, Atom>();
    }

    Atom result = new(nil);
    bool exists = default;

    (result, exists) = s.resolvedTypes[tr, ꟷ]; if (!exists) {
        (result, exists) = Ꮡs.resolveNoOverrides(tr); if (exists) {
            switch (ᐧ) {
            case {} when result.Map != nil: {
                ref var mapCopy = ref heap<Map>(new Map(), out var ᏑmapCopy);
                result.Map.CopyInto(ᏑmapCopy);
                mapCopy.ElementRelationship = tr.ElementRelationship.Value;
                result.Map = ᏑmapCopy;
                break;
            }
            case {} when result.List != nil: {
                ref var listCopy = ref heap<List>(result.List.Value, out var ᏑlistCopy);
                listCopy.ElementRelationship = tr.ElementRelationship.Value;
                result.List = ᏑlistCopy;
                break;
            }
            case {} when result.Scalar != nil: {
                return (new Atom(), false);
            }
            default: {
                return (new Atom(), false);
            }}

        } else {
            return (new Atom(), false);
        }

        s.resolvedTypes[tr] = result;
    }

    return (result, true);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void CopyInto⁔(/*this*/ ж<Schema> Ꮡs, ж<Schema> Ꮡdst) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var dst = ref Ꮡdst.DerefOrNull();

    if (Ꮡdst == nil) {
        return;
    }

    dst.Types = s.Types;

    var sm = Ꮡs.Ꮡm.Load();
    if (sm != nil) {
        dst.once = new sync.Once();
        var smʗ1 = sm;
        Ꮡdst.Ꮡonce.Do([GoFunc("(*Schema).CopyInto.func1")] () => {
            Ꮡdst.Ꮡm.Store(smʗ1);
        });
    }
}

} // end schema_package
