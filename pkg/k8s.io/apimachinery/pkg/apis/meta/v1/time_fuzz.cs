/*
Copyright 2020 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using rand = math.rand_package;
using time = time_package;
using randfill = sigs.k8s.io.randfill_package;
using math;
using sigs.k8s.io;

partial class v1_package {

internal static void RandFill⁔(/*this*/ ж<Time> Ꮡt, ж<rand.Rand> Ꮡr) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡt == nil) {
        return;
    }
    t.ΔTime = time.Unix(r.Int63n(31536000000L), 0);
}

internal static randfill.SimpleSelfFiller _ᴛ5ʗ = new TimeжSimpleSelfFiller(Ꮡ(new Time()));

} // end v1_package
