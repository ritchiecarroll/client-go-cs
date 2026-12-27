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

namespace go.k8s.io.client_go.kubernetes.typed.rbac;

using http = net.http_package;
using rbacv1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;

partial class v1alpha1_package {

partial interface RbacV1alpha1Interface :
    ClusterRolesGetter,
    ClusterRoleBindingsGetter,
    RolesGetter,
    RoleBindingsGetter
{
    rest.Interface RESTClient();
}

partial struct RbacV1alpha1Client {
    internal rest.Interface restClient;
}

internal static ClusterRoleInterface ClusterRoles⁔(/*this*/ ж<RbacV1alpha1Client> Ꮡc) {
    return new clusterRolesжClusterRoleInterface(newClusterRoles(Ꮡc));
}

internal static ClusterRoleBindingInterface ClusterRoleBindings⁔(/*this*/ ж<RbacV1alpha1Client> Ꮡc) {
    return new clusterRoleBindingsжClusterRoleBindingInterface(newClusterRoleBindings(Ꮡc));
}

internal static RoleInterface Roles⁔(/*this*/ ж<RbacV1alpha1Client> Ꮡc, @string @namespace) {
    return new rolesжRoleInterface(newRoles(Ꮡc, @namespace));
}

internal static RoleBindingInterface RoleBindings⁔(/*this*/ ж<RbacV1alpha1Client> Ꮡc, @string @namespace) {
    return new roleBindingsжRoleBindingInterface(newRoleBindings(Ꮡc, @namespace));
}

public static (ж<RbacV1alpha1Client>, error) NewForConfig(ж<rest.Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<rest.Config>(c, out var Ꮡconfig);
    setConfigDefaults(ref config);
    var (httpClient, err) = rest.HTTPClientFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }
    return NewForConfigAndClient(Ꮡconfig, httpClient);
}

public static (ж<RbacV1alpha1Client>, error) NewForConfigAndClient(ж<rest.Config> Ꮡc, ж<http.Client> h) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<rest.Config>(c, out var Ꮡconfig);
    setConfigDefaults(ref config);
    var (client, err) = rest.RESTClientForConfigAndClient(Ꮡconfig, h);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new RbacV1alpha1Client(new rest.RESTClientжInterface(client))), default);
}

public static ж<RbacV1alpha1Client> NewForConfigOrDie(ж<rest.Config> c) {
    var (client, err) = NewForConfig(c);
    if (err != nil) {
        throw panic(err);
    }
    return client;
}

public static ж<RbacV1alpha1Client> New(rest.Interface c) {
    return Ꮡ(new RbacV1alpha1Client(c));
}

internal static void setConfigDefaults(ref rest.Config config) {
    ref var gv = ref heap<k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>(rbacv1alpha1.SchemeGroupVersion, out var Ꮡgv);
    config.GroupVersion = Ꮡgv;
    config.APIPath = "/apis";
    config.NegotiatedSerializer = rest.CodecFactoryForGeneratedClient(scheme.Scheme, scheme.Codecs).WithoutConversion();

    if (config.UserAgent == ""u8) {
        config.UserAgent = rest.DefaultKubernetesUserAgent();
    }
}

internal static rest.Interface RESTClient⁔(/*this*/ ж<RbacV1alpha1Client> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return default;
    }
    return c.restClient;
}

} // end v1alpha1_package
