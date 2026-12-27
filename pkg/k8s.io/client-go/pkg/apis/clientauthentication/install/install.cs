/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.pkg.apis.clientauthentication;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using clientauthentication = global::go.k8s.io.client_go.pkg.apis.clientauthentication_package;
using v1 = global::go.k8s.io.client_go.pkg.apis.clientauthentication.v1_package;
using v1beta1 = global::go.k8s.io.client_go.pkg.apis.clientauthentication.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go.pkg.apis;
using global::go.k8s.io.client_go.pkg.apis.clientauthentication;

partial class install_package {

public static partial void Install(ж<runtime.Scheme> scheme) {
    utilruntime.Must(clientauthentication.AddToScheme(scheme));
    utilruntime.Must(v1.AddToScheme(scheme));
    utilruntime.Must(v1beta1.AddToScheme(scheme));
}

} // end install_package
