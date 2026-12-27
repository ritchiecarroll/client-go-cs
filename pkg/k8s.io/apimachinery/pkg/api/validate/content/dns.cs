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

partial class content_package {

internal static readonly @string dns1123LabelFmt = "[a-z0-9]([-a-z0-9]*[a-z0-9])?"u8;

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
internal static readonly @string dns1123SubdomainFmtCaseless = "(?i)[a-z0-9]([-a-z0-9]*[a-z0-9])?(\\.[a-z0-9]([-a-z0-9]*[a-z0-9])?)*";
internal static readonly @string dns1123SubdomainErrorMsg = "a lowercase RFC 1123 subdomain must consist of lower case alphanumeric characters, '-' or '.', and must start and end with an alphanumeric character"u8;
internal static readonly @string dns1123SubdomainCaselessErrorMsg = "an RFC 1123 subdomain must consist of alphanumeric characters, '-' or '.', and must start and end with an alphanumeric character"u8;

public const nint DNS1123SubdomainMaxLength = 253;

internal static ж<regexp.Regexp> dns1123SubdomainRegexp = regexp.MustCompile("^"u8 + dns1123SubdomainFmt + "$"u8);
internal static ж<regexp.Regexp> dns1123SubdomainCaselessRegexp = regexp.MustCompile("^"u8 + dns1123SubdomainFmtCaseless + "$"u8);

public static slice<@string> IsDNS1123Subdomain(@string value) {
    return isDNS1123Subdomain(value, false);
}

public static slice<@string> IsDNS1123SubdomainCaseless(@string value) {
    return isDNS1123Subdomain(value, true);
}

internal static slice<@string> isDNS1123Subdomain(@string value, bool caseless) {
    slice<@string> errs = default;
    if (len(value) > DNS1123SubdomainMaxLength) {
        errs = append(errs, MaxLenError(DNS1123SubdomainMaxLength));
    }
    @string errorMsg = dns1123SubdomainErrorMsg;
    @string example = "example.com";
    var regexp = dns1123SubdomainRegexp;
    if (caseless) {
        errorMsg = dns1123SubdomainCaselessErrorMsg;
        example = "Example.com";
        regexp = dns1123SubdomainCaselessRegexp;
    }
    if (!regexp.MatchString(value)) {
        errs = append(errs, RegexError(errorMsg, dns1123SubdomainFmt, example));
    }
    return errs;
}

} // end content_package
