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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using fmt = fmt_package;
using reflect = reflect_package;
using time = time_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using merge = sigs.k8s.io.structured_merge_diff.v6.merge_package;
using System.Runtime.CompilerServices;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.klog.v2;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

public const nint DefaultMaxUpdateManagers = 10;

public const float32 DefaultTrackOnCreateProbability = 1f;

internal static ж<AtMostEvery> atMostEverySecond = NewAtMostEvery(time.Second);

partial struct FieldManager {
    internal Manager fieldManager;
    internal @string subresource;
}

public static ж<FieldManager> NewFieldManager(Manager f, @string subresource) {
    return Ꮡ(new FieldManager(fieldManager: f, subresource: subresource));
}

public static ж<FieldManager> NewDefaultFieldManager(Manager f, TypeConverter typeConverter, runtime.ObjectConvertor objectConverter, runtime.ObjectCreater objectCreater, schema.GroupVersionKind kind, @string subresource) {
    return NewFieldManager(
        NewVersionCheckManager(
            NewLastAppliedUpdater(
                NewLastAppliedManager(
                    NewProbabilisticSkipNonAppliedManager(
                        NewCapManagersManager(
                            NewBuildManagerInfoManager(
                                NewManagedFieldsUpdater(
                                    NewStripMetaManager(f)), kind.GroupVersion(), subresource), DefaultMaxUpdateManagers), objectCreater, DefaultTrackOnCreateProbability), typeConverter, objectConverter, kind.GroupVersion())), kind), subresource);
}

internal static partial (Managed, error) decodeLiveOrNew(runtime.Object liveObj, runtime.Object newObj, bool ignoreManagedFieldsFromRequestObject) {
    var (liveAccessor, err) = meta.Accessor(liveObj);
    if (err != nil) {
        return (default, err);
    }

    if (ignoreManagedFieldsFromRequestObject) {
        var (ᴛ1, ᴛ2) = DecodeManagedFields(liveAccessor.GetManagedFields());
        return emptyManagedFieldsOnErr(ManagedInterfaceᴠManaged.ᐧFrom(ᴛ1), ᴛ2);
    }

    (var newAccessor, err) = meta.Accessor(newObj);
    if (err != nil) {
        return (default, err);
    }

    if (isResetManagedFields(newAccessor.GetManagedFields())) {
        return (ManagedInterfaceᴠManaged.ᐧFrom(NewEmptyManaged()), default);
    }

    (var managed, err) = DecodeManagedFields(newAccessor.GetManagedFields());
    if (err != nil || len(managed.Fields()) == 0) {
        var (ᴛ3, ᴛ4) = DecodeManagedFields(liveAccessor.GetManagedFields());
        return emptyManagedFieldsOnErr(ManagedInterfaceᴠManaged.ᐧFrom(ᴛ3), ᴛ4);
    }
    return (ManagedInterfaceᴠManaged.ᐧFrom(managed), default);
}

internal static (Managed, error) emptyManagedFieldsOnErr(Managed managed, error err) {
    if (err != nil) {
        return (ManagedInterfaceᴠManaged.ᐧFrom(NewEmptyManaged()), default);
    }
    return (managed, default);
}

internal static partial (runtime.Object @object, error err) Update⁔(/*this*/ ref FieldManager f, runtime.Object liveObj, runtime.Object newObj, @string manager) {
    runtime.Object @object = default;
    error err = default;

    var isSubresource = f.subresource != ""u8;
    (var managed, err) = decodeLiveOrNew(liveObj, newObj, isSubresource);
    if (err != nil) {
        return (newObj, default);
    }

    RemoveObjectManagedFields(newObj);

    (@object, managed, err) = f.fieldManager.Update(liveObj, newObj, managed, manager); if (err != nil) {
        return (default, err);
    }

    err = EncodeObjectManagedFields(@object, ManagedᴠManagedInterface.ᐧFrom(managed)); if (err != nil) {
        return (default, fmt.Errorf("failed to encode managed fields: %v"u8, err));
    }

    return (@object, default);
}

internal static runtime.Object UpdateNoErrors⁔(/*this*/ ref FieldManager f, runtime.Object liveObj, runtime.Object newObj, @string manager) {
    var (obj, err) = f.Update(liveObj, newObj, manager);
    if (err != nil) {
        {
            var (liveAccessor, aErr) = meta.Accessor(liveObj); if (aErr == nil) {
                {
                    var (newAccessor, aErrΔ1) = meta.Accessor(newObj); if (aErrΔ1 == nil) {
                        var errʗ1 = err;
                        var newAccessorʗ1 = newAccessor;
                        atMostEverySecond.Do([MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*FieldManager).UpdateNoErrors.func1")] () => {
                            klog.ErrorS(errʗ1, "[SHOULD NOT HAPPEN] failed to update managedFields (restored previous managedFields from live object)", "versionKind",
                                newObj.GetObjectKind().GroupVersionKind(), "namespace", newAccessorʗ1.GetNamespace(), "name", newAccessorʗ1.GetName());
                        });
                        newAccessor.SetManagedFields(liveAccessor.GetManagedFields());
                    }
                }
            }
        }
        return newObj;
    }
    return obj;
}

internal static bool isResetManagedFields(slice<metav1.ManagedFieldsEntry> managedFields) {
    if (len(managedFields) == 0) {
        return managedFields != nil;
    }

    if (len(managedFields) == 1) {
        return reflect.DeepEqual(managedFields[0], new metav1.ManagedFieldsEntry());
    }

    return false;
}

internal static partial (runtime.Object @object, error err) Apply⁔(/*this*/ ref FieldManager f, runtime.Object liveObj, runtime.Object appliedObj, @string manager, bool force) {
    runtime.Object @object = default;
    error err = default;

    (var accessor, err) = meta.Accessor(liveObj);
    if (err != nil) {
        return (default, fmt.Errorf("couldn't get accessor: %v"u8, err));
    }

    (var managed, err) = DecodeManagedFields(accessor.GetManagedFields());
    if (err != nil) {
        return (default, fmt.Errorf("failed to decode managed fields: %v"u8, err));
    }

    var (ᴛ5, ᴛ6, ᴛ7) = f.fieldManager.Apply(liveObj, appliedObj, ManagedInterfaceᴠManaged.ᐧFrom(managed), manager, force);
    (@object, managed, err) = (ᴛ5, ManagedᴠManagedInterface.ᐧFrom(ᴛ6), ᴛ7);
    if (err != nil) {
        var (conflicts, ok) = err._<merge.Conflicts>(ᐧ); if (ok) {
            return (default, new errors.StatusErrorжerror(NewConflictError(conflicts)));
        }
        return (default, err);
    }

    err = EncodeObjectManagedFields(@object, managed); if (err != nil) {
        return (default, fmt.Errorf("failed to encode managed fields: %v"u8, err));
    }

    return (@object, default);
}

} // end internal_package
