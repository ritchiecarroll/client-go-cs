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

using context = context_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using policyv1 = global::go.k8s.io.api.policy.v1_package;
using policyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.kubernetes;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;

partial class v1_package {

partial interface PodExpansion {
    error Bind(context.Context ctx, ж<v1.Binding> binding, metav1.CreateOptions opts);
    error Evict(context.Context ctx, ж<policyv1beta1.Eviction> eviction);
    error EvictV1(context.Context ctx, ж<policyv1.Eviction> eviction);
    error EvictV1beta1(context.Context ctx, ж<policyv1beta1.Eviction> eviction);
    ж<restclient.Request> GetLogs(@string name, ж<v1.PodLogOptions> opts);
    restclient.ResponseWrapper ProxyGet(@string scheme, @string name, @string port, @string path, map<@string, @string> @params);
}

internal static partial error Bind⁔(/*this*/ ref pods c, context.Context ctx, ж<v1.Binding> Ꮡbinding, metav1.CreateOptions optsʗp) {
    ref var binding = ref Ꮡbinding.DerefOrNull();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    return c.GetClient().Post().Namespace(c.GetNamespace()).Resource("pods").Name(binding.Name).VersionedParams(new metav1.CreateOptionsжObject(Ꮡopts), scheme.ParameterCodec).SubResource("binding").Body(Ꮡbinding.OrTypedNil()).Do(ctx).Error();
}

internal static partial error Evict⁔(/*this*/ ref pods c, context.Context ctx, ж<policyv1beta1.Eviction> Ꮡeviction) {
    ref var eviction = ref Ꮡeviction.DerefOrNull();

    return c.GetClient().Post().Namespace(c.GetNamespace()).Resource("pods").Name(eviction.Name).SubResource("eviction").Body(Ꮡeviction.OrTypedNil()).Do(ctx).Error();
}

internal static partial error EvictV1beta1⁔(/*this*/ ref pods c, context.Context ctx, ж<policyv1beta1.Eviction> Ꮡeviction) {
    ref var eviction = ref Ꮡeviction.DerefOrNull();

    return c.GetClient().Post().Namespace(c.GetNamespace()).Resource("pods").Name(eviction.Name).SubResource("eviction").Body(Ꮡeviction.OrTypedNil()).Do(ctx).Error();
}

internal static partial error EvictV1⁔(/*this*/ ref pods c, context.Context ctx, ж<policyv1.Eviction> Ꮡeviction) {
    ref var eviction = ref Ꮡeviction.DerefOrNull();

    return c.GetClient().Post().Namespace(c.GetNamespace()).Resource("pods").Name(eviction.Name).SubResource("eviction").Body(Ꮡeviction.OrTypedNil()).Do(ctx).Error();
}

internal static partial ж<restclient.Request> GetLogs⁔(/*this*/ ref pods c, @string name, ж<v1.PodLogOptions> opts) {
    return c.GetClient().Get().Namespace(c.GetNamespace()).Name(name).Resource("pods").SubResource("log").VersionedParams(new v1.PodLogOptionsжObject(opts), scheme.ParameterCodec);
}

internal static restclient.ResponseWrapper ProxyGet⁔(/*this*/ ref pods c, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) {
    var request = c.GetClient().Get().Namespace(c.GetNamespace()).Resource("pods").SubResource("proxy").Name(net.JoinSchemeNamePort(scheme, name, port)).Suffix(path);
    foreach (var (k, v) in @params) {
        request = request.Param(k, v);
    }
    return new restclient.RequestжResponseWrapper(request);
}

} // end v1_package
