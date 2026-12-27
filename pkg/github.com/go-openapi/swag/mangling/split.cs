// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using fmt = fmt_package;
using unicode = unicode_package;
using bytes = bytes_package;
using ꓸꓸꓸsplitterOption = variadic<mangling_package.splitterOption>;

partial class mangling_package {

internal delegate void splitterOption(ж<splitter> _);

internal static void withPostSplitInitialismCheck(ж<splitter> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.postSplitInitialismCheck = true;
}

internal static Action<ж<splitter>> withReplaceFunc(ReplaceFunc fn) {
    return [GoFunc("withReplaceFunc.func1")] (ж<splitter> s) => {
        s.replaceFunc = fn;
    };
}

internal static splitterOption withInitialismsCache(ж<initialismsCache> c) {
    return [GoFunc("withInitialismsCache.func1")] (ж<splitter> s) => {
        s.initialismsCache = c;
    };
}

partial struct initialismMatch {
    internal slice<rune> body;
    internal nint start, end;
    internal bool complete;
    internal pluralForm hasPlural;
}

partial struct initialismMatches /*[]initialismMatch*/;

internal static @string String⁔(/*this*/ initialismMatch m) {
    return fmt.Sprintf("{body: %s (%d), start: %d, end; %d, complete: %t, hasPlural: %v}"u8,
        (@string)m.body, len(m.body), m.start, m.end, m.complete, m.hasPlural);
}

internal static bool isZero⁔(/*this*/ initialismMatch m) {
    return m.start == 0 && m.end == 0;
}

partial struct splitter {
    /*embed*/ internal ж<initialismsCache> initialismsCache;
    internal bool postSplitInitialismCheck;
    internal ReplaceFunc replaceFunc;
}

internal static splitter newSplitter(params ꓸꓸꓸsplitterOption optionsʗp) {
    var options = optionsʗp.sslice();

    ref var s = ref heap(new splitter(), out var Ꮡs);

    foreach (var (_, option) in range(options)) {
        option(Ꮡs);
    }

    if (s.replaceFunc == nil) {
        s.replaceFunc = defaultReplaceTable;
    }

    return s;
}

internal static ж<slice<nameLexem>> split⁔(/*this*/ splitter s, @string name) {
    var nameRunes = slice<rune>(name);
    var matches = s.gatherInitialismMatches(nameRunes);
    if (matches == nil) {
        return poolOfLexems.BorrowLexems();
    }

    return s.mapMatchesToNameLexems(nameRunes, matches);
}

internal static ж<initialismMatches> gatherInitialismMatches⁔(/*this*/ splitter s, slice<rune> nameRunes) {
    var matches = poolOfMatches.BorrowMatches();
    UntypedInt minLenInitialism = 1;
    if (len(nameRunes) < (nint)(minLenInitialism + 1)) {
        return matches;
    }

    s.findMatches(matches, nameRunes, nameRunes[0], 0);

    foreach (var (i, currentRune) in range(nameRunes[1..])) {
        nint currentRunePosition = i + 1;
        var newMatches = poolOfMatches.BorrowMatches();

        foreach (var (_, vᴛ1) in range<initialismMatch>(matches.ValueSlot)) {
            var match = vᴛ1;

            var keepCompleteMatch = match.complete; if (keepCompleteMatch) {
                newMatches.ValueSlot = append(newMatches.ValueSlot, match);
                continue;
            }

            if (currentRunePosition - match.start == len(match.body)) {
                continue;
            }

            var currentMatchRune = match.body[currentRunePosition - match.start];
            if (currentMatchRune != currentRune) {
                continue;
            }

            if (currentRunePosition - match.start == len(match.body) - 1) {
                if (currentRunePosition < len(nameRunes) - 1) {
                    var nextRune = nameRunes[currentRunePosition + 1];

                    if (nextRune == 's' && match.hasPlural == simplePlural) {
                        match.body = append(match.body, nextRune);
                        nint lookAhead = currentRunePosition + 1;
                        if (lookAhead < len(nameRunes) - 1) {
                            nextRune = nameRunes[lookAhead + 1];
                            var newWord = unicode.IsLower(nextRune); if (newWord) {
                                continue;
                            }
                        }

                        currentRunePosition++;
                        match.complete = true;
                        match.hasPlural = simplePlural;
                        match.end = currentRunePosition;
                        newMatches.ValueSlot = append(newMatches.ValueSlot, match);

                        continue;
                    }

                    {
                        var newWord = unicode.IsLower(nextRune); if (newWord) {
                            continue;
                        }
                    }
                }

                match.complete = true;
                match.end = currentRunePosition;
            }

            newMatches.ValueSlot = append(newMatches.ValueSlot, match);
        }

        s.findMatches(newMatches, nameRunes, currentRune, currentRunePosition);

        poolOfMatches.RedeemMatches(matches);
        matches = newMatches;
    }

    return matches;
}

internal static void findMatches⁔(/*this*/ splitter s, ж<initialismMatches> ᏑnewMatches, slice<rune> nameRunes, rune currentRune, nint currentRunePosition) {
    ref var newMatches = ref ᏑnewMatches.DerefOrNull();

    foreach (var (i, r) in range(s.initialismsRunes)) {
        if (r[0] != currentRune) {
            continue;
        }

        if (currentRunePosition + len(r) > len(nameRunes)) {
            continue;
        }

        newMatches = append(newMatches, new initialismMatch(
            start: currentRunePosition,
            body: r,
            complete: false,
            hasPlural: s.initialismsPluralForm[i]
        ));
    }
}

internal static ж<slice<nameLexem>> mapMatchesToNameLexems⁔(/*this*/ splitter s, slice<rune> nameRunes, ж<initialismMatches> Ꮡmatches) {
    ref var matches = ref Ꮡmatches.DerefOrNull();

    var nameLexems = poolOfLexems.BorrowLexems();

    initialismMatch lastAcceptedMatch = default;
    foreach (var (_, match) in range<initialismMatch>(matches)) {
        if (!match.complete) {
            continue;
        }

        var firstMatch = lastAcceptedMatch.isZero(); if (firstMatch) {
            s.appendBrokenDownCasualString(nameLexems, nameRunes.slice(0, match.start));
            var evalᴛ1 = s.breakInitialism((@string)match.body);
            nameLexems.ValueSlot = append(nameLexems.ValueSlot, evalᴛ1);

            lastAcceptedMatch = match;

            continue;
        }

        var overlappedMatch = match.start <= lastAcceptedMatch.end; if (overlappedMatch) {
            continue;
        }

        var middle = nameRunes.slice(lastAcceptedMatch.end + 1, match.start);
        s.appendBrokenDownCasualString(nameLexems, middle);
        var evalᴛ2 = s.breakInitialism((@string)match.body);
        nameLexems.ValueSlot = append(nameLexems.ValueSlot, evalᴛ2);

        lastAcceptedMatch = match;
    }

    if (lastAcceptedMatch.isZero()) {
        nameLexems.ValueSlot = (nameLexems.ValueSlot)[..0];
        s.appendBrokenDownCasualString(nameLexems, nameRunes);
    } else if (lastAcceptedMatch.end + 1 != len(nameRunes)) {
        var rest = nameRunes.slice(lastAcceptedMatch.end + 1);
        s.appendBrokenDownCasualString(nameLexems, rest);
    }

    poolOfMatches.RedeemMatches(Ꮡmatches);

    return nameLexems;
}

internal static nameLexem breakInitialism⁔(/*this*/ splitter s, @string original) {
    return newInitialismNameLexem(original, original);
}

internal static void appendBrokenDownCasualString⁔(/*this*/ splitter s, ж<slice<nameLexem>> segments, slice<rune> str) { GoFrame ᒐ = default; try {
    var currentSegment = poolOfBuffers.BorrowBuffer(len(str));
    var currentSegmentʗ1 = currentSegment;
    defer([GoFunc("splitter.appendBrokenDownCasualString.func1")] () => {
        poolOfBuffers.RedeemBuffer(currentSegmentʗ1);
    }, ref ᒐ);

    var addCasualNameLexem = [GoFunc("splitter.appendBrokenDownCasualString.func2")] (@string original) => {
        var evalᴛ1 = newCasualNameLexem(original);
        segments.ValueSlot = append(segments.ValueSlot, evalᴛ1);
    };

    [GoFunc("splitter.appendBrokenDownCasualString.func3")] void addInitialismNameLexem(@string original, @string match) {
        var evalᴛ2 = newInitialismNameLexem(original, match);
        segments.ValueSlot = append(segments.ValueSlot, evalᴛ2);
    }

    Action<@string> addNameLexem = default;
    if (s.postSplitInitialismCheck) {
        var addCasualNameLexemʗ1 = addCasualNameLexem;
        var addInitialismNameLexemʗ1 = addInitialismNameLexem;
        var sʗ1 = s;
        addNameLexem = [GoFunc("splitter.appendBrokenDownCasualString.func4")] (@string original) => {
            foreach (var i in range(len(sʗ1.initialisms))) {
                if (isEqualFoldIgnoreSpace(sʗ1.initialismsUpperCased[i], original)) {
                    addInitialismNameLexemʗ1(original, sʗ1.initialisms[i]);

                    return;
                }
            }

            addCasualNameLexemʗ1(original);
        };
    } else {
        addNameLexem = addCasualNameLexem;
    }

    foreach (var (_, rn) in range(str)) {
        var (replace, found) = s.replaceFunc(rn); if (found) {
            if (currentSegment.Len() > 0) {
                addNameLexem(currentSegment.String());
                currentSegment.Reset();
            }

            if (replace != ""u8) {
                addNameLexem(replace);
            }

            continue;
        }

        if (!unicode.In(rn, unicode.L, unicode.M, unicode.N, unicode.Pc)) {
            if (currentSegment.Len() > 0) {
                addNameLexem(currentSegment.String());
                currentSegment.Reset();
            }

            continue;
        }

        if (unicode.IsUpper(rn)) {
            if (currentSegment.Len() > 0) {
                addNameLexem(currentSegment.String());
            }
            currentSegment.Reset();
        }

        currentSegment.WriteRune(rn);
    }

    if (currentSegment.Len() > 0) {
        addNameLexem(currentSegment.String());
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end mangling_package
