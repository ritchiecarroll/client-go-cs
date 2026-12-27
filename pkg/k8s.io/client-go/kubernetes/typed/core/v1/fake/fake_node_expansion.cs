/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.kubernetes.typed.core.v1;

using context = context_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using core = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

internal static (ж<v1.Node>, error) PatchStatus⁔(/*this*/ ref fakeNodes c, context.Context _, @string nodeName, slice<byte> data) {
    types.PatchType pt = types.StrategicMergePatchType;
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = core.NewRootPatchSubresourceAction(evalᴛ1, nodeName, pt, data, "status");
    var (obj, err) = c.Fake.Value.Fake.Invokes(
        new testing_PatchActionImplᴠAction(evalᴛ2), new v1.NodeжObject(Ꮡ(new v1.Node())));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<runtime.Object, ж<v1.Node>>(), err);
}

} // end fake_package
