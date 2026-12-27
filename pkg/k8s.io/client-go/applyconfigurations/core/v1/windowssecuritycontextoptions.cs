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

partial struct WindowsSecurityContextOptionsApplyConfiguration {
    public ж<@string> GMSACredentialSpecName; /*`json:"gmsaCredentialSpecName,omitempty"`*/
    public ж<@string> GMSACredentialSpec; /*`json:"gmsaCredentialSpec,omitempty"`*/
    public ж<@string> RunAsUserName; /*`json:"runAsUserName,omitempty"`*/
    public ж<bool> HostProcess; /*`json:"hostProcess,omitempty"`*/
}

public static ж<WindowsSecurityContextOptionsApplyConfiguration> WindowsSecurityContextOptions() {
    return Ꮡ(new WindowsSecurityContextOptionsApplyConfiguration());
}

internal static ж<WindowsSecurityContextOptionsApplyConfiguration> WithGMSACredentialSpecName⁔(/*this*/ ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.GMSACredentialSpecName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WindowsSecurityContextOptionsApplyConfiguration> WithGMSACredentialSpec⁔(/*this*/ ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.GMSACredentialSpec = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WindowsSecurityContextOptionsApplyConfiguration> WithRunAsUserName⁔(/*this*/ ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RunAsUserName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WindowsSecurityContextOptionsApplyConfiguration> WithHostProcess⁔(/*this*/ ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostProcess = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
