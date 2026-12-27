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

namespace go.k8s.io.client_go.discovery.cached;

using bytes = bytes_package;
using sha256 = crypto.sha256_package;
using fmt = fmt_package;
using http = net.http_package;
using os = os_package;
using filepath = path.filepath_package;
using diskv = github.com.peterbourgon.diskv_package;
using httpcache = global::go.k8s.io.client_go.third_party.forked.httpcache_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using context = context_package;
using crypto;
using fs = global::go.io.fs_package;
using github.com.go_logr;
using github.com.peterbourgon;
using global::go.k8s.io.client_go.third_party.forked;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using net;
using path;

partial class disk_package {

partial struct cacheRoundTripper {
    internal ж<httpcache.Transport> rt;
}

internal static http.RoundTripper newCacheRoundTripper(@string cacheDir, http.RoundTripper rt) {
    var d = diskv.New(new diskv.Options(
        PathPerm: ((fs.FileMode)488),
        FilePerm: ((fs.FileMode)432),
        BasePath: cacheDir,
        TempDir: filepath.Join(cacheDir, ".diskv-temp")
    ));
    var t = httpcache.NewTransport(new sumDiskCacheжCache(Ꮡ(new sumDiskCache(disk: d))));
    t.ΔTransport = rt;

    return new cacheRoundTripperжRoundTripper(Ꮡ(new cacheRoundTripper(rt: t)));
}

internal static (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref cacheRoundTripper rt, ж<http.Request> req) {
    return rt.rt.RoundTrip(req);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object typeˢ = (@string)"type"u8;

internal partial interface CancelRequest_canceler /*dyn*/ {
    void CancelRequest(ж<http.Request> _);
}

internal static partial void CancelRequest⁔(/*this*/ ref cacheRoundTripper rt, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var (cr, ok) = rt.rt.ΔTransport._<CancelRequest_canceler>(ᐧ); if (ok) {
        cr.CancelRequest(Ꮡreq);
    } else {
        klog.FromContext(req.Context()).Error(default, "CancelRequest not implemented by round-tripper", typeˢ, fmt.Sprintf("%T"u8, rt.rt.ΔTransport));
    }
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref cacheRoundTripper rt) { return rt.rt.ΔTransport; }

partial struct sumDiskCache {
    internal ж<diskv.Diskv> disk;
}

internal static (slice<byte>, bool) Get⁔(/*this*/ ref sumDiskCache c, @string key) {
    var evalᴛ1 = sanitize(key);
    var (b, err) = c.disk.Read(evalᴛ1);
    if (err != nil || len(b) < sha256.Size) {
        return (slice<byte>([]), false);
    }

    var response = b[(int)(sha256.Size)..];
    var want = b[..(int)(sha256.Size)];
    var got = sha256.Sum256(response);
    if (!bytes.Equal(want, got[..])) {
        return (slice<byte>([]), false);
    }

    return (response, true);
}

internal static void Set⁔(/*this*/ ref sumDiskCache c, @string key, slice<byte> response) {
    var s = sha256.Sum256(response);
    var evalᴛ1 = sanitize(key);
    _ = c.disk.Write(evalᴛ1, appendꓸꓸꓸ(s[..], response));
}

internal static void Delete⁔(/*this*/ ref sumDiskCache c, @string key) {
    var evalᴛ1 = sanitize(key);
    _ = c.disk.Erase(evalᴛ1);
}

internal static @string sanitize(@string key) {
    return fmt.Sprintf("%x"u8, sha256.Sum256(slice<byte>(key)));
}

} // end disk_package
