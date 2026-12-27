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

namespace go.k8s.io.kube_openapi.pkg;

using bytes = bytes_package;
using sha512 = crypto.sha512_package;
using json = encoding.json_package;
using fmt = fmt_package;
using http = net.http_package;
using url = net.url_package;
using path = path_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using openapi_v3 = github.com.google.gnostic_models.openapiv3.openapi_v3_package;
using uuid = github.com.google.uuid_package;
using goautoneg = github.com.munnerz.goautoneg_package;
using proto = google.golang.org.protobuf.proto_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using cached = global::go.k8s.io.kube_openapi.pkg.cached_package;
using common = global::go.k8s.io.kube_openapi.pkg.common_package;
using spec3 = global::go.k8s.io.kube_openapi.pkg.spec3_package;
using crypto;
using encoding;
using github.com.google;
using github.com.munnerz;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.kube_openapi.pkg;
using google.golang.org.protobuf;
using io = io_package;
using net;
using protoreflect = google.golang.org.protobuf.reflect.protoreflect_package;

partial class handler3_package {

internal static readonly @string subTypeProtobufDeprecated = "com.github.proto-openapi.spec.v3@v1.0+protobuf"u8;
internal static readonly @string subTypeProtobuf = "com.github.proto-openapi.spec.v3.v1.0+protobuf"u8;
internal static readonly @string subTypeJSON = "json"u8;

partial struct OpenAPIV3Discovery {
    public map<@string, OpenAPIV3DiscoveryGroupVersion> Paths; /*`json:"paths"`*/
}

partial struct OpenAPIV3DiscoveryGroupVersion {
    public @string ServerRelativeURL; /*`json:"serverRelativeURL"`*/
}

public static (slice<byte>, error) ToV3ProtoBinary(slice<byte> json) {
    var (document, err) = openapi_v3.ParseDocument(json);
    if (err != nil) {
        return (default, err);
    }
    return proto.Marshal(new openapi_v3.DocumentжProtoMessage(document));
}

partial struct timedSpec {
    internal slice<byte> spec;
    internal time.Time lastModified;
}

partial struct openAPIV3Group {
    internal cached.LastSuccess<ж<spec3.OpenAPI>> specCache;
    internal cached.Value<timedSpec> pbCache;
    internal cached.Value<timedSpec> jsonCache;
}

internal static ж<openAPIV3Group> newOpenAPIV3Group() {
    var o = Ꮡ(new openAPIV3Group());
    o.jsonCache = cached.Transform<ж<spec3.OpenAPI>, timedSpec>([GoFunc("newOpenAPIV3Group.func1")] (ж<spec3.OpenAPI> spec, @string etag, error err) => {
        if (err != nil) {
            return (new timedSpec(), "", err);
        }
        (var jsonΔ1, err) = json.Marshal(spec.OrTypedNil());
        if (err != nil) {
            return (new timedSpec(), "", err);
        }
        return (new timedSpec(spec: jsonΔ1, lastModified: time.Now()), computeETag(jsonΔ1), default);
    }, new cached_LastSuccessжValue<ж<k8s.io.kube_openapi.pkg.spec3_package.OpenAPI>>(o.ᏑspecCache));
    o.pbCache = cached.Transform<timedSpec, timedSpec>([GoFunc("newOpenAPIV3Group.func2")] (timedSpec, @string, error) (timedSpec ts, @string etag, error err) => {
        if (err != nil) {
            return (new timedSpec(), "", err);
        }
        (var proto, err) = ToV3ProtoBinary(ts.spec);
        if (err != nil) {
            return (new timedSpec(), "", err);
        }
        return (new timedSpec(spec: proto, lastModified: ts.lastModified), etag, default);
    }, o.jsonCache);
    return o;
}

internal static void UpdateSpec⁔(/*this*/ ж<openAPIV3Group> Ꮡo, cached.Value<ж<spec3.OpenAPI>> openapi) {
    Ꮡo.ᏑspecCache.of(cached.LastSuccess<ж<spec3.OpenAPI>>.ᏑAtomic).Store(openapi);
}

partial struct OpenAPIService {
    internal sync.Mutex mutex;
    internal map<@string, ж<openAPIV3Group>> v3Schema;
    internal cached.LastSuccess<timedSpec> discoveryCache;
}

internal static @string computeETag(slice<byte> data) {
    if (data == nil) {
        return "";
    }
    return fmt.Sprintf("%X"u8, sha512.Sum512(data));
}

internal static @string constructServerRelativeURL(@string gvString, @string etag) {
    var u = new url.URL(Path: path.Join("/openapi/v3", gvString));
    var query = new url.Values(new map<@string, slice<@string>>{});
    query.Set("hash", etag);
    u.RawQuery = query.Encode();
    return u.String();
}

public static ж<OpenAPIService> NewOpenAPIService() {
    var o = Ꮡ(new OpenAPIService());
    o.v3Schema = new map<@string, ж<openAPIV3Group>>();
    o.ᏑdiscoveryCache.of(cached.LastSuccess<timedSpec>.ᏑAtomic).Store(o.buildDiscoveryCacheLocked());
    return o;
}

internal static cached.Value<timedSpec> buildDiscoveryCacheLocked⁔(/*this*/ ref OpenAPIService o) {
    var caches = new map<@string, cached.Value<timedSpec>>(len(o.v3Schema));
    foreach (var (gvName, group) in o.v3Schema) {
        caches[gvName] = group.jsonCache;
    }
    return cached.Merge<@string, timedSpec, timedSpec>([GoFunc("(*OpenAPIService).buildDiscoveryCacheLocked.func1")] (timedSpec, @string, error) (map<@string, cached.Result<timedSpec>> results) => {
        var discovery = Ꮡ(new OpenAPIV3Discovery(Paths: new map<@string, OpenAPIV3DiscoveryGroupVersion>()));
        foreach (var (gvName, result) in results) {
            if (result.Err != nil) {
                return (new timedSpec(), "", result.Err);
            }
            var evalᴛ1 = constructServerRelativeURL(gvName, result.Etag);
            discovery.Paths[gvName] = new OpenAPIV3DiscoveryGroupVersion(
                ServerRelativeURL: evalᴛ1
            );
        }
        var (j, err) = json.Marshal(discovery.OrTypedNil());
        if (err != nil) {
            return (new timedSpec(), "", err);
        }
        return (new timedSpec(spec: j, lastModified: time.Now()), computeETag(j), default);
    }, caches);
}

internal static (slice<byte>, @string, time.Time, error) getSingleGroupBytes⁔(/*this*/ ж<OpenAPIService> Ꮡo, @string getType, @string group) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var o = ref Ꮡo.DerefOrNull();

    o.mutex.Lock();
    /* defer o.mutex.Unlock() */ ᒐd1 = true;
    var (v, ok) = o.v3Schema[group, ꟷ];
    if (!ok) {
        return (default, "", time.Now(), fmt.Errorf("Cannot find CRD group %s"u8, group));
    }
    switch (ᐧ) {
    case {} when getType == subTypeJSON: {
        var (ts, etag, err) = v.jsonCache.Get();
        return (ts.spec, etag, ts.lastModified, err);
    }
    case {} when getType == subTypeProtobuf || getType == subTypeProtobufDeprecated: {
        var (ts, etag, err) = v.pbCache.Get();
        return (ts.spec, etag, ts.lastModified, err);
    }
    default: {
        return (default, "", time.Now(), fmt.Errorf("Invalid accept clause %s"u8, getType));
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡo.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static void UpdateGroupVersionLazy⁔(/*this*/ ж<OpenAPIService> Ꮡo, @string group, cached.Value<ж<spec3.OpenAPI>> openapi) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var o = ref Ꮡo.DerefOrNull();

    o.mutex.Lock();
    /* defer o.mutex.Unlock() */ ᒐd1 = true;
    var (_, ok) = o.v3Schema[group, ꟷ]; if (!ok) {
        var evalᴛ1 = newOpenAPIV3Group();
        o.v3Schema[group] = evalᴛ1;
        Ꮡo.ᏑdiscoveryCache.of(cached.LastSuccess<timedSpec>.ᏑAtomic).Store(o.buildDiscoveryCacheLocked());
    }
    o.v3Schema[group].UpdateSpec(openapi);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡo.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static void UpdateGroupVersion⁔(/*this*/ ж<OpenAPIService> Ꮡo, @string group, ж<spec3.OpenAPI> openapi) {
    Ꮡo.UpdateGroupVersionLazy(group, cached.Static<ж<spec3.OpenAPI>>(openapi, uuid.New().String()));
}

internal static void DeleteGroupVersion⁔(/*this*/ ж<OpenAPIService> Ꮡo, @string group) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var o = ref Ꮡo.DerefOrNull();

    o.mutex.Lock();
    /* defer o.mutex.Unlock() */ ᒐd1 = true;
    delete(o.v3Schema, group);
    Ꮡo.ᏑdiscoveryCache.of(cached.LastSuccess<timedSpec>.ᏑAtomic).Store(o.buildDiscoveryCacheLocked());
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡo.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static partial void HandleDiscovery⁔(/*this*/ ж<OpenAPIService> Ꮡo, http.ResponseWriter w, ж<http.Request> r) {
    var (ts, etag, err) = Ꮡo.ᏑdiscoveryCache.Get();
    if (err != nil) {
        klog.Errorf("Error serving discovery: %s", err);
        w.WriteHeader(http.StatusInternalServerError);
        return;
    }
    w.Header().Set("Etag", strconv.Quote(etag));
    w.Header().Set("Content-Type", "application/json");
    http.ServeContent(w, r, "/openapi/v3", ts.lastModified, new bytes_ReaderжReadSeeker(bytes.NewReader(ts.spec)));
}

internal partial struct HandleGroupVersion_accepted /*dyn*/ {
    public @string Type;
    public @string SubType;
    public @string ReturnedContentType;
}

internal static void HandleGroupVersion⁔(/*this*/ ж<OpenAPIService> Ꮡo, http.ResponseWriter w, ж<http.Request> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    var url = strings.SplitAfterN(r.URL.Path, "/", 4);
    @string group = url[3];

    @string decipherableFormats = r.Header.Get("Accept");
    if (decipherableFormats == ""u8) {
        decipherableFormats = "*/*";
    }
    var clauses = goautoneg.ParseAccept(decipherableFormats);
    w.Header().Add("Vary", "Accept");

    if (len(clauses) == 0) {
        return;
    }

    var accepted = slice<HandleGroupVersion_accepted>([
        new("application", subTypeJSON, "application/" + subTypeJSON),
        new("application", subTypeProtobuf, "application/" + subTypeProtobuf),
        new("application", subTypeProtobufDeprecated, "application/" + subTypeProtobuf)
    ]);

    foreach (var (_, clause) in range<goautoneg.Accept>(clauses)) {
        foreach (var (_, accepts) in range(accepted)) {
            if (clause.Type != accepts.Type && clause.Type != "*"u8) {
                continue;
            }
            if (clause.SubType != accepts.SubType && clause.SubType != "*"u8) {
                continue;
            }
            var (data, etag, lastModified, err) = Ꮡo.getSingleGroupBytes(accepts.SubType, group);
            if (err != nil) {
                return;
            }
            w.Header().Set("Content-Type", accepts.ReturnedContentType);

            w.Header().Set("Etag", strconv.Quote(etag));

            @string hash = r.URL.Query().Get("hash"); if (hash != ""u8) {
                if (hash != etag) {
                    @string u = constructServerRelativeURL(group, etag);
                    http.Redirect(w, Ꮡr, u, 301);
                    return;
                }
                w.Header().Set("Vary", "Accept");

                w.Header().Set("Cache-Control", "public, immutable");
                w.Header().Set("Expires", time.Now().AddDate(1, 0, 0).Format(time.RFC1123));
            }
            http.ServeContent(w, Ꮡr, "", lastModified, new bytes_ReaderжReadSeeker(bytes.NewReader(data)));
            return;
        }
    }
    w.WriteHeader(406);
    return;
}

internal static partial error RegisterOpenAPIV3VersionedService⁔(/*this*/ ж<OpenAPIService> Ꮡo, @string servePath, common.PathHandlerByGroupVersion handler) {
    handler.Handle(servePath, new http_HandlerFuncᴠHandler(new http.HandlerFunc(Ꮡo.HandleDiscovery)));
    handler.HandlePrefix(servePath + "/"u8, new http_HandlerFuncᴠHandler(new http.HandlerFunc(Ꮡo.HandleGroupVersion)));
    return default;
}

} // end handler3_package
