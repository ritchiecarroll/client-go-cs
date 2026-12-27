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
using fmt = fmt_package;
using strings = strings_package;
using tabwriter = text.tabwriter_package;
using dump = go.k8s.io.utils.dump_package;
using go.k8s.io.utils;
using io = io_package;
using text;

partial class diff_package {

public static @string ObjectGoPrintSideBySide(any a, any b) {
    @string sA = dump.Pretty(a);
    @string sB = dump.Pretty(b);

    var linesA = strings.Split(sA, "\n");
    var linesB = strings.Split(sB, "\n");
    nint width = 0;
    foreach (var (_, s) in range(linesA)) {
        nint l = len(s);
        if (l > width) {
            width = l;
        }
    }
    foreach (var (_, s) in range(linesB)) {
        nint l = len(s);
        if (l > width) {
            width = l;
        }
    }
    var buf = Ꮡ(new bytes.Buffer());
    var w = tabwriter.NewWriter(new bytes_BufferжWriter(buf), width, 0, 1, (byte)' ', 0);
    nint max = len(linesA);
    if (len(linesB) > max) {
        max = len(linesB);
    }
    for (nint i = 0; i < max; i++) {
        @string aΔ1 = default, bΔ1 = default;
        if (i < len(linesA)) {
            aΔ1 = linesA[i];
        }
        if (i < len(linesB)) {
            bΔ1 = linesB[i];
        }
        (_, _) = fmt.Fprintf(new tabwriter_WriterжWriter(w), "%s\t%s\n"u8, aΔ1, bΔ1);
    }
    _ = w.Flush();
    return buf.String();
}

} // end diff_package
