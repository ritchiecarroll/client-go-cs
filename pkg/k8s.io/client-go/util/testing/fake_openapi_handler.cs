/*
Copyright 2021 The Kubernetes Authors.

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

using json = encoding.json_package;
using io = io_package;
using fs = global::go.io.fs_package;
using http = net.http_package;
using httptest = net.http.httptest_package;
using os = os_package;
using filepath = path.filepath_package;
using strings = strings_package;
using sync = sync_package;
using handler3 = global::go.k8s.io.kube_openapi.pkg.handler3_package;
using spec3 = global::go.k8s.io.kube_openapi.pkg.spec3_package;
using common = global::go.k8s.io.kube_openapi.pkg.common_package;
using encoding;
using global::go.io;
using global::go.k8s.io.kube_openapi.pkg;
using net;
using net.http;
using path;

partial class testing_package {

partial struct FakeOpenAPIServer {
    public ж<httptest.Server> HttpServer;
    public map<@string, ж<spec3.OpenAPI>> ServedDocuments;
    public map<@string, nint> RequestCounters;
}

public static (ж<FakeOpenAPIServer>, error) NewFakeOpenAPIV3Server(@string specsPath) {
    var mux = Ꮡ(new testMux(
        counts: new map<@string, nint>{}
    ));
    var server = httptest.NewServer(new testMuxжHandler(mux));

    var openAPIVersionedService = handler3.NewOpenAPIService();
    var err = openAPIVersionedService.RegisterOpenAPIV3VersionedService("/openapi/v3", new testMuxжPathHandlerByGroupVersion(mux));
    if (err != nil) {
        return (default, err);
    }

    var grouped = new map<@string, slice<byte>>();
    map<@string, ж<spec3.OpenAPI>> testV3Specs = new map<@string, ж<spec3.OpenAPI>>();

    var groupedʗ1 = grouped;
    [GoFunc("NewFakeOpenAPIV3Server.func1")] void addSpec(@string path) { GoFrame ᒐ = default; try {
        var (@file, errΔ1) = os.Open(path);
        if (errΔ1 != nil) {
            throw panic(errΔ1);
        }

        var fileʗ1 = @file;
        defer(() => fileʗ1.Close(), ref ᒐ);
        (var vals, errΔ1) = io.ReadAll(new os_FileжReader(@file));
        if (errΔ1 != nil) {
            throw panic(errΔ1);
        }

        (var rel, errΔ1) = filepath.Rel(specsPath, path);
        if (errΔ1 == nil) {
            groupedʗ1[rel.slice(0, (len(rel) - len(filepath.Ext(rel))))] = vals;
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

    var addSpecʗ1 = addSpec;
    filepath.WalkDir(specsPath, [GoFunc("NewFakeOpenAPIV3Server.func2")] (@string path, fs.DirEntry d, error errΔ2) => {
        if (filepath.Ext(path) != ".json"u8 || d.IsDir()) {
            return default;
        }

        addSpecʗ1(path);
        return default;
    });

    foreach (var (gv, jsonSpec) in grouped) {
        var spec = Ꮡ(new spec3.OpenAPI());
        err = json.Unmarshal(jsonSpec, spec.OrTypedNil());
        if (err != nil) {
            return (default, err);
        }

        testV3Specs[gv] = spec;
        openAPIVersionedService.UpdateGroupVersion(gv, spec);
    }

    return (Ꮡ(new FakeOpenAPIServer(
        HttpServer: server,
        ServedDocuments: testV3Specs,
        RequestCounters: mux.counts
    )), default);
}

partial struct testMux {
    internal sync.Mutex @lock;
    internal map<@string, http.Handler> prefixMap;
    internal map<@string, http.Handler> pathMap;
    internal map<@string, nint> counts;
}

internal static void Handle⁔(/*this*/ ж<testMux> Ꮡt, @string path, http.Handler handler) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;

    if (t.pathMap == nil) {
        t.pathMap = new map<@string, http.Handler>();
    }
    t.pathMap[path] = handler;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void HandlePrefix⁔(/*this*/ ж<testMux> Ꮡt, @string path, http.Handler handler) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;

    if (t.prefixMap == nil) {
        t.prefixMap = new map<@string, http.Handler>();
    }
    t.prefixMap[path] = handler;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void ServeHTTP⁔(/*this*/ ж<testMux> Ꮡt, http.ResponseWriter w, ж<http.Request> Ꮡreq) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    t.@lock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;

    if (t.counts == nil) {
        t.counts = new map<@string, nint>();
    }

    var (val, exists) = t.counts[req.URL.Path, ꟷ]; if (exists) {
        t.counts[req.URL.Path] = val + 1;
    } else {
        t.counts[req.URL.Path] = 1;
    }

    var (handler, ok) = t.pathMap[req.URL.Path, ꟷ]; if (ok) {
        handler.ServeHTTP(w, Ꮡreq);
        return;
    }

    foreach (var (k, v) in t.prefixMap) {
        if (strings.HasPrefix(req.URL.Path, k)) {
            v.ServeHTTP(w, Ꮡreq);
            return;
        }
    }

    w.WriteHeader(http.StatusNotFound);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

} // end testing_package
