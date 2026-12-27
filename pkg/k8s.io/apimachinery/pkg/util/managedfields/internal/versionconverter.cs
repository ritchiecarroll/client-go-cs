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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using fmt = fmt_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using merge = sigs.k8s.io.structured_merge_diff.v6.merge_package;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using sigs.k8s.io.structured_merge_diff.v6;

partial class internal_package {

partial struct versionConverter {
    internal TypeConverter typeConverter;
    internal runtime.ObjectConvertor objectConvertor;
    internal Func<schema.GroupVersion, schema.GroupVersion> hubGetter;
}

internal static merge.Converter _ᴛ13ʗ = new versionConverterжConverter(Ꮡ(new versionConverter()));

internal static merge.Converter newVersionConverter(TypeConverter t, runtime.ObjectConvertor o, schema.GroupVersion h) {
        var hʗ1 = h;
    return new versionConverterжConverter(Ꮡ(new versionConverter(
        typeConverter: t,
        objectConvertor: o,
        hubGetter: [GoFunc("newVersionConverter.func1")] (schema.GroupVersion from) => new schema.GroupVersion(
                Group: from.Group,
                Version: hʗ1.Version
            )
    )));
}

internal static merge.Converter newCRDVersionConverter(TypeConverter t, runtime.ObjectConvertor o, schema.GroupVersion h) {
        var hʗ1 = h;
    return new versionConverterжConverter(Ꮡ(new versionConverter(
        typeConverter: t,
        objectConvertor: o,
        hubGetter: [GoFunc("newCRDVersionConverter.func1")] (schema.GroupVersion from) => hʗ1
    )));
}

internal static partial (ж<typed.TypedValue>, error) Convert⁔(/*this*/ ref versionConverter v, ж<typed.TypedValue> @object, fieldpath.APIVersion version) {
    var (groupVersion, err) = schema.ParseGroupVersion((@string)version);
    if (err != nil) {
        return (@object, err);
    }

    var (typedVersion, ok) = GroupVersionOfTypedValue(@object); if (ok && typedVersion == groupVersion) {
        return (@object, default);
    }

    (var objectToConvert, err) = v.typeConverter.TypedToObject(@object);
    if (err != nil) {
        return (@object, err);
    }
    var fromVersion = objectToConvert.GetObjectKind().GroupVersionKind().GroupVersion();

    var evalᴛ1 = v.hubGetter(fromVersion);
    (var internalObject, err) = v.objectConvertor.ConvertToVersion(objectToConvert, new schema_GroupVersionᴠGroupVersioner(evalᴛ1));
    if (err != nil) {
        return (@object, err);
    }

    (var convertedObject, err) = v.objectConvertor.ConvertToVersion(internalObject, new schema_GroupVersionᴠGroupVersioner(groupVersion));
    if (err != nil) {
        return (@object, err);
    }

    return v.typeConverter.ObjectToTyped(convertedObject);
}

internal static bool IsMissingVersionError⁔(/*this*/ ref versionConverter v, error err) {
    return runtime.IsNotRegisteredError(err) || isNoCorrespondingTypeError(err);
}

partial struct noCorrespondingTypeErr {
    internal schema.GroupVersionKind gvk;
}

public static error NewNoCorrespondingTypeError(schema.GroupVersionKind gvk) {
    return new noCorrespondingTypeErrжerror(Ꮡ(new noCorrespondingTypeErr(gvk: gvk)));
}

internal static @string Error⁔(/*this*/ ref noCorrespondingTypeErr k) {
    return fmt.Sprintf("no corresponding type for %v"u8, k.gvk);
}

internal static bool isNoCorrespondingTypeError(error err) {
    if (err == nil) {
        return false;
    }
    var (_, ok) = err._<ж<noCorrespondingTypeErr>>(ᐧ);
    return ok;
}

} // end internal_package
