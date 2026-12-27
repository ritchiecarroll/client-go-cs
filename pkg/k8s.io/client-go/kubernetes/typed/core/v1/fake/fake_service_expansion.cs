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

using restclient = global::go.k8s.io.client_go.rest_package;
using core = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

internal static restclient.ResponseWrapper ProxyGet⁔(/*this*/ ref fakeServices c, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) {
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = core.NewProxyGetAction(evalᴛ1, evalᴛ2, scheme, name, port, path, @params);
    return c.Fake.Value.Fake.InvokesProxy(new testing_ProxyGetActionImplᴠAction(evalᴛ3));
}

} // end fake_package
