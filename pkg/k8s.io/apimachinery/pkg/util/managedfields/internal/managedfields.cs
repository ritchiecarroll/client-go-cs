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

using json = encoding.json_package;
using fmt = fmt_package;
using sort = sort_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

partial interface ManagedInterface {
    fieldpath.ManagedFields Fields();
    map<@string, ж<metav1.Time>> Times();
}

partial struct managedStruct {
    internal fieldpath.ManagedFields fields;
    internal map<@string, ж<metav1.Time>> times;
}

internal static ManagedInterface _ᴛ5ʗ = new managedStructжManagedInterface(Ꮡ(new managedStruct()));

internal static fieldpath.ManagedFields Fields⁔(/*this*/ ref managedStruct m) {
    return m.fields;
}

internal static map<@string, ж<metav1.Time>> Times⁔(/*this*/ ref managedStruct m) {
    return m.times;
}

public static ManagedInterface NewEmptyManaged() {
    return NewManaged(new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{}), new map<@string, ж<metav1.Time>>{});
}

public static ManagedInterface NewManaged(fieldpath.ManagedFields f, map<@string, ж<metav1.Time>> t) {
    return new managedStructжManagedInterface(Ꮡ(new managedStruct(
        fields: f,
        times: t
    )));
}

public static partial void RemoveObjectManagedFields(runtime.Object obj) {
    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        throw panic(fmt.Sprintf("couldn't get accessor: %v"u8, err));
    }
    accessor.SetManagedFields(default);
}

public static partial error EncodeObjectManagedFields(runtime.Object obj, ManagedInterface managed) {
    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        throw panic(fmt.Sprintf("couldn't get accessor: %v"u8, err));
    }

    (var encodedManagedFields, err) = encodeManagedFields(managed);
    if (err != nil) {
        return fmt.Errorf("failed to convert back managed fields to API: %v"u8, err);
    }
    accessor.SetManagedFields(encodedManagedFields);

    return default;
}

public static (ManagedInterface, error) DecodeManagedFields(slice<metav1.ManagedFieldsEntry> encodedManagedFields) {
    ref var managed = ref heap<managedStruct>(new managedStruct(), out var Ꮡmanaged);
    managed.fields = new fieldpath.ManagedFields(len(encodedManagedFields));
    managed.times = new map<@string, ж<metav1.Time>>(len(encodedManagedFields));

    foreach (var (i, vᴛ1) in range(encodedManagedFields)) {
        ref var encodedVersionedSet = ref heap(new metav1.ManagedFieldsEntry(), out var ᏑencodedVersionedSet);
        encodedVersionedSet = vᴛ1;

        var exprᴛ1 = encodedVersionedSet.Operation;
        switch (ᐧ) {
        case {} when exprᴛ1 == metav1.ManagedFieldsOperationApply || exprᴛ1 == metav1.ManagedFieldsOperationUpdate: {
            break;
        }
        default: {
            return (default, fmt.Errorf("operation must be `Apply` or `Update`"u8));
        }}

        if (len(encodedVersionedSet.APIVersion) < 1) {
            return (default, fmt.Errorf("apiVersion must not be empty"u8));
        }
        var exprᴛ2 = encodedVersionedSet.FieldsType;
        switch (ᐧ) {
        case {} when exprᴛ2 == "FieldsV1"u8: {
            break;
        }
        case {} when exprᴛ2 == ""u8: {
            return (default, fmt.Errorf("missing fieldsType in managed fields entry %d"u8, i));
        }
        default: {
            return (default, fmt.Errorf("invalid fieldsType %q in managed fields entry %d"u8, encodedVersionedSet.FieldsType, i));
        }}

        var (manager, err) = BuildManagerIdentifier(ᏑencodedVersionedSet);
        if (err != nil) {
            return (default, fmt.Errorf("error decoding manager from %v: %v"u8, encodedVersionedSet, err));
        }
        var (ᴛ1, ᴛ2) = decodeVersionedSet(ref encodedVersionedSet);
        (managed.fields[manager], err) = (ᴛ1, ᴛ2);
        if (err != nil) {
            return (default, fmt.Errorf("error decoding versioned set from %v: %v"u8, encodedVersionedSet, err));
        }
        managed.times[manager] = encodedVersionedSet.Time;
    }
    return (new managedStructжManagedInterface(Ꮡmanaged), default);
}

public static (@string manager, error err) BuildManagerIdentifier(ж<metav1.ManagedFieldsEntry> ᏑencodedManager) {
    error err = default;
    ref var encodedManager = ref ᏑencodedManager.DerefOrNull();

    ref var encodedManagerCopy = ref heap<metav1.ManagedFieldsEntry>(encodedManager, out var ᏑencodedManagerCopy);

    encodedManagerCopy.FieldsType = "";

    encodedManagerCopy.FieldsV1 = default;

    encodedManagerCopy.Time = default;

    if (encodedManager.Operation == metav1.ManagedFieldsOperationApply) {
        encodedManagerCopy.APIVersion = "";
    }

    (var b, err) = json.Marshal(ᏑencodedManagerCopy);
    if (err != nil) {
        return ("", fmt.Errorf("error marshalling manager identifier: %v"u8, err));
    }

    return ((@string)b, default);
}

internal static (fieldpath.VersionedSet versionedSet, error err) decodeVersionedSet(ref metav1.ManagedFieldsEntry encodedVersionedSet) {
    error err = default;

    var fields = EmptyFields;
    if (encodedVersionedSet.FieldsV1 != nil) {
        fields = encodedVersionedSet.FieldsV1.Value;
    }
    ref var set = ref heap<fieldpath.Set>(out var Ꮡset);
    (set, err) = FieldsToSet(fields);
    if (err != nil) {
        return (default, fmt.Errorf("error decoding set: %v"u8, err));
    }
    return (fieldpath.NewVersionedSet(Ꮡset, (fieldpath.APIVersion)encodedVersionedSet.APIVersion, encodedVersionedSet.Operation == metav1.ManagedFieldsOperationApply), default);
}

internal static (slice<metav1.ManagedFieldsEntry> encodedManagedFields, error err) encodeManagedFields(ManagedInterface managed) {
    slice<metav1.ManagedFieldsEntry> encodedManagedFields = default;

    if (len(managed.Fields()) == 0) {
        return (default, default);
    }
    encodedManagedFields = [];
    foreach (var (manager, _) in managed.Fields()) {
        var versionedSet = managed.Fields()[manager];
        var (v, errΔ1) = encodeManagerVersionedSet(manager, versionedSet);
        if (errΔ1 != nil) {
            return (default, fmt.Errorf("error encoding versioned set for %v: %v"u8, manager, errΔ1));
        }
        var (t, ok) = managed.Times()[manager, ꟷ]; if (ok) {
            v.Time = t;
        }
        encodedManagedFields = append(encodedManagedFields, v.Value);
    }
    return sortEncodedManagedFields(encodedManagedFields);
}

internal static (slice<metav1.ManagedFieldsEntry> sortedManagedFields, error err) sortEncodedManagedFields(slice<metav1.ManagedFieldsEntry> encodedManagedFields) {
    var encodedManagedFieldsʗ1 = encodedManagedFields;
    sort.Slice(encodedManagedFields, [GoFunc("sortEncodedManagedFields.func1")] (nint i, nint j) => {
        var (p, q) = (encodedManagedFieldsʗ1[i], encodedManagedFieldsʗ1[j]);

        if (p.Operation != q.Operation) {
            return p.Operation < q.Operation;
        }

        var (pSeconds, qSeconds) = ((int64)0, (int64)0);
        if (p.Time != nil) {
            pSeconds = p.Time.Value.ΔTime.Unix();
        }
        if (q.Time != nil) {
            qSeconds = q.Time.Value.ΔTime.Unix();
        }
        if (pSeconds != qSeconds) {
            return pSeconds < qSeconds;
        }

        if (p.Manager != q.Manager) {
            return p.Manager < q.Manager;
        }

        if (p.APIVersion != q.APIVersion) {
            return p.APIVersion < q.APIVersion;
        }
        return p.Subresource < q.Subresource;
    });

    return (encodedManagedFields, default);
}

internal static partial (ж<metav1.ManagedFieldsEntry> encodedVersionedSet, error err) encodeManagerVersionedSet(@string manager, fieldpath.VersionedSet versionedSet) {
    ж<metav1.ManagedFieldsEntry> encodedVersionedSet = default;
    error err = default;

    encodedVersionedSet = Ꮡ(new metav1.ManagedFieldsEntry());

    err = json.Unmarshal(slice<byte>(manager), encodedVersionedSet.OrTypedNil());
    if (err != nil) {
        return (default, fmt.Errorf("error unmarshalling manager identifier %v: %v"u8, manager, err));
    }

    encodedVersionedSet.APIVersion = (@string)versionedSet.APIVersion();
    if (versionedSet.Applied()) {
        encodedVersionedSet.Operation = metav1.ManagedFieldsOperationApply;
    }
    encodedVersionedSet.FieldsType = "FieldsV1";
    ref var fields = ref heap<metav1.FieldsV1>(out var Ꮡfields);
    (fields, err) = SetToFields(versionedSet.Set().Value);
    if (err != nil) {
        return (default, fmt.Errorf("error encoding set: %v"u8, err));
    }
    encodedVersionedSet.FieldsV1 = Ꮡfields;

    return (encodedVersionedSet, default);
}

} // end internal_package
