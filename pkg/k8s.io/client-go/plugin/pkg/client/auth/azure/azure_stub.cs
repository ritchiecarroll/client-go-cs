/*
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.plugin.pkg.client.auth;

using errors = errors_package;
using rest = global::go.k8s.io.client_go.rest_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.klog.v2;

partial class azure_package {

internal static void init() {
    var err = rest.RegisterAuthProviderPlugin("azure", new rest.Factory(newAzureAuthProvider)); if (err != nil) {
        klog.Fatalf("Failed to register azure auth plugin: %v", err);
    }
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
private static readonly @string theAzureAuthPluginHasˢ = """
The azure auth plugin has been removed.
Please use the https://github.com/Azure/kubelogin kubectl/client-go credential plugin instead.
See https://kubernetes.io/docs/reference/access-authn-authz/authentication/#client-go-credential-plugins for further details
"""u8.Raw();

internal static (rest.AuthProvider, error) newAzureAuthProvider(@string _Δp0, map<@string, @string> _Δp1, rest.AuthProviderConfigPersister _Δp2) {
    return (default, errors.New(theAzureAuthPluginHasˢ));
}

} // end azure_package
