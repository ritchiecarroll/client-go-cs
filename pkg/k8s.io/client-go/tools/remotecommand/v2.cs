/*
Copyright 2015 The Kubernetes Authors.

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

using fmt = fmt_package;
using io = io_package;
using http = global::go.net.http_package;
using sync = sync_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using context = context_package;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.net;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using logr = github.com.go_logr.logr_package;

partial class remotecommand_package {

partial struct streamProtocolV2 {
    /*embed*/ public StreamOptions StreamOptions;
    internal io.Reader errorStream;
    internal io.ReadWriteCloser remoteStdin;
    internal io.Reader remoteStdout;
    internal io.Reader remoteStderr;
}

internal static streamProtocolHandler _ᴛ3ʗ = new streamProtocolV2жstreamProtocolHandler(Ꮡ(new streamProtocolV2()));

internal static streamProtocolHandler newStreamProtocolV2(StreamOptions options) {
    return new streamProtocolV2жstreamProtocolHandler(Ꮡ(new streamProtocolV2(
        StreamOptions: options
    )));
}

internal static partial error createStreams⁔(/*this*/ ref streamProtocolV2 p, streamCreator conn) {
    error err = default;
    var headers = new http.Header(new map<@string, slice<@string>>{});

    headers.Set(v1.StreamType, v1.StreamTypeError);
    (p.errorStream, err) = conn.CreateStream(headers);
    if (err != nil) {
        return err;
    }

    if (p.Stdin != nil) {
        headers.Set(v1.StreamType, v1.StreamTypeStdin);
        (p.remoteStdin, err) = conn.CreateStream(headers);
        if (err != nil) {
            return err;
        }
    }

    if (p.Stdout != nil) {
        headers.Set(v1.StreamType, v1.StreamTypeStdout);
        (p.remoteStdout, err) = conn.CreateStream(headers);
        if (err != nil) {
            return err;
        }
    }

    if (p.Stderr != nil && !p.Tty) {
        headers.Set(v1.StreamType, v1.StreamTypeStderr);
        (p.remoteStderr, err) = conn.CreateStream(headers);
        if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static partial void copyStdin⁔(/*this*/ ж<streamProtocolV2> Ꮡp, logr.Logger logger) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.Stdin != nil) {
        ref var once = ref heap(new sync.Once(), out var Ꮡonce);

        var loggerʗ1 = logger;
        goǃ([GoFunc("(*streamProtocolV2).copyStdin.func1")] () => { GoFrame ᒐ = default; try {
            defer(ᴛ1 => runtime.HandleCrashWithLogger(ᴛ1), loggerʗ1, ref ᒐ);

            defer(Ꮡonce.Do, [GoFunc("(*streamProtocolV2).copyStdin.func1.1")] () => {
                Ꮡp.Value.remoteStdin.Close();
            }, ref ᒐ);

            var (_, err) = io.Copy(Ꮡp.Value.remoteStdin, new readerWrapper(Ꮡp.Value.Stdin)); if (err != nil) {
                runtime.HandleErrorWithLogger(loggerʗ1, err, "Copying stdin failed");
            }
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

        var loggerʗ2 = logger;
        goǃ([GoFunc("(*streamProtocolV2).copyStdin.func2")] () => { GoFrame ᒐ = default; try {
            defer(ᴛ1 => runtime.HandleCrashWithLogger(ᴛ1), loggerʗ2, ref ᒐ);
            defer(Ꮡonce.Do, [GoFunc("(*streamProtocolV2).copyStdin.func2.1")] () => {
                Ꮡp.Value.remoteStdin.Close();
            }, ref ᒐ);

            var (_, err) = io.Copy(io.Discard, Ꮡp.Value.remoteStdin); if (err != nil) {
                runtime.HandleErrorWithLogger(loggerʗ2, err, "Waiting for server to close stdin failed");
            }
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    }
}

internal static partial void copyStdout⁔(/*this*/ ж<streamProtocolV2> Ꮡp, logr.Logger logger, ж<sync.WaitGroup> wg) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.Stdout == nil) {
        return;
    }

    wg.Add(1);
    var loggerʗ1 = logger;
    goǃ([GoFunc("(*streamProtocolV2).copyStdout.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => runtime.HandleCrashWithLogger(ᴛ1), loggerʗ1, ref ᒐ);
        defer(wg.Done, ref ᒐ);
        defer(io.Copy, io.Discard, Ꮡp.Value.remoteStdout, ref ᒐ);

        var (_, err) = io.Copy(Ꮡp.Value.Stdout, Ꮡp.Value.remoteStdout); if (err != nil) {
            runtime.HandleErrorWithLogger(loggerʗ1, err, "Copying stdout failed");
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
}

internal static partial void copyStderr⁔(/*this*/ ж<streamProtocolV2> Ꮡp, logr.Logger logger, ж<sync.WaitGroup> wg) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.Stderr == nil || p.Tty) {
        return;
    }

    wg.Add(1);
    var loggerʗ1 = logger;
    goǃ([GoFunc("(*streamProtocolV2).copyStderr.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => runtime.HandleCrashWithLogger(ᴛ1), loggerʗ1, ref ᒐ);
        defer(wg.Done, ref ᒐ);
        defer(io.Copy, io.Discard, Ꮡp.Value.remoteStderr, ref ᒐ);

        var (_, err) = io.Copy(Ꮡp.Value.Stderr, Ꮡp.Value.remoteStderr); if (err != nil) {
            runtime.HandleErrorWithLogger(loggerʗ1, err, "Copying stderr failed");
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
}

internal static error stream⁔(/*this*/ ж<streamProtocolV2> Ꮡp, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) {
    ref var p = ref Ꮡp.DerefOrNull();

    var err = p.createStreams(conn); if (err != nil) {
        return err;
    }

    if (ready != nil) {
        close(ready);
    }

    var errorChan = watchErrorStream(logger, p.errorStream, new errorDecoderV2жerrorStreamDecoder(Ꮡ(new errorDecoderV2())));

    Ꮡp.copyStdin(logger);

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    Ꮡp.copyStdout(logger, Ꮡwg);
    Ꮡp.copyStderr(logger, Ꮡwg);

    Ꮡwg.Wait();

    return ᐸꟷ(errorChan);
}

partial struct errorDecoderV2 {
}

internal static error decode⁔(/*this*/ ref errorDecoderV2 d, slice<byte> message) {
    return fmt.Errorf("error executing remote command: %s"u8, message);
}

} // end remotecommand_package
