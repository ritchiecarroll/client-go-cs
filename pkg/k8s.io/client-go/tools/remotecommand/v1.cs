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
using v1 = global::go.k8s.io.api.core.v1_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using github.com.go_logr;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.streaming.pkg;
using global::go.net;
using logr = github.com.go_logr.logr_package;

partial class remotecommand_package {

partial struct streamProtocolV1 {
    /*embed*/ public StreamOptions StreamOptions;
    internal httpstream.Stream errorStream;
    internal httpstream.Stream remoteStdin;
    internal httpstream.Stream remoteStdout;
    internal httpstream.Stream remoteStderr;
}

internal static streamProtocolHandler _ᴛ2ʗ = new streamProtocolV1жstreamProtocolHandler(Ꮡ(new streamProtocolV1()));

internal static streamProtocolHandler newStreamProtocolV1(StreamOptions options) {
    return new streamProtocolV1жstreamProtocolHandler(Ꮡ(new streamProtocolV1(
        StreamOptions: options
    )));
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object dataˢ = (@string)"data"u8;

internal static partial error stream⁔(/*this*/ ж<streamProtocolV1> Ꮡp, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) { GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    var doneChan = new channel<EmptyStruct>(2);
    var errorChan = new channel<error>(0);

    var doneChanʗ1 = doneChan;
    var loggerʗ1 = logger;
    [GoFunc("(*streamProtocolV1).stream.func1")] void cp(@string s, io.Writer dst, io.Reader src) { GoFrame ᒐ = default; try {
        loggerʗ1.V(6).Info("Copying", dataˢ, s);
        var loggerʗ2 = loggerʗ1;
        defer((ᴛ0, ᴛ1, ᴛ2, ᴛ3) => ᴛ0.Info(ᴛ1, ᴛ2, ᴛ3), loggerʗ2.V(6), (@string)"Done copying", (@string)"data", s, ref ᒐ);
        var (_, errΔ1) = io.Copy(dst, src); if (errΔ1 != nil && !AreEqual(errΔ1, io.EOF)) {
            loggerʗ1.Error(errΔ1, "Error copying", "data", s);
        }
        if (s == v1.StreamTypeStdout || s == v1.StreamTypeStderr) {
            doneChanʗ1.ᐸꟷ(new EmptyStruct());
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

    error err = default;
    var headers = new http.Header(new map<@string, slice<@string>>{});
    headers.Set(v1.StreamType, v1.StreamTypeError);
    (p.errorStream, err) = conn.CreateStream(headers);
    if (err != nil) {
        return err;
    }
    deferᶠ(Ꮡp.Value.errorStream.Reset, ref ᒐ);

    if (p.Stdin != nil) {
        headers.Set(v1.StreamType, v1.StreamTypeStdin);
        (p.remoteStdin, err) = conn.CreateStream(headers);
        if (err != nil) {
            return err;
        }
        deferᶠ(Ꮡp.Value.remoteStdin.Reset, ref ᒐ);
    }

    if (p.Stdout != nil) {
        headers.Set(v1.StreamType, v1.StreamTypeStdout);
        (p.remoteStdout, err) = conn.CreateStream(headers);
        if (err != nil) {
            return err;
        }
        deferᶠ(Ꮡp.Value.remoteStdout.Reset, ref ᒐ);
    }

    if (p.Stderr != nil && !p.Tty) {
        headers.Set(v1.StreamType, v1.StreamTypeStderr);
        (p.remoteStderr, err) = conn.CreateStream(headers);
        if (err != nil) {
            return err;
        }
        deferᶠ(Ꮡp.Value.remoteStderr.Reset, ref ᒐ);
    }

    if (ready != nil) {
        close(ready);
    }

    var errorChanʗ1 = errorChan;
    goǃ([GoFunc("(*streamProtocolV1).stream.func2")] () => {
        var (message, errΔ2) = io.ReadAll(Ꮡp.Value.errorStream);
        if (errΔ2 != nil && !AreEqual(errΔ2, io.EOF)) {
            errorChanʗ1.ᐸꟷ(fmt.Errorf("Error reading from error stream: %s"u8, errΔ2));
            return;
        }
        if (len(message) > 0) {
            errorChanʗ1.ᐸꟷ(fmt.Errorf("Error executing remote command: %s"u8, message));
            return;
        }
    });

    if (p.Stdin != nil) {
        var cpʗ1 = cp;
        goǃ(cpʗ1, (@string)v1.StreamTypeStdin, Ꮡp.Value.remoteStdin, new readerWrapper(Ꮡp.Value.Stdin));
    }

    nint waitCount = 0;
    nint completedStreams = 0;

    if (p.Stdout != nil) {
        waitCount++;
        var cpʗ2 = cp;
        goǃ(cpʗ2, (@string)v1.StreamTypeStdout, Ꮡp.Value.Stdout, Ꮡp.Value.remoteStdout);
    }

    if (p.Stderr != nil && !p.Tty) {
        waitCount++;
        var cpʗ3 = cp;
        goǃ(cpʗ3, (@string)v1.StreamTypeStderr, Ꮡp.Value.Stderr, Ꮡp.Value.remoteStderr);
    }

Loop:
    for (;;) {
        var doneChanᴛ1 = doneChan;
        var errorChanᴛ1 = errorChan;
        switch (select(ᐸꟷ(doneChanᴛ1, ꓸꓸꓸ), ᐸꟷ(errorChanᴛ1, ꓸꓸꓸ))) {
        case 0 when doneChanᴛ1.ꟷᐳ(out _): {
            completedStreams++;
            if (completedStreams == waitCount) {
                goto break_Loop;
            }
            break;
        }
        case 1 when errorChanᴛ1.ꟷᐳ(out var errΔ3): {
            return errΔ3;
        }}
continue_Loop:;
    }
break_Loop:;

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end remotecommand_package
