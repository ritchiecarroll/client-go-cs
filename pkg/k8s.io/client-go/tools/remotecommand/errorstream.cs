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

using fmt = fmt_package;
using io = io_package;
using runtime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using context = context_package;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;

partial class remotecommand_package {

partial interface errorStreamDecoder {
    error decode(slice<byte> message);
}

internal static partial channel<error> watchErrorStream(logr.Logger logger, io.Reader errorStream, errorStreamDecoder d) {
    var errorChan = new channel<error>(0);

    var errorChanʗ1 = errorChan;
    var loggerʗ1 = logger;
    goǃ([GoFunc("watchErrorStream.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => runtime.HandleCrashWithLogger(ᴛ1), loggerʗ1, ref ᒐ);

        var (message, err) = io.ReadAll(errorStream);
        switch (ᐧ) {
        case {} when err != nil && !AreEqual(err, io.EOF): {
            errorChanʗ1.ᐸꟷ(fmt.Errorf("error reading from error stream: %w"u8, err));
            break;
        }
        case {} when len(message) is > 0: {
            errorChanʗ1.ᐸꟷ(d.decode(message));
            break;
        }
        default: {
            errorChanʗ1.ᐸꟷ(default);
            break;
        }}

        close(errorChanʗ1);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    return errorChan;
}

} // end remotecommand_package
