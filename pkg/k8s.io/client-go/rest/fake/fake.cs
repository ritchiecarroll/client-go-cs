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

namespace go.k8s.io.client_go.rest;

using http = net.http_package;
using url = net.url_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using flowcontrol = global::go.k8s.io.client_go.util.flowcontrol_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.util;
using net;
using rest = global::go.k8s.io.client_go.rest_package;

partial class fake_package {

public static ж<http.Client> CreateHTTPClient(Func<ж<http.Request>, (ж<http.Response>, error)> roundTripper) {
    return Ꮡ(new http.Client(
        Transport: new roundTripperFuncᴠRoundTripper((roundTripper is {} fnᴛ1 ? new roundTripperFunc(fnᴛ1) : null))
    ));
}

internal delegate (ж<http.Response>, error) roundTripperFunc(ж<http.Request> _);

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ roundTripperFunc f, ж<http.Request> req) {
    return f(req);
}

partial struct RESTClient {
    public runtime.NegotiatedSerializer NegotiatedSerializer;
    public schema.GroupVersion GroupVersion;
    public @string VersionedAPIPath;
    public error Err;
    public ж<http.Request> Req;
    public ж<http.Client> Client;
    public ж<http.Response> Resp;
}

internal static ж<restclient.Request> Get⁔(/*this*/ ж<RESTClient> Ꮡc) {
    return Ꮡc.Verb("GET");
}

internal static ж<restclient.Request> Put⁔(/*this*/ ж<RESTClient> Ꮡc) {
    return Ꮡc.Verb("PUT");
}

internal static ж<restclient.Request> Patch⁔(/*this*/ ж<RESTClient> Ꮡc, types.PatchType pt) {
    return Ꮡc.Verb("PATCH").SetHeader("Content-Type", (@string)pt);
}

internal static ж<restclient.Request> Post⁔(/*this*/ ж<RESTClient> Ꮡc) {
    return Ꮡc.Verb("POST");
}

internal static ж<restclient.Request> Delete⁔(/*this*/ ж<RESTClient> Ꮡc) {
    return Ꮡc.Verb("DELETE");
}

internal static ж<restclient.Request> Verb⁔(/*this*/ ж<RESTClient> Ꮡc, @string verb) {
    return Ꮡc.Request().Verb(verb);
}

internal static schema.GroupVersion APIVersion⁔(/*this*/ ref RESTClient c) {
    return c.GroupVersion;
}

internal static flowcontrol.RateLimiter GetRateLimiter⁔(/*this*/ ref RESTClient c) {
    return default;
}

internal static ж<restclient.Request> Request⁔(/*this*/ ж<RESTClient> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    var evalᴛ1 = runtime.NewClientNegotiator(c.NegotiatedSerializer, c.GroupVersion);
    var config = new restclient.ClientContentConfig(
        ContentType: runtime.ContentTypeJSON,
        GroupVersion: c.GroupVersion,
        Negotiator: evalᴛ1
    );
    var evalᴛ2 = CreateHTTPClient(Ꮡc.@do);
    return restclient.NewRequestWithClient(Ꮡ(new url.URL(Scheme: "https", Host: "localhost")), c.VersionedAPIPath, config, evalᴛ2);
}

internal static (ж<http.Response>, error) do⁔(/*this*/ ref RESTClient c, ж<http.Request> req) {
    if (c.Err != nil) {
        return (default, c.Err);
    }
    c.Req = req;
    if (c.Client != nil) {
        return c.Client.Do(req);
    }
    return (c.Resp, default);
}

} // end fake_package
