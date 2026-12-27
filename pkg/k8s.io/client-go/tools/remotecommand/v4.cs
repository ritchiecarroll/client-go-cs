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
using errors = errors_package;
using fmt = fmt_package;
using strconv = strconv_package;
using sync = sync_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using remotecommand = global::go.k8s.io.apimachinery.pkg.util.remotecommand_package;
using exec = global::go.k8s.io.client_go.util.exec_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.klog.v2;
using io = io_package;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class remotecommand_package {

partial struct streamProtocolV4 {
    /*embed*/ internal ж<streamProtocolV3> streamProtocolV3;
}

internal static streamProtocolHandler _ᴛ5ʗ = new streamProtocolV4жstreamProtocolHandler(Ꮡ(new streamProtocolV4()));

internal static streamProtocolHandler newStreamProtocolV4(StreamOptions options) {
    return new streamProtocolV4жstreamProtocolHandler(Ꮡ(new streamProtocolV4(
        streamProtocolV3: newStreamProtocolV3(options)._<streamProtocolHandler, ж<streamProtocolV3>>()
    )));
}

internal static partial error createStreams⁔(/*this*/ ref streamProtocolV4 p, streamCreator conn) {
    return p.streamProtocolV3.createStreams(conn);
}

internal static void handleResizes⁔(/*this*/ ref streamProtocolV4 p, logr.Logger logger) {
    p.streamProtocolV3.handleResizes(logger);
}

internal static error stream⁔(/*this*/ ж<streamProtocolV4> Ꮡp, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) {
    ref var p = ref Ꮡp.DerefOrNull();

    var err = p.createStreams(conn); if (err != nil) {
        return err;
    }

    if (ready != nil) {
        close(ready);
    }

    var errorChan = watchErrorStream(logger, p.errorStream, new errorDecoderV4жerrorStreamDecoder(Ꮡ(new errorDecoderV4())));

    p.handleResizes(logger);

    Ꮡp.copyStdin(logger);

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    Ꮡp.copyStdout(logger, Ꮡwg);
    Ꮡp.copyStderr(logger, Ꮡwg);

    Ꮡwg.Wait();

    return ᐸꟷ(errorChan);
}

partial struct errorDecoderV4 {
}

internal static error decode⁔(/*this*/ ref errorDecoderV4 d, slice<byte> message) {
    ref var status = ref heap<metav1.Status>(new metav1.Status(), out var Ꮡstatus);
    var err = json.Unmarshal(message, Ꮡstatus);
    if (err != nil) {
        return fmt.Errorf("error stream protocol error: %v in %q"u8, err, (@string)message);
    }
    var exprᴛ1 = status.ΔStatus;
    switch (ᐧ) {
    case {} when exprᴛ1 == metav1.StatusSuccess: {
        return default;
    }
    case {} when exprᴛ1 == metav1.StatusFailure: {
        if (status.Reason == remotecommand.NonZeroExitCodeReason) {
            if (status.Details == nil) {
                return errors.New("error stream protocol error: details must be set");
            }
            foreach (var i in range(len(status.Details.Causes))) {
                var c = Ꮡ(status.Details.Causes, i);
                if (c.Type != remotecommand.ExitCodeCauseType) {
                    continue;
                }

                var (rc, errΔ2) = strconv.ParseUint(c.Message, 10, 8);
                if (errΔ2 != nil) {
                    return fmt.Errorf("error stream protocol error: invalid exit code value %q"u8, c.Message);
                }
                return new exec_CodeExitErrorᴠerror(new exec.CodeExitError(
                    Err: fmt.Errorf("command terminated with exit code %d"u8, rc),
                    Code: (nint)rc
                ));
            }

            return fmt.Errorf("error stream protocol error: no %s cause given"u8, remotecommand.ExitCodeCauseType);
        }
        break;
    }
    default: {
        return errors.New("error stream protocol error: unknown error");
    }}

    return errors.New(status.Message);
}

} // end remotecommand_package
