/*
Copyright 2017 The Kubernetes Authors.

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

global using ReplicationControllerNamespaceListerExpansion = object;

namespace go.k8s.io.client_go.listers.core;

using fmt = fmt_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

partial interface ReplicationControllerListerExpansion {
    (slice<ж<v1.ReplicationController>>, error) GetPodControllers(ж<v1.Pod> pod);
}

internal static (slice<ж<v1.ReplicationController>>, error) GetPodControllers⁔(/*this*/ ref replicationControllerLister s, ж<v1.Pod> Ꮡpod) {
    ref var pod = ref Ꮡpod.DerefOrNull();

    if (len(pod.Labels) == 0) {
        return (default, fmt.Errorf("no controllers found for pod %v because it has no labels"u8, pod.Name));
    }

    var (items, err) = s.ReplicationControllers(pod.Namespace).List(labels.Everything());
    if (err != nil) {
        return (default, err);
    }

    slice<ж<v1.ReplicationController>> controllers = default;
    foreach (var i in range(len(items))) {
        var rc = items[i];
        var selector = ((labels.Set)rc.Spec.Selector).AsSelectorPreValidated();

        if (selector.Empty() || !selector.Matches((labels.Set)pod.Labels)) {
            continue;
        }
        controllers = append(controllers, rc);
    }

    if (len(controllers) == 0) {
        return (default, fmt.Errorf("could not find controller for pod %s in namespace %s with labels: %v"u8, pod.Name, pod.Namespace, pod.Labels));
    }

    return (controllers, default);
}

} // end v1_package
