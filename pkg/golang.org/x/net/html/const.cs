// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

partial class html_package {

[GoLazy] partial class lazyᴛisSpecialElementMap { internal static map<@string, bool> isSpecialElementMap = new map<@string, bool>{
    ["address"] = true,
    ["applet"] = true,
    ["area"] = true,
    ["article"] = true,
    ["aside"] = true,
    ["base"] = true,
    ["basefont"] = true,
    ["bgsound"] = true,
    ["blockquote"] = true,
    ["body"] = true,
    ["br"] = true,
    ["button"] = true,
    ["caption"] = true,
    ["center"] = true,
    ["col"] = true,
    ["colgroup"] = true,
    ["dd"] = true,
    ["details"] = true,
    ["dir"] = true,
    ["div"] = true,
    ["dl"] = true,
    ["dt"] = true,
    ["embed"] = true,
    ["fieldset"] = true,
    ["figcaption"] = true,
    ["figure"] = true,
    ["footer"] = true,
    ["form"] = true,
    ["frame"] = true,
    ["frameset"] = true,
    ["h1"] = true,
    ["h2"] = true,
    ["h3"] = true,
    ["h4"] = true,
    ["h5"] = true,
    ["h6"] = true,
    ["head"] = true,
    ["header"] = true,
    ["hgroup"] = true,
    ["hr"] = true,
    ["html"] = true,
    ["iframe"] = true,
    ["img"] = true,
    ["input"] = true,
    ["keygen"] = true,
    ["li"] = true,
    ["link"] = true,
    ["listing"] = true,
    ["main"] = true,
    ["marquee"] = true,
    ["menu"] = true,
    ["meta"] = true,
    ["nav"] = true,
    ["noembed"] = true,
    ["noframes"] = true,
    ["noscript"] = true,
    ["object"] = true,
    ["ol"] = true,
    ["p"] = true,
    ["param"] = true,
    ["plaintext"] = true,
    ["pre"] = true,
    ["script"] = true,
    ["section"] = true,
    ["select"] = true,
    ["source"] = true,
    ["style"] = true,
    ["summary"] = true,
    ["table"] = true,
    ["tbody"] = true,
    ["td"] = true,
    ["template"] = true,
    ["textarea"] = true,
    ["tfoot"] = true,
    ["th"] = true,
    ["thead"] = true,
    ["title"] = true,
    ["tr"] = true,
    ["track"] = true,
    ["ul"] = true,
    ["wbr"] = true,
    ["xmp"] = true
}; }

internal static bool isSpecialElement(ref Node element) {
    var exprᴛ1 = element.Namespace;
    switch (ᐧ) {
    case {} when exprᴛ1 == ""u8 || exprᴛ1 == "html"u8: {
        return isSpecialElementMap[element.Data];
    }
    case {} when exprᴛ1 == "math"u8: {
        var exprᴛ2 = element.Data;
        switch (ᐧ) {
        case {} when exprᴛ2 == "mi"u8 || exprᴛ2 == "mo"u8 || exprᴛ2 == "mn"u8 || exprᴛ2 == "ms"u8 || exprᴛ2 == "mtext"u8 || exprᴛ2 == "annotation-xml"u8: {
            return true;
        }}

        break;
    }
    case {} when exprᴛ1 == "svg"u8: {
        var exprᴛ3 = element.Data;
        switch (ᐧ) {
        case {} when exprᴛ3 == "foreignObject"u8 || exprᴛ3 == "desc"u8 || exprᴛ3 == "title"u8: {
            return true;
        }}

        break;
    }}

    return false;
}

} // end html_package
