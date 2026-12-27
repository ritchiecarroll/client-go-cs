// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using strings = strings_package;

partial class html_package {

internal static (ж<Node> n, bool quirks) parseDoctype(@string s) {
    ж<Node> n = default;
    bool quirks = default;

    n = Ꮡ(new Node(Type: DoctypeNode));

    nint space = strings.IndexAny(s, whitespace);
    if (space == -1) {
        space = len(s);
    }
    n.Data = s.slice(0, space);
    if (n.Data != "html"u8) {
        quirks = true;
    }
    n.Data = strings.ToLower(n.Data);
    s = strings.TrimLeft(s.slice(space), whitespace);

    if (len(s) < 6) {
        return (n, quirks || s != ""u8);
    }

    @string key = strings.ToLower(s[..6]);
    s = s[6..];
    while (key == "public"u8 || key == "system"u8) {
        s = strings.TrimLeft(s, whitespace);
        if (s == ""u8) {
            break;
        }
        var quote = s[0];
        if (quote != '"' && quote != '\'') {
            break;
        }
        s = s[1..];
        nint q = strings.IndexRune(s, (rune)quote);
        @string id = default;
        if (q == -1) {
            id = s;
            s = "";
        } else {
            id = s.slice(0, q);
            s = s.slice(q + 1);
        }
        n.Attr = append(n.Attr, new Attribute(Key: key, Val: id));
        if (key == "public"u8) {
            key = "system";
        } else {
            key = "";
        }
    }

    if (key != ""u8 || s != ""u8) {
        quirks = true;
    } else if (len(n.Attr) > 0) {
        if (n.Attr[0].Key == "public"u8) {
            @string @public = strings.ToLower(n.Attr[0].Val);
            switch (ᐧ) {
            case {} when @public == "-//w3o//dtd w3 html strict 3.0//en//"u8 || @public == "-/w3d/dtd html 4.0 transitional/en"u8 || @public == "html"u8: {
                quirks = true;
                break;
            }
            default: {
                foreach (var (_, q) in range(quirkyIDs)) {
                    if (strings.HasPrefix(@public, q)) {
                        quirks = true;
                        break;
                    }
                }
                break;
            }}

            if (len(n.Attr) == 1 && (strings.HasPrefix(@public, "-//w3c//dtd html 4.01 frameset//") || strings.HasPrefix(@public, "-//w3c//dtd html 4.01 transitional//"))) {
                quirks = true;
            }
        }
        var lastAttr = n.Attr[len(n.Attr) - 1]; if (lastAttr.Key == "system"u8 && strings.EqualFold(lastAttr.Val, "http://www.ibm.com/data/dtd/v11/ibmxhtml1-transitional.dtd")) {
            quirks = true;
        }
    }

    return (n, quirks);
}

[GoLazy] partial class lazyᴛquirkyIDs { internal static slice<@string> quirkyIDs = [
    "+//silmaril//dtd html pro v0r11 19970101//",
    "-//advasoft ltd//dtd html 3.0 aswedit + extensions//",
    "-//as//dtd html 3.0 aswedit + extensions//",
    "-//ietf//dtd html 2.0 level 1//",
    "-//ietf//dtd html 2.0 level 2//",
    "-//ietf//dtd html 2.0 strict level 1//",
    "-//ietf//dtd html 2.0 strict level 2//",
    "-//ietf//dtd html 2.0 strict//",
    "-//ietf//dtd html 2.0//",
    "-//ietf//dtd html 2.1e//",
    "-//ietf//dtd html 3.0//",
    "-//ietf//dtd html 3.2 final//",
    "-//ietf//dtd html 3.2//",
    "-//ietf//dtd html 3//",
    "-//ietf//dtd html level 0//",
    "-//ietf//dtd html level 1//",
    "-//ietf//dtd html level 2//",
    "-//ietf//dtd html level 3//",
    "-//ietf//dtd html strict level 0//",
    "-//ietf//dtd html strict level 1//",
    "-//ietf//dtd html strict level 2//",
    "-//ietf//dtd html strict level 3//",
    "-//ietf//dtd html strict//",
    "-//ietf//dtd html//",
    "-//metrius//dtd metrius presentational//",
    "-//microsoft//dtd internet explorer 2.0 html strict//",
    "-//microsoft//dtd internet explorer 2.0 html//",
    "-//microsoft//dtd internet explorer 2.0 tables//",
    "-//microsoft//dtd internet explorer 3.0 html strict//",
    "-//microsoft//dtd internet explorer 3.0 html//",
    "-//microsoft//dtd internet explorer 3.0 tables//",
    "-//netscape comm. corp.//dtd html//",
    "-//netscape comm. corp.//dtd strict html//",
    "-//o'reilly and associates//dtd html 2.0//",
    "-//o'reilly and associates//dtd html extended 1.0//",
    "-//o'reilly and associates//dtd html extended relaxed 1.0//",
    "-//softquad software//dtd hotmetal pro 6.0::19990601::extensions to html 4.0//",
    "-//softquad//dtd hotmetal pro 4.0::19971010::extensions to html 4.0//",
    "-//spyglass//dtd html 2.0 extended//",
    "-//sq//dtd html 2.0 hotmetal + extensions//",
    "-//sun microsystems corp.//dtd hotjava html//",
    "-//sun microsystems corp.//dtd hotjava strict html//",
    "-//w3c//dtd html 3 1995-03-24//",
    "-//w3c//dtd html 3.2 draft//",
    "-//w3c//dtd html 3.2 final//",
    "-//w3c//dtd html 3.2//",
    "-//w3c//dtd html 3.2s draft//",
    "-//w3c//dtd html 4.0 frameset//",
    "-//w3c//dtd html 4.0 transitional//",
    "-//w3c//dtd html experimental 19960712//",
    "-//w3c//dtd html experimental 970421//",
    "-//w3c//dtd w3 html//",
    "-//w3o//dtd w3 html 3.0//",
    "-//webtechs//dtd mozilla html 2.0//",
    "-//webtechs//dtd mozilla html//"
]; }

} // end html_package
