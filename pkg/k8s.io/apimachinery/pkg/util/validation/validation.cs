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

using fmt = fmt_package;
using math = math_package;
using regexp = regexp_package;
using strings = strings_package;
using unicode = unicode_package;
using content = go.k8s.io.apimachinery.pkg.api.validate.content_package;
using field = go.k8s.io.apimachinery.pkg.util.validation.field_package;
using go.k8s.io.apimachinery.pkg.api.validate;
using go.k8s.io.apimachinery.pkg.util.validation;
using ꓸꓸꓸstring = variadic<@string>;

partial class validation_package {

public static readonly ж<Func<@string, slice<@string>>> ᏑIsQualifiedName = new StaticBox<Func<@string, slice<@string>>>(content.IsLabelKey);
public static ref Func<@string, slice<@string>> IsQualifiedName => ref ((StaticBox<Func<@string, slice<@string>>>)ᏑIsQualifiedName).ValueSlot;

public static field.ErrorList IsFullyQualifiedName(ж<field.Path> fldPath, @string name) {
    field.ErrorList allErrors = default;
    if (len(name) == 0) {
        return append(allErrors, field.Required(fldPath, ""));
    }
    var errs = IsDNS1123Subdomain(name); if (len(errs) > 0) {
        return append(allErrors, field.Invalid(fldPath, name, strings.Join(errs, ",")));
    }
    if (len(strings.Split(name, ".")) < 3) {
        return append(allErrors, field.Invalid(fldPath, name, "should be a domain with at least three segments separated by dots"));
    }
    return allErrors;
}

public static field.ErrorList IsFullyQualifiedDomainName(ж<field.Path> fldPath, @string name) {
    field.ErrorList allErrors = default;
    if (len(name) == 0) {
        return append(allErrors, field.Required(fldPath, ""));
    }
    if (strings.HasSuffix(name, ".")) {
        name = name.slice(0, len(name) - 1);
    }
    {
        var errs = IsDNS1123Subdomain(name); if (len(errs) > 0) {
            return append(allErrors, field.Invalid(fldPath, name, strings.Join(errs, ",")));
        }
    }
    if (len(strings.Split(name, ".")) < 2) {
        return append(allErrors, field.Invalid(fldPath, name, "should be a domain with at least two segments separated by dots"));
    }
    foreach (var (_, label) in range(strings.Split(name, "."))) {
        var errs = IsDNS1123Label(label); if (len(errs) > 0) {
            return append(allErrors, field.Invalid(fldPath, label, strings.Join(errs, ",")));
        }
    }
    return allErrors;
}

internal static readonly @string httpPathFmt = @"[A-Za-z0-9/\-._~%!$&'()*+,;=:]+"u8;

internal static ж<regexp.Regexp> httpPathRegexp = regexp.MustCompile("^"u8 + httpPathFmt + "$"u8);

public static field.ErrorList IsDomainPrefixedPath(ж<field.Path> fldPath, @string dpPath) {
    field.ErrorList allErrs = default;
    if (len(dpPath) == 0) {
        return append(allErrs, field.Required(fldPath, ""));
    }

    var segments = strings.SplitN(dpPath, "/", 2);
    if (len(segments) != 2 || len(segments[0]) == 0 || len(segments[1]) == 0) {
        return append(allErrs, field.Invalid(fldPath, dpPath, "must be a domain-prefixed path (such as \"acme.io/foo\")"));
    }

    @string host = segments[0];
    foreach (var (_, err) in range(IsDNS1123Subdomain(host))) {
        allErrs = append(allErrs, field.Invalid(fldPath, host, err));
    }

    @string path = segments[1];
    if (!httpPathRegexp.MatchString(path)) {
        return append(allErrs, field.Invalid(fldPath, path, RegexError("Invalid path", httpPathFmt)));
    }

    return allErrs;
}

public static field.ErrorList IsDomainPrefixedKey(ж<field.Path> fldPath, @string key) {
    field.ErrorList allErrs = default;
    if (len(key) == 0) {
        return append(allErrs, field.Required(fldPath, ""));
    }
    foreach (var (_, errMessages) in range(content.IsLabelKey(key))) {
        allErrs = append(allErrs, field.Invalid(fldPath, key, errMessages));
    }

    if (len(allErrs) > 0) {
        return allErrs;
    }

    var segments = strings.Split(key, "/");
    if (len(segments) != 2) {
        return append(allErrs, field.Invalid(fldPath, key, "must be a domain-prefixed key (such as \"acme.io/foo\")"));
    }

    return allErrs;
}

public const nint LabelValueMaxLength = /* content.LabelValueMaxLength */ 63;

public static readonly ж<Func<@string, slice<@string>>> ᏑIsValidLabelValue = new StaticBox<Func<@string, slice<@string>>>(content.IsLabelValue);
public static ref Func<@string, slice<@string>> IsValidLabelValue => ref ((StaticBox<Func<@string, slice<@string>>>)ᏑIsValidLabelValue).ValueSlot;

internal static readonly @string dns1123LabelFmt = "[a-z0-9]([-a-z0-9]*[a-z0-9])?"u8;
internal static readonly @string dns1123LabelFmtWithUnderscore = "_?[a-z0-9]([-_a-z0-9]*[a-z0-9])?"u8;

internal static readonly @string dns1123LabelErrMsg = "a lowercase RFC 1123 label must consist of lower case alphanumeric characters or '-', and must start and end with an alphanumeric character"u8;

public const nint DNS1123LabelMaxLength = 63;

internal static ж<regexp.Regexp> dns1123LabelRegexp = regexp.MustCompile("^"u8 + dns1123LabelFmt + "$"u8);

public static slice<@string> IsDNS1123Label(@string value) {
    slice<@string> errs = default;
    if (len(value) > DNS1123LabelMaxLength) {
        errs = append(errs, MaxLenError(DNS1123LabelMaxLength));
    }
    if (!dns1123LabelRegexp.MatchString(value)) {
        if (dns1123SubdomainRegexp.MatchString(value)) {
            errs = append(errs, (@string)"must not contain dots");
        } else {
            errs = append(errs, RegexError(dns1123LabelErrMsg, dns1123LabelFmt, "my-name", "123-abc"));
        }
    }
    return errs;
}

internal static readonly @string dns1123SubdomainFmt = "[a-z0-9]([-a-z0-9]*[a-z0-9])?(\\.[a-z0-9]([-a-z0-9]*[a-z0-9])?)*";
internal static readonly @string dns1123SubdomainErrorMsg = "a lowercase RFC 1123 subdomain must consist of lower case alphanumeric characters, '-' or '.', and must start and end with an alphanumeric character"u8;

internal static readonly @string dns1123SubdomainFmtWithUnderscore = "_?[a-z0-9]([-_a-z0-9]*[a-z0-9])?(\\._?[a-z0-9]([-_a-z0-9]*[a-z0-9])?)*";
internal static readonly @string dns1123SubdomainErrorMsgFG = "a lowercase RFC 1123 subdomain must consist of lower case alphanumeric characters, '_', '-' or '.', and must start and end with an alphanumeric character"u8;

public const nint DNS1123SubdomainMaxLength = 253;

internal static ж<regexp.Regexp> dns1123SubdomainRegexp = regexp.MustCompile("^"u8 + dns1123SubdomainFmt + "$"u8);
internal static ж<regexp.Regexp> dns1123SubdomainRegexpWithUnderscore = regexp.MustCompile("^"u8 + dns1123SubdomainFmtWithUnderscore + "$"u8);

public static slice<@string> IsDNS1123Subdomain(@string value) {
    slice<@string> errs = default;
    if (len(value) > DNS1123SubdomainMaxLength) {
        errs = append(errs, MaxLenError(DNS1123SubdomainMaxLength));
    }
    if (!dns1123SubdomainRegexp.MatchString(value)) {
        errs = append(errs, RegexError(dns1123SubdomainErrorMsg, dns1123SubdomainFmt, "example.com"));
    }
    return errs;
}

public static slice<@string> IsDNS1123SubdomainWithUnderscore(@string value) {
    slice<@string> errs = default;
    if (len(value) > DNS1123SubdomainMaxLength) {
        errs = append(errs, MaxLenError(DNS1123SubdomainMaxLength));
    }
    if (!dns1123SubdomainRegexpWithUnderscore.MatchString(value)) {
        errs = append(errs, RegexError(dns1123SubdomainErrorMsgFG, dns1123SubdomainFmtWithUnderscore, "example.com"));
    }
    return errs;
}

internal static readonly @string dns1035LabelFmt = "[a-z]([-a-z0-9]*[a-z0-9])?"u8;
internal static readonly @string dns1035LabelErrMsg = "a DNS-1035 label must consist of lower case alphanumeric characters or '-', start with an alphabetic character, and end with an alphanumeric character"u8;

public const nint DNS1035LabelMaxLength = 63;

internal static ж<regexp.Regexp> dns1035LabelRegexp = regexp.MustCompile("^"u8 + dns1035LabelFmt + "$"u8);

public static slice<@string> IsDNS1035Label(@string value) {
    slice<@string> errs = default;
    if (len(value) > DNS1035LabelMaxLength) {
        errs = append(errs, MaxLenError(DNS1035LabelMaxLength));
    }
    if (!dns1035LabelRegexp.MatchString(value)) {
        errs = append(errs, RegexError(dns1035LabelErrMsg, dns1035LabelFmt, "my-name", "abc-123"));
    }
    return errs;
}

internal static readonly @string wildcardDNS1123SubdomainFmt = "\\*\\.[a-z0-9]([-a-z0-9]*[a-z0-9])?(\\.[a-z0-9]([-a-z0-9]*[a-z0-9])?)*";
internal static readonly @string wildcardDNS1123SubdomainErrMsg = "a wildcard DNS-1123 subdomain must start with '*.', followed by a valid DNS subdomain, which must consist of lower case alphanumeric characters, '-' or '.' and end with an alphanumeric character"u8;

public static slice<@string> IsWildcardDNS1123Subdomain(@string value) {
    var wildcardDNS1123SubdomainRegexp = regexp.MustCompile("^"u8 + wildcardDNS1123SubdomainFmt + "$"u8);

    slice<@string> errs = default;
    if (len(value) > DNS1123SubdomainMaxLength) {
        errs = append(errs, MaxLenError(DNS1123SubdomainMaxLength));
    }
    if (!wildcardDNS1123SubdomainRegexp.MatchString(value)) {
        errs = append(errs, RegexError(wildcardDNS1123SubdomainErrMsg, wildcardDNS1123SubdomainFmt, "*.example.com"));
    }
    return errs;
}

public static readonly ж<Func<@string, slice<@string>>> ᏑIsCIdentifier = new StaticBox<Func<@string, slice<@string>>>(content.IsCIdentifier);
public static ref Func<@string, slice<@string>> IsCIdentifier => ref ((StaticBox<Func<@string, slice<@string>>>)ᏑIsCIdentifier).ValueSlot;

public static slice<@string> IsValidPortNum(nint port) {
    if (1 <= port && port <= 65535) {
        return default;
    }
    return slice<@string>([InclusiveRangeError(1, 65535)]);
}

public static slice<@string> IsInRange(nint value, nint min, nint max) {
    if (value >= min && value <= max) {
        return default;
    }
    return slice<@string>([InclusiveRangeError(min, max)]);
}

internal static UntypedInt minUserID => 0;
internal static UntypedInt maxUserID => /* math.MaxInt32 */ 2147483647;
internal static UntypedInt minGroupID => 0;
internal static UntypedInt maxGroupID => /* math.MaxInt32 */ 2147483647;

public static slice<@string> IsValidGroupID(int64 gid) {
    if (minGroupID <= gid && gid <= maxGroupID) {
        return default;
    }
    return slice<@string>([InclusiveRangeError(minGroupID, maxGroupID)]);
}

public static slice<@string> IsValidUserID(int64 uid) {
    if (minUserID <= uid && uid <= maxUserID) {
        return default;
    }
    return slice<@string>([InclusiveRangeError(minUserID, maxUserID)]);
}

internal static ж<regexp.Regexp> portNameCharsetRegex = regexp.MustCompile("^[-a-z0-9]+$");
internal static ж<regexp.Regexp> portNameOneLetterRegexp = regexp.MustCompile("[a-z]");

public static slice<@string> IsValidPortName(@string port) {
    slice<@string> errs = default;
    if (len(port) > 15) {
        errs = append(errs, MaxLenError(15));
    }
    if (!portNameCharsetRegex.MatchString(port)) {
        errs = append(errs, (@string)"must contain only alpha-numeric characters (a-z, 0-9), and hyphens (-)");
    }
    if (!portNameOneLetterRegexp.MatchString(port)) {
        errs = append(errs, (@string)"must contain at least one letter (a-z)");
    }
    if (strings.Contains(port, "--")) {
        errs = append(errs, (@string)"must not contain consecutive hyphens");
    }
    if (len(port) > 0 && (port[0] == '-' || port[len(port) - 1] == '-')) {
        errs = append(errs, (@string)"must not begin or end with a hyphen");
    }
    return errs;
}

internal static readonly @string percentFmt = "[0-9]+%"u8;
internal static readonly @string percentErrMsg = "a valid percent string must be a numeric string followed by an ending '%'"u8;

internal static ж<regexp.Regexp> percentRegexp = regexp.MustCompile("^"u8 + percentFmt + "$"u8);

public static slice<@string> IsValidPercent(@string percent) {
    if (!percentRegexp.MatchString(percent)) {
        return slice<@string>([RegexError(percentErrMsg, percentFmt, "1%", "93%")]);
    }
    return default;
}

internal static readonly @string httpHeaderNameFmt = "[-A-Za-z0-9]+"u8;
internal static readonly @string httpHeaderNameErrMsg = "a valid HTTP header must consist of alphanumeric characters or '-'"u8;

internal static ж<regexp.Regexp> httpHeaderNameRegexp = regexp.MustCompile("^"u8 + httpHeaderNameFmt + "$"u8);

public static slice<@string> IsHTTPHeaderName(@string value) {
    if (!httpHeaderNameRegexp.MatchString(value)) {
        return slice<@string>([RegexError(httpHeaderNameErrMsg, httpHeaderNameFmt, "X-Header-Name")]);
    }
    return default;
}

internal static readonly @string envVarNameFmt = "[-._a-zA-Z][-._a-zA-Z0-9]*"u8;
internal static readonly @string envVarNameFmtErrMsg = "a valid environment variable name must consist of alphabetic characters, digits, '_', '-', or '.', and must not start with a digit"u8;

internal static readonly @string relaxedEnvVarNameFmtErrMsg = "a valid environment variable name must consist only of printable ASCII characters other than '='"u8;

internal static ж<regexp.Regexp> envVarNameRegexp = regexp.MustCompile("^" + envVarNameFmt + "$");

public static slice<@string> IsEnvVarName(@string value) {
    slice<@string> errs = default;
    if (!envVarNameRegexp.MatchString(value)) {
        errs = append(errs, RegexError(envVarNameFmtErrMsg, envVarNameFmt, "my.env-name", "MY_ENV.NAME", "MyEnvName1"));
    }

    errs = appendꓸꓸꓸ(errs, hasChDirPrefix(value));
    return errs;
}

public static slice<@string> IsRelaxedEnvVarName(@string value) {
    slice<@string> errs = default;

    if (len(value) == 0) {
        errs = append(errs, "environment variable name "u8 + EmptyError());
    }

    foreach (var (_, r) in value) {
        if (r > unicode.MaxASCII || !unicode.IsPrint(r) || r == '=') {
            errs = append(errs, relaxedEnvVarNameFmtErrMsg);
            break;
        }
    }

    return errs;
}

internal static readonly @string configMapKeyFmt = @"[-._a-zA-Z0-9]+"u8;
internal static readonly @string configMapKeyErrMsg = "a valid config key must consist of alphanumeric characters, '-', '_' or '.'"u8;

internal static ж<regexp.Regexp> configMapKeyRegexp = regexp.MustCompile("^" + configMapKeyFmt + "$");

public static slice<@string> IsConfigMapKey(@string value) {
    slice<@string> errs = default;
    if (len(value) > DNS1123SubdomainMaxLength) {
        errs = append(errs, MaxLenError(DNS1123SubdomainMaxLength));
    }
    if (!configMapKeyRegexp.MatchString(value)) {
        errs = append(errs, RegexError(configMapKeyErrMsg, configMapKeyFmt, "key.name", "KEY_NAME", "key-name"));
    }
    errs = appendꓸꓸꓸ(errs, hasChDirPrefix(value));
    return errs;
}

public static @string MaxLenError(nint length) {
    return fmt.Sprintf("must be no more than %d characters"u8, length);
}

public static @string RegexError(@string msg, @string fmt, params ꓸꓸꓸstring examplesʗp) {
    var examples = examplesʗp.sslice();

    if (len(examples) == 0) {
        return msg + " (regex used for validation is '"u8 + fmt + "')"u8;
    }
    msg += " (e.g. "u8;
    foreach (var i in range(len(examples))) {
        if (i > 0) {
            msg += " or "u8;
        }
        msg += "'" + examples[i] + "', ";
    }
    msg += "regex used for validation is '"u8 + fmt + "')"u8;
    return msg;
}

public static @string EmptyError() {
    return "must be non-empty";
}

public static @string InclusiveRangeError(nint lo, nint hi) {
    return fmt.Sprintf(@"must be between %d and %d, inclusive"u8, lo, hi);
}

internal static slice<@string> hasChDirPrefix(@string value) {
    slice<@string> errs = default;
    switch (ᐧ) {
    case {} when value == "."u8: {
        errs = append(errs, (@string)@"must not be '.'");
        break;
    }
    case {} when value == ".."u8: {
        errs = append(errs, (@string)@"must not be '..'");
        break;
    }
    case {} when strings.HasPrefix(value, ".."): {
        errs = append(errs, (@string)@"must not start with '..'");
        break;
    }}

    return errs;
}

} // end validation_package
