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

namespace go.k8s.io.client_go.util;

using io = io_package;
using http = net.http_package;
using url = net.url_package;
using reflect = reflect_package;
using sync = sync_package;
using net;
using ꓸꓸꓸany = variadic<any>;

partial class testing_package {

partial interface TestInterface {
    void Errorf(@string format, params ꓸꓸꓸany argsʗp);
    void Logf(@string format, params ꓸꓸꓸany argsʗp);
}

partial interface LogInterface {
    void Logf(@string format, params ꓸꓸꓸany argsʗp);
}

partial struct FakeHandler {
    public ж<http.Request> RequestReceived;
    public @string RequestBody;
    public nint StatusCode;
    public @string ResponseBody;
    public LogInterface T;
    internal sync.Mutex @lock;
    internal nint requestCount;
    internal bool hasBeenChecked;
    public Func<@string, url.URL, bool> SkipRequestFn;
}

internal static void SetResponseBody⁔(/*this*/ ж<FakeHandler> Ꮡf, @string responseBody) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.ResponseBody = responseBody;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void ServeHTTP⁔(/*this*/ ж<FakeHandler> Ꮡf, http.ResponseWriter response, ж<http.Request> Ꮡrequest) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();
    ref var request = ref Ꮡrequest.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    if (f.SkipRequestFn != nil && f.SkipRequestFn(request.Method, request.URL.Value)) {
        response.Header().Set("Content-Type", "application/json");
        response.WriteHeader(f.StatusCode);
        response.Write(slice<byte>(f.ResponseBody));
        return;
    }

    f.requestCount++;
    if (f.hasBeenChecked) {
        throw panic("got request after having been validated");
    }

    f.RequestReceived = Ꮡrequest;
    response.Header().Set("Content-Type", "application/json");
    response.WriteHeader(f.StatusCode);
    response.Write(slice<byte>(f.ResponseBody));

    var (bodyReceived, err) = io.ReadAll(request.Body);
    if (err != nil && f.T != nil) {
        f.T.Logf("Received read error: %v", err);
    }
    f.RequestBody = (@string)bodyReceived;
    if (f.T != nil) {
        f.T.Logf("request body: %s", f.RequestBody);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static bool ValidateRequestCount⁔(/*this*/ ж<FakeHandler> Ꮡf, TestInterface t, nint count) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    var ok = true;
    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    if (f.requestCount != count) {
        ok = false;
        t.Errorf("Expected %d call, but got %d. Only the last call is recorded and checked.", count, f.requestCount);
    }
    f.hasBeenChecked = true;
    return ok;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void ValidateRequest⁔(/*this*/ ж<FakeHandler> Ꮡf, TestInterface t, @string expectedPath, @string expectedMethod, ж<@string> Ꮡbody) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();
    ref var body = ref Ꮡbody.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    if (f.requestCount != 1) {
        t.Logf("Expected 1 call, but got %v. Only the last call is recorded and checked.", f.requestCount);
    }
    f.hasBeenChecked = true;

    var (expectURL, err) = url.Parse(expectedPath);
    if (err != nil) {
        t.Errorf("Couldn't parse %v as a URL.", expectedPath);
    }
    if (f.RequestReceived == nil) {
        t.Errorf("Unexpected nil request received for %s", expectedPath);
        return;
    }
    if (f.RequestReceived.URL.Path != expectURL.Path) {
        t.Errorf("Unexpected request path for request %#v, received: %q, expected: %q", f.RequestReceived.OrTypedNil(), f.RequestReceived.URL.Path, expectURL.Path);
    }
    var (e, a) = (expectURL.Query(), f.RequestReceived.URL.Query()); if (!reflect.DeepEqual(e, a)) {
        t.Errorf("Unexpected query for request %#v, received: %q, expected: %q", f.RequestReceived.OrTypedNil(), a, e);
    }
    if (f.RequestReceived.Method != expectedMethod) {
        t.Errorf("Unexpected method: %q, expected: %q", f.RequestReceived.Method, expectedMethod);
    }
    if (Ꮡbody != nil) {
        if (body != f.RequestBody) {
            t.Errorf("Received body:\n%s\n Doesn't match expected body:\n%s", f.RequestBody, body);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

} // end testing_package
