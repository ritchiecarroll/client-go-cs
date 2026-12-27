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

namespace go.k8s.io.client_go.applyconfigurations.resource;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;

partial class v1_package {

partial struct AllocatedDeviceStatusApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<@string> Pool; /*`json:"pool,omitempty"`*/
    public ж<@string> Device; /*`json:"device,omitempty"`*/
    public ж<@string> ShareID; /*`json:"shareID,omitempty"`*/
    public slice<metav1.ConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<runtime.RawExtension> Data; /*`json:"data,omitempty"`*/
    public ж<NetworkDeviceDataApplyConfiguration> NetworkData; /*`json:"networkData,omitempty"`*/
}

public static ж<AllocatedDeviceStatusApplyConfiguration> AllocatedDeviceStatus() {
    return Ꮡ(new AllocatedDeviceStatusApplyConfiguration());
}

internal static ж<AllocatedDeviceStatusApplyConfiguration> WithDriver⁔(/*this*/ ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AllocatedDeviceStatusApplyConfiguration> WithPool⁔(/*this*/ ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Pool = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AllocatedDeviceStatusApplyConfiguration> WithDevice⁔(/*this*/ ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Device = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AllocatedDeviceStatusApplyConfiguration> WithShareID⁔(/*this*/ ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ShareID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AllocatedDeviceStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) {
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

internal static ж<AllocatedDeviceStatusApplyConfiguration> WithData⁔(/*this*/ ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, runtime.RawExtension valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Data = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AllocatedDeviceStatusApplyConfiguration> WithNetworkData⁔(/*this*/ ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, ж<NetworkDeviceDataApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NetworkData = value;
    return Ꮡb;
}

} // end v1_package
