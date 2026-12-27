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

namespace go.k8s.io.apimachinery.pkg.util;

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;
using regexp = regexp_package;
using strconv = strconv_package;
using strings = strings_package;
using apimachineryversion = go.k8s.io.apimachinery.pkg.version_package;
using version = go.k8s.io.apimachinery.pkg.version_package;

partial class version_package {

partial struct Version {
    internal slice<nuint> components;
    internal bool semver;
    internal @string preRelease;
    internal @string buildMetadata;
}

internal static ж<regexp.Regexp> versionMatchRE = regexp.MustCompile(@"^\s*v?([0-9]+(?:\.[0-9]+)*)(.*)*$");
internal static ж<regexp.Regexp> extraMatchRE = regexp.MustCompile(@"^(?:-([0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?(?:\+([0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?\s*$");

internal static (ж<Version>, error) parse(@string str, bool semver) {
    var parts = versionMatchRE.FindStringSubmatch(str);
    if (parts == nil) {
        return (default, fmt.Errorf("could not parse %q as version"u8, str));
    }
    @string numbers = parts[1];
    @string extra = parts[2];

    var components = strings.Split(numbers, ".");
    if ((semver && len(components) != 3) || (!semver && len(components) < 2)) {
        return (default, fmt.Errorf("illegal version string %q"u8, str));
    }

    var v = Ꮡ(new Version(
        components: new slice<nuint>(len(components)),
        semver: semver
    ));
    foreach (var (i, comp) in range(components)) {
        if ((i == 0 || semver) && strings.HasPrefix(comp, "0") && comp != "0"u8) {
            return (default, fmt.Errorf("illegal zero-prefixed version component %q in %q"u8, comp, str));
        }
        var (num, err) = strconv.ParseUint(comp, 10, 0);
        if (err != nil) {
            return (default, fmt.Errorf("illegal non-numeric version component %q in %q: %v"u8, comp, str, err));
        }
        v.components[i] = (nuint)num;
    }

    if (semver && extra != ""u8) {
        var extraParts = extraMatchRE.FindStringSubmatch(extra);
        if (extraParts == nil) {
            return (default, fmt.Errorf("could not parse pre-release/metadata (%s) in version %q"u8, extra, str));
        }
        (v.preRelease, v.buildMetadata) = (extraParts[1], extraParts[2]);

        foreach (var (_, comp) in range(strings.Split(v.preRelease, "."))) {
            var (_, err) = strconv.ParseUint(comp, 10, 0); if (err == nil) {
                if (strings.HasPrefix(comp, "0") && comp != "0"u8) {
                    return (default, fmt.Errorf("illegal zero-prefixed version component %q in %q"u8, comp, str));
                }
            }
        }
    }

    return (v, default);
}

public static (ж<Version>, error) HighestSupportedVersion(slice<@string> versions) {
    if (len(versions) == 0) {
        return (default, errors.New("empty array for supported versions"));
    }

    ж<Version> highestSupportedVersion = default;
    error theErr = default;

    for (nint i = len(versions) - 1; i >= 0; i--) {
        var (currentHighestVer, err) = ParseGeneric(versions[i]);
        if (err != nil) {
            theErr = err;
            continue;
        }

        if (currentHighestVer.Major() > 1) {
            continue;
        }

        if (highestSupportedVersion == nil || highestSupportedVersion.LessThan(currentHighestVer)) {
            highestSupportedVersion = currentHighestVer;
        }
    }

    if (highestSupportedVersion == nil) {
        return (default, fmt.Errorf(
            "could not find a highest supported version from versions (%v) reported: %+v"u8,
            versions, theErr));
    }

    if (highestSupportedVersion.Major() != 1) {
        return (default, fmt.Errorf("highest supported version reported is %v, must be v1.x"u8, highestSupportedVersion.OrTypedNil()));
    }

    return (highestSupportedVersion, default);
}

public static (ж<Version>, error) ParseGeneric(@string str) {
    return parse(str, false);
}

public static ж<Version> MustParseGeneric(@string str) {
    var (v, err) = ParseGeneric(str);
    if (err != nil) {
        throw panic(err);
    }
    return v;
}

public static (ж<Version>, error) Parse(@string str) {
    var (v, err) = parse(str, true);
    if (err != nil) {
        return parse(str, false);
    }
    return (v, err);
}

public static ж<Version> MustParse(@string str) {
    var (v, err) = Parse(str);
    if (err != nil) {
        throw panic(err);
    }
    return v;
}

public static (ж<Version>, error) ParseMajorMinor(@string str) {
    var (v, err) = ParseGeneric(str);
    if (err != nil) {
        return (default, err);
    }
    return (MajorMinor(v.Major(), v.Minor()), default);
}

public static ж<Version> MustParseMajorMinor(@string str) {
    var (v, err) = ParseMajorMinor(str);
    if (err != nil) {
        throw panic(err);
    }
    return v;
}

public static (ж<Version>, error) ParseSemantic(@string str) {
    return parse(str, true);
}

public static ж<Version> MustParseSemantic(@string str) {
    var (v, err) = ParseSemantic(str);
    if (err != nil) {
        throw panic(err);
    }
    return v;
}

public static ж<Version> MajorMinor(nuint major, nuint minor) {
    return Ꮡ(new Version(components: [major, minor]));
}

internal static nuint Major⁔(/*this*/ ref Version v) {
    return v.components[0];
}

internal static nuint Minor⁔(/*this*/ ref Version v) {
    return v.components[1];
}

internal static nuint Patch⁔(/*this*/ ref Version v) {
    if (len(v.components) < 3) {
        return 0;
    }
    return v.components[2];
}

internal static @string BuildMetadata⁔(/*this*/ ref Version v) {
    return v.buildMetadata;
}

internal static @string PreRelease⁔(/*this*/ ref Version v) {
    return v.preRelease;
}

internal static slice<nuint> Components⁔(/*this*/ ref Version v) {
    return v.components;
}

internal static ж<Version> WithMajor⁔(/*this*/ ref Version v, nuint major) {
    ref var result = ref heap<Version>(v, out var Ꮡresult);
    result.components = slice<nuint>([major, v.Minor(), v.Patch()]);
    return Ꮡresult;
}

internal static ж<Version> WithMinor⁔(/*this*/ ref Version v, nuint minor) {
    ref var result = ref heap<Version>(v, out var Ꮡresult);
    result.components = slice<nuint>([v.Major(), minor, v.Patch()]);
    return Ꮡresult;
}

internal static ж<Version> OffsetMinor⁔(/*this*/ ref Version v, nint offset) {
    nuint minor = default;
    if (offset >= 0) {
        minor = v.Minor() + (nuint)offset;
    } else {
        nuint diff = (nuint)(-offset);
        if (diff < v.Minor()) {
            minor = v.Minor() - diff;
        }
    }
    return MajorMinor(v.Major(), minor);
}

internal static ж<Version> SubtractMinor⁔(/*this*/ ref Version v, nuint diff) {
    return v.OffsetMinor(-(nint)diff);
}

internal static ж<Version> AddMinor⁔(/*this*/ ref Version v, nuint diff) {
    return v.OffsetMinor((nint)diff);
}

internal static ж<Version> WithPatch⁔(/*this*/ ref Version v, nuint patch) {
    ref var result = ref heap<Version>(v, out var Ꮡresult);
    result.components = slice<nuint>([v.Major(), v.Minor(), patch]);
    return Ꮡresult;
}

internal static ж<Version> WithPreRelease⁔(/*this*/ ж<Version> Ꮡv, @string preRelease) {
    ref var v = ref Ꮡv.DerefOrNull();

    if (len(preRelease) == 0) {
        return Ꮡv;
    }
    ref var result = ref heap<Version>(v, out var Ꮡresult);
    result.components = slice<nuint>([v.Major(), v.Minor(), v.Patch()]);
    result.preRelease = preRelease;
    return Ꮡresult;
}

internal static ж<Version> WithBuildMetadata⁔(/*this*/ ref Version v, @string buildMetadata) {
    ref var result = ref heap<Version>(v, out var Ꮡresult);
    result.components = slice<nuint>([v.Major(), v.Minor(), v.Patch()]);
    result.buildMetadata = buildMetadata;
    return Ꮡresult;
}

internal static @string String⁔(/*this*/ ж<Version> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    if (Ꮡv == nil) {
        return "<nil>";
    }
    ref var buffer = ref heap(new bytes.Buffer(), out var Ꮡbuffer);

    foreach (var (i, comp) in range(v.components)) {
        if (i > 0) {
            buffer.WriteString(".");
        }
        buffer.WriteString(fmt.Sprintf("%d"u8, comp));
    }
    if (v.preRelease != ""u8) {
        buffer.WriteString("-");
        buffer.WriteString(v.preRelease);
    }
    if (v.buildMetadata != ""u8) {
        buffer.WriteString("+");
        buffer.WriteString(v.buildMetadata);
    }

    return Ꮡbuffer.String();
}

internal static nint compareInternal⁔(/*this*/ ref Version v, ж<Version> Ꮡother) {
    ref var other = ref Ꮡother.DerefOrNull();

    nint vLen = len(v.components);
    nint oLen = len(other.components);
    for (nint i = 0; i < vLen && i < oLen; i++) {
        switch (ᐧ) {
        case {} when other.components[i] < v.components[i]: {
            return 1;
        }
        case {} when other.components[i] > v.components[i]: {
            return -1;
        }}

    }

    switch (ᐧ) {
    case {} when oLen < vLen && !onlyZeros(v.components.slice(oLen)): {
        return 1;
    }
    case {} when oLen > vLen && !onlyZeros(other.components.slice(vLen)): {
        return -1;
    }}

    if (!v.semver || !other.semver) {
        return 0;
    }

    switch (ᐧ) {
    case {} when v.preRelease == ""u8 && other.preRelease != ""u8: {
        return 1;
    }
    case {} when v.preRelease != ""u8 && other.preRelease == ""u8: {
        return -1;
    }
    case {} when v.preRelease == other.preRelease: {
        return 0;
    }}

    var vPR = strings.Split(v.preRelease, ".");
    var oPR = strings.Split(other.preRelease, ".");
    for (nint i = 0; i < len(vPR) && i < len(oPR); i++) {
        var (vNum, err) = strconv.ParseUint(vPR[i], 10, 0);
        if (err == nil) {
            var (oNum, errΔ1) = strconv.ParseUint(oPR[i], 10, 0);
            if (errΔ1 == nil) {
                switch (ᐧ) {
                case {} when oNum < vNum: {
                    return 1;
                }
                case {} when oNum > vNum: {
                    return -1;
                }
                default: {
                    continue;
                    break;
                }}

            }
        }
        if (oPR[i] < vPR[i]) {
            return 1;
        } else if (oPR[i] > vPR[i]) {
            return -1;
        }
    }

    switch (ᐧ) {
    case {} when len(oPR) < len(vPR): {
        return 1;
    }
    case {} when len(oPR) > len(vPR): {
        return -1;
    }}

    return 0;
}

internal static bool onlyZeros(slice<nuint> Δarray) {
    foreach (var (_, num) in range(Δarray)) {
        if (num != 0) {
            return false;
        }
    }
    return true;
}

internal static bool EqualTo⁔(/*this*/ ж<Version> Ꮡv, ж<Version> other) {
    ref var v = ref Ꮡv.DerefOrNull();

    if (Ꮡv == nil) {
        return other == nil;
    }
    if (other == nil) {
        return false;
    }
    return v.compareInternal(other) == 0;
}

internal static bool AtLeast⁔(/*this*/ ref Version v, ж<Version> min) {
    return v.compareInternal(min) != -1;
}

internal static bool LessThan⁔(/*this*/ ref Version v, ж<Version> other) {
    return v.compareInternal(other) == -1;
}

internal static bool GreaterThan⁔(/*this*/ ref Version v, ж<Version> other) {
    return v.compareInternal(other) == 1;
}

internal static (nint, error) Compare⁔(/*this*/ ref Version v, @string other) {
    var (ov, err) = parse(other, v.semver);
    if (err != nil) {
        return (0, err);
    }
    return (v.compareInternal(ov), default);
}

internal static ж<Version> WithInfo⁔(/*this*/ ref Version v, apimachineryversion.Info info) {
    ref var result = ref heap<Version>(v, out var Ꮡresult);
    return Ꮡresult;
}

internal static ж<apimachineryversion.Info> Info⁔(/*this*/ ж<Version> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    if (Ꮡv == nil) {
        return default;
    }
    return Ꮡ(new apimachineryversion.Info(
        Major: Itoa(v.Major()),
        Minor: Itoa(v.Minor()),
        GitVersion: Ꮡv.String()
    ));
}

public static @string Itoa(nuint i) {
    if (i == 0) {
        return "";
    }
    return strconv.Itoa((nint)i);
}

} // end version_package
