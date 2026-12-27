/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.client_go.applyconfigurations.batch;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸжJobConditionApplyConfiguration = variadic<ж<v1_package.JobConditionApplyConfiguration>>;

partial class v1_package {

partial struct JobStatusApplyConfiguration {
    public slice<JobConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<metav1.Time> StartTime; /*`json:"startTime,omitempty"`*/
    public ж<metav1.Time> CompletionTime; /*`json:"completionTime,omitempty"`*/
    public ж<int32> Active; /*`json:"active,omitempty"`*/
    public ж<int32> Succeeded; /*`json:"succeeded,omitempty"`*/
    public ж<int32> Failed; /*`json:"failed,omitempty"`*/
    public ж<int32> Terminating; /*`json:"terminating,omitempty"`*/
    public ж<@string> CompletedIndexes; /*`json:"completedIndexes,omitempty"`*/
    public ж<@string> FailedIndexes; /*`json:"failedIndexes,omitempty"`*/
    public ж<UncountedTerminatedPodsApplyConfiguration> UncountedTerminatedPods; /*`json:"uncountedTerminatedPods,omitempty"`*/
    public ж<int32> Ready; /*`json:"ready,omitempty"`*/
}

public static ж<JobStatusApplyConfiguration> JobStatus() {
    return Ꮡ(new JobStatusApplyConfiguration());
}

internal static ж<JobStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжJobConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithStartTime⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StartTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithCompletionTime⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CompletionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithActive⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Active = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithSucceeded⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Succeeded = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithFailed⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Failed = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithTerminating⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Terminating = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithCompletedIndexes⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CompletedIndexes = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithFailedIndexes⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FailedIndexes = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithUncountedTerminatedPods⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, ж<UncountedTerminatedPodsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.UncountedTerminatedPods = value;
    return Ꮡb;
}

internal static ж<JobStatusApplyConfiguration> WithReady⁔(/*this*/ ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Ready = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
