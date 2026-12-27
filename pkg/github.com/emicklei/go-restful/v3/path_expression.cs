namespace go.github.com.emicklei.go_restful.v3;

using bytes = bytes_package;
using fmt = fmt_package;
using regexp = regexp_package;
using strings = strings_package;

partial class restful_package {

partial struct pathExpression {
    public nint LiteralCount;
    public slice<@string> VarNames;
    public nint VarCount;
    public ж<regexp.Regexp> Matcher;
    public @string Source;
    internal slice<@string> tokens;
}

internal static (ж<pathExpression>, error) newPathExpression(@string path) {
    ref var expression = ref heap<@string>(out var Ꮡexpression);
    ref var literalCount = ref heap<nint>(out var ᏑliteralCount);
    ref var varCount = ref heap<nint>(out var ᏑvarCount);
    (expression, literalCount, var varNames, varCount, var tokens) = templateToRegularExpression(path);
    var (compiled, err) = regexp.Compile(expression);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new pathExpression(literalCount, varNames, varCount, compiled, expression, tokens)), default);
}

internal static (@string expression, nint literalCount, slice<@string> varNames, nint varCount, slice<@string> tokens) templateToRegularExpression(@string template) {
    nint literalCount = default;
    slice<@string> varNames = default;
    nint varCount = default;
    slice<@string> tokens = default;

    ref var buffer = ref heap(new bytes.Buffer(), out var Ꮡbuffer);
    buffer.WriteString("^");
    tokens = tokenizePath(template);
    foreach (var (_, each) in range(tokens)) {
        if (each == ""u8) {
            continue;
        }
        buffer.WriteString("/");
        if (strings.HasPrefix(each, "{")) {
            nint colon = strings.Index(each, ":");
            @string varName = default;
            if (colon != -1) {
                varName = strings.TrimSpace(each.slice(1, colon));
                @string paramExpr = strings.TrimSpace(each.slice(colon + 1, len(each) - 1));
                if (paramExpr == "*"u8) {
                    buffer.WriteString("(.*)");
                } else {
                    buffer.WriteString(fmt.Sprintf("(%s)"u8, paramExpr));
                }
            } else {
                varName = strings.TrimSpace(each.slice(1, len(each) - 1));
                buffer.WriteString("([^/]+?)");
            }
            varNames = append(varNames, varName);
            varCount += 1;
        } else {
            literalCount += len(each);
            @string encoded = each;
            buffer.WriteString(regexp.QuoteMeta(encoded));
        }
    }
    return (strings.TrimRight(Ꮡbuffer.String(), "/") + "(/.*)?$", literalCount, varNames, varCount, tokens);
}

} // end restful_package
