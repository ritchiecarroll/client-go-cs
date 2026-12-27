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

namespace go.k8s.io.client_go.kubernetes.typed.policy.v1beta1;

using context = context_package;
using policy = global::go.k8s.io.api.policy.v1beta1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using core = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using testing = global::go.k8s.io.client_go.testing_package;
using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;

partial class fake_package {

internal static error Evict⁔(/*this*/ ref fakeEvictions c, context.Context ctx, ж<policy.Eviction> eviction) {
    var action = new core.CreateActionImpl();
    action.Verb = "create";
    action.Namespace = c.FakeClient.Namespace();
    action.Resource = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "pods");
    action.Subresource = "eviction";
    action.Object = new policy.EvictionжObject(eviction);

    var (_, err) = c.Fake.Value.Fake.Invokes(new testing_CreateActionImplᴠAction(action), new policy.EvictionжObject(eviction));
    return err;
}

} // end fake_package
