namespace go.github.com.emicklei.go_restful.v3;

using bytes = bytes_package;
using strings = strings_package;

partial class restful_package {

partial interface PathProcessor {
    map<@string, @string> ExtractParameters(ж<Route> route, ж<WebService> webService, @string urlPath);
}

partial struct defaultPathProcessor {
}

internal static map<@string, @string> ExtractParameters⁔(/*this*/ defaultPathProcessor d, ж<Route> Ꮡr, ж<WebService> _, @string urlPath) {
    ref var r = ref Ꮡr.DerefOrNull();

    var urlParts = tokenizePath(urlPath);
    var pathParameters = new map<@string, @string>{};
    foreach (var (i, vᴛ1) in range(r.pathParts)) {
        var key = vᴛ1;

        @string value = default;
        if (i >= len(urlParts)) {
            value = "";
        } else {
            value = urlParts[i];
        }
        if (r.hasCustomVerb && hasCustomVerb(key)) {
            key = removeCustomVerb(key);
            value = removeCustomVerb(value);
        }

        if (strings.Index(key, "{") > -1) {
            nint colon = strings.Index(key, ":"); if (colon != -1) {
                @string regPart = key.slice(colon + 1, len(key) - 1);
                @string keyPart = key.slice(1, colon);
                if (regPart == "*"u8) {
                    pathParameters[keyPart] = untokenizePath(i, urlParts);
                    break;
                } else {
                    pathParameters[keyPart] = value;
                }
            } else {
                nint startIndex = strings.Index(key, "{");
                nint endKeyIndex = strings.Index(key, "}");

                nint suffixLength = len(key) - endKeyIndex - 1;
                nint endValueIndex = len(value) - suffixLength;

                pathParameters[key.slice(startIndex + 1, endKeyIndex)] = value.slice(startIndex, endValueIndex);
            }
        }
    }
    return pathParameters;
}

internal static @string untokenizePath(nint offset, slice<@string> parts) {
    ref var buffer = ref heap(new bytes.Buffer(), out var Ꮡbuffer);
    for (nint p = offset; p < len(parts); p++) {
        buffer.WriteString(parts[p]);
        if (p < len(parts) - 1) {
            buffer.WriteString("/");
        }
    }
    return Ꮡbuffer.String();
}

} // end restful_package
