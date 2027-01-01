/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.client_go;

using fmt = fmt_package;
using reflect = reflect_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using yaml = sigs.k8s.io.yaml_package;
using jsonpatch = gopkg.@in.evanphx.json_patch.v4.jsonpatch_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using testrestmapper = global::go.k8s.io.apimachinery.pkg.api.meta.testrestmapper_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using strategicpatch = global::go.k8s.io.apimachinery.pkg.util.strategicpatch_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using @internal = global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.api.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.pkg.util.managedfields;
using gopkg.@in.evanphx.json_patch.v4;
using sigs.k8s.io;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using Δrest = global::go.k8s.io.client_go.rest_package;
using ꓸꓸꓸv1ꓸCreateOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.CreateOptions>;
using ꓸꓸꓸv1ꓸDeleteOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.DeleteOptions>;
using ꓸꓸꓸv1ꓸGetOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.GetOptions>;
using ꓸꓸꓸv1ꓸListOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListOptions>;
using ꓸꓸꓸv1ꓸPatchOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.PatchOptions>;
using ꓸꓸꓸv1ꓸUpdateOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.UpdateOptions>;

partial class testing_package {

partial interface ObjectTracker {
    error Add(runtime.Object obj);
    (runtime.Object, error) Get(schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸGetOptions optsʗp);
    error Create(schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸCreateOptions optsʗp);
    error Update(schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸUpdateOptions optsʗp);
    error Patch(schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸPatchOptions optsʗp);
    error Apply(schema.GroupVersionResource gvr, runtime.Object applyConfiguration, @string ns, params ꓸꓸꓸv1ꓸPatchOptions optsʗp);
    (runtime.Object, error) List(schema.GroupVersionResource gvr, schema.GroupVersionKind gvk, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp);
    error Delete(schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸDeleteOptions optsʗp);
    (watch.Interface, error) Watch(schema.GroupVersionResource gvr, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp);
}

partial interface ObjectScheme :
    runtime.ObjectCreater,
    runtime.ObjectTyper
{
}

public static ReactionFunc ObjectReaction(ObjectTracker tracker) {
    ref var reactor = ref heap<objectTrackerReact>(new objectTrackerReact(tracker: tracker), out var Ꮡreactor);
    var reactorʗ1 = reactor;
    return [GoFunc("ObjectReaction.func1")] (Action action) => {
        switch (action.type()) {
        case ListActionImpl actionΔ1: {
            var (obj, err) = reactorʗ1.List(actionΔ1);
            return (true, obj, err);
        }
        case GetActionImpl actionΔ1: {
            var (obj, err) = reactorʗ1.Get(actionΔ1);
            return (true, obj, err);
        }
        case CreateActionImpl actionΔ1: {
            var (obj, err) = reactorʗ1.Create(actionΔ1);
            return (true, obj, err);
        }
        case UpdateActionImpl actionΔ1: {
            var (obj, err) = reactorʗ1.Update(actionΔ1);
            return (true, obj, err);
        }
        case DeleteActionImpl actionΔ1: {
            var (obj, err) = reactorʗ1.Delete(actionΔ1);
            return (true, obj, err);
        }
        case PatchActionImpl actionΔ1: {
            if (actionΔ1.GetPatchType() == types.ApplyPatchType) {
                var (objΔ1, errΔ1) = reactorʗ1.Apply(actionΔ1);
                return (true, objΔ1, errΔ1);
            }
            var (obj, err) = reactorʗ1.Patch(actionΔ1);
            return (true, obj, err);
        }
        default: {
            var actionΔ1 = action;
            return (false, default, fmt.Errorf("no reaction implemented for %s"u8, actionΔ1));
        }}
    };
}

partial struct objectTrackerReact {
    internal ObjectTracker tracker;
}

internal static partial (runtime.Object, error) List⁔(/*this*/ objectTrackerReact o, ListActionImpl action) {
    return o.tracker.List(action.GetResource(), action.GetKind(), action.GetNamespace(), action.ListOptions);
}

internal static partial (runtime.Object, error) Get⁔(/*this*/ objectTrackerReact o, GetActionImpl action) {
    return o.tracker.Get(action.GetResource(), action.GetNamespace(), action.GetName(), action.GetOptions);
}

internal static partial (runtime.Object, error) Create⁔(/*this*/ objectTrackerReact o, CreateActionImpl action) {
    @string ns = action.GetNamespace();
    var gvr = action.GetResource();
    var (objMeta, err) = meta.Accessor(action.GetObject());
    if (err != nil) {
        return (default, err);
    }
    if (action.GetSubresource() == ""u8) {
        err = o.tracker.Create(gvr, action.GetObject(), ns, action.CreateOptions);
        if (err != nil) {
            return (default, err);
        }
    } else {
        var (oldObj, getOldObjErr) = o.tracker.Get(gvr, ns, objMeta.GetName(), new metav1.GetOptions());
        if (getOldObjErr != nil) {
            return (default, getOldObjErr);
        }
        if (AreEqual(reflect.TypeOf(oldObj), reflect.TypeOf(action.GetObject()))) {
            err = o.tracker.Update(gvr, action.GetObject(), ns, new metav1.UpdateOptions(
                DryRun: action.CreateOptions.DryRun,
                FieldManager: action.CreateOptions.FieldManager,
                FieldValidation: action.CreateOptions.FieldValidation
            ));
        } else {
            return (action.GetObject(), default);
        }
    }
    if (err != nil) {
        return (default, err);
    }
    (var obj, err) = o.tracker.Get(gvr, ns, objMeta.GetName(), new metav1.GetOptions());
    return (obj, err);
}

internal static partial (runtime.Object, error) Update⁔(/*this*/ objectTrackerReact o, UpdateActionImpl action) {
    @string ns = action.GetNamespace();
    var gvr = action.GetResource();
    var (objMeta, err) = meta.Accessor(action.GetObject());
    if (err != nil) {
        return (default, err);
    }

    err = o.tracker.Update(gvr, action.GetObject(), ns, action.UpdateOptions);
    if (err != nil) {
        return (default, err);
    }

    (var obj, err) = o.tracker.Get(gvr, ns, objMeta.GetName(), new metav1.GetOptions());
    return (obj, err);
}

internal static partial (runtime.Object, error) Delete⁔(/*this*/ objectTrackerReact o, DeleteActionImpl action) {
    var err = o.tracker.Delete(action.GetResource(), action.GetNamespace(), action.GetName(), action.DeleteOptions);
    return (default, err);
}

internal static partial (runtime.Object, error) Apply⁔(/*this*/ objectTrackerReact o, PatchActionImpl action) {
    @string ns = action.GetNamespace();
    var gvr = action.GetResource();

    var patchObj = Ꮡ(new unstructured.Unstructured(Object: new map<@string, any>{}));
    var errΔ1 = yaml.Unmarshal(action.GetPatch(), patchObj.ᏑObject); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    patchObj.SetName(action.GetName());
    var err = o.tracker.Apply(gvr, new unstructured.Unstructuredжruntime_Object(patchObj), ns, action.PatchOptions);
    if (err != nil) {
        return (default, err);
    }
    (var obj, err) = o.tracker.Get(gvr, ns, action.GetName(), new metav1.GetOptions());
    return (obj, err);
}

internal static (runtime.Object, error) Patch⁔(/*this*/ objectTrackerReact o, PatchActionImpl action) {
    @string ns = action.GetNamespace();
    var gvr = action.GetResource();

    var (obj, err) = o.tracker.Get(gvr, ns, action.GetName(), new metav1.GetOptions());
    if (err != nil) {
        return (default, err);
    }

    (var old, err) = json.Marshal(obj);
    if (err != nil) {
        return (default, err);
    }

    var value = reflect.ValueOf(obj);
    value.Elem().Set(reflect.New(value.Type().Elem()).Elem());

    var exprᴛ1 = action.GetPatchType();
    switch (ᐧ) {
    case {} when exprᴛ1 == types.JSONPatchType: {
        var (patch, errΔ3) = jsonpatch.DecodePatch(action.GetPatch());
        if (errΔ3 != nil) {
            return (default, errΔ3);
        }
        (var modified, errΔ3) = patch.Apply(old);
        if (errΔ3 != nil) {
            return (default, errΔ3);
        }

        errΔ3 = json.Unmarshal(modified, obj); if (errΔ3 != nil) {
            return (default, errΔ3);
        }
        break;
    }
    case {} when exprᴛ1 == types.MergePatchType: {
        var (modified, errΔ4) = jsonpatch.MergePatch(old, action.GetPatch());
        if (errΔ4 != nil) {
            return (default, errΔ4);
        }

        var errΔ5 = json.Unmarshal(modified, obj); if (errΔ5 != nil) {
            return (default, errΔ5);
        }
        break;
    }
    case {} when exprᴛ1 == types.StrategicMergePatchType: {
        var (mergedByte, errΔ6) = strategicpatch.StrategicMergePatch(old, action.GetPatch(), obj);
        if (errΔ6 != nil) {
            return (default, errΔ6);
        }
        errΔ6 = json.Unmarshal(mergedByte, obj); if (errΔ6 != nil) {
            return (default, errΔ6);
        }
        break;
    }
    default: {
        return (default, fmt.Errorf("PatchType %s is not supported"u8, action.GetPatchType()));
    }}

    err = o.tracker.Patch(gvr, obj, ns, action.PatchOptions); if (err != nil) {
        return (default, err);
    }

    return (obj, default);
}

partial struct tracker {
    internal ObjectScheme scheme;
    internal runtime.Decoder decoder;
    internal sync.RWMutex @lock;
    internal map<schema.GroupVersionResource, map<types.NamespacedName, versionedObject>> objects;
    internal map<schema.GroupVersionResource, map<@string, slice<ж<watch.RaceFreeFakeWatcher>>>> watchers;
    internal map<schema.GroupVersionResource, int64> resourceVersions;
}

partial struct versionedObject {
    internal int64 resourceVersion;
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.Object Object;
}

internal static ObjectTracker _ᴛ1ʗ = new trackerжObjectTracker(Ꮡ(new tracker()));

public static ObjectTracker NewObjectTracker(ObjectScheme scheme, runtime.Decoder decoder) {
    return new trackerжObjectTracker(Ꮡ(new tracker(
        scheme: scheme,
        decoder: decoder,
        objects: new map<schema.GroupVersionResource, map<types.NamespacedName, versionedObject>>(),
        watchers: new map<schema.GroupVersionResource, map<@string, slice<ж<watch.RaceFreeFakeWatcher>>>>(),
        resourceVersions: new map<schema.GroupVersionResource, int64>()
    )));
}

internal static (runtime.Object, error) List⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, schema.GroupVersionKind gvk, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    var opts = optsʗp.slice();
    ref var t = ref Ꮡt.DerefOrNull();

    var (_, err) = assertOptionalSingleArgument(opts);
    if (err != nil) {
        return (default, err);
    }
    var listGVK = gvk;
    listGVK.Kind = listGVK.Kind + "List"u8;
    if (listGVK.Version == ""u8) {
        listGVK.Version = runtime.APIVersionInternal;
    }

    (var list, err) = t.scheme.New(listGVK);
    if (err != nil) {
        return (default, err);
    }

    if (!meta.IsListType(list)) {
        return (default, fmt.Errorf("%q is not a list type"u8, listGVK.Kind));
    }

    Ꮡt.Ꮡlock.RLock();
    /* defer t.lock.RUnlock() */ ᒐd1 = true;

    var (listMeta, errΔ1) = meta.ListAccessor(list); if (errΔ1 == nil) {
        var (resourceVersion, okΔ1) = t.resourceVersions[gvr, ꟷ];
        if (!okΔ1) {
            resourceVersion = 1;
        }
        listMeta.SetResourceVersion(fmt.Sprintf("%d"u8, resourceVersion));
    }

    var (objs, ok) = t.objects[gvr, ꟷ];
    if (!ok) {
        return (list, default);
    }

    (var matchingVersionedObjs, err) = filterByNamespace(objs, ns);
    if (err != nil) {
        return (default, err);
    }
    var matchingObjs = new slice<runtime.Object>(len(matchingVersionedObjs));
    foreach (var (i, obj) in range(matchingVersionedObjs)) {
        matchingObjs[i] = obj.Object;
    }
    var errΔ2 = meta.SetList(list, matchingObjs); if (errΔ2 != nil) {
        return (default, errΔ2);
    }
    return (list.DeepCopyObject(), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡt.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static (watch.Interface, error) Watch⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    var opts = optsʗp.slice();
    ref var t = ref Ꮡt.DerefOrNull();

    var (_, err) = assertOptionalSingleArgument(opts);
    if (err != nil) {
        return (default, err);
    }

    var addExisting = false;
    var addFromRV = (int64)0;
    if (len(opts) > 0) {
        addExisting = true;
        if (opts[0].ResourceVersion != ""u8) {
            var (rv, errΔ1) = strconv.ParseInt(opts[0].ResourceVersion, 10, 64);
            if (errΔ1 != nil) {
                return (default, fmt.Errorf("invalid ResourceVersion %q in ListOptions, must be int64: %w"u8, opts[0].ResourceVersion, errΔ1));
            }
            addFromRV = rv;
        }
    }

    Ꮡt.Ꮡlock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;

    var fakewatcher = watch.NewRaceFreeFake();

    var (_, exists) = t.watchers[gvr, ꟷ]; if (!exists) {
        t.watchers[gvr] = new map<@string, slice<ж<watch.RaceFreeFakeWatcher>>>();
    }
    t.watchers[gvr].Set(ns, append(t.watchers[gvr][ns], fakewatcher));

    if (addExisting) {
        var objs = t.objects[gvr];
        var (matchingObjs, errΔ2) = filterByNamespace(objs, ns);
        if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        foreach (var (_, obj) in range(matchingObjs)) {
            if (addFromRV < obj.resourceVersion) {
                fakewatcher.Add(obj.Object);
            }
        }
    }

    return (new watch.RaceFreeFakeWatcherжInterface(fakewatcher), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡt.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (runtime.Object, error) Get⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸGetOptions optsʗp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    var opts = optsʗp.slice();
    ref var t = ref Ꮡt.DerefOrNull();

    var (_, err) = assertOptionalSingleArgument(opts);
    if (err != nil) {
        return (default, err);
    }
    var errNotFound = apierrors.NewNotFound(gvr.GroupResource(), name);

    Ꮡt.Ꮡlock.RLock();
    /* defer t.lock.RUnlock() */ ᒐd1 = true;

    var (objs, ok) = t.objects[gvr, ꟷ];
    if (!ok) {
        return (default, new apierrors.StatusErrorжerror(errNotFound));
    }

    (var matchingObj, ok) = objs[new types.NamespacedName(Namespace: ns, Name: name), ꟷ];
    if (!ok) {
        return (default, new apierrors.StatusErrorжerror(errNotFound));
    }

    var obj = matchingObj.Object.DeepCopyObject();
    var (status, okΔ1) = obj._<ж<metav1.Status>>(ᐧ); if (okΔ1) {
        if (status.ΔStatus != metav1.StatusSuccess) {
            return (default, new apierrors.StatusErrorжerror(Ꮡ(new apierrors.StatusError(ErrStatus: status.Value))));
        }
    }

    return (obj, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡt.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static error Add⁔(/*this*/ ж<tracker> Ꮡt, runtime.Object obj) {
    ref var t = ref Ꮡt.DerefOrNull();

    if (meta.IsListType(obj)) {
        return Ꮡt.addList(obj, false);
    }
    var (objMeta, err) = meta.Accessor(obj);
    if (err != nil) {
        return err;
    }
    (var gvks, _, err) = t.scheme.ObjectKinds(obj);
    if (err != nil) {
        return err;
    }

    var (partial, ok) = obj._<ж<metav1.PartialObjectMetadata>>(ᐧ); if (ok && len(partial.TypeMeta.APIVersion) > 0) {
        gvks = slice<schema.GroupVersionKind>([partial.ᏑTypeMeta.GroupVersionKind()]);
    }

    if (len(gvks) == 0) {
        return fmt.Errorf("no registered kinds for %v"u8, obj);
    }
    foreach (var (_, gvk) in range(gvks)) {
        var (gvr, _) = meta.UnsafeGuessKindToResource(gvk);
        if (gvr.Version == runtime.APIVersionInternal) {
            gvr.Version = "";
        }

        var errΔ1 = Ꮡt.add(gvr, obj, objMeta.GetNamespace(), false);
        if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    return default;
}

internal static error Create⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸCreateOptions optsʗp) {
    var opts = optsʗp.slice();

    var (_, err) = assertOptionalSingleArgument(opts);
    if (err != nil) {
        return err;
    }
    return Ꮡt.add(gvr, obj, ns, false);
}

internal static error Update⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸUpdateOptions optsʗp) {
    var opts = optsʗp.slice();

    var (_, err) = assertOptionalSingleArgument(opts);
    if (err != nil) {
        return err;
    }
    return Ꮡt.add(gvr, obj, ns, true);
}

internal static error Patch⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object patchedObject, @string ns, params ꓸꓸꓸv1ꓸPatchOptions optsʗp) {
    var opts = optsʗp.slice();

    var (_, err) = assertOptionalSingleArgument(opts);
    if (err != nil) {
        return err;
    }
    return Ꮡt.add(gvr, patchedObject, ns, true);
}

internal static partial error Apply⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object applyConfiguration, @string ns, params ꓸꓸꓸv1ꓸPatchOptions optsʗp) {
    var opts = optsʗp.slice();

    var (_, err) = assertOptionalSingleArgument(opts);
    if (err != nil) {
        return err;
    }
    (var applyConfigurationMeta, err) = meta.Accessor(applyConfiguration);
    if (err != nil) {
        return err;
    }

    (var obj, err) = Ꮡt.Get(gvr, ns, applyConfigurationMeta.GetName(), new metav1.GetOptions());
    if (err != nil) {
        return err;
    }

    (var old, err) = json.Marshal(obj);
    if (err != nil) {
        return err;
    }

    var value = reflect.ValueOf(obj);
    value.Elem().Set(reflect.New(value.Type().Elem()).Elem());

    (var patch, err) = json.Marshal(applyConfiguration);
    if (err != nil) {
        return err;
    }
    (var mergedByte, err) = strategicpatch.StrategicMergePatch(old, patch, obj);
    if (err != nil) {
        return err;
    }
    err = json.Unmarshal(mergedByte, obj); if (err != nil) {
        return err;
    }

    return Ꮡt.add(gvr, obj, ns, true);
}

internal static bool IsWatchListSemanticsUnSupported⁔(/*this*/ ref tracker t) {
    return true;
}

internal static slice<ж<watch.RaceFreeFakeWatcher>> getWatches⁔(/*this*/ ref tracker t, schema.GroupVersionResource gvr, @string ns) {
    var watches = slice<ж<watch.RaceFreeFakeWatcher>>([]);
    if (t.watchers[gvr] != nil) {
        {
            var w = t.watchers[gvr][ns]; if (w != nil) {
                watches = appendꓸꓸꓸ(watches, w);
            }
        }
        if (ns != metav1.NamespaceAll) {
            var w = t.watchers[gvr][metav1.NamespaceAll]; if (w != nil) {
                watches = appendꓸꓸꓸ(watches, w);
            }
        }
    }
    return watches;
}

internal static error add⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, bool replaceExisting) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt.Ꮡlock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;

    var gr = gvr.GroupResource();

    obj = obj.DeepCopyObject();

    var (newMeta, err) = meta.Accessor(obj);
    if (err != nil) {
        return err;
    }

    if (len(newMeta.GetNamespace()) == 0) {
        newMeta.SetNamespace(ns);
    }

    if (ns != newMeta.GetNamespace()) {
        @string msg = fmt.Sprintf("request namespace does not match object namespace, request: %q object: %q"u8, ns, newMeta.GetNamespace());
        return new apierrors.StatusErrorжerror(apierrors.NewBadRequest(msg));
    }

    var (_, ok) = t.objects[gvr, ꟷ];
    if (!ok) {
        t.objects[gvr] = new map<types.NamespacedName, versionedObject>();
    }

    (var resourceVersion, ok) = t.resourceVersions[gvr, ꟷ];
    if (!ok) {
        resourceVersion = 1;
    }
    resourceVersion++;

    var namespacedName = new types.NamespacedName(Namespace: newMeta.GetNamespace(), Name: newMeta.GetName());
    (_, ok) = t.objects[gvr][namespacedName, ꟷ]; if (ok) {
        if (replaceExisting) {
            t.resourceVersions[gvr] = resourceVersion;
            t.objects[gvr].Set(namespacedName, new versionedObject(resourceVersion, obj));

            foreach (var (_, w) in range(t.getWatches(gvr, ns))) {
                w.Modify(obj.DeepCopyObject());
            }
            return default;
        }
        return new apierrors.StatusErrorжerror(apierrors.NewAlreadyExists(gr, newMeta.GetName()));
    }

    if (replaceExisting) {
        return new apierrors.StatusErrorжerror(apierrors.NewNotFound(gr, newMeta.GetName()));
    }

    t.resourceVersions[gvr] = resourceVersion;
    t.objects[gvr].Set(namespacedName, new versionedObject(resourceVersion, obj));

    foreach (var (_, w) in range(t.getWatches(gvr, ns))) {
        w.Add(obj.DeepCopyObject());
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡt.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error addList⁔(/*this*/ ж<tracker> Ꮡt, runtime.Object obj, bool replaceExisting) {
    ref var t = ref Ꮡt.DerefOrNull();

    var (list, err) = meta.ExtractList(obj);
    if (err != nil) {
        return err;
    }
    var errs = runtime.DecodeList(list, t.decoder);
    if (len(errs) > 0) {
        return errs[0];
    }
    foreach (var (_, objΔ1) in range(list)) {
        var errΔ1 = Ꮡt.Add(objΔ1); if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    return default;
}

internal static error Delete⁔(/*this*/ ж<tracker> Ꮡt, schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸDeleteOptions optsʗp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    var opts = optsʗp.slice();
    ref var t = ref Ꮡt.DerefOrNull();

    var (_, err) = assertOptionalSingleArgument(opts);
    if (err != nil) {
        return err;
    }
    Ꮡt.Ꮡlock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;

    var (objs, ok) = t.objects[gvr, ꟷ];
    if (!ok) {
        return new apierrors.StatusErrorжerror(apierrors.NewNotFound(gvr.GroupResource(), name));
    }

    var namespacedName = new types.NamespacedName(Namespace: ns, Name: name);
    (var obj, ok) = objs[namespacedName, ꟷ];
    if (!ok) {
        return new apierrors.StatusErrorжerror(apierrors.NewNotFound(gvr.GroupResource(), name));
    }

    delete(objs, namespacedName);
    foreach (var (_, w) in range(t.getWatches(gvr, ns))) {
        w.Delete(obj.Object.DeepCopyObject());
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡt.Ꮡlock.Unlock(); ᒐ.Run(); } }

partial struct managedFieldObjectTracker {
    /*embed*/ public ObjectTracker ObjectTracker;
    internal ObjectScheme scheme;
    internal runtime.ObjectConvertor objectConverter;
    internal Func<meta.RESTMapper> mapper;
    internal @internal.TypeConverter typeConverter;
}

// Go method set entry for the promoted 'ObjectTracker.Add()' - provided ONLY by the embedded
// interface field in *managedFieldObjectTracker's method set; see the pointer-only satisfaction record.
internal static error Add⁔(/*this*/ managedFieldObjectTracker recvᴛ, runtime.Object obj) => recvᴛ.ObjectTracker.Add(obj);

// Go method set entry for the promoted 'ObjectTracker.Delete()' - provided ONLY by the embedded
// interface field in *managedFieldObjectTracker's method set; see the pointer-only satisfaction record.
internal static error Delete⁔(/*this*/ managedFieldObjectTracker recvᴛ, schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸDeleteOptions optsʗp) => recvᴛ.ObjectTracker.Delete(gvr, ns, name, optsʗp);

// Go method set entry for the promoted 'ObjectTracker.Get()' - provided ONLY by the embedded
// interface field in *managedFieldObjectTracker's method set; see the pointer-only satisfaction record.
internal static (runtime.Object, error) Get⁔(/*this*/ managedFieldObjectTracker recvᴛ, schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸGetOptions optsʗp) => recvᴛ.ObjectTracker.Get(gvr, ns, name, optsʗp);

// Go method set entry for the promoted 'ObjectTracker.List()' - provided ONLY by the embedded
// interface field in *managedFieldObjectTracker's method set; see the pointer-only satisfaction record.
internal static (runtime.Object, error) List⁔(/*this*/ managedFieldObjectTracker recvᴛ, schema.GroupVersionResource gvr, schema.GroupVersionKind gvk, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp) => recvᴛ.ObjectTracker.List(gvr, gvk, ns, optsʗp);

// Go method set entry for the promoted 'ObjectTracker.Watch()' - provided ONLY by the embedded
// interface field in *managedFieldObjectTracker's method set; see the pointer-only satisfaction record.
internal static (watch.Interface, error) Watch⁔(/*this*/ managedFieldObjectTracker recvᴛ, schema.GroupVersionResource gvr, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp) => recvᴛ.ObjectTracker.Watch(gvr, ns, optsʗp);

internal static ObjectTracker _ᴛ2ʗ = new managedFieldObjectTrackerжObjectTracker(Ꮡ(new managedFieldObjectTracker()));

public static ObjectTracker NewFieldManagedObjectTracker(ж<runtime.Scheme> scheme, runtime.Decoder decoder, @internal.TypeConverter typeConverter) {
    return new managedFieldObjectTrackerжObjectTracker(Ꮡ(new managedFieldObjectTracker(
        ObjectTracker: NewObjectTracker(new runtime_SchemeжObjectScheme(scheme), decoder),
        scheme: new runtime_SchemeжObjectScheme(scheme),
        objectConverter: new runtime.SchemeжObjectConvertor(scheme),
        mapper: [GoFunc("NewFieldManagedObjectTracker.func1")] () => testrestmapper.TestOnlyStaticRESTMapper(scheme),
        typeConverter: typeConverter
    )));
}

internal static partial error Create⁔(/*this*/ ref managedFieldObjectTracker t, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸCreateOptions voptsʗp) {
    var vopts = voptsʗp.slice();

    var (opts, err) = assertOptionalSingleArgument(vopts);
    if (err != nil) {
        return err;
    }
    (var gvk, err) = t.mapper().KindFor(gvr);
    if (err != nil) {
        return err;
    }
    (var mgr, err) = t.fieldManagerFor(gvk);
    if (err != nil) {
        return err;
    }

    (var objType, err) = meta.TypeAccessor(obj);
    if (err != nil) {
        return err;
    }
    var (apiVersion, kind) = gvk.ToAPIVersionAndKind();
    objType.SetAPIVersion(apiVersion);
    objType.SetKind(kind);

    (var objMeta, err) = meta.Accessor(obj);
    if (err != nil) {
        return err;
    }
    var evalᴛ1 = objMeta.GetName();
    (var liveObject, err) = t.ObjectTracker.Get(gvr, ns, evalᴛ1, new metav1.GetOptions());
    if (apierrors.IsNotFound(err)) {
        (liveObject, err) = t.scheme.New(gvk);
        if (err != nil) {
            return err;
        }
        liveObject.GetObjectKind().SetGroupVersionKind(gvk);
    } else if (err != nil) {
        return err;
    }
    (var objWithManagedFields, err) = mgr.Update(liveObject, obj, opts.FieldManager);
    if (err != nil) {
        return err;
    }
    return t.ObjectTracker.Create(gvr, objWithManagedFields, ns, opts);
}

internal static partial error Update⁔(/*this*/ ref managedFieldObjectTracker t, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸUpdateOptions voptsʗp) {
    var vopts = voptsʗp.slice();

    var (opts, err) = assertOptionalSingleArgument(vopts);
    if (err != nil) {
        return err;
    }
    (var gvk, err) = t.mapper().KindFor(gvr);
    if (err != nil) {
        return err;
    }
    (var mgr, err) = t.fieldManagerFor(gvk);
    if (err != nil) {
        return err;
    }

    (var objMeta, err) = meta.Accessor(obj);
    if (err != nil) {
        return err;
    }
    var evalᴛ1 = objMeta.GetName();
    (var oldObj, err) = t.ObjectTracker.Get(gvr, ns, evalᴛ1, new metav1.GetOptions());
    if (err != nil) {
        return err;
    }
    (var objWithManagedFields, err) = mgr.Update(oldObj, obj, opts.FieldManager);
    if (err != nil) {
        return err;
    }

    return t.ObjectTracker.Update(gvr, objWithManagedFields, ns, opts);
}

internal static partial error Patch⁔(/*this*/ ref managedFieldObjectTracker t, schema.GroupVersionResource gvr, runtime.Object patchedObject, @string ns, params ꓸꓸꓸv1ꓸPatchOptions voptsʗp) {
    var vopts = voptsʗp.slice();

    var (opts, err) = assertOptionalSingleArgument(vopts);
    if (err != nil) {
        return err;
    }
    (var gvk, err) = t.mapper().KindFor(gvr);
    if (err != nil) {
        return err;
    }
    (var mgr, err) = t.fieldManagerFor(gvk);
    if (err != nil) {
        return err;
    }

    (var objMeta, err) = meta.Accessor(patchedObject);
    if (err != nil) {
        return err;
    }
    var evalᴛ1 = objMeta.GetName();
    (var oldObj, err) = t.ObjectTracker.Get(gvr, ns, evalᴛ1, new metav1.GetOptions());
    if (err != nil) {
        return err;
    }
    (var objWithManagedFields, err) = mgr.Update(oldObj, patchedObject, opts.FieldManager);
    if (err != nil) {
        return err;
    }
    return t.ObjectTracker.Patch(gvr, objWithManagedFields, ns, vopts.ꓸꓸꓸ);
}

internal static partial error Apply⁔(/*this*/ ref managedFieldObjectTracker t, schema.GroupVersionResource gvr, runtime.Object applyConfiguration, @string ns, params ꓸꓸꓸv1ꓸPatchOptions voptsʗp) {
    var vopts = voptsʗp.slice();

    var (opts, err) = assertOptionalSingleArgument(vopts);
    if (err != nil) {
        return err;
    }
    (var gvk, err) = t.mapper().KindFor(gvr);
    if (err != nil) {
        return err;
    }
    (var applyConfigurationMeta, err) = meta.Accessor(applyConfiguration);
    if (err != nil) {
        return err;
    }

    var exists = true;
    var evalᴛ1 = applyConfigurationMeta.GetName();
    (var liveObject, err) = t.ObjectTracker.Get(gvr, ns, evalᴛ1, new metav1.GetOptions());
    if (apierrors.IsNotFound(err)) {
        exists = false;
        (liveObject, err) = t.scheme.New(gvk);
        if (err != nil) {
            return err;
        }
        liveObject.GetObjectKind().SetGroupVersionKind(gvk);
    } else if (err != nil) {
        return err;
    }
    (var mgr, err) = t.fieldManagerFor(gvk);
    if (err != nil) {
        return err;
    }
    var force = false;
    if (opts.Force != nil) {
        force = opts.Force.Value;
    }
    (var objWithManagedFields, err) = mgr.Apply(liveObject, applyConfiguration, opts.FieldManager, force);
    if (err != nil) {
        return err;
    }

    if (!exists) {
        return t.ObjectTracker.Create(gvr, objWithManagedFields, ns, new metav1.CreateOptions(
            DryRun: opts.DryRun,
            FieldManager: opts.FieldManager,
            FieldValidation: opts.FieldValidation
        ));
    } else {
        return t.ObjectTracker.Update(gvr, objWithManagedFields, ns, new metav1.UpdateOptions(
            DryRun: opts.DryRun,
            FieldManager: opts.FieldManager,
            FieldValidation: opts.FieldValidation
        ));
    }
}

internal static (ж<@internal.FieldManager>, error) fieldManagerFor⁔(/*this*/ ref managedFieldObjectTracker t, schema.GroupVersionKind gvk) {
    var evalᴛ1 = Ꮡ(new objectDefaulter());
    var evalᴛ2 = gvk.GroupVersion();
    return managedfields.NewDefaultFieldManager(
        t.typeConverter,
        t.objectConverter,
        new objectDefaulterжObjectDefaulter(evalᴛ1),
        t.scheme,
        gvk,
        evalᴛ2,
        "",
        default);
}

partial struct objectDefaulter {
}

internal static void Default⁔(/*this*/ ref objectDefaulter d, runtime.Object _) { }

internal static (slice<versionedObject>, error) filterByNamespace(map<types.NamespacedName, versionedObject> objs, @string ns) {
    slice<versionedObject> res = default;

    foreach (var (_, obj) in objs) {
        var (acc, err) = meta.Accessor(obj.Object);
        if (err != nil) {
            return (default, err);
        }
        if (ns != ""u8 && acc.GetNamespace() != ns) {
            continue;
        }
        res = append(res, obj);
    }

    var resʗ1 = res;
    sort.Slice(res, [GoFunc("filterByNamespace.func1")] (nint i, nint j) => {
        var (acc1, _) = meta.Accessor(resʗ1[i].Object);
        var (acc2, _) = meta.Accessor(resʗ1[j].Object);
        if (acc1.GetNamespace() != acc2.GetNamespace()) {
            return acc1.GetNamespace() < acc2.GetNamespace();
        }
        return acc1.GetName() < acc2.GetName();
    });
    return (res, default);
}

public static WatchReactionFunc DefaultWatchReactor(watch.Interface watchInterface, error err) {
    return [GoFunc("DefaultWatchReactor.func1")] (Action action) => (true, watchInterface, err);
}

partial struct SimpleReactor {
    public @string Verb;
    public @string Resource;
    public ReactionFunc Reaction;
}

internal static partial bool Handles⁔(/*this*/ ref SimpleReactor r, Action action) {
    var verbCovers = r.Verb == "*"u8 || ((action.GetVerb()) is var evalᴛ1 && r.Verb == evalᴛ1);
    if (!verbCovers) {
        return false;
    }

    return resourceCovers(r.Resource, action);
}

internal static partial (bool, runtime.Object, error) React⁔(/*this*/ ref SimpleReactor r, Action action) {
    return r.Reaction(action);
}

partial struct SimpleWatchReactor {
    public @string Resource;
    public WatchReactionFunc Reaction;
}

internal static partial bool Handles⁔(/*this*/ ref SimpleWatchReactor r, Action action) {
    return resourceCovers(r.Resource, action);
}

internal static partial (bool, watch.Interface, error) React⁔(/*this*/ ref SimpleWatchReactor r, Action action) {
    return r.Reaction(action);
}

partial struct SimpleProxyReactor {
    public @string Resource;
    public ProxyReactionFunc Reaction;
}

internal static partial bool Handles⁔(/*this*/ ref SimpleProxyReactor r, Action action) {
    return resourceCovers(r.Resource, action);
}

internal static partial (bool, restclient.ResponseWrapper, error) React⁔(/*this*/ ref SimpleProxyReactor r, Action action) {
    return r.Reaction(action);
}

internal static partial bool resourceCovers(@string resource, Action action) {
    if (resource == "*"u8) {
        return true;
    }

    if (resource == action.GetResource().Resource) {
        return true;
    }

    nint index = strings.Index(resource, "/"); if (index != -1 && resource.slice(0, index) == action.GetResource().Resource && resource.slice(index + 1) == action.GetSubresource()) {
        return true;
    }

    return false;
}

internal static (T, error) assertOptionalSingleArgument<T>(slice<T> arguments) {
    T a = builtin.GoZero<T>();
    switch (len(arguments)) {
    case 0: {
        return (a, default);
    }
    case 1: {
        return (arguments[0].ΔCopy(), default);
    }
    default: {
        return (a, fmt.Errorf("expected only one option argument but got %d"u8, len(arguments)));
    }}

}

} // end testing_package
