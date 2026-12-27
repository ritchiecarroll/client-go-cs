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

global using StatefulSetNamespaceListerExpansion = object;

namespace go.k8s.io.client_go.listers.apps;

using fmt = fmt_package;
using apps = global::go.k8s.io.api.apps.v1beta2_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg;
using v1beta2 = global::go.k8s.io.api.apps.v1beta2_package;

partial class v1beta2_package {

partial interface StatefulSetListerExpansion {
    (slice<ж<apps.StatefulSet>>, error) GetPodStatefulSets(ж<v1.Pod> pod);
}

internal static (slice<ж<apps.StatefulSet>>, error) GetPodStatefulSets⁔(/*this*/ ref statefulSetLister s, ж<v1.Pod> Ꮡpod) {
    ref var pod = ref Ꮡpod.DerefOrNull();

    labels.Selector selector = default;
    ж<apps.StatefulSet> ps = default;

    if (len(pod.Labels) == 0) {
        return (default, fmt.Errorf("no StatefulSets found for pod %v because it has no labels"u8, pod.Name));
    }

    var (list, err) = s.StatefulSets(pod.Namespace).List(labels.Everything());
    if (err != nil) {
        return (default, err);
    }

    slice<ж<apps.StatefulSet>> psList = default;
    foreach (var i in range(len(list))) {
        ps = list[i];
        if (ps.Namespace != pod.Namespace) {
            continue;
        }
        (selector, err) = metav1.LabelSelectorAsSelector(ps.Spec.Selector);
        if (err != nil) {
            continue;
        }

        if (selector.Empty() || !selector.Matches((labels.Set)pod.Labels)) {
            continue;
        }
        psList = append(psList, ps);
    }

    if (len(psList) == 0) {
        return (default, fmt.Errorf("could not find StatefulSet for pod %s in namespace %s with labels: %v"u8, pod.Name, pod.Namespace, pod.Labels));
    }

    return (psList, default);
}

} // end v1beta2_package
