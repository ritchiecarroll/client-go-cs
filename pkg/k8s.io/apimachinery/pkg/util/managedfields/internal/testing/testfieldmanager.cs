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

namespace go.k8s.io.apimachinery.pkg.util.managedfields.@internal;

using errors = global::go.errors_package;
using fmt = fmt_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.pkg.util.managedfields;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class testing_package {

partial struct FakeObjectCreater {
}

internal static (runtime.Object, error) New⁔(/*this*/ ref FakeObjectCreater f, schema.GroupVersionKind gvk) {
    ref var u = ref heap<unstructured.Unstructured>(new unstructured.Unstructured(Object: new map<@string, any>{}), out var Ꮡu);
    u.SetAPIVersion(gvk.GroupVersion().String());
    u.SetKind(gvk.Kind);
    return (new unstructured.Unstructuredжruntime_Object(Ꮡu), default);
}

partial struct FakeObjectConvertor {
}

internal static error Convert⁔(/*this*/ ref FakeObjectConvertor c, any @in, any @out, any context) {
    @out = @in;
    return default;
}

internal static (runtime.Object, error) ConvertToVersion⁔(/*this*/ ref FakeObjectConvertor c, runtime.Object @in, runtime.GroupVersioner _) {
    return (@in, default);
}

internal static (@string, @string, error) ConvertFieldLabel⁔(/*this*/ ref FakeObjectConvertor c, schema.GroupVersionKind _Δp1, @string _Δp2, @string _Δp3) {
    return ("", "", errors.New("not implemented"));
}

partial struct FakeObjectDefaulter {
}

internal static void Default⁔(/*this*/ ref FakeObjectDefaulter d, runtime.Object @in) { }

partial struct TestFieldManagerImpl {
    internal ж<@internal.FieldManager> fieldManager;
    internal @string apiVersion;
    internal runtime.Object emptyObj;
    internal runtime.Object liveObj;
}

internal static @string APIVersion⁔(/*this*/ ref TestFieldManagerImpl f) {
    return f.apiVersion;
}

internal static partial void Reset⁔(/*this*/ ref TestFieldManagerImpl f) {
    f.liveObj = f.emptyObj.DeepCopyObject();
}

internal static partial runtime.Object Live⁔(/*this*/ ref TestFieldManagerImpl f) {
    return f.liveObj.DeepCopyObject();
}

internal static error Apply⁔(/*this*/ ref TestFieldManagerImpl f, runtime.Object obj, @string manager, bool force) {
    var (@out, err) = f.fieldManager.Apply(f.liveObj, obj, manager, force);
    if (err == nil) {
        f.liveObj = @out;
    }
    return err;
}

internal static error Update⁔(/*this*/ ref TestFieldManagerImpl f, runtime.Object obj, @string manager) {
    var (@out, err) = f.fieldManager.Update(f.liveObj, obj, manager);
    if (err == nil) {
        f.liveObj = @out;
    }
    return err;
}

internal static void UpdateNoErrors⁔(/*this*/ ref TestFieldManagerImpl f, runtime.Object obj, @string manager) {
    f.liveObj = f.fieldManager.UpdateNoErrors(f.liveObj, obj, manager);
}

internal static partial slice<metav1.ManagedFieldsEntry> ManagedFields⁔(/*this*/ ref TestFieldManagerImpl f) {
    var (accessor, err) = meta.Accessor(f.liveObj);
    if (err != nil) {
        throw panic(fmt.Errorf("couldn't get accessor: %v"u8, err));
    }

    return accessor.GetManagedFields();
}

public static partial ж<TestFieldManagerImpl> NewTestFieldManagerImpl(@internal.TypeConverter typeConverter, schema.GroupVersionKind gvk, @string subresource, Func<@internal.Manager, @internal.Manager> chainFieldManager) {
    var (f, err) = @internal.NewStructuredMergeManager(
        typeConverter,
        new FakeObjectConvertorжObjectConvertor(Ꮡ(new FakeObjectConvertor())),
        new FakeObjectDefaulterжObjectDefaulter(Ꮡ(new FakeObjectDefaulter())),
        gvk.GroupVersion(),
        gvk.GroupVersion(),
        default);
    if (err != nil) {
        throw panic(err);
    }
    var live = Ꮡ(new unstructured.Unstructured());
    live.SetKind(gvk.Kind);
    live.SetAPIVersion(gvk.GroupVersion().String());
    f = @internal.NewVersionCheckManager(
        @internal.NewLastAppliedUpdater(
            @internal.NewLastAppliedManager(
                @internal.NewProbabilisticSkipNonAppliedManager(
                    @internal.NewBuildManagerInfoManager(
                        @internal.NewManagedFieldsUpdater(
                            @internal.NewStripMetaManager(f)), gvk.GroupVersion(), subresource), new FakeObjectCreaterжObjectCreater(Ꮡ(new FakeObjectCreater())), @internal.DefaultTrackOnCreateProbability), typeConverter, new FakeObjectConvertorжObjectConvertor(Ꮡ(new FakeObjectConvertor())), gvk.GroupVersion())), gvk);
    if (chainFieldManager != nil) {
        f = chainFieldManager(f);
    }
    return Ꮡ(new TestFieldManagerImpl(
        fieldManager: @internal.NewFieldManager(f, subresource),
        apiVersion: gvk.GroupVersion().String(),
        emptyObj: new unstructured.Unstructuredжruntime_Object(live),
        liveObj: live.DeepCopyObject()
    ));
}

} // end testing_package
