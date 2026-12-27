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

namespace go.k8s.io.apimachinery.pkg.api;

partial class resource_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Quantity> Ꮡin, ж<Quantity> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = Ꮡin.DeepCopy();
    return;
}

internal static void DeepCopyInto⁔(/*this*/ ref QuantityValue @in, ж<QuantityValue> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Quantity = @in.Quantity.DeepCopy();
    return;
}

internal static ж<QuantityValue> DeepCopy⁔(/*this*/ ж<QuantityValue> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<QuantityValue>();
    @in.DeepCopyInto(@out);
    return @out;
}

} // end resource_package
