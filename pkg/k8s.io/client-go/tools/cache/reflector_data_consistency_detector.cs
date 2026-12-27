/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using context = context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using consistencydetector = global::go.k8s.io.client_go.util.consistencydetector_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go.util;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class cache_package {

internal static void checkWatchListDataConsistencyIfRequested<T, U, TΔObject, TΔconsistencydetectorꓸObject>(context.Context ctx, @string identity, @string lastSyncedResourceVersion, consistencydetector.ListFunc<T> listFn, Func<any, (any, error)> listItemTransformFunc, consistencydetector.RetrieveItemsFunc<U> retrieveItemsFn)
    where TΔObject : struct, runtimeꓸObjectΔshape<T>
    where TΔconsistencydetectorꓸObject : struct, consistencydetector.runtimeꓸObjectΔshape<T>
{
    if (!consistencydetector.IsDataConsistencyDetectionForWatchListEnabled()) {
        return;
    }
    consistencydetector.CheckDataConsistency<T, U, TΔconsistencydetectorꓸObject>(ctx, identity, lastSyncedResourceVersion, listFn, (listItemTransformFunc is {} fnᴛ1 ? new consistencydetector.TransformFunc(fnᴛ1) : null), new metav1.ListOptions(), retrieveItemsFn);
}

} // end cache_package
