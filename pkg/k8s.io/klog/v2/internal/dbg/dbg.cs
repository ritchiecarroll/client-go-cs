// Go support for leveled logs, analogous to https://code.google.com/p/google-glog/
//
// Copyright 2013 Google Inc. All Rights Reserved.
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

namespace go.k8s.io.klog.v2.@internal;

using runtime = runtime_package;

partial class dbg_package {

public static partial slice<byte> Stacks(bool all) {
    nint n = 10000;
    if (all) {
        n = 100000;
    }
    slice<byte> trace = default;
    for (nint i = 0; i < 5; i++) {
        trace = new slice<byte>(n);
        nint nbytes = runtime.Stack(trace, all);
        if (nbytes < len(trace)) {
            return trace.slice(0, nbytes);
        }
        n *= 2;
    }
    return trace;
}

} // end dbg_package
