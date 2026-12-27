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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internalversion_package {

public static void SetListOptionsDefaults(ж<ListOptions> Ꮡobj, bool isWatchListFeatureEnabled) {
    ref var obj = ref Ꮡobj.DerefOrNull();

    if (!isWatchListFeatureEnabled) {
        return;
    }
    if (obj.SendInitialEvents != nil || len(obj.ResourceVersionMatch) != 0) {
        return;
    }
    var legacy = obj.ResourceVersion == ""u8 || obj.ResourceVersion == "0"u8;
    if (obj.Watch && legacy) {
        ref var turnOnInitialEvents = ref heap<bool>(true, out var ᏑturnOnInitialEvents);
        obj.SendInitialEvents = ᏑturnOnInitialEvents;
        obj.ResourceVersionMatch = metav1.ResourceVersionMatchNotOlderThan;
    }
}

} // end internalversion_package
