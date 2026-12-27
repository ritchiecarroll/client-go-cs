namespace go.go.yaml.@in.yaml.v2;

using base64 = global::go.encoding.base64_package;
using math = math_package;
using regexp = regexp_package;
using strconv = strconv_package;
using strings = strings_package;
using time = time_package;
using global::go.encoding;

partial class yaml_package {

partial struct resolveMapItem {
    internal any value;
    internal @string tag;
}

internal static slice<byte> resolveTable = new slice<byte>(256);
internal static map<@string, resolveMapItem> resolveMap = new map<@string, resolveMapItem>();

internal partial struct init_type /*dyn*/ {
    internal any v;
    internal @string tag;
    internal slice<@string> l;
}

internal static void init() {
    var t = resolveTable;
    t[(nint)'+'] = (byte)'S';
    t[(nint)'-'] = (byte)'S';
    foreach (var (_, c) in (@string)"0123456789") {
        t[(nint)c] = (byte)'D';
    }
    foreach (var (_, c) in (@string)"yYnNtTfFoO~") {
        t[(nint)c] = (byte)'M';
    }
    t[(nint)'.'] = (byte)'.';

    slice<init_type> resolveMapList = slice<init_type>([
        new(true, yaml_BOOL_TAG, ["y", "Y", "yes", "Yes", "YES"]),
        new(true, yaml_BOOL_TAG, ["true", "True", "TRUE"]),
        new(true, yaml_BOOL_TAG, ["on", "On", "ON"]),
        new(false, yaml_BOOL_TAG, ["n", "N", "no", "No", "NO"]),
        new(false, yaml_BOOL_TAG, ["false", "False", "FALSE"]),
        new(false, yaml_BOOL_TAG, ["off", "Off", "OFF"]),
        new(default, yaml_NULL_TAG, ["", "~", "null", "Null", "NULL"]),
        new(math.NaN(), yaml_FLOAT_TAG, [".nan", ".NaN", ".NAN"]),
        new(math.Inf(+1), yaml_FLOAT_TAG, [".inf", ".Inf", ".INF"]),
        new(math.Inf(+1), yaml_FLOAT_TAG, ["+.inf", "+.Inf", "+.INF"]),
        new(math.Inf(-1), yaml_FLOAT_TAG, ["-.inf", "-.Inf", "-.INF"]),
        new((@string)"<<", yaml_MERGE_TAG, ["<<"])
    ]);

    var m = resolveMap;
    foreach (var (_, item) in range(resolveMapList)) {
        foreach (var (_, s) in range(item.l)) {
            m[s] = new resolveMapItem(item.v, item.tag);
        }
    }
}

internal static readonly @string longTagPrefix = "tag:yaml.org,2002:"u8;

internal static @string shortTag(@string tag) {
    if (strings.HasPrefix(tag, longTagPrefix)) {
        return "!!" + tag[(int)(len(longTagPrefix))..];
    }
    return tag;
}

internal static @string longTag(@string tag) {
    if (strings.HasPrefix(tag, "!!")) {
        return longTagPrefix + tag[2..];
    }
    return tag;
}

internal static bool resolvableTag(@string tag) {
    switch (ᐧ) {
    case {} when tag == ""u8 || tag == yaml_STR_TAG || tag == yaml_BOOL_TAG || tag == yaml_INT_TAG || tag == yaml_FLOAT_TAG || tag == yaml_NULL_TAG || tag == yaml_TIMESTAMP_TAG: {
        return true;
    }}

    return false;
}

internal static ж<regexp.Regexp> yamlStyleFloat = regexp.MustCompile(@"^[-+]?(\.[0-9]+|[0-9]+(\.[0-9]*)?)([eE][-+]?[0-9]+)?$");

internal static (@string rtag, any @out) resolve(@string tag, @string @in) { @string rtag = default; any @out = default; GoFrame ᒐ = default; try {
    if (!resolvableTag(tag)) {
        (rtag, @out) = (tag, @in); goto ᒐdone;
    }

    defer([GoFunc("resolve.func1")] () => {
        var tagᴛ1 = tag;
        switch (ᐧ) {
        case {} when tagᴛ1 == ""u8 || tagᴛ1 == rtag || tagᴛ1 == yaml_STR_TAG || tagᴛ1 == yaml_BINARY_TAG: {
            return;
        }
        case {} when tagᴛ1 == yaml_FLOAT_TAG: {
            if (rtag == yaml_INT_TAG) {
                switch (@out.type()) {
                case int64 v: {
                    rtag = yaml_FLOAT_TAG;
                    @out = (float64)v;
                    return;
                }
                case nint v: {
                    rtag = yaml_FLOAT_TAG;
                    @out = (float64)v;
                    return;
                }}
            }
            break;
        }}

        failf("cannot decode %s `%s` as a %s", shortTag(rtag), @in, shortTag(tag));
    }, ref ᒐ);

    var hint = (byte)'N';
    if (@in != ""u8) {
        hint = resolveTable[@in[0]];
    }
    if (hint != 0 && tag != yaml_STR_TAG && tag != yaml_BINARY_TAG) {
        if (resolveMap[@in, ꟷ] is (var item, true)) {
            (rtag, @out) = (item.tag, item.value); goto ᒐdone;
        }

        switch (hint) {
        case (byte)'M': {
            break;
        }
        case (byte)'.': {
            var (floatv, err) = strconv.ParseFloat(@in, 64);
            if (err == nil) {
                (rtag, @out) = (yaml_FLOAT_TAG, floatv); goto ᒐdone;
            }
            break;
        }
        case (byte)'D' or (byte)'S': {
            if (tag == ""u8 || tag == yaml_TIMESTAMP_TAG) {
                var (t, ok) = parseTimestamp(@in);
                if (ok) {
                    (rtag, @out) = (yaml_TIMESTAMP_TAG, t); goto ᒐdone;
                }
            }

            @string plain = strings.Replace(@in, "_", "", -1);
            var (intv, err) = strconv.ParseInt(plain, 0, 64);
            if (err == nil) {
                if (intv == (int64)(nint)intv) {
                    (rtag, @out) = (yaml_INT_TAG, (nint)intv); goto ᒐdone;
                } else {
                    (rtag, @out) = (yaml_INT_TAG, intv); goto ᒐdone;
                }
            }
            (var uintv, err) = strconv.ParseUint(plain, 0, 64);
            if (err == nil) {
                (rtag, @out) = (yaml_INT_TAG, uintv); goto ᒐdone;
            }
            if (yamlStyleFloat.MatchString(plain)) {
                var (floatv, errΔ1) = strconv.ParseFloat(plain, 64);
                if (errΔ1 == nil) {
                    (rtag, @out) = (yaml_FLOAT_TAG, floatv); goto ᒐdone;
                }
            }
            if (strings.HasPrefix(plain, "0b")) {
                var (intvΔ1, errΔ2) = strconv.ParseInt(plain[2..], 2, 64);
                if (errΔ2 == nil) {
                    if (intvΔ1 == (int64)(nint)intvΔ1) {
                        (rtag, @out) = (yaml_INT_TAG, (nint)intvΔ1); goto ᒐdone;
                    } else {
                        (rtag, @out) = (yaml_INT_TAG, intvΔ1); goto ᒐdone;
                    }
                }
                (var uintvΔ1, errΔ2) = strconv.ParseUint(plain[2..], 2, 64);
                if (errΔ2 == nil) {
                    (rtag, @out) = (yaml_INT_TAG, uintvΔ1); goto ᒐdone;
                }
            } else if (strings.HasPrefix(plain, "-0b")) {
                var (intvΔ2, errΔ3) = strconv.ParseInt("-" + plain[3..], 2, 64);
                if (errΔ3 == nil) {
                    if (true || intvΔ2 == (int64)(nint)intvΔ2) {
                        (rtag, @out) = (yaml_INT_TAG, (nint)intvΔ2); goto ᒐdone;
                    } else {
                        (rtag, @out) = (yaml_INT_TAG, intvΔ2); goto ᒐdone;
                    }
                }
            }
            break;
        }
        default: {
            throw panic("resolveTable item not yet handled: " + ((@string)(rune)hint) + " (with " + @in + ")");
            break;
        }}

    }
    (rtag, @out) = (yaml_STR_TAG, @in);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (rtag, @out); }

internal static @string encodeBase64(@string s) {
    const nint lineLen = 70;
    nint encLen = base64.StdEncoding.EncodedLen(len(s));
    nint lines = encLen / lineLen + 1;
    var buf = new slice<byte>(encLen * 2 + lines);
    var @in = buf.slice(0, encLen);
    var @out = buf.slice(encLen);
    base64.StdEncoding.Encode(@in, slice<byte>(s));
    nint k = 0;
    for (nint i = 0; i < len(@in); i += lineLen) {
        nint j = i + lineLen;
        if (j > len(@in)) {
            j = len(@in);
        }
        k += copy(@out.slice(k), @in.slice(i, j));
        if (lines > 1) {
            @out[k] = (byte)'\n';
            k++;
        }
    }
    return (@string)(@out.slice(0, k));
}

internal static slice<@string> allowedTimestampFormats = [
    "2006-1-2T15:4:5.999999999Z07:00",
    "2006-1-2t15:4:5.999999999Z07:00",
    "2006-1-2 15:4:5.999999999",
    "2006-1-2"
];

internal static (time.Time, bool) parseTimestamp(@string s) {
    nint i = 0;
    for (; i < len(s); i++) {
        var c = s[i]; if (c < '0' || c > '9') {
            break;
        }
    }
    if (i != 4 || i == len(s) || s[i] != '-') {
        return (new time.Time(), false);
    }
    foreach (var (_, format) in range(allowedTimestampFormats)) {
        var (t, err) = time.Parse(format, s); if (err == nil) {
            return (t, true);
        }
    }
    return (new time.Time(), false);
}

} // end yaml_package
