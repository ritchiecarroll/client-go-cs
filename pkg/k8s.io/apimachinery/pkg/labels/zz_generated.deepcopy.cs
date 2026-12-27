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

namespace go.k8s.io.apimachinery.pkg;

partial class labels_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Requirement> Ꮡin, ж<Requirement> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.strValues != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑstrValues, Ꮡout.ᏑstrValues);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<Requirement> DeepCopy⁔(/*this*/ ж<Requirement> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Requirement>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end labels_package
