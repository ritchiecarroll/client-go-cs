/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

using context = context_package;
using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using Δconversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using naming = global::go.k8s.io.apimachinery.pkg.util.naming_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using Δutil = global::go.k8s.io.kube_openapi.pkg.util_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using global::go.k8s.io.kube_openapi.pkg;
using ꓸꓸꓸObject = variadic<runtime_package.Object>;
using ꓸꓸꓸschemaꓸGroupVersion = variadic<global::go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>;
using ꓸꓸꓸstring = variadic<@string>;

partial class runtime_package {

partial struct Scheme {
    internal map<schema.GroupVersionKind, reflect.Type> gvkToType;
    internal map<reflect.Type, slice<schema.GroupVersionKind>> typeToGVK;
    internal map<reflect.Type, schema.GroupVersionKind> unversionedTypes;
    internal map<@string, reflect.Type> unversionedKinds;
    internal map<schema.GroupVersionKind, FieldLabelConversionFunc> fieldLabelConversionFuncs;
    internal map<reflect.Type, Action<any>> defaulterFuncs;
    internal map<reflect.Type, Func<context.Context, operation.Operation, any, any, field.ErrorList>> validationFuncs;
    internal ж<Δconversion.Converter> converter;
    internal map<@string, slice<@string>> versionPriority;
    internal slice<schema.GroupVersion> observedVersions;
    internal @string schemeName;
}

public delegate (@string internalLabel, @string internalValue, error err) FieldLabelConversionFunc(@string label, @string value);

public static ж<Scheme> NewScheme() {
    var s = Ꮡ(new Scheme(
        gvkToType: new map<schema.GroupVersionKind, reflect.Type>{},
        typeToGVK: new map<reflect.Type, slice<schema.GroupVersionKind>>{},
        unversionedTypes: new map<reflect.Type, schema.GroupVersionKind>{},
        unversionedKinds: new map<@string, reflect.Type>{},
        fieldLabelConversionFuncs: new map<schema.GroupVersionKind, FieldLabelConversionFunc>{},
        defaulterFuncs: new map<reflect.Type, Action<any>>{},
        validationFuncs: new map<reflect.Type, Func<context.Context, operation.Operation, any, any, field.ErrorList>>{},
        versionPriority: new map<@string, slice<@string>>{},
        schemeName: naming.GetNameFromCallsite(internalPackages.ꓸꓸꓸ)
    ));
    s.converter = Δconversion.NewConverter(default);

    utilruntime.Must(RegisterEmbeddedConversions(s));
    utilruntime.Must(RegisterStringConversions(s));
    return s;
}

internal static ж<Δconversion.Converter> Converter⁔(/*this*/ ref Scheme s) {
    return s.converter;
}

internal static void AddUnversionedTypes⁔(/*this*/ ref Scheme s, schema.GroupVersion version, params ꓸꓸꓸObject typesʗp) {
    var types = typesʗp.slice();

    s.addObservedVersion(version);
    s.AddKnownTypes(version, types.ꓸꓸꓸ);
    foreach (var (_, obj) in range(types)) {
        var t = reflect.TypeOf(obj).Elem();
        var gvk = version.WithKind(t.Name());
        s.unversionedTypes[t] = gvk;
        var (old, ok) = s.unversionedKinds[gvk.Kind, ꟷ]; if (ok && !AreEqual(t, old)) {
            throw panic(fmt.Sprintf("%v.%v has already been registered as unversioned kind %q - kind name must be unique in scheme %q"u8, old.PkgPath(), old.Name(), gvk, s.schemeName));
        }
        s.unversionedKinds[gvk.Kind] = t;
    }
}

internal static void AddKnownTypes⁔(/*this*/ ref Scheme s, schema.GroupVersion gv, params ꓸꓸꓸObject typesʗp) {
    var types = typesʗp.sslice();

    s.addObservedVersion(gv);
    foreach (var (_, obj) in range(types)) {
        var t = reflect.TypeOf(obj);
        if (t.Kind() != reflect.Pointer) {
            throw panic("All types must be pointers to structs.");
        }
        t = t.Elem();
        s.AddKnownTypeWithName(gv.WithKind(t.Name()), obj);
    }
}

internal static void AddKnownTypeWithName⁔(/*this*/ ref Scheme s, schema.GroupVersionKind gvk, Object obj) {
    s.addObservedVersion(gvk.GroupVersion());
    var t = reflect.TypeOf(obj);
    if (len(gvk.Version) == 0) {
        throw panic(fmt.Sprintf("version is required on all types: %s %v"u8, gvk, t));
    }
    if (t.Kind() != reflect.Pointer) {
        throw panic("All types must be pointers to structs.");
    }
    t = t.Elem();
    if (t.Kind() != reflect.Struct) {
        throw panic("All types must be pointers to structs.");
    }

    var (oldT, found) = s.gvkToType[gvk, ꟷ]; if (found && !AreEqual(oldT, t)) {
        throw panic(fmt.Sprintf("Double registration of different types for %v: old=%v.%v, new=%v.%v in scheme %q"u8, gvk, oldT.PkgPath(), oldT.Name(), t.PkgPath(), t.Name(), s.schemeName));
    }

    s.gvkToType[gvk] = t;

    foreach (var (_, existingGvk) in range(s.typeToGVK[t])) {
        if (existingGvk == gvk) {
            return;
        }
    }
    s.typeToGVK[t] = append(s.typeToGVK[t], gvk);

    {
        var m = reflect.ValueOf(obj).MethodByName("DeepCopyInto"); if (m.IsValid() && m.Type().NumIn() == 1 && m.Type().NumOut() == 0 && AreEqual(m.Type().In(0), reflect.TypeOf(obj))) {
            {
                var err = s.AddGeneratedConversionFunc(obj, obj, [GoFunc("(*Scheme).AddKnownTypeWithName.func1")] (any a, any b, Δconversion.Scope scope) => {
                    reflect.ValueOf(a).MethodByName("DeepCopyInto").Call(slice<reflect.Value>([reflect.ValueOf(b)]));
                    b._<Object>().GetObjectKind().SetGroupVersionKind(new schema.GroupVersionKind());
                    return default;
                }); if (err != nil) {
                    throw panic(err);
                }
            }
        }
    }
}

internal static map<@string, reflect.Type> KnownTypes⁔(/*this*/ ref Scheme s, schema.GroupVersion gv) {
    var types = new map<@string, reflect.Type>();
    foreach (var (gvk, t) in s.gvkToType) {
        if (gv != gvk.GroupVersion()) {
            continue;
        }

        types[gvk.Kind] = t;
    }
    return types;
}

internal static slice<schema.GroupVersion> VersionsForGroupKind⁔(/*this*/ ref Scheme s, schema.GroupKind gk) {
    var availableVersions = slice<schema.GroupVersion>([]);
    foreach (var (gvk, _) in s.gvkToType) {
        if (gk != gvk.GroupKind()) {
            continue;
        }

        availableVersions = append(availableVersions, gvk.GroupVersion());
    }

    var ret = slice<schema.GroupVersion>([]);
    foreach (var (_, version) in range(s.PrioritizedVersionsForGroup(gk.Group))) {
        foreach (var (_, availableVersion) in range(availableVersions)) {
            if (version != availableVersion) {
                continue;
            }
            ret = append(ret, availableVersion);
        }
    }

    return ret;
}

internal static map<schema.GroupVersionKind, reflect.Type> AllKnownTypes⁔(/*this*/ ref Scheme s) {
    return s.gvkToType;
}

internal static partial (slice<schema.GroupVersionKind>, bool, error) ObjectKinds⁔(/*this*/ ref Scheme s, Object obj) {
    var (_, okΔ1) = obj._<Unstructured>(ᐧ); if (okΔ1) {
        var gvk = obj.GetObjectKind().GroupVersionKind();
        if (len(gvk.Kind) == 0) {
            return (default, false, NewMissingKindErr("unstructured object has no kind"));
        }
        if (len(gvk.Version) == 0) {
            return (default, false, NewMissingVersionErr("unstructured object has no version"));
        }
        return (slice<schema.GroupVersionKind>([gvk]), false, default);
    }

    var (v, err) = Δconversion.EnforcePtr(obj);
    if (err != nil) {
        return (default, false, err);
    }
    var t = v.Type();

    var (gvks, ok) = s.typeToGVK[t, ꟷ];
    if (!ok) {
        return (default, false, NewNotRegisteredErrForType(s.schemeName, t));
    }
    var (_, unversionedType) = s.unversionedTypes[t, ꟷ];

    return (gvks, unversionedType, default);
}

internal static bool Recognizes⁔(/*this*/ ref Scheme s, schema.GroupVersionKind gvk) {
    var (_, exists) = s.gvkToType[gvk, ꟷ];
    return exists;
}

internal static (bool, bool) IsUnversioned⁔(/*this*/ ref Scheme s, Object obj) {
    var (v, err) = Δconversion.EnforcePtr(obj);
    if (err != nil) {
        return (false, false);
    }
    var t = v.Type();

    var (_, okΔ1) = s.typeToGVK[t, ꟷ]; if (!okΔ1) {
        return (false, false);
    }
    var (_, ok) = s.unversionedTypes[t, ꟷ];
    return (ok, true);
}

internal static (Object, error) New⁔(/*this*/ ref Scheme s, schema.GroupVersionKind kind) {
    {
        var (t, exists) = s.gvkToType[kind, ꟷ]; if (exists) {
            return (reflect.New(t).Interface()._<Object>(), default);
        }
    }

    {
        var (t, exists) = s.unversionedKinds[kind.Kind, ꟷ]; if (exists) {
            return (reflect.New(t).Interface()._<Object>(), default);
        }
    }
    return (default, NewNotRegisteredErrForKind(s.schemeName, kind));
}

internal static partial error AddIgnoredConversionType⁔(/*this*/ ref Scheme s, any from, any to) {
    return s.converter.RegisterIgnoredConversion(from, to);
}

internal static partial error AddConversionFunc⁔(/*this*/ ref Scheme s, any a, any b, Δconversion.ConversionFunc fn) {
    return s.converter.RegisterUntypedConversionFunc(a, b, fn);
}

internal static partial error AddGeneratedConversionFunc⁔(/*this*/ ref Scheme s, any a, any b, Δconversion.ConversionFunc fn) {
    return s.converter.RegisterGeneratedUntypedConversionFunc(a, b, fn);
}

internal static error AddFieldLabelConversionFunc⁔(/*this*/ ref Scheme s, schema.GroupVersionKind gvk, FieldLabelConversionFunc conversionFunc) {
    s.fieldLabelConversionFuncs[gvk] = conversionFunc;
    return default;
}

internal static void AddTypeDefaultingFunc⁔(/*this*/ ref Scheme s, Object srcType, Action<any> fn) {
    var evalᴛ1 = reflect.TypeOf(srcType);
    s.defaulterFuncs[evalᴛ1] = fn;
}

internal static partial void Default⁔(/*this*/ ref Scheme s, Object src) {
    var evalᴛ1 = reflect.TypeOf(src);
    var (fn, ok) = s.defaulterFuncs[evalᴛ1, ꟷ]; if (ok) {
        fn(src);
    }
}

internal static void AddValidationFunc⁔(/*this*/ ref Scheme s, Object srcType, Func<context.Context, operation.Operation, any, any, field.ErrorList> fn) {
    var evalᴛ1 = reflect.TypeOf(srcType);
    s.validationFuncs[evalᴛ1] = fn;
}

internal static partial field.ErrorList Validate⁔(/*this*/ ref Scheme s, context.Context ctx, map<@string, bool> options, Object @object, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    var evalᴛ1 = reflect.TypeOf(@object);
    var (fn, ok) = s.validationFuncs[evalᴛ1, ꟷ]; if (ok) {
        return fn(ctx, new operation.Operation(Type: operation.Create, Request: new operation.Request(Subresources: subresources), Options: options), @object, default);
    }
    return default;
}

internal static partial field.ErrorList ValidateUpdate⁔(/*this*/ ref Scheme s, context.Context ctx, map<@string, bool> options, Object @object, Object oldObject, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    var evalᴛ1 = reflect.TypeOf(@object);
    var (fn, ok) = s.validationFuncs[evalᴛ1, ꟷ]; if (ok) {
        return fn(ctx, new operation.Operation(Type: operation.Update, Request: new operation.Request(Subresources: subresources), Options: options), @object, oldObject);
    }
    return default;
}

internal static bool HasValidationFunc⁔(/*this*/ ref Scheme s, Object obj) {
    var evalᴛ1 = reflect.TypeOf(obj);
    var (_, ok) = s.validationFuncs[evalᴛ1, ꟷ];
    return ok;
}

internal static error Convert⁔(/*this*/ ref Scheme s, any @in, any @out, any context) {
    var (unstructuredIn, okIn) = @in._<Unstructured>(ᐧ);
    var (unstructuredOut, okOut) = @out._<Unstructured>(ᐧ);
    switch (ᐧ) {
    case {} when okIn && okOut: {
        unstructuredOut.SetUnstructuredContent(unstructuredIn.UnstructuredContent());
        return default;
    }
    case {} when okOut: {
        var (obj, ok) = @in._<Object>(ᐧ);
        if (!ok) {
            return fmt.Errorf("unable to convert object type %T to Unstructured, must be a runtime.Object"u8, @in);
        }
        var (gvks, unversioned, err) = s.ObjectKinds(obj);
        if (err != nil) {
            return err;
        }
        var gvk = gvks[0];

        if (unversioned || gvk.Version != APIVersionInternal) {
            var (contentΔ1, errΔ1) = DefaultUnstructuredConverter.ToUnstructured(@in);
            if (errΔ1 != nil) {
                return errΔ1;
            }
            unstructuredOut.SetUnstructuredContent(contentΔ1);
            unstructuredOut.GetObjectKind().SetGroupVersionKind(gvk);
            return default;
        }

        (var target, ok) = context._<GroupVersioner>(ᐧ);
        if (!ok) {
            return fmt.Errorf("unable to convert the internal object type %T to Unstructured without providing a preferred version to convert to"u8, @in);
        }
        (var versioned, err) = s.UnsafeConvertToVersion(obj, target);
        if (err != nil) {
            return err;
        }
        (var content, err) = DefaultUnstructuredConverter.ToUnstructured(versioned);
        if (err != nil) {
            return err;
        }
        unstructuredOut.SetUnstructuredContent(content);
        return default;
    }
    case {} when okIn: {
        var (typed, err) = s.unstructuredToTyped(unstructuredIn);
        if (err != nil) {
            return err;
        }
        @in = typed;
        break;
    }}

    var meta = s.generateConvertMeta(@in);
    meta.Context = context;
    return s.converter.Convert(@in, @out, meta);
}

internal static partial (@string, @string, error) ConvertFieldLabel⁔(/*this*/ ref Scheme s, schema.GroupVersionKind gvk, @string label, @string value) {
    var (conversionFunc, ok) = s.fieldLabelConversionFuncs[gvk, ꟷ];
    if (!ok) {
        return DefaultMetaV1FieldSelectorConversion(label, value);
    }
    return conversionFunc(label, value);
}

internal static (Object, error) ConvertToVersion⁔(/*this*/ ref Scheme s, Object @in, GroupVersioner target) {
    return s.convertToVersion(true, @in, target);
}

internal static (Object, error) UnsafeConvertToVersion⁔(/*this*/ ref Scheme s, Object @in, GroupVersioner target) {
    return s.convertToVersion(false, @in, target);
}

internal static (Object, error) convertToVersion⁔(/*this*/ ref Scheme s, bool copy, Object @in, GroupVersioner target) {
    reflect.Type t = default;

    var (u, okΔ1) = @in._<Unstructured>(ᐧ); if (okΔ1) {
        var (typed, errΔ1) = s.unstructuredToTyped(u);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }

        @in = typed;
        t = reflect.TypeOf(@in).Elem();
    } else {
        t = reflect.TypeOf(@in);
        if (t.Kind() != reflect.Pointer) {
            return (default, fmt.Errorf("only pointer types may be converted: %v"u8, t));
        }
        t = t.Elem();
        if (t.Kind() != reflect.Struct) {
            return (default, fmt.Errorf("only pointers to struct types may be converted: %v"u8, t));
        }
    }

    var (kinds, ok) = s.typeToGVK[t, ꟷ];
    if (!ok || len(kinds) == 0) {
        return (default, NewNotRegisteredErrForType(s.schemeName, t));
    }

    (var gvk, ok) = target.KindForGroupVersionKinds(kinds);
    if (!ok) {
        var (unversionedKind, okΔ2) = s.unversionedTypes[t, ꟷ]; if (okΔ2) {
            var (gvkΔ1, okΔ3) = target.KindForGroupVersionKinds([unversionedKind]); if (okΔ3) {
                return copyAndSetTargetKind(copy, @in, gvkΔ1);
            }
            return copyAndSetTargetKind(copy, @in, unversionedKind);
        }
        return (default, NewNotRegisteredErrForTarget(s.schemeName, t, target));
    }

    foreach (var (_, kind) in range(kinds)) {
        if (gvk == kind) {
            return copyAndSetTargetKind(copy, @in, gvk);
        }
    }

    {
        var (unversionedKind, okΔ4) = s.unversionedTypes[t, ꟷ]; if (okΔ4) {
            var (gvkΔ2, okΔ5) = target.KindForGroupVersionKinds([unversionedKind]); if (okΔ5) {
                return copyAndSetTargetKind(copy, @in, gvkΔ2);
            }
            return copyAndSetTargetKind(copy, @in, unversionedKind);
        }
    }

    var (@out, err) = s.New(gvk);
    if (err != nil) {
        return (default, err);
    }

    if (copy) {
        @in = @in.DeepCopyObject();
    }

    var meta = s.generateConvertMeta(@in);
    meta.Context = target;
    var errΔ2 = s.converter.Convert(@in, @out, meta); if (errΔ2 != nil) {
        return (default, errΔ2);
    }

    setTargetKind(@out, gvk);
    return (@out, default);
}

internal static partial (Object, error) unstructuredToTyped⁔(/*this*/ ref Scheme s, Unstructured @in) {
    var (gvks, _, err) = s.ObjectKinds(@in);
    if (err != nil) {
        return (default, err);
    }
    (var typed, err) = s.New(gvks[0]);
    if (err != nil) {
        return (default, err);
    }
    var evalᴛ1 = @in.UnstructuredContent();
    var errΔ1 = DefaultUnstructuredConverter.FromUnstructured(evalᴛ1, typed); if (errΔ1 != nil) {
        return (default, fmt.Errorf("unable to convert unstructured object to %v: %v"u8, gvks[0], errΔ1));
    }
    return (typed, default);
}

internal static ж<Δconversion.Meta> generateConvertMeta⁔(/*this*/ ref Scheme s, any @in) {
    var evalᴛ1 = reflect.TypeOf(@in);
    return s.converter.DefaultMeta(evalᴛ1);
}

internal static partial (Object, error) copyAndSetTargetKind(bool copy, Object obj, schema.GroupVersionKind kind) {
    if (copy) {
        obj = obj.DeepCopyObject();
    }
    setTargetKind(obj, kind);
    return (obj, default);
}

internal static partial void setTargetKind(Object obj, schema.GroupVersionKind kind) {
    if (kind.Version == APIVersionInternal) {
        obj.GetObjectKind().SetGroupVersionKind(new schema.GroupVersionKind());
        return;
    }
    obj.GetObjectKind().SetGroupVersionKind(kind);
}

internal static error SetVersionPriority⁔(/*this*/ ref Scheme s, params ꓸꓸꓸschemaꓸGroupVersion versionsʗp) {
    var versions = versionsʗp.sslice();

    var groups = new sets.String(new map<@string, sets.Empty>{});
    var order = slice<@string>([]);
    foreach (var (_, version) in range(versions)) {
        if (len(version.Version) == 0 || version.Version == APIVersionInternal) {
            return fmt.Errorf("internal versions cannot be prioritized: %v"u8, version);
        }

        groups.Insert(version.Group);
        order = append(order, version.Version);
    }
    if (len(groups) != 1) {
        return fmt.Errorf("must register versions for exactly one group: %v"u8, strings.Join(groups.List(), ", "));
    }

    var evalᴛ1 = groups.List();
    s.versionPriority[evalᴛ1[0]] = order;
    return default;
}

internal static slice<schema.GroupVersion> PrioritizedVersionsForGroup⁔(/*this*/ ref Scheme s, @string group) {
    var ret = slice<schema.GroupVersion>([]);
    foreach (var (_, version) in range(s.versionPriority[group])) {
        ret = append(ret, new schema.GroupVersion(Group: group, Version: version));
    }
    foreach (var (_, observedVersion) in range(s.observedVersions)) {
        if (observedVersion.Group != group) {
            continue;
        }
        var found = false;
        foreach (var (_, existing) in range(ret)) {
            if (existing == observedVersion) {
                found = true;
                break;
            }
        }
        if (!found) {
            ret = append(ret, observedVersion);
        }
    }

    return ret;
}

internal static slice<schema.GroupVersion> PrioritizedVersionsAllGroups⁔(/*this*/ ref Scheme s) {
    var ret = slice<schema.GroupVersion>([]);
    foreach (var (group, versions) in s.versionPriority) {
        foreach (var (_, version) in range(versions)) {
            ret = append(ret, new schema.GroupVersion(Group: group, Version: version));
        }
    }
    foreach (var (_, observedVersion) in range(s.observedVersions)) {
        var found = false;
        foreach (var (_, existing) in range(ret)) {
            if (existing == observedVersion) {
                found = true;
                break;
            }
        }
        if (!found) {
            ret = append(ret, observedVersion);
        }
    }
    return ret;
}

internal static slice<schema.GroupVersion> PreferredVersionAllGroups⁔(/*this*/ ref Scheme s) {
    var ret = slice<schema.GroupVersion>([]);
    foreach (var (group, versions) in s.versionPriority) {
        foreach (var (_, version) in range(versions)) {
            ret = append(ret, new schema.GroupVersion(Group: group, Version: version));
            break;
        }
    }
    foreach (var (_, observedVersion) in range(s.observedVersions)) {
        var found = false;
        foreach (var (_, existing) in range(ret)) {
            if (existing.Group == observedVersion.Group) {
                found = true;
                break;
            }
        }
        if (!found) {
            ret = append(ret, observedVersion);
        }
    }

    return ret;
}

internal static bool IsGroupRegistered⁔(/*this*/ ref Scheme s, @string group) {
    foreach (var (_, observedVersion) in range(s.observedVersions)) {
        if (observedVersion.Group == group) {
            return true;
        }
    }
    return false;
}

internal static bool IsVersionRegistered⁔(/*this*/ ref Scheme s, schema.GroupVersion version) {
    foreach (var (_, observedVersion) in range(s.observedVersions)) {
        if (observedVersion == version) {
            return true;
        }
    }

    return false;
}

internal static void addObservedVersion⁔(/*this*/ ref Scheme s, schema.GroupVersion version) {
    if (len(version.Version) == 0 || version.Version == APIVersionInternal) {
        return;
    }
    foreach (var (_, observedVersion) in range(s.observedVersions)) {
        if (observedVersion == version) {
            return;
        }
    }

    s.observedVersions = append(s.observedVersions, version);
}

internal static @string Name⁔(/*this*/ ref Scheme s) {
    return s.schemeName;
}

internal static slice<@string> internalPackages = ["k8s.io/apimachinery/pkg/runtime/scheme.go"];

internal static partial (@string, error) ToOpenAPIDefinitionName⁔(/*this*/ ref Scheme s, schema.GroupVersionKind groupVersionKind) {
    if (groupVersionKind.Version == ""u8) {
        return ("", fmt.Errorf("version is required on all types: %v"u8, groupVersionKind));
    }
    var (example, err) = s.New(groupVersionKind);
    if (err != nil) {
        return ("", err);
    }

    if (example._<Δutil.OpenAPIModelNamer>(out var namer)) {
        return (namer.OpenAPIModelName(), default);
    }

    if (example._<Unstructured>(out _)) {
        if (groupVersionKind.Group == ""u8 || groupVersionKind.Kind == ""u8) {
            return ("", fmt.Errorf("unable to convert GroupVersionKind with empty fields to unstructured type to an OpenAPI definition name: %v"u8, groupVersionKind));
        }
        return (reverseParts(groupVersionKind.Group) + "." + groupVersionKind.Version + "." + groupVersionKind.Kind, default);
    }
    var rtype = reflect.TypeOf(example).Elem();
    @string name = toOpenAPIDefinitionName(rtype.PkgPath() + "."u8 + rtype.Name());
    return (name, default);
}

internal static @string toOpenAPIDefinitionName(@string name) {
    var nameParts = strings.Split(name, "/");
    if (len(nameParts) > 0 && strings.Contains(nameParts[0], ".")) {
        nameParts[0] = reverseParts(nameParts[0]);
    }
    return strings.Join(nameParts, ".");
}

internal static @string reverseParts(@string dotSeparatedName) {
    var parts = strings.Split(dotSeparatedName, ".");
    for ((nint i, nint j) = (0, len(parts) - 1); i < j; (i, j) = (i + 1, j - 1)) {
        (parts[i], parts[j]) = (parts[j], parts[i]);
    }
    return strings.Join(parts, ".");
}

} // end runtime_package
