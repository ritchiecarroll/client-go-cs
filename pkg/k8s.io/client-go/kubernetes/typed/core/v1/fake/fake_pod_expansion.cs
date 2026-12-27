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

using bytes = bytes_package;
using context = context_package;
using fmt = fmt_package;
using io = io_package;
using http = net.http_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using policyv1 = global::go.k8s.io.api.policy.v1_package;
using policyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using fakerest = global::go.k8s.io.client_go.rest.fake_package;
using core = global::go.k8s.io.client_go.testing_package;
using fake = global::go.k8s.io.client_go.rest.fake_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.kubernetes;
using global::go.k8s.io.client_go.rest;
using net;
using rest = global::go.k8s.io.client_go.rest_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;
using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;

partial class fake_package {

internal static error Bind⁔(/*this*/ ref fakePods c, context.Context ctx, ж<v1.Binding> Ꮡbinding, metav1.CreateOptions opts) {
    ref var binding = ref Ꮡbinding.DerefOrNull();

    var action = new core.CreateActionImpl();
    action.Verb = "create";
    action.Namespace = binding.Namespace;
    action.Resource = c.Resource();
    action.Subresource = "binding";
    action.Object = new v1.BindingжObject(Ꮡbinding);

    var (_, err) = c.Fake.Value.Fake.Invokes(new testing_CreateActionImplᴠAction(action), new v1.BindingжObject(Ꮡbinding));
    return err;
}

internal static (ж<v1.Binding> result, error err) GetBinding⁔(/*this*/ ref fakePods c, @string name) {
    error err = default;

    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = core.NewGetSubresourceAction(evalᴛ1, evalᴛ2, "binding", name);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_GetActionImplᴠAction(evalᴛ3), new v1.BindingжObject(Ꮡ(new v1.Binding())));

    if (obj == nil) {
        return (default, err);
    }
    return (obj._<ж<v1.Binding>>(), err);
}

internal static ж<restclient.Request> GetLogs⁔(/*this*/ ref fakePods c, @string name, ж<v1.PodLogOptions> opts) {
    var action = new core.GenericActionImpl();
    action.Verb = "get";
    action.Namespace = c.Namespace();
    action.Resource = c.Resource();
    action.Subresource = "log";
    action.Value = opts.OrTypedNil();

    var defaultLogResponse = Ꮡ(new runtime.Unknown(Raw: slice<byte>("fake logs"u8)));
    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_GenericActionImplᴠAction(action), new runtime.UnknownжObject(defaultLogResponse));
    var logs = defaultLogResponse.Raw;
    if (err == nil) {
        var (unknown, ok) = obj._<ж<runtime.Unknown>>(ᐧ);
        if (!ok || unknown == nil) {
            err = fmt.Errorf("fake Pods.GetLogs expected reactor to return *runtime.Unknown, got %T"u8, obj);
        } else {
            logs = unknown.Raw;
        }
    }

        var errʗ1 = err;
        var logsʗ1 = logs;
    var fakeClient = Ꮡ(new fakerest.RESTClient(
        Client: fakerest.CreateHTTPClient([GoFunc("(*fakePods).GetLogs.func1")] (ж<http.Request> request) => {
            if (errʗ1 != nil) {
                return (default, errʗ1);
            }
            var resp = Ꮡ(new http.Response(
                StatusCode: http.StatusOK,
                Body: io.NopCloser(new bytes_ReaderжReader(bytes.NewReader(logsʗ1)))
            ));
            return (resp, default);
        }),
        NegotiatedSerializer: scheme.Codecs.WithoutConversion(),
        GroupVersion: c.Kind().GroupVersion(),
        VersionedAPIPath: fmt.Sprintf("/api/v1/namespaces/%s/pods/%s/log"u8, c.Namespace(), name)
    ));
    return fakeClient.Request();
}

internal static error Evict⁔(/*this*/ ref fakePods c, context.Context ctx, ж<policyv1beta1.Eviction> eviction) {
    return c.EvictV1beta1(ctx, eviction);
}

internal static error EvictV1⁔(/*this*/ ref fakePods c, context.Context ctx, ж<policyv1.Eviction> eviction) {
    var action = new core.CreateActionImpl();
    action.Verb = "create";
    action.Namespace = c.Namespace();
    action.Resource = c.Resource();
    action.Subresource = "eviction";
    action.Object = new policyv1.EvictionжObject(eviction);

    var (_, err) = c.Fake.Value.Fake.Invokes(new testing_CreateActionImplᴠAction(action), new policyv1.EvictionжObject(eviction));
    return err;
}

internal static error EvictV1beta1⁔(/*this*/ ref fakePods c, context.Context ctx, ж<policyv1beta1.Eviction> eviction) {
    var action = new core.CreateActionImpl();
    action.Verb = "create";
    action.Namespace = c.Namespace();
    action.Resource = c.Resource();
    action.Subresource = "eviction";
    action.Object = new policyv1beta1.EvictionжObject(eviction);

    var (_, err) = c.Fake.Value.Fake.Invokes(new testing_CreateActionImplᴠAction(action), new policyv1beta1.EvictionжObject(eviction));
    return err;
}

internal static restclient.ResponseWrapper ProxyGet⁔(/*this*/ ref fakePods c, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) {
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = core.NewProxyGetAction(evalᴛ1, evalᴛ2, scheme, name, port, path, @params);
    return c.Fake.Value.Fake.InvokesProxy(new testing_ProxyGetActionImplᴠAction(evalᴛ3));
}

} // end fake_package
