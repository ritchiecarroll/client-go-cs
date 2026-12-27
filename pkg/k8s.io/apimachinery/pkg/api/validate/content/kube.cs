/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api.validate;

using regexp = regexp_package;
using strings = strings_package;

partial class content_package {

internal static readonly @string labelKeyCharFmt = "[A-Za-z0-9]"u8;
internal static readonly @string labelKeyExtCharFmt = "[-A-Za-z0-9_.]"u8;
internal static readonly @string labelKeyFmt = "([A-Za-z0-9][-A-Za-z0-9_.]*)?[A-Za-z0-9]";
internal static readonly @string labelKeyErrMsg = "must consist of alphanumeric characters, '-', '_' or '.', and must start and end with an alphanumeric character"u8;
internal const nint labelKeyMaxLength = 63;

internal static ж<regexp.Regexp> labelKeyRegexp = regexp.MustCompile("^"u8 + labelKeyFmt + "$"u8);

public static readonly ж<Func<@string, slice<@string>>> ᏑIsQualifiedName = new StaticBox<Func<@string, slice<@string>>>(default(Func<@string, slice<@string>>));
public static ref Func<@string, slice<@string>> IsQualifiedName => ref ((StaticBox<Func<@string, slice<@string>>>)ᏑIsQualifiedName).ValueSlot;
internal static void initᴛIsQualifiedName() { IsQualifiedName = IsLabelKey; }

public static slice<@string> IsLabelKey(@string value) {
    slice<@string> errs = default;
    var parts = strings.Split(value, "/");
    @string name = default;
    switch (len(parts)) {
    case 1: {
        name = parts[0];
        break;
    }
    case 2: {
        @string prefix = default;
        (prefix, name) = (parts[0], parts[1]);
        if (len(prefix) == 0) {
            errs = append(errs, "prefix part "u8 + EmptyError());
        } else if (IsDNS1123Subdomain(prefix) is var msgs && len(msgs) != 0) {
            errs = appendꓸꓸꓸ(errs, prefixEach(msgs, "prefix part "));
        }
        break;
    }
    default: {
        return append(errs, "a valid label key "u8 + RegexError(labelKeyErrMsg, labelKeyFmt, "MyName", "my.name", "123-abc") + " with an optional DNS subdomain prefix and '/' (e.g. 'example.com/MyName')"u8);
    }}

    if (len(name) == 0) {
        errs = append(errs, "name part "u8 + EmptyError());
    } else if (len(name) > labelKeyMaxLength) {
        errs = append(errs, "name part "u8 + MaxLenError(labelKeyMaxLength));
    }
    if (!labelKeyRegexp.MatchString(name)) {
        errs = append(errs, "name part "u8 + RegexError(labelKeyErrMsg, labelKeyFmt, "MyName", "my.name", "123-abc"));
    }
    return errs;
}

internal static readonly @string labelValueFmt = "(([A-Za-z0-9][-A-Za-z0-9_.]*)?[A-Za-z0-9])?";
internal static readonly @string labelValueErrMsg = "a valid label must be an empty string or consist of alphanumeric characters, '-', '_' or '.', and must start and end with an alphanumeric character"u8;

public const nint LabelValueMaxLength = 63;

internal static ж<regexp.Regexp> labelValueRegexp = regexp.MustCompile("^"u8 + labelValueFmt + "$"u8);

public static slice<@string> IsLabelValue(@string value) {
    slice<@string> errs = default;
    if (len(value) > LabelValueMaxLength) {
        errs = append(errs, MaxLenError(LabelValueMaxLength));
    }
    if (!labelValueRegexp.MatchString(value)) {
        errs = append(errs, RegexError(labelValueErrMsg, labelValueFmt, "MyValue", "my_value", "12345"));
    }
    return errs;
}

internal static slice<@string> prefixEach(slice<@string> msgs, @string prefix) {
    foreach (var i in range(len(msgs))) {
        msgs[i] = prefix + msgs[i];
    }
    return msgs;
}

public static slice<@string> IsPrefixedLabelKey(@string value) {
    var errs = IsLabelKey(value); if (len(errs) > 0) {
        return errs;
    }

    var segments = strings.Split(value, "/");
    if (len(segments) != 2) {
        return ["must include a prefix (e.g. 'example.com/key')"];
    }
    return default;
}

} // end content_package
