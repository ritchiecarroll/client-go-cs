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

namespace go.k8s.io.apimachinery.pkg.util.validation;

using bytes = bytes_package;
using fmt = fmt_package;
using strconv = strconv_package;
using io = io_package;
using ꓸꓸꓸPathOption = variadic<field_package.PathOption>;
using ꓸꓸꓸstring = variadic<@string>;

partial class field_package {

public partial struct pathOptions {
    internal ж<Path> path;
}

public delegate void PathOption(ж<pathOptions> o);

public static PathOption WithPath(ж<Path> p) {
    return [GoFunc("WithPath.func1")] (ж<pathOptions> o) => {
        o.path = p;
    };
}

public static ж<Path> ToPath(params ꓸꓸꓸPathOption optsʗp) {
    var opts = optsʗp.sslice();

    var c = Ꮡ(new pathOptions());
    foreach (var (_, opt) in range(opts)) {
        opt(c);
    }
    return c.path;
}

partial struct Path {
    internal @string name;
    internal @string index;
    internal ж<Path> parent;
}

public static ж<Path> NewPath(@string name, params ꓸꓸꓸstring moreNamesʗp) {
    var moreNames = moreNamesʗp.sslice();

    var r = Ꮡ(new Path(name: name, parent: nil));
    foreach (var (_, vᴛ1) in range(moreNames)) {
        ref var anotherName = ref heap(new @string(), out var ᏑanotherName);
        anotherName = vᴛ1;

        r = Ꮡ(new Path(name: anotherName, parent: r));
    }
    return r;
}

internal static ж<Path> Root⁔(/*this*/ ж<Path> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    for (; p.parent != nil; Ꮡp = p.parent, p = ref Ꮡp.DerefOrNull()) {
    }
    return Ꮡp;
}

internal static ж<Path> Child⁔(/*this*/ ж<Path> Ꮡp, @string name, params ꓸꓸꓸstring moreNamesʗp) {
    var moreNames = moreNamesʗp;

    var r = NewPath(name, moreNames.ꓸꓸꓸ);
    r.Root().parent = Ꮡp;
    return r;
}

internal static ж<Path> Index⁔(/*this*/ ж<Path> Ꮡp, nint index) {
    return Ꮡ(new Path(index: strconv.Itoa(index), parent: Ꮡp));
}

internal static ж<Path> Key⁔(/*this*/ ж<Path> Ꮡp, @string key) {
    return Ꮡ(new Path(index: key, parent: Ꮡp));
}

internal static @string String⁔(/*this*/ ж<Path> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil) {
        return "<nil>";
    }
    var elems = slice<ж<Path>>([]);
    for (; Ꮡp != nil; Ꮡp = p.parent, p = ref Ꮡp.DerefOrNull()) {
        elems = append(elems, Ꮡp);
    }

    var buf = bytes.NewBuffer(default);
    foreach (var i in range(len(elems))) {
        var pΔ1 = elems[len(elems) - 1 - i];
        if (pΔ1.parent != nil && len(pΔ1.name) > 0) {
            buf.WriteString(".");
        }
        if (len(pΔ1.name) > 0) {
            buf.WriteString(pΔ1.name);
        } else {
            fmt.Fprintf(new bytes_BufferжWriter(buf), "[%s]"u8, pΔ1.index);
        }
    }
    return buf.String();
}

} // end field_package
