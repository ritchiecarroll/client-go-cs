/*
Copyright 2016 The Kubernetes Authors.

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

global using JobNamespaceListerExpansion = object;

namespace go.k8s.io.client_go.listers.batch;

using fmt = fmt_package;
using batch = global::go.k8s.io.api.batch.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

partial interface JobListerExpansion {
    (slice<batch.Job> jobs, error err) GetPodJobs(ж<v1.Pod> pod);
}

internal static (slice<batch.Job> jobs, error err) GetPodJobs⁔(/*this*/ ref jobLister l, ж<v1.Pod> Ꮡpod) {
    slice<batch.Job> jobs = default;
    error err = default;
    ref var pod = ref Ꮡpod.DerefOrNull();

    if (len(pod.Labels) == 0) {
        err = fmt.Errorf("no jobs found for pod %v because it has no labels"u8, pod.Name);
        return (jobs, err);
    }

    slice<ж<batch.Job>> list = default;
    (list, err) = l.Jobs(pod.Namespace).List(labels.Everything());
    if (err != nil) {
        return (jobs, err);
    }
    foreach (var (_, job) in range(list)) {
        var (selector, errΔ1) = metav1.LabelSelectorAsSelector(job.Spec.Selector);
        if (errΔ1 != nil) {
            continue;
        }
        if (!selector.Matches((labels.Set)pod.Labels)) {
            continue;
        }
        jobs = append(jobs, job.Value);
    }
    if (len(jobs) == 0) {
        err = fmt.Errorf("could not find jobs for pod %s in namespace %s with labels: %v"u8, pod.Name, pod.Namespace, pod.Labels);
    }
    return (jobs, err);
}

} // end v1_package
