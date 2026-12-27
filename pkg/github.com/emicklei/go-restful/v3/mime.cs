namespace go.github.com.emicklei.go_restful.v3;

using strconv = strconv_package;
using strings = strings_package;
using go.github.com.emicklei.go_restful.v3;

partial class restful_package {

partial struct mime {
    internal @string media;
    internal float64 quality;
}

internal static slice<mime> insertMime(slice<mime> l, mime e) {
    foreach (var (i, each) in range(l)) {
        if (e.quality > each.quality) {
            var left = appendꓸꓸꓸ(slice<mime>([]), l.slice(0, i));
            return appendꓸꓸꓸ(append(left, e), l.slice(i));
        }
    }
    return append(l, e);
}

internal static readonly @string qFactorWeightingKey = "q"u8;

internal static slice<mime> /*sorted*/ sortedMimes(@string accept) {
    slice<mime> sorted = default;

    foreach (var (_, each) in range(strings.Split(accept, ","))) {
        var typeAndQuality = strings.Split(strings.Trim(each, " "), ";");
        if (len(typeAndQuality) == 1) {
            sorted = insertMime(sorted, new mime(typeAndQuality[0], 1.0D));
        } else {
            var qAndWeight = strings.Split(typeAndQuality[1], "=");
            if (len(qAndWeight) == 2 && strings.Trim(qAndWeight[0], " ") == qFactorWeightingKey) {
                var (f, err) = strconv.ParseFloat(qAndWeight[1], 64);
                if (err != nil) {
                    traceLogger.Printf("unable to parse quality in %s, %v", each, err);
                } else {
                    sorted = insertMime(sorted, new mime(typeAndQuality[0], f));
                }
            } else {
                sorted = insertMime(sorted, new mime(typeAndQuality[0], 1.0D));
            }
        }
    }
    return sorted;
}

} // end restful_package
