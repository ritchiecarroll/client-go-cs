// Go support for leveled logs, analogous to https://code.google.com/p/google-glog/
//
// Copyright 2013 Google Inc. All Rights Reserved.
// Copyright 2022 The Kubernetes Authors.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.k8s.io.klog.v2;

using fmt = fmt_package;
using os = os_package;
using time = time_package;
using io = io_package;

partial class klog_package {

public static readonly ж<time.Duration> ᏑExitFlushTimeout = new StaticBox<time.Duration>((time.Duration)(10000000000L));
public static ref time.Duration ExitFlushTimeout => ref ((StaticBox<time.Duration>)ᏑExitFlushTimeout).ValueSlot;
public static readonly ж<Action<nint>> ᏑOsExit = new StaticBox<Action<nint>>(os.Exit);
public static ref Action<nint> OsExit => ref ((StaticBox<Action<nint>>)ᏑOsExit).ValueSlot;

public static partial void FlushAndExit(time.Duration flushTimeout, nint exitCode) {
    timeoutFlush(flushTimeout);
    OsExit(exitCode);
}

internal static partial void timeoutFlush(time.Duration timeout) {
    var done = new channel<bool>(1);
    var doneʗ1 = done;
    goǃ([GoFunc("timeoutFlush.func1")] () => {
        Flush();
        doneʗ1.ᐸꟷ(true);
    });
    var doneᴛ1 = done;
    var selᴛ2 = time.After(timeout);
    switch (select(ᐸꟷ(doneᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
    case 0 when doneᴛ1.ꟷᐳ(out _): {
        break;
    }
    case 1 when selᴛ2.ꟷᐳ(out _): {
        fmt.Fprintln(new os.FileжWriter(os.Stderr), "klog: Flush took longer than", timeout);
        break;
    }}
}

} // end klog_package
