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

namespace go.k8s.io.client_go.util;

using context = context_package;
using sync = sync_package;
using utilruntime = go.k8s.io.apimachinery.pkg.util.runtime_package;
using ꓸꓸꓸOptions = variadic<workqueue_package.Options>;

partial class workqueue_package {

public delegate void DoWorkPieceFunc(nint piece);

public partial struct options {
    internal nint chunkSize;
}

public delegate void Options(ж<options> _);

public static Action<ж<options>> WithChunkSize(nint c) {
    return [GoFunc("WithChunkSize.func1")] (ж<options> o) => {
        o.chunkSize = c;
    };
}

public static partial void ParallelizeUntil(context.Context ctx, nint workers, nint pieces, DoWorkPieceFunc doWorkPiece, params ꓸꓸꓸOptions optsʗp) {
    var opts = optsʗp.sslice();

    if (pieces == 0) {
        return;
    }
    ref var o = ref heap<options>(new options(), out var Ꮡo);
    foreach (var (_, opt) in range(opts)) {
        opt(Ꮡo);
    }
    nint chunkSize = o.chunkSize;
    if (chunkSize < 1) {
        chunkSize = 1;
    }

    nint chunks = ceilDiv(pieces, chunkSize);
    var toProcess = new channel<nint>(chunks);
    for (nint i = 0; i < chunks; i++) {
        toProcess.ᐸꟷ(i);
    }
    close(toProcess);

    /*<-*/channel<EmptyStruct> stop = /*<-*/channel<EmptyStruct>.RecvOnly;
    if (ctx != nil) {
        stop = ctx.Done();
    }
    if (chunks < workers) {
        workers = chunks;
    }
    ref var wg = ref heap<sync.WaitGroup>(new sync.WaitGroup(), out var Ꮡwg);
    Ꮡwg.Add(workers);
    for (nint i = 0; i < workers; i++) {
        var stopʗ1 = stop;
        var toProcessʗ1 = toProcess;
        goǃ([GoFunc("ParallelizeUntil.func1")] () => { GoFrame ᒐ = default; try {
            defer(ᴛ1 => utilruntime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);
            defer(Ꮡwg.Done, ref ᒐ);
            foreach (var chunk in toProcessʗ1) {
                nint start = chunk * chunkSize;
                nint end = start + chunkSize;
                if (end > pieces) {
                    end = pieces;
                }
                for (nint p = start; p < end; p++) {
                    var stopᴛ1 = stopʗ1;
                    switch (builtin.trySelect(ᐸꟷ(stopᴛ1, ꓸꓸꓸ))) {
                    case 0 when stopᴛ1.ꟷᐳ(out _): {
                        return;
                    }
                    default: {
                        doWorkPiece(p);
                        break;
                    }}
                }
            }
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    }
    Ꮡwg.Wait();
}

internal static nint ceilDiv(nint a, nint b) {
    return quo((a + b - 1), b);
}

} // end workqueue_package
