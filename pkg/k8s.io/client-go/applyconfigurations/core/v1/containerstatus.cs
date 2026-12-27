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

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using ꓸꓸꓸжResourceStatusApplyConfiguration = variadic<ж<v1_package.ResourceStatusApplyConfiguration>>;
using ꓸꓸꓸжVolumeMountStatusApplyConfiguration = variadic<ж<v1_package.VolumeMountStatusApplyConfiguration>>;

partial class v1_package {

partial struct ContainerStatusApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<ContainerStateApplyConfiguration> State; /*`json:"state,omitempty"`*/
    public ж<ContainerStateApplyConfiguration> LastTerminationState; /*`json:"lastState,omitempty"`*/
    public ж<bool> Ready; /*`json:"ready,omitempty"`*/
    public ж<int32> RestartCount; /*`json:"restartCount,omitempty"`*/
    public ж<@string> Image; /*`json:"image,omitempty"`*/
    public ж<@string> ImageID; /*`json:"imageID,omitempty"`*/
    public ж<@string> ContainerID; /*`json:"containerID,omitempty"`*/
    public ж<bool> Started; /*`json:"started,omitempty"`*/
    public ж<corev1.ResourceList> AllocatedResources; /*`json:"allocatedResources,omitempty"`*/
    public ж<ResourceRequirementsApplyConfiguration> Resources; /*`json:"resources,omitempty"`*/
    public slice<VolumeMountStatusApplyConfiguration> VolumeMounts; /*`json:"volumeMounts,omitempty"`*/
    public ж<ContainerUserApplyConfiguration> User; /*`json:"user,omitempty"`*/
    public slice<ResourceStatusApplyConfiguration> AllocatedResourcesStatus; /*`json:"allocatedResourcesStatus,omitempty"`*/
    public ж<corev1.Signal> StopSignal; /*`json:"stopSignal,omitempty"`*/
}

public static ж<ContainerStatusApplyConfiguration> ContainerStatus() {
    return Ꮡ(new ContainerStatusApplyConfiguration());
}

internal static ж<ContainerStatusApplyConfiguration> WithName⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithState⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, ж<ContainerStateApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.State = value;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithLastTerminationState⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, ж<ContainerStateApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.LastTerminationState = value;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithReady⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Ready = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithRestartCount⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RestartCount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithImage⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Image = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithImageID⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ImageID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithContainerID⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ContainerID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithStarted⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Started = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithAllocatedResources⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllocatedResources = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithResources⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resources = value;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithVolumeMounts⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeMountStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVolumeMounts");
        }
        b.VolumeMounts = append(b.VolumeMounts, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithUser⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, ж<ContainerUserApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.User = value;
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithAllocatedResourcesStatus⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourceStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithAllocatedResourcesStatus");
        }
        b.AllocatedResourcesStatus = append(b.AllocatedResourcesStatus, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ContainerStatusApplyConfiguration> WithStopSignal⁔(/*this*/ ж<ContainerStatusApplyConfiguration> Ꮡb, corev1.Signal valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StopSignal = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
