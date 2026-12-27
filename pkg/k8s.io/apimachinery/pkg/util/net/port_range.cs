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

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using strconv = strconv_package;
using strings = strings_package;

partial class net_package {

partial struct PortRange {
    public nint Base;
    public nint Size;
}

internal static bool Contains⁔(/*this*/ ref PortRange pr, nint p) {
    return (p >= pr.Base) && ((p - pr.Base) < pr.Size);
}

internal static @string String⁔(/*this*/ PortRange pr) {
    if (pr.Size == 0) {
        return "";
    }
    return fmt.Sprintf("%d-%d"u8, pr.Base, pr.Base + pr.Size - 1);
}

internal static error Set⁔(/*this*/ ref PortRange pr, @string value) {
    const nint SinglePortNotation = /* 1 << iota */ 1;
    const nint HyphenNotation = 2;
    const nint PlusNotation = 4;

    value = strings.TrimSpace(value);
    nint hyphenIndex = strings.Index(value, "-");
    nint plusIndex = strings.Index(value, "+");

    if (value == ""u8) {
        pr.Base = 0;
        pr.Size = 0;
        return default;
    }

    error err = default;
    nint low = default, high = default;
    nint notation = default;

    if (plusIndex == -1 && hyphenIndex == -1) {
        notation |= (nint)(SinglePortNotation);
    }
    if (hyphenIndex != -1) {
        notation |= (nint)(HyphenNotation);
    }
    if (plusIndex != -1) {
        notation |= (nint)(PlusNotation);
    }

    switch (notation) {
    case var ᴛ when ᴛ == SinglePortNotation: {
        nint port = default;
        (port, err) = strconv.Atoi(value);
        if (err != nil) {
            return err;
        }
        low = port;
        high = port;
        break;
    }
    case var ᴛ when ᴛ == HyphenNotation: {
        (low, err) = strconv.Atoi(value.slice(0, hyphenIndex));
        if (err != nil) {
            return err;
        }
        (high, err) = strconv.Atoi(value.slice(hyphenIndex + 1));
        if (err != nil) {
            return err;
        }
        break;
    }
    case var ᴛ when ᴛ == PlusNotation: {
        nint offset = default;
        (low, err) = strconv.Atoi(value.slice(0, plusIndex));
        if (err != nil) {
            return err;
        }
        (offset, err) = strconv.Atoi(value.slice(plusIndex + 1));
        if (err != nil) {
            return err;
        }
        high = low + offset;
        break;
    }
    default: {
        return fmt.Errorf("unable to parse port range: %s"u8, value);
    }}

    if (low > 65535 || high > 65535) {
        return fmt.Errorf("the port range cannot be greater than 65535: %s"u8, value);
    }

    if (high < low) {
        return fmt.Errorf("end port cannot be less than start port: %s"u8, value);
    }

    pr.Base = low;
    pr.Size = 1 + high - low;
    return default;
}

internal static @string Type⁔(/*this*/ ref PortRange _) {
    return "portRange";
}

public static (ж<PortRange>, error) ParsePortRange(@string value) {
    var pr = Ꮡ(new PortRange());
    var err = pr.Set(value);
    if (err != nil) {
        return (default, err);
    }
    return (pr, default);
}

public static ж<PortRange> ParsePortRangeOrDie(@string value) {
    var (pr, err) = ParsePortRange(value);
    if (err != nil) {
        throw panic(fmt.Sprintf("couldn't parse port range %q: %v"u8, value, err));
    }
    return pr;
}

} // end net_package
