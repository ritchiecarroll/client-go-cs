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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using fmt = fmt_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using merge = sigs.k8s.io.structured_merge_diff.v6.merge_package;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

partial struct structuredMergeManager {
    internal TypeConverter typeConverter;
    internal runtime.ObjectConvertor objectConverter;
    internal runtime.ObjectDefaulter objectDefaulter;
    internal schema.GroupVersion groupVersion;
    internal schema.GroupVersion hubVersion;
    internal merge.Updater updater;
}

internal static Manager _ᴛ10ʗ = new structuredMergeManagerжManager(Ꮡ(new structuredMergeManager()));

public static (Manager, error) NewStructuredMergeManager(TypeConverter typeConverter, runtime.ObjectConvertor objectConverter, runtime.ObjectDefaulter objectDefaulter, schema.GroupVersion gv, schema.GroupVersion hub, map<fieldpath.APIVersion, fieldpath.Filter> resetFields) {
    if (typeConverter == nil) {
        return (default, fmt.Errorf("typeconverter must not be nil"u8));
    }
    return (new structuredMergeManagerжManager(Ꮡ(new structuredMergeManager(
        typeConverter: typeConverter,
        objectConverter: objectConverter,
        objectDefaulter: objectDefaulter,
        groupVersion: gv,
        hubVersion: hub,
        updater: new merge.Updater(
            Converter: newVersionConverter(typeConverter, objectConverter, hub),
            IgnoreFilter: resetFields
        )
    ))), default);
}

public static (Manager, error err) NewCRDStructuredMergeManager(TypeConverter typeConverter, runtime.ObjectConvertor objectConverter, runtime.ObjectDefaulter objectDefaulter, schema.GroupVersion gv, schema.GroupVersion hub, map<fieldpath.APIVersion, fieldpath.Filter> resetFields) {
    return (new structuredMergeManagerжManager(Ꮡ(new structuredMergeManager(
        typeConverter: typeConverter,
        objectConverter: objectConverter,
        objectDefaulter: objectDefaulter,
        groupVersion: gv,
        hubVersion: hub,
        updater: new merge.Updater(
            Converter: newCRDVersionConverter(typeConverter, objectConverter, hub),
            IgnoreFilter: resetFields
        )
    ))), default);
}

internal static partial @string objectGVKNN(runtime.Object obj) {
    @string name = "<unknown>";
    @string @namespace = "<unknown>";
    var (accessor, err) = meta.Accessor(obj); if (err == nil) {
        name = accessor.GetName();
        @namespace = accessor.GetNamespace();
    }

    return fmt.Sprintf("%v/%v; %v"u8, @namespace, name, obj.GetObjectKind().GroupVersionKind());
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref structuredMergeManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    var (newObjVersioned, err) = f.toVersioned(newObj);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to convert new object (%v) to proper version (%v): %v"u8, objectGVKNN(newObj), f.groupVersion, err));
    }
    (var liveObjVersioned, err) = f.toVersioned(liveObj);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to convert live object (%v) to proper version: %v"u8, objectGVKNN(liveObj), err));
    }
    (var newObjTyped, err) = f.typeConverter.ObjectToTyped(newObjVersioned, typed.AllowDuplicates);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to convert new object (%v) to smd typed: %v"u8, objectGVKNN(newObjVersioned), err));
    }
    (var liveObjTyped, err) = f.typeConverter.ObjectToTyped(liveObjVersioned, typed.AllowDuplicates);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to convert live object (%v) to smd typed: %v"u8, objectGVKNN(liveObjVersioned), err));
    }
    fieldpath.APIVersion apiVersion = (fieldpath.APIVersion)f.groupVersion.String();

    (_, var managedFields, err) = f.updater.Update(liveObjTyped, newObjTyped, apiVersion, managed.Fields(), manager);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to update ManagedFields (%v): %v"u8, objectGVKNN(newObjVersioned), err));
    }
    managed = ManagedInterfaceᴠManaged.ᐧFrom(NewManaged(managedFields, managed.Times()));

    return (newObj, managed, default);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref structuredMergeManager f, runtime.Object liveObj, runtime.Object patchObj, Managed managed, @string manager, bool force) {
    var patchVersion = patchObj.GetObjectKind().GroupVersionKind().GroupVersion(); if (patchVersion != f.groupVersion) {
        return (default, default, new errors.StatusErrorжerror(errors.NewBadRequest(
            fmt.Sprintf("Incorrect version specified in apply patch. "u8 + "Specified patch version: %s, expected: %s"u8,
                patchVersion, f.groupVersion))));
    }

    var (patchObjMeta, err) = meta.Accessor(patchObj);
    if (err != nil) {
        return (default, default, fmt.Errorf("couldn't get accessor: %v"u8, err));
    }
    if (patchObjMeta.GetManagedFields() != nil) {
        return (default, default, new errors.StatusErrorжerror(errors.NewBadRequest("metadata.managedFields must be nil")));
    }

    (var liveObjVersioned, err) = f.toVersioned(liveObj);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to convert live object (%v) to proper version: %v"u8, objectGVKNN(liveObj), err));
    }

    (var patchObjTyped, err) = f.typeConverter.ObjectToTyped(patchObj);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to create typed patch object (%v): %v"u8, objectGVKNN(patchObj), err));
    }

    (var liveObjTyped, err) = f.typeConverter.ObjectToTyped(liveObjVersioned, typed.AllowDuplicates);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to create typed live object (%v): %v"u8, objectGVKNN(liveObjVersioned), err));
    }

    fieldpath.APIVersion apiVersion = (fieldpath.APIVersion)f.groupVersion.String();
    (var newObjTyped, var managedFields, err) = f.updater.Apply(liveObjTyped, patchObjTyped, apiVersion, managed.Fields(), manager, force);
    if (err != nil) {
        return (default, default, err);
    }
    managed = ManagedInterfaceᴠManaged.ᐧFrom(NewManaged(managedFields, managed.Times()));

    if (newObjTyped == nil) {
        return (default, managed, default);
    }

    (var newObj, err) = f.typeConverter.TypedToObject(newObjTyped);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to convert new typed object (%v) to object: %v"u8, objectGVKNN(patchObj), err));
    }

    (var newObjVersioned, err) = f.toVersioned(newObj);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to convert new object (%v) to proper version: %v"u8, objectGVKNN(patchObj), err));
    }
    f.objectDefaulter.Default(newObjVersioned);

    (var newObjUnversioned, err) = f.toUnversioned(newObjVersioned);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to convert to unversioned (%v): %v"u8, objectGVKNN(patchObj), err));
    }
    return (newObjUnversioned, managed, default);
}

internal static partial (runtime.Object, error) toVersioned⁔(/*this*/ ref structuredMergeManager f, runtime.Object obj) {
    return f.objectConverter.ConvertToVersion(obj, new schema_GroupVersionᴠGroupVersioner(f.groupVersion));
}

internal static partial (runtime.Object, error) toUnversioned⁔(/*this*/ ref structuredMergeManager f, runtime.Object obj) {
    return f.objectConverter.ConvertToVersion(obj, new schema_GroupVersionᴠGroupVersioner(f.hubVersion));
}

} // end internal_package
