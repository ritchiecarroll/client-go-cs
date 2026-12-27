/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

using context = context_package;
using fmt = fmt_package;
using os = os_package;
using reflect = reflect_package;
using sort = sort_package;
using strconv = strconv_package;
using time = time_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using diff = global::go.k8s.io.apimachinery.pkg.util.diff_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class consistencydetector_package {

internal static bool dataConsistencyDetectionForWatchListEnabled = false;

internal static void init() {
    (dataConsistencyDetectionForWatchListEnabled, _) = strconv.ParseBool(os.Getenv("KUBE_WATCHLIST_INCONSISTENCY_DETECTOR"));
}

public static bool IsDataConsistencyDetectionForWatchListEnabled() {
    return dataConsistencyDetectionForWatchListEnabled;
}

public static Action SetDataConsistencyDetectionForWatchListEnabledForTest(bool enabled) {
    var original = dataConsistencyDetectionForWatchListEnabled;
    dataConsistencyDetectionForWatchListEnabled = enabled;
    return [GoFunc("SetDataConsistencyDetectionForWatchListEnabledForTest.func1")] () => {
        dataConsistencyDetectionForWatchListEnabled = original;
    };
}

public delegate slice<U> RetrieveItemsFunc<U>();

public delegate (T, error) ListFunc<T>(context.Context ctx, metav1.ListOptions options);

public delegate (any, error) TransformFunc(any _);

public static void CheckDataConsistency<T, U, TΔObject>(context.Context ctx, @string identity, @string lastSyncedResourceVersion, ListFunc<T> listFn, TransformFunc listItemTransformFunc, metav1.ListOptions listOptions, RetrieveItemsFunc<U> retrieveItemsFn)
    where TΔObject : struct, runtimeꓸObjectΔshape<T>
{
    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);
    if (identity != ""u8) {
        logger = klog.LoggerWithName(logger, identity);
    }
    if (!canFormAdditionalListCall(lastSyncedResourceVersion, listOptions)) {
        logger.V(4).Info("Data consistency check is enabled but the parameters (RV, ListOptions) doesn't allow for creating a valid LIST request. Skipping the data consistency check.");
        return;
    }
    logger.Info("Warning: data consistency check is enabled, this will result in an additional call to the API server.");

    var retrievedItems = toMetaObjectSliceOrDie(retrieveItemsFn());
    listOptions = prepareListCallOptions(lastSyncedResourceVersion, listOptions, len(retrievedItems));
    ref var list = ref heap<runtime.Object>(out var Ꮡlist);
    var listOptionsʗ1 = listOptions;
    var loggerʗ1 = logger;
    var err = wait.PollUntilContextCancel(ctx, time.Second, true, [GoFunc("CheckDataConsistency[...].func1")] (context.Context _) => {
        error errΔ1 = default;
        var (ᴛ1, ᴛ2) = listFn(ctx, listOptionsʗ1);
        (Ꮡlist.ValueSlot, errΔ1) = (((any)(ᴛ1).OrTypedNilOf())?._<runtime.Object>(), ᴛ2);
        if (errΔ1 != nil) {
            loggerʗ1.Info("Failed to list data from the server, retrying until context is canceled", "err", errΔ1);
            return (false, default);
        }
        return (true, default);
    });
    if (err != nil) {
        logger.Error(err, "Failed to list data from the server, the data consistency check won't be performed, stopCh was closed");
        return;
    }

    (var rawListItems, err) = meta.ExtractListWithAlloc(list);
    if (err != nil) {
        throw panic(err);
    }
    if (listItemTransformFunc != nil) {
        foreach (var i in range(len(rawListItems))) {
            var (obj, errΔ2) = listItemTransformFunc(rawListItems[i]);
            if (errΔ2 != nil) {
                throw panic(errΔ2);
            }
            rawListItems[i] = obj._<runtime.Object>();
        }
    }
    var listItems = toMetaObjectSliceOrDie(rawListItems);

    sort.Sort((byUID)listItems);
    sort.Sort((byUID)retrievedItems);

    if (!reflect.DeepEqual(listItems, retrievedItems)) {
        var evalᴛ1 = diff.Diff(listItems, retrievedItems);
        logger.Info("Previously received data is different than received by the standard list api call against etcd", "diff", evalᴛ1);
        @string msg = fmt.Sprintf("data inconsistency detected for %s, panicking!"u8, identity);
        throw panic(msg);
    }
}

internal static bool canFormAdditionalListCall(@string lastSyncedResourceVersion, metav1.ListOptions listOptions) {
    if (len(listOptions.Continue) > 0) {
        return false;
    }

    if (lastSyncedResourceVersion == "0"u8) {
        return false;
    }

    return true;
}

internal static metav1.ListOptions prepareListCallOptions(@string lastSyncedResourceVersion, metav1.ListOptions listOptions, nint retrievedItemsCount) {
    if (listOptions.ResourceVersion == "0"u8 && listOptions.Limit > 0 && (int64)retrievedItemsCount > listOptions.Limit) {
        listOptions.Limit = 0;
    }

    listOptions.ResourceVersion = lastSyncedResourceVersion;
    listOptions.ResourceVersionMatch = metav1.ResourceVersionMatchExact;

    return listOptions;
}

partial struct byUID /*[]global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Object*/;

internal static nint Len⁔(/*this*/ byUID a) { return len(a); }
internal static partial bool Less⁔(/*this*/ byUID a, nint i, nint j) { return a[i].GetUID() < a[j].GetUID(); }
internal static void Swap⁔(/*this*/ byUID a, nint i, nint j) { (a[i], a[j]) = (a[j], a[i]); }

internal static slice<metav1.Object> toMetaObjectSliceOrDie<T>(slice<T> s) {
    var result = new slice<metav1.Object>(len(s));
    foreach (var (i, vᴛ1) in range(s)) {
        var v = vᴛ1.ΔCopy();

        var (m, err) = meta.Accessor((v).OrTypedNilOf());
        if (err != nil) {
            throw panic(err);
        }
        result[i] = m;
    }
    return result;
}

} // end consistencydetector_package
