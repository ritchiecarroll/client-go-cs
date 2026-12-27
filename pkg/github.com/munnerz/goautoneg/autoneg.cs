/*
HTTP Content-Type Autonegotiation.

The functions in this package implement the behaviour specified in
http://www.w3.org/Protocols/rfc2616/rfc2616-sec14.html

Copyright (c) 2011, Open Knowledge Foundation Ltd.
All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are
met:

    Redistributions of source code must retain the above copyright
    notice, this list of conditions and the following disclaimer.

    Redistributions in binary form must reproduce the above copyright
    notice, this list of conditions and the following disclaimer in
    the documentation and/or other materials provided with the
    distribution.

    Neither the name of the Open Knowledge Foundation Ltd. nor the
    names of its contributors may be used to endorse or promote
    products derived from this software without specific prior written
    permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
HOLDER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
*/

namespace go.github.com.munnerz;

using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;

partial class goautoneg_package {

partial struct Accept {
    public @string Type, SubType;
    public float64 Q;
    public map<@string, @string> Params;
}

public partial struct acceptSlice /*[]Accept*/;

internal static nint Len⁔(/*this*/ acceptSlice Δslice) {
    return len(Δslice);
}

internal static bool Less⁔(/*this*/ acceptSlice Δslice, nint i, nint j) {
    var (ai, aj) = (Δslice[i], Δslice[j]);
    if (ai.Q > aj.Q) {
        return true;
    }
    if (ai.Type != "*"u8 && aj.Type == "*"u8) {
        return true;
    }
    if (ai.SubType != "*"u8 && aj.SubType == "*"u8) {
        return true;
    }
    return false;
}

internal static void Swap⁔(/*this*/ acceptSlice Δslice, nint i, nint j) {
    (Δslice[i], Δslice[j]) = (Δslice[j], Δslice[i]);
}

internal static bool stringTrimSpaceCutset(rune r) {
    return r == ' ';
}

internal static (@string item, @string remaining) nextSplitElement(@string s, @string sep) {
    nint index = strings.Index(s, sep); if (index != -1) {
        return (s.slice(0, index), s.slice(index + 1));
    }
    return (s, "");
}

public static acceptSlice ParseAccept(@string header) {
    nint partsCount = 0;
    @string remaining = header;
    while (len(remaining) > 0) {
        partsCount++;
        (_, remaining) = nextSplitElement(remaining, ",");
    }
    var accept = new acceptSlice(0, partsCount);

    remaining = header;
    @string part = default;
    while (len(remaining) > 0) {
        (part, remaining) = nextSplitElement(remaining, ",");
        part = strings.TrimFunc(part, stringTrimSpaceCutset);

        var a = new Accept(
            Q: 1.0D
        );

        var (sp, remainingPart) = nextSplitElement(part, ";");

        var (sp0, spRemaining) = nextSplitElement(sp, "/");
        a.Type = strings.TrimFunc(sp0, stringTrimSpaceCutset);

        switch (ᐧ) {
        case {} when len(spRemaining) is 0: {
            if (a.Type == "*"u8) {
                a.SubType = "*";
            } else {
                continue;
            }
            break;
        }
        default: {
            @string sp1 = default;
            (sp1, spRemaining) = nextSplitElement(spRemaining, "/");
            if (len(spRemaining) > 0) {
                continue;
            }
            a.SubType = strings.TrimFunc(sp1, stringTrimSpaceCutset);
            break;
        }}

        if (len(remainingPart) == 0) {
            accept = append(accept, a);
            continue;
        }

        a.Params = new map<@string, @string>();
        while (len(remainingPart) > 0) {
            (sp, remainingPart) = nextSplitElement(remainingPart, ";");
            (sp0, spRemaining) = nextSplitElement(sp, "=");
            if (len(spRemaining) == 0) {
                continue;
            }
            @string sp1 = default;
            (sp1, spRemaining) = nextSplitElement(spRemaining, "=");
            if (len(spRemaining) != 0) {
                continue;
            }
            @string token = strings.TrimFunc(sp0, stringTrimSpaceCutset);
            if (token == "q"u8) {
                (a.Q, _) = strconv.ParseFloat(sp1, 32);
            } else {
                a.Params[token] = strings.TrimFunc(sp1, stringTrimSpaceCutset);
            }
        }

        accept = append(accept, a);
    }

    sort.Sort(accept);
    return accept;
}

public static @string /*content_type*/ Negotiate(@string header, slice<@string> alternatives) {
    @string content_type = default;

    var asp = new slice<slice<@string>>(0, len(alternatives));
    foreach (var (_, ctype) in range(alternatives)) {
        asp = append(asp, strings.SplitN(ctype, "/", 2));
    }
    foreach (var (_, clause) in range<Accept>(ParseAccept(header))) {
        foreach (var (i, ctsp) in range(asp)) {
            if (clause.Type == ctsp[0] && clause.SubType == ctsp[1]) {
                content_type = alternatives[i];
                return content_type;
            }
            if (clause.Type == ctsp[0] && clause.SubType == "*"u8) {
                content_type = alternatives[i];
                return content_type;
            }
            if (clause.Type == "*"u8 && clause.SubType == "*"u8) {
                content_type = alternatives[i];
                return content_type;
            }
        }
    }
    return content_type;
}

} // end goautoneg_package
