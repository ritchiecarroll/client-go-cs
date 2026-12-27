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

global using DaemonSetNamespaceListerExpansion = object;

namespace go.k8s.io.client_go.listers.extensions;

using fmt = fmt_package;
using apps = global::go.k8s.io.api.apps.v1beta1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.api.extensions;
using global::go.k8s.io.apimachinery.pkg;

partial class v1beta1_package {

partial interface DaemonSetListerExpansion {
    (slice<ж<v1beta1.DaemonSet>>, error) GetPodDaemonSets(ж<v1.Pod> pod);
    (slice<ж<v1beta1.DaemonSet>>, error) GetHistoryDaemonSets(ж<apps.ControllerRevision> history);
}

internal static (slice<ж<v1beta1.DaemonSet>>, error) GetPodDaemonSets⁔(/*this*/ ref daemonSetLister s, ж<v1.Pod> Ꮡpod) {
    ref var pod = ref Ꮡpod.DerefOrNull();

    labels.Selector selector = default;
    ж<v1beta1.DaemonSet> daemonSet = default;

    if (len(pod.Labels) == 0) {
        return (default, fmt.Errorf("no daemon sets found for pod %v because it has no labels"u8, pod.Name));
    }

    var (list, err) = s.DaemonSets(pod.Namespace).List(labels.Everything());
    if (err != nil) {
        return (default, err);
    }

    slice<ж<v1beta1.DaemonSet>> daemonSets = default;
    foreach (var i in range(len(list))) {
        daemonSet = list[i];
        if (daemonSet.Namespace != pod.Namespace) {
            continue;
        }
        (selector, err) = metav1.LabelSelectorAsSelector(daemonSet.Spec.Selector);
        if (err != nil) {
            continue;
        }

        if (selector.Empty() || !selector.Matches((labels.Set)pod.Labels)) {
            continue;
        }
        daemonSets = append(daemonSets, daemonSet);
    }

    if (len(daemonSets) == 0) {
        return (default, fmt.Errorf("could not find daemon set for pod %s in namespace %s with labels: %v"u8, pod.Name, pod.Namespace, pod.Labels));
    }

    return (daemonSets, default);
}

internal static (slice<ж<v1beta1.DaemonSet>>, error) GetHistoryDaemonSets⁔(/*this*/ ref daemonSetLister s, ж<apps.ControllerRevision> Ꮡhistory) {
    ref var history = ref Ꮡhistory.DerefOrNull();

    if (len(history.Labels) == 0) {
        return (default, fmt.Errorf("no DaemonSet found for ControllerRevision %s because it has no labels"u8, history.Name));
    }

    var (list, err) = s.DaemonSets(history.Namespace).List(labels.Everything());
    if (err != nil) {
        return (default, err);
    }

    slice<ж<v1beta1.DaemonSet>> daemonSets = default;
    foreach (var (_, ds) in range(list)) {
        var (selector, errΔ1) = metav1.LabelSelectorAsSelector(ds.Spec.Selector);
        if (errΔ1 != nil) {
            continue;
        }
        if (selector.Empty() || !selector.Matches((labels.Set)history.Labels)) {
            continue;
        }
        daemonSets = append(daemonSets, ds);
    }

    if (len(daemonSets) == 0) {
        return (default, fmt.Errorf("could not find DaemonSets for ControllerRevision %s in namespace %s with labels: %v"u8, history.Name, history.Namespace, history.Labels));
    }

    return (daemonSets, default);
}

} // end v1beta1_package
