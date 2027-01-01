// Copyright 2015 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using fmt = fmt_package;
using log = log_package;
using ꓸꓸꓸClass = variadic<bidi_package.Class>;

partial class bidi_package {

partial struct level /*num:int8*/;

internal static level implicitLevel => -1;

internal static bool in⁔(/*this*/ Class c, params ꓸꓸꓸClass setʗp) {
    var set = setʗp.sslice();

    foreach (var (_, s) in range(set)) {
        if (c == s) {
            return true;
        }
    }
    return false;
}

partial struct paragraph {
    internal slice<Class> initialTypes;
    internal slice<bracketType> pairTypes;
    internal slice<rune> pairValues;
    internal level embeddingLevel;
    internal slice<Class> resultTypes;
    internal slice<level> resultLevels;
    internal slice<nint> matchingPDI;
    internal slice<nint> matchingIsolateInitiator;
}

internal static (ж<paragraph>, error) newParagraph(slice<Class> types, slice<bracketType> pairTypes, slice<rune> pairValues, level levels) {
    error err = default;
    err = validateTypes(types); if (err != nil) {
        return (default, err);
    }
    err = validatePbTypes(pairTypes); if (err != nil) {
        return (default, err);
    }
    err = validatePbValues(pairValues, pairTypes); if (err != nil) {
        return (default, err);
    }
    err = validateParagraphEmbeddingLevel(levels); if (err != nil) {
        return (default, err);
    }

    var p = Ꮡ(new paragraph(
        initialTypes: appendꓸꓸꓸ(slice<Class>(default), types),
        embeddingLevel: levels,

        pairTypes: pairTypes,
        pairValues: pairValues,

        resultTypes: appendꓸꓸꓸ(slice<Class>(default), types)
    ));
    p.run();
    return (p, default);
}

internal static nint Len⁔(/*this*/ ref paragraph p) { return len(p.initialTypes); }

internal static void run⁔(/*this*/ ж<paragraph> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.determineMatchingIsolates();

    if (p.embeddingLevel == implicitLevel) {
        p.embeddingLevel = p.determineParagraphEmbeddingLevel(0, p.Len());
    }

    p.resultLevels = new slice<level>(p.Len());
    setLevels(p.resultLevels, p.embeddingLevel);

    p.determineExplicitEmbeddingLevels();

    foreach (var (_, seq) in range(Ꮡp.determineIsolatingRunSequences())) {
        seq.resolveWeakTypes();

        resolvePairedBrackets(ref (seq).DerefOrNull());

        seq.resolveNeutralTypes();

        seq.resolveImplicitLevels();

        seq.applyLevelsAndTypes();
    }

    p.assignLevelsToCharactersRemovedByX9();
}

internal static void determineMatchingIsolates⁔(/*this*/ ref paragraph p) {
    p.matchingPDI = new slice<nint>(p.Len());
    p.matchingIsolateInitiator = new slice<nint>(p.Len());

    foreach (var i in range(len(p.matchingIsolateInitiator))) {
        p.matchingIsolateInitiator[i] = -1;
    }

    foreach (var i in range(len(p.matchingPDI))) {
        p.matchingPDI[i] = -1;

        Class t = p.resultTypes[i]; if (t.@in(LRI, RLI, FSI)) {
            nint depthCounter = 1;
            for (nint j = i + 1; j < p.Len(); j++) {
                Class u = p.resultTypes[j]; if (u.@in(LRI, RLI, FSI)) {
                    depthCounter++;
                } else if (u == PDI) {
                    depthCounter--; if (depthCounter == 0) {
                        p.matchingPDI[i] = j;
                        p.matchingIsolateInitiator[j] = i;
                        break;
                    }
                }
            }
            if (p.matchingPDI[i] == -1) {
                var evalᴛ1 = p.Len();
                p.matchingPDI[i] = evalᴛ1;
            }
        }
    }
}

internal static level determineParagraphEmbeddingLevel⁔(/*this*/ ref paragraph p, nint start, nint end) {
    Class strongType = unknownClass;

    for (nint i = start; i < end; i++) {
        Class t = p.resultTypes[i]; if (t.@in(L, AL, R)) {
            strongType = t;
            break;
        } else if (t.@in(FSI, LRI, RLI)) {
            i = p.matchingPDI[i];
            if (i > end) {
                log.Panic("assert (i <= end)");
            }
        }
    }
    switch (strongType) {
    case var ᴛ when ᴛ == unknownClass: {
        return 0;
    }
    case var ᴛ when ᴛ == L: {
        return 0;
    }
    default: {
        return 1;
    }}

}

internal static UntypedInt maxDepth => 125;

partial struct directionalStatusStack {
    internal nint stackCounter;
    internal array<level> embeddingLevelStack = new(maxDepth + 1);
    internal array<Class> overrideStatusStack = new(maxDepth + 1);
    internal array<bool> isolateStatusStack = new(maxDepth + 1);
}

internal static void empty⁔(/*this*/ ref directionalStatusStack s) { s.stackCounter = 0; }
internal static void pop⁔(/*this*/ ref directionalStatusStack s) { s.stackCounter--; }
internal static nint depth⁔(/*this*/ ref directionalStatusStack s) { return s.stackCounter; }

internal static void push⁔(/*this*/ ref directionalStatusStack s, level level, Class overrideStatus, bool isolateStatus) {
    s.embeddingLevelStack[s.stackCounter] = level;
    s.overrideStatusStack[s.stackCounter] = overrideStatus;
    s.isolateStatusStack[s.stackCounter] = isolateStatus;
    s.stackCounter++;
}

internal static level lastEmbeddingLevel⁔(/*this*/ ref directionalStatusStack s) {
    return s.embeddingLevelStack[s.stackCounter - 1];
}

internal static Class lastDirectionalOverrideStatus⁔(/*this*/ ref directionalStatusStack s) {
    return s.overrideStatusStack[s.stackCounter - 1];
}

internal static bool lastDirectionalIsolateStatus⁔(/*this*/ ref directionalStatusStack s) {
    return s.isolateStatusStack[s.stackCounter - 1];
}

internal static void determineExplicitEmbeddingLevels⁔(/*this*/ ref paragraph p) {
    directionalStatusStack stack = new();
    nint overflowIsolateCount = default, overflowEmbeddingCount = default, validIsolateCount = default;

    stack.push(p.embeddingLevel, ON, false);

    foreach (var (i, t) in range(p.resultTypes)) {
        switch (t) {
        case var ᴛ when ᴛ == RLE || ᴛ == LRE || ᴛ == RLO || ᴛ == LRO || ᴛ == RLI || ᴛ == LRI || ᴛ == FSI: {
            var isIsolate = t.@in(RLI, LRI, FSI);
            var isRTL = t.@in(RLE, RLO, RLI);

            if (t == FSI) {
                isRTL = (p.determineParagraphEmbeddingLevel(i + 1, p.matchingPDI[i]) == 1);
            }
            if (isIsolate) {
                var evalᴛ1 = stack.lastEmbeddingLevel();
                p.resultLevels[i] = evalᴛ1;
                if (stack.lastDirectionalOverrideStatus() != ON) {
                    var evalᴛ2 = stack.lastDirectionalOverrideStatus();
                    p.resultTypes[i] = evalᴛ2;
                }
            }

            level newLevel = default;
            if (isRTL) {
                newLevel = (level)((stack.lastEmbeddingLevel() + 1) | 1);
            } else {
                newLevel = (level)((stack.lastEmbeddingLevel() + 2) & ~1);
            }

            if (newLevel <= maxDepth && overflowIsolateCount == 0 && overflowEmbeddingCount == 0) {
                if (isIsolate) {
                    validIsolateCount++;
                }
                switch (t) {
                case var ᴛ2 when ᴛ2 == LRO: {
                    stack.push(newLevel, L, isIsolate);
                    break;
                }
                case var ᴛ2 when ᴛ2 == RLO: {
                    stack.push(newLevel, R, isIsolate);
                    break;
                }
                default: {
                    stack.push(newLevel, ON, isIsolate);
                    break;
                }}

                if (!isIsolate) {
                    p.resultLevels[i] = newLevel;
                }
            } else {
                if (isIsolate) {
                    overflowIsolateCount++;
                } else {
                    if (overflowIsolateCount == 0) {
                        overflowEmbeddingCount++;
                    }
                }
            }
            break;
        }
        case var ᴛ when ᴛ == PDI: {
            if (overflowIsolateCount > 0) {
                overflowIsolateCount--;
            } else if (validIsolateCount == 0) {
            } else {
                overflowEmbeddingCount = 0;
                while (!stack.lastDirectionalIsolateStatus()) {
                    stack.pop();
                }
                stack.pop();
                validIsolateCount--;
            }
            var evalᴛ3 = stack.lastEmbeddingLevel();
            p.resultLevels[i] = evalᴛ3;
            break;
        }
        case var ᴛ when ᴛ == PDF: {
            var evalᴛ4 = stack.lastEmbeddingLevel();
            p.resultLevels[i] = evalᴛ4;

            if (overflowIsolateCount > 0) {
            } else if (overflowEmbeddingCount > 0) {
                overflowEmbeddingCount--;
            } else if (!stack.lastDirectionalIsolateStatus() && stack.depth() >= 2) {
                stack.pop();
            }
            break;
        }
        case var ᴛ when ᴛ == B: {
            stack.empty();
            overflowIsolateCount = 0;
            overflowEmbeddingCount = 0;
            validIsolateCount = 0;
            p.resultLevels[i] = p.embeddingLevel;
            break;
        }
        default: {
            var evalᴛ5 = stack.lastEmbeddingLevel();
            p.resultLevels[i] = evalᴛ5;
            if (stack.lastDirectionalOverrideStatus() != ON) {
                var evalᴛ6 = stack.lastDirectionalOverrideStatus();
                p.resultTypes[i] = evalᴛ6;
            }
            break;
        }}

    }
}

partial struct isolatingRunSequence {
    internal ж<paragraph> p;
    internal slice<nint> indexes;
    internal slice<Class> types;
    internal slice<level> resolvedLevels;
    internal level level;
    internal Class sos, eos;
}

internal static nint Len⁔(/*this*/ ref isolatingRunSequence i) { return len(i.indexes); }

internal static ж<isolatingRunSequence> isolatingRunSequence⁔(/*this*/ ж<paragraph> Ꮡp, slice<nint> indexes) {
    ref var p = ref Ꮡp.DerefOrNull();

    nint length = len(indexes);
    var types = new slice<Class>(length);
    foreach (var (i, x) in range(indexes)) {
        types[i] = p.resultTypes[x];
    }

    nint prevChar = indexes[0] - 1;
    while (prevChar >= 0 && isRemovedByX9(p.initialTypes[prevChar])) {
        prevChar--;
    }
    var prevLevel = p.embeddingLevel;
    if (prevChar >= 0) {
        prevLevel = p.resultLevels[prevChar];
    }

    level succLevel = default;
    Class lastType = types[length - 1];
    if (lastType.@in(LRI, RLI, FSI)) {
        succLevel = p.embeddingLevel;
    } else {
        nint limit = indexes[length - 1] + 1;
        for (; limit < p.Len() && isRemovedByX9(p.initialTypes[limit]); limit++) {
        }
        succLevel = p.embeddingLevel;
        if (limit < p.Len()) {
            succLevel = p.resultLevels[limit];
        }
    }
    ref var level = ref heap<level>(p.resultLevels[indexes[0]], out var Ꮡlevel);
    return Ꮡ(new isolatingRunSequence(
        p: Ꮡp,
        indexes: indexes,
        types: types,
        level: level,
        sos: typeForLevel(max(prevLevel, level)),
        eos: typeForLevel(max(succLevel, level))
    ));
}

internal static void resolveWeakTypes⁔(/*this*/ ref isolatingRunSequence s) {
    s.assertOnly(L, R, AL, EN, ES, ET, AN, CS, B, S, WS, ON, NSM, LRI, RLI, FSI, PDI);

    Class precedingCharacterType = s.sos;
    foreach (var (i, t) in range(s.types)) {
        if (t == NSM) {
            s.types[i] = precedingCharacterType;
        } else {
            precedingCharacterType = t;
        }
    }

    foreach (var (i, t) in range(s.types)) {
        if (t == EN) {
            for (nint j = i - 1; j >= 0; j--) {
                Class tΔ1 = s.types[j]; if (tΔ1.@in(L, R, AL)) {
                    if (tΔ1 == AL) {
                        s.types[i] = AN;
                    }
                    break;
                }
            }
        }
    }

    foreach (var (i, t) in range(s.types)) {
        if (t == AL) {
            s.types[i] = R;
        }
    }

    for (nint i = 1; i < s.Len() - 1; i++) {
        Class t = s.types[i];
        if (t == ES || t == CS) {
            Class prevSepType = s.types[i - 1];
            Class succSepType = s.types[i + 1];
            if (prevSepType == EN && succSepType == EN) {
                s.types[i] = EN;
            } else if (s.types[i] == CS && prevSepType == AN && succSepType == AN) {
                s.types[i] = AN;
            }
        }
    }

    foreach (var (iᴛ1, t) in range(s.types)) {
        var i = iᴛ1;

        if (t == ET) {
            nint runStart = i;
            nint runEnd = s.findRunLimit(runStart, ET);

            Class tΔ1 = s.sos;
            if (runStart > 0) {
                tΔ1 = s.types[runStart - 1];
            }
            if (tΔ1 != EN) {
                tΔ1 = s.eos;
                if (runEnd < len(s.types)) {
                    tΔ1 = s.types[runEnd];
                }
            }
            if (tΔ1 == EN) {
                setTypes(s.types.slice(runStart, runEnd), EN);
            }
            i = runEnd;
        }
    }

    foreach (var (i, t) in range(s.types)) {
        if (t.@in(ES, ET, CS)) {
            s.types[i] = ON;
        }
    }

    foreach (var (i, vᴛ1) in range(s.types)) {
        var t = vᴛ1;

        if (t == EN) {
            Class prevStrongType = s.sos;
            for (nint j = i - 1; j >= 0; j--) {
                t = s.types[j];
                if (t == L || t == R) {
                    prevStrongType = t;
                    break;
                }
            }
            if (prevStrongType == L) {
                s.types[i] = L;
            }
        }
    }
}

internal static void resolveNeutralTypes⁔(/*this*/ ref isolatingRunSequence s) {
    s.assertOnly(L, R, EN, AN, B, S, WS, ON, RLI, LRI, FSI, PDI);

    foreach (var (iᴛ1, t) in range(s.types)) {
        var i = iᴛ1;

        switch (t) {
        case var ᴛ when ᴛ == WS || ᴛ == ON || ᴛ == B || ᴛ == S || ᴛ == RLI || ᴛ == LRI || ᴛ == FSI || ᴛ == PDI: {
            nint runStart = i;
            nint runEnd = s.findRunLimit(runStart, B, S, WS, ON, RLI, LRI, FSI, PDI);

            Class leadType = default, trailType = default;

            if (runStart == 0) {
                leadType = s.sos;
            } else {
                leadType = s.types[runStart - 1];
                if (leadType.@in(AN, EN)) {
                    leadType = R;
                }
            }
            if (runEnd == len(s.types)) {
                trailType = s.eos;
            } else {
                trailType = s.types[runEnd];
                if (trailType.@in(AN, EN)) {
                    trailType = R;
                }
            }

            Class resolvedType = default;
            if (leadType == trailType) {
                resolvedType = leadType;
            } else {
                resolvedType = typeForLevel(s.level);
            }

            setTypes(s.types.slice(runStart, runEnd), resolvedType);

            i = runEnd;
            break;
        }}

    }
}

internal static void setLevels(slice<level> levels, level newLevel) {
    foreach (var i in range(len(levels))) {
        levels[i] = newLevel;
    }
}

internal static void setTypes(slice<Class> types, Class newType) {
    foreach (var i in range(len(types))) {
        types[i] = newType;
    }
}

internal static void resolveImplicitLevels⁔(/*this*/ ref isolatingRunSequence s) {
    s.assertOnly(L, R, EN, AN);

    s.resolvedLevels = new slice<level>(len(s.types));
    setLevels(s.resolvedLevels, s.level);

    if (((level)(s.level & 1)) == 0) {
        foreach (var (i, t) in range(s.types)) {
            if (t == L) {
            } else if (t == R) {
                s.resolvedLevels[i] += 1;
            } else {
                s.resolvedLevels[i] += 2;
            }
        }
    } else {
        foreach (var (i, t) in range(s.types)) {
            if (t == R) {
            } else {
                s.resolvedLevels[i] += 1;
            }
        }
    }
}

internal static void applyLevelsAndTypes⁔(/*this*/ ref isolatingRunSequence s) {
    foreach (var (i, x) in range(s.indexes)) {
        s.p.resultTypes[x] = s.types[i];
        s.p.resultLevels[x] = s.resolvedLevels[i];
    }
}

internal static nint findRunLimit⁔(/*this*/ ref isolatingRunSequence s, nint index, params ꓸꓸꓸClass validSetʗp) {
    var validSet = validSetʗp.sslice();

loop:
    for (; index < len(s.types); index++) {
        Class t = s.types[index];
        foreach (var (_, valid) in range(validSet)) {
            if (t == valid) {
                goto continue_loop;
            }
        }
        return index;
continue_loop:;
    }
break_loop:;
    return len(s.types);
}

internal static void assertOnly⁔(/*this*/ ref isolatingRunSequence s, params ꓸꓸꓸClass codesʗp) {
    var codes = codesʗp.sslice();

loop:
    foreach (var (i, t) in range(s.types)) {
        foreach (var (_, c) in range(codes)) {
            if (t == c) {
                goto continue_loop;
            }
        }
        log.Panicf("invalid bidi code %v present in assertOnly at position %d", t, s.indexes[i]);
continue_loop:;
    }
break_loop:;
}

internal static slice<slice<nint>> determineLevelRuns⁔(/*this*/ ref paragraph p) {
    var run = slice<nint>([]);
    var allRuns = slice<slice<nint>>([]);
    var currentLevel = implicitLevel;

    foreach (var i in range(len(p.initialTypes))) {
        if (!isRemovedByX9(p.initialTypes[i])) {
            if (p.resultLevels[i] != currentLevel) {
                if (currentLevel >= 0) {
                    allRuns = append(allRuns, run);
                    run = default;
                }
                currentLevel = p.resultLevels[i];
            }
            run = append(run, i);
        }
    }
    if (len(run) > 0) {
        allRuns = append(allRuns, run);
    }
    return allRuns;
}

internal static slice<ж<isolatingRunSequence>> determineIsolatingRunSequences⁔(/*this*/ ж<paragraph> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var levelRuns = p.determineLevelRuns();

    var runForCharacter = new slice<nint>(p.Len());
    foreach (var (i, run) in range(levelRuns)) {
        foreach (var (_, index) in range(run)) {
            runForCharacter[index] = i;
        }
    }

    var sequences = slice<ж<isolatingRunSequence>>([]);

    slice<nint> currentRunSequence = default;

    foreach (var (_, vᴛ1) in range(levelRuns)) {
        var run = vᴛ1;

        nint first = run[0];
        if (p.initialTypes[first] != PDI || p.matchingIsolateInitiator[first] == -1) {
            currentRunSequence = default;
            for (;;) {
                currentRunSequence = appendꓸꓸꓸ(currentRunSequence, run);

                nint last = currentRunSequence[len(currentRunSequence) - 1];
                Class lastT = p.initialTypes[last];
                if (lastT.@in(LRI, RLI, FSI) && ((p.Len()) is var evalᴛ1 && p.matchingPDI[last] != evalᴛ1)) {
                    run = levelRuns[runForCharacter[p.matchingPDI[last]]];
                } else {
                    break;
                }
            }
            sequences = append(sequences, Ꮡp.isolatingRunSequence(currentRunSequence));
        }
    }
    return sequences;
}

internal static void assignLevelsToCharactersRemovedByX9⁔(/*this*/ ref paragraph p) {
    foreach (var (i, t) in range(p.initialTypes)) {
        if (t.@in(LRE, RLE, LRO, RLO, PDF, BN)) {
            p.resultTypes[i] = t;
            p.resultLevels[i] = (level)(-1);
        }
    }

    if (p.resultLevels[0] == -1) {
        p.resultLevels[0] = p.embeddingLevel;
    }
    for (nint i = 1; i < len(p.initialTypes); i++) {
        if (p.resultLevels[i] == -1) {
            p.resultLevels[i] = p.resultLevels[i - 1];
        }
    }
}

internal static slice<level> getLevels⁔(/*this*/ ref paragraph p, slice<nint> linebreaks) {
    validateLineBreaks(linebreaks, p.Len());

    var result = appendꓸꓸꓸ(slice<level>(default), p.resultLevels);

    foreach (var (i, t) in range(p.initialTypes)) {
        if (t.@in(B, S)) {
            result[i] = p.embeddingLevel;

            for (nint j = i - 1; j >= 0; j--) {
                if (isWhitespace(p.initialTypes[j])) {
                    result[j] = p.embeddingLevel;
                } else {
                    break;
                }
            }
        }
    }

    nint start = 0;
    foreach (var (_, limit) in range(linebreaks)) {
        for (nint j = limit - 1; j >= start; j--) {
            if (isWhitespace(p.initialTypes[j])) {
                result[j] = p.embeddingLevel;
            } else {
                break;
            }
        }
        start = limit;
    }

    return result;
}

internal static slice<nint> getReordering⁔(/*this*/ ref paragraph p, slice<nint> linebreaks) {
    validateLineBreaks(linebreaks, p.Len());

    return computeMultilineReordering(p.getLevels(linebreaks), linebreaks);
}

internal static slice<nint> computeMultilineReordering(slice<level> levels, slice<nint> linebreaks) {
    var result = new slice<nint>(len(levels));

    nint start = 0;
    foreach (var (_, limit) in range(linebreaks)) {
        var tempLevels = new slice<level>(limit - start);
        copy(tempLevels, levels.slice(start));

        foreach (var (j, order) in range(computeReordering(tempLevels))) {
            result[start + j] = order + start;
        }
        start = limit;
    }
    return result;
}

internal static slice<nint> computeReordering(slice<level> levels) {
    var result = new slice<nint>(len(levels));
    foreach (var i in range(len(result))) {
        result[i] = i;
    }

    var highestLevel = (level)0;
    var lowestOddLevel = (level)(maxDepth + 2);
    foreach (var (_, level) in range(levels)) {
        if (level > highestLevel) {
            highestLevel = level;
        }
        if ((level)(level & 1) != 0 && level < lowestOddLevel) {
            lowestOddLevel = level;
        }
    }

    for (var level = highestLevel; level >= lowestOddLevel; level--) {
        for (nint i = 0; i < len(levels); i++) {
            if (levels[i] >= level) {
                nint start = i;
                nint limit = i + 1;
                while (limit < len(levels) && levels[limit] >= level) {
                    limit++;
                }

                for ((nint j, nint k) = (start, limit - 1); j < k; (j, k) = (j + 1, k - 1)) {
                    (result[j], result[k]) = (result[k], result[j]);
                }
                i = limit;
            }
        }
    }

    return result;
}

internal static bool isWhitespace(Class c) {
    switch (c) {
    case var ᴛ when ᴛ == LRE || ᴛ == RLE || ᴛ == LRO || ᴛ == RLO || ᴛ == PDF || ᴛ == LRI || ᴛ == RLI || ᴛ == FSI || ᴛ == PDI || ᴛ == BN || ᴛ == WS: {
        return true;
    }}

    return false;
}

internal static bool isRemovedByX9(Class c) {
    switch (c) {
    case var ᴛ when ᴛ == LRE || ᴛ == RLE || ᴛ == LRO || ᴛ == RLO || ᴛ == PDF || ᴛ == BN: {
        return true;
    }}

    return false;
}

internal static Class typeForLevel(level level) {
    if (((level)(level & 0x1)) == 0) {
        return L;
    }
    return R;
}

internal static error validateTypes(slice<Class> types) {
    if (len(types) == 0) {
        return fmt.Errorf("types is null"u8);
    }
    foreach (var (i, t) in range(types.slice(0, len(types) - 1))) {
        if (t == B) {
            return fmt.Errorf("B type before end of paragraph at index: %d"u8, i);
        }
    }
    return default;
}

internal static error validateParagraphEmbeddingLevel(level embeddingLevel) {
    if (embeddingLevel != implicitLevel && embeddingLevel != 0 && embeddingLevel != 1) {
        return fmt.Errorf("illegal paragraph embedding level: %d"u8, embeddingLevel);
    }
    return default;
}

internal static error validateLineBreaks(slice<nint> linebreaks, nint textLength) {
    nint prev = 0;
    foreach (var (i, next) in range(linebreaks)) {
        if (next <= prev) {
            return fmt.Errorf("bad linebreak: %d at index: %d"u8, next, i);
        }
        prev = next;
    }
    if (prev != textLength) {
        return fmt.Errorf("last linebreak was %d, want %d"u8, prev, textLength);
    }
    return default;
}

internal static error validatePbTypes(slice<bracketType> pairTypes) {
    if (len(pairTypes) == 0) {
        return fmt.Errorf("pairTypes is null"u8);
    }
    foreach (var (i, pt) in range(pairTypes)) {
        switch (pt) {
        case var ᴛ when ᴛ == bpNone || ᴛ == bpOpen || ᴛ == bpClose: {
            break;
        }
        default: {
            return fmt.Errorf("illegal pairType value at %d: %v"u8, i, pairTypes[i]);
        }}

    }
    return default;
}

internal static error validatePbValues(slice<rune> pairValues, slice<bracketType> pairTypes) {
    if (pairValues == nil) {
        return fmt.Errorf("pairValues is null"u8);
    }
    if (len(pairTypes) != len(pairValues)) {
        return fmt.Errorf("pairTypes is different length from pairValues"u8);
    }
    return default;
}

} // end bidi_package
