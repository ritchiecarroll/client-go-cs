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

using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1beta1ꓸSkipNodeOperation = variadic<global::go.k8s.io.api.resource.v1beta1_package.SkipNodeOperation>;
using ꓸꓸꓸжDeviceTolerationApplyConfiguration = variadic<ж<v1beta1_package.DeviceTolerationApplyConfiguration>>;

partial class v1beta1_package {

partial struct DeviceRequestAllocationResultApplyConfiguration {
    public ж<@string> Request; /*`json:"request,omitempty"`*/
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<@string> Pool; /*`json:"pool,omitempty"`*/
    public ж<@string> Device; /*`json:"device,omitempty"`*/
    public ж<bool> AdminAccess; /*`json:"adminAccess,omitempty"`*/
    public slice<DeviceTolerationApplyConfiguration> Tolerations; /*`json:"tolerations,omitempty"`*/
    public slice<@string> BindingConditions; /*`json:"bindingConditions,omitempty"`*/
    public slice<@string> BindingFailureConditions; /*`json:"bindingFailureConditions,omitempty"`*/
    public ж<types.UID> ShareID; /*`json:"shareID,omitempty"`*/
    public map<resourcev1beta1.QualifiedName, resource.Quantity> ConsumedCapacity; /*`json:"consumedCapacity,omitempty"`*/
    public slice<resourcev1beta1.SkipNodeOperation> SkipNodeOperations; /*`json:"skipNodeOperations,omitempty"`*/
}

public static ж<DeviceRequestAllocationResultApplyConfiguration> DeviceRequestAllocationResult() {
    return Ꮡ(new DeviceRequestAllocationResultApplyConfiguration());
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithRequest⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Request = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithDriver⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithPool⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Pool = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithDevice⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Device = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithAdminAccess⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AdminAccess = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithTolerations⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceTolerationApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTolerations");
        }
        b.Tolerations = append(b.Tolerations, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithBindingConditions⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.BindingConditions = append(b.BindingConditions, values[i]);
    }
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithBindingFailureConditions⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.BindingFailureConditions = append(b.BindingFailureConditions, values[i]);
    }
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithShareID⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ShareID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithConsumedCapacity⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, map<resourcev1beta1.QualifiedName, resource.Quantity> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.ConsumedCapacity == nil && len(entries) > 0) {
        b.ConsumedCapacity = new map<resourcev1beta1.QualifiedName, resource.Quantity>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.ConsumedCapacity[k] = v;
    }
    return Ꮡb;
}

internal static ж<DeviceRequestAllocationResultApplyConfiguration> WithSkipNodeOperations⁔(/*this*/ ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta1ꓸSkipNodeOperation valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.SkipNodeOperations = append(b.SkipNodeOperations, values[i]);
    }
    return Ꮡb;
}

} // end v1beta1_package
