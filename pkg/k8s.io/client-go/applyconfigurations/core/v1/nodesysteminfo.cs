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

partial class v1_package {

partial struct NodeSystemInfoApplyConfiguration {
    public ж<@string> MachineID; /*`json:"machineID,omitempty"`*/
    public ж<@string> SystemUUID; /*`json:"systemUUID,omitempty"`*/
    public ж<@string> BootID; /*`json:"bootID,omitempty"`*/
    public ж<@string> KernelVersion; /*`json:"kernelVersion,omitempty"`*/
    public ж<@string> OSImage; /*`json:"osImage,omitempty"`*/
    public ж<@string> ContainerRuntimeVersion; /*`json:"containerRuntimeVersion,omitempty"`*/
    public ж<@string> KubeletVersion; /*`json:"kubeletVersion,omitempty"`*/
    public ж<@string> KubeProxyVersion; /*`json:"kubeProxyVersion,omitempty"`*/
    public ж<@string> OperatingSystem; /*`json:"operatingSystem,omitempty"`*/
    public ж<@string> Architecture; /*`json:"architecture,omitempty"`*/
    public ж<NodeSwapStatusApplyConfiguration> Swap; /*`json:"swap,omitempty"`*/
    public ж<bool> RunningInUserNamespace; /*`json:"runningInUserNamespace,omitempty"`*/
}

public static ж<NodeSystemInfoApplyConfiguration> NodeSystemInfo() {
    return Ꮡ(new NodeSystemInfoApplyConfiguration());
}

internal static ж<NodeSystemInfoApplyConfiguration> WithMachineID⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MachineID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithSystemUUID⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SystemUUID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithBootID⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BootID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithKernelVersion⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.KernelVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithOSImage⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.OSImage = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithContainerRuntimeVersion⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ContainerRuntimeVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithKubeletVersion⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.KubeletVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithKubeProxyVersion⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.KubeProxyVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithOperatingSystem⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.OperatingSystem = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithArchitecture⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Architecture = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithSwap⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, ж<NodeSwapStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Swap = value;
    return Ꮡb;
}

internal static ж<NodeSystemInfoApplyConfiguration> WithRunningInUserNamespace⁔(/*this*/ ж<NodeSystemInfoApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RunningInUserNamespace = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
