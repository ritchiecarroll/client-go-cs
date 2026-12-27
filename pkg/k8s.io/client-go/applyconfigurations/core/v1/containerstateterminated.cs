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

namespace go.k8s.io.client_go.applyconfigurations.core;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct ContainerStateTerminatedApplyConfiguration {
    public ж<int32> ExitCode; /*`json:"exitCode,omitempty"`*/
    public ж<int32> Signal; /*`json:"signal,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<metav1.Time> StartedAt; /*`json:"startedAt,omitempty"`*/
    public ж<metav1.Time> FinishedAt; /*`json:"finishedAt,omitempty"`*/
    public ж<@string> ContainerID; /*`json:"containerID,omitempty"`*/
}

public static ж<ContainerStateTerminatedApplyConfiguration> ContainerStateTerminated() {
    return Ꮡ(new ContainerStateTerminatedApplyConfiguration());
}

internal static ж<ContainerStateTerminatedApplyConfiguration> WithExitCode⁔(/*this*/ ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ExitCode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStateTerminatedApplyConfiguration> WithSignal⁔(/*this*/ ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Signal = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStateTerminatedApplyConfiguration> WithReason⁔(/*this*/ ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStateTerminatedApplyConfiguration> WithMessage⁔(/*this*/ ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStateTerminatedApplyConfiguration> WithStartedAt⁔(/*this*/ ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StartedAt = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStateTerminatedApplyConfiguration> WithFinishedAt⁔(/*this*/ ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FinishedAt = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStateTerminatedApplyConfiguration> WithContainerID⁔(/*this*/ ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ContainerID = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
