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

namespace go.k8s.io.client_go.tools;

using json = encoding.json_package;
using io = io_package;
using http = global::go.net.http_package;
using sync = sync_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using context = context_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.net;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using logr = github.com.go_logr.logr_package;

partial class remotecommand_package {

partial struct streamProtocolV3 {
    /*embed*/ internal ж<streamProtocolV2> streamProtocolV2;
    internal io.Writer resizeStream;
}

internal static streamProtocolHandler _ᴛ4ʗ = new streamProtocolV3жstreamProtocolHandler(Ꮡ(new streamProtocolV3()));

internal static streamProtocolHandler newStreamProtocolV3(StreamOptions options) {
    return new streamProtocolV3жstreamProtocolHandler(Ꮡ(new streamProtocolV3(
        streamProtocolV2: newStreamProtocolV2(options)._<streamProtocolHandler, ж<streamProtocolV2>>()
    )));
}

internal static partial error createStreams⁔(/*this*/ ref streamProtocolV3 p, streamCreator conn) {
    {
        var err = p.streamProtocolV2.createStreams(conn); if (err != nil) {
            return err;
        }
    }

    if (p.Tty) {
        var headers = new http.Header(new map<@string, slice<@string>>{});
        headers.Set(v1.StreamType, v1.StreamTypeResize);
        error err = default;
        (p.resizeStream, err) = conn.CreateStream(headers);
        if (err != nil) {
            return err;
        }
    }

    return default;
}

internal static partial void handleResizes⁔(/*this*/ ж<streamProtocolV3> Ꮡp, logr.Logger logger) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.resizeStream == nil || p.TerminalSizeQueue == nil) {
        return;
    }
    var loggerʗ1 = logger;
    goǃ([GoFunc("(*streamProtocolV3).handleResizes.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => runtime.HandleCrashWithLogger(ᴛ1), loggerʗ1, ref ᒐ);

        var encoder = json.NewEncoder(Ꮡp.Value.resizeStream);
        for (;;) {
            ref var size = ref heap<ж<TerminalSize>>(Ꮡp.Value.TerminalSizeQueue.Next(), out var Ꮡsize);
            if (size == nil) {
                return;
            }
            var err = encoder.Encode(Ꮡsize); if (err != nil) {
                runtime.HandleErrorWithLogger(loggerʗ1, err, "Encoding terminal size failed");
            }
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
}

internal static error stream⁔(/*this*/ ж<streamProtocolV3> Ꮡp, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) {
    ref var p = ref Ꮡp.DerefOrNull();

    var err = p.createStreams(conn); if (err != nil) {
        return err;
    }

    if (ready != nil) {
        close(ready);
    }

    var errorChan = watchErrorStream(logger, p.errorStream, new errorDecoderV3жerrorStreamDecoder(Ꮡ(new errorDecoderV3())));

    Ꮡp.handleResizes(logger);

    Ꮡp.copyStdin(logger);

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    Ꮡp.copyStdout(logger, Ꮡwg);
    Ꮡp.copyStderr(logger, Ꮡwg);

    Ꮡwg.Wait();

    return ᐸꟷ(errorChan);
}

partial struct errorDecoderV3 {
    /*embed*/ internal errorDecoderV2 errorDecoderV2;
}

} // end remotecommand_package
