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

using ꓸꓸꓸbool = variadic<bool>;
using ꓸꓸꓸint64 = variadic<int64>;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial struct DeviceAttributeApplyConfiguration {
    public ж<int64> IntValue; /*`json:"int,omitempty"`*/
    public ж<bool> BoolValue; /*`json:"bool,omitempty"`*/
    public ж<@string> StringValue; /*`json:"string,omitempty"`*/
    public ж<@string> VersionValue; /*`json:"version,omitempty"`*/
    public slice<int64> IntValues; /*`json:"ints,omitempty"`*/
    public slice<bool> BoolValues; /*`json:"bools,omitempty"`*/
    public slice<@string> StringValues; /*`json:"strings,omitempty"`*/
    public slice<@string> VersionValues; /*`json:"versions,omitempty"`*/
}

public static ж<DeviceAttributeApplyConfiguration> DeviceAttribute() {
    return Ꮡ(new DeviceAttributeApplyConfiguration());
}

internal static ж<DeviceAttributeApplyConfiguration> WithIntValue⁔(/*this*/ ж<DeviceAttributeApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IntValue = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceAttributeApplyConfiguration> WithBoolValue⁔(/*this*/ ж<DeviceAttributeApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BoolValue = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceAttributeApplyConfiguration> WithStringValue⁔(/*this*/ ж<DeviceAttributeApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StringValue = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceAttributeApplyConfiguration> WithVersionValue⁔(/*this*/ ж<DeviceAttributeApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VersionValue = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceAttributeApplyConfiguration> WithIntValues⁔(/*this*/ ж<DeviceAttributeApplyConfiguration> Ꮡb, params ꓸꓸꓸint64 valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.IntValues = append(b.IntValues, values[i]);
    }
    return Ꮡb;
}

internal static ж<DeviceAttributeApplyConfiguration> WithBoolValues⁔(/*this*/ ж<DeviceAttributeApplyConfiguration> Ꮡb, params ꓸꓸꓸbool valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.BoolValues = append(b.BoolValues, values[i]);
    }
    return Ꮡb;
}

internal static ж<DeviceAttributeApplyConfiguration> WithStringValues⁔(/*this*/ ж<DeviceAttributeApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.StringValues = append(b.StringValues, values[i]);
    }
    return Ꮡb;
}

internal static ж<DeviceAttributeApplyConfiguration> WithVersionValues⁔(/*this*/ ж<DeviceAttributeApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.VersionValues = append(b.VersionValues, values[i]);
    }
    return Ꮡb;
}

} // end v1beta1_package
