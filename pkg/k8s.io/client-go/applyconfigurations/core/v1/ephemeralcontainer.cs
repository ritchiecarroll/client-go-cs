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

partial struct EphemeralContainerApplyConfiguration {
    /*embed*/ public EphemeralContainerCommonApplyConfiguration EphemeralContainerCommonApplyConfiguration; /*`json:""`*/
    public ж<@string> TargetContainerName; /*`json:"targetContainerName,omitempty"`*/
}

public static ж<EphemeralContainerApplyConfiguration> EphemeralContainer() {
    return Ꮡ(new EphemeralContainerApplyConfiguration());
}

internal static ж<EphemeralContainerApplyConfiguration> WithName⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithImage⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.Image = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithCommand⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.EphemeralContainerCommonApplyConfiguration.Command = append(b.EphemeralContainerCommonApplyConfiguration.Command, values[i]);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithArgs⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.EphemeralContainerCommonApplyConfiguration.Args = append(b.EphemeralContainerCommonApplyConfiguration.Args, values[i]);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithWorkingDir⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.WorkingDir = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithPorts⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerPortApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPorts");
        }
        b.EphemeralContainerCommonApplyConfiguration.Ports = append(b.EphemeralContainerCommonApplyConfiguration.Ports, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithEnvFrom⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvFromSourceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEnvFrom");
        }
        b.EphemeralContainerCommonApplyConfiguration.EnvFrom = append(b.EphemeralContainerCommonApplyConfiguration.EnvFrom, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithEnv⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvVarApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEnv");
        }
        b.EphemeralContainerCommonApplyConfiguration.Env = append(b.EphemeralContainerCommonApplyConfiguration.Env, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithResources⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.EphemeralContainerCommonApplyConfiguration.Resources = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithResizePolicy⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerResizePolicyApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResizePolicy");
        }
        b.EphemeralContainerCommonApplyConfiguration.ResizePolicy = append(b.EphemeralContainerCommonApplyConfiguration.ResizePolicy, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithRestartPolicy⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, corev1.ContainerRestartPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.RestartPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithRestartPolicyRules⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerRestartRuleApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRestartPolicyRules");
        }
        b.EphemeralContainerCommonApplyConfiguration.RestartPolicyRules = append(b.EphemeralContainerCommonApplyConfiguration.RestartPolicyRules, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithVolumeMounts⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeMountApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVolumeMounts");
        }
        b.EphemeralContainerCommonApplyConfiguration.VolumeMounts = append(b.EphemeralContainerCommonApplyConfiguration.VolumeMounts, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithVolumeDevices⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeDeviceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVolumeDevices");
        }
        b.EphemeralContainerCommonApplyConfiguration.VolumeDevices = append(b.EphemeralContainerCommonApplyConfiguration.VolumeDevices, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithLivenessProbe⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.EphemeralContainerCommonApplyConfiguration.LivenessProbe = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithReadinessProbe⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.EphemeralContainerCommonApplyConfiguration.ReadinessProbe = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithStartupProbe⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.EphemeralContainerCommonApplyConfiguration.StartupProbe = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithLifecycle⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<LifecycleApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.EphemeralContainerCommonApplyConfiguration.Lifecycle = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithTerminationMessagePath⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.TerminationMessagePath = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithTerminationMessagePolicy⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, corev1.TerminationMessagePolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.TerminationMessagePolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithImagePullPolicy⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, corev1.PullPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.ImagePullPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithSecurityContext⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<SecurityContextApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.EphemeralContainerCommonApplyConfiguration.SecurityContext = value;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithStdin⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.Stdin = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithStdinOnce⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.StdinOnce = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithTTY⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EphemeralContainerCommonApplyConfiguration.TTY = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EphemeralContainerApplyConfiguration> WithTargetContainerName⁔(/*this*/ ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TargetContainerName = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
