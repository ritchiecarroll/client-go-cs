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

namespace go.k8s.io.utils;

using fmt = fmt_package;
using net = go.net_package;
using strings = strings_package;
using go;
using ꓸꓸꓸnetꓸIP = variadic<netꓸIP>;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжnetꓸIPNet = variadic<ж<netꓸIPNet>>;

partial class net_package {

partial struct IPNetSet /*map[@string, ж<netꓸIPNet>]*/;

public static (IPNetSet, error) ParseIPNets(params ꓸꓸꓸstring specsʗp) {
    var specs = specsʗp.sslice();

    var ipnetset = new IPNetSet(0);
    foreach (var (_, vᴛ1) in range(specs)) {
        var spec = vᴛ1;

        spec = strings.TrimSpace(spec);
        var (_, ipnet, err) = ParseCIDRSloppy(spec);
        if (err != nil) {
            return (default, err);
        }
        @string k = ipnet.String();
        ipnetset[k] = ipnet;
    }
    return (ipnetset, default);
}

internal static void Insert⁔(/*this*/ IPNetSet s, params ꓸꓸꓸжnetꓸIPNet itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, item) in range(items)) {
        s[item.String()] = item;
    }
}

internal static void Delete⁔(/*this*/ IPNetSet s, params ꓸꓸꓸжnetꓸIPNet itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, item) in range(items)) {
        delete(s, item.String());
    }
}

internal static bool Has⁔(/*this*/ IPNetSet s, ж<netꓸIPNet> item) {
    var (_, contained) = s[item.String(), ꟷ];
    return contained;
}

internal static bool HasAll⁔(/*this*/ IPNetSet s, params ꓸꓸꓸжnetꓸIPNet itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, item) in range(items)) {
        if (!s.Has(item)) {
            return false;
        }
    }
    return true;
}

internal static IPNetSet Difference⁔(/*this*/ IPNetSet s, IPNetSet s2) {
    var result = new IPNetSet(0);
    foreach (var (k, i) in s) {
        var (_, found) = s2[k, ꟷ];
        if (found) {
            continue;
        }
        result[k] = i;
    }
    return result;
}

internal static slice<@string> StringSlice⁔(/*this*/ IPNetSet s) {
    var a = new slice<@string>(0, len(s));
    foreach (var (k, _) in s) {
        a = append(a, k);
    }
    return a;
}

internal static bool IsSuperset⁔(/*this*/ IPNetSet s, IPNetSet s2) {
    foreach (var (k, _) in s2) {
        var (_, found) = s[k, ꟷ];
        if (!found) {
            return false;
        }
    }
    return true;
}

internal static bool Equal⁔(/*this*/ IPNetSet s, IPNetSet s2) {
    return len(s) == len(s2) && s.IsSuperset(s2);
}

internal static nint Len⁔(/*this*/ IPNetSet s) {
    return len(s);
}

partial struct IPSet /*map[@string, netꓸIP]*/;

public static (IPSet, error) ParseIPSet(params ꓸꓸꓸstring itemsʗp) {
    var items = itemsʗp.sslice();

    var ipset = new IPSet(0);
    foreach (var (_, item) in range(items)) {
        var ip = ParseIPSloppy(strings.TrimSpace(item));
        if (ip == nil) {
            return (default, fmt.Errorf("error parsing IP %q"u8, item));
        }

        ipset[ip.String()] = ip;
    }

    return (ipset, default);
}

internal static void Insert⁔(/*this*/ IPSet s, params ꓸꓸꓸnetꓸIP itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, item) in range(items)) {
        s[item.String()] = item;
    }
}

internal static void Delete⁔(/*this*/ IPSet s, params ꓸꓸꓸnetꓸIP itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, item) in range(items)) {
        delete(s, item.String());
    }
}

internal static bool Has⁔(/*this*/ IPSet s, netꓸIP item) {
    var (_, contained) = s[item.String(), ꟷ];
    return contained;
}

internal static bool HasAll⁔(/*this*/ IPSet s, params ꓸꓸꓸnetꓸIP itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, item) in range(items)) {
        if (!s.Has(item)) {
            return false;
        }
    }
    return true;
}

internal static IPSet Difference⁔(/*this*/ IPSet s, IPSet s2) {
    var result = new IPSet(0);
    foreach (var (k, i) in s) {
        var (_, found) = s2[k, ꟷ];
        if (found) {
            continue;
        }
        result[k] = i;
    }
    return result;
}

internal static slice<@string> StringSlice⁔(/*this*/ IPSet s) {
    var a = new slice<@string>(0, len(s));
    foreach (var (k, _) in s) {
        a = append(a, k);
    }
    return a;
}

internal static bool IsSuperset⁔(/*this*/ IPSet s, IPSet s2) {
    foreach (var (k, _) in s2) {
        var (_, found) = s[k, ꟷ];
        if (!found) {
            return false;
        }
    }
    return true;
}

internal static bool Equal⁔(/*this*/ IPSet s, IPSet s2) {
    return len(s) == len(s2) && s.IsSuperset(s2);
}

internal static nint Len⁔(/*this*/ IPSet s) {
    return len(s);
}

} // end net_package
