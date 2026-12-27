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

namespace go.k8s.io.apimachinery.pkg.util;

using bytes = bytes_package;
using flate = compress.flate_package;
using gzip = compress.gzip_package;
using fmt = fmt_package;
using io = io_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;
using path = path_package;
using strings = strings_package;
using html = golang.org.x.net.html_package;
using atom = golang.org.x.net.html.atom_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using compress;
using context = context_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.net;
using golang.org.x.net;
using golang.org.x.net.html;
using logr = github.com.go_logr.logr_package;

partial class proxy_package {

internal static map<atom.Atom, sets.String> atomsToAttrs = new map<atom.Atom, sets.String>{
    [atom.A] = sets.NewString("href"),
    [atom.Applet] = sets.NewString("codebase"),
    [atom.Area] = sets.NewString("href"),
    [atom.Audio] = sets.NewString("src"),
    [atom.Base] = sets.NewString("href"),
    [atom.Blockquote] = sets.NewString("cite"),
    [atom.Body] = sets.NewString("background"),
    [atom.Button] = sets.NewString("formaction"),
    [atom.Command] = sets.NewString("icon"),
    [atom.Del] = sets.NewString("cite"),
    [atom.Embed] = sets.NewString("src"),
    [atom.Form] = sets.NewString("action"),
    [atom.Frame] = sets.NewString("longdesc", "src"),
    [atom.Head] = sets.NewString("profile"),
    [atom.Html] = sets.NewString("manifest"),
    [atom.Iframe] = sets.NewString("longdesc", "src"),
    [atom.Img] = sets.NewString("longdesc", "src", "usemap"),
    [atom.Input] = sets.NewString("src", "usemap", "formaction"),
    [atom.Ins] = sets.NewString("cite"),
    [atom.Link] = sets.NewString("href"),
    [atom.Object] = sets.NewString("classid", "codebase", "data", "usemap"),
    [atom.Q] = sets.NewString("cite"),
    [atom.Script] = sets.NewString("src"),
    [atom.Source] = sets.NewString("src"),
    [atom.Video] = sets.NewString("poster", "src")
};

partial struct Transport {
    public @string Scheme;
    public @string Host;
    public @string PathPrepend;
    /*embed*/ public global::go.net.http_package.RoundTripper RoundTripper;
}

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ж<Transport> Ꮡt, ж<http.Request> Ꮡreq) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    var evalᴛ1 = req.URL.EscapedPath();
    @string forwardedURI = path.Join(t.PathPrepend, evalᴛ1);
    if (strings.HasSuffix(req.URL.Path, "/")) {
        forwardedURI = forwardedURI + "/"u8;
    }
    req.Header.Set("X-Forwarded-Uri", forwardedURI);
    if (len(t.Host) > 0) {
        req.Header.Set("X-Forwarded-Host", t.Host);
    }
    if (len(t.Scheme) > 0) {
        req.Header.Set("X-Forwarded-Proto", t.Scheme);
    }

    var rt = t.RoundTripper;
    if (rt == nil) {
        rt = http.DefaultTransport;
    }
    var (resp, err) = rt.RoundTrip(Ꮡreq);

    if (err != nil) {
        return (default, new errors.StatusErrorжerror(errors.NewServiceUnavailable(fmt.Sprintf("error trying to reach service: %v"u8, err))));
    }

    @string redirect = resp.Header.Get("Location"); if (redirect != ""u8) {
        var (targetURL, errΔ1) = url.Parse(redirect);
        if (errΔ1 != nil) {
            return (default, new errors.StatusErrorжerror(errors.NewInternalError(fmt.Errorf("error trying to parse Location header: %v"u8, errΔ1))));
        }
        var evalᴛ2 = t.rewriteURL(targetURL, req.URL, req.Host);
        resp.Header.Set("Location", evalᴛ2);
        return (resp, default);
    }

    @string cType = resp.Header.Get("Content-Type");
    cType = strings.TrimSpace(strings.SplitN(cType, ";", 2)[0]);
    if (cType != "text/html"u8) {
        return (resp, default);
    }

    return Ꮡt.rewriteResponse(Ꮡreq, resp);
}

internal static net.RoundTripperWrapper _ᴛ1ʗ = ((net.RoundTripperWrapper)new TransportжRoundTripperWrapper(Ꮡ(new Transport())));

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref Transport rt) {
    return rt.RoundTripper;
}

internal static @string rewriteURL⁔(/*this*/ ref Transport t, ж<url.URL> Ꮡurl, ж<url.URL> ᏑsourceURL, @string sourceRequestHost) {
    ref var urlΔ1 = ref Ꮡurl.DerefOrNull();
    ref var sourceURL = ref ᏑsourceURL.DerefOrNull();

    var isDifferentHost = urlΔ1.Host != ""u8 && urlΔ1.Host != sourceURL.Host && urlΔ1.Host != sourceRequestHost;
    var isRelative = !strings.HasPrefix(urlΔ1.Path, "/");
    if (isDifferentHost || isRelative) {
        return urlΔ1.String();
    }

    if (!(urlΔ1.Host == sourceRequestHost && t.Scheme == ""u8 && t.Host == ""u8)) {
        urlΔ1.Scheme = t.Scheme;
        urlΔ1.Host = t.Host;
    }

    @string origPath = urlΔ1.Path;
    if (strings.HasPrefix(urlΔ1.Path, t.PathPrepend)) {
        return urlΔ1.String();
    }
    urlΔ1.Path = path.Join(t.PathPrepend, urlΔ1.Path);
    if (strings.HasSuffix(origPath, "/")) {
        urlΔ1.Path += "/"u8;
    }

    return urlΔ1.String();
}

internal static error rewriteHTML(io.Reader reader, io.Writer writer, Func<ж<url.URL>, @string> urlRewriter) {
    var tokenizer = html.NewTokenizer(reader);

    error err = default;
    while (err == nil) {
        var tokenType = tokenizer.Next();
        switch (tokenType) {
        case var ᴛ when ᴛ == html.ErrorToken: {
            err = tokenizer.Err();
            break;
        }
        case var ᴛ when ᴛ == html.StartTagToken || ᴛ == html.SelfClosingTagToken: {
            var token = tokenizer.Token();
            var (urlAttrs, ok) = atomsToAttrs[token.DataAtom, ꟷ]; if (ok) {
                foreach (var (i, attr) in range(token.Attr)) {
                    if (urlAttrs.Has(attr.Key)) {
                        var (urlΔ2, errΔ2) = url.Parse(attr.Val);
                        if (errΔ2 != nil) {
                            continue;
                        }
                        token.Attr[i].Val = urlRewriter(urlΔ2);
                    }
                }
            }
            (_, err) = writer.Write(slice<byte>(token.String()));
            break;
        }
        default: {
            (_, err) = writer.Write(tokenizer.Raw());
            break;
        }}

    }
    if (!AreEqual(err, io.EOF)) {
        return err;
    }
    return default;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object encodingˢ = (@string)"encoding"u8;

internal static (ж<http.Response>, error) rewriteResponse⁔(/*this*/ ж<Transport> Ꮡt, ж<http.Request> Ꮡreq, ж<http.Response> Ꮡresp) { GoFrame ᒐ = default; try {
    ref var req = ref Ꮡreq.DerefOrNull();
    ref var resp = ref Ꮡresp.DerefOrNull();

    var origBody = resp.Body;
    deferᶠ(origBody.Close, ref ᒐ);

    var newContent = Ꮡ(new bytes.Buffer());
    io.Reader reader = origBody;
    io.Writer writer = new bytes_BufferжWriter(newContent);
    @string encoding = resp.Header.Get("Content-Encoding");
    switch (ᐧ) {
    case {} when encoding == "gzip"u8: {
        error errΔ3 = default;
        var (ᴛ1, ᴛ2) = gzip.NewReader(reader);
        (reader, errΔ3) = (new gzip_ReaderжReader(ᴛ1), ᴛ2);
        if (errΔ3 != nil) {
            return (default, fmt.Errorf("errorf making gzip reader: %v"u8, errΔ3));
        }
        var gzw = gzip.NewWriter(writer);
        var gzwʗ1 = gzw;
        defer(() => gzwʗ1.Close(), ref ᒐ);
        writer = new gzip_WriterжWriter(gzw);
        break;
    }
    case {} when encoding == "deflate"u8: {
        error errΔ4 = default;
        reader = flate.NewReader(reader);
        (var flw, errΔ4) = flate.NewWriter(writer, flate.BestCompression);
        if (errΔ4 != nil) {
            return (default, fmt.Errorf("errorf making flate writer: %v"u8, errΔ4));
        }
        var flwʗ1 = flw;
        defer([GoFunc("(*Transport).rewriteResponse.func1")] () => {
            flwʗ1.Close();
            flwʗ1.Flush();
        }, ref ᒐ);
        writer = new flate_WriterжWriter(flw);
        break;
    }
    case {} when encoding == ""u8: {
        break;
    }
    default: {
        klog.FromContext(req.Context()).Error(default, "Proxy encountered unknown encoding for text/html, can't understand this so not fixing links", encodingˢ, encoding);
        return (Ꮡresp, default);
    }}

    var urlRewriter = [GoFunc("(*Transport).rewriteResponse.func2")] @string (ж<url.URL> targetUrl) => Ꮡt.Value.rewriteURL(targetUrl, Ꮡreq.Value.URL, Ꮡreq.Value.Host);
    var err = rewriteHTML(reader, writer, urlRewriter);
    if (err != nil) {
        klog.FromContext(req.Context()).Error(err, "Failed to rewrite URLs");
        return (Ꮡresp, err);
    }

    resp.Body = io.NopCloser(new bytes_BufferжReader(newContent));
    resp.Header.Del("Content-Length");
    resp.ContentLength = (int64)newContent.Len();

    return (Ꮡresp, err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end proxy_package
