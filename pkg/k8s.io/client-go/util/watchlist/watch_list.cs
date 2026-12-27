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

namespace go.k8s.io.client_go.util;

using metainternalversion = global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion_package;
using metainternalversionvalidation = global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion.validation_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using clientfeatures = global::go.k8s.io.client_go.features_package;
using ptr = global::go.k8s.io.utils.ptr_package;
using features = global::go.k8s.io.client_go.features_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go;
using global::go.k8s.io.utils;
using internalversion = global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class watchlist_package {

internal static ж<runtime.Scheme> scheme = runtime.NewScheme();

internal static void init() {
    utilruntime.Must(metainternalversion.AddToScheme(scheme));
}

public static partial (metav1.ListOptions, bool, error) PrepareWatchListOptionsFromListOptions(metav1.ListOptions listOptionsʗp) {
    ref var listOptions = ref heap(listOptionsʗp, out var ᏑlistOptions);

    if (!clientfeatures.FeatureGates().Enabled(clientfeatures.WatchListClient)) {
        return (new metav1.ListOptions(), false, default);
    }

    var internalListOptions = Ꮡ(new metainternalversion.ListOptions());
    {
        var err = scheme.Convert(ᏑlistOptions, internalListOptions.OrTypedNil(), default); if (err != nil) {
            return (new metav1.ListOptions(), false, err);
        }
    }
    {
        var errs = metainternalversionvalidation.ValidateListOptions(internalListOptions, true); if (len(errs) > 0) {
            return (new metav1.ListOptions(), false, default);
        }
    }

    ref var watchListOptions = ref heap<metav1.ListOptions>(listOptions, out var ᏑwatchListOptions);
    if (listOptions.Limit > 0 && listOptions.ResourceVersion != "0"u8) {
        return (new metav1.ListOptions(), false, default);
    }
    watchListOptions.Limit = 0;

    if (listOptions.ResourceVersionMatch == metav1.ResourceVersionMatchExact) {
        return (new metav1.ListOptions(), false, default);
    }
    watchListOptions.ResourceVersionMatch = metav1.ResourceVersionMatchNotOlderThan;

    watchListOptions.Watch = true;
    watchListOptions.AllowWatchBookmarks = true;
    watchListOptions.SendInitialEvents = ptr.To(true);

    var internalWatchListOptions = Ꮡ(new metainternalversion.ListOptions());
    {
        var err = scheme.Convert(ᏑwatchListOptions, internalWatchListOptions.OrTypedNil(), default); if (err != nil) {
            return (new metav1.ListOptions(), false, err);
        }
    }
    {
        var errs = metainternalversionvalidation.ValidateListOptions(internalWatchListOptions, true); if (len(errs) > 0) {
            return (new metav1.ListOptions(), false, default);
        }
    }

    return (watchListOptions, true, default);
}

partial interface unSupportedWatchListSemantics {
    bool IsWatchListSemanticsUnSupported();
}

public static partial bool DoesClientNotSupportWatchListSemantics(any client) {
    var (lw, ok) = client._<unSupportedWatchListSemantics>(ᐧ);
    if (!ok) {
        return false;
    }
    return lw.IsWatchListSemanticsUnSupported();
}

} // end watchlist_package
