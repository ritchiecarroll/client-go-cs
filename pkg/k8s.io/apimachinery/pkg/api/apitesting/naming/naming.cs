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

namespace go.k8s.io.apimachinery.pkg.api.apitesting;

using json = encoding.json_package;
using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using errors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;

partial class naming_package {

internal static reflect.Type marshalerType = reflect.TypeOf((ж<json.Marshaler>)nil).Elem();
internal static reflect.Type unmarshalerType = reflect.TypeOf((ж<json.Unmarshaler>)nil).Elem();

public static error VerifyGroupNames(ж<runtime.Scheme> Ꮡscheme, sets.String legacyUnsuffixedGroups) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var errs = slice<error>([]);
    foreach (var (_, gv) in range(scheme.PrioritizedVersionsAllGroups())) {
        if (!strings.HasSuffix(gv.Group, ".k8s.io") && !legacyUnsuffixedGroups.Has(gv.Group)) {
            errs = append(errs, fmt.Errorf("group %s does not have the standard kubernetes API group suffix of .k8s.io"u8, gv.Group));
        }
    }
    return errors.NewAggregate(errs);
}

public static error VerifyTagNaming(ж<runtime.Scheme> Ꮡscheme, map<reflect.Type, bool> typesAllowedTags, map<reflect.Type, @string> allowedNonstandardJSONNames) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var errs = slice<error>([]);
    foreach (var (gvk, knownType) in scheme.AllKnownTypes()) {
        error err = default;
        if (gvk.Version == runtime.APIVersionInternal) {
            err = errors.NewAggregate(ensureNoTags(gvk, knownType, default, typesAllowedTags));
        } else {
            err = errors.NewAggregate(ensureTags(gvk, knownType, default, allowedNonstandardJSONNames));
        }
        if (err != nil) {
            errs = append(errs, err);
        }
    }
    return errors.NewAggregate(errs);
}

internal static slice<error> ensureNoTags(schema.GroupVersionKind gvk, reflect.Type tp, slice<reflect.Type> parents, map<reflect.Type, bool> typesAllowedTags) {
    var errs = slice<error>([]);
    var (_, ok) = typesAllowedTags[tp, ꟷ]; if (ok) {
        return errs;
    }

    if (containsType(parents, tp)) {
        return default;
    }
    parents = append(parents, tp);

    switch (tp.Kind()) {
    case var ᴛ when ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.Pointer: {
        errs = appendꓸꓸꓸ(errs, ensureNoTags(gvk, tp.Elem(), parents, typesAllowedTags));
        break;
    }
    case var ᴛ when ᴛ == reflect.String || ᴛ == reflect.Bool || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr || ᴛ == reflect.Interface: {
        break;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        for (nint i = 0; i < tp.NumField(); i++) {
            var f = tp.Field(i);
            if (f.PkgPath != ""u8) {
                continue;
            }
            var (_, jsonTagExists) = f.Tag.Lookup("json");
            @string protoTag = f.Tag.Get("protobuf");
            if (jsonTagExists || len(protoTag) > 0) {
                errs = append(errs, fmt.Errorf("internal types should not have json or protobuf tags. %#v has tag on field %v: %v.\n%s"u8, gvk, f.Name, f.Tag, fmtParentString(parents)));
            }

            errs = appendꓸꓸꓸ(errs, ensureNoTags(gvk, f.Type, parents, typesAllowedTags));
        }
        break;
    }
    default: {
        errs = append(errs, fmt.Errorf("unexpected type %v in %#v.\n%s"u8, tp.Kind(), gvk, fmtParentString(parents)));
        break;
    }}

    return errs;
}

internal static slice<error> ensureTags(schema.GroupVersionKind gvk, reflect.Type tp, slice<reflect.Type> parents, map<reflect.Type, @string> allowedNonstandardJSONNames) {
    var errs = slice<error>([]);
    if (tp.Implements(marshalerType) && (tp.Implements(unmarshalerType) || reflect.PointerTo(tp).Implements(unmarshalerType))) {
        return errs;
    }

    if (containsType(parents, tp)) {
        return default;
    }
    parents = append(parents, tp);

    switch (tp.Kind()) {
    case var ᴛ when ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.Pointer: {
        errs = appendꓸꓸꓸ(errs, ensureTags(gvk, tp.Elem(), parents, allowedNonstandardJSONNames));
        break;
    }
    case var ᴛ when ᴛ == reflect.String || ᴛ == reflect.Bool || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr || ᴛ == reflect.Interface: {
        break;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        for (nint i = 0; i < tp.NumField(); i++) {
            var f = tp.Field(i);
            var (jsonTag, jsonTagExists) = f.Tag.Lookup("json");
            if (len(jsonTag) == 0) {
                if (f.Anonymous && jsonTagExists) {
                } else {
                    errs = append(errs, fmt.Errorf("external types should have json tags. %#v tags on field %v are: %s.\n%s"u8, gvk, f.Name, f.Tag, fmtParentString(parents)));
                }
            }

            @string jsonTagName = strings.Split(jsonTag, ",")[0];
            if (len(jsonTagName) > 0 && (jsonTagName[0] < 'a' || jsonTagName[0] > 'z') && jsonTagName != "-"u8 && allowedNonstandardJSONNames[tp] != jsonTagName) {
                errs = append(errs, fmt.Errorf("external types should have json names starting with lowercase letter. %#v has json tag on field %v with name %s.\n%s"u8, gvk, f.Name, jsonTagName, fmtParentString(parents)));
            }

            errs = appendꓸꓸꓸ(errs, ensureTags(gvk, f.Type, parents, allowedNonstandardJSONNames));
        }
        break;
    }
    default: {
        errs = append(errs, fmt.Errorf("unexpected type %v in %#v.\n%s"u8, tp.Kind(), gvk, fmtParentString(parents)));
        break;
    }}

    return errs;
}

internal static @string fmtParentString(slice<reflect.Type> parents) {
    @string str = "Type parents:\n";
    foreach (var (i, tp) in range(parents)) {
        str += fmt.Sprintf("%s%v\n"u8, strings.Repeat(" ", i), tp);
    }
    return str;
}

internal static bool containsType(slice<reflect.Type> s, reflect.Type t) {
    foreach (var (_, u) in range(s)) {
        if (AreEqual(t, u)) {
            return true;
        }
    }
    return false;
}

} // end naming_package
