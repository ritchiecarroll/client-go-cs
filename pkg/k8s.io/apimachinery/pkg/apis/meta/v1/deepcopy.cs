/*
Copyright 2019 The Kubernetes Authors.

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

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

internal static ж<TableRow> DeepCopy⁔(/*this*/ ж<TableRow> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }

    var @out = @new<TableRow>();

    if (@in.Cells != nil) {
        @out.Cells = new slice<any>(len(@in.Cells));
        foreach (var i in range(len(@in.Cells))) {
            var evalᴛ1 = runtime.DeepCopyJSONValue(@in.Cells[i]);
            @out.Cells[i] = evalᴛ1;
        }
    }

    if (@in.Conditions != nil) {
        @out.Conditions = new slice<TableRowCondition>(len(@in.Conditions));
        foreach (var i in range(len(@in.Conditions))) {
            @in.Conditions[i].DeepCopyInto(Ꮡ(@out.Conditions, i));
        }
    }

    Ꮡin.ᏑObject.DeepCopyInto(@out.ᏑObject);
    return @out;
}

} // end v1_package
