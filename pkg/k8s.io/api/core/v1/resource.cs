/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.api.core;

using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using global::go.k8s.io.apimachinery.pkg.api;

partial class v1_package {

internal static @string String⁔(/*this*/ ResourceName rn) {
    return (@string)rn;
}

internal static ж<resource.Quantity> Cpu⁔(/*this*/ ref ResourceList rl) {
    return rl.Name(ResourceCPU, resource.DecimalSI);
}

internal static ж<resource.Quantity> Memory⁔(/*this*/ ref ResourceList rl) {
    return rl.Name(ResourceMemory, resource.BinarySI);
}

internal static ж<resource.Quantity> Storage⁔(/*this*/ ref ResourceList rl) {
    return rl.Name(ResourceStorage, resource.BinarySI);
}

internal static ж<resource.Quantity> Pods⁔(/*this*/ ref ResourceList rl) {
    return rl.Name(ResourcePods, resource.DecimalSI);
}

internal static ж<resource.Quantity> StorageEphemeral⁔(/*this*/ ref ResourceList rl) {
    return rl.Name(ResourceEphemeralStorage, resource.BinarySI);
}

internal static ж<resource.Quantity> Name⁔(/*this*/ ref ResourceList rl, ResourceName name, resource.Format defaultFormat) {
    ref var val = ref heap<resource.Quantity>(out var Ꮡval);
    (val, var ok) = (rl)[name, ꟷ]; if (ok) {
        return Ꮡval;
    }
    return Ꮡ(new resource.Quantity(Format: defaultFormat));
}

} // end v1_package
