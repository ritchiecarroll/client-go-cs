namespace go.github.com.emicklei.go_restful.v3;

using fmt = fmt_package;
using regexp = regexp_package;
using sync = sync_package;

partial class restful_package {

internal static ж<regexp.Regexp> customVerbReg = regexp.MustCompile(":([A-Za-z]+)$");
internal static readonly ж<sync.Map> ᏑcustomVerbCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map customVerbCache => ref ((StaticBox<sync.Map>)ᏑcustomVerbCache).ValueSlot;
internal static bool customVerbCacheEnabled = true;

public static void SetCustomVerbCacheEnabled(bool enabled) {
    customVerbCacheEnabled = enabled;
}

internal static bool hasCustomVerb(@string routeToken) {
    return customVerbReg.MatchString(routeToken);
}

internal static bool isMatchCustomVerb(@string routeToken, @string pathToken) {
    var rs = customVerbReg.FindStringSubmatch(routeToken);
    if (len(rs) < 2) {
        return false;
    }

    @string customVerb = rs[1];
    @string regexPattern = fmt.Sprintf(":%s$"u8, customVerb);

    if (customVerbCacheEnabled) {
        var (specificVerbRegΔ1, found) = getCachedRegexp(ᏑcustomVerbCache, regexPattern); if (found) {
            return specificVerbRegΔ1.MatchString(pathToken);
        }
    }

    var specificVerbReg = regexp.MustCompile(regexPattern);

    if (customVerbCacheEnabled) {
        ᏑcustomVerbCache.Store(regexPattern, specificVerbReg.OrTypedNil());
    }

    return specificVerbReg.MatchString(pathToken);
}

internal static @string removeCustomVerb(@string str) {
    return customVerbReg.ReplaceAllString(str, "");
}

} // end restful_package
