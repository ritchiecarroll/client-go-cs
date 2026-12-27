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

global using ReplicaSetNamespaceListerExpansion = object;

namespace go.k8s.io.client_go.listers.extensions;

using fmt = fmt_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using extensions = global::go.k8s.io.api.extensions.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;

partial class v1beta1_package {

partial interface ReplicaSetListerExpansion {
    (slice<ж<extensions.ReplicaSet>>, error) GetPodReplicaSets(ж<v1.Pod> pod);
}

internal static (slice<ж<extensions.ReplicaSet>>, error) GetPodReplicaSets⁔(/*this*/ ref replicaSetLister s, ж<v1.Pod> Ꮡpod) {
    ref var pod = ref Ꮡpod.DerefOrNull();

    if (len(pod.Labels) == 0) {
        return (default, fmt.Errorf("no ReplicaSets found for pod %v because it has no labels"u8, pod.Name));
    }

    var (list, err) = s.ReplicaSets(pod.Namespace).List(labels.Everything());
    if (err != nil) {
        return (default, err);
    }

    slice<ж<extensions.ReplicaSet>> rss = default;
    foreach (var (_, rs) in range(list)) {
        if (rs.Namespace != pod.Namespace) {
            continue;
        }
        var (selector, errΔ1) = metav1.LabelSelectorAsSelector(rs.Spec.Selector);
        if (errΔ1 != nil) {
            continue;
        }

        if (selector.Empty() || !selector.Matches((labels.Set)pod.Labels)) {
            continue;
        }
        rss = append(rss, rs);
    }

    if (len(rss) == 0) {
        return (default, fmt.Errorf("could not find ReplicaSet for pod %s in namespace %s with labels: %v"u8, pod.Name, pod.Namespace, pod.Labels));
    }

    return (rss, default);
}

} // end v1beta1_package
