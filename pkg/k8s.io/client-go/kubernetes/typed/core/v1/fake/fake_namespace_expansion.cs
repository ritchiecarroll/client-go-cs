/*
Copyright 2014 The Kubernetes Authors.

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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using core = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

internal static (ж<v1.Namespace>, error) ΔFinalize⁔(/*this*/ ref fakeNamespaces c, context.Context ctx, ж<v1.Namespace> @namespace, metav1.UpdateOptions opts) {
    var action = new core.CreateActionImpl();
    action.Verb = "create";
    action.Resource = c.Resource();
    action.Subresource = "finalize";
    action.Object = new v1.NamespaceжObject(@namespace);

    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_CreateActionImplᴠAction(action), new v1.NamespaceжObject(@namespace));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<runtime.Object, ж<v1.Namespace>>(), err);
}

} // end fake_package
