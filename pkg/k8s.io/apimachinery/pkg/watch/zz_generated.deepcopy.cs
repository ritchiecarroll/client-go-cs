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

using global::go.k8s.io.apimachinery.pkg;
using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class watch_package {

internal static partial void DeepCopyInto⁔(/*this*/ ref Event @in, ж<Event> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Object != nil) {
        @out.Object = @in.Object.DeepCopyObject();
    }
    return;
}

internal static ж<Event> DeepCopy⁔(/*this*/ ж<Event> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Event>();
    @in.DeepCopyInto(@out);
    return @out;
}

} // end watch_package
