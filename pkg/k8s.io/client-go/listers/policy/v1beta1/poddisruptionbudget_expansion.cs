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

global using PodDisruptionBudgetNamespaceListerExpansion = object;

namespace go.k8s.io.client_go.listers.policy;

using fmt = fmt_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using policy = global::go.k8s.io.api.policy.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg;
using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;

partial class v1beta1_package {

partial interface PodDisruptionBudgetListerExpansion {
    (slice<ж<policy.PodDisruptionBudget>>, error) GetPodPodDisruptionBudgets(ж<v1.Pod> pod);
}

internal static (slice<ж<policy.PodDisruptionBudget>>, error) GetPodPodDisruptionBudgets⁔(/*this*/ ref podDisruptionBudgetLister s, ж<v1.Pod> Ꮡpod) {
    ref var pod = ref Ꮡpod.DerefOrNull();

    labels.Selector selector = default;

    var (list, err) = s.PodDisruptionBudgets(pod.Namespace).List(labels.Everything());
    if (err != nil) {
        return (default, err);
    }

    slice<ж<policy.PodDisruptionBudget>> pdbList = default;
    foreach (var i in range(len(list))) {
        var pdb = list[i];
        (selector, err) = metav1.LabelSelectorAsSelector(pdb.Spec.Selector);
        if (err != nil) {
            continue;
        }

        if (selector.Empty() || !selector.Matches((labels.Set)pod.Labels)) {
            continue;
        }
        pdbList = append(pdbList, pdb);
    }

    if (len(pdbList) == 0) {
        return (default, fmt.Errorf("could not find PodDisruptionBudget for pod %s in namespace %s with labels: %v"u8, pod.Name, pod.Namespace, pod.Labels));
    }

    return (pdbList, default);
}

} // end v1beta1_package
