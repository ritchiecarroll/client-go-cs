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

namespace go.k8s.io.client_go.kubernetes.typed.core;

using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;

partial class v1_package {

partial interface ServiceExpansion {
    restclient.ResponseWrapper ProxyGet(@string scheme, @string name, @string port, @string path, map<@string, @string> @params);
}

internal static restclient.ResponseWrapper ProxyGet⁔(/*this*/ ref services c, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) {
    var request = c.GetClient().Get().Namespace(c.GetNamespace()).Resource("services").SubResource("proxy").Name(net.JoinSchemeNamePort(scheme, name, port)).Suffix(path);
    foreach (var (k, v) in @params) {
        request = request.Param(k, v);
    }
    return new restclient.RequestжResponseWrapper(request);
}

} // end v1_package
