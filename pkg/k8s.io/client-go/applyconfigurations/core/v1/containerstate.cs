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

partial struct ContainerStateApplyConfiguration {
    public ж<ContainerStateWaitingApplyConfiguration> Waiting; /*`json:"waiting,omitempty"`*/
    public ж<ContainerStateRunningApplyConfiguration> Running; /*`json:"running,omitempty"`*/
    public ж<ContainerStateTerminatedApplyConfiguration> Terminated; /*`json:"terminated,omitempty"`*/
}

public static ж<ContainerStateApplyConfiguration> ContainerState() {
    return Ꮡ(new ContainerStateApplyConfiguration());
}

internal static ж<ContainerStateApplyConfiguration> WithWaiting⁔(/*this*/ ж<ContainerStateApplyConfiguration> Ꮡb, ж<ContainerStateWaitingApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Waiting = value;
    return Ꮡb;
}

internal static ж<ContainerStateApplyConfiguration> WithRunning⁔(/*this*/ ж<ContainerStateApplyConfiguration> Ꮡb, ж<ContainerStateRunningApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Running = value;
    return Ꮡb;
}

internal static ж<ContainerStateApplyConfiguration> WithTerminated⁔(/*this*/ ж<ContainerStateApplyConfiguration> Ꮡb, ж<ContainerStateTerminatedApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Terminated = value;
    return Ꮡb;
}

} // end v1_package
