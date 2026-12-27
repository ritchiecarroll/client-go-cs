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

using errors = errors_package;
using fmt = fmt_package;
using strings = strings_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;
using ꓸꓸꓸany = variadic<any>;

partial class typed_package {

partial struct ValidationError {
    public @string Path;
    public @string ErrorMessage;
}

internal static @string Error⁔(/*this*/ ValidationError ve) {
    if (len(ve.Path) == 0) {
        return ve.ErrorMessage;
    }
    return fmt.Sprintf("%s: %v"u8, ve.Path, ve.ErrorMessage);
}

partial struct ValidationErrors /*[]ValidationError*/;

internal static @string Error⁔(/*this*/ ValidationErrors errs) {
    if (len(errs) == 1) {
        return errs[0].Error();
    }
    var messages = slice<@string>(["errors:"]);
    foreach (var (_, e) in range<ValidationError>(errs)) {
        messages = append(messages, "  "u8 + e.Error());
    }
    return strings.Join(messages, "\n");
}

internal static ValidationErrors WithPath⁔(/*this*/ ValidationErrors errs, @string p) {
    foreach (var i in range(len(errs))) {
        errs[i].Path = p;
    }
    return errs;
}

internal static ValidationErrors WithPrefix⁔(/*this*/ ValidationErrors errs, @string prefix) {
    foreach (var i in range(len(errs))) {
        errs[i].Path = prefix + errs[i].Path;
    }
    return errs;
}

internal static ValidationErrors WithLazyPrefix⁔(/*this*/ ValidationErrors errs, Func<@string> fn) {
    if (len(errs) == 0) {
        return errs;
    }
    @string prefix = "";
    if (fn != nil) {
        prefix = fn();
    }
    foreach (var i in range(len(errs))) {
        errs[i].Path = prefix + errs[i].Path;
    }
    return errs;
}

internal static ValidationErrors errorf(@string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    return new ValidationErrors(new ValidationError[]{new(
        ErrorMessage: fmt.Sprintf(format, args.ꓸꓸꓸ)
    )
    }.slice());
}

partial interface atomHandler {
    ValidationErrors doScalar(ж<schema.Scalar> _);
    ValidationErrors doList(ж<schema.List> _);
    ValidationErrors doMap(ж<schema.Map> _);
}

internal static ValidationErrors resolveSchema(ж<schema.Schema> s, schema.TypeRef tr, value.Value v, atomHandler ah) {
    var (a, ok) = s.Resolve(tr);
    if (!ok) {
        @string typeName = "inlined type";
        if (tr.NamedType != nil) {
            typeName = tr.NamedType.Value;
        }
        return errorf("schema error: no type found matching: %v", typeName);
    }

    a = deduceAtom(a, v);
    return handleAtom(a, tr, ah);
}

internal static schema.Atom deduceAtom(schema.Atom atom, value.Value val) {
    switch (ᐧ) {
    case {} when val == nil: {
        break;
    }
    case {} when (val.IsFloat()) || (val.IsInt()) || (val.IsString()) || (val.IsBool()): {
        if (atom.Scalar != nil) {
            return new schema.Atom(Scalar: atom.Scalar);
        }
        break;
    }
    case {} when val.IsList(): {
        if (atom.List != nil) {
            return new schema.Atom(List: atom.List);
        }
        break;
    }
    case {} when val.IsMap(): {
        if (atom.Map != nil) {
            return new schema.Atom(Map: atom.Map);
        }
        break;
    }}

    return atom;
}

internal static ValidationErrors handleAtom(schema.Atom a, schema.TypeRef tr, atomHandler ah) {
    switch (ᐧ) {
    case {} when a.Map != nil: {
        return ah.doMap(a.Map);
    }
    case {} when a.Scalar != nil: {
        return ah.doScalar(a.Scalar);
    }
    case {} when a.List != nil: {
        return ah.doList(a.List);
    }}

    @string name = "inlined";
    if (tr.NamedType != nil) {
        name = "named type: "u8 + tr.NamedType.Value;
    }

    return errorf("schema error: invalid atom: %v", name);
}

internal static partial (value.List, error) listValue(value.Allocator a, value.Value val) {
    if (val.IsNull()) {
        return (default, default);
    }
    if (!val.IsList()) {
        return (default, fmt.Errorf("expected list, got %v"u8, val));
    }
    return (val.AsListUsing(a), default);
}

internal static partial (value.Map, error) mapValue(value.Allocator a, value.Value val) {
    if (val == nil) {
        return (default, fmt.Errorf("expected map, got nil"u8));
    }
    if (val.IsNull()) {
        return (default, default);
    }
    if (!val.IsMap()) {
        return (default, fmt.Errorf("expected map, got %v"u8, val));
    }
    return (val.AsMapUsing(a), default);
}

internal static (any, error) getAssociativeKeyDefault(ж<schema.Schema> s, ref schema.List list, @string fieldName) {
    var (atom, ok) = s.Resolve(list.ElementType);
    if (!ok) {
        return (default, errors.New("invalid elementType for list"));
    }
    if (atom.Map == nil) {
        return (default, errors.New("associative list may not have non-map types"));
    }
    var (field, _) = atom.Map.FindField(fieldName);
    return (field.Default, default);
}

internal static (fieldpath.PathElement, error) keyedAssociativeListItemToPathElement(value.Allocator a, ж<schema.Schema> s, ref schema.List list, value.Value child) { GoFrame ᒐ = default; try {
    var pe = new fieldpath.PathElement();
    if (child.IsNull()) {
        return (pe, errors.New("associative list with keys may not have a null element"));
    }
    if (!child.IsMap()) {
        return (pe, errors.New("associative list with keys may not have non-map elements"));
    }
    ref var keyMap = ref heap<value.FieldList>(new value.FieldList(new value.Field[]{}.slice()), out var ᏑkeyMap);
    var m = child.AsMapUsing(a);
    defer(a.Free, m, ref ᒐ);
    foreach (var (_, fieldName) in range(list.Keys)) {
        var (val, ok) = m.Get(fieldName); if (ok) {
            keyMap = append(keyMap, new value.Field(Name: fieldName, Value: val));
        } else if (getAssociativeKeyDefault(s, ref list, fieldName) is var (def, err) && err != nil) {
            return (pe, fmt.Errorf("couldn't find default value for %v: %v"u8, fieldName, err));
        } else if (def != nil) {
            var evalᴛ1 = value.NewValueInterface(def);
            keyMap = append(keyMap, new value.Field(Name: fieldName, Value: evalᴛ1));
        } else {
        }
    }

    if (len(list.Keys) > 0 && len(keyMap) == 0) {
        return (pe, fmt.Errorf("associative list with keys has an element that omits all key fields %q (and doesn't have default values for any key fields)"u8, list.Keys));
    }

    keyMap.Sort();
    pe.Key = ᏑkeyMap;
    return (pe, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (fieldpath.PathElement, error) setItemToPathElement(value.Value childʗp) {
    ref var child = ref heap(childʗp, out var Ꮡchild);

    var pe = new fieldpath.PathElement();
    switch (ᐧ) {
    case {} when child.IsMap(): {
        return (pe, errors.New("associative list without keys has an element that's a map type"));
    }
    case {} when child.IsList(): {
        return (pe, errors.New("not supported: associative list with lists as elements"));
    }
    case {} when child.IsNull(): {
        return (pe, errors.New("associative list without keys has an element that's an explicit null"));
    }
    default: {
        pe.Value = Ꮡchild;
        return (pe, default);
    }}

}

internal static (fieldpath.PathElement, error) listItemToPathElement(value.Allocator a, ж<schema.Schema> s, ref schema.List list, value.Value child) {
    if (list.ElementRelationship != schema.Associative) {
        return (new fieldpath.PathElement(), errors.New("invalid indexing of non-associative list"));
    }

    if (len(list.Keys) > 0) {
        return keyedAssociativeListItemToPathElement(a, s, ref list, child);
    }

    return setItemToPathElement(child);
}

} // end typed_package
