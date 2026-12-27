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
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжContainerPortApplyConfiguration = variadic<ж<v1_package.ContainerPortApplyConfiguration>>;
using ꓸꓸꓸжContainerResizePolicyApplyConfiguration = variadic<ж<v1_package.ContainerResizePolicyApplyConfiguration>>;
using ꓸꓸꓸжContainerRestartRuleApplyConfiguration = variadic<ж<v1_package.ContainerRestartRuleApplyConfiguration>>;
using ꓸꓸꓸжEnvFromSourceApplyConfiguration = variadic<ж<v1_package.EnvFromSourceApplyConfiguration>>;
using ꓸꓸꓸжEnvVarApplyConfiguration = variadic<ж<v1_package.EnvVarApplyConfiguration>>;
using ꓸꓸꓸжVolumeDeviceApplyConfiguration = variadic<ж<v1_package.VolumeDeviceApplyConfiguration>>;
using ꓸꓸꓸжVolumeMountApplyConfiguration = variadic<ж<v1_package.VolumeMountApplyConfiguration>>;

partial class v1_package {

partial struct EphemeralContainerCommonApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<@string> Image; /*`json:"image,omitempty"`*/
    public slice<@string> Command; /*`json:"command,omitempty"`*/
    public slice<@string> Args; /*`json:"args,omitempty"`*/
    public ж<@string> WorkingDir; /*`json:"workingDir,omitempty"`*/
    public slice<ContainerPortApplyConfiguration> Ports; /*`json:"ports,omitempty"`*/
    public slice<EnvFromSourceApplyConfiguration> EnvFrom; /*`json:"envFrom,omitempty"`*/
    public slice<EnvVarApplyConfiguration> Env; /*`json:"env,omitempty"`*/
    public ж<ResourceRequirementsApplyConfiguration> Resources; /*`json:"resources,omitempty"`*/
    public slice<ContainerResizePolicyApplyConfiguration> ResizePolicy; /*`json:"resizePolicy,omitempty"`*/
    public ж<corev1.ContainerRestartPolicy> RestartPolicy; /*`json:"restartPolicy,omitempty"`*/
    public slice<ContainerRestartRuleApplyConfiguration> RestartPolicyRules; /*`json:"restartPolicyRules,omitempty"`*/
    public slice<VolumeMountApplyConfiguration> VolumeMounts; /*`json:"volumeMounts,omitempty"`*/
    public slice<VolumeDeviceApplyConfiguration> VolumeDevices; /*`json:"volumeDevices,omitempty"`*/
    public ж<ProbeApplyConfiguration> LivenessProbe; /*`json:"livenessProbe,omitempty"`*/
    public ж<ProbeApplyConfiguration> ReadinessProbe; /*`json:"readinessProbe,omitempty"`*/
    public ж<ProbeApplyConfiguration> StartupProbe; /*`json:"startupProbe,omitempty"`*/
    public ж<LifecycleApplyConfiguration> Lifecycle; /*`json:"lifecycle,omitempty"`*/
    public ж<@string> TerminationMessagePath; /*`json:"terminationMessagePath,omitempty"`*/
    public ж<corev1.TerminationMessagePolicy> TerminationMessagePolicy; /*`json:"terminationMessagePolicy,omitempty"`*/
    public ж<corev1.PullPolicy> ImagePullPolicy; /*`json:"imagePullPolicy,omitempty"`*/
    public ж<SecurityContextApplyConfiguration> SecurityContext; /*`json:"securityContext,omitempty"`*/
    public ж<bool> Stdin; /*`json:"stdin,omitempty"`*/
    public ж<bool> StdinOnce; /*`json:"stdinOnce,omitempty"`*/
    public ж<bool> TTY; /*`json:"tty,omitempty"`*/
}

public static ж<EphemeralContainerCommonApplyConfiguration> EphemeralContainerCommon() {
    return Ꮡ(new EphemeralContainerCommonApplyConfiguration());
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithName⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithImage⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Image = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithCommand⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Command = append(b.Command, values[i]);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithArgs⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Args = append(b.Args, values[i]);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithWorkingDir⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.WorkingDir = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithPorts⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerPortApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPorts");
        }
        b.Ports = append(b.Ports, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithEnvFrom⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvFromSourceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEnvFrom");
        }
        b.EnvFrom = append(b.EnvFrom, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithEnv⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvVarApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEnv");
        }
        b.Env = append(b.Env, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithResources⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resources = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithResizePolicy⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerResizePolicyApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResizePolicy");
        }
        b.ResizePolicy = append(b.ResizePolicy, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithRestartPolicy⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, corev1.ContainerRestartPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RestartPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithRestartPolicyRules⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerRestartRuleApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRestartPolicyRules");
        }
        b.RestartPolicyRules = append(b.RestartPolicyRules, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithVolumeMounts⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeMountApplyConfiguration valuesʗp) {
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

internal static ж<EphemeralContainerCommonApplyConfiguration> WithVolumeDevices⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeDeviceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVolumeDevices");
        }
        b.VolumeDevices = append(b.VolumeDevices, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithLivenessProbe⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.LivenessProbe = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithReadinessProbe⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ReadinessProbe = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithStartupProbe⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.StartupProbe = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithLifecycle⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<LifecycleApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Lifecycle = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithTerminationMessagePath⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TerminationMessagePath = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithTerminationMessagePolicy⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, corev1.TerminationMessagePolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TerminationMessagePolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithImagePullPolicy⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, corev1.PullPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ImagePullPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithSecurityContext⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<SecurityContextApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecurityContext = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithStdin⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Stdin = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithStdinOnce⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StdinOnce = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerCommonApplyConfiguration> WithTTY⁔(/*this*/ ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TTY = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
