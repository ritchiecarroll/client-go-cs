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

namespace go.k8s.io.client_go.applyconfigurations.apiserverinternal;

using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha1_package {

partial struct ServerStorageVersionApplyConfiguration {
    public ж<@string> APIServerID; /*`json:"apiServerID,omitempty"`*/
    public ж<@string> EncodingVersion; /*`json:"encodingVersion,omitempty"`*/
    public slice<@string> DecodableVersions; /*`json:"decodableVersions,omitempty"`*/
    public slice<@string> ServedVersions; /*`json:"servedVersions,omitempty"`*/
}

public static ж<ServerStorageVersionApplyConfiguration> ServerStorageVersion() {
    return Ꮡ(new ServerStorageVersionApplyConfiguration());
}

internal static ж<ServerStorageVersionApplyConfiguration> WithAPIServerID⁔(/*this*/ ж<ServerStorageVersionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.APIServerID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServerStorageVersionApplyConfiguration> WithEncodingVersion⁔(/*this*/ ж<ServerStorageVersionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EncodingVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServerStorageVersionApplyConfiguration> WithDecodableVersions⁔(/*this*/ ж<ServerStorageVersionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.DecodableVersions = append(b.DecodableVersions, values[i]);
    }
    return Ꮡb;
}

internal static ж<ServerStorageVersionApplyConfiguration> WithServedVersions⁔(/*this*/ ж<ServerStorageVersionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.ServedVersions = append(b.ServedVersions, values[i]);
    }
    return Ꮡb;
}

} // end v1alpha1_package
