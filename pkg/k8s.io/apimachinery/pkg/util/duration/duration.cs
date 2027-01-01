/*
Copyright 2018 The Kubernetes Authors.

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
using time = time_package;

partial class duration_package {

public static @string ShortHumanDuration(time.Duration d) {
    nint seconds = trunc<nint>(d.Seconds()); if (seconds < -1) {
        return "<invalid>";
    } else if (seconds < 0) {
        return "0s";
    } else if (seconds < 60) {
        return fmt.Sprintf("%ds"u8, seconds);
    } else {
        nint minutes = trunc<nint>(d.Minutes()); if (minutes < 60) {
            return fmt.Sprintf("%dm"u8, minutes);
        } else {
            nint hours = trunc<nint>(d.Hours()); if (hours < 24) {
                return fmt.Sprintf("%dh"u8, hours);
            } else if (hours < 24 * 365) {
                return fmt.Sprintf("%dd"u8, hours / 24);
            }
        }
    }
    return fmt.Sprintf("%dy"u8, trunc<nint>(d.Hours() / 24D / 365D));
}

public static @string HumanDuration(time.Duration d) {
    nint seconds = trunc<nint>(d.Seconds()); if (seconds < -1) {
        return "<invalid>";
    } else if (seconds < 0) {
        return "0s";
    } else if (seconds < 60 * 2) {
        return fmt.Sprintf("%ds"u8, seconds);
    }
    nint minutes = (nint)(d / time.Minute);
    if (minutes < 10) {
        nint s = (nint)(d / time.Second) % 60;
        if (s == 0) {
            return fmt.Sprintf("%dm"u8, minutes);
        }
        return fmt.Sprintf("%dm%ds"u8, minutes, s);
    } else if (minutes < 60 * 3) {
        return fmt.Sprintf("%dm"u8, minutes);
    }
    nint hours = (nint)(d / time.Hour);
    if (hours < 8) {
        nint m = (nint)(d / time.Minute) % 60;
        if (m == 0) {
            return fmt.Sprintf("%dh"u8, hours);
        }
        return fmt.Sprintf("%dh%dm"u8, hours, m);
    } else if (hours < 48) {
        return fmt.Sprintf("%dh"u8, hours);
    } else if (hours < 24 * 8) {
        nint h = hours % 24;
        if (h == 0) {
            return fmt.Sprintf("%dd"u8, hours / 24);
        }
        return fmt.Sprintf("%dd%dh"u8, hours / 24, h);
    } else if (hours < 24 * 365 * 2) {
        return fmt.Sprintf("%dd"u8, hours / 24);
    } else if (hours < 24 * 365 * 8) {
        nint dy = (nint)(hours / 24) % 365;
        if (dy == 0) {
            return fmt.Sprintf("%dy"u8, hours / 24 / 365);
        }
        return fmt.Sprintf("%dy%dd"u8, hours / 24 / 365, dy);
    }
    return fmt.Sprintf("%dy"u8, (nint)(hours / 24 / 365));
}

} // end duration_package
