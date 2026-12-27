// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using strings = strings_package;

partial class stringutils_package {

internal static readonly @string collectionFormatSpace = "ssv"u8;
internal static readonly @string collectionFormatTab = "tsv"u8;
internal static readonly @string collectionFormatPipe = "pipes"u8;
internal static readonly @string collectionFormatMulti = "multi"u8;
internal static readonly @string collectionFormatDefaultSep = ","u8;

public static slice<@string> JoinByFormat(slice<@string> data, @string format) {
    if (len(data) == 0) {
        return data;
    }
    @string sep = default;
    switch (ᐧ) {
    case {} when format == collectionFormatSpace: {
        sep = " ";
        break;
    }
    case {} when format == collectionFormatTab: {
        sep = "\t";
        break;
    }
    case {} when format == collectionFormatPipe: {
        sep = "|";
        break;
    }
    case {} when format == collectionFormatMulti: {
        return data;
    }
    default: {
        sep = collectionFormatDefaultSep;
        break;
    }}

    return slice<@string>([strings.Join(data, sep)]);
}

public static slice<@string> SplitByFormat(@string data, @string format) {
    if (data == ""u8) {
        return default;
    }
    @string sep = default;
    switch (ᐧ) {
    case {} when format == collectionFormatSpace: {
        sep = " ";
        break;
    }
    case {} when format == collectionFormatTab: {
        sep = "\t";
        break;
    }
    case {} when format == collectionFormatPipe: {
        sep = "|";
        break;
    }
    case {} when format == collectionFormatMulti: {
        return default;
    }
    default: {
        sep = collectionFormatDefaultSep;
        break;
    }}

    slice<@string> result = default;
    foreach (var (_, s) in range(strings.Split(data, sep))) {
        @string ts = strings.TrimSpace(s); if (ts != ""u8) {
            result = append(result, ts);
        }
    }
    return result;
}

} // end stringutils_package
